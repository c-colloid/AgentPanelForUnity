using System;
using System.Collections.Generic;
using System.Text;
using Colloid.AgentPanel.Model;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Colloid.AgentPanel.UI
{
    /// <summary>
    /// Text selection in the transcript (docs/design-notes/2026-10-01-
    /// transcript-text-selection.md): the labels that show conversation
    /// text are selectable with the mouse, the selection can be copied
    /// (Ctrl/Cmd+C or the context menu) and quoted into the composer as
    /// the start of a follow-up question ("Ask about selection").
    ///
    /// UI Toolkit selects per TextElement; the last label the user selected in is remembered here
    /// (<see cref="Remember"/>) so the message-level context menu and the
    /// copy shortcut can find it. The selected text is read back from the
    /// label's own text and its selection indices (<see cref="ExtractSelection"/>):
    /// TextCore counts rendered characters (tags stripped, a surrogate
    /// pair as one), so a rich-text label's markup is removed first with
    /// <see cref="StripRichText"/>, the inverse of the tags
    /// InlineMarkupConverter emits.
    ///
    /// A drag that leaves the label it started in selects across labels
    /// (docs/design-notes/2026-12-14-transcript-multi-label-selection.md):
    /// the labels between the start and the one under the pointer are
    /// selected whole, the start label from the press point to its end (or
    /// start, dragging upwards), and copying joins them one per line, list
    /// items with their marker.
    /// </summary>
    internal static class TranscriptSelection
    {
        /// <summary>USS hook for the selectable labels (selection colors).</summary>
        public const string SelectableClass = "uap-selectable";

        /// <summary>The message list's scroll view (MessageListController).</summary>
        private const string TranscriptScrollClass = "uap-msg-scroll";

        /// <summary>
        /// Receives the selected text when the user picks "Ask about
        /// selection"; ChatView quotes it into the composer. Null while no
        /// chat view is built, in which case the menu item is disabled.
        /// </summary>
        public static Action<string> AskAboutRequested;

        private static TextElement _current;

        // A drag in progress: the label it started in, every selectable
        // label of the transcript in tree order (taken at the press), and
        // the start label's position in that list.
        private static TextElement _dragAnchor;
        private static List<TextElement> _dragOrder;
        private static int _dragAnchorPos = -1;
        private static int _dragAnchorPoint = -1;

        // The labels of the last selection that spanned more than one
        // label, in tree order (the start label among them); empty when
        // the selection is within one label.
        private static readonly List<TextElement> _span = new List<TextElement>();

        /// <summary>USS hook drawing a label that a cross-label drag selected whole.</summary>
        public const string SpannedClass = "uap-selectable--spanned";


        /// <summary>
        /// Turns on mouse selection for <paramref name="element"/> and
        /// tracks it as a selection source. Null-safe; idempotent.
        /// </summary>
        public static void MakeSelectable(TextElement element)
        {
            if (element == null || element.selection.isSelectable)
            {
                return;
            }
            // selectAllOnFocus / selectAllOnMouseUp are internal on
            // ITextSelection in 2022.3; a Label's defaults are already
            // false, so plain click-and-drag selection is what we get.
            element.selection.isSelectable = true;
            element.AddToClassList(SelectableClass);
            // The label's own selection handling (TextSelectingManipulator,
            // UnityCsReference 2022.3) captures the pointer on a press, and
            // while it holds the capture every move and the release go to
            // that label ALONE -- nothing reaches a parent or the panel
            // root. So the drag is followed from the labels' own callbacks:
            // the start label gets every move of its drag, and these run
            // before its default action.
            element.RegisterCallback<PointerDownEvent>(OnSelectionSourcePointerDown, TrickleDown.TrickleDown);
            element.RegisterCallback<PointerMoveEvent>(OnSelectionSourcePointerMove);
            element.RegisterCallback<PointerUpEvent>(OnSelectionSourcePointerUp);
            // Ctrl/Cmd+C reaches the focused label as a "Copy" command,
            // and its own handling would copy just that label's part over
            // what OnMessageKeyDown put on the clipboard.
            element.RegisterCallback<KeyDownEvent>(OnSelectionSourceKeyDown, TrickleDown.TrickleDown);
            element.RegisterCallback<ValidateCommandEvent>(OnSelectionSourceValidateCommand, TrickleDown.TrickleDown);
            element.RegisterCallback<ExecuteCommandEvent>(OnSelectionSourceExecuteCommand, TrickleDown.TrickleDown);
            element.RegisterCallback<KeyUpEvent>(OnSelectionSourceKeyUp);
        }

        /// <summary>
        /// Attaches the message context menu (copy selection / copy message
        /// / ask about selection) and the copy shortcut to one message's
        /// root element.
        /// </summary>
        public static void AttachMessageMenu(VisualElement messageRoot, ChatMessage message)
        {
            if (messageRoot == null || message == null)
            {
                return;
            }
            messageRoot.AddManipulator(new ContextualMenuManipulator(
                delegate (ContextualMenuPopulateEvent evt) { PopulateMenu(evt, messageRoot, message); }));
            messageRoot.RegisterCallback<KeyDownEvent>(delegate (KeyDownEvent evt)
            {
                OnMessageKeyDown(evt, messageRoot);
            });
        }

        /// <summary>
        /// The selected text of the most recently used selectable label
        /// under <paramref name="scope"/>, or false when there is none (no
        /// selection, the label was released by the virtualized list, or
        /// it belongs to another message).
        /// </summary>
        public static bool TryGetSelectedText(VisualElement scope, out string text)
        {
            text = null;
            if (TryGetSpanText(scope, out text))
            {
                return true;
            }
            TextElement element = _current;
            if (element == null || element.panel == null || !element.selection.HasSelection())
            {
                return false;
            }
            if (scope != null && !IsDescendantOf(element, scope))
            {
                return false;
            }
            text = ExtractSelection(element.text, element.enableRichText,
                element.selection.cursorIndex, element.selection.selectIndex);
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }
            // A whole list item copies as one, marker included -- the same
            // shape it has inside a longer selection.
            string marker;
            bool nested;
            ListItemInfo(element, out marker, out nested);
            if (marker != null && text == PlainText(element))
            {
                text = ListItemLine(marker, nested, text);
            }
            return true;
        }

        /// <summary>Test seam: forgets the remembered label.</summary>
        internal static void ResetForTests()
        {
            _current = null;
            ClearSpan();
            EndDrag();
        }

        // -- Pure helpers (unit-tested) -------------------------------------

        /// <summary>
        /// The text between two selection indices of a label, as the user
        /// saw it. Indices count rendered text elements the way TextCore
        /// does: tags do not count, a surrogate pair counts once. Either
        /// order; out-of-range indices are clamped.
        /// </summary>
        internal static string ExtractSelection(string labelText, bool richText,
            int cursorIndex, int selectIndex)
        {
            string plain = richText ? StripRichText(labelText) : (labelText ?? string.Empty);
            int start = Math.Min(cursorIndex, selectIndex);
            int end = Math.Max(cursorIndex, selectIndex);
            if (start < 0)
            {
                start = 0;
            }
            if (end <= start)
            {
                return string.Empty;
            }
            int startChar = CharIndexOfElement(plain, start);
            int endChar = CharIndexOfElement(plain, end);
            return plain.Substring(startChar, endChar - startChar);
        }

        /// <summary>
        /// Removes the rich-text tags InlineMarkupConverter emits and
        /// restores the literal '&lt;' it neutralized, yielding the text
        /// TextCore renders. Outside a noparse run every '&lt;' opens a
        /// tag (the converter neutralizes every raw one), so the stripper
        /// is: copy noparse bodies verbatim, drop every other
        /// '&lt;'...'&gt;' run.
        /// </summary>
        internal static string StripRichText(string richText)
        {
            if (string.IsNullOrEmpty(richText))
            {
                return string.Empty;
            }
            const string NoparseOpen = "<noparse>";
            const string NoparseClose = "</noparse>";
            var sb = new StringBuilder(richText.Length);
            int i = 0;
            while (i < richText.Length)
            {
                char c = richText[i];
                if (c != '<')
                {
                    sb.Append(c);
                    i++;
                    continue;
                }
                if (string.CompareOrdinal(richText, i, NoparseOpen, 0, NoparseOpen.Length) == 0)
                {
                    int bodyStart = i + NoparseOpen.Length;
                    int close = richText.IndexOf(NoparseClose, bodyStart, StringComparison.Ordinal);
                    if (close < 0)
                    {
                        // Unterminated noparse: TextCore shows the rest
                        // literally.
                        sb.Append(richText, bodyStart, richText.Length - bodyStart);
                        break;
                    }
                    sb.Append(richText, bodyStart, close - bodyStart);
                    i = close + NoparseClose.Length;
                    continue;
                }
                int gt = richText.IndexOf('>', i + 1);
                if (gt < 0)
                {
                    // A lone '<' with no closer is not a tag; TextCore
                    // renders it as text.
                    sb.Append(richText, i, richText.Length - i);
                    break;
                }
                i = gt + 1;
            }
            return sb.ToString();
        }

        /// <summary>
        /// What one list item contributes to a copied multi-label
        /// selection: its text after a markdown marker -- "- " for a bullet
        /// glyph, the item's own "N." for a numbered one -- indented two
        /// spaces when nested. A null marker means the label is not a list
        /// item and the text is returned as it is.
        /// </summary>
        internal static string ListItemLine(string marker, bool nested, string text)
        {
            if (marker == null)
            {
                return text ?? string.Empty;
            }
            string m = marker.Trim();
            bool numbered = m.Length > 1 && m[m.Length - 1] == '.'
                && char.IsDigit(m[0]);
            string prefix = (nested ? "  " : string.Empty) + (numbered ? m + " " : "- ");
            return prefix + (text ?? string.Empty);
        }

        /// <summary>
        /// Joins the pieces of a multi-label selection: one per line, except
        /// a piece flagged as a continuation (a long text split over several
        /// labels) which goes straight after the previous one.
        /// </summary>
        internal static string JoinPieces(IList<string> pieces, IList<bool> continuation)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < pieces.Count; i++)
            {
                string piece = pieces[i] ?? string.Empty;
                if (i > 0 && !(continuation != null && i < continuation.Count && continuation[i]))
                {
                    if (sb.Length > 0 && sb[sb.Length - 1] != '\n')
                    {
                        sb.Append('\n');
                    }
                }
                sb.Append(piece);
            }
            return sb.ToString().TrimEnd('\n');
        }

        /// <summary>Text elements in <paramref name="plain"/> (a surrogate
        /// pair counts once), the unit TextCore selection indices count.</summary>
        internal static int ElementCount(string plain)
        {
            return plain == null ? 0 : CountElements(plain);
        }

        /// <summary>
        /// The selected text as a markdown block quote followed by a blank
        /// line, ready for the user's question underneath. Blank leading /
        /// trailing lines are dropped; inner blank lines keep a bare "&gt;".
        /// Empty input yields an empty string.
        /// </summary>
        internal static string FormatQuote(string selected)
        {
            if (selected == null)
            {
                return string.Empty;
            }
            string[] lines = selected.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            int first = 0;
            int last = lines.Length - 1;
            while (first <= last && lines[first].Trim().Length == 0)
            {
                first++;
            }
            while (last >= first && lines[last].Trim().Length == 0)
            {
                last--;
            }
            if (first > last)
            {
                return string.Empty;
            }
            var sb = new StringBuilder();
            for (int i = first; i <= last; i++)
            {
                string line = lines[i].TrimEnd();
                sb.Append(line.Length == 0 ? ">" : "> " + line).Append('\n');
            }
            sb.Append('\n');
            return sb.ToString();
        }

        /// <summary>
        /// The text of one message for "Copy message": its text blocks as
        /// the markdown source they were received as (what the user typed,
        /// or what the model wrote), joined by blank lines. Tool cards,
        /// thinking, attachments and notes are not part of it.
        /// </summary>
        internal static string MessageText(ChatMessage message)
        {
            if (message == null || message.blocks == null)
            {
                return string.Empty;
            }
            var sb = new StringBuilder();
            for (int i = 0; i < message.blocks.Count; i++)
            {
                ChatMessageBlock block = message.blocks[i];
                if (block == null || block.kind != ChatBlockKind.Text || string.IsNullOrEmpty(block.text))
                {
                    continue;
                }
                if (sb.Length > 0)
                {
                    sb.Append("\n\n");
                }
                sb.Append(block.text.TrimEnd('\r', '\n'));
            }
            return sb.ToString();
        }

        // -- Internals ------------------------------------------------------

        private static void PopulateMenu(ContextualMenuPopulateEvent evt,
            VisualElement messageRoot, ChatMessage message)
        {
            string selected;
            bool hasSelection = TryGetSelectedText(messageRoot, out selected);
            DropdownMenuAction.Status selectionStatus = hasSelection
                ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled;
            string messageText = MessageText(message);

            evt.menu.AppendAction(L10n.S.ChatMenuCopySelection,
                delegate { EditorGUIUtility.systemCopyBuffer = selected; },
                selectionStatus);
            evt.menu.AppendAction(L10n.S.ChatMenuCopyMessage,
                delegate { EditorGUIUtility.systemCopyBuffer = messageText; },
                messageText.Length > 0
                    ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled);
            evt.menu.AppendSeparator();
            evt.menu.AppendAction(L10n.S.ChatMenuAskAboutSelection,
                delegate { RaiseAskAbout(selected); },
                hasSelection && AskAboutRequested != null
                    ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled);
        }

        private static void RaiseAskAbout(string selected)
        {
            Action<string> handler = AskAboutRequested;
            if (handler != null && !string.IsNullOrEmpty(selected))
            {
                handler(selected);
            }
        }

        /// <summary>
        /// Ctrl/Cmd+C over a message copies the remembered selection. The
        /// label's own selection handling copies too when it has focus;
        /// writing the same text twice is harmless, and this path also
        /// covers the case where focus moved to a parent.
        /// </summary>
        private static void OnMessageKeyDown(KeyDownEvent evt, VisualElement messageRoot)
        {
            if (evt.keyCode != KeyCode.C || !(evt.ctrlKey || evt.commandKey))
            {
                return;
            }
            string selected;
            if (!TryGetSelectedText(messageRoot, out selected))
            {
                return;
            }
            EditorGUIUtility.systemCopyBuffer = selected;
            evt.StopPropagation();
        }

        private static void OnSelectionSourcePointerDown(PointerDownEvent evt)
        {
            var element = evt.currentTarget as TextElement;
            if (element == null || evt.button != 0)
            {
                return;
            }
            // A new press starts a new selection: what was highlighted
            // elsewhere goes, as in any text view.
            ClearSpan();
            if (_current != null && _current != element && _current.panel != null)
            {
                _current.selection.SelectNone();
            }
            _current = null;
            EndDrag();
            if (evt.shiftKey || element.panel == null)
            {
                return; // the label extends its own selection
            }
            _dragAnchor = element;
            _dragOrder = null; // collected on the first move that needs it
            _dragAnchorPos = -1;
            _dragAnchorPoint = -1;
        }

        private static void OnSelectionSourcePointerMove(PointerMoveEvent evt)
        {
            if (_dragAnchor == null)
            {
                return;
            }
            if ((evt.pressedButtons & 1) == 0 || _dragAnchor.panel == null)
            {
                // Released where no one heard it.
                FinishDrag();
                return;
            }
            UpdateSpan(evt.position);
        }


        /// <summary>Ends the drag and remembers where its selection is.</summary>
        private static void FinishDrag()
        {
            TextElement anchor = _dragAnchor;
            EndDrag();
            if (anchor == null)
            {
                return;
            }
            if (_span.Count > 1)
            {
                _current = anchor;
                return;
            }
            // A one-label selection: the label the drag began in decides,
            // once its own handling has placed the selection (that runs
            // after this watcher).
            anchor.schedule.Execute(delegate () { Remember(anchor); });
        }

        private static void OnSelectionSourcePointerUp(PointerUpEvent evt)
        {
            if (_dragAnchor != null && evt.button == 0)
            {
                if (_dragAnchor.panel != null)
                {
                    UpdateSpan(evt.position);
                }
                FinishDrag();
                return;
            }
            if (_span.Count > 1)
            {
                return;
            }
            Remember(evt.currentTarget as TextElement);
        }

        /// <summary>
        /// Ctrl/Cmd+C on the focused label. Its own key handling copies
        /// that label's part and stops the event (TextSelectingUtilities
        /// maps ^c / %c to Copy), so the message-level shortcut never ran;
        /// this callback runs first and keeps the label from copying.
        /// </summary>
        private static void OnSelectionSourceKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode != KeyCode.C || !(evt.ctrlKey || evt.commandKey))
            {
                return;
            }
            string text;
            if (!TryGetSelectedText(null, out text))
            {
                return;
            }
            EditorGUIUtility.systemCopyBuffer = text;
            evt.StopPropagation();
            evt.PreventDefault();
        }

        private static void OnSelectionSourceValidateCommand(ValidateCommandEvent evt)
        {
            string text;
            if (evt.commandName == "Copy" && TryGetSelectedText(null, out text))
            {
                evt.StopPropagation(); // "Copy is available here"
            }
        }

        private static void OnSelectionSourceExecuteCommand(ExecuteCommandEvent evt)
        {
            string text;
            if (evt.commandName != "Copy" || !TryGetSelectedText(null, out text))
            {
                return;
            }
            EditorGUIUtility.systemCopyBuffer = text;
            evt.StopPropagation();
            // Keeps the label's own Copy (its default action) from
            // overwriting the clipboard with only its part.
            evt.PreventDefault();
        }

        private static void EndDrag()
        {
            _dragAnchor = null;
            _dragOrder = null;
            _dragAnchorPos = -1;
            _dragAnchorPoint = -1;
        }

        /// <summary>
        /// Extends the drag to the label under <paramref name="position"/>
        /// (panel coordinates). The labels between the start label and it
        /// are drawn as selected whole (<see cref="SpannedClass"/>: UI
        /// Toolkit draws a label's selection only while that label has
        /// focus -- TextElement.OnGenerateVisualContent checks
        /// HasSelection() and HasFocus() -- so SelectAll on them would not
        /// show), the start label keeps a real
        /// selection from the press point to the side the drag went, and
        /// labels that dropped out are cleared. Inside the start label the
        /// label's own selection is left alone.
        /// </summary>
        private static void UpdateSpan(Vector3 position)
        {
            if (_dragOrder == null)
            {
                _dragOrder = CollectSelectableLabels(_dragAnchor);
                _dragAnchorPos = _dragOrder.IndexOf(_dragAnchor);
            }
            if (_dragAnchorPos < 0)
            {
                return;
            }
            int target = LabelIndexAt(_dragOrder, position, _dragAnchorPos);
            if (target == _dragAnchorPos && _span.Count == 0)
            {
                return; // still inside the start label
            }
            if (_dragAnchorPoint < 0)
            {
                // Where the press landed: the label's own selection keeps
                // that end fixed while the cursor end follows the mouse.
                _dragAnchorPoint = _dragAnchor.selection.selectIndex;
            }
            ClearSpan();
            if (target == _dragAnchorPos)
            {
                // Back inside the start label: a plain one-label selection.
                _dragAnchor.selection.SelectRange(_dragAnchorPoint, _dragAnchorPoint);
                return;
            }
            int lo = Math.Min(target, _dragAnchorPos);
            int hi = Math.Max(target, _dragAnchorPos);
            for (int i = lo; i <= hi; i++)
            {
                TextElement label = _dragOrder[i];
                _span.Add(label);
                if (i != _dragAnchorPos)
                {
                    label.AddToClassList(SpannedClass);
                }
            }
            bool downwards = target > _dragAnchorPos;
            ApplyAnchorRange(_dragAnchor, _dragAnchorPoint, downwards);
            // The start label's own drag handling runs after this watcher
            // and would pull its cursor back under the mouse; put the
            // range back once it has.
            TextElement anchor = _dragAnchor;
            int point = _dragAnchorPoint;
            anchor.schedule.Execute(delegate ()
            {
                if (_span.Count > 1 && _span.Contains(anchor) && anchor.panel != null)
                {
                    ApplyAnchorRange(anchor, point, downwards);
                }
            });
        }

        private static void ApplyAnchorRange(TextElement anchor, int point, bool downwards)
        {
            if (downwards)
            {
                anchor.selection.SelectRange(ElementCount(PlainText(anchor)), point);
            }
            else
            {
                anchor.selection.SelectRange(0, point);
            }
        }

        /// <summary>Drops the cross-label selection's whole-label highlights.</summary>
        private static void ClearSpan()
        {
            for (int i = 0; i < _span.Count; i++)
            {
                _span[i].RemoveFromClassList(SpannedClass);
            }
            _span.Clear();
        }

        /// <summary>
        /// Every selectable label of the transcript <paramref name="from"/>
        /// sits in, in tree (reading) order. The transcript is the message
        /// list's scroll view (not a code block's own); without one, the
        /// topmost ancestor.
        /// </summary>
        private static List<TextElement> CollectSelectableLabels(VisualElement from)
        {
            VisualElement root = from;
            for (VisualElement e = from; e != null; e = e.parent)
            {
                root = e;
                if (e.ClassListContains(TranscriptScrollClass))
                {
                    break;
                }
            }
            var labels = new List<TextElement>();
            root.Query<TextElement>(className: SelectableClass).ForEach(delegate (TextElement t)
            {
                if (t.selection.isSelectable)
                {
                    labels.Add(t);
                }
            });
            return labels;
        }

        /// <summary>
        /// The index of the label under <paramref name="position"/>, or of
        /// the one nearest to it vertically (the pointer is often over the
        /// gap between paragraphs). Hidden labels are skipped; with none to
        /// compare, the start label.
        /// </summary>
        private static int LabelIndexAt(List<TextElement> labels, Vector3 position, int fallback)
        {
            int best = fallback;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < labels.Count; i++)
            {
                TextElement label = labels[i];
                if (label.panel == null)
                {
                    continue;
                }
                Rect r = label.worldBound;
                if (!(r.height > 0f) || !(r.width > 0f))
                {
                    continue; // collapsed or not laid out
                }
                float dy = position.y < r.yMin ? r.yMin - position.y
                    : position.y > r.yMax ? position.y - r.yMax : 0f;
                if (dy == 0f && position.x >= r.xMin && position.x <= r.xMax)
                {
                    return i;
                }
                if (dy < bestDistance)
                {
                    bestDistance = dy;
                    best = i;
                }
            }
            return best;
        }

        /// <summary>
        /// The text of a selection spanning several labels, when the last
        /// selection was one and is still on screen and (when
        /// <paramref name="scope"/> is given) touches that message.
        /// </summary>
        private static bool TryGetSpanText(VisualElement scope, out string text)
        {
            text = null;
            if (_span.Count < 2)
            {
                return false;
            }
            bool inScope = scope == null;
            var pieces = new List<string>(_span.Count);
            var continuation = new List<bool>(_span.Count);
            for (int i = 0; i < _span.Count; i++)
            {
                TextElement label = _span[i];
                if (label.panel == null)
                {
                    continue; // released by the virtualized list
                }
                if (!inScope && IsDescendantOf(label, scope))
                {
                    inScope = true;
                }
                string selected;
                if (label.ClassListContains(SpannedClass))
                {
                    selected = PlainText(label);
                }
                else
                {
                    // The start label: from the press point on.
                    selected = ExtractSelection(label.text, label.enableRichText,
                        label.selection.cursorIndex, label.selection.selectIndex);
                }
                string marker;
                bool nested;
                ListItemInfo(label, out marker, out nested);
                pieces.Add(ListItemLine(marker, nested, selected));
                continuation.Add(pieces.Count > 1 && IsContinuation(label));
            }
            if (!inScope || pieces.Count == 0)
            {
                return false;
            }
            text = JoinPieces(pieces, continuation);
            return text.Length > 0;
        }

        /// <summary>The marker of the list item <paramref name="label"/> is
        /// the text of, or null when it is not a list item's text.</summary>
        private static void ListItemInfo(TextElement label, out string marker, out bool nested)
        {
            marker = null;
            nested = false;
            VisualElement row = label.parent;
            if (!label.ClassListContains("uap-md-li-text") || row == null
                || !row.ClassListContains("uap-md-li"))
            {
                return;
            }
            nested = row.ClassListContains("uap-md-li--nested");
            foreach (VisualElement child in row.Children())
            {
                var m = child as TextElement;
                if (m != null && m.ClassListContains("uap-md-li-marker"))
                {
                    marker = m.text ?? string.Empty;
                    return;
                }
            }
            marker = string.Empty;
        }

        private static bool IsContinuation(TextElement label)
        {
            return label.ClassListContains(StreamingLabelPump.ContinuationClass)
                || label.ClassListContains("uap-toolcard-pre--cont");
        }

        private static string PlainText(TextElement label)
        {
            return label.enableRichText ? StripRichText(label.text) : (label.text ?? string.Empty);
        }

        private static void OnSelectionSourceKeyUp(KeyUpEvent evt)
        {
            Remember(evt.currentTarget as TextElement);
        }

        private static void Remember(TextElement element)
        {
            if (element == null)
            {
                return;
            }
            if (element.selection.HasSelection())
            {
                _current = element;
            }
            else if (_current == element)
            {
                _current = null;
            }
        }

        private static bool IsDescendantOf(VisualElement element, VisualElement ancestor)
        {
            for (VisualElement e = element; e != null; e = e.parent)
            {
                if (e == ancestor)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Char index in <paramref name="plain"/> of the text element with
        /// index <paramref name="elementIndex"/>, counting a surrogate pair
        /// as one element; clamps to the string length.
        /// </summary>
        private static int CountElements(string plain)
        {
            int elements = 0;
            for (int chars = 0; chars < plain.Length; elements++)
            {
                if (char.IsHighSurrogate(plain[chars]) && chars + 1 < plain.Length
                    && char.IsLowSurrogate(plain[chars + 1]))
                {
                    chars += 2;
                }
                else
                {
                    chars++;
                }
            }
            return elements;
        }

        private static int CharIndexOfElement(string plain, int elementIndex)
        {
            int chars = 0;
            int elements = 0;
            while (chars < plain.Length && elements < elementIndex)
            {
                if (char.IsHighSurrogate(plain[chars]) && chars + 1 < plain.Length
                    && char.IsLowSurrogate(plain[chars + 1]))
                {
                    chars += 2;
                }
                else
                {
                    chars++;
                }
                elements++;
            }
            return chars;
        }
    }
}

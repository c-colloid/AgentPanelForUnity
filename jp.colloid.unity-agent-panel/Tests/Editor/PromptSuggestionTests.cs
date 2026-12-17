using Colloid.AgentPanel.Core.Protocol;
using Colloid.AgentPanel.Integration;
using Colloid.AgentPanel.Model;
using Colloid.AgentPanel.UI;
using NUnit.Framework;

namespace Colloid.AgentPanel.Tests
{
    /// <summary>
    /// The suggested next prompt (design note 2026-12-14-prompt-
    /// suggestions.md): the CLI's "prompt_suggestion" line, the handshake
    /// option that asks for it, the hub's copy of it and the composer's
    /// placeholder + Tab.
    /// </summary>
    public class PromptSuggestionTests
    {
        // Measured against CLI 2.1.346 (uuid / session_id shortened).
        private const string SuggestionLine =
            "{\"type\":\"prompt_suggestion\",\"suggestion\":\"run it and show me the output\","
            + "\"uuid\":\"u-1\",\"session_id\":\"s-1\"}";

        [TearDown]
        public void TearDown()
        {
            AgentHub.ClearPromptSuggestion();
        }

        [Test]
        public void ParseLine_PromptSuggestion_CarriesTheText()
        {
            var msg = StreamJsonMessage.ParseLine(SuggestionLine, null) as PromptSuggestionMessage;

            Assert.IsNotNull(msg);
            Assert.AreEqual(InboundType.PromptSuggestion, msg.Type);
            Assert.AreEqual("run it and show me the output", msg.Suggestion);
        }

        [Test]
        public void ParseLine_EmptySuggestion_IsDropped()
        {
            Assert.IsNull(StreamJsonMessage.ParseLine(
                "{\"type\":\"prompt_suggestion\",\"suggestion\":\"  \"}", null));
            Assert.IsNull(StreamJsonMessage.ParseLine(
                "{\"type\":\"prompt_suggestion\"}", null));
        }

        [Test]
        public void Initialize_WithoutSuggestions_IsByteIdenticalToBefore()
        {
            Assert.AreEqual(OutboundMessages.Initialize("req_1"),
                OutboundMessages.Initialize("req_1", null, null, false));
            Assert.AreEqual(OutboundMessages.Initialize("req_1", "Write", "cb_1"),
                OutboundMessages.Initialize("req_1", "Write", "cb_1", false));
            StringAssert.DoesNotContain("promptSuggestions", OutboundMessages.Initialize("req_1"));
        }

        [Test]
        public void Initialize_WithSuggestions_AsksForThem_AlongsideTheHook()
        {
            string bare = OutboundMessages.Initialize("req_1", null, null, true);
            StringAssert.Contains("\"promptSuggestions\":true", bare);
            StringAssert.Contains("\"subtype\":\"initialize\"", bare);

            string withHook = OutboundMessages.Initialize("req_1", "Write", "cb_1", true);
            StringAssert.Contains("\"promptSuggestions\":true", withHook);
            StringAssert.Contains("\"hookCallbackIds\":[\"cb_1\"]", withHook);
        }

        [Test]
        public void Hub_KeepsTheSuggestion_AndDropsItWhenTheSettingIsOff()
        {
            PanelSettings settings = PanelStateStore.instance.Settings;
            bool saved = settings.promptSuggestions;
            try
            {
                settings.promptSuggestions = true;
                int changed = 0;
                System.Action onChanged = delegate { changed++; };
                AgentHub.Changed += onChanged;
                try
                {
                    AgentHub.ReceivePromptSuggestionForTests("add a test for it");
                    Assert.AreEqual("add a test for it", AgentHub.PromptSuggestion);
                    Assert.AreEqual(1, changed, "the transcript must redraw once");

                    AgentHub.ClearPromptSuggestion();
                    Assert.IsNull(AgentHub.PromptSuggestion);

                    settings.promptSuggestions = false;
                    AgentHub.ReceivePromptSuggestionForTests("ignored");
                    Assert.IsNull(AgentHub.PromptSuggestion,
                        "with the setting off a late line must not show");
                }
                finally
                {
                    AgentHub.Changed -= onChanged;
                }
            }
            finally
            {
                settings.promptSuggestions = saved;
            }
        }

        [Test]
        public void Composer_ShowsTheSuggestion_InTheEmptyField_AndTabTakesIt()
        {
            var composer = new ComposerView();
            composer.SetPromptSuggestion("run it and show me the output");

            Assert.AreEqual("run it and show me the output", composer.ShownPromptSuggestionForTests);
            StringAssert.Contains("run it and show me the output", composer.PlaceholderTextForTests);

            Assert.IsTrue(composer.AcceptPromptSuggestionForTests());
            Assert.AreEqual("run it and show me the output", composer.FieldTextForTests,
                "Tab puts the suggestion in the field; it is never sent by itself");
            Assert.IsNull(composer.ShownPromptSuggestionForTests,
                "once the field has text the suggestion is no longer offered");
            Assert.IsFalse(composer.AcceptPromptSuggestionForTests(),
                "a second Tab must be an ordinary Tab");
            composer.SetFieldTextForTests(string.Empty);
        }

        [Test]
        public void Composer_HidesTheSuggestion_WhileTheUserHasTyped_OrAPermissionWaits()
        {
            var composer = new ComposerView();
            composer.SetPromptSuggestion("run it");

            composer.SetFieldTextForTests("my own words");
            Assert.IsNull(composer.ShownPromptSuggestionForTests);
            Assert.IsFalse(composer.AcceptPromptSuggestionForTests());
            Assert.AreEqual("my own words", composer.FieldTextForTests);
            composer.SetFieldTextForTests(string.Empty);

            composer.SetPendingPermissionHint(true);
            Assert.IsNull(composer.ShownPromptSuggestionForTests);
            composer.SetPendingPermissionHint(false);
            Assert.AreEqual("run it", composer.ShownPromptSuggestionForTests);

            composer.SetPromptSuggestion(null);
            Assert.IsNull(composer.ShownPromptSuggestionForTests);
        }
    }
}

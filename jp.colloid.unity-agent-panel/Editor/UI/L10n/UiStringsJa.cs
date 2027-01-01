namespace Colloid.AgentPanel.UI
{
    /// <summary>
    /// Japanese catalog factory (docs/design-notes/2026-08-01-i18n.md #2).
    /// This is the one file GlyphAuditTests' ASCII-source-byte scan excludes
    /// (see that test's own comment) -- it is the single legitimate home for
    /// non-ASCII UI text in this package, and every string here still flows
    /// through the same CJK-font + FE0F-strip display chokepoints
    /// (AgentPanelWindow.ApplyCjkUiFont / IconLoader.StripVariationSelectors)
    /// as any other text once rendered, so nothing here bypasses those
    /// safeguards -- only the raw-source-byte restriction is lifted for this
    /// file specifically.
    ///
    /// Every argument below is passed by name and there are no defaults on
    /// the constructor it calls (see UiStrings' internal constructor doc
    /// comment) -- a field added to UiStrings without a matching named
    /// argument here is a compile error, not a silently-still-English
    /// string shown to a user who picked Japanese.
    /// </summary>
    internal static class UiStringsJa
    {
        /// <summary>
        /// Japanese endonym for the language-picker's "Japanese" option --
        /// deliberately ALWAYS shown in Japanese script regardless of the
        /// active UI language (the same convention "English" follows for
        /// its own option), so the option is recognizable to a reader of
        /// either language. Lives here (not on UiStrings) because it is not
        /// itself translated per active language; it is a fixed proper
        /// noun, and this is the one source file GlyphAuditTests' ASCII
        /// scan excludes.
        /// </summary>
        public const string JapaneseLanguageDisplayName = "日本語";

        public static UiStrings Create()
        {
            return new UiStrings(
                firstRunCliNotFoundTitle: "Claude Code CLI が見つかりません",
                firstRunCliNotFoundBody: "Agent Panel は Claude Code CLI をサブプロセスとして実行します。インストールするか、既存の実行ファイルをパネルに指定してください。",
                firstRunBrowseButton: "参照...",
                firstRunRedetectButton: "再検出",
                firstRunLoginTitle: "Claude にサインイン",
                firstRunLoginLead: "Claude Code CLI はインストール済みですが、サインインしていません。「ログイン」を押すと CLI のサインインフローが始まります。設定の「エージェント」カードが開き、ブラウザ用リンクと確認コードの入力欄が表示され、完了するとパネルは自動的に再接続します。",
                firstRunLoginAltFoldout: "別の方法:ターミナルからサインイン",
                firstRunLoginAltBody: "ターミナルで下記のコマンドを実行し、その中で /login コマンドを使用してください。完了したらここで「再確認」を押してください。",
                firstRunLoginBody2: "Claude Pro/Max または Console アカウントでのサインインを推奨します。このエディタの環境に"
                    + " ANTHROPIC_API_KEY があればそれも使われ、課金がそのキーに切り替わります。どちらで接続しているかは"
                    + " 設定 > エージェント で確認できます。",
                firstRunCheckAgainButton: "再確認",
                firstRunBrowseDialogTitle: "claude 実行ファイルを選択",
                bannerContinueButton: "続行",
                bannerReconnectButton: "再接続",
                bannerErroredText: "エージェントのプロセスが終了しました。",
                bannerInterruptedText: "直前のターンはスクリプトの再読み込みにより中断されました。",
                bannerReconnectingText: "前回のセッションに再接続しています...",
                bannerResumedText: "セッションを再開しました。",
                permWaitingInWindowText: "権限確認を待っています - ウィンドウに表示中",
                permShowHereButton: "ここに表示",
                permShowHereTooltip: "フローティングウィンドウを閉じてインラインで回答します",
                permChevronTooltip: "リクエストの詳細を表示/非表示します",
                permOpenWindowTooltip: "このリクエストをフローティングウィンドウで開きます",
                permTitleFmt: "{agent} が {0} を使用しようとしています",
                permTitleWithDescriptionFmt: "{agent} が {0} を使用しようとしています - {1}",
                permInlineTitleWithDescriptionFmt: "{0} - {1}",
                permAllowButton: "許可 (Y)",
                permAlwaysButtonLabel: "常に許可",
                permAlwaysTooltip: "常に許可します(範囲を選択)",
                permQueueDepthFmt: "あと {0} 件待機中",
                permDenyButton: "拒否 (N)",
                permDenyFieldTooltip: "{agent} に送る拒否理由(任意)",
                permKeyboardHint: "このカードにフォーカスがある間、Y で許可、N で拒否します。拒否の前に上の欄に代替案を入力すると、{agent} に伝わります。",
                permSetModeSuggestionFmt: "権限モードを設定: {0} ({1})",
                permTruncatedMoreLinesFmt: "...(他 {0} 行)",
                permQuestionTitleSingle: "{agent} から質問があります",
                permQuestionTitlePlural: "{agent} から複数の質問があります",
                permQuestionTabFallbackFmt: "Q{0}",
                permOtherOptionLabel: "その他...",
                permOtherPlaceholder: "自由に入力",
                permOtherFieldCaption: "自由回答",
                permDenyFieldCaption: "代わりの指示があれば入力(任意)",
                permSubmitButton: "送信",
                permSkipButton: "スキップ",
                permSkipTooltip: "回答せずに続行します",
                permWindowTitle: "{agent} - 権限リクエスト",
                ctxAttachSelectionButton: "+ 選択中",
                ctxAttachSelectionTooltip: "現在の Hierarchy/Project の選択をコンテキストとして添付します",
                ctxAttachSceneButton: "+ シーン",
                ctxAttachSceneTooltip: "アクティブなシーンの要約をコンテキストとして添付します",
                ctxSceneAttachedButton: "シーン添付済み",
                ctxFixErrorsButton: "{agent} に修正を依頼",
                ctxRemoveTooltip: "削除",
                ctxSelectionChipTitleFmt: "選択: {0}",
                ctxSceneChipLabelFmt: "シーン: {0}",
                ctxFixErrorsPrompt: "添付されているコンテキストに記載されている Unity コンソールのエラーを修正してください。それぞれの原因を調査し、修正を適用してください。",
                ctxConsoleErrorTitleSingle: "コンソールエラー (1件)",
                ctxConsoleErrorTitlePluralFmt: "コンソールエラー ({0}件)",
                ctxDefaultChipLabel: "(コンテキスト)",
                ctxPingTooltip: "クリックして Unity 内でピングします",
                ctxErrorSingle: "コンソールエラー 1件",
                ctxErrorPluralFmt: "コンソールエラー {0}件",
                ctxErrorDismissForNowTooltip:
                    "これらのエラーを今回だけ非表示にします。新しいエラーの発生やリロード後には再表示されます。恒久的に無視するにはメニューを使ってください。",
                ctxErrorMenuTooltip: "これらのエラーに対するその他の操作",
                ctxErrorIgnoreForeverMenuItem: "このエラーを今後無視",
                ctxErrorIgnoredNoticeSingle: "エラー 1件を無視しました。",
                ctxErrorIgnoredNoticePluralFmt: "エラー {0}件を無視しました。",
                ctxErrorIgnoreUndoButton: "元に戻す",
                ctxGameObjectTitleFmt: "GameObject: {0}",
                ctxObjectTitleTypeFirstFmt: "{0}: {1}",
                ctxUnnamedFallback: "(名前なし)",
                toolCardDefaultName: "ツール",
                historyTitle: "履歴",
                historyRefreshTooltip: "セッション一覧を更新します",
                historyEmptyMessage: "このプロジェクトの保存済みセッションはまだありません。",
                historyNoPreview: "(プレビューはありません)",
                historyCurrentBadge: "現在",
                historySwitchConfirmText: "このセッションに切り替えますか? 現在の会話は一時停止されます。",
                historyCancelButton: "キャンセル",
                historySwitchButton: "切り替え",
                historyRelativeJustNow: "たった今",
                historyRelativeOneMinuteAgo: "1分前",
                historyRelativeMinutesAgoFmt: "{0}分前",
                historyRelativeOneHourAgo: "1時間前",
                historyRelativeHoursAgoFmt: "{0}時間前",
                historyRelativeOneDayAgo: "1日前",
                historyRelativeDaysAgoFmt: "{0}日前",
                historyRelativeOneMonthAgo: "1か月前",
                historyRelativeMonthsAgoFmt: "{0}か月前",
                historyRelativeOneYearAgo: "1年前",
                historyRelativeYearsAgoFmt: "{0}年前",
                historySizeBytesFmt: "{0} B",
                historySizeKbFmt: "{0} KB",
                historySizeMbFmt: "{0} MB",
                historySearchPlaceholder: "セッションを検索",
                historySearchNoMatch: "検索条件に一致するセッションはありません。",
                historyGroupByLabel: "グループ",
                historyGroupByDate: "日付",
                historyGroupByScene: "シーン",
                historyGroupByProject: "プロジェクト",
                historyGroupByCustom: "カスタムグループ",
                historyShowArchivedLabel: "アーカイブを表示",
                historyGroupPinned: "ピン留め",
                historyGroupToday: "今日",
                historyGroupYesterday: "昨日",
                historyGroupLast7: "過去7日間",
                historyGroupLast30: "過去30日間",
                historyGroupOlder: "それ以前",
                historyGroupNoScene: "シーン未記録",
                historyGroupNoProject: "プロジェクト不明",
                historyGroupUngrouped: "未分類",
                historyShowMoreFmt: "さらに{0}件表示",
                historyMenuTooltip: "セッション操作",
                historyActionPin: "ピン留め",
                historyActionUnpin: "ピン留めを解除",
                historyActionRename: "名前を変更...",
                historyActionArchive: "アーカイブ",
                historyActionUnarchive: "アーカイブを解除",
                historyActionDelete: "削除...",
                historyActionGroupSubmenu: "グループへ移動",
                historyActionGroupNone: "(なし)",
                historyActionGroupNew: "新規グループ...",
                historyMenuGroupBack: "戻る",
                historyDeleteDisabledForeignTooltip:
                    "このトランスクリプトは別プロジェクトのものです。そのプロジェクトのパネルから削除してください。",
                historyActionOpen: "開く",
                historyOpenDisabledForeignTooltip:
                    "このセッションは別プロジェクトのものです。そのプロジェクトのパネルから開いてください。",
                historyDeleteDisabledLiveTooltip:
                    "この会話は現在実行中です。停止するか別の会話に切り替えてから削除してください。",
                historyRenamePlaceholder: "会話タイトル",
                historyRenameSaveButton: "保存",
                historyRenameResetButton: "既定に戻す",
                historyDeleteConfirmTextFmt:
                    "このセッションを削除しますか？ トランスクリプトは {0} へ退避され、手動で復元できます。",
                historyDeleteButton: "削除",
                historyDeleteFailed:
                    "トランスクリプトを退避できませんでした。他のプログラムが開いている可能性があります。",
                historyNewGroupPlaceholder: "グループ名",
                historyNewGroupCreate: "作成",
                historyForeignProjectNote:
                    "このセッションは別のUnityプロジェクトのものです。ここでは再開できません。",
                headerDefaultTitle: "新規セッション",
                statusModelUnknown: "-",
                headerModelPickerTooltip: "モデルを切り替えます",
                headerHistoryButton: "履歴",
                headerHistoryTooltip: "セッション履歴",
                headerCompactTooltip: "モデルと自動承認レベル",
                headerCompactModelItemFmt: "モデル: {0}...",
                headerCompactAutoApproveItemFmt: "自動承認: {0}...",
                headerNewSessionTooltip: "新しいセッションを開始します",
                headerSettingsTooltip: "設定",
                headerReconnectTooltip: "{agent} プロセスが終了しました -- クリックして再接続します",
                headerModelPickerConnectFirst: "接続後にモデルを選択できます",
                headerModelOptionWithDescriptionFmt: "{0} ({1})",
                autoApproveLevelAsk: "毎回確認する",
                autoApproveLevelReadOnly: "読み取りのみ自動",
                autoApproveLevelUndoable: "元に戻せる操作まで自動",
                autoApproveLevelAllUnityOps: "Unity操作は全部自動",
                autoApproveLevelAllTools: "全ツール自動(Bash・編集・MCP)",
                autoApproveShortAllTools: "全ツール",
                autoApproveConfirmAllToolsTitle: "すべてのツールを自動承認しますか？",
                autoApproveConfirmAllToolsBody:
                    "シェルコマンド、ファイル編集、Web アクセス、Unity 操作、他の MCP サーバなど、すべての許可要求が"
                    + "確認なしで承認されます。エージェントからの質問(AskUserQuestion)だけは引き続き回答を待ちます。"
                    + "スクリプト検証ゲートによる .cs 直接書込のブロックは有効なままです。"
                    + "設定は即時に反映され、待機中の要求にも適用されます。",
                autoApproveShortAsk: "確認",
                autoApproveShortReadOnly: "読取",
                autoApproveShortUndoable: "戻せる",
                autoApproveShortAllUnityOps: "全操作",
                autoApproveMenuTitle: "自動承認レベル",
                headerAutoApproveTooltipFmt:
                    "自動承認: {0}。クリックで変更でき、待機中の許可申請にも即座に適用されます。"
                    + "シェルコマンドとファイル編集は、「自動」と「全ツール自動」以外のレベルでは必ず確認します。",
                autoApproveConfirmAllTitle: "Unity操作をすべて自動承認しますか？",
                autoApproveConfirmAllBody:
                    "エージェントが要求するすべてのUnity操作が確認なしで実行されます。"
                    + "Ctrl+Zで取り消せない操作も含まれます。ターン終了時の警告は事後通知となり、"
                    + "事前に止める機会はありません。待機中の許可申請にも即座に適用されます。",
                autoApproveConfirmAllConfirmButton: "すべて自動承認する",
                autoApproveConfirmAllCancelButton: "キャンセル",
                hubAutoContinuePendingWillContinue:
                    "このターンでステージ済みスクリプトをコミットしました。まもなくUnityがコンパイルして"
                    + "ドメインリロードします。完了後、パネルがコンパイル結果を添えた継続ターンを"
                    + "自動送信します。",
                hubAutoContinuePendingOff:
                    "このターンでステージ済みスクリプトをコミットしました。まもなくUnityがコンパイルして"
                    + "ドメインリロードします。パネルは自動的に再接続しますが、設定の「コンパイル後に"
                    + "自動継続する」がOFFのため、完了後は再度指示を送ってください。",
                hubAutoContinueResuming:
                    "自動継続: スクリプトコミットによるコンパイルとリロードの後、「続きを実行」を送信しました。",
                hubCompactedManualFmt:
                    "/compact でコンテキストを圧縮しました(圧縮前 {0} トークン)。ここより上の会話は、モデルにとっては要約になっています。",
                hubCompactedManual:
                    "/compact でコンテキストを圧縮しました。ここより上の会話は、モデルにとっては要約になっています。",
                hubCompactedAutoFmt:
                    "コンテキストウィンドウの残りが少なくなったため、CLI が自動的に圧縮しました(圧縮前 {0} トークン)。"
                    + "ここより上の会話は、モデルにとっては要約になっています。",
                hubCompactedAuto:
                    "コンテキストウィンドウの残りが少なくなったため、CLI が自動的に圧縮しました。"
                    + "ここより上の会話は、モデルにとっては要約になっています。",
                hubMcpNoSession:
                    "まだエージェントに接続していません。MCP サーバーは CLI の起動後に報告されるので、先に何か送信してから /mcp を実行してください。",
                hubMcpNoServers: "このセッションに MCP サーバーはありません。",
                hubMcpSummaryFmt: "MCP サーバー {0} 件: 接続済み {1}、失敗 {2}、その他 {3}",
                hubMcpServerLineFmt: "- {0}: {1}(ツール {2} 個)",
                hubMcpServerLineNoToolsFmt: "- {0}: {1}",
                hubMcpStatusConnected: "接続済み",
                hubMcpStatusFailed: "接続失敗",
                hubMcpStatusPending: "接続中",
                hubMcpStatusNeedsAuth: "認証が必要",
                hubMcpStatusUnknown: "不明",
                hubMcpReconnectRequestedFmt: "MCP サーバー {0} に再接続しています...",
                hubMcpReconnectedFmt: "MCP サーバー {0} に再接続しました。",
                hubMcpReconnectFailedFmt: "MCP サーバー {0} に再接続できませんでした: {1}",
                mcpCardReconnect: "再接続",
                mcpCardReconnectTooltip: "この MCP サーバーへの再接続を CLI に依頼します",
                mcpCardReconnectOfflineTooltip: "エージェント未接続です。CLI の起動後に再接続できます",
                mcpCardToolCountFmt: "(ツール {0} 個)",
                mcpCardToolsFoldout: "ツール",
                mcpCardNeedsAuthHint: "認証はターミナルで行います(そこで /mcp)。",
                mcpCardAddServer: "サーバーを追加...",
                mcpCardAddServerTooltip: "設定 > MCP サーバーを開きます。追加したサーバーは次の接続から使われます",
                mcpCardAuthTerminal: "ターミナルを開く",
                mcpCardAuthTerminalTooltip: "このパネルの MCP サーバー設定で Claude Code をターミナルに開きます。そこで /mcp から認証し、戻ってから「再接続」してください",
                hubMcpTerminalOpenedNote: "Claude Code のターミナルを開きました。そこで /mcp から認証し、こちらで「再接続」を押してください。",
                hubMcpTerminalNoCli: "Claude Code CLI が見つからないため、ターミナルを開けませんでした。",
                hubMcpTerminalFailedFmt: "ターミナルを開けませんでした: {0}",
                settingsSectionMcpServers: "MCP サーバー",
                settingsMcpServersHint: "エージェントに使わせる自分の MCP サーバー。変更は次の接続から反映されます。",
                settingsMcpServersTooltip:
                    "パネルは Claude Code を、ここに並べたサーバーと Unity 操作サーバーだけで起動します。"
                    + "Claude Code 自身の MCP 設定ファイルは読みません。そこからコピーするには「取り込む」を使ってください。",
                settingsAddMcpServerButton: "+ サーバーを追加",
                settingsImportMcpServersButton: "Claude Code から取り込む",
                settingsImportMcpServersTooltip:
                    "~/.claude.json(ユーザーとこのプロジェクト)とプロジェクトの .mcp.json にあって、まだ一覧に無いサーバーをコピーします",
                settingsImportMcpServersResultFmt: "{0} 件のサーバーを取り込みました。",
                settingsImportMcpServersNoneFound: "Claude Code の設定に新しいサーバーはありませんでした。",
                settingsOpenMcpTerminalButton: "/mcp 用にターミナルを開く",
                settingsOpenMcpTerminalTooltip:
                    "このサーバー一覧で Claude Code をターミナルに開きます。パネルからできない /mcp の操作(OAuth 認証)に使います",
                settingsMcpServerEnabledTooltip: "オフにすると項目を残したまま接続から外します",
                settingsMcpServerNameTooltip: "エージェントから見えるサーバー名(ツールは mcp__<名前>__<ツール> になります)",
                settingsMcpServerTransportTooltip: "stdio はローカルのコマンドを実行、http と sse は URL に接続します",
                settingsMcpServerCommandLabel: "コマンド",
                settingsMcpServerCommandTooltip: "実行ファイル(npx、node、python、またはフルパス)",
                settingsMcpServerArgsLabel: "引数",
                settingsMcpServerArgsTooltip: "1 行に 1 つ",
                settingsMcpServerEnvLabel: "環境変数",
                settingsMcpServerEnvTooltip: "1 行に 1 つ、KEY=VALUE の形",
                settingsMcpServerUrlLabel: "URL",
                settingsMcpServerUrlTooltip: "サーバーのエンドポイント(https://... または http://localhost:...)",
                settingsMcpServerHeadersLabel: "ヘッダー",
                settingsMcpServerHeadersTooltip: "1 行に 1 つ、「名前: 値」の形(例: Authorization: Bearer ...)",
                settingsMcpServerRemoveButton: "削除",
                settingsMcpServerIncompleteHint: "使うには名前と、コマンド(stdio)または URL(http / sse)が必要です。",
                hubAutoContinueSendAbandonedFmt:
                    "自動継続: 待機していた継続メッセージを送信できず({0})、破棄しました。"
                    + "何も送信されていません。続きは手動で指示してください。",
                hubAutoContinueInterruptedResuming:
                    "自動継続: ドメインリロードで中断されたターンに「続きを実行」を送信しました。",
                hubReloadDroppedPermissionFmt:
                    "{0} の許可要求はドメインリロードで破棄されました。許可も拒否もされておらず、ツールは実行されていません。"
                    + "必要であればエージェントが改めて要求します。",
                hubSessionCacheUnreadable:
                    "保存済みの会話ログを読み込めなかったため(他のプログラムがファイルをロックしています)、"
                    + "空の会話を表示しています。失われたものはありません。ファイルを保護するため保存を一時停止しており、"
                    + "次のドメインリロードで会話ログは元に戻ります。会話自体にも影響はなく、エージェントは文脈をすべて保持しています。",
                settingsUloopSectionTitle: "uLoop連携",
                settingsUloopStatusMissing: "未導入",
                settingsUloopRemoveCancel: "キャンセル",
                settingsUloopRemovePathsTooltipFmt:
                    "{0} を編集します。編集前のコピーを {1} に保存します。",
                settingsUloopRemoveDiffFoldout: "変更内容を表示",
                settingsUnityPluginSectionTitle: "Unity 公式プラグイン",
                settingsUnityPluginStatusCliUnavailable: "Claude Code CLI が見つからないため、プラグインの状態は不明です。",
                settingsUnityPluginStatusNotInstalled: "未導入です。",
                settingsUnityPluginStatusDisabled: "導入済みですが無効化されています。ターミナルで有効化してください: claude plugin enable unity@unity-agent-plugin",
                settingsUnityPluginStatusInstalledFmt: "導入済み(v{0})。新規チャットごとに読み込まれ、スキルは /unity:... として現れます。",
                settingsUnityPluginStatusEnabledNotLoadedFmt: "導入済み(v{0})ですが、現在のチャットは読み込んでいません。新規チャットを開始してください。",
                settingsUnityPluginStatusLoadedFmt: "現在のチャットで読み込み済み(v{0})。スキルは /unity:... として現れます。",
                settingsUnityPluginStatusLoadErrorFmt: "読み込みに失敗しました: {0}",
                settingsUnityPluginInstallButton: "プラグインを導入",
                settingsUnityPluginInstallConfirmTitle: "Claude Code のユーザー設定に Unity 公式プラグインを追加します。",
                settingsUnityPluginCaveatScope: "ユーザースコープ(~/.claude)に導入されるため、他プロジェクトの Claude Code にも効きます。",
                settingsUnityPluginCaveatUnity6: "プラグインのスキルは Unity 6 以降が前提です。それより古い Unity では当てはまらない指針があります。",
                settingsUnityPluginInstallApply: "導入",
                settingsUnityPluginInstallCancel: "キャンセル",
                settingsUnityPluginInstallingFmt: "導入中... {0}秒(マーケットプレイス登録の後にプラグインを導入。実測は約 5 秒)",
                settingsUnityPluginInstalled: "導入しました。新規チャットから読み込まれます。現在のチャットには効きません。",
                settingsUnityPluginInstallFailedFmt: "{0}に失敗しました(終了コード {1})。{2}",
                settingsUnityPluginStageMarketplace: "マーケットプレイス登録",
                settingsUnityPluginStageInstall: "プラグイン導入",
                settingsUnityPluginInstallStalled: "数分経っても確認できません。ターミナルで確認してください: claude plugin list",
                settingsUnityPluginDetailsFoldout: "詳細",
                settingsUnityPluginDetailsBody: "提供元は Unity Technologies、ライセンスは Unity Companion License。本パッケージには同梱せず、Claude Code CLI が導入します。削除はターミナルで: claude plugin uninstall unity@unity-agent-plugin",
                settingsUnityPluginRepoLabel: "リポジトリ",
                settingsUnityPluginSteeringLabel: "Claude に公式スキルの使い分けを指示する",
                settingsUnityPluginSteeringTooltip: "システムプロンプトに短い注記を足します: UI・パッケージ・検索は /unity: スキルへ、Editor 操作はパネル自身のツールに留め、古い Unity では Unity 6 限定の指針を飛ばす。次のチャットから反映されます。",
                settingsBundledSkillsEnabledLabel: "同梱スキルをこのプロジェクトに配置する",
                settingsBundledSkillsEnabledTooltip: "スキルを同梱するパッケージ(Agent Panel Pro: モデリング手順)が、プロジェクト直下の .claude/skills/ と .agents/skills/ にそれを書き出します。Claude Code と、Agent Skills の共通配置を読むエージェント(Codex、Gemini CLI など)が、該当する作業のときに手順全体を読み込みます。編集したコピーは上書きしません(消せば同梱版に戻ります)。次にスキルが参照されたときから効き、再接続は不要です。",
                settingsUloopCaveatVcc:
                    "このプロジェクトは VCC/VPM 管理下です(vpm-manifest.json を検出)。"
                    + "ここでの変更は VCC に上書き・巻き戻される可能性があるため、VCC 側での導入を推奨します。",
                settingsUloopCaveatManifestUnreadable:
                    "manifest.json を読み取れないため、変更内容を安全に提示できません。",
                settingsAutoContinueLabel: "コンパイル後に自動継続する",
                settingsAutoContinueHelp:
                    "既定 ON。エージェント自身のスクリプト変更でリロードが起きたとき、継続ターンを自動送信します。会話ログには必ず明示されます。",
                settingsAutoContinueTooltip:
                    "回数の上限はなく、エージェントがコミットをやめるか、CLI の再接続が停止するか、停止ボタンを押すまで続きます。エージェント自身のスクリプト変更でコンパイルとドメインリロードが発生した場合に、コンパイル結果を添えた継続ターンを送り、作業がそこで止まらないようにします。エージェント自身の .cs/.asmdef 変更に起因する場合のみで、無通知の裏ターンは行わず、必ず会話ログに残ります。継続ターンがさらにスクリプトをコミットした場合も、そのリロード後に再び継続するので、書く→コンパイル→直す のループを無人で回せます。止まるのは、エージェントがコミットをやめたとき、CLI プロセスが繰り返し落ちて再接続が停止したとき、停止ボタンを押したときです。",
                settingsAutoContinueInterruptedLabel: "中断後に自動継続する",
                settingsAutoContinueInterruptedHelp:
                    "既定 ON。リロードやPlayモードでターンが中断されたとき、「続きを実行」を自動送信します。",
                settingsAutoContinueInterruptedTooltip:
                    "エージェント起因ではないドメインリロード(スクリプトを保存してエディタに戻った、手動で再コンパイルした、Playモードに入った等)で実行中のターンが中断された場合、パネルはセッションを再接続したうえで、バナーの [続きを実行] ボタンと同じメッセージをクリックを待たずに送信します。回数の上限はなく、CLI の連続終了で接続が停止しているときと、ユーザーが停止したときだけ止まります。送信は必ず会話ログに残ります。",
                settingsPlayModeReloadOnHint:
                    "このプロジェクトは Play 開始時にドメインをリロードするため、Play を押すと実行中のターンが中断されます。",
                settingsPlayModeReloadOffHint:
                    "このプロジェクトは Play 開始時にドメインを保持する設定(Reload Domain オフ)のため、Play でターンは中断されません。",
                settingsPlayModeReloadTooltip:
                    "Project Settings > Editor > Enter Play Mode Settings の現在値です。\"Reload Domain\" がオン(Unity の既定)だと Play 開始時にドメインリロードが起き、パネルは CLI を kill して再開するため実行中のターンが中断されます(Play 終了時はリロードしません)。Reload Domain をオフにすると Play をまたいでターンが継続しますが、static 状態がリセットされないことにプロジェクトが耐えられる場合に限ります。スクリプトの再コンパイルによるリロードはこの設定に関係なく起きます。パネルがこの設定を勝手に変えることはありません。",
                settingsPlayModeOpenProjectSettingsButton: "Project Settings > Editor を開く",
                settingsAutoApproveLabel: "自動承認レベル",
                settingsAutoApproveMovedHint:
                    "自動承認レベルは「会話」セクションの権限モードの隣で設定します。",
                settingsAutoApproveMovedTooltip:
                    "このパネル独自の Unity ツールをどこまで確認なしで実行するかを決める設定のため、他の権限関連の設定と同じ場所に置いています。",
                settingsAutoApproveHelp:
                    "「自動」は Claude Code の安全性チェックに判断を任せるので、カードはほとんど出ません。ほかは決まった範囲だけを自動承認します。",
                settingsAutoApproveTooltip:
                    "自動(既定): Claude Code の安全性チェックがすべての操作を審査し、安全なものは実行し、危険なものは止めます。判断は完璧ではありません。Claude Code 以外のエージェントでは「元に戻せる操作まで自動」と同じ動作です。\n\n確認 / 読み取りのみ / 元に戻せる操作 / Unity操作は全部: このパネル独自の Unity ツールだけが対象です。シェル・ファイル編集・他の MCP サーバはカードが出ます。\n\n全ツール自動: エージェントからの質問(AskUserQuestion)と、C# コードの実行・書き換えを行うツールを除き、審査なしですべて承認します。\n\nスクリプト検証ゲートと、Undo で戻せない操作を実行した際のターン末の警告は、どのレベルでも有効です。",
                toolCardSectionInput: "入力",
                toolCardSectionResult: "結果",
                toolCardSectionError: "エラー",
                toolCardSectionChanges: "変更内容",
                toolCardMoreLinesFmt: "… あと {0} 行(コピーで全文)",
                toolCardMoreCharsFmt: "… あと {0} 文字(コピーで全文)",
                toolCardDurationSecondsFmt: "{0}秒",
                toolGroupCountFmt: "ツール {0}件",
                toolGroupCountWithDurationFmt: "ツール {0}件 ({1})",
                chatRoleUser: "あなた",
                chatRoleAssistant: "{agent}",
                chatDefaultAttachTitle: "添付コンテキスト",
                chatMenuCopySelection: "選択をコピー",
                chatMenuCopyMessage: "メッセージをコピー",
                chatMenuAskAboutSelection: "選択部分について質問",
                chatThinkingStreaming: "思考中...",
                chatThinkingDone: "思考",
                chatThinkingIndicatorStreaming: "思考中...",
                chatThinkingIndicatorStreamingTokensFmt: "思考中... (~{0}トークン)",
                chatThinkingIndicatorDone: "思考済み",
                chatThinkingIndicatorDoneTokensFmt: "思考済み (~{0}トークン)",
                chatJumpToLatestButton: "最新",
                chatCompactingIndicator:
                    "コンテキストを圧縮しています... モデルがここまでの会話を要約中です。しばらく時間がかかることがあります。",
                statusDisconnected: "切断",
                statusCliNotFound: "CLI が見つかりません",
                statusConnecting: "接続中...",
                statusConnectingSlow: "接続中...(通常より時間がかかっています)",
                statusIdle: "待機中",
                statusResponding: "応答中...",
                statusCompacting: "コンテキスト圧縮中...",
                statusRunningTool: "ツール実行中...",
                statusWaitingPermission: "権限確認待ち",
                statusError: "エラー",
                statusApplyingSettings: "設定を適用しています...",
                statusContextPercentFmt: "{0}%",
                statusContextWarnTooltip: "コンテキストウィンドウの残りが少なくなっています。CLI がまもなく自動圧縮する可能性があります。",
                statusContextCompactedLabel: "圧縮済み",
                statusContextCompactedTooltip: "コンテキストを圧縮した直後です。次のターンが完了するとメーターは実際の値に戻ります。",
                statusUsageZeroTokens: "0トークン",
                statusUsageTokensFmt: "{0}トークン",
                statusUsageTokensWithCostFmt: "{0}トークン - ${1}",
                statusUsagePopoverTitle: "このセッションの使用状況",
                statusUsagePopoverEmpty: "まだ完了したターンがありません。",
                statusUsagePopoverBreakdownPending:
                    "合計はセッションキャッシュから復元済みです。モデル別の内訳は、次のターン完了後に表示されます。",
                statusUsagePopoverLineFmt: "入力 {0} - 出力 {1} - キャッシュ {2}",
                statusUsagePopoverCostSuffixFmt: "{0} - ${1}",
                statusUsagePopoverContextFmt: "コンテキスト: {1} 中 {0}%",
                emptyTitle: "Agent Panel for Unity",
                emptySubtitle: "このプロジェクトについて何でも {agent} に聞いてください。",
                emptySuggestionProject: "このプロジェクトの構成を説明して",
                emptySuggestionScene: "開いているシーンの構造を要約して",
                emptySuggestionErrors: "コンソールのエラーを修正して",
                emptySuggestionSelection: "選択中のオブジェクトを説明して",
                composerQuickButton: "クイック",
                composerQuickTooltip: "クイックアクションを挿入します",
                composerAttachButton: "+",
                composerAttachTooltip: "画像を添付: ファイル、または今の Scene/Game ビュー",
                composerImageOnlyDisplay: "(画像)",
                attachMenuImageFile: "画像ファイル...",
                attachMenuSceneView: "Scene ビュー",
                attachMenuGameView: "Game ビュー",
                attachMenuSceneViewWindow: "Scene ビュー(表示のまま)",
                attachImageRemoveTooltip: "この画像を外す",
                attachImageErrorTitle: "画像の添付",
                attachImageErrorOk: "OK",
                attachImageUnsupportedFmt: "{0}: 添付できるのは PNG と JPEG だけです。",
                attachImageMissingFmt: "ファイルが見つかりません: {0}",
                attachImageLoadFailedFmt: "{0} を画像として読めませんでした({1})。",
                attachImageTooLargeFmt: "{0} は符号化後 {1} MB で、上限 {2} MB を超えています。",
                attachImageTooManyFmt: "1 メッセージに添付できる画像は {0} 枚までです。",
                attachMenuClipboard: "クリップボードの画像を貼り付け",
                attachClipboardEmpty: "クリップボードに画像がありません。",
                attachClipboardFailedFmt: "クリップボードの画像を読み取れませんでした({0})。",
                chatImageOpenTooltip: "画像を開く",
                chatImageMissing: "(画像ファイルは既にありません)",
                chatImageDefaultCaption: "画像",
                composerSendButton: "送信",
                composerStopButton: "停止",
                composerNoQuickActionsMenuItem: "クイックアクションがまだありません(設定で追加してください)",
                composerQuickActionUntitled: "(無題)",
                composerPlaceholderCtrlEnter: "{agent} に聞く... (Ctrl+Enter で送信)",
                composerPlaceholderEnter: "{agent} に聞く... (Enter で送信、Shift+Enter で改行)",
                composerPlaceholderPermissionPending: "代わりの指示をここに書いて「拒否」を押してください...",
                composerHintCompiling: "Unity がコンパイル中です。メッセージはキューに入れられます。",
                composerHintQueuedFmt: "{0}件のメッセージがキューにあります",
                composerHintEscToStop: "Esc で停止",
                composerHintTurnSendAndStop: "Enter で実行中のターンに送信 / Esc で停止",
                composerSendTooltip: "メッセージを送信",
                composerStopTooltip: "現在の応答を停止",
                composerSlashHint: "↑↓ で選択、Tab で補完、Enter で送信",
                composerSlashNoMatch: "一致するコマンドがありません",
                slashCompactDescription: "ここまでの会話を要約してコンテキストを空けます(任意: 要約の指示)",
                slashClearDescription: "新しいチャットを開始します(「新規チャット」ボタンと同じ)",
                slashMcpDescription: "このセッションの MCP サーバーと接続状態を表示します",
                subagentDefaultType: "サブエージェント",
                subagentDefaultDescription: "サブエージェント",
                subagentBackgroundBadge: "バックグラウンド",
                subagentDropNoteFmt: "{0}件の過去のステップは省略されています",
                subagentProgressToolFmt: "{0} ({1})",
                subagentProgressTokensFmt: "{0} -- {1}トークン",
                subagentProgressWorking: "実行中...",
                subagentProgressStepsFmt: "{0} -- {1}ステップ",
                subagentProgressUpdatedAgoFmt: "{0} -- {1}秒前に更新",
                settingsTitle: "設定",
                settingsGroupConversation: "エージェント",
                settingsGroupDisplay: "パネル",
                settingsGroupUnity: "Unity 連携",
                settingsGroupConnection: "接続",
                settingsCliPathLabel: "実行ファイルのパス",
                settingsCliPathHint:
                    "空欄で自動検出します。",
                settingsCliPathTooltip:
                    "次回の再接続後に適用されます。すぐに適用するには下の「今すぐ再接続」を使ってください。",
                settingsReconnectNowButton: "今すぐ再接続",
                settingsCliResolvedFmt: "解決結果: {0}",
                settingsCliNotFoundFmt: "見つかりません。確認したパス: {0}",
                settingsReconnectPendingHint: "一部の変更は次回の再接続後に適用されます。",
                settingsReconnectPendingPill: "保留中",
                settingsReconnectPendingHintDeferred: "現在のターンが終了すると自動的に適用されます。",
                settingsReconnectPendingPillDeferred: "ターン終了後に適用",
                settingsSectionConversation: "会話",
                settingsPermissionModeLabel: "権限モード",
                settingsPermissionModeTooltip:
                    "{agent} が接続中であればすぐに適用され、次回のセッションにも引き継がれます。",
                settingsCtrlEnterLabel: "Ctrl+Enter で送信",
                settingsCtrlEnterHint:
                    "オフの場合、Enter で送信、Shift+Enter で改行します(IME に配慮した既定動作)。",
                settingsCtrlEnterTooltip:
                    "すぐに適用されます。",
                settingsAllowedToolsLabel: "許可するツール",
                settingsAllowedToolsHint:
                    "1行に1つのツールを指定します(例: Bash(git:*))。空の場合は制限なしです。",
                settingsAllowedToolsTooltip:
                    "次回の再接続後に適用されます。",
                settingsDisallowedToolsLabel: "禁止するツール",
                settingsDisallowedToolsTooltip:
                    "次回の再接続後に適用されます。",
                settingsDangerZoneTitle: "危険な設定",
                settingsDangerZoneWarning: "権限確認をスキップすると、{agent} はこのマシン上で確認なしに読み書き・実行を何でも行えるようになります -- ファイルの削除、任意のシェルコマンドの実行、ソフトウェアのインストールを含みます。失っても構わない使い捨てのサンドボックスプロジェクトでのみ有効にしてください。既定ではオフであり、ここで明示的にオンにしない限りオフのままです。",
                settingsDangerZoneToggle: "すべての権限確認をスキップ(危険)",
                settingsDangerZoneTooltip:
                    "次回の再接続後に適用されます。",
                settingsSectionCustomInstructions: "カスタム指示",
                settingsCustomInstructionsHint:
                    "毎ターン {agent} のシステムプロンプトに追記されます。",
                settingsCustomInstructionsTooltip:
                    "--append-system-prompt として渡されます。「常に日本語で返答する」のような、このプロジェクト固有の約束事を書く場所です。",
                settingsSectionDisplay: "表示",
                settingsShowThinkingLabel: "思考ブロックを表示",
                settingsShowThinkingTooltip:
                    "表示/非表示の切り替え自体はすぐに適用されます。Claude Code で空のブロックではなく実際の思考本文を表示するには CLI v2.1.218 以降が必要で、自動的な短い再接続を経て有効になります。ACP エージェントの思考はそのまま逐次表示されます。",
                settingsExpandSubagentLabel: "サブエージェントカードを既定で展開",
                settingsExpandSubagentHint: "まだ手動で展開/折りたたみを行っていないサブエージェントカードにのみ影響します。",
                settingsShowCostLabel: "USD でコストを表示",
                settingsShowCostHint:
                    "OFF のときはトークン数のみ表示します。サブスクリプション認証では金額に意味がないため有用です。",
                settingsSectionQuickActions: "クイックアクション",
                settingsQuickActionsHint:
                    "再利用できるプロンプトの定型です。選んでも本文が入力欄に入るだけで、自動送信はしません。",
                settingsQuickActionsTooltip:
                    "空の状態の提案の先頭と、入力欄のクイックメニューに表示されます。選ぶとプロンプトが入力欄に挿入されるので、送信前に編集できます。",
                settingsAddQuickActionButton: "+ クイックアクションを追加",
                settingsQuickActionLabelTooltip: "ラベル",
                settingsQuickActionPromptTooltip: "プロンプト",
                settingsQuickActionRemoveButton: "削除",
                settingsQuickActionNewDefaultLabel: "新しいアクション",
                settingsSectionNotifications: "通知",
                settingsNotificationsHint: "ビープ音は Agent Panel ウィンドウがフォーカスされていないときのみ鳴ります。",
                settingsPermissionBeepLabel: "権限リクエスト時にビープ音を鳴らす",
                settingsTurnCompleteBeepLabel: "ターン完了時にビープ音を鳴らす",
                settingsSectionConsoleErrors: "コンソールエラー",
                settingsConsoleErrorsHint: "エラーチップの × で消したエラーは恒久的に無視されます。ここで管理できます。",
                settingsConsoleErrorsTooltip:
                    "Console がエラーを捕捉するとコンテキストバーにチップが表示されます。チップの × を押すと、"
                    + "そのとき表示中のエラー全件が（メッセージ完全一致で）このプロジェクトに記録され、以後は"
                    + "チップにも Claude への「修正」プロンプトにも含まれず、エディタを再起動しても隠れたままです。"
                    + "ここで削除するとすぐに再表示されるようになります。",
                settingsIgnoredErrorPatternsLabel: "無視パターン",
                settingsIgnoredErrorPatternsHint: "1行に1つ: その文字列を含むコンソールエラーを無視します。",
                settingsIgnoredErrorPatternsTooltip:
                    "単純な部分一致で、1行に1パターンです（正規表現は使えません）。毎回少しずつ文言が変わる"
                    + "SDK・拡張のエラーは × の完全一致では捕まえられないので、こちらを使ってください。"
                    + "編集は即座に反映されます。",
                settingsIgnoredErrorsClearAllButton: "無視リストを全解除",
                settingsIgnoredErrorRemoveButton: "解除",
                settingsSectionAppearance: "外観",
                settingsFontSizeLabel: "フォントサイズ",
                settingsFontSizeTooltip:
                    "開いているすべてのパネルウィンドウにすぐに適用されます。",
                settingsFontSizeValueFmt: "{0}px",
                settingsCjkToggleLabel: "CJK対応フォントを優先する",
                settingsCjkDiagnosticNone: "このマシンでは一致する CJK フォントが見つかりませんでした。このトグルの状態に関わらずエディタの既定フォントが使用されます。",
                settingsCjkDiagnosticDetectedFmt: "検出されたフォント: {0}",
                settingsCjkDiagnosticViaFontFixFmt: "検出されたフォント: {0}(UITK Font Fix 経由)",
                settingsSectionDiagnostics: "CLI の出力(stderr)",
                settingsDiagnosticsHint: "最近の CLI の stderr 出力です(このエディタセッション限定。ディスクには保存されません)。",
                settingsCopyButton: "コピー",
                settingsClearButton: "クリア",
                settingsDiagnosticsEmpty: "(stderr 出力はまだありません)",
                settingsPackageVersionFmt: "パッケージバージョン: {0}",
                settingsPackageVersionUnknown: "不明",
                settingsCliVersionFmt: "CLI バージョン: {0}",
                settingsCliVersionNotConnected: "未接続",
                settingsOpenChangelogButton: "CHANGELOG を開く",
                settingsOpenGitHubButton: "GitHub で開く",
                settingsLanguageLabel: "言語",
                settingsLanguageTooltip:
                    "すぐに適用され、開いているパネルウィンドウは再構築されます。",
                settingsLanguageOptionAuto: "自動",
                hubWindowTitle: "Agent Panel",
                hubPermissionPendingTooltip: "{agent} が権限の判断を待っています",
                navBackButtonLabel: "チャット",
                navBackButtonTooltip: "チャットに戻る",
                markdownCodeDefaultLang: "コード",
                markdownCodeCopyButton: "コピー",
                dragDropOverlayLabel: "ドロップして添付",
                ctxSelectionExtraSuffixFmt: " (他{0}件)",
                ctxSelectionSummaryHeaderSingularFmt: "エディタの選択(1個のオブジェクト):",
                ctxSelectionSummaryHeaderPluralFmt: "エディタの選択({0}個のオブジェクト):",
                ctxSelectionMoreObjectsFmt: "(他{0}個のオブジェクトは表示されていません)",
                ctxSelectionAssetFmt: "アセット: {0} ({1})",
                ctxSelectionGenericFmt: "{0} ({1})",
                ctxSceneUntitledFallback: "(無題)",
                ctxSelectionSceneLabelFmt: "シーン: {0}",
                ctxSelectionActiveLabelFmt: "アクティブ: {0}",
                ctxSelectionYes: "はい",
                ctxSelectionNo: "いいえ",
                ctxSelectionInactiveInHierarchy: " (Hierarchy内で非アクティブ)",
                ctxSelectionComponentsLabel: "コンポーネント: ",
                ctxSelectionMissingScript: "(スクリプトが見つかりません)",
                ctxSelectionMoreComponentsFmt: "、他{0}個",
                ctxSceneSummaryHeaderFmt: "アクティブシーン: {0}",
                ctxSceneSummaryPathFmt: " ({0})",
                ctxSceneLoadedLabelFmt: "読み込み済み: {0}",
                ctxSceneRootObjectsLabelFmt: "ルートオブジェクト: {0}",
                ctxSceneRootInactiveSuffix: " (非アクティブ)",
                ctxSceneMoreRootsFmt: "...他{0}個のルートオブジェクトがあります。",
                ctxErrorsDigestHeaderFmt: "Unity コンソールエラー({0}件、重複除く):",
                ctxErrorsDigestEntryFmt: "[{0}] {1}",
                ctxErrorsDigestOccurrencesFmt: " (x{0})",
                ctxErrorsDigestLocationFmt: "場所: {0}",
                ctxErrorsDigestMoreFmt: "...他{0}件のエラーがあります。",
                hubProcessDiedReconnectingFmt: "エージェントのプロセスが終了しました({0})。再接続しています...",
                hubProcessDiedSuspendedFmt: "エージェントのプロセスが繰り返し終了しました({0})。自動再接続を停止しました。CLI のログイン状態を確認し、「再接続」を押してください。",
                hubTurnStalledNote: "CLI から10分間応答がなかったため、このターンを終了しました。",
                hubCliErrorFmt: "CLI エラー: {0}",
                hubSyntheticResponse: "合成応答",
                hubCliNotFoundErrorFmt: "Claude CLI の実行ファイルが見つかりません。確認したパス: {0}。パネル設定で手動パスを指定してください。",
                hubCliStartFailedFmt: "Claude CLI の起動に失敗しました: {0}",
                hubPermissionDefaultToolName: "ツール",
                hubPermissionDeniedFmt: "{0} を拒否しました",
                settingsCliVersionUnconfirmedFmt: "CLI バージョン: {0}(未接続)",
                chatThinkingRedactedNote: "一部の思考は安全のため非表示です。",
                settingsSectionModel: "モデル",
                settingsDefaultModelLabel: "デフォルトモデル",
                settingsDefaultModelHint:
                    "ヘッダーの + で新しいセッションを始めるときに使われます。現在のセッションはヘッダーのピッカーで変更します。",
                settingsDefaultModelHintNoCatalog: "CLI が利用可能なモデルを報告できるよう、一度接続してください。それまでは「(デフォルト)」のみ選択できます。",
                settingsModelChoiceDefaultLabel: "(デフォルト)",
                settingsAgentOverridesHint:
                    "特定のサブエージェントにタイプ別の既定モデルを設定します。エージェント自身の明示的な選択が優先されます。",
                settingsAgentOverridesTooltip:
                    "general-purpose や Explore といった特定のサブエージェントに、タイプ別の既定モデルを設定します。エージェントが呼び出し単位で明示的に選んだモデルは、これらの設定より優先されます。「(デフォルト)」のままにした、あるいは表に無いエージェントは、上のデフォルトモデルを使います。",
                settingsAddAgentOverrideButton: "+ モデルの上書きを追加",
                settingsAgentOverrideNameTooltip: "エージェント名(例: general-purpose)。使用できるのは英数字・「-」・「_」のみです。",
                settingsAgentOverrideModelTooltip: "このエージェントのモデル",
                settingsAgentOverrideRemoveButton: "削除",
                settingsAgentOverrideDuplicateNameWarning: "同じエージェント名の行が複数あります。実際に適用されるのは最後の行だけです。重複を削除するかリネームしてください。",
                settingsAgentOverridesNewSessionHint: "変更は新しいセッションから有効です。ヘッダーの + から新規セッションを開始すると適用されます。",
                settingsSubagentModelLabel: "サブエージェントモデルを強制固定",
                settingsSubagentModelHint:
                    "全サブエージェントへの強制的なコスト上限です。下のタイプ別既定も、エージェント自身の選択も上書きします。",
                settingsSubagentModelTooltip:
                    "Task ツールで起動されるすべてのサブエージェント(カスタムタイプ含む)に対して、下のタイプ別既定と、エージェント自身の呼び出し単位の選択の両方を上書きします。既定値ではなく上限です。変更は数秒以内に、現在実行中のセッションにも反映されます。呼び出し単位/タイプ別の選択をそのまま使わせたい場合は「(デフォルトと同じ)」のままにしてください。",
                settingsSubagentModelSameAsDefaultLabel: "(デフォルトと同じ)",
                settingsAgentOverridesFoldoutTitle: "タイプ別の詳細設定(上級)",
                settingsSubagentPrecedenceWarning: "サブエージェントモデルが設定されているため、これらのタイプ別の上書きは(クリアするまで)効果がありません。",
                settingsAgentOverrideNamePlaceholder: "(エージェントを選択)",
                firstRunLoginButton: "ログイン",
                settingsAccountCheckingStatus: "サインイン状態を確認しています...",
                settingsAccountUnavailable: "サインイン状態を確認できません(CLI が見つかりません)。",
                settingsAccountNotLoggedIn: "ログインしていません。",
                settingsAccountLoggedInFmt: "{0} ({1}) としてログイン中です。",
                settingsAccountSubscriptionUnknown: "不明なプラン",
                settingsAccountLoginButton: "ログイン",
                settingsAccountSwitchButton: "アカウントを切り替え",
                settingsAccountLogoutButton: "ログアウト",
                settingsAccountLogoutConfirmTitle: "Claude からログアウトしますか?",
                settingsAccountLogoutConfirmBody: "現在の Claude Code セッションを停止し、CLI からサインアウトします。いつでも再度ログインできます。",
                settingsAccountLogoutConfirmButton: "ログアウト",
                settingsAccountLogoutCancelButton: "キャンセル",
                settingsAccountLoginStarting: "サインインを開始しています... まもなくブラウザが開きます。",
                settingsAccountLoginWaitingForCode: "ブラウザに表示された認証コードを下に貼り付けてください。",
                settingsAccountLoginVerifying: "コードを確認しています...",
                settingsAccountLoginFailedNotice: "ログインが完了しませんでした。コードが誤っているか期限切れの可能性があります。「ログイン」からやり直してください。",
                settingsAccountLoginUrlLabel: "サインインURL",
                settingsAccountOpenBrowserButton: "ブラウザで開く",
                settingsAccountCopyButton: "コピー",
                settingsAccountCodeLabel: "認証コード",
                settingsAccountSubmitCodeButton: "送信",
                settingsAccountCancelLoginButton: "キャンセル",
                settingsAccountLoggedInNoDetail: "ログイン済みです。",
                settingsAccountEnvTokenNote: "環境変数トークン(CLAUDE_CODE_OAUTH_TOKEN)による認証です。ここでのログイン/ログアウトは保存済みクレデンシャルを変更しますが、このトークンが設定されている間のセッションには影響しない場合があります。",
                settingsSubagentCostPolicyLabel: "サブエージェントのコスト方針",
                settingsSubagentCostPolicyHint:
                    "検索やファイル一覧のような単純なサブタスクは Haiku、複雑な作業はセッションのモデルへ誘導します。",
                settingsSubagentCostPolicyTooltip:
                    "Claude のシステムプロンプトに1行のガイダンスを追加します。検索・ファイル一覧・一括リネーム・ログ調査のような単純な機械的サブタスクには Haiku、複雑な作業にはセッションのモデル、という誘導です。強制ではなくガイダンスなので、タスクごとに Claude が判断して上書きできます。この CLI より前に作成されたセッションでは、タスク単位のモデル指定が無視される場合があります(ヘッダーの + で始めた新しいセッションでは確実に有効です)。",
                settingsSubagentCostPolicyOptionAgentDecides: "おまかせ(推奨)",
                settingsSubagentCostPolicyOptionHaikuForSimpleTasks: "コスト重視: 単純作業は Haiku",
                settingsDefaultModelChoiceResolvedFmt: "デフォルト(推奨: {0})",
                headerModelOptionDefaultSuffixFmt: "{0}(既定)",
                settingsSectionUapOps: "Unity操作",
                settingsUapOpsHint:
                    "小さなローカル MCP サーバーを動かし、C# を書かずに型付きツールで Unity を操作できるようにします。",
                settingsUapOpsTooltip:
                    "サーバーはこのエディタ内で動き、ループバック限定・セッションごとのトークンで保護されています。オブジェクト作成やプロパティ設定(今後のバージョンでさらに追加予定)といった型付きの Unity 操作を、C# を書いてコンパイルすることなく行えるようにします。",
                settingsUapOpsEnabledLabel: "Unity操作を有効化",
                settingsUapOpsEnabledTooltip:
                    "次回の再接続後に適用されます。",
                settingsUapOpsModuleCoreLabel: "コア",
                settingsUapOpsModuleCoreHint: "シーン/コンポーネント/プロパティ/アセット操作ツール一式 + スクリプト検証ゲートのコミットツール。",
                settingsUapOpsStatusRunningFmt: "ポート{0}で実行中",
                settingsUapOpsStatusStopped: "停止中",
                settingsUapOpsStatusDisabled: "無効",
                hubScriptGateAutoDeniedFmt: "スクリプトの直接書き込みをブロックしました: {0}(スクリプト検証ゲート) -- UapStaging/(プロジェクトルート、Assets外)配下へのステージングと uap_scripts_commit の使用が必要です。",
                settingsUapOpsGateEnabledLabel: "ステージング済みスクリプトを要求(検証ゲート)",
                settingsUapOpsGateEnabledHint:
                    "Claude は Assets/**/*.cs を直接編集できなくなり、ステージングしてコンパイル検証を通してから反映します。推奨: ON。",
                settingsUapOpsGateEnabledTooltip:
                    "ゲートが有効な間、Claude 自身の Write/Edit/MultiEdit は Assets/**/*.cs と *.asmdef に触れません。ステージングフォルダに書き込んでから uap_scripts_commit を呼ぶ必要があり、commit は Assets へ反映する前にコンパイル検証を行います。生成された PreToolUse フックが強制するため、acceptEdits の権限モード下でも有効です(既存の権限カードのチェックに加えて)。",
                settingsUapOpsStagingFolderHintFmt:
                    "ステージングフォルダ: {0}(プロジェクトルート、Assets の外)。",
                settingsUapOpsStagingFolderTooltip:
                    "Assets の外にあるため、Unity のアセットインポートの対象になりません。uap_scripts_commit がここから読み取り、コンパイルが通った場合にだけ Assets へ移動します。",
                permUndoNotSupportedBadge: "Undo対象外",
                permUndoNotSupportedTooltip:
                    "この操作は Unity の Undo（Ctrl+Z）では元に戻せません。許可する前に内容をよく確認してください。",
                permDiffShowAllFmt: "全{0}行を表示",
                hubTurnNonUndoableWarningFmt: "このターンにはCtrl+Zで元に戻せない操作が含まれています: {0}。変更内容を確認してから続行してください。",
                chatRevertRequestButton:
                    "この依頼を元に戻す",
                chatRevertRequestTooltip:
                    "この依頼で変更されたファイルを復元し、作成されたファイルを削除し、シーンの変更を取り消します。実行前に確認します。",
                revertConfirmTitle:
                    "この依頼を元に戻しますか?",
                revertConfirmFilesFmt:
                    "{0} 個のファイルを復元し、この依頼で作成した {1} 個を削除します。",
                revertConfirmRestoreOnlyFmt:
                    "{0} 個のファイルを復元します。",
                revertConfirmDeleteOnlyFmt:
                    "この依頼で作成された {0} 個のファイルを削除します。",
                revertConfirmManualEditsLine:
                    "その後に手作業で行ったシーンの編集も取り消されます。",
                revertConfirmNothingLine:
                    "この依頼の変更は自動では元に戻せません。",
                revertConfirmNotStoredFmt:
                    "{0} 個は大きすぎて退避できなかったため復元できません。",
                revertConfirmUntrackedFilesFmt:
                    "{0} 個はコマンドで変更されたため復元できません。",
                revertConfirmChangedAfterFmt:
                    "{0} 個は依頼の後に編集されています。その編集は失われます。",
                revertConfirmSceneLine:
                    "シーンの変更は Unity の Undo で取り消します。",
                revertConfirmSceneUnavailableLine:
                    "エディタの再起動後のため、シーンの変更は取り消せません。",
                revertConfirmUntrackedFmt:
                    "次の実行によるほかの変更は残る場合があります: {0}。",
                revertConfirmFilesFoldoutFmt:
                    "対象のファイル ({0})",
                revertConfirmTagRestore:
                    "復元",
                revertConfirmTagRemove:
                    "削除",
                revertConfirmTagLeft:
                    "戻せない",
                revertConfirmMoreFilesFmt:
                    "ほか {0} 件は省略",
                revertConfirmNoRedoLine:
                    "この操作はやり直せません。",
                revertConfirmOkButton:
                    "元に戻す",
                revertConfirmCancelButton:
                    "キャンセル",
                hubRevertDoneFmt:
                    "「{0}」を元に戻しました。\n復元 {1} 個、削除 {2} 個。",
                hubRevertSceneUndone:
                    "シーンの変更も取り消しました。",
                hubRevertSceneUnavailable:
                    "エディタの再起動後のため、シーンの変更は取り消せませんでした。",
                hubRevertKeptScenesFmt:
                    "依頼の前から未保存の変更があったため、ファイルは書き換えていません: {0}。元に戻した状態を残すにはシーンを保存してください。",
                hubRevertProblemsFmt:
                    "{0} 個は復元されていません: {1}",
                hubRevertUntrackedFmt:
                    "次の実行によるほかの変更は残っている場合があります: {0}。",
                hubRevertRefusedBusy:
                    "ターンの実行中は元に戻せません。停止するか、完了を待ってください。",
                hubRevertRefusedPlayMode:
                    "Play モード中は元に戻せません。先に Play モードを終了してください。",
                hubRevertRefusedCompiling:
                    "スクリプトのコンパイル中は元に戻せません。コンパイルが終わってからもう一度試してください。",
                hubRevertRefusedGone:
                    "この依頼はもう元に戻せません。元に戻せるのは、変更を行った依頼のうち最も新しいものだけです。",
                settingsCliRelayLabel:
                    "スクリプトのリロード中もエージェントを動かし続ける(実験的)",
                settingsCliRelayHelp:
                    "補助プロセスが CLI を保持し、Unity のリロード中もターンを中断しません。",
                settingsCliRelayTooltip:
                    "既定 OFF。通常はスクリプトの再コンパイルや Play モードへの切り替えで Claude Code のプロセスを終了し、その後に起動し直すため、実行中のターンが中断されます。ON にすると、CLI を小さな補助プロセス(パッケージから Unity 同梱の .NET で一度だけビルドします)の下で動かし、リロード後に Unity がつなぎ直します。ターンはそのまま続き、実行中だったツールやサブエージェントも失われず、リロード中に来た Unity 操作ツールの呼び出しは Unity の復帰を待ちます。補助プロセスをビルド・起動できない場合や、つなぎ直しに失敗した場合は、従来どおりエージェントを起動し直し、その旨を表示します。補助プロセスはエディタと一緒に終了し、エディタが消えた場合は自分で終了します。Claude Code のみ。再接続後に反映されます。",
                hubCliRelayUnavailableFmt:
                    "リロード用の補助プロセスなしでエージェントを動かしています({0})。スクリプトのリロード時は従来どおり起動し直します。",
                hubCliRelayFellBackFmt:
                    "リロード後に実行中のエージェントへつなぎ直せなかったため({0})、起動し直しました。",
                settingsRequestCheckpointsLabel:
                    "依頼ごとにチェックポイントを残す",
                settingsRequestCheckpointsHelp:
                    "会話に「この依頼を元に戻す」を追加します。ファイルを戻し、シーンの編集を取り消します。",
                settingsRequestCheckpointsTooltip:
                    "依頼がファイルを変更する直前に、そのファイルを Library/AgentPanel/Checkpoints へ退避します。これにより、ドメインリロードやエディタの再起動の後でも、最も新しい依頼を会話から元に戻せます。対象: エージェント自身のファイル編集(Claude Code)、スクリプトのコミット、Unity のアセットデータベース経由で保存・作成・移動・削除されたもの。シェルコマンドとエディタコード(uap_execute_code、メニュー実行)は一部のみ対象です: 作成されたファイルは削除し、コマンドが名指ししたファイルは元に戻し、それ以外に変更されたファイルは「戻せないファイル」として一覧に出します。128 MB を超えるファイルは保存しません。シーンの編集は Unity の Undo で取り消すため、エディタを再起動するまで有効です。直近 20 件の依頼を、合計 2 GB まで保持します。この設定の切り替えは、エージェント自身のファイル編集については再接続後に反映されます。",
                subagentNoDetails: "このサブエージェントの詳細記録はありません。",
                settingsUapOpsModulePrefabLabel: "プレハブ",
                settingsUapOpsModulePrefabHint: "プレハブの作成/オーバーライドの適用・巻き戻しツール一式。",
                settingsUapOpsModuleEditorLabel: "エディタ",
                settingsUapOpsModuleEditorHint: "スクリーンショット撮影(Scene/Gameビュー)、オブジェクトの選択、任意のエディタメニューコマンド実行。",
                settingsUapOpsModuleAnimLabel: "アニメーション",
                settingsUapOpsModuleAnimHint: "アニメーションクリップ/AnimatorControllerの編集、マテリアル/シェーダプロパティ、インポータ/アバター設定。既定OFF。",
                settingsUapOpsModuleMarkersLabel: "シーンビューのマーカー",
                settingsUapOpsModuleMarkersHint: "エージェントが置く番号付き 3D マーカー(uap_marker_add/list/clear)と、あなたが描いて渡すスケッチ線(uap_stroke_list)。表示だけでシーンは変えません。",
                ctxMarkersChipSingle: "マーカー 1 個",
                ctxMarkersChipPluralFmt: "マーカー {0} 個",
                ctxMarkersClearTooltip: "Scene ビューのマーカーとピンをすべて消す",
                ctxMarkersChipHiddenSuffix: "(非表示)",
                ctxMarkersHideTooltip: "Scene ビューのマーカー・ピン・スケッチを一時的に隠す(消えません。いつでも再表示できます)",
                ctxMarkersShowTooltip: "Scene ビューのマーカー・ピン・スケッチを再表示する",
                ctxMarkersVisibilityToolbarLabel: "表示",
                ctxMarkersVisibilityTooltip: "エージェントの表示物(マーカー・ピン・スケッチ・Model ラベル)を表示する。オフにすると消さずに隠します(Gizmos ボタンと同じ)",
                ctxProSlotTooltip: "Agent Panel Pro を入れると Model の操作(評価・ベイク・ソースの prefab を開く・アバター編集の取り消し)がここに並びます",
                ctxPinButton: "ピン",
                ctxPinButtonArmed: "Scene ビューをクリック...",
                ctxPinToolbarLabel: "ピン",
                ctxPinTooltip: "Scene ビューにピンを置いてエージェントに「ここ」を伝えます。次の左クリックで配置(Shift で連続、Esc で中止)。",
                ctxPinChipLabelFmt: "ピン P{0}",
                ctxPinChipTitleFmt: "シーンマーカー P{0}",
                ctxPinMarkerLabel: "ピン",
                ctxPinHitSurface: "カーソル下の面(コライダーなし)",
                ctxPinHitNothingFmt: "カーソル下に何もないため視線方向 {0} m に配置",
                ctxPinPayloadHeaderFmt: "Scene marker P{0} (user-placed pin in the Scene view)",
                ctxPinPayloadPositionFmt: "world position: {0}",
                ctxPinPayloadHitFmt: "hit object: {0}",
                ctxPinPayloadNearestFmt: "nearest objects: {0}",
                ctxPinPayloadCameraFmt: "scene view camera: position {0}, pivot {1}",
                ctxSketchButton: "スケッチ",
                ctxSketchButtonArmedPlane: "平面に描画中...",
                ctxSketchButtonArmedSurface: "表面に描画中...",
                ctxSketchTooltip: "Scene ビューに線を描いて点列としてエージェントに渡します。平面モードは決めた深度の平面に描き(Ctrl+ホイール / [ ] で深度、F でカーソル下の面に合わせる、X/Y/Z で軸平面に固定、C でカメラ正対)、表面モードはカーソル下のメッシュ表面に描きます。形: フリーハンド・直線・折れ線・矩形・楕円(1〜5)。ホイール、右 / 中ドラッグ、Alt はそのまま視点操作に使えます。Esc は描画中の線を破棄、もう一度で終了。",
                ctxSketchMenuPlane: "平面に描く(深度を決める)",
                ctxSketchMenuSurface: "メッシュ表面に描く",
                ctxSketchMenuStop: "スケッチをやめる",
                ctxSketchPlaneToolbarLabel: "平面",
                ctxSketchPlaneTooltip: "エージェント スケッチ: 決めた深度の平面に描く(Ctrl+ホイール / [ ]: 深度、F: 面に合わせる、X/Y/Z/C: 平面、1〜5: 形、Esc: 終了)",
                ctxSketchSurfaceToolbarLabel: "表面",
                ctxSketchSurfaceTooltip: "エージェント スケッチ: カーソル下のメッシュ表面に描く(1〜5: 形、Esc: 終了)",
                ctxSketchChipLabelFmt: "スケッチ S{0}",
                ctxSketchChipTitleFmt: "シーンスケッチ S{0}",
                ctxSketchDepthReadoutFmt: "スケッチ平面: 深度 {0} m、{1}",
                ctxSketchAxisCamera: "カメラ正対",
                ctxSketchContourPartial: "(輪郭は一部のみ: シーンが大きすぎます)",
                ctxSketchSurfaceBehindFmt: "カーソル下の面: 平面の {0} m 後ろ",
                ctxSketchSurfaceInFrontFmt: "カーソル下の面: 平面の {0} m 手前",
                ctxSketchKeyHints: "Ctrl+ホイール / [ ]: 深度   F: 面に合わせる   X Y Z / C: 平面   1〜5: 形   Shift: 直線 / 正方形   N: 最新に名前   Esc: 終了",
                ctxStrokePayloadHeaderFmt: "Scene sketch S{0} (user-drawn stroke in the Scene view)",
                ctxStrokePayloadModeFmt: "mode: {0}",
                ctxStrokePayloadStatsFmt: "points: {0}, length: {1} m, closed: {2}",
                ctxStrokePayloadClosedYes: "yes",
                ctxStrokePayloadClosedNo: "no",
                ctxStrokePayloadPlaneFmt: "plane: origin {0}, normal {1}",
                ctxStrokePayloadObjectsFmt: "on objects: {0}",
                ctxStrokePayloadBoundsFmt: "bounds: {0} - {1}",
                ctxStrokePayloadPointsFmt: "points: {0}",
                ctxStrokePayloadMorePointsFmt: "({0} of {1} points shown; uap_stroke_list id={2} returns all)",
                ctxStrokePayloadAllPointsFmt: "(all points shown; uap_stroke_list id={0} returns them with normals)",
                ctxSketchSurfaceKeyHints: "1〜5: 形   Shift: 直線 / 正方形   N: 最新に名前   Esc: 終了",
                ctxSketchPolylineHints: "クリック: 点を足す   最初の点をクリック: 閉じる   Enter / ダブルクリック: 確定   Backspace: 1 点戻す   Esc: 破棄",
                ctxSketchSurfaceReadoutFmt: "表面にスケッチ: 形 {0}",
                ctxSketchShapeReadoutFmt: "形: {0}",
                ctxSketchShapeFreehand: "フリーハンド",
                ctxSketchShapeLine: "直線",
                ctxSketchShapePolyline: "折れ線",
                ctxSketchShapeRectangle: "矩形",
                ctxSketchShapeEllipse: "楕円",
                ctxSketchMenuShapePrefix: "形/",
                ctxSketchShapeDropdownTooltip: "スケッチの形: フリーハンド、直線、折れ線(点をクリックで置き、最初の点をクリックで閉じる)、矩形、楕円(Scene ビューで 1〜5)",
                ctxSketchNameWindowTitleFmt: "スケッチ {0} に名前",
                ctxSketchNameFieldLabel: "名前",
                ctxSketchNameApplyButton: "決定",
                ctxSketchChipMenuName: "名前...",
                ctxSketchChipLabelNamedFmt: "スケッチ S{0}: {1}",
                ctxStrokePayloadNameFmt: "name: {0}",
                ctxStrokePayloadShapeFmt: "shape: {0}",
                ctxStrokePayloadAreaFmt: "area: {0} m^2 (closed region; uap_stroke_list id={1} lists the objects inside it)",
                settingsSectionExtensionProfiles: "拡張プロファイル",
                settingsExtensionProfilesHint:
                    "検出されたサードパーティ SDK の知識ブロックを、{agent} のシステムプロンプトに追加します。",
                settingsExtensionProfilesTooltip:
                    "検出されたサードパーティ SDK(VRChat SDK3、NDMF、Modular Avatar、Avatar Optimizer、UniVRM、MagicaCloth2、FinalIK など)について、コンポーネント型をあらかじめ把握させるための短い知識ブロックを {agent} のシステムプロンプトに追加します。同梱プロファイル(Agent Panel Pro などの拡張パッケージが提供)は自動で注入されますが、.uap-profiles/*.json に置いたユーザー定義のプロファイルは、下での明示的な承認が必要です。",
                settingsExtensionProfilesEnabledLabel: "拡張プロファイルを有効化",
                settingsExtensionProfilesEnabledTooltip:
                    "次回の再接続後に適用されます。",
                settingsExtensionProfilesEmptyHint: "このプロジェクトではまだ対応SDKが検出されていません。",
                settingsExtensionProfilesStatusBundled: "同梱",
                settingsExtensionProfilesStatusApproved: "承認済み",
                settingsExtensionProfilesStatusPending: "承認待ち",
                settingsExtensionProfilesApproveButton: "確認して承認",
                settingsExtensionProfilesRevokeButton: "取り消す",
                settingsExtensionProfilesApproveDialogTitleFmt: "拡張プロファイルを承認しますか: {0}?",
                settingsExtensionProfilesApproveDialogBodyFmt: "このプロファイルがこのプロジェクトで検出されている間、取り消すまで毎回{agent}のシステムプロンプトに以下のテキストが追加されます:\n\n{0}",
                settingsExtensionProfilesApproveDialogConfirmButton: "承認",
                settingsExtensionProfilesApproveDialogCancelButton: "キャンセル",
                permAddRuleSuggestionFmt: "{0} を常に許可",
                permRuleAllCallsSuffixFmt: "{0}(このツールへの全呼び出し)",
                hubScriptGateInertWarning: "スクリプト検証ゲートはONですが、この構成では何もブロックできません:"
                    + " Windows以外ではPreToolUseフックが導入されず、「すべての許可プロンプトをスキップ」により"
                    + "CLIが確認を求めないためcan_use_toolの事前フィルタも動作しません。"
                    + "Assets/**/*.cs への直接書き込みは阻止されていません。"
                    + "「すべての許可プロンプトをスキップ」をオフにするとゲートが復帰します。",
                settingsPermissionModeOptionDefault: "デフォルト(毎回確認)",
                settingsPermissionModeOptionPlan: "プランモード",
                settingsPermissionModeOptionAcceptEdits: "編集を自動承認",
                hubAcpCommandNotFoundErrorFmt: "{0} のコマンド '{1}' が見つかりません。確認したパス: {2}。設定 > エージェント > 詳細設定 でコマンドを指定してください。",
                hubAcpStartFailedFmt: "{0} の起動に失敗しました: {1}",
                firstRunAcpNotFoundTitleFmt: "{0} が見つかりません",
                firstRunAcpNotFoundBody: "Agent Panel はこのエージェントを Agent Client Protocol(ACP)経由のサブプロセスとして実行します。インストールするか、下にコマンド(PATH 上の名前、またはフルパス)を入力してください。",
                firstRunAcpLoginHintFmt: "サインインが必要になるとエージェントがブラウザを開き、完了後はパネルが自動で続行します。ターミナルでの代替: {0}",
                settingsBackendLabel: "エージェント",
                settingsBackendTooltip: "パネルが起動するエージェント CLI。次回の再接続時に適用され、現在のセッションは終了して選択したエージェントで新しいセッションが始まります。",
                settingsBackendOptionCustom: "その他の ACP エージェント(カスタムコマンド)",
                settingsAcpCommandLabel: "コマンド",
                settingsAcpArgumentsLabel: "引数",
                settingsAcpCommandHintFmt: "空欄なら `{0}` を使います。名前だけなら PATH から探し、フルパスはそのまま使います。",
                settingsAcpCommandHintCustom: "ACP モードでエージェントを起動するコマンド(例: `opencode acp`, `qwen --acp`)。必須です。",
                settingsAcpAuthMethodHint: "ACP の認証メソッド ID。空欄ならエージェントが最初に提示するサインイン方法を使います。",
                settingsAcpAuthMethodTooltip: "エージェントがサインインを要求したときにブリッジが試す ACP の authenticate メソッド ID(Gemini CLI: oauth-personal / gemini-api-key / vertex-ai)。空欄ならエージェントが最初に提示するものを使います。",
                settingsAcpLoginHintFmt: "必要になるとブラウザでサインインが開きます。ターミナルでの代替: {0}",
                settingsAcpLimitationsHint: "一部の機能は ACP エージェントでは動作が異なります(ホバーで詳細を表示)。",
                settingsAcpLimitationsTooltip: "ACP エージェントでは: スクリプトゲートのフックは使えません(Claude Code 専用)。カスタム指示とサブエージェントのモデル設定は、新しいセッションの最初に指示文として送られます。履歴にはパネル自身が保存した会話の写しが並び、セッションを再開できないエージェントは新しいセッションを開始して次のメッセージと一緒に会話ログを受け取ります。サインイン(設定 > エージェント)は、ログインコマンドを持つエージェントではそのコマンドをパネル内で実行します。権限カード・思考ブロック・Unity 操作ツールは同じように動作します。",
                installButtonFmt: "{0} をインストール",
                installManualFoldout: "手動でインストールする場合",
                installManualBody: "ターミナルで次を実行してから「再検出」を押してください。",
                installRunningFmt: "{0} をインストール中... {1}秒",
                installDoneFmt: "{0} をインストールしました。接続しています...",
                installFailedFmt: "インストールに失敗しました(終了コード {0}): {1}",
                installTimedOut: "インストーラが 10 分以内に終わらなかったため停止しました。",
                installShellMissing: "インストーラを起動できませんでした(シェル、curl、PowerShell のいずれかがありません)。",
                installNodeMissing: "npm が見つかりません。先に Node.js(LTS)をインストールしてから、もう一度「インストール」を押してください。",
                installOpenNodeButton: "Node.js を入手",
                installConfirmTitleFmt: "{0} をインストールしますか?",
                installConfirmBodyFmt: "パネルが次のコマンドを実行します:\n\n{0}\n\nこのコンピュータにソフトウェアをダウンロードしてインストールします。",
                installConfirmButton: "インストール",
                installCancelButton: "キャンセル",
                hubAcpSignInStartedNoteFmt: "{0} へのサインインが必要です({1})。開いたブラウザで完了してください。完了後はパネルが自動で続行します。",
                hubAcpSignInUrlNoteFmt: "ブラウザが開かない場合は、このリンクを開いてください: {0}",
                hubAcpSignInFailedNoteFmt: "{0} へのサインインに失敗しました: {1}",
                statusWaitingSignIn: "ブラウザでのサインインを待っています...",
                settingsAccountAcpConnectedFmt: "{0} に接続済み。",
                settingsAccountAcpNotConnected: "未接続。",
                settingsAccountAcpSignInPendingFmt: "ブラウザでの {0} へのサインインを待っています...",
                settingsAccountAcpHint: "エージェント自身のブラウザ手順でサインインします。始まらない場合はボタンを押してください。",
                hubAcpSignInRequiredNoteFmt: "{0} にサインインしていないため、再接続を繰り返しませんでした。設定 > エージェントからサインインする(またはターミナルで `{1}` を実行する)か、そのあと「再接続」を押してください。",
                hubAcpHandshakeDeathNoteFmt: "{0} が接続確立前に終了したため({1})、自動では再試行しませんでした。インストールとサインイン(`{2}`)を確認してから、設定 > エージェントの「再接続」を押してください。",
                agentGenericName: "エージェント",
                hubSessionNotResumedAcrossBackendsNoteFmt: "ここまでの会話は {0} とのものです。{1} は新しいセッションを開始し、次のメッセージと一緒に上の会話ログを引き継ぎます。",
                settingsClaudeAuthHint: "「自動」は環境の ANTHROPIC_API_KEY を優先(従量課金)。「サブスクリプションのみ」はそれを取り除きます。",
                settingsClaudeAuthTooltip: "Claude Code 専用(ACPエージェントには影響しません)。「自動」(推奨・デフォルト)は"
                    + "起動する CLI の環境から ANTHROPIC_API_KEY を取り除きません。ターミナルで実行した場合と全く同じ"
                    + "認証になります: そこに API キーがあれば優先され従量課金になり、なければ保存済みの"
                    + "サブスクリプションログインが使われます。「サブスクリプションのみ」は CLI の環境からその変数を"
                    + "取り除くため、このエディタのプロセスに ANTHROPIC_API_KEY があっても常にサブスクリプション"
                    + "ログインが使われます。",
                settingsClaudeAuthOptionAuto: "自動(CLI に任せる)",
                settingsClaudeAuthOptionSubscriptionOnly: "サブスクリプションのみ",
                settingsAccountApiKeyAuthNoteFmt: "APIキー({0})で接続中です -- 利用料はサブスクリプションではなくこのキーに"
                    + "課金されます。ここでのログイン/ログアウトはこれを変えません。常にサブスクリプションログインを"
                    + "使うには、上の「APIキー認証」を「サブスクリプションのみ」に設定してください。",
                hubApiKeyAuthNoteFmt: "APIキー({0})で接続中です -- 利用料はサブスクリプションではなくこのキーに課金されます。",
                acpAuthSummaryGemini: "サインイン: Gemini API キー(GEMINI_API_KEY、または ~/.gemini/.env)、"
                    + "または Code Assist Standard/Enterprise。",
                acpAuthSummaryCodex: "サインイン: ChatGPT アカウント、または CODEX_API_KEY / OPENAI_API_KEY の API キー。",
                acpAuthSummaryGrok: "サインイン: SuperGrok / X Premium+ のアカウント、または XAI_API_KEY の API キー。",
                acpAuthDetailGemini: "個人向けの「Login with Google」(Gemini Code Assist for individuals / "
                    + "Google AI Pro / Google AI Ultra)は 2026-06-18 に終了したため、個人アカウントは"
                    + "Gemini API キーでサインインします。Google ログインが続くのは Gemini Code Assist "
                    + "Standard / Enterprise だけで、こちらは Google Cloud プロジェクトが必要です。",
                acpAuthDetailCodex: "ChatGPT のサブスクリプションログインを推奨します。CODEX_API_KEY または "
                    + "OPENAI_API_KEY の API キーでも動作しますが、その場合はサブスクリプションではなく"
                    + "そのキーに課金されます。",
                acpAuthDetailGrok: "SuperGrok / X Premium+ のログインを推奨します。XAI_API_KEY の API キーでも"
                    + "動作しますが、その場合はサブスクリプションではなくそのキーに課金されます。",
                acpAuthKeysNotStoredNote: "パネルは API キーを保存しません。各エージェント CLI 自身の環境変数か"
                    + "設定ファイルに置いてください。OS の環境変数はエディタを再起動しないと反映されません。",
                hubAcpApiKeyGuidanceFmt: "代わりに API キーで {0} を使うには、{1} を設定してから再接続してください"
                    + "(OS の環境変数はエディタを再起動しないと反映されません)。パネルは API キーを保存しません。",
                settingsAccountAcpAuthMethodFmt: "サインイン方式: {0}",
                settingsAccountAcpAuthMethodStored: "保存済みのログインで接続しています。",
                settingsAccountAcpApiKeyAuthNoteFmt: "{0} は API キー方式です -- 利用料はサブスクリプションではなく"
                    + "そのキーに課金されます。パネルはキーを保存しません。キーはエージェント CLI 自身の環境変数か"
                    + "設定ファイルにあります。",
                hubAcpApiKeyAuthNoteFmt: "{0} に API キー方式({1})で接続しました -- 利用料はサブスクリプションではなく"
                    + "そのキーに課金されます。",
                settingsUapOpsProAbsentHintFmt: "{0} 別売の Agent Panel Pro 拡張パッケージが必要です(未導入)。",
                settingsUapOpsProAbsentTooltip: "このモジュールのツールは別売の Agent Panel Pro パッケージ(jp.colloid.agent-panel-pro)に"
                    + "収録されており、このプロジェクトには導入されていません。パネル本体は Pro なしでも全機能が動作します。"
                    + "追加するには Pro パッケージをプロジェクトの Packages/ 直下に展開してください。次回のドメインリロード後に"
                    + "このトグルが有効になります。詳細は README の「Core と Pro」を参照してください。",
                settingsExtensionProfilesNoBundledHint: "同梱の SDK プロファイルは未導入です。プロジェクトの .uap-profiles/*.json は引き続き使えます。",
                settingsExtensionProfilesGapsFmt: "プロファイルの無い導入済みパッケージ: {0}",
                settingsExtensionProfilesGapsMoreFmt: "プロファイルの無い導入済みパッケージ: {0} ほか {1} 件",
                settingsExtensionProfilesGapsTooltip:
                    "拡張プロファイルは、導入済み SDK が何であり、それについてエージェントが何を間違えるかを"
                    + "伝えるものです。ここに挙がっているパッケージ id は、同梱・プロジェクトのどのプロファイルからも"
                    + "名指しされていません。ボタンを押すと依頼文がクリップボードに入るので、チャットに貼り付けて"
                    + "ください。エージェントが uap_profile_scaffold で .uap-profiles/ に下書きを作りますが、"
                    + "この画面で承認するまで注入はされません。パッケージ id ではなく型名で検出するプロファイル"
                    + "(パッケージ id を持たない Asset Store 系 SDK)は数えていないため、これは目安です。",
                settingsExtensionProfilesGapsButton: "下書きを頼む文をコピー",
                settingsExtensionProfilesGapsCopied: "コピーしました。チャットに貼り付けてください。",
                settingsExtensionProfilesGapsRequestFmt:
                    "この Unity プロジェクトには、Agent Panel の拡張プロファイルが無い導入済みパッケージが"
                    + "あります: {0}。この中から一番役に立ちそうなものを選び、uap_profile_scaffold で下書きを"
                    + "作り、TODO 行は記憶ではなくその SDK の公式ドキュメントに当たって埋め、"
                    + "uap_profile_validate で検証してください。設定 > 拡張プロファイル で承認する前に、"
                    + "何を書いたか教えてください。",
                settingsExtensionProfilesNoBundledTooltip: "VRChat SDK3 / NDMF / Modular Avatar / VRCFury / "
                    + "Avatar Optimizer / lilycalInventory / lilToon / UniVRM / "
                    + "MagicaCloth2 / Final IK / Bakery / RPG Maker Unite / ProBuilder の同梱プロファイルは、"
                    + "別売の Agent Panel Pro パッケージ(jp.colloid.agent-panel-pro)に収録されています。Pro なしでは、この一覧には"
                    + "プロジェクト直下の .uap-profiles/*.json に自分で置いたプロファイルだけが表示され、それぞれ下で承認してから注入されます。",
                settingsUapOpsModuleUiLabel: "UI 操作",
                settingsUapOpsModuleUiHint: "UI Toolkit のエディタウィンドウの一覧・ダンプ・クリック・値設定(uap_editor_ui_*)。既定OFF。",
                settingsUapOpsModuleAuthoringLabel: "プロファイル作成",
                settingsUapOpsModuleAuthoringHint: "このプロジェクト用の Extension Profile の下書きと検証(uap_profile_*)。承認は下の一覧で。既定OFF。",
                settingsUapOpsModuleAvatarLabel: "アバター計測",
                settingsUapOpsModuleAvatarHint: "アバターの計測と 2 体の差分、NDMF ベイク、エキスプレッションメニューの編集。既定OFF。",
                settingsUapOpsModuleBatchLabel: "一括実行",
                settingsUapOpsModuleBatchHint: "複数の Unity 操作を 1 回の呼び出し・1 枚の許可カードでまとめて実行(uap_batch)。既定OFF。",
                settingsUapOpsModuleFxLabel: "パーティクル",
                settingsUapOpsModuleFxHint: "Particle System のモジュールをスクリプト上の名前で読み書き(uap_particle_set)。既定OFF。",
                settingsUapOpsModuleMeshLabel: "メッシュ生成",
                settingsUapOpsModuleMeshHint: "コンパイル不要のメッシュ生成・編集・ブーリアン・修復(uap_mesh_*)。既定OFF。",
                settingsUapOpsModuleMeshTooltip: "生成: プリミティブ・押し出し・回転体・SDF ブレンド・頂点列(uap_mesh_create)。調査: 頂点数・バウンド・グループの読み取り"
                    + "(uap_mesh_inspect)。範囲指定の頂点編集とプロポーショナル移動(uap_mesh_edit)。閉じたメッシュ 2 つの和・差・積"
                    + "(uap_mesh_boolean)。不整合(縮退・重複・裏返り・開いた辺)の検出と修復(uap_mesh_validate / uap_mesh_repair)。"
                    + "シーン全体の Z ファイティング(同一平面で重なる面)走査(uap_scene_zfight_scan)。",
                settingsUapOpsModulePatchingLabel: "ホットリロード / 一時停止ポイント",
                settingsUapOpsModulePatchingHint: "Harmony 経由で実行中のエディタのメソッド本体を書き換え、一時停止ポイントを挿入。既定OFF。",
                settingsUapOpsModulePatchingTooltip: "ドメインリロードなしで変更した static メソッド本体をホットリロード(uap_hot_reload)。"
                    + "ローカル変数を捕捉した file:line での一時停止(uap_pause_point)。Mono スクリプティングランタイム限定"
                    + "(Unity 6.8+ の CoreCLR エディタは非対応)。「自動」レベル以外では毎回確認します。",
                settingsUapOpsModuleTestsLabel: "テスト実行",
                settingsUapOpsModuleTestsHint: "プロジェクトの EditMode テストを実行し、失敗したテストを報告(uap_test_run)。既定OFF。",
                settingsUapOpsTestFrameworkAbsentHintFmt: "{0} Unity Test Framework パッケージが必要です(未導入)。",
                settingsUapOpsTestFrameworkAbsentTooltip: "uap_test_run は Unity Test Runner を操作するため、com.unity.test-framework が入っている"
                    + "プロジェクトでのみコンパイルされるアセンブリに入っています。このプロジェクトには Agent Panel Pro は導入済みですが、"
                    + "そのパッケージが無いため、ツール自体が存在しません。Package Manager(Window > Package Manager > Unity Registry > "
                    + "Test Framework)から追加してください。次のドメインリロード後にこのトグルが有効になります。",
                settingsSectionProUpdates: "Agent Panel Pro の更新",
                settingsProUpdatesHint: "購入時の製品キーを一度貼り付けると、以後 Pro は Package Manager から更新できます。",
                settingsProUpdatesTooltip: "キーは Unity 自身の資格情報ファイル(~/.upmconfig.toml、または UPM_USER_CONFIG_DIR のディレクトリ)に書き込み、"
                    + "このプロジェクトの Packages/manifest.json に jp.colloid.agent-panel-pro 用の scoped registry を追加します。"
                    + "パネルはキーを保存しません。以後は Window > Package Manager > My Registries に Agent Panel Pro が並び、"
                    + "新しい版が公開されると Update が押せます。レジストリ URL は秘密ではなく、キーと一緒に届いたものです。",
                settingsProUpdatesUrlLabel: "レジストリ URL",
                settingsProUpdatesKeyLabel: "製品キー",
                settingsProUpdatesApplyButton: "キーを保存",
                settingsProUpdatesStatusAppliedFmt: "保存しました。キーは {0} に書き込み、レジストリは manifest.json に追加済みです。Package Manager が解決中です。"
                    + "My Registries で Agent Panel Pro を確認してください。",
                settingsProUpdatesStatusErrorEmptyKey: "先に製品キーを入力してください。",
                settingsProUpdatesStatusErrorUrl: "レジストリ URL は https:// で始まるアドレスにしてください。",
                settingsProUpdatesStatusErrorForeignFmt: "別の scoped registry(\"{0}\")が manifest.json で {1} を既に対象にしています。そのスコープを外してから保存し直してください。",
                settingsProUpdatesStatusErrorManifestFmt: "Packages/manifest.json を読めませんでした: {0}",
                settingsProUpdatesStatusErrorWriteFmt: "ファイルを書き込めませんでした: {0}",
                settingsProUpdatesVccButton: "VCC / ALCOM に追加",
                settingsProUpdatesVccTooltip: "VRChat Creator Companion または ALCOM に Pro の VPM リポジトリを登録する vcc:// リンクを開きます。"
                    + "製品キーはリポジトリの Authorization ヘッダーとして渡されます。何も開かない場合は手動で追加してください: "
                    + "Settings > Packages > Add Repository にステータス行の listing URL を貼り、ヘッダー設定に Authorization: Bearer <キー> を追加します。",
                settingsProUpdatesStatusVccOpenedFmt: "VCC / ALCOM を開いてリポジトリを追加します。手動追加用の listing URL: {0}",
                settingsProUpdatesStatusErrorVccNoKey: "先に製品キーを入力するか、「キーを保存」を押して .upmconfig.toml から読み戻せるようにしてください。",
                hubAcpSessionNotResumedNoteFmt: "{0} はこのセッションを再開できなかったため、新しいセッションを開始しました。上の会話ログは次のメッセージと一緒に送られ、続きから作業できます。",
                settingsSubagentModelAcpHintFmt: "{0} では、新しいセッションの最初に指示文として送られます(ホバーで詳細を表示)。",
                settingsAccountAcpLoginButton: "サインイン",
                settingsAccountAcpLoginHintFmt: "「サインイン」はパネル内で `{0}` を実行し、そのリンクをここに表示します。「再接続」は保存済みのサインインでエージェントを起動し直します。",
                settingsAccountAcpLoginRunningFmt: "{0} の `{1}` を実行中です... ブラウザでサインインを完了してください。コマンドが終了するとパネルが再接続します。",
                hubAcpLoginCommandNotFoundFmt: "{0} のログインコマンド '{1}' が PATH に見つかりません。CLI をインストールするか、ターミナルでサインインしてから「再接続」を押してください。",
                hubAcpLoginStartedNoteFmt: "{0} の `{1}` を実行しています。ブラウザでサインインを完了してください。コマンドが終了するとパネルが再接続します。",
                hubAcpLoginFinishedNoteFmt: "`{1}` が終了しました(終了コード {2}){3}。{0} に再接続しています...",
                firstRunAcpLoginTitleFmt: "{0} にサインイン",
                firstRunAcpLoginLeadFmt: "{0} はインストールされていますが、サインインしていないと報告しました。「サインイン」を押すとパネル内で `{1}` を実行します。設定の「エージェント」カードにブラウザ用のリンクが表示され、コマンドが終了するとパネルが自動で再接続します。",
                firstRunAcpLoginAltBody: "ターミナルで次のコマンドを実行し、終わったらここで「もう一度確認」を押してください。",
                settingsSubagentModelAcpTooltip: "ACP エージェントには Claude Code の CLAUDE_CODE_SUBAGENT_MODEL や .claude/agents に相当するものが無いため、強制固定のモデルとタイプ別設定は新しいセッションの最初のプロンプトに前置する定常指示に含めて送ります。エージェントがサブエージェントのモデルを選べる場合にそれに従い、サブエージェントを持たないエージェントは無視します。変更は次の新しいセッションから反映されます。",
                hubModelSwitchQueuedNoteFmt: "モデル {0} への切り替えは接続の完了を待っています。エージェントが応答し次第、適用します。",
                hubModelSwitchedNoteFmt: "このセッションのモデルを {0} に切り替えました。",
                hubModelSwitchFailedNoteFmt: "モデル {0} への切り替えに失敗しました({1})。セッションは以前のモデルのままです。もう一度選ぶか、既定モデルにして新規セッションを開始してください。",
                settingsBackendHint: "次回の再接続時に適用されます。以下はすべてこのエージェントについての表示と設定です。",
                settingsSectionAgent: "エージェント",
                settingsSignInMethodLabel: "サインイン方式",
                settingsAgentAdvancedFoldout: "詳細設定(実行ファイル / コマンド)",
                settingsReconnectButton: "再接続",
                settingsAccountAcpConnectingFmt: "{0} に接続しています...",
                settingsTabOverview: "概要",
                settingsTabShortOverview: "概要",
                settingsTabShortAgent: "エージェント",
                settingsTabShortPanel: "パネル",
                settingsTabShortUnity: "Unity",
                settingsTabShortConnection: "接続",
                settingsOverviewSetupTitle: "セットアップ",
                settingsOverviewEffectiveTitle: "いま効いている設定",
                settingsOverviewAgentLabel: "エージェント",
                settingsOverviewSignInLabel: "サインイン",
                settingsOverviewUnityOpsLabel: "Unity 操作",
                settingsOverviewDangerLabel: "権限確認",
                settingsOverviewPermissionLabel: "権限モード",
                settingsOverviewAutoApproveLabel: "自動承認",
                settingsOverviewModelLabel: "既定モデル",
                settingsOverviewLanguageLabel: "言語",
                settingsOverviewChangeButton: "変更",
                settingsOverviewSetUpButton: "設定する",
                settingsOverviewSignInButton: "サインイン",
                settingsOverviewEnableButton: "有効にする",
                settingsOverviewUnityOpsOffDetail: "エージェントがエディタを直接操作できるようになります。",
                settingsOverviewAgentNotFound: "見つかりません",
                settingsOverviewDangerArmed: "すべての権限確認をスキップ中",
                settingsUapOpsModuleWebLabel: "Web 取得",
                settingsUapOpsModuleWebHint: "エージェントが URL の中身を取得(uap_web_fetch)。画像はそのまま表示、PDF などのファイルは Library に保存、ページは本文テキスト。",
                settingsUapOpsModuleCodeLabel: "動的コード",
                settingsUapOpsModuleCodeHint: "型付きツールで足りない時だけ、エージェントが C# コードをコンパイルして実行(uap_execute_code)。「自動」レベル以外では毎回確認します。",
                permExecuteCodeActionFmt: "action: {0}",
                permExecuteCodeUsingsFmt: "追加の using: {0}",
                permExecuteCodeFlagsHeading: "静的スキャンが検出したリスクフラグ:",
                settingsWebFetchAllowedHostsLabel: "許可するホスト",
                settingsWebFetchAllowedHostsHint: "1 行 1 ホスト。サブドメインも含みます(example.com)。空なら公開ホストすべて。次の取得から反映。",
                settingsWebFetchBlockedHostsLabel: "拒否するホスト",
                settingsWebFetchBlockedHostsHint: "1 行 1 ホスト。許可リストにあっても拒否が優先されます。",
                settingsWebSearchProviderLabel: "検索プロバイダ",
                settingsWebSearchProviderHint: "自前の Web 検索を持たないエージェント向けの uap_web_search。Brave Search API か Tavily を自分のキーで使います。",
                settingsWebSearchApiKeyLabel: "検索 API キー",
                settingsWebSearchApiKeyHint: "このプロジェクトの UserSettings に保存されます。空ならツールは設定場所をエージェントに伝えます。",
                settingsSearchPlaceholder: "設定を検索",
                settingsSearchClearButton: "クリア",
                settingsSearchNoMatch: "一致する設定がありません。ラベルやヒントの語で探してください。",
                settingsPillOff: "オフ",
                settingsPillPortFmt: "ポート {0}",
                settingsPillSignedIn: "サインイン済み",
                settingsPillNotSignedIn: "未サインイン",
                settingsPillSigningIn: "サインイン中...",
                settingsPillConnecting: "接続中...",
                settingsPillChecking: "確認中...",
                settingsPillNotSet: "未設定",
                settingsPillLinesFmt: "{0} 行",
                settingsPillItemsFmt: "{0} 件",
                settingsPillIgnoredFmt: "{0} 件を無視",
                settingsPillDetectedFmt: "{0} 件検出",
                settingsPillNoneDetected: "検出なし",
                settingsPillInstalled: "導入済み",
                settingsPillDisabled: "無効",
                settingsPillLoadError: "読み込み失敗",
                settingsPillNoCjkFont: "CJK フォントなし",
                settingsPillAllOff: "すべてオフ",
                settingsPillSkippingChecks: "確認をスキップ中",
                settingsToolListsFoldout: "ツールの許可・禁止リスト",
                settingsToolListsPillFmt: "許可 {0}・禁止 {1}",
                settingsModulesFoldout: "モジュール",
                settingsModulesPillFmt: "{0} / {1} オン",
                settingsOverviewSignedInFmt: "{0} ({1})",
                settingsOverviewReconnectLabel: "再接続",
                settingsUloopNoteHint:
                    "uLoop が入っています。このパネルの Unity ツールで代替できるため、パネル外で使わなければ削除を推奨します。",
                settingsUloopNoteTooltip:
                    "uLoop が入っています。Play Mode・入力・ログ・コンパイル・スクリーンショットと動画・動的コードなど、"
                    + "uLoop の機能はこのパネル独自の Unity ツール(uap_*)で賄えます。"
                    + "uLoop は自前のエディタ側サーバと 16ms のティックポンプを動かし続け、"
                    + "エージェントの毎セッションにスキルの説明文を載せます。"
                    + "パネル以外で uLoop を使っていなければ、削除を推奨します。",
                settingsUloopAgentUseLabel: "エージェントに uloop コマンドを使わせる",
                settingsUloopAgentUseHint:
                    "オフ(既定)でエージェントの uloop 実行を拒否します。uLoop 自体は止まりません。",
                settingsUloopAgentUseTooltip:
                    "オフ(新しい設定の既定)にすると、(1) エージェントへの指示文に「uloop は拒否される」と明記し、"
                    + "(2) 次回接続時の起動引数に各シェル用の拒否パターンを足し、"
                    + "(3) それでも届いた uloop コマンドを許可レイヤーで拒否します。"
                    + "3 重にしているのは、--disallowedTools のパターンが CLI に受理されたのに"
                    + "黙って無視された実測例があるためです。オンにすると、このパネルの uap_* ツールで"
                    + "表現できない操作の逃げ道として uloop を残します。どちらでも uLoop 自体には何の影響もありません: "
                    + "エディタ側サーバ・16ms のティックポンプ・スキルはそのまま動き、"
                    + "スキルのトークン消費も毎セッション続きます。反映は次の接続から"
                    + "(許可/禁止ツールリストと同じ)。",
                hubUloopAgentUseDeniedFmt:
                    "uloop コマンドを拒否しました(設定でエージェントの uloop 実行はオフ): {0}",
                settingsUloopRemoveButton: "uLoop を削除",
                settingsUloopRemoveTooltip:
                    "uLoop の常駐(エディタ側サーバ・16ms のティックポンプ・毎セッションのスキル)を"
                    + "本当に止められるのは、パッケージを外すことだけです。依存の削除は Unity が行い、"
                    + "このパネルが導入時に書いた Packages/manifest.json の OpenUPM 設定を"
                    + "そのあと片付けます(変更内容は先に表示します)。",
                settingsUloopRemoveConfirmTitle: "このプロジェクトから uLoop を削除しますか?",
                settingsUloopRemoveApply: "削除する",
                settingsUloopRemoveRouteDropRegistry:
                    "Unity がパッケージを削除し、続けてこのパネルが OpenUPM のレジストリ設定ごと"
                    + "削除します(他のパッケージは登録されていません)。",
                settingsUloopRemoveRouteDropScope:
                    "Unity がパッケージを削除し、続けてこのパネルが OpenUPM のレジストリ設定から"
                    + "uLoop の行だけを削除します(他のパッケージのための設定は残します)。",
                settingsUloopRemoveRouteKeepRegistry:
                    "Unity がパッケージを削除します。Packages/manifest.json の"
                    + "スコープ付きレジストリはそのまま残します。",
                settingsUloopRemovingFmt: "削除中... {0}s",
                settingsUloopRemoveFailed: "削除を開始できませんでした。何も変更していません。",
                settingsUloopRemoveAsyncFailedFmt: "Unity がパッケージを削除できませんでした: {0}",
                settingsUloopRemoveStalled:
                    "削除に時間がかかっています。Unity の Package Manager ウィンドウを確認してください。",
                settingsUloopRemoved: "uLoop を削除しました。",
                settingsUloopRemovedAndTidied:
                    "uLoop を削除し、Packages/manifest.json の OpenUPM 設定も片付けました。",
                settingsUloopRemoveCleanupFailed:
                    "uLoop は削除しました。Packages/manifest.json の OpenUPM 設定は残っていますが、"
                    + "もう何も配らないので手で削除して構いません。",
                settingsUloopRemoveCleanupManifestUnknownFmt:
                    "uLoop は削除しましたが、Packages/manifest.json の片付けに失敗し、復元にも失敗しました。"
                    + "先に '{0}' からファイルを復旧してください。({1})",
                settingsUloopCaveatNotInstalled: "uLoop はこのプロジェクトの依存に入っていません。",
                settingsUloopCaveatPanelSettingsKept:
                    "このパネルが追加した uloop の許可/拒否パターンと指示スニペットは設定に残ります"
                    + "(パッケージが無くなれば何もしません)。",
                settingsUloopCaveatRegistryScopeKept:
                    "OpenUPM のスコープは残します: 他のパッケージがまだこの経路で解決されています。",
                settingsUloopCaveatForeignRegistryKept:
                    "別のスコープ付きレジストリが uLoop を登録しています。そちらには触れません。",
                settingsUapOpsToolListModeLabel: "ツール一覧のモード",
                settingsUapOpsToolListModeHint:
                    "エージェントの接続が最初に読み込むツール説明の量を左右します。",
                settingsUapOpsToolListModeTooltip:
                    "フルは有効な全ツールを従来どおり説明付きで一覧します。コンパクトはコアモジュールだけを"
                    + "直接一覧し、他の有効モジュールのツールは検索と実行の 2 本(uap_tools / uap_call)経由で"
                    + "使います。一覧は短くなりますが、ツールを使う前に一段探す手間が増えます。自動(既定)は"
                    + "Claude Code ではフル(ツールの説明を必要になってから読み込むため)、それ以外の"
                    + "エージェントではコンパクトを選びます。反映は、上のモジュール切替と同じく"
                    + "次の接続からです。",
                settingsUapOpsToolListModeOptionAuto: "自動(推奨)",
                settingsUapOpsToolListModeOptionFull: "フル",
                settingsUapOpsToolListModeOptionCompact: "コンパクト",
                hubUapOpsUnavailableForAgentNoteFmt: "{0} は今回のセッションで Unity 操作ツールを受け取れません(HTTP MCP に対応しておらず、stdio 中継も起動できませんでした)。このエージェント自身のツールのみ使用できます。",
                settingsProVersionFmt: "Pro バージョン: {0}",
                settingsCliUpdateCheckButton: "CLI の更新を確認",
                settingsCliUpdateButton: "CLI を更新",
                settingsCliUpdateChecking: "npm レジストリで最新の Claude Code を確認しています...",
                settingsCliUpdateCheckFailed: "npm レジストリから最新バージョンを取得できませんでした(オフラインか、通信が遮断されています)。",
                settingsCliUpToDateFmt: "Claude Code は最新です(最新: {0})。",
                settingsCliUpdateAvailableFmt: "Claude Code {0} が利用できます(インストール済み: {1})。",
                settingsCliUpdateInstalledUnknownFmt: "最新の Claude Code: {0}(インストール済みのバージョンはまだ不明です)。",
                settingsCliUpdatingFmt: "Claude Code を更新しています...({0} 秒)",
                settingsCliUpdateDoneFmt: "更新が完了しました: {0} 新しいバージョンへ自動で再接続します(応答中の場合は応答の完了後)。",
                settingsCliUpdateFailedFmt: "更新に失敗しました(終了コード {0}): {1}",
                settingsCliUpdateTimedOut: "更新に時間がかかりすぎたため中止しました。",
                settingsCliUpdateConfirmTitle: "Claude Code の更新",
                settingsCliUpdateConfirmBodyFmt: "Claude Code 自身の更新コマンドを実行します:\n\n{0} update\n\n現在の会話は再接続するまで古いバージョンのまま動作します。",
                settingsCliUpdateConfirmButton: "更新する",
                composerPromptSuggestionFmt: "[Tab] {0}",
                settingsPromptSuggestionsLabel: "次に送る文をおすすめする",
                settingsPromptSuggestionsHelp:
                    "応答のたびに、次に送りそうな文を入力欄に薄く表示します。Tab で入力欄に入ります。",
                settingsPromptSuggestionsTooltip:
                    "Claude Code が次に送りそうな文を推測し、空の入力欄に薄い文字で表示します。Tab で入力欄に入り、そのまま送るか書き換えて送れます。勝手に送信されることはありません。何か入力すると消えます。推測には応答のたびにモデルへの小さな追加リクエストがかかります。Claude Code のみ。切り替えは再接続後に反映されます。",
                autoApproveLevelAuto: "自動(Claude が安全性を判断)",
                autoApproveShortAuto: "自動",
                hubAutoApproveDefaultChangedNote: "自動承認レベルの既定が「自動」に変わり、この設定も切り替えました。Claude Code の安全性チェックが安全と判断した操作は、コマンドやファイル編集も含めて確認なしで実行します。レベルはヘッダーからいつでも変更できます。",
                hubAutoModeUnavailableNoteFmt: "自動承認レベルは「自動」ですが、いまは自動モードを使えないため、許可カードが表示されます。\n{0}\nその間、パネルは読み取りのみの Unity 操作と元に戻せる Unity 操作だけを自動承認します。",
                hubAutoModeReasonModelFmt: "いまのモデル({0})は自動モードに対応していません。ヘッダーから別のモデルを選んでください。",
                hubAutoModeReasonPlan: "お使いのプランでは自動モードを利用できません。",
                hubAutoModeReasonSettings: "Claude Code の設定で自動モードがオフになっています。ユーザーフォルダ(~/.claude)かこのプロジェクトの settings.json に「disableAutoMode」がないか確認してください。組織が設定を管理している場合は、管理者に確認してください。",
                hubAutoModeReasonFastMode: "高速モード(fast mode)がオンの間は自動モードを使えません。高速モードをオフにしてください。",
                hubAutoModeReasonOtherFmt: "Claude Code の応答: {0}",
                hubSessionDataMissingNote: "Claude Code 側にこのセッションのデータが残っていないため、新しいセッションを開始しました(Claude Code は、しばらく使っていないセッションを自動で削除します。既定は 30 日)。上の会話ログは次のメッセージと一緒に送られ、続きから作業できます。");
        }
    }
}

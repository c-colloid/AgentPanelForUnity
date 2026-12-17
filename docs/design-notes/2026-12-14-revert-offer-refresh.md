# 2026-12-14 -- 「この依頼を元に戻す」が表示されない不具合

発端: 「依頼ごとのチェックポイントと『この依頼を元に戻す』は機能していないように思える」という
ユーザー報告。環境は Windows、Claude Code、CLI 中継を使用。症状は「リンクが一度も出ない」。

参照: `docs/design-notes/2026-11-23-request-checkpoints.md` §5・§11。

---

## 1. 切り分け

| 段階 | 確認方法 | 結果 |
|---|---|---|
| CLI が書き込み前フックを送るか | 実 CLI 2.1.346 をパネルと同じ引数(`--replay-user-messages`、`--permission-prompt-tool stdio`、default モード)で起動し、2 ターン分の全行を記録 | 送る。Write の実行前に `hook_callback` が届き、応答までファイルは作られない。`--settings` に別の PreToolUse フック(Windows のスクリプト検証ゲート相当)があっても届く |
| ターン終了後に余計な行が来て、ターンが開いたままにならないか | 同上。`result` の後に 15 秒待つ | 来るのは `system task_summary` だけ。CLI 起点のターン(2026-11-29)は開かない |
| 記録されているか | ユーザーに `Library/AgentPanel/Checkpoints` の manifest.json を見てもらった | 記録されている。最新の依頼は 22 件のエントリ、`state: open`、`undoRecorded: true` で、巻き戻せる状態 |

最新の依頼の manifest は `turns: 1`、`undoGroups` が 1 件だった。つまり依頼は 1 つの
ドメインで始まって終わり、自動継続もリロード中の中継の再接続も挟んでいない。記録が正しく、
巻き戻せる依頼があるのにリンクが出ないので、残るのは表示の判断。

## 2. 原因

会話ログの行は、ハブの `Changed` が来たときだけ `CanRevertRequest` を聞き直す
(`MessageListController.ComputeSignature`)。ところが `CanRevertRequest` の答えの一部は、
ハブのイベントが追わないエディタの状態だった:

- `EditorApplication.isCompiling` が true の間は出さない。
- `EditorApplication.isPlayingOrWillChangePlaymode` が true の間は出さない。

スクリプトを変えた依頼(Windows ではスクリプト検証ゲートがあるので、スクリプトを触る依頼は
すべて `uap_scripts_commit` を通る)は、ターン末の `UapTurnScope.EndIfActive` の
`AssetDatabase.Refresh()` でコンパイルが始まる。その直後に出るターン最後の `Changed` では
`isCompiling` が true なのでリンクは出ない。コンパイルが終わっても `Changed` は来ないため、
次にハブが何かを知らせるまで行は作り直されない。次の `Changed` は大抵ユーザーの次の送信で、
その時点ではターン実行中なのでやはり出ない。結果として「一度も出ない」。

リロード後の最初の描画がたまたまコンパイル終了後なら出るはずだが、その順序は保証されない
(Windows の実エディタでは確認できていなかった。2026-11-23 §8.1 の「確認できていない範囲」)。

## 3. 対応

`AgentHub` が、答えが変わりうるエディタのイベントの後に 1 回だけ会話ログへ `Changed` を出す
(`InstallRevertOfferRefresh`)。

| イベント | 理由 |
|---|---|
| `CompilationPipeline.compilationFinished` | エラーのあるコンパイルはリロードを伴わない |
| ドメイン読み込み(`[InitializeOnLoadMethod]`) | リロード後に組み直した会話ログに、落ち着いた時点の答えを反映する |
| `playModeStateChanged` の `EnteredEditMode` | Play 中は出さないため |

どれも `EditorApplication.delayCall` で 1 回の確認を予約し、まだコンパイル中・インポート中なら
次の delayCall に回す(コンパイルが終わるまでの間だけ)。終われば `Changed` を 1 回出して止まる。

最初の版は `EditorApplication.update` で 0.5 秒ごとに答えを見ていたが、「ずっと動き続けるのは
気持ち悪い」というユーザーの指摘で、同じブランチ内でイベント駆動に替えた。平常時は何も動かない。

`CurrentRevertOffer()` はターン中・コンパイル中・Play 中かを先に見て、そのときは記録庫を読まない。

## 4. 検証

- EditMode: `UapCheckpointRecorderTests.RevertOfferCheck_AfterARecordedRequest_OffersItAndTellsTheTranscriptOnce`
  (依頼を記録した後、イベントが予約する確認が `Changed` を 1 回出し、戻せる依頼としてその依頼を返す)。
- Windows 実機での確認はユーザーに依頼する(次のベータで、スクリプトを変える依頼の後、
  コンパイル終了後にリンクが出ること)。

## 5. 未対応・メモ

- ユーザーが貼った manifest の `title` は文字化けして見えた(UTF-8 を Shift_JIS で
  読んだ形)。記録は UTF-8 で書いており、パネルも UTF-8 で読むので表示には影響しない。
  ビューアの文字コードの問題と見ている。

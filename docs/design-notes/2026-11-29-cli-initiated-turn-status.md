# CLI が自分から始めたターンの間「待機中」と表示される不具合の修正

日付: 2026-11-29 / 対象: Core `jp.colloid.unity-agent-panel`

## 1. 症状

報告: 「Claude が動いている途中でも『待機中』表示になることがある」。

ステータスバーの「待機中」は `StatusBarView.Refresh` が
`AgentClient.State == Ready` のときにだけ出す文言で、ほかの経路はない。
つまり Claude がツールを呼んでいる最中に、クライアントの状態が `Ready` の
ままになっている。

## 2. 原因

`AgentClient` がターンを開くのは `SendUserContent`(パネルからの送信)だけ
だった。`HandleAssistant` は `Streaming` のときしか `ToolRunning` に進めず、
`HandleStreamEvent` は状態に触れない。そのため **パネルが送信していないのに
始まるターン** は、最初から最後まで `Ready` のまま流れる。

そういうターンは実在する。バックグラウンドで起動したコマンドやエージェント
(`run_in_background: true`)が終わると、CLI はモデルに
`<task-notification>` を渡し、利用者の入力なしで次のターンを始める。
[2026-09-27-background-subagent-card.md](2026-09-27-background-subagent-card.md)
§4 で「未検証」として残していた点である。

### 実証

パネル経由のセッション(`entrypoint: sdk-cli`)の CLI トランスクリプトを
調べた。`origin.kind == "task-notification"` の user エントリが、直前の
assistant の `stop_reason: end_turn` のあとに入り、そこからツール呼び出しが
続いている。

| セッション | 通知の時刻 (UTC) | 直前のターン終了 | 通知後のツール呼び出し | 続いた時間 |
|---|---|---|---|---|
| AgentPanelDemoLite 13f4… | 11-23 16:56:56 | 16:56:37 | 4 回 | 8 秒 |
| 同上 | 11-23 16:57:16 | 16:57:04 | 5 回 | 47 秒 |
| AgentPanelDemoLite 93e3… | 11-23 18:40:49 | 18:40:45 | 3 回 | 69 秒 |
| DevelopmentProject 7c32… | 11-29 11:58:16 | 11:52:51 | 6 回 | 2 分 24 秒 |

最後の行は報告当日のセッションで、2 分以上「待機中」のままツールが 6 回
走っていたことになる。

コード側は EditMode テストで固定した。`result` で `Ready` に戻したあと、
トップレベルの assistant(tool_use)行を流すと、修正前は `Ready` のまま
`TurnActive == false`、修正後は `ToolRunning` になる
(`AgentClientStateTests.CliInitiatedTurn_*`)。

### 実測できなかったこと

通知起点のターンのワイヤ列(stream-json)そのものは採取できなかった。
本セッションからのヘッドレス起動は認証エラーで落ちる(既知)。したがって
次の 2 点はトランスクリプトと既存キャプチャからの推定である。

- 通知起点のターンも `result` で終わる(print モードの各ターンは `result` を
  出す。既存フィクスチャに `result` のあとへ行が漏れる例はない)。
- ターンの最初の行は stream_event か assistant 行である。

修正はどちらにも依存しすぎない形にした(§3、§4)。

### 状態が `Ready` のままだと起きていたこと

表示だけの問題ではない。`TurnActive` を見ている箇所がすべて誤る。

- ステータスバーが「待機中」、ヘッダの busy 表示なし。
- コンポーザが送信ボタンのまま。停止ボタンが出ないので止められない。
- `CanRevertRequest` が「実行中ではない」と判断し、依頼の取り消しを出す。
- `UapTurnScope` が開かない。Undo グループとアセット更新の一括化が効かない。
- チェックポイントの記録窓が開かない。このターンのファイル変更は
  「この依頼を元に戻す」の対象外になる。
- `SessionStateBridge.TurnRunning` が false のまま。ここでドメインリロードが
  起きても「ターンが切られた」と扱われない。

## 3. 選択肢

| 案 | 内容 | 評価 |
|---|---|---|
| A: ステータスバーだけ直す | 直近に行が届いていたら「応答中」と出す | 表示は直るが、停止できない・スコープが開かないなど §2 の残りがそのまま。却下 |
| B: `task_notification` イベントでターンを開く | `system/task_notification` を合図にする | このイベントはバックグラウンドエージェントの完了通知で、バックグラウンド **コマンド**(実例の 4 件はすべてこれ)では出る保証がない。通知が来てもモデルが動かない場合もある。却下 |
| **C: 待機中に届いたターン内容でターンを開く** ✅ | `Ready` かつ開いているターンがないとき、トップレベルの assistant 行・stream_event・tool_result が届いたら CLI 起点のターンとして数える | 起点が何であれ「モデルが動いている」事実に反応する。通知の形やイベント名に依存しない。閉じるのは通常どおり `result` |

## 4. 決定(案 C)

### クライアント

- `TurnTracker.BeginCliTurn`: 開いているターンがないときだけ、数えるターンを
  1 つ開く。送信していないので ack は待たない。
- `AgentClient.OpenCliTurnIfIdle`: `Ready` かつ `!TurnActive` で、行に
  `parent_tool_use_id` がないとき、`BeginCliTurn` → `Streaming` に遷移 →
  `TurnOpenedByCli` を上げる。呼ぶのは `HandleAssistant`、`HandleStreamEvent`、
  tool_result を含む `HandleUserEcho` の先頭。そのあとは通常の処理が続くので、
  tool_use なら `ToolRunning` に進む。
- 開かない行:
  - サブエージェントの行(`parent_tool_use_id` 付き)。親のターンが終わった
    あとも動くバックグラウンドエージェントは会話のターンではなく、`result` も
    来ない。数えると無音バックストップまで「応答中」が続く。
  - `model == "<synthetic>"` の assistant 行。CLI 自身が書いた文言で、
    モデルは動いていない。
  - `Ready` 以外の状態。`Starting`(再開・中継の再接続)では従来どおり。

### ハブ

`OnTurnOpenedByCli` は、送信時(`SendUserMessage`)と同じものをこのターンに
与える。利用者の吹き出しは作らない。

1. チェックポイント: `UapCheckpointRecorder.ContinueRequest()`。自動継続と
   同じ扱いで、直前の依頼のチェックポイントを開き直す。バックグラウンド作業を
   起動した依頼の続きなので、その依頼の取り消しに含めるのが正しい。
2. `UapTurnScope.BeginIfNeeded()`。

閉じるのは既存の経路だけ。`result` なら `OnTurnCompleted`、来なければ
`AbortOpenTurn`(無音バックストップ、プロセス死亡、破棄)。

状態遷移が先に起きるので、ステータスバーの再描画と
`SessionStateBridge.TurnRunning` の反映は既存の `OnStateChanged` が行う。
`StatusBarView` は変更していない。

## 5. 残るリスク

- **`result` が来ない場合。** §2 の推定が外れて通知起点のターンが `result` を
  出さないなら、ターンは無音 10 分で強制終了し、「CLI から10分間応答が
  なかった」の注記が出る。その間も送信はできる(ターン中の送信は割り込み
  として通る)。実機で通知起点のターンを 1 回流し、完了後に「待機中」へ
  戻ることを確かめる必要がある(未実施)。
- **バックグラウンド作業だけが動いている間。** 親のターンが終わり、
  バックグラウンドのコマンドやエージェントがまだ動いている間は、モデルは
  動いていないので「待機中」のまま。エージェントはカードの
  「バックグラウンド」タグで分かるが、コマンドには表示がない。今回の対象外。

## 6. 回帰ガード

- `AgentClientStateTests.CliInitiatedTurn_ToolUseWhileIdle_OpensATurn_AndItsResultClosesIt`
- `AgentClientStateTests.CliInitiatedTurn_StreamEventWhileIdle_OpensATurn_AndDeliversTheDelta`
- `AgentClientStateTests.CliInitiatedTurn_CanBeInterrupted`
- `AgentClientStateTests.SubagentLineWhileIdle_DoesNotOpenATurn`
- `AgentClientStateTests.SyntheticAssistantLineWhileIdle_DoesNotOpenATurn`
- `AgentClientStateTests.TurnTracker_BeginCliTurn_OpensOnlyWhenNoTurnIsOpen`
- `AgentHubAbortOpenTurnTests.CliInitiatedTurn_OpensTheTurnScope_AndItsResultClosesIt`
- `AgentHubAbortOpenTurnTests.StalledCliInitiatedTurn_ReleasesTheTurnScope`

`TurnOpenedByCli` は `WireClientForTests` の固定セットに入れていない。
待機中のクライアントへ行を流すテストは多く、それぞれがターンスコープを
開いたままにしないためである。ハブの反応を試すテストは
`WireTurnOpenedByCliForTests` で明示的に購読する。

# 久しぶりに開くと「プロセスが終了しました」を繰り返して止まる(2027-01-01)

報告: 久しぶりのプロジェクトを開くと「エージェントのプロセスが終了しました(process
exited)。再接続しています...」が 3 回出たあと自動再接続が止まり、新規セッションを
始めるしかなくなる。何度か起きている。

## 1. 原因

Claude Code は、使われていないセッションの記録(`~/.claude/projects/` の `.jsonl`)を
`cleanupPeriodDays`(既定 30 日)で削除する。パネルは自分の `SessionCache.json` に
前回のセッション ID を持ち続けるので、削除後に開くと、存在しない ID を `--resume` に渡す。

CLI 2.1.358 での実測(存在しない ID を指定):

- stdout に `result` が 1 行。`is_error:true`、`result` フィールドなし、
  `errors:["No conversation found with session ID: ..."]`、
  `startup_failure_reason:"resume_target_not_found"`
- stderr に同じ文。終了コード 1。`system/init` も `initialize` への応答も出ない

パネル側の問題は 3 つ。

1. 再接続は毎回同じ ID で行うので、必ず同じ失敗になる。「再接続」ボタンも同じ。
2. 理由は `errors[]` にあるが読んでいなかった。表示は「ログイン状態を確認」で、的外れ。
3. `AgentClient.HandleResult` がこの `result` で `Starting` → `Ready` に進めていた。
   接続待ちのメッセージがあると、終了直前のプロセスへ送ってしまう。

プロジェクトフォルダの移動や `~/.claude` の消去でも同じ状態になる(CLI は作業フォルダ
ごとに記録を探す)。

## 2. 対応

- `ResultMessage` が `startup_failure_reason` と `errors[]` を読む。
- `Starting` 中の起動失敗の `result` は `TurnCompleted` ではなく `StartupFailed` を上げ、
  状態は `Starting` のままにする。続くプロセス終了で `Errored` になる。
- `AgentClient.ResumeTargetMissing`: 理由コード、`errors[]` の文、stderr の文のどれかで立つ
  (後ろ 2 つは理由コードのない CLI 用)。
- `AgentHub.RecoverFromMissingSession`: ID を捨て、会話ログは残し、新しいセッションで
  起動する。次のメッセージに `ConversationHandover` で会話を添える(ACP の再開失敗と同じ扱い)。
  クラッシュ回数には数えない。再起動は ID なしなので、ループしない。
- 引き継ぎ待ちの印は `SessionState` にあり、エディタ再起動で消える。会話ログがあるのに
  ID がない状態で起動したら、`StartClient` が印を付け直す。
- 履歴のピン留め・名前・グループは、新しい ID が分かった時点で移す(`LostSessionId`)。

## 3. 限界

- 引き継げるのはパネルに残っている会話の文章(末尾 24,000 文字まで)で、ツール結果の
  全文や圧縮前の文脈は戻らない。元の記録は CLI が削除済み。
- 新しいセッションなので、モデルは設定の既定値になる。
- 長く残したい場合は `~/.claude/settings.json` の `cleanupPeriodDays` を大きくする。
  利用者の CLI 設定なので、パネルからは変更しない。

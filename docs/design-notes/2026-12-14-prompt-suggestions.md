# 2026-12-14 -- 次に送る文のおすすめ(prompt suggestions)

発端: 「会話途中で、次に入力する文のおすすめがあったら自動入力できる機能(Claude アプリや
デスクトップアプリにある機能)を実装したい」という要望。

---

## 1. CLI 側の仕組み(実測)

Claude Code CLI 2.1.346 を、パネルと同じ stream-json の引数で起動して確かめた。

- initialize の制御要求に `promptSuggestions: true` を入れると、各ターンの `result` の
  約 1 秒後に、次の 1 行が届く。
  `{"type":"prompt_suggestion","suggestion":"run it and show me the output","uuid":"...","session_id":"..."}`
- コマンドライン引数 `--prompt-suggestions true` でも有効になる。ただし採用したのは
  initialize の項目のほう。古い CLI は知らない initialize の項目を無視するが、知らない
  引数を渡すと起動できなくなるため。
- この行はターンの内容ではない。ターンを開きも閉じもせず、`result` の後に届く。

## 2. パネル側

| 層 | 変更 |
|---|---|
| Core/Protocol | `InboundType.PromptSuggestion` と `PromptSuggestionMessage` を追加。中身が空の行は捨てる。`OutboundMessages.Initialize` に `promptSuggestions` 引数を足した。false のときの出力は従来と 1 バイトも変わらない |
| Core/Client | `AgentClientOptions.PromptSuggestions` と `AgentClient.PromptSuggestionReceived` を追加。ターン状態には触れない |
| AgentHub | `PromptSuggestion` に最新の 1 件を持つ。設定が OFF のとき、ターンがすでに走っているとき(利用者が先に送った)は受け取らない。消えるのは、送信したとき、CLI が自分でターンを始めたとき、クライアントを作り直したとき、設定を OFF にしたとき |
| ComposerView | 入力欄が空で、ターンが走っておらず、許可待ちでもないとき、プレースホルダーに `[Tab] おすすめ文` を斜体・薄い色で出す。Tab で入力欄に入れ、カーソルを末尾に置く。**勝手には送らない**。何か入力すると隠れる |
| 設定 | 表示 > 「次に送る文をおすすめする」(既定 ON)。起動時に CLI へ渡す設定なので、変えると再接続の案内が出る(`SettingsChangeDetector`) |

ACP エージェントには送らない(ACP にこの仕組みはない)。

## 3. 決めたこと

- **自動送信はしない。** Claude アプリと同じく、Tab で入力欄に入るまで。誤送信は
  取り消せないため。
- **Tab は入力欄が空でおすすめが出ているときだけ奪う。** スラッシュコマンドの候補表示中は
  そちらの Tab が先に効く。文字が入っていれば普通の Tab のまま。
- **既定 ON。** 推測には CLI 側で小さな追加リクエストがかかるので、ツールチップに書いた。
  気になる利用者は OFF にできる。
- 中継のリプレイ中に届いた行も受け取る。最後のターンの後に届いたものなら、まだ有効なため。

## 4. 確認

- EditMode テスト(`PromptSuggestionTests`、`AgentClientStateTests` に 2 件): 行の解析、
  空の行を捨てること、initialize の出力(OFF のとき従来と同一、ON のときフックと併記)、
  クライアントのイベントとターン状態、ハブの保持と設定 OFF 時の無視、入力欄の表示・Tab・非表示条件。
- 実機の Unity での見た目と Tab 操作は未確認。利用者に確認を頼む。

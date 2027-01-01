![Unity 2022.3+ / Unity 6](https://img.shields.io/badge/Unity-2022.3%2B%20%7C%206-333) ![Editor only](https://img.shields.io/badge/Editor--only-yes-333) ![Core license: MIT](https://img.shields.io/badge/Core%20license-MIT-333)

# Agent Panel for Unity

*English: [README.en.md](README.en.md)* · ドキュメントサイト: <https://agentpanel.futeikei.com/>

コーディングエージェントを Unity エディタの中で使うためのチャットパネルです。Claude Code を中心に、Codex・Grok Build などの ACP 対応 CLI にも切り替えられます。エディタにドッキングしたパネルから、コードを書く・ファイルを直す・シーンを操作するといった作業をエージェントに頼めます。操作は Claude Code の安全性チェックが 1 件ずつ審査し(毎回カードで確認する設定にもできます)、スクリプトの再コンパイルをまたいでも会話は続きます。

## 対応エージェント

| エージェント | 接続方法 |
|---|---|
| **Claude Code** / Anthropic | 標準接続 |
| **Codex** / OpenAI | ACP 接続 |
| **Grok Build** / xAI | ACP 接続 |
| **Gemini CLI** / Google | ACP 接続 |
| **カスタム ACP** / Qwen Code・Kimi CLI など | コマンド・引数を手動設定 |

**設定でエージェントを選択 → 接続 → ヘッダーでモデルを選択。**

[エージェントの導入・切り替え](docs/guide/agents/README.md) · [モデルの選択方法](docs/guide/sessions-and-models.md#モデルの選択)

### シーン編集の使用例

| Claude Code | Codex | Grok Build |
|---|---|---|
| [![ライト追加とオブジェクト拡大](docs/images/agents/claude-common-task-with-request.png)](docs/AGENT-SHOWCASE.md#共通の使い方シーン編集と変更点の確認) | [![3 個の Crate の配置と色分け](docs/images/agents/codex-common-task-with-request.png)](docs/AGENT-SHOWCASE.md#共通の使い方シーン編集と変更点の確認) | [![ライトの色・強度の調整](docs/images/agents/grok-x-search.png)](docs/AGENT-SHOWCASE.md#共通の使い方シーン編集と変更点の確認) |
| ライト追加・オブジェクト拡大 | オブジェクト配置・色分け | ライトの色・強度の調整 |

[使用例・切り替え方法](docs/AGENT-SHOWCASE.md) · [画像生成](docs/AGENT-SHOWCASE.md#画像生成素材を作ってシーンに適用) · [X 検索](docs/AGENT-SHOWCASE.md#x-検索調べた内容を制作に活かす)

| チャット | 許可カード | 設定画面 |
|---|---|---|
| ![チャット画面](docs/images/chat.png) | ![許可カード](docs/images/permission-card.png) | ![設定画面](docs/images/settings.png) |

## できること

- **チャット** — 応答はストリーミングで表示されます。スラッシュコマンドの補完、思考の要約、サブエージェントの進捗カード、質問カード(選択肢で回答)に対応しています。
- **自動承認と許可カード** — 既定では Claude Code の安全性チェックが操作を審査し、安全なものは確認なしで実行します。自分で確認したいときは、ファイル編集やコマンド実行の前に「許可 / 常に許可 / 拒否」を選ぶカードを出せます(拒否には理由を添えられます)。
- **Unity の文脈を渡す** — Hierarchy / Project の選択、Console のエラー、ドラッグしたアセット、画像をワンクリックで添付できます。
- **Unity 操作ツール** — エージェントが C# を書かずにシーン・コンポーネント・アセットを操作し、検索やスクリーンショットも行えます。1 ターン分は Undo 1 回で戻せます。
- **スクリプト検証ゲート** — エージェントが書いた C# はコンパイルが通ってから Assets に入ります(Windows)。
- **ドメインリロード耐性** — 再コンパイルやエディタ再起動の後も同じセッションに自動で再接続します。
- **履歴・モデル切替・パネル内ログイン** — 過去のセッションの復元、モデルの切替、CLI へのログインをパネル内で済ませられます。
- **Claude 以外のエージェント** — Codex、Grok Build など ACP 対応の CLI にも切り替えられます。
- **日本語 / English** — UI は OS 言語に追従し、設定で切り替えられます。

操作の詳細は [操作ガイド](docs/USER-GUIDE.md) を参照してください。

## 必要要件

| 項目 | 内容 |
|---|---|
| Unity | 2022.3 LTS 以降(Unity 6 系を含む) |
| OS | Windows で検証しています。macOS / Linux は動く想定ですが未検証です |
| Claude Code CLI | 最新版を推奨。未導入ならパネルの案内から導入できます |
| Claude アカウント | サブスクリプションでのログインを推奨(API キーでも可) |

エージェントごとのサインイン手順(画面つき)は [Claude Code](docs/guide/agents/claude-code.md) · [Codex](docs/guide/agents/codex.md) · [Grok Build](docs/guide/agents/grok-build.md) · [Gemini CLI](docs/guide/agents/gemini-cli.md) · [その他の ACP エージェント](docs/guide/agents/custom-acp.md) を参照してください。

## インストール

必須の依存パッケージはありません([UITK Font Fix](https://github.com/c-colloid/UITKFontFix) が入っていれば CJK フォント設定を自動で引き継ぎますが、無くても動きます)。VCC / ALCOM を使っているなら **方法 1**、それ以外は **方法 2** が簡単です。

### 方法 1: VCC / ALCOM に追加

1. VCC なら **Settings > Packages > Add Repository**、ALCOM なら **Resources > Repositories > Add Repository** を開き、次の URL を貼り付けて **Add** を押します。

   ```
   https://c-colloid.github.io/vpm/index.json
   ```

2. プロジェクトの **Manage Project**(ALCOM では **Manage**)を開き、**Agent Panel for Unity** の **+** を押します。一覧が長いときは検索欄に「Agent」と入れます。
3. 以後の更新は同じ一覧に出る **Update** ボタンです。

![ALCOM の Add Repository に URL を入れた状態](docs/images/install/alcom-add-repository.png)

![Manage Packages の一覧に Agent Panel for Unity が出た状態](docs/images/install/alcom-manage-project.png)

### 方法 2: Unity Package Manager に Git URL を追加

Git がインストールされている必要があります(無ければ [git-scm.com](https://git-scm.com/) から入れて Unity を再起動)。

1. **Window > Package Manager** を開きます。
2. 左上の **+** から **Add package from git URL...**(Unity 6 では **Install package from git URL...**)を選びます。
3. 次の URL を貼り付けて **Add**(Unity 6 では **Install**)を押します。

   ```
   https://github.com/c-colloid/AgentPanelForUnity.git?path=jp.colloid.unity-agent-panel
   ```

4. 以後の更新は Package Manager でパッケージを選んで **Update** です。

![Package Manager 左上の + メニュー](docs/images/install/upm-add-menu.png)

![Git URL の入力欄に URL を貼った状態](docs/images/install/upm-git-url.png)

![In Project に Agent Panel for Unity が並んだ状態](docs/images/install/upm-in-project.png)

### 方法 3: zip

[最新リリース](https://github.com/c-colloid/AgentPanelForUnity/releases/latest) の `jp.colloid.unity-agent-panel-<バージョン>.zip` を、Unity プロジェクトの `Packages/jp.colloid.unity-agent-panel/` に展開します(`package.json` がそのフォルダ直下に来る形)。更新は zip の差し替えです。

### ベータ版を試す

作業がひとつ終わるごとに `X.Y.Z-beta.N` のベータ版が出ます。安定版はそれをまとめて、数日から週単位で出します。ベータ版は次の経路で受け取れます(通常の導入では見えません)。

- **VCC / ALCOM**: VCC は **Settings > Packages > Show Pre-release Packages**、ALCOM は設定の **プレリリース版を表示** をオンにすると、同じ一覧にベータ版が並びます。
- **Git URL**: URL の末尾に `#beta` を付けます。

  ```
  https://github.com/c-colloid/AgentPanelForUnity.git?path=jp.colloid.unity-agent-panel#beta
  ```

- **zip**: [Releases](https://github.com/c-colloid/AgentPanelForUnity/releases) で **Pre-release** の印が付いたものです。

## はじめかた

1. **Window > Agent Panel** を開きます。
2. CLI が無い・未ログインなら、パネルのカードの案内に従って導入とログインを済ませます。
3. ステータスバーが「待機中」になれば、メッセージを送れます。

![Window メニューの Agent Panel](docs/images/install/upm-window-menu.png)

## Core と Pro

この README で導入するのは **Core**(`jp.colloid.unity-agent-panel`、MIT)で、単体ですべての基本機能が動きます。別売の **Agent Panel Pro**(`jp.colloid.agent-panel-pro`、[PolyForm Internal Use License 1.0.0](https://polyformproject.org/licenses/internal-use/1.0.0): 内部利用と改変は可、配布は不可)を追加すると、プレハブのオーバーライド操作、アニメーション / マテリアル編集、ライトマップベイク(Bakery 対応)、エディタ UI の自動操作、VRChat SDK3(共通 / アバター / ワールド)/ Udon / UdonSharp / NDMF / Modular Avatar / VRCFury / Avatar Optimizer / lilycalInventory / lilToon / TextMesh Pro VRC Fallback Font JP / UniVRM / MagicaCloth2 / Final IK / ProBuilder などの同梱プロファイルが使えるようになります。Pro は購入時に受け取るレジストリ URL と製品キーを 設定 > 接続 > **Agent Panel Pro の更新** に入力するだけで導入でき、以後は Package Manager または VCC / ALCOM から更新できます(詳細は [設定画面リファレンス](docs/guide/settings.md))。

### モデリング比較(Core / Pro)

同じランタンを、同じ指示で作成した比較です。

![ランタン Core 版と Pro 版の比較](docs/images/lantern-core-vs-pro.png)

Core 版でもプリミティブを組み合わせたランタンの形は作れます。取っ手の継ぎ目や円柱の角が見え、炎も単色の楕円です。形状確認用のプロトタイプとしては十分ですが、ゲームのシーンにそのまま配置すると、質感の面で浮いてしまいます。

Pro 版では、屋根や取っ手の曲面が滑らかになり、金属の錆びた質感や、発光する炎も表現できます。完成したランタンは 1 つのオブジェクトにまとまるため、シーンへの配置や、後からの形状修正も容易です。そのまま使用できる製品品質のプロップに仕上がります。

## ドキュメント

- [ドキュメントサイト](https://agentpanel.futeikei.com/) — 操作ガイド・使用例・変更履歴を検索付きで読めるサイト(内容は以下の Markdown と同じ)
- [操作ガイド](docs/USER-GUIDE.md) — 目的別の目次。はじめに、エージェント別のサインイン手順、画面とチャット、チップと添付、許可カード、履歴、Unity 操作ツール、設定リファレンス、困ったときは
- [CHANGELOG](jp.colloid.unity-agent-panel/CHANGELOG.md) — 変更履歴
- [docs/](docs/README.md) — アーキテクチャと設計ノート
- [CONTRIBUTING.md](CONTRIBUTING.md) — 開発・テスト・リリース手順

## ライセンス

パッケージごとに異なります。

- **Core**(`jp.colloid.unity-agent-panel`、この README で導入するもの): [MIT License](jp.colloid.unity-agent-panel/LICENSE.md)
- **Agent Panel Pro**(`jp.colloid.agent-panel-pro`、別売): [PolyForm Internal Use License 1.0.0](https://polyformproject.org/licenses/internal-use/1.0.0)(MIT ではありません)。条文と作者からの追加許諾は Pro パッケージ内の `LICENSE.md` / `LICENSE-ADDITIONAL.md` にあります

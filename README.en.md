![Unity 2022.3+ / Unity 6](https://img.shields.io/badge/Unity-2022.3%2B%20%7C%206-333) ![Editor only](https://img.shields.io/badge/Editor--only-yes-333) ![Core license: MIT](https://img.shields.io/badge/Core%20license-MIT-333)

# Agent Panel for Unity

*日本語: [README.md](README.md)* · 📖 Documentation site: <https://agentpanel.futeikei.com/en/>

A chat panel that puts a coding agent inside the Unity Editor. Claude Code is the default, and Codex, Grok Build and other ACP-capable CLIs can be selected instead. From a docked panel you can ask the agent to write code, fix files and work on the scene. Claude Code's safety check reviews each action (or have every one ask on a card), and the conversation survives script recompiles.

## Supported agents

| Agent | Connection |
|---|---|
| **Claude Code** / Anthropic | Native |
| **Codex** / OpenAI | ACP connection |
| **Grok Build** / xAI | ACP connection |
| **Gemini CLI** / Google | ACP connection |
| **Custom ACP** / Qwen Code, Kimi CLI and others | Configure command and arguments |

**Select an agent in Settings → connect → choose a model in the header.**

[Agent setup and switching](docs/guide/agents/README.en.md) · [Model selection](docs/guide/sessions-and-models.en.md#choosing-a-model)

### Scene-editing examples

| Claude Code | Codex | Grok Build |
|---|---|---|
| [![Adding a light and resizing an object](docs/images/agents/claude-common-task-with-request.png)](docs/AGENT-SHOWCASE.en.md#shared-workflow-edit-and-review-a-scene) | [![Arranging and coloring three crates](docs/images/agents/codex-common-task-with-request.png)](docs/AGENT-SHOWCASE.en.md#shared-workflow-edit-and-review-a-scene) | [![Adjusting light colors and intensity](docs/images/agents/grok-x-search.png)](docs/AGENT-SHOWCASE.en.md#shared-workflow-edit-and-review-a-scene) |
| Add a light and resize an object | Arrange and color objects | Adjust light color and intensity |

[Examples and switching agents](docs/AGENT-SHOWCASE.en.md) · [Image generation](docs/AGENT-SHOWCASE.en.md#image-generation-create-and-apply-materials) · [X search](docs/AGENT-SHOWCASE.en.md#x-search-bring-research-into-your-scene)

| Chat | Permission card | Settings |
|---|---|---|
| ![Chat](docs/images/chat.png) | ![Permission card](docs/images/permission-card.png) | ![Settings](docs/images/settings.png) |

## What it does

- **Chat** — streamed replies, slash-command completion, thinking summaries, subagent progress cards and question cards you answer by clicking.
- **Auto-approve and permission cards** — by default Claude Code's safety check reviews each action and runs the safe ones without asking. To decide yourself, have a card ask Allow, Always or Deny (with an optional reason) before a file edit or command runs.
- **Unity context** — attach the Hierarchy / Project selection, Console errors, dragged assets and images with one click.
- **Unity tools** — the agent edits scenes, components and assets, searches and takes screenshots without writing C#. One turn undoes with a single Undo.
- **Script verification gate** — C# written by the agent reaches Assets only after it compiles (Windows).
- **Domain-reload resilience** — the same session reconnects after a recompile or an editor restart.
- **History, model picker, in-panel login** — restore past sessions, switch models and log the CLI in without leaving the panel.
- **Other agents** — switch to Codex, Grok Build or any ACP-capable CLI.
- **English / Japanese** — the UI follows the OS language and can be switched in Settings.

See the [user guide](docs/USER-GUIDE.en.md) for details.

## Requirements

| Item | Details |
|---|---|
| Unity | 2022.3 LTS or later, including Unity 6 |
| OS | Verified on Windows. macOS / Linux should work but are untested |
| Claude Code CLI | Latest release recommended; the panel can install it for you |
| Claude account | Subscription login recommended (an API key also works) |

Step-by-step sign-in guides with screenshots: [Claude Code](docs/guide/agents/claude-code.en.md) · [Codex](docs/guide/agents/codex.en.md) · [Grok Build](docs/guide/agents/grok-build.en.md) · [Gemini CLI](docs/guide/agents/gemini-cli.en.md) · [other ACP agents](docs/guide/agents/custom-acp.en.md).

## Installation

No required package dependencies ([UITK Font Fix](https://github.com/c-colloid/UITKFontFix) is picked up for CJK fonts when present, but is optional). Use **option 1** if you manage the project with VCC / ALCOM, otherwise **option 2**.

### Option 1: add to VCC / ALCOM

1. In VCC open **Settings > Packages > Add Repository**; in ALCOM open **Resources > Repositories > Add Repository**. Paste the URL below and press **Add**.

   ```
   https://c-colloid.github.io/vpm/index.json
   ```

2. Open **Manage Project** (**Manage** in ALCOM) for the project and press **+** next to **Agent Panel for Unity**. Type "Agent" in the search box to narrow a long list.
3. Later updates show up as an **Update** button in the same list.

![ALCOM Add Repository dialog with the URL entered](docs/images/install/alcom-add-repository.png)

![Agent Panel for Unity in the Manage Packages list](docs/images/install/alcom-manage-project.png)

### Option 2: Git URL in the Package Manager

Git must be installed (get it from [git-scm.com](https://git-scm.com/) and restart Unity if not).

1. Open **Window > Package Manager**.
2. Press **+** in the top-left corner and choose **Add package from git URL...** (**Install package from git URL...** on Unity 6).
3. Paste the URL below and press **Add** (**Install** on Unity 6).

   ```
   https://github.com/c-colloid/AgentPanelForUnity.git?path=jp.colloid.unity-agent-panel
   ```

4. To update later, select the package in Package Manager and press **Update**.

![The + menu in the top-left corner of Package Manager](docs/images/install/upm-add-menu.png)

![The Git URL field with the URL pasted](docs/images/install/upm-git-url.png)

![Agent Panel for Unity listed under In Project](docs/images/install/upm-in-project.png)

### Option 3: zip

Extract `jp.colloid.unity-agent-panel-<version>.zip` from the [latest release](https://github.com/c-colloid/AgentPanelForUnity/releases/latest) into `Packages/jp.colloid.unity-agent-panel/` in your project (so that `package.json` sits directly in that folder). Update by replacing the folder.

### Trying a beta

Every finished piece of work ships as a beta, `X.Y.Z-beta.N`; a stable release bundles them every few days to weeks. Betas are invisible to a normal install and reach you through these routes:

- **VCC / ALCOM**: turn on **Settings > Packages > Show Pre-release Packages** in VCC, or **Show pre-release packages** in ALCOM's settings, and the betas appear in the same list.
- **Git URL**: append `#beta` to the URL.

  ```
  https://github.com/c-colloid/AgentPanelForUnity.git?path=jp.colloid.unity-agent-panel#beta
  ```

- **zip**: the entries marked **Pre-release** under [Releases](https://github.com/c-colloid/AgentPanelForUnity/releases).

## Getting started

1. Open **Window > Agent Panel**.
2. If the CLI is missing or you are not logged in, follow the card in the panel to install and log in.
3. Once the status bar says "Idle", send a message.

![Window menu with the Agent Panel entry](docs/images/install/upm-window-menu.png)

## Core and Pro

This README installs **Core** (`jp.colloid.unity-agent-panel`, MIT), which works on its own. The separately sold **Agent Panel Pro** (`jp.colloid.agent-panel-pro`, [PolyForm Internal Use License 1.0.0](https://polyformproject.org/licenses/internal-use/1.0.0): internal use and modification allowed, no distribution) adds prefab override tools, animation / material editing, lightmap baking (with Bakery support), editor UI automation and bundled profiles for VRChat SDK3 (Base, Avatars and Worlds) / Udon / UdonSharp / NDMF / Modular Avatar / VRCFury / Avatar Optimizer / lilycalInventory / lilToon / TextMesh Pro VRC Fallback Font JP / UniVRM / MagicaCloth2 / Final IK / ProBuilder and others. To install Pro, enter the registry URL and product key you receive at purchase under Settings > Connection > **Agent Panel Pro updates**; updates then come through Package Manager or VCC / ALCOM (see the [settings reference](docs/guide/settings.en.md)).

### Modeling comparison (Core / Pro)

Both lanterns were made from the same instruction.

![Lantern modeling comparison, Core and Pro](docs/images/lantern-core-vs-pro.en.png)

Core can build the shape of a lantern out of primitives. The seams on the handle and the corners of the cylinders are visible, and the flame is a plain, single-color oval. It is enough for checking the shape as a prototype, but placed in a game scene as-is, the materials look out of place.

With Pro, the roof and handle have smooth curved surfaces, and the metal can have a rusted texture with a glowing flame. The finished lantern is a single object, so it is easy to place in a scene and to adjust the shape later. It comes out as a production-quality prop that can be used as-is.

## Documentation

- [Documentation site](https://agentpanel.futeikei.com/en/) — the user guide, showcase and changelog with search (same content as the Markdown below)
- [User guide](docs/USER-GUIDE.en.md) — a task-based index: getting started, per-agent sign-in, layout and chat, chips and attachments, permission cards, history, Unity tools, settings reference, troubleshooting
- [CHANGELOG](jp.colloid.unity-agent-panel/CHANGELOG.md)
- [docs/](docs/README.md) — architecture and design notes
- [CONTRIBUTING.md](CONTRIBUTING.md) — development, tests and releases

## License

Each package has its own license.

- **Core** (`jp.colloid.unity-agent-panel`, what this README installs): [MIT License](jp.colloid.unity-agent-panel/LICENSE.md)
- **Agent Panel Pro** (`jp.colloid.agent-panel-pro`, sold separately): [PolyForm Internal Use License 1.0.0](https://polyformproject.org/licenses/internal-use/1.0.0) (not MIT). The license text and the licensor's additional permissions ship inside the Pro package as `LICENSE.md` / `LICENSE-ADDITIONAL.md`

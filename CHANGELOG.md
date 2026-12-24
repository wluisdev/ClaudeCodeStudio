# Changelog

All notable changes to Claude Code Studio are documented here. Format loosely follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [1.1.13] - 2026-12-24

### Added

- **Claude Opus 5.6 and Claude Sonnet 5.6.** Both models are in the model picker, the `/model` list and the fallback model setting. The Usage window prices them at their own rates (Opus 5.6 at $4 / $20 per million input / output tokens, Sonnet 5.6 at $2 / $10) instead of the older Opus 5 and Sonnet 5 rates their names would otherwise have matched.

## [1.1.12] - 2026-12-18

### Fixed

- **F5 in the chat panel cleared the chat instead of running the project** ([#35](https://github.com/wluisdev/ClaudeCodeStudio/issues/35)). The panel's built-in browser kept its own shortcuts, so F5 reloaded the panel, which emptied the chat view, and Visual Studio never got the key. Browser shortcuts (reload, print, developer tools) are now off in the panel, and function keys run their Visual Studio command even while the chat has focus: F5 starts debugging without pressing Esc first, and the same goes for F6, F9, F10 and the other function key bindings, including ones you customized. Ctrl+Tab also switches windows from the panel. Copy, paste, undo and the chat's own shortcuts (Ctrl+F, Ctrl+L, Ctrl+↑/↓, Ctrl+mouse wheel) work as before.

## [1.1.11] - 2026-12-04

### Added

- **Auto permission mode** ([#31](https://github.com/wluisdev/ClaudeCodeStudio/issues/31)). The permission selector has a new "auto" option that starts Claude Code in its auto mode: a safety check approves low-risk actions on its own, blocks risky ones, and hands the ones it can't decide to you. Those open the usual permission modal with the reason auto mode gave, and "Allow for session" works there too. An action the safety check blocked is tagged "Blocked by auto mode" in the chat instead of looking like a failed command. If auto mode isn't available for your account, model or organization, the chat says so and Claude Code asks for approval as usual.

### Changed

- **The permission mode is remembered** ([#31](https://github.com/wluisdev/ClaudeCodeStudio/issues/31)). The mode picked last comes back when Visual Studio reopens, instead of resetting to "ask". The one exception is "yolo", which still has to be picked again in each new Visual Studio session, so skipping every prompt never comes back on its own.

### Fixed

- **`/clear` did nothing** ([#31](https://github.com/wluisdev/ClaudeCodeStudio/issues/31)). The Claude Code CLI ignores `/clear` when it runs inside the extension, so typing it had no effect. It now starts a new chat, the same as the New chat button (✎) in the top bar.

## [1.1.10] - 2026-12-03

### Fixed

- **Signing in without a Claude account was rejected as "Not signed in"** ([#25](https://github.com/wluisdev/ClaudeCodeStudio/issues/25)). The sign-in check only recognized a Claude account login, so an API key, an `ANTHROPIC_AUTH_TOKEN` gateway with a custom `ANTHROPIC_BASE_URL`, or a cloud provider blocked every message even though the CLI worked. When there is no Claude account, the extension now asks the CLI (`claude auth status`) and lets messages through when it reports a login. The title bar shows the sign-in method (for example "API key" or "Auth token") instead of "Not signed in". If the CLI can't be asked, messages are no longer blocked; a real authentication error still shows the sign-in card.

## [1.1.9] - 2026-11-24

### Added

- **Add the current file to the chat** ([#28](https://github.com/wluisdev/ClaudeCodeStudio/issues/28)). A new composer button attaches the file open in the editor, the same way "Add file" does but without the file dialog. It reads the editor's text, so unsaved changes are included.
- **The "@" file picker starts with the files you have open** ([#28](https://github.com/wluisdev/ClaudeCodeStudio/issues/28)). Typing "@" with nothing after it now lists the active file and the other documents open in Visual Studio first, tagged "active" and "open", instead of the solution root. Matching is also more forgiving: after name and path matches, letters in order find a file by abbreviation, so "@atwc" finds `AgentToolWindowControl`.

### Fixed

- **Top bar buttons were cut off in a narrow tool window** ([#27](https://github.com/wluisdev/ClaudeCodeStudio/issues/27)). The "Claude Code Studio" title wrapped over several lines and the rightmost buttons (Commands and Settings) fell out of view. The title now truncates on one line and collapses to the logo when space runs out, and buttons that still don't fit move into a "⋯" menu. History, Commands and Settings always stay visible.
- **Opus Plan showed a false "Fell back to Sonnet 5" divider.** Opus Plan runs Opus while planning and Sonnet otherwise, so the model that answered never matched the picked one and every reply was flagged as a fallback. Either family now counts as Opus Plan working as intended, and a real fallback to another model still shows the divider.
- **History and resume showed Sonnet 5 for an Opus Plan session.** The session file only records the model each reply actually ran on, so the Opus Plan pick was lost and resuming switched the picker to Sonnet 5. The model you picked is now remembered per session, and History and resume prefer it, falling back to the session file for older sessions.

## [1.1.8] - 2026-11-09

### Added

- **Claude Sonnet 5.5 and Claude Fable 5.2 in the model picker.** Both new models are selectable from the model dropdown and the `/model` command, and are now available as fallback models too. Cost tracking in the Usage window knows their rates, including the lower cache-read prices (Sonnet 5.5 reads at $0.10 per 1M, Fable 5.2 at $0.20), and model ids like `claude-sonnet-5-5` and `claude-fable-5-2` are no longer mis-priced against their predecessors.

## [1.1.7] - 2026-09-25

### Added

- **History shows the last model used in each session** ([#21](https://github.com/wluisdev/ClaudeCodeStudio/issues/21)). Each entry now lists the model of the session's last reply next to the date, message count, and tokens (hover it for the full model id). Resuming a session on a different model than the one it last used makes the CLI re-read the whole conversation without the prompt cache, which shows up as a usage spike on long sessions; the model in the list makes that visible before you resume.
- **Resuming a session restores the model it last used** ([#21](https://github.com/wluisdev/ClaudeCodeStudio/issues/21)). The model picker is a global pick, so resuming a session that last ran on a different model stayed on whatever was selected, which forces a full prompt-cache miss even inside the cache window. Resuming (or forking) a session from History now quietly switches the picker to that session's own model, with a discreet "Resumed on <model>" marker where the resumed conversation picks up. It does not change the default new chats start with, and switching the model yourself afterward works as usual.
- **A heads-up when a resumed session's prompt cache has likely expired** ([#21](https://github.com/wluisdev/ClaudeCodeStudio/issues/21)). Resuming a large session (over 50k tokens of context) that has been idle longer than its prompt cache lasts now adds a quiet marker, such as "Idle for 7.4h · the next reply re-caches the full context (~48.7k tokens)", so the usage spike on that first reply isn't a surprise. The cache lifetime is read from the session itself (5 minutes or 1 hour, depending on the plan) rather than assumed. It's informational only.

### Fixed

- **Resizing the plan or permission modal could reject the request.** Dragging the modal's resize grip and releasing the mouse outside the modal counted as a click on the dark backdrop, which closed the modal and denied the pending tool (or rejected the plan) on the spot. Modals now only close from the backdrop when the click also started there, so a resize or a text selection that ends outside is safe. A click outside the permission modal no longer denies anything either: the modal gives a short pulse, and the decision stays on the buttons (Esc still denies).

## [1.1.6] - 2026-09-24

### Added

- **Claude Opus 5.5 and Claude Fable 5.1 in the model picker.** Both new models are selectable from the model dropdown and the `/model` command, and Opus 5.5, Opus 5, and Fable 5.1 are now available as fallback models. Cost tracking in the Usage window knows their rates, including the lower cache-read prices on the newer models (Opus 5.5 reads at $0.20 per 1M, Fable 5.1 at $0.25), and a model id like `claude-opus-5-5` is no longer mis-priced as Opus 5.

### Fixed

- **A session resumed from History lost its context after the first reply** ([#19](https://github.com/wluisdev/ClaudeCodeStudio/issues/19)). Loading a session from History and sending a query continued that conversation, but the resume only applied to that one turn: the next query was sent with no session to continue, so the CLI started a fresh, empty session. The first reply had context, the second did not, and the second query was written to a brand new session instead of the resumed one. The resumed (or branched) session id is now carried forward across turns, so every query after the first stays in the same conversation.
- **A model that needs usage credits showed a doubled, dead-end error.** When a model that isn't on your plan requires paid usage credits (for example Fable), the CLI reported the error both as a message and as a result, so the same text rendered twice in the bubble. The duplicate is removed, and the error now raises a dedicated card explaining the model needs credits, with a **Choose another model** button and a link to manage credits, instead of a raw bubble. The same de-duplication now covers any error the CLI surfaces both ways, not just this one.

## [1.1.5] - 2026-09-22

### Added

- **Plan approval modal now displays Markdown, opens wider, and is resizable** ([#17](https://github.com/wluisdev/ClaudeCodeStudio/issues/17)). When approving a plan in plan mode, the dialog now renders the plan with full Markdown formatting (headings, lists, code blocks, task lists) instead of plain text, and the content area grows to fit taller plans. The plan modal opens wider by default and can be dragged to any width to read more; long tool inputs (like a subagent prompt) are draggable too, while short permission prompts stay compact. The plan font follows the chat's Ctrl+Scroll size, so the whole plan zooms in or out proportionally.

### Fixed

- **Clicking a file link in a plan navigated the whole panel to a "file not found" page with no way back.** The plan modal renders Markdown, and a link in it used to load in the panel itself, replacing the chat with a dead error page. File links in a plan now open in the Visual Studio editor (like the ones in chat), external links open in the browser, and a navigation guard keeps the panel from ever leaving the app.
- **A full session left the chat stuck failing with "Prompt is too long".** Once a conversation grows past the model's context window, every path that carries it forward (the next turn, auto-resume, or an explicit resume) fails on the way in, because the history alone is over the limit. The chat showed a plain error bubble and, with Auto-resume on, kept dragging the dead session back so every new message failed again. That error now raises a "This session is full" card with a **Start new session** button, and auto-resume is suppressed for the next send so a fresh message is no longer pulled back into the full session.

## [1.1.4] - 2026-09-17

### Added

- **Subscription plan limits in the Usage window** ([#15](https://github.com/wluisdev/ClaudeCodeStudio/issues/15)). Above the token and cost tiles, a "Plan limits" panel shows your Current session and This week windows (percent used and reset time) as progress bars, with a refresh button. It reads the same data as Claude Code's `/usage`, so it matches what you would see on the web without leaving Visual Studio. The last snapshot is cached and shown instantly when the window opens, while a background run (the CLI takes a few seconds) refreshes it.

## [1.1.3] - 2026-09-15

### Added

- **Question picker mode** (⚙ → Chat) ([#10](https://github.com/wluisdev/ClaudeCodeStudio/issues/10)). Controls how the AskUserQuestion picker submits. **Instant** (the default, and the previous behavior) sends a single-choice question as soon as you click an option, and picking an option and typing in "Other" are mutually exclusive. **Always Submit** never sends on click: the Submit button is always shown, clicking a selected option again clears it, and you can keep an option selected while adding your own text in "Other", in any order, which is sent as `Choice 1 (your text)`.

### Fixed

- **The chat panel could open but stay completely unresponsive on some machines** ([#12](https://github.com/wluisdev/ClaudeCodeStudio/issues/12)). The panel loads from a `file://` URL, and on some systems (seen on a non-UTF-8 Windows locale) the browser decoded the panel's scripts with the system code page instead of UTF-8, which corrupted their non-ASCII characters so the scripts failed to parse. With the scripts dead, no click handlers were wired up and every button was inert. The scripts are now tagged as UTF-8 so they decode correctly regardless of the system locale, and, as a safety net, storage access is guarded so a blocked `localStorage` can no longer halt the panel.
- **Permission dialog buttons lost their colors under the Light theme.** The 1.1.2 light-theme sweep added a neutral grey style for modal buttons, which also matched the permission actions (they share the modal button class) and outweighed their own red, blue and green. Deny, Allow for session and Allow keep their colors in the Light theme again; the neutral modal buttons (Close, Cancel) still get the light styling.
- **The Doctor output was unreadable under the Light theme.** Its panel kept a fixed dark background with no light override, so the dark text sat on a dark box. It now uses a light panel in the Light theme.

## [1.1.2] - 2026-08-28

### Changed

- **The MCP and Usage tool windows follow the theme instead of a fixed dark palette.** These two native windows are not styled by the chat's CSS, so they ignored the theme and always rendered dark. They now follow the same Appearance choice as the chat (⚙ → Appearance): Auto tracks the Visual Studio theme, Dark and Light force one, and a custom accent applies. The choice is persisted, so a window opened before the chat still matches, and it lives in a small reusable theming layer so future native windows can follow it too. The enable/disable toggle's off state and the scrollbars in these windows are themed along with everything else.

### Fixed

- **The chat window failed to open when ReSharper was installed** ([#4](https://github.com/wluisdev/ClaudeCodeStudio/issues/4)). Visual Studio loads every extension into one process, and ReSharper ships its own, older, strong-named copy of the WebView2 WPF assembly. Because the panel declared its browser in XAML, which binds that assembly by simple name, the loader could build the control from ReSharper's copy and then fail to assign it to our own, differently versioned type: `Set connectionId threw an exception` wrapping an `InvalidCastException` between two `Microsoft.Web.WebView2.Wpf.WebView2` types. The browser is now created in code against the exact version the extension ships, so the two copies no longer collide. (This was not a missing WebView2 Runtime, which the error's top-level message can suggest.)
- **The chat's light theme left several surfaces dark or low-contrast** ([#9](https://github.com/wluisdev/ClaudeCodeStudio/issues/9)). The light palette had been applied piecemeal, so under the Light theme parts of the UI stayed dark-on-dark. Native form controls (checkbox, radio, the select drop-down, the color input, and scrollbars) now follow the theme through `color-scheme`, and the remaining gaps are filled: settings rows, the question/status/context card family, the usage and diff modals, modal titles and footer buttons, the About footer, the history title, toggles, the top bar hover, and the per-message rewind and branch buttons.

## [1.1.1] - 2026-08-16

### Security

- **A permission prompt left open for more than about ten minutes could let the tool run unapproved.** The permission gate in ask and plan mode is the CLI's `PreToolUse` hook, and a hook that hits its own timeout does not block the tool: the call proceeds, which under the mode's `bypassPermissions` means it executes. Since 1.1.0 made "wait for the answer" the default while the CLI's hook timeout stayed at its 600-second default, a prompt sitting past that window would fire the tool and orphan the modal (the `pipe is broken` line the Output window showed). The hook is now given an explicit timeout that outlives the modal's own ceiling, so the extension always denies first. The **Unanswered permission** setting's wait option is now labelled **Wait for answer (max 1 hour)** to make that ceiling explicit.

### Added

- **Editor selection actions** ([#6](https://github.com/wluisdev/ClaudeCodeStudio/issues/6)). Right-clicking a selection in the code editor now opens a **Claude Code Studio** submenu with Explain, Add Summary, Add Comments, Add Unit Tests, Refactor, and Security Check, alongside the existing Send Selection. The six actions send the selection as one turn with a fixed instruction; Send Selection still just places the code in the composer for you to send yourself. All of them are disabled when nothing is selected, and if a turn is already running the prompt is kept in the composer instead of dropped.
- **Check background tasks** in the ⌘ menu ([#5](https://github.com/wluisdev/ClaudeCodeStudio/issues/5)). A background shell that Claude starts reports nothing back once the turn ends, because the CLI has no completion event to wake it. This on-demand item sends a follow-up that asks Claude to poll its background tasks and summarise their status.
- **Copy button on code blocks.** Every code block in a response now has a Copy button beside Apply, and code blocks in your own messages get Copy as well. Apply stays on assistant blocks only, where writing back to a file makes sense.

### Fixed

- **"Prompt is too long" no longer renders twice in the same bubble.** When a turn overflowed the context window, the CLI delivered the overflow both as a synthetic assistant message and as an error result carrying the same text, and both were appended, so the bubble read `Prompt is too longPrompt is too long`. The error result is now de-duplicated against the synthetic text, so the message appears once.
- **A CLI build missing an optional flag no longer blocks the whole extension** ([#7](https://github.com/wluisdev/ClaudeCodeStudio/issues/7)). The launch passes some experimental flags (such as `--forward-subagent-text`) that not every Claude CLI build has; a build without one exited at startup with `unknown option`, which surfaced as `session not started or already exited` and left the chat unusable. The launch now detects a rejected optional flag, drops it, and retries, so the session starts without that one feature instead of failing outright. Load-bearing flags are never dropped: if one of those is ever rejected, the CLI's own message is shown instead.
- **A second, newer Claude CLI on your PATH is now flagged** ([#7](https://github.com/wluisdev/ClaudeCodeStudio/issues/7)). The extension prefers the CLI in `~\.local\bin`, so when a newer build sits on the PATH the older copy was used silently and could behave differently from the one on your command line. A one-time line in the Output window now names both versions and their paths and suggests removing the older install or setting the CLI path in Settings. It only appears when the PATH copy is strictly newer than the one in use.
- **A solution reload mid-turn could wedge the chat with "agent pipe not reachable".** When Claude edited a project file and Visual Studio reloaded the solution, the extension reset the session and stopped the agent; if the agent was busy answering a turn it was force-killed, and because that only killed the agent and not the `claude` process it had spawned, the orphaned CLI kept running and firing permission hooks at a pipe whose server (the dead agent) was gone. The agent is now stopped by killing its whole process tree, so the CLI never outlives it.
- **Home and End navigated the tab group instead of moving the caret** ([#2](https://github.com/wluisdev/ClaudeCodeStudio/issues/2)) whenever the panel was docked alongside other windows. WPF's `TabControl`, which Visual Studio's docking wells are built on, claims both keys inside its own `OnKeyDown`; floating the panel was the only workaround, since a floating window has no `TabControl` above it. Both keys now reach the panel normally while it has focus, without touching tab navigation anywhere else in the IDE. Ctrl+Home / Ctrl+End still switch tabs.

## [1.1.0] - 2026-08-08

### Security

- **Tool calls that skipped the permission prompt are now gated.** In ask and plan mode the CLI runs under `bypassPermissions` so the extension's own hook is the only checkpoint, and that hook matched a hard-coded list of tool names. Anything absent from the list ran with no prompt at all — including `PowerShell`, which is the default shell tool on Windows in Claude Code 2.1.226, so shell commands could execute unprompted. The check is now inverted: every tool is gated except a known read-only set (`Read`, `Glob`, `Grep`, `NotebookRead`, `ToolSearch`, `TodoWrite`, `BashOutput`, `WebSearch`), so a tool introduced by a future CLI defaults to asking.

### Added

- **Re-authenticate** in the ⌘ menu, and an inline card when a session expires mid-turn. An expired session used to surface as a plain error with no way forward, because the pre-flight check can only see whether an account exists in `~/.claude.json`, not whether its credentials still work.
- **Unanswered permission** setting (⚙ → Claude Code): how long a permission prompt may sit before it is denied for you. Defaults to **waiting for the answer**, matching the CLI's own prompt — cancelling the turn still releases it.
- Permission rules dialog now ships **clickable examples** (exact command, glob, prefix, whole tool, MCP), collapsible once you know the format.
- Auto-decisions are written to the Output window (`permission auto: <tool> — allowed by rule: …`), so a rule that silently approves is no longer indistinguishable from a tool that never needed permission.

### Fixed

- **Permission rules in `.claude/settings.json` had no effect** ([#1](https://github.com/wluisdev/ClaudeCodeStudio/issues/1)). Only rules typed into the extension's own settings panel were consulted, because the CLI's native evaluation is switched off in ask and plan mode. Rules are now also read from `.claude/settings.json`, `.claude/settings.local.json` and the user-level `settings.json`. A rule naming just an MCP server (`mcp__github`) now covers every tool that server exposes, instead of requiring each tool's full name.

  One deliberate limit: `allow` rules are **not** taken from the project's `.claude/settings.json`, since that file travels with the repository and granting permissions is not something a cloned project should be able to do to you. `deny` and `ask` are honoured from it — they can only ever be more restrictive. Put `allow` rules in `.claude/settings.local.json`, the user-level `settings.json`, or ⚙ → Permission rules; if any are found in the project file, the Output window says so and points at where to move them.
- Sign-in ran `claude login`, which Claude Code 2.1.226 no longer accepts as a command — it was parsed as a prompt, and the terminal opened a session asking what you meant. Now uses `claude auth login`, falling back to the old spelling on older CLIs.
- The sign-in overlay never closed when you re-authenticated while already signed in: it only reacted to an account *appearing* in `~/.claude.json`, which does not change in that case. Closing the terminal now dismisses it too.
- A permission prompt left unanswered was denied silently while its modal stayed on screen; answering it afterwards failed with `no pending permission request`. Prompts resolved without you — by timeout, cancel or shutdown — now retract their card and say why.
- Malformed permission rules were accepted, listed as if active, and then discarded by the agent's parser. `PowerShell *` matched nothing. They are now rejected when you add them, with a message pointing at the right form.

## [1.0.2] - 2026-07-27

### Added
- Opus 5 (`claude-opus-5`) in the model picker and pricing table, alongside Opus 4.8.

### Fixed
- The turn timer no longer keeps ticking while a permission-prompt modal is open — it now pauses the same way it already did for `AskUserQuestion` cards, and resumes (or stays paused, if another request is already queued) once the prompt is answered.

## [1.0.1] - 2026-07-24

### Added
- Marketplace listing metadata (categories, tags, license, preview image) and an extension icon, packed into the VSIX.

### Fixed
- Marketplace overview and README: corrected the chat-access instructions to **Extensions → Claude Code Studio → Chat**.
- VSIX packaging: `$(Version)` is now stamped into the final packed manifest instead of a placeholder.

## [1.0.0] - 2026-05-15

Initial release. See the [README](README.md) for the full feature set, including:

- Streaming chat panel (WebView2) with live turn indicators, auto-compact feedback, and subagent trace.
- Inline permission prompts, permission modes (ask/plan/bypass/don't-ask), and permission rules.
- Native diff viewer, rewind, and branch.
- Per-workspace session history with rename, view, and fork.
- Composer `@` file picker, slash commands & skills, editor-selection send, image/file paste, prompt history.
- Usage dashboard with cost tracking and per-session filtering.
- Command palette (⌘): Doctor, MCP status & reconnect, context usage, build-errors-to-agent.
- Workspace/trust management, integrated sign-in, working-directory cascade.
- Searchable settings panel, model picker, fallback model, configurable CLI path, status line, theme awareness.

[1.1.2]: https://github.com/wluisdev/ClaudeCodeStudio/compare/v1.1.1...v1.1.2
[1.1.1]: https://github.com/wluisdev/ClaudeCodeStudio/compare/v1.1.0...v1.1.1
[1.1.0]: https://github.com/wluisdev/ClaudeCodeStudio/compare/v1.0.2...v1.1.0
[1.0.2]: https://github.com/wluisdev/ClaudeCodeStudio/compare/v1.0.1...v1.0.2
[1.0.1]: https://github.com/wluisdev/ClaudeCodeStudio/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/wluisdev/ClaudeCodeStudio/releases/tag/v1.0.0

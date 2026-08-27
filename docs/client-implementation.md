# Client implementation and verification — 2026-08-27

## Implemented scope

- `NakamaGameService` owns the session, socket and serialized RPC queue. It refreshes sessions before expiry, reauthenticates with the same device ID after refresh expiry, and cancels queued/late work on disposal. SDK mutation retries are disabled.
- Existing `PlayerPrefs.apoc_device_id` is never replaced or deleted. Only a missing ID creates a UUID, saved before authentication. A separate creation-pending flag permits initial registration of that same new ID. Existing identities authenticate with `create:false`; a missing account is an error, never an automatic replacement.
- Each mutation is saved before transmission with a UUID `_operationId`, exact RPC body and request identity. This outbox is scoped to device and endpoint. A timeout preserves it across scene/app restart. The same action or the explicit **Unbestätigten Auftrag wiederholen** button reuses the original payload/ID; other mutations are blocked until acknowledged. Successful RPC responses, including definite business rejections, clear the outbox. Reads remain available. No passwords or session tokens are stored in this outbox.
- `ApplyState` rejects lower revisions, accepts equal-revision metadata, and skips identical snapshots. Unchanged buildings are not destroyed/recreated. The wall timer participates in auto-refresh; timer polling has a retry interval and idle state refresh runs every 15 seconds.
- Campaign attacks, story claims, city choices, exploration, hero equipment/skills and NPC dialogue use the actual server fields. Dialogue option indices are preserved after server filtering; nested reward state is applied and `open:*` actions navigate to campaign, research, training, healing or wall controls.
- World resources and player bases come from `world_map`. Real user IDs drive PvP/scouting, real node IDs drive gathering. Availability/remaining quantity is shown, and gathering rejects locally generated or unavailable targets. Local NPC/zombie decoration remains and is removed where it overlaps server targets. Own-base/march positions use server coordinates; resource expedition node IDs restore the target.
- Chat retains its TextField while receiving messages, keeps failed drafts, sends JSON without stripping user text, avoids rebuilding unchanged messages and preserves scroll position unless already at the bottom. Player chat text disables rich text.
- Modal refreshes follow changed snapshots/auxiliary responses, not a half-second timer. Scroll positions are retained; focused text input defers rebuilding. Existing colors/assets/components are retained.
- Camera gestures support one-finger pan/tap and two-finger pan/pinch/rotate. UI ownership is captured at gesture start; added UI pointers and modal opening cancel world interaction. Touch input does not also run emulated mouse input. UI Toolkit is laid out within `Screen.safeArea` using panel-coordinate conversion.

## Endpoint configuration

Create a `NakamaConnectionSettings` asset through `GustavosGame/Nakama connection`, then assign it to `Base3D.connectionSettings`, or save it as `Resources/NakamaConnection.asset`. Configure scheme, host, port and the public Nakama server key. Default settings remain local development (`http://127.0.0.1:7350`); a phone requires the actual development server host. Non-development players reject HTTP. No production endpoint, admin credential, signing key or account was invented.

## Verification performed

From the repository root:

```powershell
dotnet run --project Codebereich/Client/Assets/Tests/Core/ClientCoreTests.csproj --nologo
git diff --check -- Codebereich/Client/Assets/Scripts Codebereich/Client/Assets/Tests
```

Result: **20 pure C# checks passed**, plus Roslyn syntax parsing of **20 runtime C# files**. Coverage includes ID preservation, monotonic snapshots, exact wall/timer boundary, UI gesture ownership, serialized request execution, queued/late-result cancellation, mutation classification, durable operation IDs, restart replay and blocking a different unconfirmed mutation. Tests were added before their new core helper implementation; initial runs failed because those helpers were absent, and final runs passed. No network requests, real PlayerPrefs, real accounts or existing databases are used by these tests.

`Assets/Tests/EditMode/GustavosGame.Client.Tests.asmdef` contains **six authored NUnit tests** for the actual wall refresh entry point, snapshot rejection, stable chat input/elements, disabled UI input cleanup, queued lifecycle cancellation and gesture ownership. Tests construct inactive components and do not run authentication. **These Unity tests have not been executed here.**

Nakama session/transport signatures were checked against the pinned [v3.21.1 SDK source](https://github.com/heroiclabs/nakama-dotnet/tree/v3.21.1/Nakama). Syntax parsing and pure helper tests do **not** prove Unity compilation or runtime rendering.

## Outstanding acceptance and limitations

- No Unity executable/reference assemblies were available in the checked environment. Unity import/compilation, the six EditMode tests, Android/iOS builds and real-device touch/safe-area/focus/performance checks remain required.
- No live Nakama/PostgreSQL connection, login, chat delivery, session-expiry/resume scenario or two-player gameplay run was performed. Test fresh synthetic accounts only after operator approval; do not delete/recreate existing device identities.
- Existing detail-panel countdown labels update with state snapshots rather than rebuilding the whole view every frame. Confirm the desired timer presentation during device acceptance; due timers still trigger server refresh.
- The server-backed map loads the server's returned region. Region streaming, global-scale world paging and migration of decorative NPC targets to persistent encounters remain outside this implementation.
- Account linking, recovery and cross-device migration UX is not implemented. Device authentication alone is not a recovery mechanism; protect/backup the device identifier and design account linking with the account owner before release.
- A corrupt durable pending action is preserved and blocks automatic replacement; recovery requires inspection/support. No unsafe 'discard and replay with a new ID' shortcut is provided.
- The existing IMGUI world action panel is still used; target information/actions are functional additions, not a visual redesign. Its layout and the new progress panels need visual acceptance on target resolutions.

Changes are limited to client scripts/tests and this report. Server rules, Editor/Packages/ProjectSettings and ServerManager licensing were not changed by this client task.

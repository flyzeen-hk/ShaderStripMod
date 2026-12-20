# ShaderStripMod 1.32.0 — Release Verification

Date: 2026-12-20

## Artifacts

| File | Size (bytes) | SHA-256 |
| --- | --- | --- |
| `ShaderStripMod.dll` (`1.32.0.0`, ProductVersion `1.32.0`) | 640000 | `12a9696c23461b2a9b68efd39d7ed97ba3a4413bb98753fdceb4ca295aa396c5` |
| `ShaderStripMod.pdb` | (scratch build) | `fde469f7ecc714ca45915716f2bb1675ad3541584ebf2e1ae037d4715c758c4c` |
| `ShaderStripMod-1.32.0.zip` | 232290 | `5cc712276059b19e606bb368f1da9315b44023acf42dc07768b595b7bf6ff92e` |

ZIP contents: `CHANGELOG.md`, `LICENSE`, `README.md`, `ShaderStripMod.dll`. No QA logs, screenshots, user settings or media are included.

## Build & Automated Tests

- `dotnet build ShaderStripMod.csproj -c Release`: **0 warnings, 0 errors**.
- Assembly metadata verified: `Name = ShaderStripMod`, `Version = 1.32.0.0`, `ProductVersion = 1.32.0`, `FileVersion = 1.32.0.0`.
- Eight test suites (**159,660 assertions** passed):
  - `BrowserInputGateChecks`: 39
  - `CameraPinChecks`: 249
  - `MenuBackgroundDecorationsChecks`: 23
  - `MenuMediaChecks`: 146,058
  - `MenuResourcesChecks`: 25
  - `PersistenceChecks`: 24
  - `RegressionChecks`: 4,618
  - `TexturePreviewChecks`: 8,624

## Live Gameplay Verification

Executed on 2026-12-19 with the identical source built as `1.31.1` right before the version bump to `1.32.0`, running solo (`ShaderStripMod` only) under Modding API `1.5.78.11833-77`, `1280×720`, hardware GPU, scene `Crossroads_ShamanTemple`:

- Entities tab (`18 / 18`): `NPC Shaman Trapped` (`Kind: NPC`, `Preserve path: _Props/Shaman Trapped`, `Layer: Hero Detector(13)`); `shaman_particles` and `shaman_hut_lit` excluded.
- Preserve status diagnostics with empty `ShaderStripMod.preserve.txt` and `NPC` enabled: reported `matched 1, drawn 1, blocked 0; no limit`.
- Semantic toggles (`NPC`, `Enemies & Bosses`, `Terrain`, `Game HUD`, `Hide Blur / Vignette`) and **Reset semantic filters** applied live without leaving F9 → Settings; settings reset cleanly to `false`.
- Transparent PNG export (`capture_transparent_Crossroads_ShamanTemple_20261219_155132.png`): `1280×720 RGBA`, corners `(0,0,0,0)`, `a==0`: `910,108` (`98.75%`), `a==255`: `9,887`, HUD region `0` px, Snail Shaman `8,907` px (`x=[271..406] y=[468..589]`), Knight `2,585` px (`x=[666..707] y=[498..587]`). Visually inspected.
- Hotkeys UI: `F10` Modding API console conflict warning, pinned yellow key-capture banner, `Esc` canceling key capture without closing F9.
- Logs: zero errors and zero exceptions in `ModLog.txt` and `Player.log`.

## Remaining Untested Areas

- Multi-room transitions, death/cutscene camera-pin releases, media-collage playback and non-H.264 video codecs.
- The `1.32.0` assembly itself differs from the live-tested `1.31.1` binary only by version metadata (`1.31.1.0` → `1.32.0.0`).

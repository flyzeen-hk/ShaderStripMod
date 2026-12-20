# ShaderStripMod 1.32.0

ShaderStripMod 1.32.0 is a chroma-key, background replacement and visual-isolation mod for Hollow Knight (Modding API, Windows-first). This release adds 1-click semantic capture filters, transparent RGBA PNG export, `F10` Modding API console conflict protection, cloned material stripping and live-tested bugfixes.

### Highlights since 1.31.1

- **Quick semantic capture filters (F9 → Settings):** toggle **Enemies & Bosses**, **NPCs**, **Terrain**, **Game HUD** and **Hide Blur / Vignette** in one click, or click **Reset semantic filters**, without modifying saved `ShaderStripMod.preserve.txt` rules. Changes apply immediately while keeping you on the Settings tab.
- **Transparent PNG export:** capture the active gameplay scene directly to a `RGBA32` PNG with `alpha = 0` transparency (optional Game HUD inclusion). Trigger it from the **Transp. PNG** toolbar button in F9, F9 → Settings, or an optional hotkey in F9 → Hotkeys. Fixed an issue where `SyncPreservedRendererDraws()` ran after setting `world.targetTexture`, which previously omitted NPCs and preserved renderers from exported PNGs.
- **Hotkey profile v2 & `F10` conflict warning:** the resource dump action is now unassigned by default to avoid colliding with the Modding API console toggle (`F10`); legacy v1 profiles binding `F10` to dump are migrated cleanly. F9 → Hotkeys warns inline when a mod key conflicts with `ModdingApi.GlobalSettings.json`. The yellow key-capture banner and **Cancel capture** button stay pinned above the scroll list.
- **NPC & Entities improvements:** refined NPC detection for actors under `_Props/` (e.g. `_Props/Shaman Trapped`) while excluding particle/hut/prompt/dream-dialogue false positives. Added `_Props` to `EntityContainerNames` so Entities lists `NPC Shaman Trapped` with its exact preserve path instead of collapsing the container to `Entity _Props`.
- **Stability & rendering fixes:**
  - Stripped materials are cloned instead of mutating shared materials in place, respecting `CaptureRulesSuspended`, semantic toggles and blur/vignette suppression.
  - Added safe pooled `DontDestroyOnLoad` preserve matching and `FreezeMoment` hitstop recovery when closing F9.
  - Updated `GetPreserveScanStatus()` to account for active semantic filters when `ShaderStripMod.preserve.txt` is empty.
  - Fixed camera-pin stability during transparent PNG capture, collage-aware background hiding, menu master volume propagation, per-panel error deduplication and `tk2dCamera` rect enforcement.
  - Shortened Russian detail tab labels (`Оформление`, `Скорость`, `Клавиши`), localized Performance and `Status: ` strings, appended `(limit)` to truncated browser lists and deduplicated `promote scan:` logging (30s cooldown).

### Important

- Windows only. The import file picker uses Windows APIs; macOS and Linux are untested.
- Requires the Hollow Knight Modding API.
- Back up `ShaderStripMod.settings.txt`, `ShaderStripMod.preserve.txt`, `ShaderStripMod.composition.txt`, `ShaderStripMod.capture-presets.txt`, `ShaderStripMod.hotkeys.txt`, custom images and media before updating.
- Multi-room transitions, death/cutscene camera-pin releases, media-collage playback and other video codecs were not exercised in the latest live room run.

### Install

1. Install the Modding API.
2. Close the game.
3. Extract `ShaderStripMod.dll` into:
   `hollow_knight_Data/Managed/Mods/ShaderStripMod/`
4. Start the game.

The release ZIP contains `ShaderStripMod.dll`, `README.md`, `CHANGELOG.md` and `LICENSE`.

### Verification

- Release build `1.32.0` (`1.32.0.0`): 0 warnings, 0 errors.
- Eight test projects: **159,660 assertions** passed.
- Live gameplay check (built with identical source as `1.31.1` right before the version bump, solo under Modding API `1.5.78.11833-77`, `1280×720`, `Crossroads_ShamanTemple`): verified `NPC Shaman Trapped`, semantic toggles and reset, transparent PNG export with both Snail Shaman (`8,907` px) and Knight (`2,585` px) on clean RGBA transparency (`(0,0,0,0)` corners), optional HUD capture, `F10` conflict warning, pinned capture banner, `F8` pin across PNG export, isolation toggle and zero errors/exceptions in `ModLog.txt` and `Player.log`.
- DLL SHA-256: `12a9696c23461b2a9b68efd39d7ed97ba3a4413bb98753fdceb4ca295aa396c5`
- Not yet listed in ModLinks; install manually.

SHA-256 of `ShaderStripMod-1.32.0.zip`:

```text
5cc712276059b19e606bb368f1da9315b44023acf42dc07768b595b7bf6ff92e
```

Full changelog: https://github.com/flyzeen-hk/ShaderStripMod/blob/main/CHANGELOG.md

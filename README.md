# ShaderStripMod

Stable **1.32.0** · Hollow Knight (Modding API) · Windows-first

A capture and visual-isolation tool for Hollow Knight: chroma-key backgrounds, selected scene objects, 1-click semantic filters, transparent PNG export, title-menu media, a full-screen media collage and a temporary gameplay-camera pin.

**English** · [Русский](#русский)

**Download:** [ShaderStripMod 1.32.0 — release notes and ZIP](https://github.com/flyzeen-hk/ShaderStripMod/releases/tag/v1.32.0). Live-verified solo in `Crossroads_ShamanTemple` (`1280×720`, Modding API `1.5.78.11833-77`); see [Known limitations](#known-limitations) for areas that remain untested.

## English

### What it does

ShaderStripMod is not a cosmetic asset swap. It works with the live Unity scene:

- **Chroma key / green screen.** Hides most of the scene and keeps the hero, attacks and selected objects visible.
- **Background replacement.** Uses a solid color or a PNG/JPG image in gameplay, and PNG/JPG/GIF/video in the title menu.
- **Texture browser (F9 by default).** Browses textures, sprites, materials and renderer objects; adds preserve rules and opens sprite/atlas masks.
- **Preserve rules.** Forces individual renderers, objects, object paths or projectile families to stay visible.
- **Menu design.** Custom menu background, logo and button text style, with optional video sound. Menu design and gameplay isolation are independent switches.
- **Media collage (F9 → Panels).** Draws PNG/JPG/GIF images and videos as zero-gap tiles over the full-screen gameplay, with eight preset layouts (full screen, two halves, two rows, three columns, three rows, main + side, main + bottom, 2×2 grid). The hero and preserved objects always render above the collage, and chroma-key/preserve behavior keeps working. Tiles resize with the window and use Cover, Contain or Stretch placement. Up to four tiles can each have their own pause, sound, mute and volume. The preset is saved to `ShaderStripMod.composition.txt`; Save, Reload and Reset are in the Panels tab. Requires gameplay isolation and a gameplay room with a live hero; it pauses during transitions and releases the command buffer and media on scene change. Empty tiles show the background color. An unsupported preset `formatVersion` is refused and the file is never overwritten; the tab shows whether autosave succeeded. Video tiles report a missing audio track.
- **Camera pin (F8 by default).** Freezes the gameplay camera at its current position while the hero keeps moving. The pin is temporary and is released on room change, death, transitions, cutscenes or unload. The isolation hotkey only disables gameplay isolation and keeps the pin, and the camera-pin hotkey is ignored while the browser is open.
- **Quick semantic filters (F9 → Settings).** One-click toggles for **Enemies & Bosses**, **NPCs**, **Terrain**, **Game HUD** and **Hide Blur / Vignette**, plus **Reset semantic filters**, without modifying saved preserve rules.
- **Transparent PNG export.** Captures the active gameplay scene directly to an RGBA32 PNG with `alpha = 0` transparency (optional Game HUD inclusion). Trigger it from the **Transp. PNG** toolbar button in F9, F9 → Settings, or an optional hotkey in F9 → Hotkeys.
- **Diagnostics.** The reload hotkey (`F11` by default) reloads rules; resource dump is unassigned by default to avoid colliding with the Modding API console toggle (`F10`), and can be bound in F9 → Hotkeys. Exports and performance profiles are available in F9.
- **Capture status (F9 → Settings).** A read-only summary shows gameplay isolation, title menu design, camera pin state, preserve matches and limits, and collage state, so you can see why an object is hidden before changing rules.
- **Capture modes and presets (F9 → Settings).** Four modes change what the capture shows: Selected objects (your preserve rules apply), Hero + attacks (hero and attack effects; preserve rules are suspended, not deleted), Hero only (hides attack effects and suspends preserve rules) and Full scene (the original room with gameplay isolation off). A preset stores a snapshot of the current preserve rules plus the isolation flag in `ShaderStripMod.capture-presets.txt`; type a name and use Save, Apply or Delete. Applying backs up `ShaderStripMod.preserve.txt` first; replacing or deleting a preset backs up the presets file. Apply, replace and delete are transactional: a failed backup or write leaves both the rules and the presets file unchanged. Masks, imported images, media and collage settings are not part of a preset.
- **Configurable hotkeys (F9 → Hotkeys).** Every mod action can use one keyboard key. Changes are saved immediately to `ShaderStripMod.hotkeys.txt` (`formatVersion=2`). Esc, Enter, Tab and arrow keys are reserved; conflicts are checked between the mod's own actions, and a warning appears if a key collides with the Modding API console toggle in `ModdingApi.GlobalSettings.json`.

It is intended for screenshots, video, streams and visual projects, not for a normal playthrough.

### Requirements

- Hollow Knight with the [Hollow Knight Modding API](https://github.com/hk-modding/api) installed (for example through Lumafly or Scarab).
- Tested against the Steam build installed on 2026-10-11. The exact game/API build number was not recorded, so newer game or API versions are unverified.
- Windows for the background/logo/media import dialog. Other platforms are untested and the import picker is unavailable there.

### Installation

1. Install the Modding API using your mod manager.
2. Close the game.
3. Copy `ShaderStripMod.dll` into:
   `...\Hollow Knight\hollow_knight_Data\Managed\Mods\ShaderStripMod\`
   (create the `ShaderStripMod` folder if it does not exist).
4. Start the game.

The mod is not yet listed in ModLinks. Download the current release from the [v1.32.0 release page](https://github.com/flyzeen-hk/ShaderStripMod/releases/tag/v1.32.0). After the mod is listed in ModLinks, installing and updating through Lumafly will be the recommended route.

The release ZIP contains only `ShaderStripMod.dll`, `README.md`, `CHANGELOG.md` and `LICENSE`. It does not contain QA logs, screenshots, user settings or media.

### Controls

| Key | Action |
| --- | --- |
| `F8` | Pin / unpin the gameplay camera at its current position. Ignored while the browser is open. |
| `F9` | Open / close the texture browser. The browser pauses the game by default. |
| *(unassigned)* | Dump loaded sprites, textures, materials and renderers. (Unbound by default to avoid colliding with the Modding API `F10` console toggle.) |
| `F11` | Reload `ShaderStripMod.preserve.txt` and `ShaderStripMod.visual-rules.txt`. |
| `F12` | Enable / disable gameplay isolation. The camera pin and title menu design stay. |
| *(unassigned)* | Capture a transparent RGBA PNG of the active gameplay scene. |

The table shows defaults. All six actions can be reassigned in F9 → Hotkeys; a changed key also changes the labels shown in the browser and the generated files. Inside F9, `Esc` closes the browser unless a key capture is active, where it cancels the capture. While the browser is open, the other hotkeys do not fire from text fields or other browser controls. The import controls, semantic filters, transparent PNG capture, gameplay/menu toggles and the camera/pause switches are on the Settings tab; menu video sound is in the Menu design tab; media collage is in the Panels tab. Sprite masks are opened from the Nearby tab.

### Runtime files

The mod writes next to its DLL, or to `Application.persistentDataPath` if that folder is not writable:

```text
ShaderStripMod.settings.txt        UI, export, performance and visual settings
ShaderStripMod.preserve.txt        preserve rules (manual work, back it up)
ShaderStripMod.visual-rules.txt    optional visual rules (formatVersion=1)
ShaderStripMod.composition.txt     media collage layout, placement and tile media settings (formatVersion=2)
ShaderStripMod.hotkeys.txt         configurable hotkey bindings (formatVersion=2)
ShaderStripMod.capture-presets.txt saved capture presets: preserve-rule snapshots and isolation flag (formatVersion=1)
ShaderStripMod.sprite-dump.txt     created by the dump hotkey
background-images/                 imported gameplay background images
menu-media/                        imported menu images, GIF and video
sprite-masks/                      saved sprite/atlas masks
replacements/                      user replacement images
exports/                           PNG exports and metadata
```

Deleted background and menu media is moved to a `removed` subfolder rather than erased. F9 → Settings (images) and F9 → Menu design (menu media) list the removed files with their size and offer Restore, Delete permanently and Empty trash. Both Delete permanently and Empty trash require a second confirmation. Restore never overwrites an existing file.

### Known limitations

- **Media collage is partially unverified.** Collage playback, camera-event ordering, tile alignment at different resolutions and empty-tile background color were not tested in the latest live room run. Enable it only in a save you can leave.
- **Capture modes.** Semantic filters (`NPC`, `Enemies & Bosses`, `Terrain`, `Game HUD`, `Hide Blur / Vignette`) and reset were verified live in `Crossroads_ShamanTemple`. Switching across all capture modes and applying presets in additional rooms should still be tested in a save you can leave (applying a preset rewrites `ShaderStripMod.preserve.txt` after creating a backup).
- **Incomplete gameplay coverage.** Live verification of 1.32.0 (built as 1.31.1 with identical source before the version bump) ran solo under Modding API `1.5.78.11833-77` at `1280×720` in `Crossroads_ShamanTemple`, covering F9 UI, semantic filters, NPC/Entity detection (`_Props/Shaman Trapped`), transparent PNG export (with and without HUD), F8 camera pin across PNG capture, F10 conflict warning and isolation toggle. Multi-room transitions, death, cutscenes, media-collage playback and other video codecs remain unverified in a live run.
- **GPU coverage.** The `Crossroads_ShamanTemple` run exercised a real hardware GPU for transparent PNG capture and semantic filtering; other GPUs and video codecs remain unverified.
- **Windows-only import dialog.** The background/logo/media picker uses Windows APIs.
- **Preserve rules are heuristic.** A rule targets a renderer, sprite region or object path, not a semantic object type. Shared atlases can produce false matches. Renderer/particle limits can skip objects that match a broad rule; F9 → Performance and F9 → Rules now report the counts and reasons. Diagnostics are invalidated on scene changes, rule changes and `F12` toggles; while visuals are off, the selected-rule report is explicitly marked as a dry scan.
- **Settings are rewritten on save.** Unknown future keys or manual comments may be lost in `ShaderStripMod.settings.txt`, the generated `ShaderStripMod.composition.txt`, `ShaderStripMod.capture-presets.txt` and `ShaderStripMod.hotkeys.txt`. Back up these files (and `ShaderStripMod.preserve.txt`) before upgrading.
- **Hotkeys are checked only against the mod.** Hollow Knight and other mods may already use the same key. Edit `ShaderStripMod.hotkeys.txt` only while the game is closed. Esc, Enter, Tab and arrow keys are reserved; clearing the browser hotkey means the browser cannot be opened from the keyboard until you edit the file.
- **Camera keys.** While the browser is open, the camera-pin, dump, reload and isolation hotkeys are ignored; use F9 → Settings to pin or release the camera. The isolation hotkey keeps the camera pin and only restores the visual mode.
- **No cross-platform promise.** The Modding API is cross-platform, but this mod's file picker and live behavior are only supported on Windows.

### Uninstall

1. Close the game.
2. Delete the `Managed\Mods\ShaderStripMod` folder.
3. Optionally delete the runtime files and folders listed above.

### Build from source

Prerequisites: Windows, .NET SDK with the .NET Framework 4.7.2 targeting pack, and a Hollow Knight installation with the Modding API.

Point the build at the game's managed DLLs in either way:

```powershell
# Option A: local ignored copy
# Copy the contents of hollow_knight_Data\Managed into HollowKnightManaged\
dotnet build ShaderStripMod.csproj -c Release

# Option B: explicit path
dotnet build ShaderStripMod.csproj -c Release -p:HollowKnightRefs="C:\Program Files (x86)\Steam\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\"
```

The project fails with a clear message if `Assembly-CSharp.dll` cannot be found. Build output is `bin\Release\ShaderStripMod.dll` and `.pdb`.

The build environment is not pinned. A later rebuild can have a different module version id (MVID) and PDB checksum even though the method bodies are unchanged. The public release ZIP ships the audited 1.32.0 binary.

Run the automatic checks:

```powershell
dotnet run --project Tests/RegressionChecks.csproj -c Release
dotnet run --project Tests/MenuResourcesChecks.csproj -c Release
dotnet run --project Tests/MenuMediaChecks.csproj -c Release
dotnet run --project Tests/TexturePreviewChecks.csproj -c Release
dotnet run --project Tests/PersistenceChecks.csproj -c Release
dotnet run --project Tests/BrowserInputGateChecks.csproj -c Release
dotnet run --project Tests/MenuBackgroundDecorationsChecks.csproj -c Release
dotnet run --project Tests/CameraPinChecks.csproj -c Release
```

Stable 1.32.0 passes 159,660 assertions across these eight projects. RegressionChecks covers capture modes and preset limits, semantic filters, transparent PNG policy, preset-file parsing and round-trips, preserve-rule suspension, snapshot restore, zero-gap collage layouts, placement modes, format-v1/v2 presets, unsupported-version refusal, legacy-profile migration, pause hitstop recovery, inactive-state policy, hotkeys (including Modding API F10 conflict parsing) and localization. Most assertions are pixel comparisons for GIF and preview code; they are not a substitute for a full multi-room gameplay test.

### Reporting issues

Describe the game version, mod version, scene, steps and whether the issue happens with other mods disabled. Do not post an unredacted `Player.log` or `ModLog.txt`: they can contain local paths, your Steam user name and a list of installed mods.

### License

MIT. See [LICENSE](LICENSE).

## Русский

**Скачать:** [ShaderStripMod 1.32.0 — описание версии и ZIP](https://github.com/flyzeen-hk/ShaderStripMod/releases/tag/v1.32.0). Живая проверка прошла с одним `ShaderStripMod` в `Crossroads_ShamanTemple` (`1280×720`, Modding API `1.5.78.11833-77`); непроверенные области перечислены в разделе [Известные ограничения](#известные-ограничения).

### Что делает мод

ShaderStripMod — инструмент для съёмки и визуального выделения в Hollow Knight, а не обычная замена косметических ассетов. Он работает с живой сценой Unity:

- **Chroma key / зелёный фон.** Скрывает большую часть сцены, оставляя героя, атаки и выбранные объекты.
- **Замена фона.** Однотонный цвет или PNG/JPG в игре; PNG/JPG/GIF/видео в титульном меню.
- **Браузер текстур (F9 по умолчанию).** Просмотр текстур, спрайтов, материалов и renderer-объектов, добавление preserve-правил и масок спрайта/атласа.
- **Preserve-правила.** Принудительно оставляют видимыми отдельные renderer-объекты, пути объектов, семейства снарядов и т. п.
- **Оформление меню.** Свой фон, логотип и стиль текста кнопок; звук видео меню можно включить отдельно. Оформление меню и изоляция геймплея управляются независимо.
- **Медиакомпозиция (F9 → Panels).** Рисует PNG/JPG/GIF и видео плитками без зазоров поверх полноэкранного геймплея; доступны восемь раскладок (весь экран, две половины, две строки, три колонки, три строки, основная + сбоку, основная + снизу, сетка 2×2). Персонаж и сохранённые объекты всегда отрисовываются поверх композиции, а зелёный фон и preserve-правила продолжают работать. Плитки меняют размер вместе с окном и используют размещение Cover, Contain или Stretch. До четырёх плиток имеют свои паузу, звук, mute и громкость. Пресет хранится в `ShaderStripMod.composition.txt`; кнопки Save, Reload и Reset находятся во вкладке Panels. Нужны изоляция геймплея и игровая комната с живым героем; при переходах композиция приостанавливается, а при смене сцены освобождает CommandBuffer и медиа. Пустые плитки показывают цвет фона. Неподдерживаемая версия `formatVersion` в пресете отклоняется, файл никогда не перезаписывается; вкладка показывает результат автосохранения. Видеоплитки сообщают об отсутствии звуковой дорожки.
- **Фиксация камеры (F8 по умолчанию).** Замораживает игровую камеру в текущей точке, пока герой продолжает двигаться. Фиксация временная: снимается при смене комнаты, смерти, переходах, катсценах и выгрузке мода. Клавиша изоляции выключает только изоляцию геймплея и сохраняет фиксацию, а клавиша фиксации камеры игнорируется при открытом браузере.
- **Быстрые семантические фильтры (F9 → Настройки).** Переключатели в один клик для **Враги и боссы**, **NPC**, **Тайлы и земля**, **Игровой HUD** и **Скрыть размытие / виньетку**, плюс **Сбросить фильтры сцены**, без изменения сохранённых preserve-правил.
- **Экспорт прозрачного PNG.** Рендерит активную игровую сцену в RGBA32 PNG с чистой прозрачностью (`alpha = 0`) и необязательным включением игрового HUD. Запуск — кнопкой **Прозр. PNG** в верхней панели F9, в F9 → Настройки или отдельной настраиваемой клавишей в F9 → Клавиши.
- **Диагностика.** Клавиша перечитывания правил (`F11` по умолчанию) обновляет правила; дамп ресурсов по умолчанию не назначен, чтобы не конфликтовать с консолью Modding API (`F10`), и при желании назначается в F9 → Клавиши. Экспорт и профили производительности доступны в F9.
- **Состояние захвата (F9 → Настройки).** Только для чтения: сводка показывает изоляцию геймплея, оформление меню, состояние камеры, совпадения и лимиты preserve, а также состояние композиции, чтобы было видно, почему объект скрыт, ещё до изменения правил.
- **Режимы захвата и пресеты (F9 → Настройки).** Четыре режима меняют то, что попадает в кадр: Selected objects (работают ваши preserve-правила), Hero + attacks (герой и эффекты атак; preserve-правила приостанавливаются, но не удаляются), Hero only (скрывает эффекты атак и приостанавливает правила) и Full scene (исходная комната с выключенной изоляцией геймплея). Пресет сохраняет снимок текущих preserve-правил и флаг изоляции в `ShaderStripMod.capture-presets.txt`; введите имя и нажмите Save, Apply или Delete. Перед применением создаётся бэкап `ShaderStripMod.preserve.txt`, перед заменой или удалением пресета — бэкап файла пресетов. Применение, замена и удаление транзакционны: если бэкап или запись не удались, и правила, и файл пресетов остаются прежними. Маски, импортированные изображения, медиа и настройки композиции в пресет не входят.
- **Настраиваемые клавиши (F9 → Клавиши).** Каждое действие мода использует одну клавишу. Изменения сразу сохраняются в `ShaderStripMod.hotkeys.txt` (`formatVersion=2`). Esc, Enter, Tab и стрелки зарезервированы; конфликты проверяются между действиями мода, а при совпадении с клавишей консоли Modding API из `ModdingApi.GlobalSettings.json` показывается предупреждение.

Мод предназначен для скриншотов, видео, стримов и визуальных проектов, а не для обычного прохождения.

### Требования

- Hollow Knight с установленным [Hollow Knight Modding API](https://github.com/hk-modding/api) (например, через Lumafly или Scarab).
- Проверено на Steam-сборке, установленной 2026-10-11. Точный номер сборки игры/API не зафиксирован, поэтому более новые версии не проверены.
- Windows для диалога импорта фона/логотипа/медиа. Другие платформы не тестировались, и выбор файлов там недоступен.

### Установка

1. Установите Modding API через менеджер модов.
2. Закройте игру.
3. Скопируйте `ShaderStripMod.dll` в:
   `...\Hollow Knight\hollow_knight_Data\Managed\Mods\ShaderStripMod\`
   (папку `ShaderStripMod` создайте, если её нет).
4. Запустите игру.

Мод пока не добавлен в ModLinks. Актуальную сборку можно скачать со [страницы релиза v1.32.0](https://github.com/flyzeen-hk/ShaderStripMod/releases/tag/v1.32.0). После добавления в ModLinks установка и обновление через Lumafly будут рекомендованным способом.

Релизный ZIP содержит только `ShaderStripMod.dll`, `README.md`, `CHANGELOG.md` и `LICENSE`. В нём нет QA-логов, скриншотов, пользовательских настроек и медиа.

### Управление

| Клавиша | Действие |
| --- | --- |
| `F8` | Закрепить / открепить игровую камеру в текущей точке. Игнорируется при открытом браузере. |
| `F9` | Открыть / закрыть браузер текстур. По умолчанию ставит игру на паузу. |
| *(не назначена)* | Дамп загруженных спрайтов, текстур, материалов и renderer-объектов (по умолчанию снята, чтобы не конфликтовать с консолью Modding API `F10`). |
| `F11` | Перечитать `ShaderStripMod.preserve.txt` и `ShaderStripMod.visual-rules.txt`. |
| `F12` | Включить / выключить изоляцию геймплея. Фиксация камеры и оформление меню сохраняются. |
| *(не назначена)* | Сохранить прозрачный RGBA PNG текущей игровой сцены. |

В таблице указаны клавиши по умолчанию. Все шесть действий можно переназначить в F9 → Клавиши; изменённая клавиша также обновляет подписи в браузере и в создаваемых файлах. Внутри F9 `Esc` закрывает браузер, если не идёт захват клавиши; во время захвата Esc его отменяет. Пока браузер открыт, остальные клавиши не срабатывают из текстовых полей и других элементов браузера. Импорт, семантические фильтры, прозрачный PNG и переключатели камеры/паузы находятся во вкладке Настройки. Звук видео меню — во вкладке Оформление, медиакомпозиция — во вкладке Панели. Маски спрайта открываются из вкладки Рядом.

### Runtime-файлы

Мод пишет рядом со своей DLL, а если папка недоступна — в `Application.persistentDataPath`:

```text
ShaderStripMod.settings.txt        настройки интерфейса, экспорта и производительности
ShaderStripMod.preserve.txt        preserve-правила (ручная работа, делайте бэкап)
ShaderStripMod.visual-rules.txt    необязательные visual rules (formatVersion=1)
ShaderStripMod.composition.txt     раскладка, размещение и медиа-настройки плиток композиции (formatVersion=2)
ShaderStripMod.hotkeys.txt         настраиваемые привязки клавиш (formatVersion=2)
ShaderStripMod.capture-presets.txt сохранённые пресеты захвата: снимки preserve-правил и флаг изоляции (formatVersion=1)
ShaderStripMod.sprite-dump.txt     создаётся по клавише дампа
background-images/                 импортированные фоновые изображения игры
menu-media/                        изображения, GIF и видео меню
sprite-masks/                      сохранённые маски спрайтов/атласов
replacements/                      пользовательские изображения замен
exports/                           PNG-экспорты и metadata
```

Удалённые фон и медиа меню перемещаются в подпапку `removed`, а не стираются. F9 → Settings (изображения) и F9 → Menu design (медиа меню) показывают список удалённых файлов с размером и кнопками Restore, Delete permanently и Empty trash. И Delete permanently, и Empty trash требуют повторного подтверждения. Restore не перезаписывает существующий файл.

### Известные ограничения

- **Медиакомпозиция проверена частично.** Воспроизведение композиции, порядок camera events, выравнивание плиток при разных разрешениях и цвет пустых плиток не проверялись в последнем живом прогоне. Включайте её только в сохранении, которое не боитесь покинуть.
- **Режимы захвата.** Семантические фильтры (`NPC`, `Враги и боссы`, `Тайлы и земля`, `Игровой HUD`, `Скрыть размытие / виньетку`) и сброс проверены вживую в `Crossroads_ShamanTemple`. Переключение между всеми режимами захвата и применение пресетов в других комнатах лучше проверять в сохранении, которое не боитесь покинуть (применение пресета перезаписывает `ShaderStripMod.preserve.txt` после бэкапа).
- **Игровые сцены проверены не полностью.** Живая проверка 1.32.0 (собиралась как 1.31.1 на том же коде до поднятия версии) прошла с одним `ShaderStripMod` под Modding API `1.5.78.11833-77` при `1280×720` в `Crossroads_ShamanTemple` и охватила UI F9, семантические фильтры, обнаружение NPC (`_Props/Shaman Trapped`), экспорт прозрачного PNG (с HUD и без), удержание `F8` во время захвата PNG, предупреждение о конфликте `F10` и переключение изоляции. Переходы между комнатами, смерть, катсцены, воспроизведение медиакомпозиции и другие видеокодеки в этом прогоне не проверялись.
- **GPU.** Прогон в `Crossroads_ShamanTemple` выполнялся на аппаратном GPU для прозрачного PNG и семантических фильтров; другие GPU и видеокодеки не проверялись.
- **Импорт только в Windows.** Выбор фона, логотипа и медиа использует Windows API.
- **Preserve-правила эвристические.** Правило нацелено на renderer, область спрайта или путь объекта, а не на смысловой тип объекта. Общие атласы дают ложные совпадения. Лимиты renderer/particle-источников могут пропустить объекты, подходящие под широкое правило; F9 → Performance и F9 → Rules теперь показывают количества и причины. Диагностика сбрасывается при смене сцены, изменении правил и выключении визуального режима; при выключенном F12 отчёт явно помечен как сухая проверка.
- **Настройки перезаписываются при сохранении.** Неизвестные будущие ключи и ручные комментарии могут потеряться в `ShaderStripMod.settings.txt`, в созданном моде пресете `ShaderStripMod.composition.txt`, в `ShaderStripMod.capture-presets.txt` и в `ShaderStripMod.hotkeys.txt`. Перед обновлением сохраните копии этих файлов (и `ShaderStripMod.preserve.txt`).
- **Конфликты клавиш проверяются только внутри мода.** Hollow Knight и другие моды могут уже использовать ту же клавишу. Редактируйте `ShaderStripMod.hotkeys.txt` только при закрытой игре. Esc, Enter, Tab и стрелки зарезервированы; если очистить клавишу браузера, открыть его с клавиатуры можно будет только после правки файла.
- **Клавиши камеры.** При открытом браузере клавиши фиксации камеры, дампа, перечитывания правил и изоляции игнорируются; фиксация включается и снимается кнопкой в F9 → Settings. Клавиша изоляции сохраняет фиксацию камеры и только выключает изоляцию геймплея.
- **Кроссплатформенность не обещается.** Modding API кроссплатформенный, но выбор файлов и живое поведение этого мода поддерживаются только на Windows.

### Удаление

1. Закройте игру.
2. Удалите папку `Managed\Mods\ShaderStripMod`.
3. При желании удалите runtime-файлы и папки из списка выше.

### Сборка из исходников

Требования: Windows, .NET SDK с targeting pack .NET Framework 4.7.2 и установленный Hollow Knight с Modding API.

Укажите путь к managed-DLL игры одним из способов:

```powershell
# Вариант A: локальная игнорируемая копия
# Скопируйте содержимое hollow_knight_Data\Managed в HollowKnightManaged\
dotnet build ShaderStripMod.csproj -c Release

# Вариант B: явный путь
dotnet build ShaderStripMod.csproj -c Release -p:HollowKnightRefs="C:\Program Files (x86)\Steam\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\"
```

Если `Assembly-CSharp.dll` не найден, проект завершится с понятным сообщением. Результат сборки — `bin\Release\ShaderStripMod.dll` и `.pdb`.

Окружение сборки не зафиксировано. Пересборка из этих исходников может получить другой MVID и контрольную сумму PDB при тех же телах методов. В публичный релизный ZIP входит проверенный бинарник 1.32.0.

Автоматические проверки:

```powershell
dotnet run --project Tests/RegressionChecks.csproj -c Release
dotnet run --project Tests/MenuResourcesChecks.csproj -c Release
dotnet run --project Tests/MenuMediaChecks.csproj -c Release
dotnet run --project Tests/TexturePreviewChecks.csproj -c Release
dotnet run --project Tests/PersistenceChecks.csproj -c Release
dotnet run --project Tests/BrowserInputGateChecks.csproj -c Release
dotnet run --project Tests/MenuBackgroundDecorationsChecks.csproj -c Release
dotnet run --project Tests/CameraPinChecks.csproj -c Release
```

Стабильная 1.32.0 проходит 159 660 assertion в этих восьми проектах. RegressionChecks покрывает режимы захвата и лимиты пресетов, семантические фильтры, политику прозрачного PNG, разбор и round-trip файла пресетов, приостановку preserve-правил, восстановление снимка, раскладки без зазоров, режимы размещения, пресеты formatVersion=1/2, отказ от неподдерживаемой версии, миграцию старого профиля, восстановление после hitstop, политику неактивных состояний, горячие клавиши (включая разбор конфликта F10 Modding API) и локализацию. Большинство — попиксельные сравнения GIF и preview, они не заменяют полноценный тест по множеству комнат.

### Сообщения об ошибках

Укажите версию игры, версию мода, сцену, шаги и воспроизводится ли проблема с отключёнными другими модами. Не публикуйте неотредактированные `Player.log` и `ModLog.txt`: в них могут быть локальные пути, имя пользователя Steam и список установленных модов.

### Лицензия

MIT. См. [LICENSE](LICENSE).

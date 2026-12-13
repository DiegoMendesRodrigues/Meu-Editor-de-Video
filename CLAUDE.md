# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

**Meu Editor de Vídeo** — non-linear video editor for Windows 11 x64, Linux x64 (Debian, MX Linux, Ubuntu, Linux Mint, Pop!_OS, Zorin OS with the `.deb`; Fedora with the `.rpm`; Arch Linux, Manjaro, EndeavourOS with the Pacman package), from one code base. Linux is validated by CI only (no local VM). C#/.NET 10, Avalonia 12 with the Fluent theme, MVVM via CommunityToolkit.Mvvm, DI via Microsoft.Extensions.Hosting. FFmpeg (via FFmpeg.AutoGen), ONNX Runtime (DirectML/CPU), Whisper.net, NAudio (WASAPI) / SDL3 audio, SkiaSharp + HarfBuzz text, OpenCvSharp. License GPL-3.0-or-later (`LICENSE.md`; the build copies it as `LICENSE.txt` next to the exe, and `build-installer.ps1` / `generate-notices.ps1` read it).

- UI text, docs (`documentation/`), code comments, and commit messages are in **Portuguese (pt-BR)**.
- `website/` (PHP site, 6 languages) is git-ignored and not part of the build; its notes are in `website/LEIA-ME.md`. Its Manual do usuário page shows the same `documentation/MANUAL_DO_USUARIO*.md` (copy them with `website/sincronizar-manual.ps1` after changing a manual).
- Spec: `ESPECIFICACAO_TECNICA_E_FUNCIONAL.zip` (RF/RNF/CA ids referenced in code and comments).
- Architecture reference: `documentation/DOCUMENTACAO_TECNICA.md`. It includes "Como estender" recipes for new effects, transitions, export templates, AI models, shortcuts, and `.med` migrations. Follow them.

## Commands

```powershell
pwsh scripts/fetch-deps.ps1                       # deps/ for the host OS (SHA-256 checked against scripts/deps.lock.json): Windows FFmpeg+MODNet+VC++; Linux FFmpeg (BtbN shared)
dotnet build MeuEditorDeVideo.sln                 # TreatWarningsAsErrors: must build with 0 warnings
dotnet test MeuEditorDeVideo.sln
dotnet test tests/MeuEditorDeVideo.UnitTests --filter "FullyQualifiedName~RecentProjectRemovalTests"   # single class
dotnet test MeuEditorDeVideo.sln --filter "FullyQualifiedName~Architecture"
dotnet test tests/MeuEditorDeVideo.MediaTests --filter "Categoria=Desempenho"
dotnet run --project src/MeuEditorDeVideo.Desktop # exe: src/MeuEditorDeVideo.Desktop/bin/Debug/net10.0/MeuEditorDeVideo.exe
$env:MED_GERAR_MINIATURAS=1; $env:MED_VIDEOS_DEMO="<folder with Praia.mp4, Leitura.mp4, Casa.mp4, Floresta Amazônica.mp4>"; dotnet test tests/MeuEditorDeVideo.IntegrationTests --filter "FullyQualifiedName~GeradorDeMiniaturas"   # regenerate resources/previews/*.jpg
pwsh scripts/build-installer.ps1                  # publish + WiX MSI (installer/Msi) + Burn Setup.exe (installer/Bundle) into artifacts/installer
pwsh scripts/build-msix.ps1                      # MSIX for the Microsoft Store into artifacts/store (-TestSign for a local install test); see documentation/MICROSOFT_STORE.md
pwsh scripts/generate-notices.ps1                 # regenerate THIRD-PARTY-NOTICES.txt after any dependency change (GPL text comes from LICENSE.md)
pwsh scripts/build-deb.ps1 -Maintainer "Name <email>"  # Linux .deb into artifacts/linux (or env MED_DEB_MAINTAINER)
pwsh scripts/build-rpm.ps1 -Packager "Name <email>"    # Fedora .rpm (rpmbuild) into artifacts/linux; same publish folder and file layout as the .deb (scripts/lib/arvore-linux.ps1)
pwsh scripts/build-arch.ps1 -Packager "Name <email>"   # Arch/Manjaro/EndeavourOS .pkg.tar.zst (tar + zstd) into artifacts/linux
python scripts/build-language-pack.py it-IT            # (use a folder name of resources/languages, or --all) builds the language pack .zip + index.json into artifacts/languages
pwsh scripts/offline-check.ps1                    # runtime check that the app opens no network connections (Windows, Linux `ss`)
```

- MediaTests and IntegrationTests need `deps\ffmpeg` (run `fetch-deps` first). They generate test media with `ffmpeg` in a temp folder whose path has accents. On Linux the layout is `deps/ffmpeg/{bin,lib}` (the ffmpeg binary finds its libraries via RPATH `$ORIGIN/../lib`; `src/AppContent.props` copies both folders). Their tests use `[FFmpegFact]`/`[FFmpegTheory]` (`tests/Shared/FFmpegFactAttribute.cs`): without `depsfmpeg` they are skipped with the `fetch-deps` hint; CI sets `MED_REQUIRE_FFMPEG=1` so a missing ffmpeg fails instead.
- AI tests (`ModelFact`/`ModeloFact`, `WhisperFact`) are skipped when their model files are absent (`%MED_MODELS_DIR%`, `deps\ai-models`, installed models).
- IntegrationTests run sequentially and use `Support/AppContainer.cs`, which mirrors the app's DI composition (`AddMeuEditor`) without a window.
- Persisted identifiers (effect types and parameter keys, enum names in `.med`, shortcut ids) are locked by `PersistedIdentifiersTests` against `tests/MeuEditorDeVideo.UnitTests/Domain/identificadores-persistidos.txt` (additions are fine; renames/removals need a migration in `MedMigrations.cs`, then `MED_ATUALIZAR_IDENTIFICADORES=1` to rewrite the list). `MedFormatCompatibilityTests` opens `Fixtures/med/v1.4.med` (a file written by 1.4); keep old fixtures when the format changes (`MED_GERAR_FIXTURES=1` writes the current one).
- NuGet vulnerability warnings (NU1901–NU1904) are shown but never fail the build (`Directory.Build.props`); other warnings still do. `global.json` sets the SDK floor (10.0.404, `rollForward: latestMajor`): CI installs exactly that, a newer local SDK (e.g. 11) still builds but can add warnings the CI lacks. `.editorconfig` turns on the analyzer rules that find likely defects and that the code already meets (CA2016, CA1806, CA2245, CA2201, CA1001) and sets `end_of_line = crlf`; enable another rule only after fixing what it finds (run `dotnet build -p:AnalysisMode=Recommended -p:TreatWarningsAsErrors=false` to list candidates).
- Package versions are central in `Directory.Packages.props`. App version is the single `<Version>` in `Directory.Build.props`.
- Cross-platform: OS-specific code stays behind `OperatingSystem.Is…()` in `net10.0` projects (recipe "Recurso que depende do sistema operacional" in `DOCUMENTACAO_TECNICA.md`). User-visible OS differences (install, Wayland limits) are in the manuals. Packages with per-OS native assets are conditioned on `MedPlataforma` (`windows`/`linux`, from `-r <rid>` or the build host; `Directory.Build.props`). Check another OS's restore with `-p:MedPlataforma=linux` in a scratch copy, not in the repo's `obj/`. Projects without Windows APIs target `net10.0`; keep them that way.
- CI (`.github/workflows/build.yml`): win-x64 and linux-x64 (ubuntu-22.04); packages are built and install-tested on push to main (`scripts/ci/testar-instalador.ps1`, `scripts/ci/testar-deb.sh`: CI/container only, they install the app and wipe its user data). The `.deb` runs in one step per image (Debian 12, Ubuntu 22.04, 24.04; `scripts/ci/testar-deb-conteiner.sh` with `IMAGEM`), each with its own `timeout-minutes`, and `apt` retries inside the container. Publishing the `.deb` needs the repository variable `MED_DEB_MAINTAINER` (without it a test-only package is built and not uploaded).

## Architecture

Layered solution, 15 projects in `src/`. The layering is **enforced by NetArchTest tests** in `tests/MeuEditorDeVideo.UnitTests/Architecture/`.

- `Domain`: immutable records (`Project`, `Sequence`, `Track`, `Clip`, `MediaAsset`…). No package references.
  - Time is `MediaTime`, a `long` in **flicks** (705,600,000 per second). Never use `double` for model time.
  - Edits are `IEditCommand`s (`Project Apply(Project)`, returning a new state) recorded in `EditHistory` (full-state snapshots; `MergeKey` coalesces slider drags).
  - Business-rule violations throw `EditRejectedException`, with a pt-BR message shown to the user.
- `Core`: interfaces, DTOs, `MedError`/`MedErrors` (user-facing error codes such as `MED-3003`). Depends only on `Domain`.
- `Application`: use cases (project open/save/recover, import, render queue, autosave). It sees **only `Core` interfaces**, never engines, `Infrastructure`, or the UI toolkit.
- `Infrastructure`: settings JSON (`%APPDATA%\MeuEditorDeVideo\settings.json`), paths, Serilog, cache, hardware detection.
  - Data folders come from `AppPaths` (`AppPaths.Roots`): Windows `%APPDATA%`/`%LOCALAPPDATA%`, Linux `~/.config`/`~/.local/share`. Tests take paths from `new AppPaths()`, never hard-coded; `scripts/ci/testar-instalador.ps1` repeats the same folders, so change both together.
- Engines: `ProjectEngine` (`.med` format), `TimelineEngine` (evaluate the timeline at time t, snapping), `MediaEngine` (FFmpeg), `ImageEngine` (effects, text, masks, tracking), `AudioEngine` (mix, DSP, WASAPI), `AIEngine` (`.medmodel` packages, ONNX sessions), `RenderingEngine` (compositor, `PreviewEngine`, `RenderEngine` export).
  - Engines must not reference `Desktop`, `Presentation` or `Application`.
  - Each engine exposes an `Add…` DI extension method.
- `Presentation` (`net10.0`): view models, `IDialogService`, `INavigationService`, `ShortcutService`, `ProjectWorkflow`, `Translator`. No WPF/Avalonia (`LayeringTests`): keys are `MedKey`/`MedModifiers` (same names and values as WPF `Key`/`ModifierKeys`; `Desktop/Controls/KeyMapping.cs` casts, `DesktopTests` checks), colors are `ArgbColor` or `"#AARRGGBB"` strings, points `PointD`, preview frames `DisplayFrame` (shown by the Desktop's `FrameImage.Frame`), thumbnails `BgraImage` (`BgraBitmaps` converter). The UI thread is `UiThread.Dispatcher` (`IUiDispatcher`; the Desktop `App` sets `AvaloniaUiDispatcher` at startup; tests run `Post` inline and timers never fire). Opening files/URLs goes through `SystemShell`.
- `Presentation/Hosting`: `EditorComposition.AddMeuEditor` is the shared DI composition (engines, use cases, view models); `EditorStartup` holds the toolkit-independent startup/restart steps.
- `Desktop` (Avalonia, `net10.0`, assembly/exe `MeuEditorDeVideo`): views, controls and dialogs only. `App.axaml.cs` (`ConfigureServices`) calls `AddMeuEditor` and adds only `IThemeService`, `IDialogService` and `MainWindow`. Implementations are bound to `Core` interfaces only in these two places. Tests: `tests/MeuEditorDeVideo.DesktopTests` (Avalonia.Headless; `Support/Ui.cs` runs and captures windows).
- `AIEngine` vision services (`Vision/`): `SegmentationService` (MODNet person matte), `CameraTracker` (head/body auto-framing), `FaceLandmarkService` + `FaceMeshDetector` (MediaPipe Face Mesh V2, 478 points) used by `FaceRetouch` (effects `ai.beauty`, `ai.makeup`). `SmartMaskService` + `Sam2Segmenter` (SAM 2.1 Tiny, 5 ONNX graphs, community export pinned by revision) behind the smart brush (Composição › Máscaras): the frame is encoded once, each stroke runs only the decoder, and the result becomes an ordinary free mask (`MaskKind.Path`); the model installs from that tab (`CompositionInspectorViewModel.SmartBrush.cs`). `Sam2VideoTracker` follows the object through the video (memory bank, stops at scene cuts via `SceneCutDetector`) and writes shape keys with `MaskMorph`; `CompositionInspectorViewModel.ObjectUse.cs` has the "Usar o objeto" shortcuts (blur/gray background, isolate, one-click object color via `IMediaAnalysisService.AutoColorOfRegionAsync`, object on its own layer, and remove object: `VideoInpaintService` runs LaMa, fixed 512 × 512 and CPU-only because DirectML rejects its FFT, over a crop around the mask and re-encodes the clip). The virtual assistant also knows the AIs: `AiHelpKnowledge` builds help sections (providers, models, prices, comparisons, local models) from the cloud catalog and `modelos.json`, in six languages, via `IHelpExtraKnowledge`. Manual screenshots of these screens (six languages, real editor with a fake model) come from `CapturasNovidadesDoManualTests` (`MED_GERAR_CAPTURAS_NOVIDADES=<documentation/imagens>`, `MED_CAPTURAS_QUADRO=<jpg>`). Optional models are listed in `resources/ai-models/modelos.json` (pinned URL + SHA-256, license text in `resources/ai-models/licencas/`) and installed by the user from the app; don't copy them into `deps\ai-models`.
- Virtual assistant (Ajuda › Assistente virtual, Shift+F1): `Application/Help/ManualKnowledgeBase` (manual sections + BM25 search, no model) and `HelpAssistantService` (prompt in the UI language); `AIEngine/Assistant/GenAiAnswerGenerator` runs the optional `HelpAssistant` model (Phi-4-mini ONNX int4, ONNX Runtime GenAI, DirectML). Catalog entries can have `extraFiles` (multi-file models). The six manuals must keep identical heading lines (`ManualKnowledgeBaseTests`).
- `CloudAIEngine` (cloud AI, decision of 2026-12-05; plan in `documentation/PLANO_CENTRAL_DE_IA.md`): the second network exception, HTTP only, depends only on `Core`, no access to media/projects/timeline. Contracts live in `Core/AI/Cloud` (no HTTP). Provider, manufacturer, model and endpoint ids are text and the cloud catalog is data (`CloudCatalog`, checked by `CloudCatalogValidator`: endpoint paths are relative and links are HTTPS; the destination host is fixed in each adapter, never read from the catalog). Cloud is off by default, never sends anything without per-operation consent, and API keys live only in the OS secret store (`ISecretStore`). `PrivacyTests` has a dedicated test for it; it is not in `ProductAssemblies`.
- `ModelDownloads`: one of only two assemblies allowed to use the network (the other is `CloudAIEngine`, above) (HTTP to pinned URLs with SHA-256, only when the user clicks Instalar; plus `HttpLanguageCatalog`, which reads `languages/index.json` of the product site when the user opens Configurações › Instalar um novo idioma, and `HttpUpdateChecker` for Ajuda › Verificar atualizações and the 30-day startup check, see `Core/Updates/UpdateEndpoints`; the request sends only `language` and `os`). `PrivacyTests` fails the build if any other product assembly touches `System.Net.*`. Keep it that way. A new product assembly must be added to `ProductAssemblies` in those tests.

### `.med` project format (ProjectEngine)

- ZIP container with `manifest.json` and `project.json`.
- Saves are atomic (temp file, then verify, then replace).
- Versioned by `MedMigrator.Current`. Migrations in `Format/MedMigrations.cs` operate on raw JSON.
- New `Domain` fields need neutral defaults, or old files won't load.
- Persisted identifiers must never be renamed: effect type strings in `EffectCatalog`, `TransitionKind` values, shortcut ids in `ShortcutCatalog`.

### Preview and export pipeline

- `TimelineEvaluator`: visible layers at time t.
- `FrameRenderer`: decodes frames through `IVideoFrameSource` (proxy when available), applies the effect stack (`EffectProcessor` interleaved with `IAiFrameProcessor`), and rasterizes text.
- `CpuCompositor`: composites the layers (2.5D perspective).
- `PreviewEngine`: has a render thread and an audio thread. The WASAPI playback position is the master clock.
- `RenderEngine`: drives export through the same path with FFmpeg encoding (NVENC/AMF/QSV/software).

### Timeline editing commands (`Domain/Editing/TimelineCommands.cs`)

- `SplitClipsCommand` (Dividir) and `JoinClipsCommand` (Juntar os cortes): a join only merges neighbours that continue the same media (`CanJoin`: contiguous source, identical settings); `FindCut` locates a joinable cut near the playhead.
- `RemoveClipsCommand`: `Ripple` closes the gap on the clip's track (Excluir e fechar o espaço); `AllTracks` closes it on every unlocked track (Excluir e juntar) and is rejected if another track would overlap.

### Desktop (Avalonia) conventions

- **Navigation:** pages are `PageViewModel`s mapped to views by `DataTemplate`s in `App.axaml` (inspector panels: `Views/Panels/InspectorTemplateSelector`). `INavigationService.NavigateTo<T>()` switches pages; `OnNavigatedTo()` refreshes state.
- **Dialogs:** view models never create windows: they call a typed `IDialogService` method (interface in `Presentation/Services/IDialogService.cs`, implementation in `Desktop/Services/DialogService.cs`), so they stay testable with fakes. Modal dialogs are synchronous through `DialogHost.ShowModal` (`ModalLoop`).
  - Adding a method means updating the fakes in `tests/MeuEditorDeVideo.UnitTests/Application/*Tests.cs` and `tests/MeuEditorDeVideo.DesktopTests/Support/*Fakes.cs`.
  - Simple custom dialogs are code-only `Window`s in `Views/Dialogs/` (e.g. `PromptWindow`).
  - Every window in the `Views.Dialogs` namespace is fitted to the screen's usable area when it opens (`Services/JanelasNaTela`, started in `App.Initialize`; `AjusteDeEscala` shrinks the content below a minimum size). Keep a new dialog in that namespace, with its buttons outside any scroll area, and add it to `DialogsTests.TelaBaixa.cs` (`Tela_baixa_testa_todos_os_dialogos` fails if one is missing).
  - `KeyMapping` (`ToMed`/`ToAvalonia`) maps Avalonia keys and modifiers to `MedKey`/`MedModifiers` (Control to Control, Meta to Windows). Desktop tests simulate the main modifier with `Ui.Principal` (always Ctrl).
- **Strings:** `Resources/Strings/{Common,Editor}.axaml` (`sys:String` keys like `Editor.NaoSalvo`). Theme brushes are `DynamicResource` keys `Med.*` (`Med.Text`, `Med.Background`, `Med.Panel`, `Med.Accent`, `Med.Danger`…), defined per `ThemeVariant` in `Themes/Palette.axaml`; `ThemeService` sets `RequestedThemeVariant`. Shared style classes (`med-panel`, `med-section-title`, `med-muted`, `med-accent`, `med-toolbar`, `med-icon`) are in `Themes/Styles.axaml`.
- **Bindings are compiled** (`AvaloniaUseCompiledBindingsByDefault`): every view and `DataTemplate` needs `x:DataType`; a wrong path fails the build.
- **Gallery thumbnails** (Filtros, Efeitos, Cor, and the Remover fundo picture in the IA tab): `Presentation/Media/EffectPreviews.cs` serves JPEGs from `resources/previews/` (embedded in `Presentation`, name from `EffectPreviews.ResourceName(key)`), made by running the real `EffectProcessor` over frames of real videos (`GeradorDeMiniaturas`, gated by `MED_GERAR_MINIATURAS=1`). A missing file falls back to the synthetic scene drawn in code. Regenerate after adding or changing an effect, filter or color preset; `resources/previews/sem-miniatura.txt` lists the keys that stay synthetic.
- **Icons:** font `Med Icons` (`resources/fonts/MedIcons.ttf`, from Fluent UI System Icons, same codepoints as Segoe Fluent Icons). A new icon needs an entry in `resources/fonts/icones.json` and a rebuilt font (`scripts/build-icon-font.py`); `BaseTests` fails if a codepoint used in Desktop/Presentation code has no glyph.
- **Title bar:** Avalonia draws its own title text when the client area is extended; `MainWindow.HideDrawnTitle` hides it (app styles don't reach that overlay).
- **Styling:** don't apply broad selectors (e.g. every `Control`) just for margins; set `Margin` directly or use a class.
- **Editor window** (`Views/EditorView.axaml` + code-behind): menus Arquivo/Editar/Visualizar/Projeto/Ferramentas/Ajuda bind to `Timeline.*` and `Preview.*` commands; menu shortcuts are shown via `ctl:ShortcutText.Action` (ids from `ShortcutService`). Visualizar › Modo do layout (`AplicarLayout`: Padrão, Linha do tempo, Vídeo) re-parents `PainelMonitor`/`PainelPropriedades` and changes grid spans in code; it must restore the default layout before applying another or maximizing the monitor. Monitor zoom, playback quality, loop (`PreviewViewModel.LoopPlayback`) and the pixel ruler (`Controls/MonitorRuler.cs`) live there too. Ajuda › Verificar atualizações calls `Presentation/Services/UpdateCheckService` (network code stays in `ModelDownloads`).
- **Startup:** there is no home screen. The app opens the editor with an untitled project (after offering autosave recovery); File lists the last 5 recent projects (`MenuArquivo_SubmenuOpened`).
- **Language packs:** more languages are installed from the site by Configurações › Geral › Instalar um novo idioma (`Views/Dialogs/LanguagePacksWindow`, `Application/Languages`, `Core/Languages`; format, publishing and tests in `documentation/PACOTES_DE_IDIOMA.md`). A pack is a `.zip` with `manifest.json`, `strings.tsv` (same format as `resources/i18n/<lang>.tsv`) and the translated manual; its source lives in `resources/languages/<code>/` and `scripts/build-language-pack.py` builds the `.zip` and `index.json` into `artifacts/languages/`. `SupportedLanguages.All` = the six built-in languages + the installed ones (`LanguagePackStore.Register` runs in `App.StartAsync` before the saved language is read). After adding visible text, translate the new ids in `resources/languages/*/strings.tsv` too and bump their `version`.
- **Languages:** pt-BR source text is the translation key. `resources/i18n/origem.json` (from `scripts/extract-strings.py`) plus `<lang>.tsv` files (`id<TAB>text`, id = first 8 hex of SHA-256 of the pt-BR text) for `en`, `es`, `fr`, `de`, `pt-PT`. `Presentation/Localization/Translator` + `Desktop/Localization/LocalizationHook` translate the visual tree at load time (the extractor also scans `.axaml`, `ToolTip.Tip` and `Watermark`); code-built messages go through `Translator.T`/`F`. When adding visible text, re-run the extractor and add the five translations (`TranslatorTests` checks ids and `{n}` markers). The user manual has one file per language (`MANUAL_DO_USUARIO.<lang>.md`). Saving a different language in Settings restarts the app (`App.RestartForLanguage`), since translation happens once at load.
- **Welcome window:** if any preference is missing or empty (`UserPreferences.IsComplete`, read before the host is built), `App.AskPreferencesAsync` shows `Views/Dialogs/WelcomeWindow` before the main window; it cannot be closed without saving. Testing a first run means emptying the registry key (Windows): back it up first.
- **Preferences:** on Windows `HKCU\Software\Meu Editor de Vídeo` (`Name`, `Language`, `ThemeColor`, `CheckForNewVersions`, `LastCheck`) via `IUserPreferencesStore`/`RegistryPreferencesStore`; on Linux a JSON file (`FilePreferencesStore`). They override `settings.json`. Testing the real app also touches this key; back it up too.
- Controls need `AutomationProperties.Name` (accessibility; also used by UI Automation testing).
- **Global F10** (stop screen recording): `IGlobalHotkey` via `GlobalHotkeys.Current`, implemented with SharpHook (`Services/SharpHookGlobalHotkey.cs`); under Wayland it only works with the window focused.
- `BuiltInComInteropSupport` must stay `true` in the Desktop csproj: NAudio (WASAPI) and SAPI speech use COM (`RuntimeConfigTests`).
- The user manual `documentation/MANUAL_DO_USUARIO.md` ships with the app (Ajuda › Manual, F1). Update it when user-visible behavior changes.

## Working on this machine

- Testing the real app touches the user's data: `%APPDATA%\MeuEditorDeVideo\settings.json` (recent projects) and `%LOCALAPPDATA%\MeuEditorDeVideo\` (autosave, cache, installed AI models, render queue).
  - Back up `settings.json` before driving the app and restore it afterwards.
  - Remove only test-created autosave and project files.
- While the app runs from `src/MeuEditorDeVideo.Desktop/bin`, Windows locks its DLLs and `dotnet build`/`dotnet test` would fail with MSB3027; the Desktop project now stops earlier with a clear message (`MedConferirAppAberto` target; `-p:MedIgnorarAppAberto=true` turns it off). To keep building while the app is open, run it from a copy: `pwsh scripts/run-copy.ps1`. Ask before closing a user's instance; to only check compilation, build one project with `-o` into a scratch folder.
- Drive the app through UI Automation (`AutomationProperties.Name`) or Win32 `SendMessage`; don't use `SendKeys` (keys may go to another window).
- When capturing screenshots of the app, capture only its window (e.g. `PrintWindow`), never the full screen.

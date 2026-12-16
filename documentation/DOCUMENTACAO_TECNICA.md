# Documentação técnica — Meu Editor de Vídeo

Documento para quem vai manter o projeto (entregáveis ENT016, RNF018 e CA023). Descreve o que o **código** faz hoje. Quando o plano ou a especificação previam outra tecnologia, a diferença está na seção [Diferenças em relação ao plano](#diferenças-em-relação-ao-plano).

Documentos complementares, que não são repetidos aqui:

- [DEPENDENCIAS.md](DEPENDENCIAS.md): pacotes NuGet, binários nativos e licenças.
- [MODELOS_IA.md](MODELOS_IA.md): catálogo, pacotes `.medmodel` e comportamento dos recursos de IA.
- [DESEMPENHO.md](DESEMPENHO.md): detecção de hardware, ajuste automático e tela de configurações.
- [INSTALADOR.md](INSTALADOR.md): MSI, Setup.exe, instalação silenciosa e assinatura de código.
- [MANUAL_DO_USUARIO.md](MANUAL_DO_USUARIO.md): uso do aplicativo (não é técnico).

---

## Visão geral

O **Meu Editor de Vídeo** é um editor de vídeo não linear para Windows e Linux (Debian/Ubuntu). A interface é em português do Brasil, com traduções para outros cinco idiomas. Ele faz edição em múltiplas trilhas, pré-visualização, exportação, textos, composição 2,5D, áudio e recursos de IA.

Características fundamentais:

| Item | Valor no código |
|---|---|
| Runtime | .NET 10 (`net10.0`), `LangVersion latest`, `Nullable enable`, `TreatWarningsAsErrors` (`Directory.Build.props`) |
| Interface | Avalonia 12.1.6 (tema Fluent) com MVVM via CommunityToolkit.Mvvm 8.4.2 (`ObservableProperty`, `RelayCommand`) |
| Injeção de dependências | Microsoft.Extensions.Hosting 10.0.14 (`Host.CreateDefaultBuilder` em `src/MeuEditorDeVideo.Desktop/App.axaml.cs`) |
| Mídia | FFmpeg 9.0.2 (build `full_build shared`, GPL) acessado por FFmpeg.AutoGen 9.0.1.1 |
| IA local | ONNX Runtime 1.24.4 (DirectML no Windows, CPU em todos); Whisper.net 1.9.1 (whisper.cpp) |
| Áudio | NAudio.Wasapi 2.2.1 (saída no Windows), SDL3 (saída no Linux) e DSP próprio em `src/MeuEditorDeVideo.AudioEngine/Dsp` |
| Visão computacional | OpenCvSharp4 4.13 |
| Logs | Serilog (arquivo rotativo local) |
| Licença | GPL-3.0-or-later (`LICENSE.md`; `Directory.Build.props`, `Copyright`) |
| Plataforma alvo | Windows 11 x64 (`win-x64`) e Linux x64 (`linux-x64`, Debian 12+ e Ubuntu 22.04+; validado pelo CI): pacotes nativos escolhidos pela propriedade `MedPlataforma` (`Directory.Build.props`; ver `DEPENDENCIAS.md`) |
| Processamento | 100% local. O único código com rede é o downloader de modelos e o verificador de atualizações (ver [Privacidade e segurança](#privacidade-e-segurança)) |

Versão atual: `1.6.0` (`<Version>` em `Directory.Build.props`).

---

## Arquitetura

### Camadas e projetos

A solução (`MeuEditorDeVideo.sln`) tem 14 projetos em `src/`, 4 projetos de teste em `tests/` e o instalador em `installer/`.

| Camada | Projeto | Responsabilidade |
|---|---|---|
| Núcleo do modelo | `Domain` | Entidades imutáveis (projeto, sequência, trilha, clipe), tempo racional, comandos de edição e histórico. Sem dependências de pacote. |
| Contratos | `Core` | Interfaces, enums, DTOs e erros (`MedError`) usados por todas as outras camadas. Depende só de `Domain`. |
| Aplicação | `Application` | Casos de uso: projeto (abrir, salvar, recuperar), importação de mídia, fila de renderização, salvamento automático e avaliação de desempenho. Não conhece motores nem UI. |
| Infraestrutura | `Infrastructure` | Caminhos, configurações JSON, logs (Serilog), manutenção de cache, detecção de hardware e biblioteca de modelos de exportação. |
| Motores | `ProjectEngine` | Formato `.med` (leitura, gravação atômica, migrações), autosave e localização de mídias. |
| Motores | `TimelineEngine` | Avaliação da timeline em um instante (quais camadas aparecem e com qual transformação) e encaixe (snap). |
| Motores | `MediaEngine` | FFmpeg: sondagem, decodificação, miniaturas, formas de onda, proxies, codificação e SVG. |
| Motores | `ImageEngine` | Efeitos por quadro, LUT, máscaras, texto, rastreamento e refino de bordas. |
| Motores | `AudioEngine` | Mixagem, DSP, análise de loudness e saída de áudio (WASAPI no Windows, SDL3 nos demais). |
| Motores | `AIEngine` | Registro de modelos, pacotes `.medmodel`, sessões ONNX, segmentação, fala, cenas e melhoria de imagem. |
| Motores | `RenderingEngine` | Compositor, pré-visualização e exportação (motor de renderização). |
| Rede (isolado) | `ModelDownloads` | Um dos dois assemblies com HTTP. Usado pela ferramenta "Baixar modelos de IA", pelos pacotes de idioma e por Verificar atualizações. |
| Rede (isolado) | `CloudAIEngine` | O outro assembly com HTTP: adaptadores dos provedores de IA na nuvem, catálogo da nuvem e transferência de resultados. Só depende do `Core`. Ver [IA na nuvem](#ia-na-nuvem-central-de-ia). |
| Apresentação | `Presentation` | View models, serviços de interface (`IDialogService`, `INavigationService`, atalhos, fluxos de projeto, tradução) e o despachante `UiThread`. `net10.0`, sem WPF nem Avalonia: roda e é testado em Windows e Linux. |
| Apresentação | `Desktop` | Avalonia (assembly e executável `MeuEditorDeVideo`): janelas, controles, implementação dos diálogos, composição (DI) e tratamento global de exceções. `net10.0`, roda em Windows e Linux. |

### Grafo de dependências (referências de projeto)

```mermaid
graph TD
    Desktop --> Presentation
    Presentation --> Application
    Presentation --> Infrastructure
    Presentation --> ProjectEngine
    Presentation --> MediaEngine
    Presentation --> TimelineEngine
    Presentation --> ImageEngine
    Presentation --> AudioEngine
    Presentation --> AIEngine
    Presentation --> RenderingEngine
    Presentation --> ModelDownloads

    RenderingEngine --> TimelineEngine
    RenderingEngine --> MediaEngine
    RenderingEngine --> ImageEngine
    RenderingEngine --> AudioEngine
    RenderingEngine --> Core
    AIEngine --> ImageEngine
    AIEngine --> AudioEngine
    AIEngine --> Core
    AudioEngine --> TimelineEngine
    AudioEngine --> Core

    Application --> Core
    Infrastructure --> Core
    ProjectEngine --> Core
    MediaEngine --> Core
    ImageEngine --> Core
    TimelineEngine --> Core
    ModelDownloads --> Core
    Core --> Domain
```

`Presentation` referencia Application, Infrastructure, os motores e ModelDownloads, e monta a composição comum (`Presentation/Hosting/EditorComposition.AddMeuEditor`); `Desktop` só acrescenta o que depende do Avalonia. `UnitTests` referencia `Presentation`; `DesktopTests` (Avalonia.Headless) referencia `Desktop`.

Observações sobre o grafo:

- `Domain` não tem nenhum `PackageReference`.
- `Application` não referencia nenhum motor. Ele só enxerga as interfaces de `Core`. A ligação com as implementações é feita apenas na composição (`EditorComposition` e `Desktop/App.axaml.cs`).
- `Infrastructure` não referencia `MediaEngine`. A detecção de hardware recebe como delegates o resumo dos codificadores e o teste de decodificação D3D11VA, que a composição passa (ver `EditorComposition`, `IHardwareInfoService`).
- Nenhum projeto usa WPF. O texto é rasterizado com SkiaSharp e HarfBuzz (`src/MeuEditorDeVideo.ImageEngine/Text/TextRasterizer.cs`).

### Regras impostas por testes de arquitetura

Os testes em `tests/MeuEditorDeVideo.UnitTests/Architecture/` (NetArchTest.Rules) verificam as regras abaixo. Se uma regra precisar mudar, mude o teste junto e justifique no PR.

**`LayeringTests.cs`**

- `Domain` não depende de `Core`, `Application`, `Infrastructure`, da interface, `System.Windows` nem `Microsoft.Extensions`.
- `Core` não depende de `Application`, `Infrastructure`, da interface nem `System.Windows`.
- `Application` não depende de nenhum motor (`ProjectEngine`, `MediaEngine`, `TimelineEngine`, `ImageEngine`, `AudioEngine`, `AIEngine`, `RenderingEngine`), nem de `Infrastructure`, da interface ou `System.Windows`.
- Motores e `Infrastructure` não dependem da interface, de `Application` nem de `Presentation`.
- `Presentation` não referencia os assemblies do WPF (`PresentationFramework`, `PresentationCore`, `System.Xaml`, `WindowsBase`), do Avalonia nem `Desktop`, e não usa `Microsoft.Win32`. `System.Windows.Input.ICommand` é permitido: vem da biblioteca base.

**`PrivacyTests.cs`** (RF169, RNF005, CA016)

- Nenhum assembly do produto usa `System.Net.Http`, `System.Net.Sockets`, `System.Net.WebSockets`, `System.Net.WebClient`, `System.Net.HttpWebRequest` ou `System.Net.Mail`.
- Nenhum assembly do produto referencia `System.Net.Http`, `System.Net.Sockets` ou `System.Net.WebSockets.Client`.
- `ModelDownloads` é a exceção documentada. Ele só pode referenciar `MeuEditorDeVideo.Core` entre os projetos do produto, e só pode usar HTTP (sem sockets, WebSockets, e-mail ou `WebClient`). O teste também garante que `ModelDownloads` não está na lista de assemblies "normais".
- `CloudAIEngine` é a segunda exceção documentada (decisão de 05/12/2026), com as mesmas regras: só referencia `Core` entre os projetos do produto, só HTTP, fora da lista "normal". Os contratos da nuvem (`Core/AI/Cloud`) não podem usar rede.

Para incluir um novo projeto de produto nas regras, adicione-o à lista `ProductAssemblies` e, se ele tiver regras de camada, a `LayeringTests`.

---

## Composição e ciclo de vida

A composição comum fica em `src/MeuEditorDeVideo.Presentation/Hosting/EditorComposition.cs` (`AddMeuEditor`): motores, casos de uso, view models e serviços que não dependem do toolkit. `src/MeuEditorDeVideo.Desktop/App.axaml.cs` (`ConfigureServices`) só acrescenta `IThemeService`, `IDialogService` e `MainWindow`. Não há contêiner fora dessas duas classes. Cada motor expõe um método de extensão `Add...` que `AddMeuEditor` chama. Os passos que não dependem do toolkit (idioma, recuperação, último projeto, reinício) ficam em `Presentation/Hosting/EditorStartup.cs`.

### Sequência de inicialização (`App.StartAsync`)

`OnFrameworkInitializationCompleted` define `UiThread.Dispatcher = new AvaloniaUiDispatcher()`, põe `ShutdownMode.OnExplicitShutdown` (a janela de boas-vindas não pode encerrar o programa) e agenda `StartAsync`:

1. `EditorStartup.WaitForPreviousInstance`: ao reiniciar pela troca de idioma, espera a instância anterior terminar.
2. **Caminhos** (`new AppPaths()`) e pasta de fontes do usuário em `ImageEngine.Text.FontCatalog.UserFontsFolder`.
3. **Preferências** (`UserPreferencesStoreFactory.Create`: registro no Windows, arquivo JSON nos demais), lidas antes do host.
4. **Host** (`Host.CreateDefaultBuilder`):
   - `UseMeuEditorInfrastructure(paths, preferenceStore)` cria as pastas (`AppPaths.EnsureCreated`), configura o Serilog e registra `IAppPaths`, `ISettingsService` (`JsonSettingsService`) e `IExportTemplateStore`.
   - `ConfigureServices` registra os demais serviços (lista na próxima subseção).
   - Os argumentos da linha de comando não entram no host.
5. **Tratamento global de exceções** (`RegisterGlobalExceptionHandlers`, RNF010): ver a subseção própria.
6. `_host.StartAsync()` e log de início com `AppInfo.Version`.
7. **Idioma** (`EditorStartup.ResolveLanguage` + `ApplyLanguage`): o idioma salvo ou, sem valor, o do sistema (`SupportedLanguages.FromCulture`). Define a cultura das threads, carrega `i18n\<idioma>.tsv` e instala `Localization.LocalizationHook`. Ver [Idiomas e tradução](#idiomas-e-tradução).
8. `IThemeService.Apply(settings.Theme)`.
9. **Boas-vindas**, se `UserPreferences.IsComplete` for falso. Se o idioma escolhido for outro, o programa reinicia nele.
10. **Atalho global** (`GlobalHotkeys.Current = GlobalHotkeySupport.Create`): SharpHook, ou o atalho só com a janela em foco numa sessão Wayland.
11. Cria e mostra `MainWindow` direto no editor, com um projeto novo "Sem título" (`IProjectService.CreateUntitled`), e passa a `ShutdownMode.OnMainWindowClose`.
12. `EditorStartup.AfterMainWindowShownAsync`:
    - `AutosaveScheduler.Start()`;
    - `IRenderQueueService.InitializeAsync()`: lê `render-queue\queue.json`. Trabalhos que estavam `Running` viram `Interrupted`, e a fila é salva de novo;
    - manutenção em segundo plano (`Task.Run`, não bloqueia a interface): `IHardwareInfoService.Get()` detecta CPU, memória, GPUs, discos e codificadores (`EncoderCatalog.HardwareSummary` testa cada codificador; pode levar alguns segundos) e `ICacheMaintenance.Trim(limite)` reduz o cache ao limite de `PreviewCacheGigabytes` (mínimo 1 GB);
    - projeto inicial: um argumento `.med` existente (associação de arquivo, `StartupArguments.ProjectPath`); sem argumento, oferece recuperar um autosave (`OfferRecoveryAsync`) e, se não houver recuperação e `OpenLastProjectOnStartup` estiver ligado, abre o primeiro projeto recente. Falhas na abertura são registradas em log e não impedem a interface.

### Encerramento (`App.ShutdownServicesAsync`)

Ao fechar a janela, `MainWindow` pergunta sobre alterações não salvas (`ProjectWorkflow.ConfirmDiscardOrSaveAsync`). Se o usuário escolher "Não", as alterações não salvas são descartadas junto com o autosave. Depois de confirmado, `MainWindow.BeforeClose` chama `ShutdownServicesAsync`:

1. Descarta o atalho global (`GlobalHotkeys.Current`).
2. Se for reinício pela troca de idioma, `EditorStartup.Relaunch` abre a nova instância.
3. `EditorStartup.ShutdownAsync`: `AutosaveScheduler.DisposeAsync()` (idempotente) e `IProjectService.CloseAsync()`, que encerra a sessão de autosave do projeto atual (apaga a pasta de autosave).
4. `_host.StopAsync(5 s)` e `Dispose`.

### Registro de serviços

| Método de extensão | Registra (principais) |
|---|---|
| `UseMeuEditorInfrastructure` (Infrastructure) | `IAppPaths`, `ISettingsService` → `JsonSettingsService`, `IExportTemplateStore` → `JsonExportTemplateStore`, Serilog |
| `AddProjectEngine` (ProjectEngine) | `IProjectStore` → `MedProjectStore`, `IMediaLocator` → `MediaLocator`, `IAutosaveStore` → `AutosaveStore`, `IDomainJson` → `Format.DomainJson` |
| `AddMediaEngine` (MediaEngine) | `MediaCache`, `IMediaProbe`, `IThumbnailProvider`, `IWaveformProvider`, `IProxyService` → `ProxyService`, `IVideoFrameSourceFactory`, `IAudioSampleSourceFactory`, `IScreenRecorder` → `Recording.ScreenRecorder` (processo `ffmpeg.exe` com gdigrab e DirectShow; `Screens()` lista os monitores em pixels físicos e `ScreenRecordingOptions.Area` recorta um deles com `-offset_x/-offset_y/-video_size`; a janela `ScreenRecordWindow` registra F10 por `IGlobalHotkey` só durante a gravação; o exe é copiado para `ffmpeg\` por `src/AppContent.props`). A gravação tem uma implementação por sistema (`WindowsScreenRecorder`, `LinuxScreenRecorder` com x11grab) |
| `AddPreviewEngine` (RenderingEngine) | `AddAudioEngine` (`IAudioAnalysisService`), `ICompositor` → `CpuCompositor`, `IAudioOutputFactory`, `PreviewEngine` (transient), `IRenderEngine` → `RenderEngine` |
| `AddMeuEditorApplication` (Application) | `IProjectService` → `ProjectService`, `AutosaveScheduler`, `IMediaImportService`, `IRenderQueueService` → `RenderQueueService`, `IContentPackStore` → `Packs.ContentPackStore` (pacotes .medpack em `%LOCALAPPDATA%\MeuEditorDeVideo\Pacotes`; extrai só `figurinhas/`, `titulos/*.medtitle` e `modelos/*.med`, sem caminhos e com limite de tamanho). Pacotes incluídos no programa ficam em `pacotes\<id>` ao lado do exe (copiados de `resources/stickers` por `src/AppContent.props`; `ContentPackStore.BuiltInRoot`), são só leitura (`IsBuiltIn`, não podem ser removidos) e um pacote instalado com o mesmo id tem precedência. As 40 figurinhas do pacote Básico são arte original gerada por `scripts/generate-stickers.py` (Pillow) |
| `AddAiEngine` (AIEngine) | `IModelRegistry` → `ModelRegistry`, `OnnxSessionFactory`, `MatteCache`, `ISegmentationService`, `IAiFrameProcessor` (inclui `Interpolate`, fluxo óptico Farneback em `FrameInterpolator`), `ISceneDetectionService`, `IReframeService` → `ReframeService`, `IMediaAnalysisService` → `MediaAnalysisService` (etiquetas da biblioteca e "Combinar cor"), `IImageEnhancementService`, `IVoiceActivityService`, `IVoiceEnhancementService`, `ISpeechRecognitionService` → `WhisperTranscriber` |
| `AddModelDownloads` (ModelDownloads) | `IModelDownloader` → `HttpModelDownloader`, recebendo `ModelCatalog.AllowedHosts`; `IUpdateChecker` → `HttpUpdateChecker` |
| `AddMeuEditor` (Presentation) | Todos os anteriores, mais `CatalogModelInstaller`, `IHelpKnowledgeBase`, `INavigationService`, `IProjectWorkflow`, view models, `ShortcutService`, `ICacheMaintenance`, `IHardwareInfoService` |
| `App.ConfigureServices` (Desktop) | `AddMeuEditor`, `IThemeService` → `ThemeService`, `IDialogService` → `DialogService`, `MainWindow` |

`ImageEngine` e `TimelineEngine` não têm método `Add...`. Os motores que os usam recebem as classes diretamente.

### Tratamento global de exceções (RNF010)

`RegisterGlobalExceptionHandlers` em `Desktop/App.axaml.cs`:

- `Dispatcher.UIThread.UnhandledException`: registra no log, mostra a mensagem pelo `IDialogService` e marca como tratada. Se a exceção for `MedException`, usa o `MedError` dela. Caso contrário, usa `MedError.Unexpected` (código `MED-0000`, mensagem genérica em pt-BR).
- `AppDomain.CurrentDomain.UnhandledException`: registra como crítica.
- `TaskScheduler.UnobservedTaskException`: registra e marca como observada.

Mensagens de erro são `MedError(Code, Message, Cause)` (`src/MeuEditorDeVideo.Core/Errors/MedError.cs`). Os códigos ficam em `src/MeuEditorDeVideo.Core/Errors/MedErrors.cs`, com faixas: `MED-0000` (inesperado), `MED-1001` a `MED-1011` (arquivo de projeto), `MED-1101` a `MED-1103` (operações do projeto), `MED-3xxx` (exportação e renderização). Mensagens nunca devem conter conteúdo audiovisual.

---

## Domínio e modelo de edição

Projeto: `src/MeuEditorDeVideo.Domain`.

### Tempo

- `MediaTime` (`Domain/Time/MediaTime.cs`) é um `long` em **flicks**: 1 segundo = 705.600.000 ticks. Essa base divide exatamente as taxas comuns (23,976 / 24 / 25 / 29,97 / 30 / 50 / 59,94 / 60 FPS) e as taxas de áudio 44,1 / 48 / 96 kHz. Tempos do modelo nunca são `double`. Conversões aproximadas (`FromSecondsApprox`) são só para entrada do usuário.
- `FrameRate` (`Domain/Time/FrameRate.cs`): numerador e denominador normalizados (30000/1001 para 29,97).
- `Rational` (`Domain/Time/Rational.cs`): velocidade do clipe (ex.: 1/2 = câmera lenta de 50%).
- `Timecode`: formatação e interpretação de tempo para a interface.

### Entidades principais

Todas são `record`s imutáveis:

- `Project` (`Domain/Model/Project.cs`): `Id`, `Name`, `Settings` (`ProjectSettings`: resolução, FPS, cor etc.), `StorageMode` (`Linked` ou `Packaged`), `Media` (lista de `MediaAsset`), `Sequences` (a primeira é a principal), datas de criação e alteração.
- `MediaAsset` (`Domain/Model/MediaAsset.cs`): tipo (`Video`, `Audio`, `Image`, `ImageSequence`, `AnimatedGif`), caminho original, caminho relativo, `PackagedEntry`, tamanho, data de escrita, impressão digital, duração, dimensões, FPS e metadados técnicos.
- `Sequence`, `Track`, `Clip`, `Marker` (`Domain/Model/Timeline.cs`). `Clip` tem `Transform` (posição, escala, rotação 2D e 3D, recorte, profundidade), `Effects` (`EffectInstance`), `Keyframes` (propriedade → lista de `Keyframe`), `Masks`, `Trackers`, `Stabilization` e `Transitions` (`Domain/Model/Visual.cs`, `Composition.cs`).
- `Text` (`Domain/Model/Text.cs`): estilo, formato e animação de texto.

### Comandos e histórico

- `IEditCommand` (`src/MeuEditorDeVideo.Domain/Editing/EditHistory.cs`): `Description` (pt-BR, aparece no histórico), `MergeKey` opcional e `Project Apply(Project)`. O comando devolve um estado novo e nunca altera o original.
- Operações de regra de negócio lançam `EditRejectedException` com mensagem para o usuário.
- Comandos ficam em `Domain/Editing/`: `TimelineCommands.cs` (mover, aparar, dividir, remover, colar, velocidade, agrupar), `VisualCommands.cs` (atualizar clipe, congelar quadro, repetir, transições), `ProjectCommands.cs` (mídia, trilhas, marcadores, relocalização), `TextCommands.cs`, `AudioCommands.cs`, `AiCommands.cs`. `CompositeCommand` agrupa vários comandos em uma só ação de desfazer.
- `EditHistory` guarda os estados completos (estrutura compartilhada, então o custo é pequeno). Capacidade padrão: 500. Comandos consecutivos com o mesmo `MergeKey` dentro de 1,5 s viram uma única entrada (por exemplo, arrastar um controle deslizante). Ele rastreia o estado salvo (`MarkSaved`) para saber se há alterações. Não é thread-safe; use só a thread da UI.

### Efeitos e catálogo

`src/MeuEditorDeVideo.Domain/Effects/EffectCatalog.cs` define as 25 constantes de tipo (`color.adjust`, `fx.blur`, `key.chroma`, `audio.eq`, `ai.background` etc.), agrupadas em `EffectCategory` (`Color`, `Stylize`, `Key`, `Audio`, `Ai`). Cada `EffectDefinition` lista `EffectParameter`s (tipo, faixa, padrão e unidade). A interface gera os painéis a partir desse catálogo.

O tipo do efeito é gravado no `.med`. **Nunca renomeie um tipo existente.**

#### Keyframes de parâmetros de efeito

- **Modelo:** `EffectInstance.Keyframes` (`ImmutableDictionary<string, ImmutableList<Keyframe>>`, vazio por padrão): chave = nome do parâmetro, valor = keyframes ordenados por tempo. Reaproveita `Keyframe`/`Easing` e o interpolador de `ClipAnimation` (`Evaluate`, `Upsert`); a lógica própria de efeitos está em `Domain/Effects/EffectAnimation.cs`. Os valores fixos (`Parameters`) não mudam: efeito sem animação e arquivos antigos ficam iguais. Com keyframes, `Parameters[chave]` guarda o valor fixo de antes (volta a valer ao remover a animação).
- **Tempo:** `Keyframe.Offset` é um `MediaTime` (flicks) **relativo ao início do clipe**, como em `Clip.Keyframes`: mover o clipe leva a animação junto. Antes do primeiro e depois do último keyframe vale o valor do keyframe mais próximo.
- **O que anima:** `EffectParameter.Animatable` (padrão: `Kind == Slider`; a semente `seed` dos efeitos `vfx.*` é `false`). Escolhas, cores, curvas, rodas de cor e efeitos de áudio ficam de fora (`EffectAnimation.IsAnimatable`; o áudio é montado por clipe, não por quadro). Efeitos de IA com sliders animam normalmente, porque recebem o efeito já avaliado.
- **Avaliação:** `TimelineEvaluator` chama `EffectCatalog.ActiveEffects(clip, offset)`, que resolve cada efeito no instante (`EffectAnimation.ResolveAt`: os valores interpolados entram em `Parameters` e `Keyframes` vai vazio) e só depois testa `IsNeutral`. Como preview, exportação, miniaturas e o `IAiFrameProcessor` consomem o `VisualLayer.Effects` já resolvido, todos dão o mesmo quadro; nada em `EffectProcessor` precisou mudar. O cache de quadros do `PreviewEngine` é por número do quadro, então já inclui o tempo; os caches de IA são por mídia e instante de origem, não por parâmetros.
- **Dividir:** a metade esquerda mantém os keyframes (os offsets não mudam); a direita usa `EffectAnimation.ShiftStart` (mesma regra de `TimelineOps.ShiftKeyframes` do clipe): offsets recuam pelo tamanho cortado e, se algum keyframe ficaria antes do início, entra um keyframe em 0 com o valor do instante do corte. **Aparar o início** usa a mesma regra (estender o início atrasa os keyframes); **aparar o fim** não mexe. **Velocidade:** `SetClipSpeedCommand` não reescala keyframes (igual à animação do clipe): os offsets são tempo de timeline. Efeitos animados impedem "Juntar os cortes" (`CanJoin` compara os efeitos).
- **Comandos** (`Domain/Editing/EffectAnimationCommands.cs`, todos sobre `UpdateClipCommand`): `SetEffectKeyframeCommand` (cria/atualiza no offset; `OnlyIfAnimated` altera o valor fixo se o parâmetro ainda não tem animação; `MergeKey` por clipe, efeito, parâmetro e offset, então arrastar um slider vira uma entrada no histórico), `RemoveEffectKeyframeCommand` (o último removido deixa o valor como valor fixo) e `ClearEffectAnimationCommand` (o valor do instante vira o valor fixo).
- **Interface:** `SliderParameterViewModel` (`InspectorItems.cs`) tem `CanAnimate`, `IsAnimated`, `HasKeyHere` e os comandos `ToggleKey`, `PreviousKey`, `NextKey`, `ClearKeys`, que chamam `IClipEditor.SetEffectKeyframe/RemoveEffectKeyframe/ClearEffectAnimation/GoToEffectKeyframe` (implementados em `ClipInspectorViewModel`; os demais editores usam o padrão vazio). O inspetor relê efeitos animados a cada mudança do cursor. `TimelineControl` desenha os keyframes dos efeitos junto com os do clipe.
- **Limitações:** só efeitos visuais; a curva do keyframe de efeito não tem editor próprio (padrão `EaseInOut`, ou a do keyframe anterior); a navegação anterior/seguinte é por parâmetro.

### Validação

`ProjectValidator.Validate` (`Domain/Model/ProjectValidator.cs`) confere a consistência do projeto. Ela é chamada ao abrir e ao salvar (ver [Formato de projeto .med](#formato-de-projeto-med)).

---

## Formato de projeto .med

Implementação: `src/MeuEditorDeVideo.ProjectEngine`.

### Contêiner

O `.med` é um arquivo **ZIP** comum. Os arquivos internos são:

```text
projeto.med
├── manifest.json        metadados e lista de arquivos com tamanho e SHA-256
├── project.json         o modelo Project serializado (camelCase)
└── media/               só em projetos empacotados (StorageMode = Packaged)
    ├── videos/          {assetId:N}.{ext}
    ├── audios/
    ├── images/          imagens, GIFs animados
    └── graphics/        demais
```

Diferente do previsto na especificação (seção 9.1), o contêiner **não** tem `thumbnails/`, `proxies/`, `subtitles/`, `effects/`, `transitions/`, `lut/` nem `preview/`. Miniaturas e proxies ficam no cache local. Legendas, efeitos e transições ficam dentro de `project.json`.

### manifest.json

Classe `MedManifest` (`src/MeuEditorDeVideo.ProjectEngine/Format/MedManifest.cs`):

| Campo | Conteúdo |
|---|---|
| `format` | sempre `"MED"` (outro valor é recusado) |
| `formatVersion` | versão do formato, ex.: `"1.4"` |
| `projectId`, `name`, `createdAt`, `modifiedAt` | identificação |
| `storageMode` | `Linked` ou `Packaged` |
| `appVersion` | versão do aplicativo que gravou |
| `files` | `{ path, size, sha256 }` de cada entrada (inclusive `project.json`) |

### project.json

Serializado por `MedJson.Options` (`Format/MedJson.cs`):

- nomes em camelCase; enums como texto; campos nulos omitidos;
- `MediaTime` como inteiro (ticks de flick);
- `FrameRate` como `{ "numerator": n, "denominator": d }`;
- `Rational` (velocidade) como texto `"n/d"`.

### Compressão

- Mídias empacotadas são gravadas **sem compressão** (`CompressionLevel.NoCompression`), porque vídeo e áudio já são comprimidos e a leitura fica mais rápida.
- `project.json` e `manifest.json` usam `CompressionLevel.Optimal`.

### Abertura (`MedProjectStore.LoadAsync`)

1. Lê o manifesto e confere `format == "MED"`.
2. Interpreta `formatVersion`. Se a **versão maior** for superior à suportada (`MedMigrator.Current.Major`), recusa com `MED-1003`.
3. Confere integridade: para cada entrada do manifesto, o tamanho precisa bater. Entradas que não são mídia também precisam ter o SHA-256 igual (`MED-1004` caso contrário). Hashes de mídia são conferidos quando a mídia é extraída (ver [Linked e packaged](#linked-e-packaged)).
4. Lê `project.json` como JSON bruto e aplica as migrações (`MedMigrator.Migrate`) **antes** de desserializar para `Project`.
5. Valida o projeto com `ProjectValidator`.
6. Se o `projectId` do manifesto não bater com o do projeto, adiciona um aviso (não é erro).

Erros de formato viram `MED-1002` (não é projeto ou está danificado). Erros de permissão e de arquivo em uso viram `MED-1xxx` específicos.

### Versionamento e migrações

- Versão atual gravada: `MedMigrator.Current = 1.9` (`Format/MedMigrations.cs`). A 1.6 acrescenta `EffectInstance.Keyframes` (campo opcional; `Migration1_5To1_6` não altera o JSON); um arquivo 1.6 aberto numa versão anterior perde só a animação dos efeitos. A 1.7 acrescenta `Clip.SpeedRampSmooth` (Time Warp suave; ausente = curva linear; `Migration1_6To1_7`). Fixtures: `v1.4.med`, `v1.5.med`, `v1.6.med`, `v1.7.med`, `v1.8.med` e `v1.9.med`. A 1.8 acrescenta `Clip.FaceTrack` e `Clip.FaceLink` (âncora ao rosto; `Migration1_7To1_8`). A 1.9 acrescenta `Clip.SpeedRampSlice` (pedaço de uma curva de velocidade maior, guardado ao dividir ou aparar um clipe com Time Warp; ausente = a curva cobre o clipe inteiro; `Migration1_8To1_9`).
- Migrações são `IMedMigration` (`From`, `To`, `Migrate(JsonObject)`), registradas em `MedMigrator.Default`. As existentes são `Migration1_0To1_1`, `Migration1_1To1_2` e `Migration1_2To1_3` (cor de identificação do clipe, `Clip.LabelColor`) e `Migration1_3To1_4` (reproduzir ao contrário `Clip.Reverse`, curva de velocidade `Clip.SpeedRamp`, `Clip.MotionBlur`, `Clip.OpticalFlow`, máscara de cor `Mask.EffectsOnly`, etiquetas `MediaAsset.Tags`, clipe desativado `Clip.Enabled` (padrão `true`), camada de ajuste `Clip.IsAdjustment` e clipe composto `Clip.NestedSequenceId`, que aponta para outra `Sequence` de `Project.Sequences`; todos com padrão neutro). Hoje nenhuma altera estrutura: campos novos têm valor neutro (volume 1, panorâmica 0, cor nula = automática etc.).
- Regras de compatibilidade:
  - **Major maior que o suportado**: recusado (`MED-1003`).
  - **Minor maior que o suportado**: aberto, com aviso de que campos desconhecidos podem se perder ao salvar.
  - **Versão menor**: aplica a cadeia de migrações até `Current`. Se não houver migração registrada para uma versão intermediária, lança `InvalidOperationException`.
- Ao **salvar sobre o mesmo arquivo** um projeto que foi migrado, `ProjectService.SaveToAsync` cria antes uma cópia de segurança do original (`CreateBackupAsync`).

### Gravação atômica (`MedProjectStore.SaveAsync`)

1. `ProjectValidator.Validate`.
2. Cria um temporário na mesma pasta: `.{nome}.{guid}.tmp`.
3. Grava o ZIP no temporário (mídias primeiro, se empacotado; depois `project.json` e `manifest.json`) e faz `Flush(flushToDisk: true)`.
4. **Reabre o temporário** e confere manifesto e integridade (`VerifyWrittenAsync`).
5. Substitui o arquivo final com `File.Replace` (ou `File.Move`, se ele não existir).
6. No `finally`, apaga o temporário se ele ainda existir.

Erros são traduzidos (`MapSaveError`): disco cheio (HResult `0x70`/`0x27`) vira `MED-1005`; arquivo em uso (`0x20`/`0x21`) vira `MED-1xxx` de arquivo em uso; falta de permissão e outros erros têm códigos próprios.

`ProjectService.SaveToAsync` atualiza os caminhos relativos antes de gravar (`PreparePaths`).

### Cópias de segurança

- Pasta: `%LOCALAPPDATA%\MeuEditorDeVideo\backups\{projectId:N}\`.
- Nome: `{nome}_{yyyyMMdd-HHmmss-fff}.med`.
- Mantém no máximo **10** cópias por projeto (as mais antigas são apagadas).
- Criação manual: `IProjectService.CreateBackupAsync` (ação do editor, via `ProjectWorkflow.CreateBackupAsync`).
- Criação automática: ao salvar sobre um projeto migrado (ver acima).

### Salvamento automático e recuperação

Implementação: `ProjectEngine/AutosaveStore.cs` e `Application/Projects/AutosaveScheduler.cs`.

- Para cada projeto aberto, a pasta `%LOCALAPPDATA%\MeuEditorDeVideo\autosave\{projectId:N}\` contém:
  - `autosave.med`: gravado com `PreservePaths = true` e sem mídias (`IncludeMedia = false`);
  - `session.json`: id, nome, caminho original, PID do processo dono, horário de início do processo e horário do último autosave.
- `AutosaveScheduler` roda um loop com `PeriodicTimer` de 15 s. Quando o intervalo configurado passou (`AutosaveIntervalMinutes`, limitado a 1–60, padrão 5) e a sessão tem alterações, grava o **snapshot publicado** (imutável, seguro fora da UI). Se nada mudou desde o último snapshot, não grava. Falhas são registradas e tentadas no ciclo seguinte.
- `AutosaveEnabled` desliga o loop (padrão: ligado).
- Ao **salvar** o projeto, a sessão de autosave é reiniciada (a pasta antiga é apagada).
- Ao **fechar normalmente** (`CloseAsync` / `EndSession`), a pasta é apagada.
- **Recuperação**: `FindRecoverable` procura pastas cujo processo dono não existe mais. A checagem compara PID e horário de início (tolerância de 2 s), para evitar falsos positivos por reuso de PID. Na inicialização, `App.OfferRecoveryAsync` pergunta se o projeto deve ser recuperado e `OpenRecoveredAsync` carrega o `autosave.med`, resolvendo as mídias pelo caminho original do projeto.
- Sessões sem autosave válido são removidas.

### Linked e packaged

- **Linked** (vinculado, padrão): o `.med` guarda referências às mídias externas. `MediaAsset.OriginalPath` é o caminho absoluto no momento da importação ou da última localização; `RelativePath` é o caminho relativo à pasta do `.med`. Assim, mover o projeto junto com as mídias preserva as referências.
- **Packaged** (independente): `PackageMediaAsync` muda `StorageMode` para `Packaged`, exige que todas as mídias estejam disponíveis e copia cada uma para `media/{pasta}/{assetId:N}{ext}`. Sequências de imagens não podem ser empacotadas (`MedErrors.SequencePackagingUnsupported`).
- **Resolução** (`MediaLocator.ResolveAsync`), na ordem:
  1. mídia empacotada: usa o cache extraído se estiver válido; senão extrai do `.med` para `%LOCALAPPDATA%\MeuEditorDeVideo\cache\projects\{projectId:N}\media\`, conferindo SHA-256 e tamanho. A extração usa só `Path.GetFileName`, sem caminhos vindos do ZIP;
  2. caminho absoluto (`OriginalPath`);
  3. caminho relativo ao `.med`.
  Cada mídia recebe `MediaStatus`: `Available`, `Changed` (tamanho ou data diferentes do registrado) ou `Missing`.
- **Relocalização**: `RelinkAsync` (uma mídia) e `RelinkFromFolderAsync` (busca recursiva por nome e tamanho na pasta escolhida; a impressão digital confirma o candidato quando existe).
- **Impressão digital** (`ComputeFingerprintAsync`): SHA-256 do tamanho do arquivo mais os primeiros 1 MB e os últimos 1 MB (quando o arquivo tem mais de 2 MB). Calculada na importação.

---

## Engines e projetos

Cada subseção lista responsabilidades, tipos principais e decisões de projeto. Caminhos são relativos à raiz do repositório.

### Core

Contratos usados por todos os outros projetos, em `src/MeuEditorDeVideo.Core/`: `Abstractions/` (`IAppPaths`, `ISettingsService` com `AppSettings`, `IHardwareInfoService`, `ICacheMaintenance`), `AI/` (`ModelCapability`, `IModelRegistry`, serviços de IA, `IModelDownloader`), `Media/` (`IMediaProbe`, `IThumbnailProvider`, `IVideoFrameSource`, `IAudioSampleSource`, `IProxyService`), `Export/` (`ExportSettings`, `ExportTemplate`, `IRenderEngine`), `Projects/` (`IProjectStore`, `IMediaLocator`, `IAutosaveStore`) e `Errors/` (`MedError`, `MedErrors`).

Decisão: `AudioFormat` fixa **48 kHz, estéreo, float** em todo o pipeline de áudio.

### Domain

Ver [Domínio e modelo de edição](#domínio-e-modelo-de-edição).

### Application

Arquivos: `src/MeuEditorDeVideo.Application/`.

- `Projects/ProjectService.cs`: casos de uso do projeto (criar, abrir, abrir recuperado, salvar, salvar como, empacotar, cópia de segurança, relocalizar, fechar). Mantém `ProjectSession` (`Projects/ProjectSession.cs`: projeto atual, `EditHistory`, mídias resolvidas, caminho do arquivo). Mantém também a lista de projetos recentes (até 10) em `AppSettings.RecentProjects`.
- `Projects/AutosaveScheduler.cs`: ver [Salvamento automático e recuperação](#salvamento-automático-e-recuperação).
- `Media/MediaImportService.cs`: importação de arquivos e pastas (incluindo sequências numeradas). Itens inválidos vão para `MediaImportResult.Failed` sem interromper a importação. Duplicatas são puladas (`SkippedDuplicates`). Tudo entra em **uma** ação de desfazer.
- `Export/RenderQueueService.cs`: fila de renderização. Ver [Renderização e fila](#renderização-e-fila).
- `Performance/PerformanceAdvisor.cs`: classifica o computador (`Basic`, `Standard` e `High`, equivalentes a Básico, Intermediário e Alto em DESEMPENHO.md) pelos requisitos do §12 e recomenda qualidade de pré-visualização, memória e proxies. Ver [DESEMPENHO.md](DESEMPENHO.md).

### Infrastructure

Arquivos: `src/MeuEditorDeVideo.Infrastructure/`.

- `Paths/AppPaths.cs`: resolve as pastas (ver [Dados do usuário e pastas](#dados-do-usuário-e-pastas)). Há um construtor com raízes isoladas para testes.
- `Settings/JsonSettingsService.cs`: lê e grava `settings.json` com gravação atômica. Usa `File.Replace` com cópia `settings.json.bak`. Carrega na construção e publica `Changed` após cada gravação.
- `Export/JsonExportTemplateStore.cs`: modelos de exportação. Os embutidos vêm de `templates\export\` (ao lado do executável, somente leitura). Os do usuário ficam em `%APPDATA%`. Um modelo do usuário com o mesmo `Id` de um embutido substitui o embutido.
- `Cache/CacheMaintenance.cs`: mede e limpa o cache. Só mexe nas áreas `media` e `mattes`, ignora pontos de reanálise (junções e links simbólicos) e não remove entradas usadas nos últimos 2 minutos. Trim remove primeiro as entradas usadas há mais tempo.
- `Hardware/HardwareDetector.cs`: CPU pelo registro (`HARDWARE\DESCRIPTION\System\CentralProcessor\0`), memória por `GlobalMemoryStatusEx`, GPUs e memória de vídeo pelo registro da classe de display, discos por `DriveInfo`. Nunca lança exceção.
- `Hosting/InfrastructureServiceCollectionExtensions.cs`: Serilog (ver próxima subseção).

**Logs.** Arquivo `logs\meu-editor-{yyyyMMdd}.log`, rotação diária, limite de 20 MB por arquivo e 14 arquivos retidos. Nível `Information` (`Microsoft` em `Warning`). Logs são técnicos: não registram conteúdo audiovisual.

### ProjectEngine

Arquivos: `src/MeuEditorDeVideo.ProjectEngine/`.

- `MedProjectStore.cs`: abertura, gravação atômica, verificação, migrações e cópias de segurança (ver [Formato de projeto .med](#formato-de-projeto-med)).
- `Format/MedManifest.cs`, `Format/MedMigrations.cs`, `Format/MedJson.cs`, `Format/DomainJson.cs`.
- `AutosaveStore.cs`: autosave, sessões e recuperação.
- `MediaLocator.cs`: resolução, extração, relocalização e impressão digital de mídias.

`DomainJson` expõe o mesmo JSON do `.med` para a fila de renderização (guarda a foto do projeto).

### TimelineEngine

Arquivos: `src/MeuEditorDeVideo.TimelineEngine/`.

- `TimelineEvaluator.cs`: dado um instante, devolve as camadas visíveis de uma sequência, com a transformação já interpolada pelos keyframes, o instante da mídia de origem (considerando velocidade, curva de velocidade (`SpeedRamps.Progress`, normalizada para consumir o mesmo trecho de origem) e reprodução ao contrário, calculado por `Clip.SourceTimeAt`, a única fórmula de tempo de origem do projeto) e os efeitos ativos. Também devolve as máscaras de transição (`TransitionMask`) e o texto a desenhar (com progresso de créditos e máquina de escrever). É a única fonte de verdade sobre "o que aparece agora", usada pela pré-visualização e pela exportação.
- **Time Warp e Inverter clipe** (`Domain/Model/SpeedRamp.cs`, `Clip.SourceTimeAt`): a curva de velocidade (`Clip.SpeedRamp`, pontos posição 0…1 → velocidade relativa) pode ser linear ou suave (`Clip.SpeedRampSmooth`, interpolação em S, smoothstep). O tempo de origem é a integral da velocidade, em forma fechada para os dois modos (`SpeedRamps.Progress`); só a fração adimensional 0…1 é `double`, e o resultado é arredondado em ticks uma única vez. **O warp mantém a duração do clipe na timeline e o trecho de origem [SourceIn, SourceOut)**: a curva é normalizada pela média e apenas redistribui a fonte dentro do clipe. Curva constante equivale à velocidade constante. **Dividir e aparar mantêm a curva**: o pedaço guarda a curva inteira do clipe original e onde ele está dentro dela (`Clip.SpeedRampSlice`: `BaseIn`, `BaseSpan`, `BaseDuration`, `Offset`, tudo em `MediaTime`). O mapa de tempo é `BaseIn + arredonda(BaseSpan × Progresso((Offset + t) / BaseDuration))`, a mesma expressão de antes do corte com os mesmos inteiros, então a origem de cada instante é idêntica antes e depois (a normalização pela média continua sendo a da curva inteira; o trecho de origem de um pedaço é `SourceIn…SourceOut`, calculado pela curva, não `Speed × Duration`). `TimelineOps.TrimEndTo/TrimStartTo/RampRetime` recalculam `Offset`, `Duration` e `SourceIn`; estender além das pontas da curva mantém a velocidade da ponta (`SpeedRamps.ProgressUnbounded`) e `TrimClipCommand` limita pela mídia por busca binária. `JoinClipsCommand.CanJoin` junta pedaços contíguos da mesma curva (mesma base, `Offset` da direita = `Offset` da esquerda + duração) e, ao reconstituir a curva inteira, zera o `SpeedRampSlice`. Mover o clipe não muda nada (só `Start`). `SetClipSpeedCommand` reescala `BaseDuration`/`Offset` na mesma proporção da nova duração. `SetSpeedRampCommand` num pedaço trata os pontos como os do próprio clipe (`Clip.LocalSpeedRamp`, o recorte da curva) e mantém o trecho de origem que ele usa; recortar uma curva suave em pontos não é exato (só ao editar). **O áudio acompanha a curva**: `ClipStream` usa `VariableSpeedProducer` (`AudioEngine/Dsp/TimeStretcher.cs`), que lê a origem pelo mesmo mapa de tempo do vídeo (`Clip.SourceTicksAtOffset`, o `SourceTimeAt` sem o arredondamento, com a origem avançando ou recuando no clipe invertido) e reamostra com interpolação cúbica (Catmull-Rom); acima de 1,5× a amostra é a média de várias amostras cúbicas ao longo do passo (antisserrilhado simples). O mapa depende só do quadro de saída, então não há emendas entre blocos, e a pré-visualização e a exportação (mesmo `AudioMixer`) soam iguais. Como na velocidade constante sem preservar o tom, **o tom acompanha a velocidade**: com curva, "Preservar o tom" não se aplica (o esticamento WSOLA só vale para velocidade constante). Pedaços de um clipe dividido soam exatamente como o mesmo trecho do clipe inteiro. O som de compostos com curva, velocidade ou inversão vem do áudio fechado da sequência aninhada (ver `AudioIn`, abaixo). A câmera lenta suavizada/fluxo óptico (`FrameBlending`/`OpticalFlow`) usa a velocidade efetiva no instante (`Clip.EffectiveSpeedAt`), então também vale dentro de trechos lentos do warp e em clipes invertidos. `Clip.Reverse` mapeia o tempo do fim para o começo do trecho; dividir um clipe invertido mantém as duas metades invertidas com fontes contíguas, e `JoinClipsCommand.CanJoin` só junta metades no mesmo sentido (a da esquerda toca a fonte mais nova). O áudio invertido lê o bloco da origem e inverte os quadros (`ClipStream.ReverseFrames`), com o mesmo comprimento. Na interface o Time Warp usa predefinições (Lenta no meio, Acelera no fim, Pulso e as anteriores), a opção de suavizar e o **editor da curva** (`Desktop/Controls/SpeedRampEditor`, na aba Vídeo do clipe): eixo X = tempo do clipe, eixo Y = velocidade de 0,1× a 10× em escala logarítmica (1× no meio, linha tracejada), pontos arrastáveis (o primeiro e o último ficam nas bordas em X), clique duplo no vazio cria um ponto, clique duplo ou Delete num ponto de dentro remove (nunca menos de dois), Tab/Shift+Tab trocam de ponto e as setas movem o selecionado (Shift = passo maior), com leitura numérica do ponto (`SpeedPointReadout`). Toda a lógica (conversões, busca do ponto, mover/inserir/remover/empurrar) é a classe pura `Presentation/Media/SpeedRampEditing`, coberta por `SpeedRampEditingTests`; o controle só desenha e converte eventos (`SpeedRampEditorTests` no DesktopTests). Cada mudança chama `ClipInspectorViewModel.EditSpeedRampCommand` → `SetSpeedRampCommand` com `MergeKey`, então um arraste inteiro é um passo do histórico; sem curva o editor mostra uma reta em 1× e o primeiro arraste cria a curva. Num pedaço de clipe cortado o editor mostra e edita o recorte da curva (`Clip.LocalSpeedRamp`).
- **Decodificação ao contrário** (`MediaEngine/Playback/VideoFrameSource.cs`): ao detectar passos para trás (até 3 s), `Entry.VideoFrame` busca o quadro-chave, decodifica para a frente até o instante pedido e guarda os quadros já convertidos (BGRA no tamanho da visualização) para servi-los em ordem inversa. O bloco tem no máximo 120 quadros e 192 MB por mídia (`ReverseCacheBytes`), é refeito a cada falta e descartado ao voltar a avançar ou mudar de tamanho. Proxies intra-frame continuam sendo a melhor opção para vídeos longos. Uma `Transition` com `FromClipId` vazio (`IsEntrance`) é a transição de entrada de um clipe sem vizinho antes dele (imagem, figurinha ou texto isolado): a janela começa no início do clipe, e não no corte, e não há camada de saída. Imagens em tamanho nativo (textos e formas) recebem margem transparente antes do desfoque e do brilho (`FrameRenderer.PadForEffects`), e o desfoque usa alfa pré-multiplicado.
  - Clipes com `Enabled = false` não geram camada nem áudio.
  - Camada de ajuste: `VisualLayer.IsAdjustment` (sem mídia). Clipe composto: `VisualLayer.NestedSequenceId`, com `SourceTime` no tempo da sequência aninhada.
  - `AudioIn` inclui o som dos clipes compostos. Em velocidade 1× e sem inversão nem curva (caminho rápido), os trechos da sequência aninhada voltam com `TimelineStart`/`TimelineEnd` e `Clip.Start` deslocados e o volume do composto multiplicado. Com velocidade diferente de 1×, curva (Time Warp, suave ou cortada) ou inversão, o composto sai como **um único `AudioSegment` com `Nested`** (`NestedAudio(Project, Sequence)`): `Asset` é um marcador sintético cujo `Id` é o do clipe composto e `Clip` é o próprio composto. Congelar quadro não muda o som (como num clipe de mídia).
  - **Som de composto "fechado" (`AudioEngine/NestedAudioSource.cs`)**: o `AudioMixer` encaminha as leituras do `ClipStream` por um `NestedAudioRouter`; o marcador do composto vai a um `NestedBlockSource`, que mixa a sequência aninhada (`AudioMixer` interno, com clipes, compostos internos, volumes, fades, keyframes, trilhas mudas/solo e velocidade dos internos) em blocos de 1 s alinhados ao quadro 0 da aninhada (`AudioMixer(source, nestedBlockFrames)`), com no máximo 3 blocos na memória por composto (cerca de 1 MB; o trecho inteiro nunca é renderizado de uma vez, então compostos longos não pesam). O `ClipStream` do composto trata isso como uma fonte de áudio comum: velocidade constante (reamostragem ou preservar o tom), curva (`VariableSpeedProducer`, `Clip.SourceTicksAtOffset`), inversão, volume, fades, keyframes e efeitos de áudio do composto, com o mesmo código dos clipes normais; o `SourceIn` do composto é o tempo na aninhada. Pedidos contíguos mantêm o estado do `AudioMixer` interno (sem salto nas emendas); o conteúdo de cada bloco só depende da posição, não do tamanho dos pedidos, então a pré-visualização e a exportação (mesmo caminho) soam iguais. A mixagem interna limita o sinal em ±1 antes do ganho do composto. Num pedido não sequencial (busca, inversão) o `AudioMixer` interno reinicia com pré-rolagem, como qualquer clipe.
  - **Cache e invalidação**: a chave é a identidade (referência) do `Project` e da `Sequence` aninhada, que são registros imutáveis: qualquer edição gera objetos novos, o `AudioMixer` descarta os blocos e reinicia o fluxo do composto (`NestedAudioRouter.Ensure`), então nunca soa conteúdo velho. Como a chave é o projeto inteiro, qualquer edição durante a reprodução refaz o bloco atual. Compostos que deixam de soar são removidos (`Prune`). Limite de 4 níveis de composto dentro de composto (`AudioMixer` interno cresce em profundidade; acima disso fica mudo), o que também evita ciclos (A em B em A); `nested.Id == sequence.Id` é ignorado. Testes: `NestedCompoundAudioTests`.
  - `AssetsInUse(project, sequence)` percorre também as sequências aninhadas (para o `Trim` dos decodificadores e a checagem de mídias da exportação).
- `SnapEngine.cs`: encaixe de clipes e marcadores.

Não tem DI próprio: os motores o instanciam diretamente.

### MediaEngine

Arquivos: `src/MeuEditorDeVideo.MediaEngine/`. É o único projeto que chama o FFmpeg diretamente (FFmpeg.AutoGen). Usa Svg.Skia para SVG.

- `Native/FFmpegRuntime.cs`: carrega as DLLs uma vez por processo. Busca em `MED_FFMPEG_DIR`, depois a pasta `ffmpeg` ao lado do executável e, em desenvolvimento, `deps\ffmpeg\bin` subindo a partir do executável. Marcador: `avcodec-63.dll`.
- `Native/StreamDecoder.cs`, `Native/VideoFrameReader.cs`: decodificação de uma faixa, com D3D11VA quando pedida e suportada. O leitor reaproveita o decodificador quando o próximo instante está até 3 s à frente (leitura sequencial) e faz busca caso contrário. `Native/HardwareProbe.cs` testa se D3D11VA pode ser criado.
- `MediaProbe.cs` (`IMediaProbe`): metadados (duração, dimensões, FPS, codecs, rotação); trata sequências numeradas.
- `ThumbnailProvider.cs`, `WaveformProvider.cs`, `MediaCache.cs`: miniaturas e formas de onda com cache binário em disco, chaveado pela impressão digital da mídia.
- `ProxyService.cs`: proxies de edição (ver [Pré-visualização e renderização](#pré-visualização-e-renderização)).
- `Playback/VideoFrameSource.cs`, `Playback/AudioSampleSource.cs`: fontes de quadros e de amostras para a pré-visualização. Se a GPU recusar um fluxo, o `VideoFrameSource` reabre a mídia por software.
- `Export/EncoderCatalog.cs` (sondagem de codificadores), `Export/VideoEncoder.cs`, `Export/AudioEncoder.cs`, `Export/ExportMuxer.cs`, `Export/SegmentFile.cs` (trechos `.medseg`).
- `MediaWorkers.cs`: limita o trabalho do FFmpeg a `clamp(núcleos / 2, 2, 8)` operações simultâneas.

Decisões: cada leitor é próprio (decodificadores não são compartilhados entre threads). O FFmpeg faz decodificação e codificação, **não** filtros de áudio ou vídeo.

### ImageEngine

Arquivos: `src/MeuEditorDeVideo.ImageEngine/`. Processamento de quadros na CPU. Não usa GPU.

- `Effects/EffectProcessor.cs`: aplica a pilha de efeitos de um clipe por tipo (`switch` sobre `e.Type`). Cobre ajustes de cor, balanço de branco, curvas, roda de cor, LUT, desfoque, nitidez, vinheta, tons de cinza, sépia, inversão, pixelização, ruído, posterização, brilho (glow), chroma key e refino de bordas (`edgeRefine`). Efeitos de IA (`ai.*`) não passam por aqui: são executados por `IAiFrameProcessor`.
- `Effects/VideoFx.cs`: efeitos de vídeo animados da biblioteca (`vfx.*`, definidos em `Domain/Effects/VideoEffects.cs`): tremido, falha digital, cintilação, borda, luz, partículas, retrô, grunge, lupa e zoom, distorção, tela dividida, visor, destaque, temporizador, abertura e encerramento. Cada tipo tem o parâmetro `style` (índice das opções). Tudo é desenhado em código, sem texturas; a animação usa `EffectContext.ClipTime` e `ClipDuration` (instante e duração do clipe, preenchidos pelo `FrameRenderer`), então prévia e exportação dão o mesmo quadro. As predefinições por categoria da seção Efeitos da biblioteca ficam em `Presentation/ViewModels/Inspector/VideoEffectPresets.cs` (chave `vfx:<id>`); as miniaturas (`Presentation/Media/EffectPreviews.cs`) são imagens reais embutidas (ver "Miniaturas das galerias"), no instante `PreviewTime` da predefinição; sem a imagem, valem uma cena sintética de praia com uma pessoa.
- Filtros (seção Filtros da biblioteca): `Presentation/ViewModels/Inspector/FilterPresets.cs`, chave `flt:<categoria>.<id>`, 10 categorias. Cada filtro é só uma pilha de efeitos do catálogo (ajustes de cor, curvas, rodas, P&B, sépia, brilho suave, granulado, vinheta), montada pelo construtor `Look`; nada novo no `.med`. As miniaturas são as embutidas de vídeo real; o fallback é uma cena sintética própria (`EffectPreviews.CreateFilterSample`: farol, veleiro, palmeira e guarda-sol).
- `Effects/CubeLut.cs` (LUT), `Effects/ToneCurve.cs` (curvas de tons), `Effects/EdgeRefiner.cs` (refino de bordas: contração, suavização e descontaminação de cor).
- `Composition/MotionAnalyzer.cs`: rastreamento de uma região com OpenCvSharp (CSRT ou correspondência de modelo) e estabilização (fluxo óptico).
- `Composition/MaskRenderer.cs`, `Composition/ShapeRasterizer.cs`: máscaras e formas vetoriais.
- `Text/TextRasterizer.cs` e `Text/TextLayout.cs`: rasterização de texto com SkiaSharp e HarfBuzz, em qualquer thread e nos dois sistemas. `TextLayout` faz a quebra por palavra (e por caractere quando a palavra não cabe), a substituição de fonte por caractere (emoji, outros alfabetos) e o itálico sintético; `TextRasterizer` desenha caixa, barra de destaque, contorno, preenchimento (com negrito sintético) e sombra. `Text/FontCatalog.cs` lista as fontes do sistema (gerenciador de fontes do Skia) e as da pasta do usuário. `Composition/ShapeRasterizer.cs` desenha as formas com `SKPathBuilder`. `RasterReferenceTests` compara o resultado com imagens geradas pela antiga implementação WPF (`tests/MeuEditorDeVideo.UnitTests/Text/Referencias`).
- `Text/FontCatalog.cs`: fontes do sistema e fontes do usuário (`%APPDATA%\MeuEditorDeVideo\fonts`, definidas pela `App`).

### AudioEngine

Arquivos: `src/MeuEditorDeVideo.AudioEngine/`.

- `AudioMixer.cs`: mixagem das trilhas de uma sequência (volume, panorâmica, mudo, solo). Gera também os níveis por trilha para os medidores.
- `Dsp/AudioProcessors.cs`, `Dsp/Biquad.cs`, `Dsp/Fft.cs`, `Dsp/TimeStretcher.cs`: equalizador, compressor, eco, reverb, telefone, distorção, redução de ruído e preservação de tom na velocidade variável.
- `Dsp/AudioAnalysis.cs`: medidor de loudness integrado conforme ITU-R BS.1770-4 / EBU R128 (ponderação K, blocos de 400 ms com 75% de sobreposição, comportas de −70 LUFS e −10 LU) e pico em dBFS. É implementação própria.
- `AudioAnalysisService.cs` (`IAudioAnalysisService`): loudness, silêncios, batidas (`Dsp/BeatDetector`, fluxo espectral) e sincronização entre clipes. `AddAudioEngine` fica neste arquivo e também registra `ISpeechSynthesisService`, escolhido por sistema (ver `Speech/` abaixo).
- `Speech/` (texto para fala, local e sem rede; sempre um WAV 48 kHz 16 bits mono): `WindowsSpeechSynthesisService` usa SAPI 5 (COM por ligação tardia numa thread STA). `MacSpeechSynthesisService` usa `/usr/bin/say` e `LinuxSpeechSynthesisService` usa `espeak-ng` (pacote Debian/Ubuntu); ambos herdam `ExternalSpeechService`, que chama o programa sem shell (`ArgumentList`), passa o texto por arquivo temporário (`-f`), lista as vozes com tempo limite de 10 s, mata o processo ao cancelar e grava o WAV em arquivo temporário antes de movê-lo. As vozes aparecem como "Nome (idioma)", as do idioma da interface primeiro; sem voz informada usa-se a primeira do idioma da interface, ou a padrão do programa. Sem o programa, `IsAvailable` é falso e `ISpeechSynthesisService.UnavailableReason` traz a mensagem (Linux: instalar o `espeak-ng`). `SpeechParsing` (lista de vozes de `say -v '?'` e `espeak-ng --voices`, velocidade −10..10 → palavras por minuto) e `WavAudio`/`AudioResampler` (leitura/gravação de WAV PCM16, mistura em mono e reamostragem sinc com janela de Blackman, usada porque o `espeak-ng` gera 22,05 kHz e o `AudioEngine` não pode depender do `MediaEngine`) são funções puras cobertas por `SpeechSynthesisParsingTests`.
- `Dsp/AudioProcessors.cs`: inclui `VoiceChangerProcessor` (`audio.voice`: tom por duas leituras cruzadas de linha de atraso e timbre de robô).
- `AudioOutput.cs`: `WasapiAudioOutput` usa NAudio `WasapiOut` em modo compartilhado, com latência de 60 ms e sincronização por evento. Informa quantas amostras já tocaram, e esse valor é o **relógio mestre** da reprodução. Sem dispositivo de áudio, a saída informa que é simulada (`IAudioOutput.HasDevice`) e o relógio é simulado.
- `SdlAudioOutput.cs` (SDL3, pacote `ppy.SDL3-CS`): saída multiplataforma com um `SDL_AudioStream` float 48 kHz estéreo, alimentado por callback a partir do `AudioRingBuffer`. A posição tocada é `PlayedPositionClock`: quadros enviados − quadros ainda na fila (`SDL_GetAudioStreamQueued`) − latência do buffer do dispositivo; é monotônica, congela em `Stop` e volta a zero em `Start`. `WasapiAudioOutput.cs` só compila com `MedPlataforma=windows` (constante `MED_WASAPI`). `AudioOutputFactory`: Windows usa WASAPI (SDL com `MED_AUDIO_BACKEND=sdl`); Linux usa SDL3; qualquer falha cai em `SilentAudioOutput`.
- `AudioRingBuffer.cs`: buffer circular entre a produção (mixagem) e a saída.

### RenderingEngine

Arquivos: `src/MeuEditorDeVideo.RenderingEngine/`. Fluxo completo em [Pré-visualização e renderização](#pré-visualização-e-renderização).

- `FrameRenderer.cs`: monta um quadro. Compartilhado por pré-visualização e exportação, para que o exportado seja o que aparece na tela.
  - Camada de ajuste: compõe as camadas já montadas, aplica os efeitos (máscaras limitam a área, a opacidade mistura com o original) e troca a lista por esse quadro.
  - Clipe composto: renderiza a sequência aninhada recursivamente (fundo transparente, no máximo 4 níveis) e trata o resultado como uma camada de imagem com alfa.
- `CpuCompositor.cs` (`ICompositor`), `TransitionMasks.cs` (máscaras de transição).
- `PreviewEngine.cs`: pré-visualização em tempo real (threads próprias, cache de quadros, reprodução).
- `RenderEngine.cs` (`IRenderEngine`): exportação em trechos, retomável.

### AIEngine

Arquivos: `src/MeuEditorDeVideo.AIEngine/`. Detalhes em [Inteligência artificial](#inteligência-artificial).

- `Models/`: `ModelRegistry.cs` (modelos instalados e incluídos), `ModelCatalog.cs` (catálogo oficial), `CatalogModelInstaller.cs` (instalação pelo catálogo), `ModelPackageBuilder.cs` e `ModelManifestJson.cs` (pacotes `.medmodel`).
- `Runtime/`: `OnnxSessionFactory.cs` (sessões ONNX; provedor de GPU por sistema em `Core/AI/AiPlatform.cs`: DirectML no Windows, só CPU no Linux; CPU como retorno), `ModelSessionHolder.cs` (reabre a sessão quando modelo ou dispositivo mudam).
- `Vision/`: `SegmentationService.cs` e `ModnetSegmenter.cs`, `MatteCache.cs`, `BackgroundCompositor.cs`, `SceneDetectionService.cs`, `ImageEnhancementService.cs`.
- `Speech/`: `WhisperTranscriber.cs` (Whisper.net), `SileroVad.cs`, `GtcrnEnhancer.cs`, `VoiceActivityService.cs`, `VoiceEnhancementService.cs`.
- `Assistant/`: `GenAiAnswerGenerator.cs` (`IHelpAnswerGenerator`): modelo de linguagem do assistente virtual pelo ONNX Runtime GenAI. Ver [Assistente virtual](#assistente-virtual).

### ModelDownloads

Arquivos: `src/MeuEditorDeVideo.ModelDownloads/`. É um dos **dois** assemblies do produto com rede (o outro é o `CloudAIEngine`, [IA na nuvem](#ia-na-nuvem-central-de-ia)). Ver [Privacidade e segurança](#privacidade-e-segurança).

- `HttpModelDownloader.cs` (`IModelDownloader`): download com HTTPS, retomada de `.part` com `Range`, verificação de tamanho e SHA-256 antes de entregar o arquivo, e `User-Agent` genérico (`MeuEditorDeVideo/1.0`).
- `HttpUpdateChecker.cs` (`IUpdateChecker`, Core/Updates): GET em `https://meueditordevideos.aplicativoia.online/version?language=<código>&os=<sistema>` (`UpdateEndpoints.UrlFor`: idioma de, es, fr-FR, en, pt-BR, pt; `os` = `windows` ou `linux`, vindo de `OperatingSystem.Is*`, para o servidor responder com o link de download do sistema), só HTTPS, sem redirecionamentos nem cookies, resposta até 64 KB. Lê `version`, `languages`, `operatingSystem`, `author`, `microsoftStoreLink` e `installLink`; falhas viram `IOException`. No App, `Services/UpdateCheckService` compara `version` com `AppInfo.Version` (qualquer texto diferente, maior ou menor, conta como versão nova; `UpdateEndpoints.IsDifferentVersion`), mostra `Views/Dialogs/UpdateWindow` e, ao fechar, grava `LastUpdateCheck` (registro `LastCheck`). Roda por Ajuda › Verificar atualizações e, ao abrir, quando `CheckForNewVersions` está ligado e passaram mais de 30 dias de `LastCheck` (`UpdateEndpoints.IsDue`). Links só viram clicáveis se forem http/https. A janela mostra o link da Microsoft Store só no Windows (`UpdateEndpoints.ShowsMicrosoftStoreLink`); no Linux fica só o link do site.
- `ModelDownloadsServiceCollectionExtensions.cs`: registro. A assinatura não expõe tipos de rede, para que `App` não passe a depender de `System.Net.Http`.

### Desktop

Arquivos: `src/MeuEditorDeVideo.Desktop/` (`net10.0`, Avalonia 12, assembly e executável `MeuEditorDeVideo`). Testes em `tests/MeuEditorDeVideo.DesktopTests` (Avalonia.Headless: janelas desenhadas sem tela e capturadas em PNG).

- `App.axaml.cs`: composição, ciclo de vida, exceções globais. `Program.cs`: ponto de entrada.
- `Themes/`: `Palette.axaml` (pincéis `Med.*` por `ThemeVariant`) e `Styles.axaml` (classes `med-panel`, `med-section-title`, `med-muted`, `med-accent`, `med-toolbar`, `med-icon`).
- Ícones: fonte `Med Icons` (`resources/fonts/MedIcons.ttf`, gerada por `scripts/build-icon-font.py` a partir da Fluent UI System Icons, MIT), com os mesmos pontos de código da Segoe Fluent Icons. Um ícone novo exige uma entrada em `resources/fonts/icones.json` e gerar a fonte de novo; `BaseTests` falha se algum ícone citado no código do Desktop ou do Presentation não tiver glifo.
- `Services/`: `ThemeService.cs`, `DialogService.cs` (implementação de `IDialogService`), `DialogHost.cs` e `ModalLoop.cs` (diálogos modais síncronos, como a interface pede), `AvaloniaUiDispatcher.cs` (`IUiDispatcher`), `IGlobalHotkey.cs` e `SharpHookGlobalHotkey.cs` (F10 da gravação; no Wayland vale só com a janela em foco), `Help/MarkdownControls.cs` (manual com sumário e busca).
- `Controls/`: controles desenhados (`TimelineControl`, `CropCanvas`, `CompositionOverlay`, `TransformOverlay`, `ClipWaveform`, `CurveEditor`, `ColorWheel`, `MonitorRuler`, `LevelMeter`); `FrameImage.cs` copia o `DisplayFrame` da prévia para um `WriteableBitmap`; `KeyMapping.cs` converte as teclas do Avalonia em `MedKey`/`MedModifiers`.
- `Converters/`: `BgraBitmaps.cs` (miniaturas `BgraImage`), `TranslateConverter.cs` e outros.
- `Localization/LocalizationHook.cs`: traduz a árvore visual ao carregar (textos, `ToolTip.Tip`, `AutomationProperties.Name`, menus e abas abertos depois).
- `Controls/AjusteDeEscala.cs`: envolve as páginas na `MainWindow`. Abaixo de 1180 × 680 (mais a coluna do assistente, se aberta) reduz o conteúdo inteiro; o `EditorView` desconta a escala no espaço dos botões nativos da janela, na altura da faixa superior e no zoom em pixels. Ao mudar mínimos de coluna, ajustar a largura base (`TelasPequenasTests`).
- `Services/JanelasNaTela.cs`: ajusta à área útil da tela, ao abrir, toda janela do namespace `Views.Dialogs` (encolhe, e reduz o conteúdo abaixo do mínimo). Diálogo novo fica nesse namespace, com os botões fora da rolagem, e entra em `DialogsTests.TelaBaixa.cs`.
- `Views/`: `MainWindow`, `EditorView`, `Panels/`, `Dialogs/` (janelas em `.axaml` ou só em código), `ViewMappings` e os modelos do inspetor.
- `app.manifest`: DPI por monitor (PerMonitorV2) e Windows 10/11 como sistemas suportados. `BuiltInComInteropSupport` fica ligado no `.csproj` porque o NAudio (WASAPI) e a fala SAPI usam COM (`RuntimeConfigTests`).

### Presentation

Arquivos: `src/MeuEditorDeVideo.Presentation/` (`net10.0`).

- `ViewModels/`: `ShellViewModel`, `EditorViewModel`, `Preview/PreviewViewModel.cs` (publica cada quadro como um `DisplayFrame` novo), `Timeline/`, `Inspector/`, `Media/`, `Export/`, `SettingsViewModel`, `ModelCatalogViewModel`, `ModelManagerViewModel`.
- `Services/`: `IDialogService.cs` (cada janela pedida por um view model é um método tipado), `ProjectWorkflow.cs` (fluxos de abrir, salvar, fechar, empacotar, cópia de segurança), `ShortcutService.cs` (`ShortcutCatalog` e `ShortcutService`), `StartupArguments.cs`, `NavigationService.cs`, `SystemShell.cs` (abrir endereços e mostrar arquivos na pasta em cada sistema), `UpdateCheckService.cs`, `Help/` (relatório do sistema, Markdown do manual e `HelpDocuments`).
- `Input/`: `MedKey` e `MedModifiers`, com os mesmos nomes e valores das teclas do WPF usado até a versão 1.1; o texto gravado no `settings.json` ("Ctrl+OemPlus") não muda.
- `Threading/UiThread.cs`: `IUiDispatcher` (agendar na thread da interface, temporizadores, evento por quadro). Sem interface (testes), `Post` roda na hora e os temporizadores não disparam.
- `Media/`: `ArgbColor`, `PointD`, `DisplayFrame` e `ImageFiles` (PNG/JPEG via SkiaSharp).
- `Localization/Translator.cs`.
- `Hosting/`: `EditorComposition.cs` (composição comum) e `EditorStartup.cs` (passos da inicialização e do reinício).

---

## Pré-visualização e renderização

### Quadro da pré-visualização

1. `TimelineEvaluator` calcula, para o instante `t`, as camadas visíveis (mídia ou texto), a transformação de cada uma, os efeitos ativos e as transições.
2. `FrameRenderer` monta cada camada:
   - lê o quadro com `IVideoFrameSource`, usando o **proxy** quando ele existe e `UseProxies` está ligado (`PreviewSnapshot.VideoPaths`), senão o original;
   - em câmera lenta, mistura dois quadros com `BlendWeight` (com `Clip.OpticalFlow`, interpola por fluxo óptico via `IAiFrameProcessor.Interpolate`);
   - aplica as máscaras de recorte; as máscaras com `EffectsOnly` (máscara de cor) não recortam: depois dos efeitos, `MaskedMix` mantém a imagem original fora delas;
   - aplica a pilha de efeitos na ordem: efeitos comuns (`EffectProcessor`) intercalados com efeitos de IA (`IAiFrameProcessor`), na posição em que estão na pilha; o visualizador de áudio (`fx.audioviz`) é desenhado em seguida, com os picos de `IWaveformProvider` da música no instante em que ela toca;
   - desfoque de movimento: `VisualLayer.MotionTrail` (de `TimelineEvaluator.Trail`) repete a camada nas transformações anteriores do obturador, com opacidade 1/k;
   - rasteriza texto com `TextRasterizer` na escala de saída.
3. `CpuCompositor` ajusta cada camada ao quadro (contain), aplica transformação (escala, posição, rotação, espelhamento e, em 2,5D, perspectiva com distância focal da câmera virtual) e opacidade, e mistura por alfa. Camadas sem transformação são copiadas diretamente.
4. `PreviewEngine` guarda os quadros prontos num cache LRU limitado por memória (padrão 256 MB; ajustado pelo hardware, ou pelo valor `PreviewMemoryMegabytes` quando diferente de 0). A tela recebe o quadro e o exibe em `WriteableBitmap`.

**Qualidade.** Completa (1), 1/2 ou 1/4 da resolução do projeto. O modo "Automática" usa o divisor recomendado pelo `PerformanceAdvisor` e reduz mais se o quadro demorar a sair.

### Relógio de áudio e threads

`PreviewEngine` tem duas threads dedicadas:

- **Renderização de vídeo**: atende pedidos de quadro (cursor parado, arraste na régua). Pedidos antigos são descartados.
- **Produção de áudio**: alimenta o `AudioRingBuffer` com a mixagem.

Durante a reprodução, a saída WASAPI informa o instante que já foi ouvido, e esse valor é o relógio mestre. O vídeo segue o áudio. Sem dispositivo de áudio, o relógio é simulado. Quando pausado, o instante é o último pedido.

### Decodificação por hardware e recuos

- A pré-visualização só pede decodificação por GPU quando `UseGpuAcceleration` está ligado (`PreviewViewModel` chama `SetHardwareDecoding`).
- Se o D3D11VA falhar para um fluxo (`FFmpegException` com `UsesHardware`), `VideoFrameSource` reabre a mídia por software sem interromper a reprodução.
- `HardwareProbe.D3D11VideoDecoding()` é testada em segundo plano na inicialização, e o resultado aparece nas configurações e no relatório de sistema.

### Proxies

- Gerados por `ProxyService` / `ProxyGenerator` (`src/MeuEditorDeVideo.MediaEngine/ProxyService.cs`).
- Arquivo: `%LOCALAPPDATA%\MeuEditorDeVideo\cache\media\{chave}\proxy_540p_v1.mp4`.
- Formato: lado menor em **540 px** (sem ampliar), H.264 MP4 sem áudio, 2500 kbps, GOP de meio segundo, CFR com a taxa da mídia. O quadro `i` do proxy corresponde ao instante `i / fps` do original.
- Estados (`ProxyState`): `None`, `Queued`, `Generating`, `Ready`, `Failed`.
- Geração automática ao importar quando `AutoGenerateProxies` está ligado e o vídeo passa de 1080p (`ProxyPolicy.IsRecommended`). Também pode ser pedida manualmente.
- **Só a pré-visualização usa proxy.** A exportação sempre usa o original.
- Codificação do proxy tenta codificadores na ordem de `EncoderCatalog.Candidates(H264, Auto)` e cai para software se o de hardware falhar.

### Exportação (`RenderEngine`)

Fluxo (`src/MeuEditorDeVideo.RenderingEngine/RenderEngine.cs`):

1. `ExportFormats.Validate` confere as configurações contra o projeto.
2. Calcula as partes de saída (`MaxSecondsPerFile` ou tamanho alvo) e confere permissão de escrita e espaço em disco.
3. Escolhe a lista de codificadores (`EncoderCatalog.Candidates`):
   - **Automático**: GPU (NVENC, AMF, Quick Sync) e depois software;
   - **Hardware**: inclui Media Foundation antes do software;
   - **Software**: só software;
   - canal alfa exige software.
4. Renderiza o vídeo em **trechos de 10 s** (`SegmentLength`), gravados como `.medseg` na pasta de trabalho. Um trecho só vale se tiver o rodapé de conclusão.
5. **Retomada**: um arquivo de estado guarda a impressão digital do pedido e o codificador usado. Se o pedido for o mesmo, trechos completos são reaproveitados.
6. **Recuo de codificador**: se um codificador de hardware falhar (`FFmpegException`), os trechos são apagados, o próximo candidato é usado e um aviso é registrado no resultado. O último candidato é software.
7. Multiplexa vídeo com o áudio mixado (`AudioMixer` + `AudioEncoder`, 48 kHz estéreo) em um arquivo `.parcial`.
8. Valida o arquivo com o `IMediaProbe`: a duração precisa estar a até um quadro mais 2048 amostras do esperado. Só então renomeia para o nome final. Em caso de falha, o `.parcial` é apagado.
9. Legendas `.srt`/`.vtt` opcionais são escritas ao lado de cada parte, com tempos relativos ao início da parte.

Codificadores (`EncoderCatalog`): H.264 (NVENC, AMF, QSV, Media Foundation, x264), HEVC (NVENC, AMF, QSV, x265), AV1 (NVENC, AMF, QSV, SVT-AV1, libaom), VP9 (QSV, libvpx), MPEG-2, MJPEG, ProRes (`prores_ks`), FFV1, QuickTime Animation (`qtrle`) e GIF. Um codificador de hardware só é oferecido se **abrir de fato** nesta máquina (`Probe`). A lista é cacheada por processo.

Contêineres (`ExportContainer`): MP4, MOV, MKV, WebM, AVI, MPEG e GIF. Áudio: AAC, Opus, FLAC, MP3, MP2 e PCM.

### Renderização e fila

`RenderQueueService` (`src/MeuEditorDeVideo.Application/Export/RenderQueueService.cs`):

- Um trabalho por vez, em segundo plano.
- Estados (`RenderJobStatus`): `Queued`, `Running`, `Interrupted`, `Completed`, `Failed`, `Canceled`. Trabalhos `Interrupted`, `Failed` ou `Canceled` podem ser retomados (`CanResume`).
- Cada trabalho guarda uma **foto imutável** do projeto (`project.json`) e os caminhos das mídias (`media.json`), em `%LOCALAPPDATA%\MeuEditorDeVideo\render-queue\{jobId:N}\`. Edições posteriores não mudam o trabalho enfileirado.
- A lista fica em `render-queue\queue.json`, regravada a cada mudança.
- Trechos da exportação ficam em `render-queue\{jobId:N}\trechos\`, apagados ao concluir.
- Eventos: `Changed` (lista ou estado) e `ProgressChanged` (progresso por trabalho, com velocidade em quadros por segundo e tempo restante).

---

## Inteligência artificial

Projeto: `src/MeuEditorDeVideo.AIEngine`. Detalhes de uso para o usuário estão em [MODELOS_IA.md](MODELOS_IA.md).

### Capacidades

`ModelCapability` (`src/MeuEditorDeVideo.Core/AI/AiContracts.cs`), cada uma atendendo a um recurso do editor:

| Capacidade | Serviço | Modelo (catálogo) |
|---|---|---|
| `PersonSegmentation` | `SegmentationService` | MODNet (incluído no instalador) |
| `SpeechRecognition` | `WhisperTranscriber` | Whisper large-v3 turbo (GGML q5_0), com Silero VAD |
| `SpeechEnhancement` | `VoiceEnhancementService` | GTCRN |
| `VoiceActivity` | `VoiceActivityService` | Silero VAD |
| `SceneDetection` | `SceneDetectionService` | TransNetV2 (ou diferença de histogramas, sem modelo) |
| `ImageEnhancement` | `ImageEnhancementService` | Swin2SR leve 2× |
| `FaceLandmarks` | `FaceLandmarkService` (`FaceMeshDetector`) | Face Mesh V2 (MediaPipe) |
| `HelpAssistant` | `GenAiAnswerGenerator` | Phi-4-mini-instruct ONNX int4 (DirectML), vários arquivos |
| `InteractiveSegmentation` | `SmartMaskService` (`Sam2Segmenter`, `MaskContour`) | SAM 2.1 Hiera-Tiny (exportação ONNX com módulos de vídeo, 5 arquivos, revisão fixada) |

**Pincel inteligente (Composição › Máscaras).** `ISmartMaskSession` (Core) guarda o quadro já preparado pelo codificador do SAM 2 (`vision_encoder`, ~1 s na CPU, ~0,1 s na placa de vídeo); cada pincelada só roda o decodificador (`mask_decoder`, ~30 ms) com pontos positivos e negativos normalizados (0…1). `MaskContour.FromLogits` pega o maior contorno externo da máscara de 1024 × 1024 e o reduz a no máximo 120 pontos (`approxPolyDP`), que `AcceptSmartBrush` grava como máscara livre comum (`MaskKind.Path`): nenhum campo novo no `.med`. O estado fica em `CompositionInspectorViewModel.SmartBrush.cs` (pontos, sessão, contorno candidato, instalação do modelo na própria aba) e a camada `CompositionOverlay` recebe as pinceladas no monitor (clique inclui; Alt+clique ou botão direito exclui; Enter aceita; Esc cancela; Backspace desfaz). Mover o cursor ou trocar a seleção cancela o pincel, porque o quadro preparado deixa de valer. Os grafos de memória (`memory_attention`, `memory_encoder`, `pointer_tpos`) já são instalados junto, para a etapa de acompanhamento em vídeo. O SAM 2 vem de uma exportação da comunidade (`square-zero-labs/sam2.1-tiny-video-onnx`, Apache-2.0): a revisão e o SHA-256 de cada arquivo estão fixados em `modelos.json`, e `SmartMaskTests` valida o modelo real quando ele está disponível (`MED_MODELS_DIR`).
**Acompanhamento do objeto (Composição › Máscaras).** `ISmartMaskTracker.TrackAsync` (Core) é implementado por `Sam2VideoTracker` (AIEngine): semeia a memória do SAM 2 com o contorno da máscara no quadro do cursor e, a cada quadro, roda codificador, atenção de memória, decodificador e codificador de memória; quadros com `ObjectScore <= 0` não atualizam a memória. O `CompositionInspectorViewModel.SmartTrackAsync` reamostra cada contorno para `MaskMorph.TrackedPoints` (96) pontos, alinha ao anterior, suaviza e grava `MaskShapeKey`s lineares (mesma contagem de pontos, como exige `CompositionMath.ShapeAt`); quadros perdidos mantêm a última forma. `SceneCutDetector` (histograma de luminância + grade 16×16) compara cada quadro com o anterior e o `Sam2VideoTracker` para no corte; a lista devolvida fica mais curta e o ViewModel avisa o quadro do corte. A estimativa de tempo usa os segundos por quadro do último acompanhamento ou, sem medida, 0,3 s (GPU) / 2,2 s (CPU) por quadro (`IInteractiveSegmentationService.UsesGpu`). Não há mudança no formato `.med`.

**Usar o objeto (Composição › Máscaras).** `ApplyObjectUse` (`CompositionInspectorViewModel.ObjectUse.cs`) não cria recurso novo: numa só edição liga `Mask.EffectsOnly`/`Mask.Invert` e, quando é o caso, acrescenta `fx.blur` ou `fx.grayscale` à pilha do clipe. Como a máscara de cor limita todos os efeitos do clipe (`FrameRenderer`), os efeitos que já existiam passam a valer só dentro (ou fora) dela.

Os outros botões do mesmo bloco: **Corrigir a cor do objeto** (`ObjectAutoColorAsync`) chama `IMediaAnalysisService.AutoColorOfRegionAsync`, que mede só os pixels dentro do polígono da máscara (`MaskMorph.PolygonAt` converte retângulo, elipse e contorno livre em polígono; fora dele o quadro fica transparente e `AutoColorCorrection.Measure` ignora esses pixels) e acrescenta o efeito com a máscara de cor ligada. **Objeto em camada própria** (`ObjectToLayer`) é um `CompositeCommand` (`AddTrackCommand` no topo + `PasteClipsCommand` com a cópia do clipe sem vínculo, com volume 0 e só a máscara do objeto, sem inversão). **Remover o objeto** (`RemoveObjectAsync`, capacidade `Inpainting`, modelo `lama-inpaint`) monta um `InpaintJob` e o `VideoInpaintService` decodifica o trecho pelo FFmpeg, preenche cada quadro (`Fill`: dilata a máscara em 1,5 % do lado maior, recorta um quadrado de contexto com o dobro do objeto, passa a 512 × 512 pelo LaMa, volta ao tamanho e mistura só dentro da máscara, com a borda suavizada) e recodifica em H.264 com o áudio original; o clipe passa a usar o vídeo novo, sem a máscara, em uma edição que o Desfazer reverte. O LaMa roda só na CPU (`gpu: false` no catálogo): o DirectML recusa o `MatMul` da FFT do modelo.

**Continuar no próximo plano.** Quando `Sam2VideoTracker` para num corte, o ViewModel guarda o quadro do corte e a última forma (`SmartCanContinue`); `ContinueAtCutCommand` leva o cursor ao quadro, liga o pincel e marca o ponto no centro da última forma. O tempo por quadro da estimativa (`_smartSecondsPerFrame`) sai da diferença entre os instantes em que o rastreador pede cada quadro, descartando os três primeiros (carga e aquecimento do modelo).

**Conhecimento do assistente sobre as IAs.** `AiHelpKnowledge` (Application/Help) gera seções para a busca do assistente a partir do catálogo da Central de IA (`ICentralDeIaFonte.Catalog`: provedores, fabricantes, modelos, acessos, endpoints, perfis de preço) e de `modelos.json`: visão geral e comparação local x nuvem, uma seção por provedor, por modelo (fabricante, o que faz, onde usar, preço por provedor, campos obrigatórios), por tipo de tarefa (blocos de 12 modelos com o preço por provedor, a base das comparações) e por IA local. Os rótulos estão em `AiHelpLabels` (pt, en, es, fr, de; pt-PT usa o pt); nomes, descrições e preços vêm dos catálogos. As seções têm `Line` negativa e `ManualTopic` (o tópico do manual aberto pelo botão "Abrir no manual"), e entram no mesmo índice BM25 por `ManualKnowledgeBase(folder, extra)`. O prompt do modelo de linguagem manda usar só os nomes e valores dos trechos.


Efeitos de IA do catálogo (categoria `Ai`): `ai.background` (remover fundo), `ai.cameratrack` (rastreamento de câmera), `ai.beauty` e `ai.makeup` (Retocar) e `ai.faceblur` (desfocar rostos, `FaceBlur`). Eles são executados pelo `AiFrameProcessor`, dentro do `FrameRenderer`.

### Registro de modelos

`ModelRegistry` (`src/MeuEditorDeVideo.AIEngine/Models/ModelRegistry.cs`) lê dois locais:

- **Instalados pelo usuário**: `%LOCALAPPDATA%\MeuEditorDeVideo\ai-models\{id}\` (com `manifest.json`, o modelo, a licença e a documentação). Se houver mais de uma versão do mesmo `Capability`, a mais alta vence.
- **Incluídos no aplicativo**: `ai-models\` ao lado do executável, somente leitura. Não podem ser removidos. Um pacote instalado pelo usuário com o mesmo `Id` tem prioridade.

Métodos principais: `Installed`, `Find(capability)`, `IsAvailable`, `InstallAsync(package)`, `RemoveAsync(id)`, `VerifyAsync(id)` (recalcula o SHA-256) e `Refresh()`. `Changed` é disparado após cada operação.

### Formato do pacote `.medmodel`

Um ZIP com, na raiz:

- `manifest.json` (`ModelManifest`): `id`, `name`, `version`, `source`, `capability`, `purpose`, `format` (`ONNX` ou `GGML`), `file`, `sizeBytes`, `memoryMb`, `cpu`, `gpu`, `license`, `licenseFile`, `sha256`, `documentation`, `packageFormat` (atual: 1), `parameters` e `extraFiles` (opcional: lista de `{file, sha256, sizeBytes}`);
- o arquivo do modelo e, nos modelos de vários arquivos (ex.: Phi-4-mini: `model.onnx`, `model.onnx.data`, tokenizador e `genai_config.json`), os arquivos de `extraFiles`, todos na raiz;
- a licença (`LICENSE.txt` ou o nome em `licenseFile`);
- `README.md`.

**Instalação** (`ModelRegistry.InstallAsync`):

1. Lê o manifesto. Recusa `packageFormat` maior que `IModelRegistry.SupportedPackageFormat` (1).
2. Valida nomes de entrada e caminhos (nenhuma entrada pode sair da pasta de destino).
3. Extrai a entrada do modelo calculando o SHA-256 durante a extração.
4. Confere o SHA-256 contra `manifest.sha256` e cada arquivo de `extraFiles` contra o seu SHA-256 e tamanho. Se algum não bater, descarta e recusa.
5. Move para `ai-models\{id}\`.

`VerifyAsync` refaz a conferência de um modelo já instalado (o arquivo principal e os de `extraFiles`). Manifestos antigos, sem `extraFiles`, continuam válidos.

### Catálogo oficial e instalador de modelos

- Arquivo: `resources/ai-models/modelos.json`, copiado para `catalogo-ia\modelos.json` ao lado do executável, com as licenças em `catalogo-ia\licencas\`.
- `ModelCatalog.Load` valida cada entrada ao carregar:
  - `id` único;
  - `url` em **HTTPS** e com host em `ModelCatalog.AllowedHosts` (`huggingface.co`, `github.com`);
  - `sha256` com 64 caracteres hexadecimais;
  - `sizeBytes` positivo;
  - `file` e `licenseFile` sem separadores de caminho;
  - `extraFiles` (opcional): cada arquivo com `file` simples e único (nem `manifest.json`, `LICENSE.txt` ou `README.md`), `url` HTTPS num host permitido, `sha256` e `sizeBytes` próprios;
  - todas as dependências (`dependsOn`) existem e não há ciclos.
- Cada URL é fixada num **commit** (não em `main`).
- `CatalogModelInstaller.InstallAsync` instala o plano na ordem de dependências. Para cada modelo:
  1. se já existe um pacote `.medmodel` íntegro em `modelos-baixados\pacotes\`, pula o download;
  2. senão baixa com `IModelDownloader` para `modelos-baixados\downloads\` o arquivo principal e os de `extraFiles` (estes numa subpasta `{id}`), um por vez, cada um conferido pelo SHA-256; o progresso soma todos (`ModelCatalogEntry.TotalBytes`);
  3. gera o pacote com `ModelPackageBuilder` (manifesto, modelo, licença e README);
  4. apaga os arquivos baixados;
  5. instala com `IModelRegistry.InstallAsync` (com as mesmas validações de um pacote feito à mão).
- Um erro interrompe o plano. Os modelos já instalados continuam valendo.
- `tools/Build-ModelPackages.ps1` e `tools/New-MedModel.ps1` geram os mesmos pacotes pelo terminal, sem o downloader da aplicação.

### Sessões ONNX e escolha de dispositivo

`OnnxSessionFactory` (`src/MeuEditorDeVideo.AIEngine/Runtime/OnnxSessionFactory.cs`):

- O dispositivo pedido vem de `AppSettings.AiDevice` (padrão: `Gpu`).
- **`DirectML.dll`**: o pacote só o copia com `PlatformTarget=x64`, definido para Windows em `Directory.Build.props`
  (`DirectMLPackagingTests`). Sem ele, o ONNX Runtime usaria o do System32, que pode ser antigo demais.
- **`RunOptions`**: sempre `using var runOptions = new RunOptions();`, nunca `session.Run(new RunOptions(), …)`. O binding
  recebe só o ponteiro, e em Release o GC finaliza o temporário durante a inferência (`0xC0000005`; `NativeLifetimeTests`).
- **GPU**: só se o manifesto tiver `gpu: true` e o dispositivo pedido for GPU. `AiPlatform.Choose(SO, dispositivo, gpu do modelo)` escolhe o provedor (função pura, testada). Windows: `AppendExecutionProvider_DML(0)` com `EnableMemoryPattern = false` (exigido pelo DirectML); Linux: sem GPU (`AiPlatform.GpuAvailable` é falso e a opção de GPU não é oferecida nas configurações). Se a criação falhar com erro de runtime, DLL ausente, ponto de entrada ausente ou operação inválida, registra um aviso e **cai para CPU**.
- **CPU**: `GraphOptimizationLevel.ORT_ENABLE_ALL` e `IntraOpNumThreads = núcleos / 2` (mínimo 1).
- `ModelSessionHolder<T>` guarda a sessão e a reabre quando o modelo ou o dispositivo mudam.
- Nenhuma sessão acessa a rede.

Whisper (`WhisperTranscriber`) não usa ONNX: roda whisper.cpp pelo Whisper.net, na CPU.

### Cache de máscaras

- `MatteCache` (`src/MeuEditorDeVideo.AIEngine/Vision/MatteCache.cs`): memória (LRU) e disco em `%LOCALAPPDATA%\MeuEditorDeVideo\cache\mattes\{mídia:N}\{quadro}.png` (tons de cinza).
- A chave é o **quadro de origem** da mídia (`SegmentationService.FrameKey`). Pré-visualização, proxy e exportação compartilham o mesmo resultado.
- As máscaras são calculadas a partir do quadro de origem decodificado em até 960×540, com um decodificador próprio (leitura sequencial).
- `SegmentationService.PrecomputeAsync` calcula máscaras em segundo plano.
- `CacheMaintenance` limpa a área `mattes` junto com `media`.

### Fala, cenas e imagem

- **Legendas**: antes de transcrever, `WhisperTranscriber` localiza os trechos com fala (Silero VAD se instalado, senão detector de energia) e transcreve só esses trechos.
- **Isolamento de voz**: GTCRN quadro a quadro (STFT 512/256).
- **Cenas**: TransNetV2 com janelas de 100 quadros 48×27. Se o modelo não estiver instalado, `SceneDetectors` usa diferença de histogramas.
- **Melhoria de imagem**: Swin2SR em blocos de 192 px com sobreposição de 16 px.
- **Retocar** (`ai.beauty`, `ai.makeup`): `FaceLandmarkService` localiza a cabeça pela máscara do MODNet, roda o Face Mesh V2 em dois recortes (enquadrar e refinar) e guarda os pontos por quadro; `FaceRetouch` desenha as máscaras sobre os pontos e aplica pele, deformações e maquiagem só no retângulo do rosto.

### Assistente virtual

Ajuda › Assistente virtual (Shift+F1, id `app.assistente`) responde dúvidas sobre o programa a partir do manual, em três etapas, tudo local:

1. **Base de conhecimento** (`Application/Help/ManualKnowledgeBase.cs`, `IHelpKnowledgeBase` em `Core/Help/`): lê `ajuda\MANUAL_DO_USUARIO[.idioma].md` (o do idioma do aplicativo; sem manual, o pt-BR) e divide nas seções `##`/`###` (`HelpSection`: linha, nível, capítulo, título, texto). Os seis manuais têm os mesmos títulos nas mesmas linhas, então a linha identifica a seção em qualquer idioma (`ManualKnowledgeBaseTests` confere).
2. **Busca**: BM25 (k1 1,2, b 0,75) sobre termos sem acento, minúsculos, sem palavras vazias (pt, es, fr, de, en) e reduzidos a dois radicais (os 4 e os 7 primeiros caracteres: o curto aproxima conjugações como "junto" e "juntar", o longo mantém a precisão); o título pesa 3×. Sem modelo de IA. No teste com 18 perguntas em pt-BR e inglês, a seção certa fica entre as 4 primeiras em 34 de 36 casos. `HelpAssistantService.Find` repete a busca com a pergunta anterior quando uma pergunta de continuação não acha nada.
3. **Resposta**: `HelpAssistantService.BuildMessages` monta as instruções no idioma do aplicativo ("use SOMENTE os trechos… se não estiver, diga que o manual não descreve"), as 2 últimas trocas da conversa e a pergunta com até 4 seções, só as de pontuação de pelo menos metade da melhor (2.400 caracteres cada, 7.000 no total); a resposta tem até 384 tokens. `GenAiAnswerGenerator` (AIEngine, `Microsoft.ML.OnnxRuntimeGenAI.DirectML`) carrega o modelo da capacidade `HelpAssistant` na primeira pergunta (`Config` com o provedor `dml` quando o sistema é Windows, o dispositivo da IA é GPU e o manifesto tem `gpu: true`; senão CPU (o Linux sempre usa CPU, com a entrada `phi4-mini-cpu` do catálogo); falha na GPU cai para CPU), monta o formato de conversa do Phi (`<|system|>…<|end|><|user|>…<|end|><|assistant|>`; outros modelos usam o modelo de conversa do tokenizador), decodifica de forma gulosa com janela de 4.096 tokens e devolve os pedaços por um `Channel` (streaming). Sem penalidade de repetição (ela também pune copiar os termos dos trechos); `HelpAssistantService.AnswerAsync` encerra a resposta quando o modelo começa a repetir um parágrafo inteiro, e o painel mostra o texto sem as marcas de Markdown. Uma resposta por vez; cancelar para no próximo token. `Unload` libera o modelo (o painel chama ao fechar), e trocar ou remover o modelo também o libera.

O modelo sugerido é o Phi-4-mini-instruct ONNX int4 para DirectML (`phi4-mini` no catálogo, MIT, cerca de 3,2 GB), escolhido num teste com 20 perguntas em pt-BR e inglês contra o Qwen3-1.7B: mais fatos corretos, idioma certo, recusa quando o manual não cobre o assunto e cerca de 85 tokens/s numa RTX 3070.

No Desktop, `AssistantViewModel` (Presentation) e `Views/Panels/AssistantPanel.axaml` formam o painel, numa coluna própria à direita de Propriedades (`EditorView.MostrarAssistente`, que vale para todos os modos do layout). Sem o modelo instalado, o painel mostra as seções encontradas (`AssistantSourceViewModel.Excerpt`) com **Abrir no manual** (`HelpWindow.ShowFor(owner, título)` seleciona a seção no sumário) e um aviso que instala o modelo pelo `ModelCatalogViewModel`. As instruções do modelo ficam fora de `origem.json` (`SKIP_FILES` em `scripts/extract-strings.py`), porque já estão escritas em cada idioma.

### Segurança dos modelos

- SHA-256 é verificado em três momentos: no download (`HttpModelDownloader`), na geração do pacote e na instalação (`ModelRegistry`). Também pode ser refeito com `VerifyAsync`.
- O catálogo é validado ao carregar (HTTPS, host permitido, hash com formato correto).
- Nomes de arquivo são limitados a `Path.GetFileName`.

---

## IA na nuvem (Central de IA)

A Central de IA (Ferramentas › Central de IA) oferece IA de provedores externos **além** da IA local, que continua sendo o padrão e não depende dela. Plano de implantação e decisões: [PLANO_CENTRAL_DE_IA.md](PLANO_CENTRAL_DE_IA.md). Adaptadores e fontes: [NUVEM_ADAPTADORES.md](NUVEM_ADAPTADORES.md). Critérios de aceite e o que ainda falta validar: [CHECKLIST_CENTRAL_DE_IA.md](CHECKLIST_CENTRAL_DE_IA.md).

**Princípios.** A nuvem vem desligada. Nada é enviado sem consentimento por envio. Não há fallback automático da IA local para a nuvem. O aplicativo abre, edita, renderiza e usa a IA local sem internet e sem catálogo remoto. Chave de API só no cofre do sistema.

### Camadas

| Camada | O que fica nela |
|---|---|
| `Core/AI/Cloud` | Contratos, sem HTTP: `CloudCatalog` (fabricante, modelo, provedor, acesso, endpoint, capacidade, preço), `CloudCatalogValidator`, `CloudEndpointValidator`, `ISecretStore`, `IAiConsentService`, `ICloudAiProvider`, `ICloudProviderRegistry`, `AiJobRecord`, `ICloudUsageStore`, `ICloudJobStore`, `IAiExecutionPlanner`, `CloudAiSettings`, `SecretRedactor`. Ids de provedor, fabricante, modelo, endpoint e capacidade são **texto**; acrescentar um deles não muda o núcleo. |
| `Application/AI` | `CloudAiGate` (chave geral, provedor, cofre, credencial), `CloudConsentGuard` (consentimento só vale para aquele envio: impressão digital de provedor, modelo, destino, finalidade, arquivos), `ProviderConnectionService`, `CloudBudgetService` (limites por operação, dia e mês, com reserva para envios simultâneos; nunca mistura moedas), `AiJobManager`, `AiExecutionPlanner` (local-first), `GeneratedMediaValidator` e `GeneratedMediaImporter`. |
| `Infrastructure` | `ISecretStore`: `WindowsCredentialSecretStore` (Credential Manager) e `LinuxSecretServiceStore` (`secret-tool`/libsecret; o segredo vai pela entrada padrão, nunca pelos argumentos); sem cofre, `UnavailableSecretStore` e a nuvem fica indisponível, nunca texto puro. `JsonlCloudUsageStore` (consumo, um arquivo JSON Lines por mês) e `JsonCloudJobStore` (tarefas, gravação atômica com `.bak`), em `nuvem/` dentro de `%LOCALAPPDATA%\MeuEditorDeVideo` (Linux: `~/.local/share`). |
| `CloudAIEngine` | **Único assembly, além do `ModelDownloads`, com HTTP.** Depende só do `Core`. `CloudHttpClient` (timeouts, limite de resposta, redirecionamentos recusados, redação de segredos), `CloudCatalogService` (catálogo-base embutido, cache e atualização remota) e um adaptador por provedor. |
| `Presentation/ViewModels/AI` | `CentralDeIaServico` (orquestra acesso, orçamento, consentimento, envio, tarefas e importação), páginas da Central de IA e `EditorTimelineAccessor` (referência fraca à linha do tempo do editor, para inserir mídia gerada). Nenhum ViewModel recebe a chave de API. |
| `Domain` | `AiOrigin` e `MediaAsset.Origin` (origem da mídia gerada) e `PlaceGeneratedMediaCommand` (inserção reversível em uma única ação). |

### Rede e destinos

- O host de cada provedor é **fixo no adaptador**. O catálogo é dado: traz nomes, parâmetros e preços, e caminhos **relativos** (o `CloudCatalogValidator` recusa URL absoluta, `//`, `..`, `?` e `#`); links do catálogo precisam ser HTTPS. Um catálogo adulterado não consegue mudar para onde os dados ou a chave são enviados.
- Cada adaptador valida, antes de ir à rede, o modelo e o caminho contra o endpoint do pedido, e aceita só os parâmetros que o seu código conhece (ignora, por exemplo, `webhook` ou destinos de upload vindos do catálogo). Downloads de resultado só de hosts permitidos do próprio adaptador, sem enviar a chave.
- Um envio cobrado **nunca é repetido sozinho**: falha ambígua (timeout, queda, 5xx) sobe como `CloudCallFailedException` ambígua e a tarefa vira `Unknown`; o usuário confere antes de reenviar. Leituras (consulta de estado) repetem com recuo exponencial, jitter e `Retry-After`.
- O cancelamento só vira `Cancelled` quando o provedor confirma. Sem cancelamento real, a tarefa fica `CancelRequested` com o código `tracking-stopped` e a tela diz que só o acompanhamento parou.
- `PrivacyTests` tem um teste próprio para o `CloudAIEngine` (só depende do `Core`; só HTTP) e outro garantindo que os contratos de `Core/AI/Cloud` não usam rede. O `CloudAIEngine` não está em `ProductAssemblies`.

### Catálogo da nuvem

`CloudCatalog` (schema versionado) é separado de `resources/ai-models/modelos.json`, que descreve só os modelos locais. O catálogo-base (`CloudAIEngine/Catalog/catalogo-base.json`) vai em cada versão do programa e é o piso: funciona offline. A atualização remota é opcional e só a pedido: confere o hash do `index.json`, valida o schema, recusa versão anterior e catálogo vencido, aplica limites de sanidade (por exemplo, variação grande de preço vira alerta) e nunca executa nada. **O catálogo não é assinado nesta versão**; o campo `assinatura` está reservado (ECDSA P-256 com SHA-256 e chaves públicas embutidas é o plano, sem mudar o formato). Enquanto um endpoint não é validado contra a documentação oficial e uma conta real (`ValidatedAt` nulo), o acesso aparece como aguardando validação e não pode ser usado.

### Dados e persistência

Preferências não secretas em `settings.json` (`CloudAi`: chave geral, provedores habilitados, limites e moeda; nuvem desligada por padrão). Consumo e tarefas em `nuvem/`. Resultados baixados em `nuvem/resultados/<tarefa>`. Nada disso contém chave ou texto de pedido.

### Mídia gerada e formato `.med` 1.5

`GeneratedMediaValidator` trata o arquivo recebido como não confiável: precisa estar **dentro** da pasta de resultados (sem fuga por `..`, atalho ou pasta vizinha de mesmo prefixo), extensão permitida, tipo real conferido pelos bytes iniciais (PNG, JPEG, WebP, GIF, MP4/MOV, WebM, MP3, WAV, OGG, FLAC), tipo declarado coerente, tamanho dentro do limite e igual ao informado (download parcial é recusado). Passando, `GeneratedMediaImporter` usa o fluxo normal de importação (análise e miniaturas), grava a categoria "IA (nuvem)" e a origem na mídia. Só depois, por ação do usuário, `PlaceGeneratedMediaCommand` insere o clipe no cursor, numa trilha compatível, desbloqueada e livre (ou numa trilha nova); trilha escolhida e bloqueada rejeita a edição.

O formato `.med` foi para **1.5**: `MediaAsset.Origin` (provedor, modelo, endpoint, tarefa, data e, só por escolha, o texto do pedido) é opcional; ausente = mídia do usuário. A migração 1.4 → 1.5 não altera o JSON. Fixtures: `v1.4.med` (migrado ao abrir) e `v1.5.med`.

### Animar esta imagem (imagem para vídeo, por capacidade)

A aba **IA Remota** do editor tem o cartão "Animar esta imagem" (`AnimarImagemViewModel`, em `Presentation/ViewModels/AI`). O desenho é por **capacidade**, não por marca: ele lista os acessos do catálogo (`CentralDeIaServico.Accesses`) cujo endpoint declara `CloudCapabilities.ImageToVideo` e que têm provedor ligado e chave (no Alibaba, uma região com chave e Workspace). O campo que recebe a imagem vem do catálogo (`AnimarImagemViewModel.ImageParameterOf`: o primeiro campo de arquivo de imagem que não seja quadro final, referência ou imagem intermediária, com as referências como último recurso: `img_url`, `first_frame`, `image_url`, `frameImages`...). Duração, resolução e região saem dos parâmetros do endpoint (`duration`/`duracao`, `resolution`/`resolucao`, `region`) e respeitam `Min`/`Max`/`Choices`. A estimativa usa a mesma `CloudCostCalculator` da Central; sem preço no catálogo a tela mostra "Preço não confirmado" e a regra de orçamento (`BlockWhenPriceUnknown`) continua valendo.

Fluxo: `AnimateCommand` monta os valores e chama `CentralDeIaServico.SendAsync(info, values, purpose, editContext:)`, o mesmo caminho de qualquer envio: acesso (nuvem, provedor, cofre, chave), validação pelo esquema, região, leitura da imagem pela Presentation (`EntradasDeArquivo.Resolve`, com SHA-256 conferido depois do consentimento), orçamento, **diálogo de consentimento** (provedor, modelo, host de destino do adaptador ou da região, custo, a finalidade com duração, resolução e região, e o aviso de envio) e só então `AiJobManager.SubmitAsync`. Consentimento negado ou fingerprint diferente = nenhuma chamada ao adaptador. O `CloudAIEngine` continua sem ver projeto, mídia ou linha do tempo: recebe `AiInputAsset` (nome, tipo, fluxo) e o adaptador monta o payload no formato do provedor (no Alibaba, Base64 em `img_url` ou nos quadros, 10 MB no máximo).

Persistência: o registro de tarefas já existente (`nuvem/jobs.json`, `ICloudJobStore`, fora do `.med`, junto com o consumo) ganhou `AiJobRecord.EditContext` (`AiJobEditContext`: ação, id da mídia e do clipe de origem e destino do resultado, `library` ou `after-clip`). Só ids: nunca chave, caminho, prompt, base64 nem URL do provedor (teste em `AnimarImagemAlibabaTests`). O campo é opcional no JSON, então arquivos antigos continuam legíveis e o formato `.med` não mudou. Ao reabrir, `AnimarImagemViewModel.Tasks` lista as tarefas com contexto `animate-image`; `CentralDeIaServico.ResumeAsync` consulta as pendentes (sem reenviar) e uma tarefa concluída cujo clipe de origem está no projeto aberto é importada e inserida sozinha, uma tentativa por sessão. Tarefa de outro projeto espera o botão **Importar o vídeo**.

Acompanhamento: consulta a cada 10 s enquanto houver tarefa aberta (`PollAsync`), leituras repetidas com recuo, jitter e `Retry-After` (`AiJobManager`), e **limite automático de 2 h** (`CentralDeIaServico.AutoPollingLimit`): depois disso a tarefa deixa de ser consultada sozinha e só **Verificar agora** a consulta. Envio nunca é repetido sozinho (falha ambígua = `Unknown`). Cancelamento: só vira `Cancelled` com confirmação do provedor; o Alibaba não tem rota documentada, então "Cancelar ou parar de esperar" deixa a tarefa `CancelRequested` com `tracking-stopped`, a tela avisa que o provedor pode concluir e cobrar, e **Descartar** (`AiJobManager.RemoveAsync`) remove a tarefa sem acompanhamento do registro.

Resultado: `ImportResultAsync` baixa (hosts permitidos do adaptador, `GeneratedMediaValidator`) e importa por `GeneratedMediaImporter` como mídia nova com `MediaAsset.Origin` (provedor, modelo, endpoint e `JobId` local; sem prompt). O id da tarefa do provedor fica no registro de tarefas, não na origem, para não mudar o `.med`. `CentralDeIaServico.InsertAfterSourceClip` insere o vídeo em `PlaceGeneratedMediaCommand` no fim do clipe original (primeira trilha livre ou a trilha "IA (nuvem)" criada acima), em uma ação que o Desfazer reverte; sem o clipe no projeto aberto, o vídeo fica só na biblioteca. O original nunca é alterado.

**Para outro provedor oferecer o mesmo fluxo:** declarar `image-to-video` na lista de capacidades do endpoint no `catalogo-base.json`, com um parâmetro `Asset` de imagem (e, se houver, `duration`/`resolution`) e o adaptador aceitando esse parâmetro em `SubmitAsync`. Não há código novo na interface. O teste `Qualquer_acesso_do_catalogo_real_que_declara_imagem_para_video_tem_campo_de_imagem...` falha se um endpoint declarar a capacidade sem campo de imagem.

### Como acrescentar um provedor

1. Ler a documentação **oficial** atual (autenticação, endpoints, parâmetros, erros, limites, cancelamento, idempotência, retenção e preços) e registrar fonte e data nos comentários do adaptador e em `NUVEM_ADAPTADORES.md`.
2. Criar `Providers/<Nome>Provider.cs` (`internal sealed`, herdando de `CloudProviderBase`) com host fixo, lista de hosts de download, lista fixa de parâmetros aceitos e erros mapeados como em `OpenAiProvider`/`KieAiProvider`; os adaptadores de resposta JSON mais novos (Magnific, HeyGen) compartilham `ProviderJson` (leitura, erros e download). Nunca registrar a chave em log ou mensagem; usar `RequireKey()` e `CloudRedaction`.
3. Registrar em `AddCloudAiEngine` e acrescentar fabricante, modelos, acessos, endpoints (caminho relativo, `validatedAt` nulo até validar) e perfis de preço (com unidade, fonte e data) ao `catalogo-base.json`, subindo `version`.
4. Testes com `HttpMessageHandler` falso (400/401/402/403/404/409/422/429 com `Retry-After`/5xx, timeout, esquema inesperado, host não permitido, chave ausente e chave que não vaza). Nunca chamar API real nem usar chave real no CI.
5. Famílias já implementadas: Kie.ai, OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, ElevenLabs, Magnific, HeyGen, Alibaba (Model Studio), BytePlus (ModelArk: Seedance por tarefa assíncrona, Seedream e Seed Audio síncronos; resultados em URLs de 24 h de `*.bytepluses.com` e `*.volces.com`; `ProviderResult.Extras` devolve as demais faixas da separação de áudio) e Vidu (API oficial `api.vidu.com/ent/v2`, créditos próprios, mesmo fluxo de criação e `creations`). Cancelamento: o primeiro Cancelar tenta a rota do provedor (`SupportsCancel`); se não for confirmado, a tarefa fica `CancelRequested` com `cancel-refused` e continua sendo acompanhada; o segundo Cancelar para o acompanhamento (`tracking-stopped`, reaberto no início por `ReopenStopped` por até 2 h). Modelos ocultos pelo usuário ficam em `CloudAiSettings.HiddenModels` e saem de `CentralDeIaServico.VisibleAccesses` (usada por IA remota e Animar), sem sair do catálogo.
6. Textos novos de interface seguem a regra de tradução de sempre (extrator, 5 idiomas embutidos e pacotes de idioma). Diagnósticos internos de `CloudAIEngine/Providers` e `Http` são excluídos do extrator, porque a interface só mostra mensagens fixas por código.

## Privacidade e segurança

### Sem telemetria

Não há coleta de dados de uso, relatório de falhas, analytics ou SDK de terceiros de telemetria. A busca no código por termos como `telemetry`, `sentry`, `analytics` ou `applicationinsights` não retorna resultados.

Logs (`%LOCALAPPDATA%\MeuEditorDeVideo\logs\`) ficam **somente no computador** e não contêm conteúdo audiovisual.

### Rede: só o downloader de modelos

O aplicativo não faz requisições de rede em nenhum fluxo normal de edição. A rede fica só em `MeuEditorDeVideo.ModelDownloads` (e, com a IA na nuvem ligada e autorizada a cada envio, em `MeuEditorDeVideo.CloudAIEngine`: ver [IA na nuvem](#ia-na-nuvem-central-de-ia)). O `ModelDownloads` é usado em dois casos: **Verificar atualizações** (Ajuda, ou ao abrir quando passaram mais de 30 dias da última verificação e a opção está ligada), que faz um GET no serviço de versões enviando só o idioma da interface e o sistema operacional (windows ou linux); e quando o usuário clica em **Instalar** (ou **Instalar todos**) na ferramenta "Baixar modelos de IA". O download:

- usa HTTPS;
- aceita só os hosts de `ModelCatalog.AllowedHosts` (`huggingface.co`, `github.com`) **na URL inicial**, validada também ao carregar o catálogo;
- não envia cookies (`UseCookies = false`), não envia dados do usuário e usa `User-Agent` genérico;
- não segue redirecionamentos automaticamente (`AllowAutoRedirect = false`); cada salto é conferido, e um salto para `http` cancela o download;
- retoma um `.part` com `Range`, e confere tamanho e SHA-256 antes de entregar o arquivo; se a conferência falha, o arquivo é descartado.

**Ponto de atenção.** O código confere o **esquema** (HTTPS) de cada redirecionamento, mas **não confere o host** dos redirecionamentos: a lista de hosts vale só para a URL inicial. Isso é intencional no comentário do código (a origem pode usar uma CDN), mas significa que um redirecionamento pode levar o download a outro host HTTPS. A mitigação é o SHA-256 fixado no catálogo: um conteúdo diferente é descartado. Qualquer mudança nesse comportamento deve atualizar esta seção e `documentation/MODELOS_IA.md`.

### Arquivos de terceiros não abrem rede

Bibliotecas nativas e de terceiros também ficam sem rede quando leem arquivos que vêm de fora:

- **FFmpeg** (`MediaFile.Open`): `protocol_whitelist=file`. Uma lista de reprodução (HLS, concat) disfarçada de vídeo não abre conexões nem usa outros protocolos, inclusive nos arquivos que ela referencia.
- **SVG** (`SvgRenderer`): imagens e elementos externos e DTD desligados (`SvgDocument.ResolveExternal* = None`). Por padrão a biblioteca busca `http` e `\\servidor`; uma figurinha de pacote de terceiros abriria conexões só por ser exibida (`SvgTests.Svg_does_not_fetch_external_images`).
- **Caminhos de rede em projetos baixados** (`MediaLocator.IsAllowedPath`): só consultar `\\servidor\pasta` faz o Windows enviar as credenciais do usuário (NTLM). Num `.med` com a marca da Web (fluxo `Zone.Identifier`, zona Internet ou Sites restritos), mídias em outro servidor não são procuradas e ficam ausentes; o usuário pode reassociá-las. Caminhos de dispositivo (`\\.\`, `\\?\`) nunca são procurados.
- **LUTs de rede em projetos baixados** (`MedProjectStore.DisableRemoteLuts`): a mesma regra vale para o arquivo `.cube` de uma LUT. Como o efeito é aplicado sem saber de qual `.med` veio, a decisão é tomada ao abrir: a LUT fica desativada (`Enabled = false`, caminho preservado) e o aviso `RemoteLutWarning` aparece. Abrir o projeto não lê a LUT; ela só é lida se o usuário ativar o efeito.

### Carregamento de bibliotecas e programas

- O FFmpeg é procurado em `MED_FFMPEG_DIR`, na pasta `ffmpeg` ao lado do executável e, em desenvolvimento, só em `deps\ffmpeg\bin` da pasta que tem `MeuEditorDeVideo.sln`. Não há busca em pastas acima do programa: qualquer usuário pode criar `C:\deps`, e uma DLL plantada ali seria carregada por outra conta. Os modelos de exportação embutidos seguem a mesma regra.
- O Explorador é chamado pelo caminho completo (`%WINDIR%\explorer.exe`).

### Limites contra arquivos malformados

- `manifest.json` e `project.json` de um `.med`: até 256 MB descompactados (ZIP-bomba).
- Pacotes `.medpack`: até 200 MB por arquivo e 1 GB no total, só nas pastas conhecidas e sem subpastas.
- LUT `.cube`: até 129 pontos por lado.

### Como a regra é verificada

1. **Testes estáticos** (`tests/MeuEditorDeVideo.UnitTests/Architecture/PrivacyTests.cs`): nenhum assembly do produto usa APIs de rede, exceto `ModelDownloads` e `CloudAIEngine`, que só podem usar HTTP e só podem referenciar `Core` entre os projetos do produto. Rodam em todo `dotnet test`.
2. **Testes de camada** (`LayeringTests.cs`): impedem que um motor ou a `Application` passe a depender de outra camada e, com isso, ganhe acesso a rede por caminho indireto.
3. **Testes de modelos e downloader** (`tests/MeuEditorDeVideo.UnitTests/AI/HttpModelDownloaderTests.cs`, `ModelCatalogTests.cs`): HTTPS, hosts, SHA-256, retomada e validação do catálogo.
4. **Bateria em tempo de execução** (`scripts/offline-check.ps1`, F12/CA015/CA016): inicia o executável, amostra as conexões TCP e os endpoints UDP do processo durante um tempo configurável e falha se houver conexão fora do loopback. Pode rodar um roteiro de automação de interface ao mesmo tempo (`-FlowScript`). Não exercita a ferramenta de download de modelos, o que é esperado: essa ferramenta é a única com rede por desenho.

### Integridade de arquivos

- Projetos `.med`: SHA-256 de cada entrada no manifesto; tamanho de cada entrada; gravação atômica com verificação do temporário (ver [Formato de projeto .med](#formato-de-projeto-med)).
- Mídias empacotadas: SHA-256 conferido na extração.
- Pacotes de modelo e modelos baixados: SHA-256 em todas as etapas.
- Configurações: gravação atômica, com `settings.json.bak`.
- Caminhos vindos de arquivos (`.med`, pacotes, catálogo) passam por `Path.GetFileName` ou por validação de destino antes de serem usados.

### Dados sensíveis

- Não há login, conta ou credencial.
- Caminhos de arquivos do usuário aparecem nos projetos (`.med`), nos projetos recentes (`settings.json`) e nos logs. Não saem do computador.

---

## Dados do usuário e pastas

Caminhos definidos em `src/MeuEditorDeVideo.Infrastructure/Paths/AppPaths.cs`. No Windows, `%APPDATA%` e `%LOCALAPPDATA%` vêm de `Environment.SpecialFolder`. No Linux são `~/.config/MeuEditorDeVideo` (`RoamingData`) e `~/.local/share/MeuEditorDeVideo` (`LocalData`). `AppPaths.Roots` é uma função pura, testada em `AppPathsTests`. Código novo obtém as pastas só por `AppPaths`/`IAppPaths`, nunca por `Environment.GetFolderPath`.

### %APPDATA%\MeuEditorDeVideo (`RoamingData`)

| Caminho | Conteúdo |
|---|---|
| `settings.json` | `AppSettings` (ver [Configurações, desempenho e atalhos](#configurações-desempenho-e-atalhos)). Gravado de forma atômica; cópia anterior em `settings.json.bak`. |
| `templates\` | Modelos de exportação do usuário (JSON). Os embutidos ficam no aplicativo. |
| `fonts\` | Fontes adicionadas pelo usuário para textos, sem instalar no Windows. |

### %LOCALAPPDATA%\MeuEditorDeVideo (`LocalData`)

| Caminho | Conteúdo | Limpeza |
|---|---|---|
| `logs\` | `meu-editor-{data}.log`, até 14 arquivos, 20 MB cada. | Rotação automática. |
| `cache\media\` | Miniaturas (`thumb_*.bgra`), formas de onda (`waveform.peaks`) e proxies (`proxy_540p_v1.mp4`), por chave de impressão digital. | `CacheMaintenance` (LRU). |
| `cache\mattes\` | Máscaras de IA por mídia e quadro. | `CacheMaintenance` (LRU). |
| `cache\projects\{id}\media\` | Mídias extraídas de projetos empacotados. | Não é limitado pelo cache. |
| `autosave\{id}\` | `autosave.med` e `session.json` de cada projeto aberto. | Apagado ao salvar e ao fechar normalmente. Sobras de sessões encerradas são recuperáveis. |
| `backups\{id}\` | Cópias `.med` (até 10 por projeto). | Automática (até 10 por projeto). |
| `ai-models\{id}\` | Modelos instalados (pacotes `.medmodel` já extraídos). | Pela ferramenta de modelos. |
| `modelos-baixados\downloads\` | Arquivos baixados pelo instalador de modelos, enquanto o pacote é gerado. Restos de downloads interrompidos (`.part`) ficam aqui para retomada. | Apagado após gerar o pacote. |
| `modelos-baixados\pacotes\` | Pacotes `.medmodel` gerados pelo catálogo (reinstaláveis em outro computador). | Manual. |
| `render-queue\` | `queue.json` e uma pasta por trabalho (`project.json`, `media.json`, `trechos\`). | Remoção pela fila; `ClearFinished` remove trabalhos concluídos. |

Além disso, ao lado do projeto `.med`, a geração de legendas por IA cria a pasta `Mídias geradas (IA)` com os WAVs gerados (ver `documentation/MODELOS_IA.md`).

### Ao lado do executável

| Caminho | Conteúdo |
|---|---|
| `ffmpeg\` | DLLs do FFmpeg (copiadas de `deps\ffmpeg\bin` no build). |
| `ai-models\` | Modelos incluídos (MODNet), somente leitura. |
| `catalogo-ia\` | `modelos.json` e `licencas\`. |
| `templates\export\` | Modelos de exportação embutidos (`EXP001.json` a `EXP012.json`). |
| `ajuda\MANUAL_DO_USUARIO.md` | Manual, aberto pela Ajuda (F1). |
| `LICENSE.txt`, `THIRD-PARTY-NOTICES.txt` | Licença e avisos de terceiros. |

---

## Configurações, desempenho e atalhos

### Configurações (`AppSettings`)

Definidas em `src/MeuEditorDeVideo.Core/Abstractions/ISettingsService.cs`. Cada campo tem valor padrão, então um `settings.json` antigo continua válido. **Ao adicionar campo, dê valor padrão.**

| Campo | Padrão | Uso |
|---|---|---|
| `UserName` | `""` | Nome completo (Configurações › Geral › Usuário). Guardado no registro (`Name`). |
| `Language` | idioma do Windows ou `en` | `de`, `es`, `fr`, `en`, `pt-BR` ou `pt-PT` (`SupportedLanguages`). Guardado no registro (`Language`). Ao salvar um idioma diferente, `SettingsWindow.ShowFor` chama `App.RestartForLanguage`: fecha a janela pelo caminho normal (pergunta sobre alterações não salvas) e, no início de `App.ShutdownServicesAsync`, `EditorStartup.Relaunch` abre de novo o executável com `--aguardar-processo=<pid>` e o projeto salvo; a nova instância espera a anterior terminar. |
| `CheckForNewVersions` | `true` | Verificar mensalmente: ao abrir, consulta o serviço de versões quando passaram mais de 30 dias de `LastCheck`. Registro: `CheckForNewVersions`. |
| `LastUpdateCheck` | data da primeira gravação | Registro: `LastCheck`. |
| `Theme` | `Dark` | `Dark`, `Light` ou `System`. |
| `OpenLastProjectOnStartup` | `false` | Abre o projeto mais recente ao iniciar. |
| `UseGpuAcceleration` | `true` | Decodificação D3D11VA na pré-visualização e codificação por GPU na exportação. |
| `PreviewQuality` | `Auto` | Completa, 1/2, 1/4 ou automática. |
| `PreviewMemoryMegabytes` | `0` | Memória de quadros prontos; `0` = automática. |
| `PreviewCacheGigabytes` | `4` | Limite do cache em disco (mínimo efetivo: 1 GB). |
| `UseProxies` | `true` | Usa proxies na pré-visualização. |
| `AutoGenerateProxies` | `true` | Gera proxies de vídeos acima de 1080p ao importar. |
| `BackgroundRendering` | `true` | Renderização em segundo plano (fila). |
| `AiDevice` | `Gpu` | `Cpu` ou `Gpu` (DirectML, com recuo para CPU). |
| `AutosaveEnabled` | `true` | Salvamento automático. |
| `AutosaveIntervalMinutes` | `5` | Entre 1 e 60 minutos. |
| `DefaultProjectsDirectory` | `null` | Pasta padrão de projetos (padrão do sistema: Vídeos\Meu Editor de Vídeo). |
| `DefaultExportDirectory` | `null` | Pasta padrão de exportação. |
| `Shortcuts` | vazio | Atalhos alterados pelo usuário (ação → combinação). |
| `RecentProjects` | vazio | Até 10 projetos recentes. |

### Desempenho

- Detecção de hardware e ajuste automático: [DESEMPENHO.md](DESEMPENHO.md).
- A detecção roda em segundo plano na inicialização. O resultado fica em `IHardwareInfoService` e aparece nas configurações e no relatório de sistema (Ajuda › Sobre).
- A tela de configurações fica em Ferramentas › Configurações (Ctrl+,).

### Atalhos

- Catálogo: `src/MeuEditorDeVideo.Presentation/Services/ShortcutService.cs`, classe `ShortcutCatalog`.
- Cada ação tem um id estável (`area.acao`, ex.: `reproducao.reproduzir`), rótulo, categoria e combinações padrão (a primeira é a principal).
- Combinações são guardadas como texto nos nomes de tecla do WPF usado até a versão 1.1, que `MedKey` mantém (`Ctrl+Shift+S`, `Space`, `Ctrl+OemPlus`) em `AppSettings.Shortcuts`.
- `ShortcutService.Find(key, modifiers)` resolve a ação. Ações alteradas pelo usuário têm prioridade sobre o padrão.
- Ações sem combinação ficam com texto vazio.

---

## Testes

### Projetos

| Projeto | Escopo | Dependências externas |
|---|---|---|
| `tests/MeuEditorDeVideo.UnitTests` | Lógica sem FFmpeg real: domínio (tempo, comandos, histórico, validação), áudio (DSP, mixagem, loudness com referência), visual (efeitos, composição, animação, compositor), texto, linha do tempo, exportação (formatos, modelos, fila, timecode), projeto (`.med`, autosave, localização de mídias), infraestrutura (configurações, caches, hardware, proxies), aplicação (view models, atalhos, ajuda, desempenho), IA (catálogo, registro, downloader, fala, visão) e arquitetura. | Nenhuma. Testes de IA são ignorados (Skip) sem os modelos. |
| `tests/MeuEditorDeVideo.MediaTests` | Mídia real com FFmpeg: sondagem, miniaturas, formas de onda, proxies, SVG, reprodução de vídeo e áudio, renderização visual e de áudio, matriz audiovisual, importação e um teste de desempenho (categoria `Desempenho`). | `deps\ffmpeg` (DLLs e `ffmpeg.exe`). Gera mídias de teste com `ffmpeg.exe`. |
| `tests/MeuEditorDeVideo.IntegrationTests` | Fluxos completos com os serviços reais (`Support/AppContainer.cs`, mesma composição do `App`, sem janela): projeto `.med`, recuperação após queda, exportação com FFmpeg, IA com ONNX, timeline com mídias, interface e linha do tempo e argumentos de linha de comando. Testes são executados em sequência (`DisableTestParallelization`). | `deps\ffmpeg`. Modelos de IA opcionais (`ModeloFact`). |

### Como rodar

Pré-requisitos: .NET SDK 10 e, para os testes de mídia e integração, as dependências nativas.

```powershell
pwsh scripts/fetch-deps.ps1                 # FFmpeg, MODNet e VC++ (verificados por SHA-256)
dotnet restore MeuEditorDeVideo.sln
dotnet build MeuEditorDeVideo.sln -c Release
dotnet test MeuEditorDeVideo.sln
```

Para rodar só uma categoria:

```powershell
dotnet test MeuEditorDeVideo.sln --filter "FullyQualifiedName~Architecture"
dotnet test tests/MeuEditorDeVideo.MediaTests --filter "Categoria=Desempenho"
```

- **Modelos de IA**: testes marcados com `ModelFact`/`ModeloFact` procuram o arquivo em `%MED_MODELS_DIR%`, em `deps\ai-models` (onde o MODNet entra após `fetch-deps`) e nos modelos instalados. Se o arquivo não existir, o teste é **ignorado** (Skip) com mensagem. Para rodar todos, defina `MED_MODELS_DIR` com os modelos do catálogo.
- **Mídias de teste**: `SampleMedia` e `IntegrationMedia` criam arquivos com o `ffmpeg.exe` de `deps\ffmpeg\bin` em uma pasta temporária com acentos (para validar caminhos UTF-8). Sem `fetch-deps`, os testes falham com "ffmpeg.exe não encontrado".
- **Testes de arquitetura e privacidade** (`UnitTests\Architecture`) não precisam de nada externo e devem passar sempre.

### CI

`.github/workflows/build.yml` roda em `windows-latest` a cada push na `main` e em todo pull request:

1. cache de `deps/` indexado pelo hash de `scripts/deps.lock.json`;
2. `scripts/fetch-deps.ps1 -Strict` (recusa hash ausente no lock);
3. `dotnet restore`, `dotnet build -c Release --no-restore`;
4. `dotnet test -c Release --no-build --logger trx`;
5. upload dos resultados `.trx`.

O CI não baixa modelos de IA, então os testes de IA que dependem de modelo são ignorados nele.

---

## Compilação, dependências e instalador

### Compilação

1. `pwsh scripts/fetch-deps.ps1`: baixa e verifica as dependências nativas listadas em `scripts/deps.lock.json` (FFmpeg `9.0.2` `full_build shared`, MODNet e `VC_redist.x64.exe`). Cada arquivo é conferido por SHA-256. Downloads ficam em `deps/.downloads`. Ao primeiro uso de uma entrada sem hash, o script calcula o hash e **grava no lock**; esse hash deve ser conferido e commitado. `-Strict` recusa hashes ausentes (usado no CI). `-Force` refaz tudo.
2. `dotnet build MeuEditorDeVideo.sln -c Release`.
3. Durante o build do `Desktop` (`src/MeuEditorDeVideo.Desktop/MeuEditorDeVideo.Desktop.csproj`, que importa `src/AppContent.props`):
   - copia `deps\ffmpeg\bin\*.dll` para `ffmpeg\` (se a pasta existir);
   - copia `deps\ai-models\` (MODNet) para `ai-models\`, além de `resources\ai-models\incluidos\`;
   - copia `resources\ai-models\modelos.json` e `licencas\*.txt` para `catalogo-ia\`;
   - copia `resources\templates\export\*.json` para `templates\export\`;
   - copia `THIRD-PARTY-NOTICES.txt`, `LICENSE.md` e o manual (`ajuda\`).

### Versionamento

- Versão única em `Directory.Build.props` (`<Version>1.6.0</Version>`). Ela vira `AssemblyInformationalVersion` (`AppInfo.Version`, tela Sobre, cabeçalho do `.med` em `appVersion`) e a versão do MSI (`build-installer.ps1` lê o valor e passa para o WiX).
- Versões de pacotes NuGet ficam centralizadas em `Directory.Packages.props` (`ManagePackageVersionsCentrally`). Mudanças de versão devem ser registradas em [DEPENDENCIAS.md](DEPENDENCIAS.md).
- Versão do formato `.med`: `MedMigrator.Current` (independente da versão do aplicativo).
- O `User-Agent` do downloader de modelos é fixo (`MeuEditorDeVideo/1.0`) e não acompanha a versão do aplicativo.

### Avisos de terceiros

`scripts/generate-notices.ps1` gera `THIRD-PARTY-NOTICES.txt` a partir dos pacotes NuGet efetivamente distribuídos (lidos de `~/.nuget/packages`) e das licenças em `resources/licenses/`. Regere sempre que mudar uma dependência.

### Instalador

`pwsh scripts/build-installer.ps1` (detalhes em [INSTALADOR.md](INSTALADOR.md)):

1. `dotnet publish` do `App` (Release, `win-x64`, self-contained) em `artifacts\publish`.
2. Converte `LICENSE.md` para RTF (`artifacts\License.rtf`).
3. Compila o MSI (`installer\Msi\MeuEditorDeVideo.Installer.wixproj`, WiX 6) em `artifacts\installer\MeuEditorDeVideo-{versão}-x64.msi`.
4. Compila o `Setup.exe` (`installer\Bundle\MeuEditorDeVideo.Setup.wixproj`, Burn), que encadeia o Visual C++ Redistributable. Telas com logotipo e no idioma do Windows; a instalação remove a versão anterior e apaga as preferências do registro (ver [INSTALADOR.md](INSTALADOR.md)).
5. Assinatura opcional (`-CertificateThumbprint` ou `-CertificatePath`), aplicada ao executável, ao MSI e ao bundle (com `wix burn detach/reattach`).
6. Gera `SHA256SUMS.txt`.

Pré-requisitos: .NET SDK 10 e `fetch-deps.ps1` executado. O SDK do WiX vem do NuGet.

A orientação de assinatura está em [INSTALADOR.md](INSTALADOR.md).

### Pacotes por sistema

Cada sistema tem o seu script, todos partindo de `dotnet publish src/MeuEditorDeVideo.Desktop/MeuEditorDeVideo.Desktop.csproj -c Release -r <rid> --self-contained` (executável `MeuEditorDeVideo`) depois de `fetch-deps.ps1` no mesmo sistema:

- **Windows**: `build-installer.ps1` (MSI e Setup.exe) e `build-msix.ps1` (Store), descritos acima.
- **Linux**: `pwsh scripts/build-deb.ps1` (com `-Maintainer "Nome <email>"` ou a variável `MED_DEB_MAINTAINER`; no CI, a variável do repositório de mesmo nome) gera `artifacts/linux/meu-editor-de-video_<versão>_amd64.deb`. Layout: pasta da publicação em `/opt/meu-editor-de-video/`, script `/usr/bin/meu-editor-de-video`, `.desktop` com nome e comentário em seis idiomas, tipo MIME `application/x-meu-editor-de-video` (`*.med`, subclasse de `application/zip`), ícones hicolor 256 e 64 e `copyright` no formato do Debian. `DEBIAN/` tem `control`, `md5sums`, `postinst` e `postrm` (atualizam os bancos de menu, MIME e ícones). A lista `Depends` fica no topo do script e deve acompanhar `DEPENDENCIAS.md`. Usa `dpkg-deb --root-owner-group` quando existe; sem ele, um gravador próprio (arquivo `ar` + `tar` GNU de `System.Formats.Tar`, root:root, modos 0755/0644) produz o mesmo layout e roda também no Windows.
- **CI**: `.github/workflows/build.yml` roda `fetch-deps -Strict`, compila e testa em `windows-latest` e `ubuntu-22.04` e, nos envios para `main`, publica o instalador e o `.deb` como artefatos.
- `scripts/offline-check.ps1` roda nos dois sistemas (Windows: `Get-NetTCPConnection`; Linux: `ss -tunap`).

---

### Preferências no registro

`IUserPreferencesStore` (Core) é implementado por `Infrastructure/Settings/RegistryPreferencesStore.cs` em `HKCU\Software\Meu Editor de Vídeo`: `Name`, `Language`, `ThemeColor` (`Dark`/`Light`/`System`), `CheckForNewVersions` (DWORD 0/1) e `LastCheck` (data ISO 8601). `JsonSettingsService` lê o registro ao iniciar (prevalece sobre o `settings.json`), completa o que faltar na primeira execução (idioma do Windows, tema atual, `CheckForNewVersions = 1` e `LastCheck` = agora) e, em `SaveAsync`, grava só as preferências que mudaram. Os testes usam um repositório falso (`JsonSettingsServiceTests`).

### Janela de boas-vindas

`App.StartAsync` lê as preferências (`IUserPreferencesStore.Read`: registro no Windows, arquivo JSON nos demais) **antes** de montar o host, porque o `JsonSettingsService` completa os valores que faltam. Se `UserPreferences.IsComplete` for falso (algum de `Name`, `Language`, `ThemeColor`, `CheckForNewVersions` ou `LastCheck` ausente ou vazio), `AskPreferencesAsync` mostra `Views/Dialogs/WelcomeWindow` antes da janela principal (com `ShutdownMode` explícito enquanto ela está aberta). A janela só fecha por **Salvar as preferências**, com todos os campos preenchidos; grava os cinco valores no repositório de preferências (`LastCheck` = agora) e atualiza o `ISettingsService`. Se o idioma escolhido for diferente do carregado, o programa reinicia (`--aguardar-processo=<pid>`).

### Idiomas e tradução

- O texto de origem da interface é o português do Brasil escrito no código e no AXAML. Não há chaves de recurso por idioma: o texto em pt-BR é a chave.
- `scripts/extract-strings.py` extrai os textos visíveis (AXAML, incluindo `ToolTip.Tip` e `Watermark`, literais C# e catálogos) para `resources/i18n/origem.json`.
- Cada idioma tem `resources/i18n/<código>.tsv` com linhas `id⇥tradução`; o id são os 8 primeiros hexadecimais do SHA-256 do texto de origem em UTF-8 (`Translator.IdOf`). `\n`, `\t` e `\\` são escapados. Texto sem linha fica em pt-BR. `src/AppContent.props` copia a pasta para `i18n\` na saída.
- `Presentation/Localization/Translator.cs`: `T(texto)` procura a tradução exata, depois sem espaços nas pontas, depois em modelos com `{0}` (os valores capturados também são traduzidos, por exemplo "clipes"), depois linha a linha e no formato "Rótulo: valor". `F(formato, args)` traduz o formato antes de formatar.
- `Desktop/Localization/LocalizationHook.cs`: manipuladores de classe do Avalonia (`Loaded`, abertura de menus e abas) traduzem `TextBlock.Text`, `Content`, `Header`, `ToolTip.Tip`, `Window.Title` e `AutomationProperties.Name/HelpText` com `SetCurrentValue`, inclusive valores que mudam depois por binding. As mensagens de `IDialogService` passam por `Translator.T`/`F`.
- **Ao criar ou mudar um texto visível**: rode `python scripts/extract-strings.py` e acrescente a tradução nos cinco `.tsv`. `TranslatorTests.Arquivos_de_traducao_correspondem_a_origem` confere que cada id existe na origem e que os marcadores `{n}` são os mesmos.
- O manual tem um arquivo por idioma (`documentation/MANUAL_DO_USUARIO.<código>.md`); `HelpWindow.ManualPathFor` escolhe o do idioma atual e recai no pt-BR.

## Como estender

### Novo efeito ou nova transição

**Efeito de imagem** (ex.: "Sépia suave"):

1. Adicione a constante e a definição em `src/MeuEditorDeVideo.Domain/Effects/EffectCatalog.cs`: tipo estável (ex.: `fx.sepiaSoft`), nome, descrição, categoria e parâmetros (`EffectParameter` com faixa e padrão). O tipo é gravado no `.med`, então não o mude depois de publicado.
2. Parâmetros `Slider` já podem ser animados por keyframes (botão ◇ no inspetor) sem código extra: o `EffectProcessor` recebe o efeito com os valores do instante. Para um slider que **não** deve animar (valor discreto, como uma semente), crie o parâmetro com `{ Animatable = false }`. Veja [Keyframes de parâmetros de efeito](#keyframes-de-parâmetros-de-efeito).
3. Adicione o `case` em `src/MeuEditorDeVideo.ImageEngine/Effects/EffectProcessor.cs` (`switch (e.Type)`). Use `Value(e, "chave")` para ler os parâmetros. Se o efeito for neutro com os valores padrão, `IsNeutral` pula o processamento.
4. Se o efeito afetar o canal alfa, marque `alpha = true` no `case`.
5. Testes: acrescente casos em `tests/MeuEditorDeVideo.UnitTests/Visual/EffectCatalogTests.cs` e `EffectProcessorTests.cs`.
6. A interface monta o painel a partir do catálogo. Confira em `ViewModels/Inspector/ClipInspectorViewModel.cs` se a categoria precisa de algum ajuste.
7. Efeitos animados ou aleatórios (família `vfx.*`): o `case` fica em `VideoFx.Apply` (partes em `VideoFx.Cinema/Ambiente/Estilos.cs`). Use só o tempo do clipe (`ctx.ClipTime`) e o parâmetro `seed` (0–999, entra no `Hash`) para sortear, nunca `Random` nem relógio: assim a prévia e a exportação dão o mesmo quadro. Marque a `Family` da definição (`EffectFamilies`), crie predefinições na categoria de mesmo nome em `VideoEffectPresets` e gere as miniaturas (`MED_GERAR_MINIATURAS=1`). Estilos que deixam o quadro transparente avisam em `VideoFx.MakesTransparent`.

**Efeito de áudio**: constante `audio.*` no catálogo e processamento em `src/MeuEditorDeVideo.AudioEngine/Dsp/AudioProcessors.cs`.

**Efeito de IA**: use `ai.*` e a categoria `Ai`. Ele é executado pelo `IAiFrameProcessor` (`AIEngine/Vision/AiFrameProcessor.cs`). Veja [Inteligência artificial](#inteligência-artificial).

**Transição**:

1. Adicione o valor em `TransitionKind` (`src/MeuEditorDeVideo.Domain/Model/Visual.cs`). Valores não devem ser removidos nem renumerados se já foram gravados em projetos.
2. Implemente a máscara em `src/MeuEditorDeVideo.RenderingEngine/TransitionMasks.cs` (`switch` sobre o tipo, com progresso `p` e coordenadas `u`, `v`).
3. Se a transição mudar a aparência de texto ou a ordem de composição, confira `TimelineEvaluator`.
4. Teste em `tests/MeuEditorDeVideo.UnitTests/Visual/` e no motor de render.

### Novo modelo de exportação (template JSON)

1. Crie `resources/templates/export/EXPnnn.json` com um `id` **único** (os embutidos usam `EXP001` a `EXP012`).
2. Campos: `id`, `name`, `description` e `settings` (um `ExportSettings` em camelCase, com enums como texto: `"container": "Mp4"`, `"videoCodec": "H264"`, `"encoder": "Auto"`, `"rateControl": "Vbr"`, `"audioCodec": "Aac"`...). Campos não informados assumem o padrão do `ExportSettings`.
3. Ao compilar, o arquivo é copiado para `templates\export\`. Um modelo do usuário com o mesmo `id` substitui o embutido (`JsonExportTemplateStore`).
4. Testes: `tests/MeuEditorDeVideo.UnitTests/Export/ExportTemplateStoreTests.cs` e `ExportFormatsTests.cs` (valida as configurações contra as regras de `ExportFormats.Validate`).

### Novo modelo de IA no catálogo

1. Obtenha o arquivo de uma origem permitida (`huggingface.co` ou `github.com`), **em HTTPS**, em uma URL fixada num commit.
2. Calcule o SHA-256 e o tamanho em bytes do arquivo.
3. Adicione a entrada em `resources/ai-models/modelos.json`: `id`, `file`, `name`, `version`, `source`, `capability`, `purpose`, `features`, `license`, `licenseFile`, `memoryMb`, `gpu`, `parameters`, `dependsOn`, `url`, `sha256`, `sizeBytes`. Se o modelo tiver vários arquivos, `file`/`url` apontam o principal e `extraFiles` lista os demais (`file`, `url`, `sha256`, `sizeBytes`, cada um fixado no mesmo commit).
4. Coloque o texto da licença em `resources/ai-models/licencas/{licenseFile}`.
5. Se a capacidade for nova: adicione o valor em `ModelCapability` (`Core/AI/AiContracts.cs`), implemente o serviço em `AIEngine` (com `ModelSessionHolder<T>` para sessão ONNX, se for ONNX), registre-o em `AiEngineServiceCollectionExtensions.AddAiEngine` e ligue-o ao recurso na UI.
6. `ModelCatalogTests.Catalogo_do_repositorio_e_valido_e_tem_licencas` valida o catálogo do repositório.
7. Atualize [DEPENDENCIAS.md](DEPENDENCIAS.md) (modelos) e [MODELOS_IA.md](MODELOS_IA.md) (tabela e recursos), e regere `THIRD-PARTY-NOTICES.txt` com `scripts/generate-notices.ps1` se a licença exigir.

### Novo atalho

1. Adicione a constante do id em `ShortcutCatalog` (`src/MeuEditorDeVideo.Presentation/Services/ShortcutService.cs`), no padrão `área.ação` (ex.: `linha.dividir`).
2. Adicione um `ShortcutAction(id, "Rótulo", "Categoria", "Combinação padrão")` em `ShortcutCatalog.All`.
3. Trate a ação onde ela é disparada: `Views/EditorView.axaml.cs` (`switch` sobre `Shortcuts?.Find(...)`) ou `Controls/TimelineControl.cs`, se for de linha do tempo.
4. Não renomeie ids existentes: eles são gravados em `settings.json`.
5. Testes: `tests/MeuEditorDeVideo.UnitTests/Application/ShortcutServiceTests.cs`.

### Nova migração do formato .med

Use quando uma mudança no modelo **não** puder ser absorvida por campos opcionais com valor neutro.

1. Em `src/MeuEditorDeVideo.ProjectEngine/Format/MedMigrations.cs`, crie `Migration{X}_{Y}To{X}_{Z}` implementando `IMedMigration` (`From`, `To`, `Migrate(JsonObject project)`). A migração recebe o JSON **bruto**, antes da desserialização, então pode renomear e reestruturar campos sem depender das classes atuais.
2. Adicione a migração em `MedMigrator.Default` e atualize `MedMigrator.Current` para a nova versão.
   - Mudança incompatível (campo removido ou com significado diferente): aumente o **major**. Versões antigas recusam o arquivo com `MED-1003`.
   - Mudança compatível (campo novo com padrão neutro): aumente o **minor**. Versões antigas abrem com aviso.
3. A cadeia precisa ser contínua: `Migrate` exige uma migração com `From` igual à versão de cada passo até `Current`.
4. Os testes de formato estão em `tests/MeuEditorDeVideo.UnitTests/ProjectEngine/MedProjectStoreTests.cs`. Acrescente um `.med` de versão antiga (gerado antes da mudança) e confira abertura, migração e aviso.
5. Lembre que `ProjectService` cria uma cópia de segurança antes de sobrescrever um projeto migrado.

Regra geral para o modelo: campos novos em `Domain` precisam de valor padrão. Sem isso, arquivos antigos não carregam.

### Recurso que depende do sistema operacional

O programa roda no Windows e no Linux com uma única base de código. Um recurso que precisa de API do sistema segue o padrão de `IScreenRecorder` (`MediaEngine/Recording/ScreenRecorderFactory`), `ISpeechSynthesisService` (`AudioEngine`, `AddAudioEngine`) e `IUserPreferencesStore` (`Infrastructure/Settings/UserPreferencesStoreFactory`).

1. Defina a interface no `Core` (ou no motor, se só ele a usa), com um modo de dizer que o recurso está indisponível (`IsAvailable`, motivo ou mensagem pt-BR traduzida) em vez de lançar exceção no sistema sem suporte.
2. Escreva uma implementação por sistema (`Windows…`, `Linux…`) no mesmo projeto `net10.0`. Chamadas exclusivas de um sistema ficam atrás de `OperatingSystem.IsWindows()`/`IsLinux()` ou de `[SupportedOSPlatform]`: o analisador CA1416 (erro, por causa de `TreatWarningsAsErrors`) aponta o que faltar.
3. Escolha a implementação no registro de DI do motor (método `Add…`) ou numa fábrica, por `OperatingSystem.Is…()`. Não crie projetos por sistema.
4. Pacotes com bibliotecas nativas diferentes por sistema entram com `Condition="'$(MedPlataforma)' == '…'"` no `.csproj` e em `Directory.Packages.props`. Para conferir a restauração de outro sistema, use `-p:MedPlataforma=linux` numa cópia, fora do `obj/` do repositório.
5. Bibliotecas nativas baixadas (como o FFmpeg) vão em `scripts/deps.lock.json` com `platforms` e SHA-256; a cópia para a saída fica em `src/AppContent.props`. Rode `scripts/generate-notices.ps1` e atualize a lista `Depends` de `scripts/build-deb.ps1` e `DEPENDENCIAS.md` se a biblioteca precisar de pacotes do sistema no Linux.
6. Textos novos passam pelo `scripts/extract-strings.py` com as cinco traduções; diferenças visíveis por sistema vão para os seis manuais, nas mesmas linhas (`ManualKnowledgeBaseTests`).
7. O CI (`.github/workflows/build.yml`) roda a suíte em win-x64 e linux-x64. Testes que só fazem sentido num sistema usam um atributo com `Skip` condicional (como os que definem `Skip = "Só no Windows."`) ou ramificam por `OperatingSystem.Is…()`.

---

### Pacotes de idioma instaláveis

O usuário instala outros idiomas em Configurações › Geral › Instalar um novo idioma: a janela lê o `index.json` de `https://meueditordevideos.aplicativoia.online/languages/` (`HttpLanguageCatalog`, em `ModelDownloads`, o único assembly com rede), baixa o `.zip` escolhido pelo `IModelDownloader` (tamanho e SHA-256 do índice), `LanguagePackInstaller` valida o conteúdo contra o `manifest.json` e o instala em `idiomas\<código>` dos dados do usuário, e o programa passa a usá-lo (reinicia no idioma novo). O pacote tem `manifest.json`, `strings.tsv` (formato dos `resources/i18n/<idioma>.tsv`) e o manual traduzido. O formato, as regras de segurança, o gerador (`scripts/build-language-pack.py`, a partir de `resources/languages/<código>/`) e os testes estão em `PACOTES_DE_IDIOMA.md`. Texto de interface novo precisa da tradução também nos `strings.tsv` dos pacotes (senão fica em português do Brasil).

### Novo acessório 2D (efeito "Acessórios no rosto", `ai.accessory`)

O efeito prende um SVG aos pontos do Face Mesh (478 pontos, `FaceLandmarkService`) e o acompanha quadro a quadro. Só o maior rosto é detectado (o detector devolve um rosto por quadro), por isso não há o parâmetro "qual rosto".

1. Desenhe o SVG em `resources/accessories/<id>.svg` (próprio, GPL-3.0-or-later, com o comentário `Autoria: Meu Editor de Vídeo, GPL-3.0-or-later`; nada de arquivos baixados sem licença registrada). `width`/`height` e `viewBox` iguais; a **largura inteira** do desenho corresponde à medida do rosto da âncora × `WidthFactor`, e a fração `PivotY` da altura fica sobre o ponto da âncora. O arquivo é embutido na `AIEngine` (`LogicalName` `accessories/<id>.svg`) e lido por `AccessorySvgs` (rasterizado por faixa de 16 px de largura, com cache).
2. Acrescente a entrada **ao final** de `AccessoryCatalog.All` (`Domain/Effects/AccessoryCatalog.cs`): id estável, nome pt-BR, âncora (`AccessoryAnchor`: olhos, topo da cabeça, testa, bigode, barba, nariz, máscara de olhos), categoria, fator de largura e pivô. O valor gravado no `.med` é o **índice** na lista (parâmetro `accessory`): nunca reordene nem remova; ids também nunca mudam. `AccessoryCatalogTests` trava ids e ordem em `acessorios-persistidos.txt` (`MED_ATUALIZAR_IDENTIFICADORES=1` só para acrescentar).
3. Registre em `resources/accessories/indice.json` e uma linha em `resources/accessories/CREDITOS_ACESSORIOS.md` (id, autor, licença, origem); `scripts/generate-notices.ps1` copia a tabela para o `THIRD-PARTY-NOTICES.txt` (seção 4.1) — rode-o depois de mudar a tabela. O teste confere catálogo, índice, SVGs e créditos.
4. A geometria fica em `AIEngine/Vision/AccessoryAnchors.cs` (pontos → posição, escala e giro; testada sem imagem) e a suavização temporal em `AccessorySmoother` (média exponencial que segura o tremor e segue movimentos largos; reinicia em saltos de tempo). `AccessoryRenderer` desenha e compõe. Sem rosto no quadro, nada é desenhado.
5. A galeria da interface (`AccessoryGallery`, miniatura = o SVG sobre fundo neutro) sai do catálogo; `ai.accessory` consta em `resources/previews/sem-miniatura.txt`.

### Âncora de elementos ao rosto e stickers 2D (Fase 8)

Um clipe visual de camada superior (texto, imagem, forma, figurinha, legenda) acompanha um ponto do rosto de um vídeo de uma trilha abaixo. É o irmão do "Seguir movimento" (`TrackerLink`), com a mesma ideia: a avaliação é uma função pura do instante, então prévia e exportação dão o mesmo resultado e o cache de quadros (por tempo) continua valendo.

- **Modelo (`Domain/Model/FaceAnchor.cs`).** `FaceAnchorPoint` (EyesCenter, LeftEye, RightEye, Nose, Mouth, Forehead, Chin, LeftCheek, RightCheek; "esquerdo/direito" = lados da TELA; nomes gravados no `.med`, só acrescente ao final e acrescente em `identificadores-persistidos.txt`). `FaceSample` (tempo de origem, achou, tamanho = distância entre os cantos externos dos olhos em fração da largura, inclinação em graus, 9 pontos x,y normalizados). `FaceTrack` fica no clipe de **vídeo** (`Clip.FaceTrack`) e serve a vários elementos: o rosto é detectado uma vez. `FaceLink` fica no elemento (`Clip.FaceLink`): clipe de origem, ponto, `OffsetX/OffsetY` (px do projeto no tamanho de referência), `FollowScale`, `FollowRotation`, `Smoothing` (0 a 1) e `ReferenceTime`. Ancorar ao rosto e "Seguir movimento" são exclusivos (um solta o outro).
- **Medição (`AIEngine/Vision/FaceAnchorService.cs`, contrato `Core/AI/FaceAnchorContracts.cs`).** Decodifica o trecho de origem usado pelo clipe (mais 0,5 s de folga) a cada 1/15 s, chama `IFaceLandmarkService.Detect` (o mesmo Face Mesh do Retocar, com cache de quadros) e converte os 478 pontos em `FaceSample` (`FaceAnchorSampling.From`, índices do MediaPipe: olhos 33/133/263/362, nariz 1, boca 13/14, testa 10/9, queixo 152, bochechas 205/425). Só o rosto principal que o `FaceLandmarkService` localiza é medido. Imagem parada = uma amostra. Tudo local; nada é enviado.
- **Geometria (`Domain/Editing/FaceAnchorMath.cs`, testada sem imagem).** `PoseAt` interpola as amostras e suaviza com média de 5 instantes numa janela de até 0,4 s × `Smoothing` (sem estado: acesso aleatório igual em prévia e exportação). `Resolve` devolve posição (centro do elemento no ponto, mais o deslocamento girado e escalado pelo rosto, somada à posição própria do clipe), escala (tamanho do rosto agora ÷ tamanho na referência, incluindo o zoom do clipe de vídeo) e giro (inclinação agora − inclinação na referência). **Regra sem rosto:** no quadro sem rosto o elemento mantém a última posição por `HoldSeconds` = 0,5 s e depois some; se o rosto volta, reaparece (duas amostras seguidas com rosto sempre interpolam). Sem análise ou sem o clipe de origem, o elemento fica como está.
- **Avaliador.** `TimelineEvaluator.Layer` aplica o resultado depois do `MotionLink`; `Visible = false` devolve nenhuma camada.
- **Comandos (`Domain/Editing/FaceAnchorCommands.cs`).** `AnchorToFaceCommand` (valida origem com imagem em trilha abaixo, suavização de 0 a 1 e deslocamento finito; `Track` opcional grava a medida no vídeo na mesma entrada do histórico; `Merge` coalesce ajustes) e `ClearFaceAnchorCommand` (solta; com `ClearTrack` apaga a medida se nenhum outro elemento a usa). Mensagens de recusa em pt-BR (`EditRejectedException`).
- **Interface.** Aba Composição › "Ancorar ao rosto" (`CompositionInspectorViewModel.FaceAnchor.cs`): vídeo, ponto, deslocamentos, suavização, escala, inclinação, Ancorar, Refazer análise, Soltar, Limpar análise, estado ("Rosto encontrado", "Sem rosto neste quadro", "Modelo de pontos do rosto não instalado") e o mesmo botão de instalar o Face Mesh do Retocar (`facemesh-v2`).
- **Stickers.** 14 SVG próprios em `resources/stickers-svg/` (`indice.json`, `CREDITOS_STICKERS.md`, avisos em `THIRD-PARTY-NOTICES.txt` seção 4.2 por `scripts/generate-notices.ps1`), embutidos na `Presentation` (`StickerSvgs`) e listados em `StickerCatalog` (ids estáveis, travados em `stickers-persistidos.txt`). A aba Elementos grava o SVG em `<dados do usuário>/stickers`, importa na categoria "Stickers" e insere no cursor (`GraphicsLibraryViewModel.AddStickerCommand`); o botão "Ancorar ao rosto ou rastreio…" abre a aba Composição com o sticker selecionado.

**Como estender:** (1) novo ponto do rosto: acrescente ao **final** de `FaceAnchorPoint`, o cálculo em `FaceAnchorSampling.From` (na mesma ordem do enum), o rótulo em `FacePoints` e `identificadores-persistidos.txt`; amostras antigas não têm o ponto novo, então peça "Refazer análise" (ou trate o tamanho da lista em `Blend`). (2) Novo sticker: SVG próprio em `resources/stickers-svg/<id>.svg` com o comentário de autoria, entrada **ao final** de `StickerCatalog.All`, linhas em `indice.json` e `CREDITOS_STICKERS.md`, o id em `stickers-persistidos.txt`, e `generate-notices.ps1` para os avisos; `StickerTests` confere tudo. (3) Mudou a forma do `FaceTrack`/`FaceLink`: migração em `MedMigrations.cs` e nova fixture.

### Miniaturas das galerias (Filtros, Efeitos, Cor)

As miniaturas de `EffectPreviews.Get(chave)` (efeito do catálogo, `preset:<id>`, `flt:<id>`, `vfx:<id>`) vêm de `resources/previews/*.jpg`, embutidas na `Presentation` (`LogicalName` `previews/<chave>.jpg`, nome por `EffectPreviews.ResourceName`). Cada JPEG (160×100) é um quadro de vídeo real passado pelo `EffectProcessor` com os mesmos parâmetros de demonstração das miniaturas sintéticas; se faltar o arquivo, a miniatura sintética é gerada em código. Para regenerar depois de criar ou alterar um efeito, filtro ou predefinição (precisa de `depsfmpeg` e de uma pasta com `Praia.mp4`, `Leitura.mp4`, `Casa.mp4` e `Floresta Amazônica.mp4`):

```powershell
$env:MED_GERAR_MINIATURAS = '1'; $env:MED_VIDEOS_DEMO = 'C:\Videos\Demo'
dotnet test tests/MeuEditorDeVideo.IntegrationTests --filter "FullyQualifiedName~GeradorDeMiniaturas"
```

`resources/previews/sem-miniatura.txt` lista as chaves que ficaram com a miniatura sintética (dependem de modelo de IA, de outra mídia ou de animação no tempo). Nada disso toca no `.med`.

## Diferenças em relação ao plano

Comparação com `ESPECIFICACAO_TECNICA_E_FUNCIONAL.md` e `documentation/PLANO_DE_IMPLANTACAO.md`. A implementação atual segue o código, não o plano.

| Tema | Plano / especificação | Implementado | Observação |
|---|---|---|---|
| Composição | Compositor em Direct3D 11 com shaders HLSL (Vortice.Windows). Pipeline duplo GPU/CPU (plano, risco L9). | Compositor **só em CPU** (`RenderingEngine/CpuCompositor.cs`). O plano já previa o CPU como fallback. | Vortice.Windows não está em nenhum `.csproj` nem em `Directory.Packages.props`. |
| Exibição | Superfície D3D11 compartilhada exibida por `D3DImage` (D3D9Ex); `WriteableBitmap` como fallback. | `WriteableBitmap` (`Presentation/ViewModels/Preview/PreviewViewModel.cs`). | Nenhum uso de `D3DImage`. |
| Texto | DirectWrite/Direct2D via Vortice, renderizado na GPU. | Texto rasterizado na CPU com SkiaSharp e HarfBuzz (`ImageEngine/Text/TextRasterizer.cs`). | Sem interop com DirectWrite. |
| Uso de D3D11 | Composição, texto e exibição. | Só **decodificação** por D3D11VA no FFmpeg (`MediaEngine/Native/StreamDecoder.cs`, `HardwareProbe.cs`). Efeitos de IA usam DirectML (ONNX). | |
| FFmpeg | 7.x, build GPL v3, shared. | FFmpeg **9.0.2** `full_build shared` (GPL), via FFmpeg.AutoGen 9.0.1.1. Versão fixada em `scripts/deps.lock.json`. | DEPENDENCIAS.md está consistente com o lock. |
| Filtros de áudio | Filtros do FFmpeg: `loudnorm`, `acompressor`, `equalizer`, `silencedetect`, `afftdn`. | **Não usados.** DSP próprio em `AudioEngine/Dsp/`. Loudness BS.1770-4 próprio (`Dsp/AudioAnalysis.cs`). | FFmpeg é usado só para decodificar e codificar. |
| Visão computacional | OpenCV 4.x para estabilização, rastreamento, detecção de cenas e refino de bordas. | OpenCvSharp4 usado em rastreamento (CSRT/correspondência de modelo), estabilização e refino de bordas. Detecção de cenas com TransNetV2 ou histogramas. | Rastreamento "Tracker Nano/ViT" do plano não aparece no código. |
| Modelos de IA | Segmentação: MediaPipe ou BiRefNet. Ruído: DeepFilterNet. Isolamento de voz: Demucs. Imagem: Real-ESRGAN. Silêncio: Silero VAD. Cenas: TransNetV2. | Catálogo: **MODNet** (segmentação, incluído), **GTCRN** (voz), **Silero VAD**, **TransNetV2**, **Swin2SR** (imagem) e **Whisper large-v3 turbo** (fala). | Não há DeepFilterNet, Demucs, Real-ESRGAN, MediaPipe nem BiRefNet. |
| Fala | Whisper como "local", e a especificação diz que ONNX Runtime deve ser usado sempre que houver modelo compatível. | Whisper via **whisper.cpp** (GGML, Whisper.net), na CPU. Demais modelos em ONNX. | Diferença em relação à regra de ONNX da especificação. |
| Rede | Especificação e plano: aplicativo sem rede (RNF003, RF169). | Há um downloader de modelos **explícito**, isolado em `ModelDownloads`, só ativo por ação do usuário. A IA na nuvem (`CloudAIEngine`) é opcional, vem desligada e exige consentimento a cada envio. | Exceções documentadas em `PrivacyTests.cs`. |
| Formato .med | Contêiner com `thumbnails/`, `proxies/`, `subtitles/`, `effects/`, `transitions/`, `lut/`, `preview/` (spec. 9.1). | Só `manifest.json`, `project.json` e `media/` (com subpastas `videos`, `audios`, `images`, `graphics`). Miniaturas e proxies são cache local. | Manifesto e integridade seguem a especificação (9.2). |
| Mídia de sequência | Não especificado no trecho de 9.1. | Sequências de imagens não podem ser empacotadas (`MedErrors.SequencePackagingUnsupported`). | Decisão de implementação. |
| Layout 2,5D | Plano (F9): "camadas 2,5D" com perspectiva e câmera virtual. | Implementado no `CpuCompositor` (rotação X/Y, profundidade, câmera virtual em larguras do quadro). | Conforme o plano. |
| CI | Plano: integração com FFmpeg real e Direct3D WARP no CI. | CI roda build e testes em `windows-latest`, com FFmpeg real, sem WARP e sem modelos de IA. | Testes de IA são ignorados no CI. |

---

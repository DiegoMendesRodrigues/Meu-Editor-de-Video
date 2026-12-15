[English](README.md) | **Português (Brasil)**

<p align="center">
  <a href="https://learn.microsoft.com/dotnet/csharp/"><img alt="C#" src="https://img.shields.io/badge/C%23-14-68217A?style=for-the-badge&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI+PHBhdGggZmlsbD0iI2ZmZiIgZD0iTTEyIDEgMi41IDYuNXYxMUwxMiAyM2w5LjUtNS41di0xMXoiLz48dGV4dCB4PSIxMiIgeT0iMTUuNSIgZm9udC1mYW1pbHk9IkFyaWFsLHNhbnMtc2VyaWYiIGZvbnQtc2l6ZT0iOC41IiBmb250LXdlaWdodD0iNzAwIiB0ZXh0LWFuY2hvcj0ibWlkZGxlIiBmaWxsPSIjNjgyMTdBIj5DIzwvdGV4dD48L3N2Zz4=&logoColor=white"></a>
  <a href="https://dotnet.microsoft.com/"><img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"></a>
  <a href="#instalação"><img alt="Windows e Linux" src="https://img.shields.io/badge/Windows%20%C2%B7%20Linux-plataformas-444?style=for-the-badge"></a>
  <a href="https://avaloniaui.net/"><img alt="Avalonia" src="https://img.shields.io/badge/Avalonia-Fluent-0C54C2?style=for-the-badge"></a>
  <a href="https://ffmpeg.org/"><img alt="FFmpeg 9" src="https://img.shields.io/badge/FFmpeg-9-007808?style=for-the-badge&logo=ffmpeg&logoColor=white"></a>
  <a href="https://github.com/naudio/NAudio"><img alt="NAudio 2.2" src="https://img.shields.io/badge/NAudio-2.2-E65100?style=for-the-badge&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI+PHBhdGggZmlsbD0iI2ZmZiIgZD0iTTMgOXY2aDRsNSA1VjRMNyA5em0xMy41IDNBNC41IDQuNSAwIDAgMCAxNCA4djhhNC41IDQuNSAwIDAgMCAyLjUtNHpNMTQgMy4ydjIuMWE3IDcgMCAwIDEgMCAxMy40djIuMWE5IDkgMCAwIDAgMC0xNy42eiIvPjwvc3ZnPg==&logoColor=white"></a>
  <a href="https://github.com/shimat/opencvsharp"><img alt="OpenCvSharp 4.13" src="https://img.shields.io/badge/OpenCvSharp-4.13-5C3EE8?style=for-the-badge&logo=opencv&logoColor=white"></a>
  <a href="https://onnxruntime.ai/"><img alt="ONNX Runtime 1.24" src="https://img.shields.io/badge/ONNX%20Runtime-1.24-005CED?style=for-the-badge&logo=onnx&logoColor=white"></a>
  <a href="https://github.com/microsoft/onnxruntime-genai"><img alt="ONNX Runtime GenAI 0.14" src="https://img.shields.io/badge/ONNX%20Runtime%20GenAI-0.14-005CED?style=for-the-badge&logo=onnx&logoColor=white"></a>
  <a href="https://github.com/ZHKKKe/MODNet"><img alt="MODNet" src="https://img.shields.io/badge/MODNet-matting-0A7E8C?style=for-the-badge&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI+PHBhdGggZmlsbD0iI2ZmZiIgZD0iTTEyIDEyYTUgNSAwIDEgMCAwLTEwIDUgNSAwIDAgMCAwIDEwem0wIDJjLTQuNCAwLTkgMi4yLTkgNXYzaDE4di0zYzAtMi44LTQuNi01LTktNXoiLz48L3N2Zz4=&logoColor=white"></a>
  <a href="CODE_OF_CONDUCT.md"><img alt="Contributor Covenant 3.0" src="https://img.shields.io/badge/Contributor%20Covenant-3.0-5E0D73?style=for-the-badge&logo=contributorcovenant&logoColor=white"></a>
</p>

# Meu Editor de Vídeo

Editor de vídeo não linear para **Windows 11 (64 bits)**, **Linux (64 bits)**, feito a partir de uma única
base de código, com interface e manual em **seis idiomas** e processamento local por padrão, inclusive a inteligência
artificial: nenhum vídeo, áudio, imagem ou texto sai do computador. Uma **IA na nuvem opcional** (Central de IA, desligada por
padrão) pode enviar conteúdo a provedores de IA que você escolher, com a sua própria chave de API, só depois de você confirmar
cada envio (veja a [política de privacidade](POLITICA_DE_PRIVACIDADE.md)).

Versão **1.5.0**.

## Instalação

| Sistema | Pacote | Requisitos |
|---|---|---|
| Windows | `Setup.exe` (recomendado) ou `.msi` | Windows 11 64 bits (x64) |
| Linux | `.deb`: `sudo apt install ./meu-editor-de-video_<versão>_amd64.deb` | Debian 12+, MX Linux, Ubuntu 22.04+, Linux Mint, Pop!_OS, Zorin OS, x64 |
| Linux | `.rpm`: `sudo dnf install ./meu-editor-de-video-<versão>-1.x86_64.rpm` | Fedora, x64 |
| Linux | `.pkg.tar.zst`: `sudo pacman -U ./meu-editor-de-video-<versão>-1-x86_64.pkg.tar.zst` | Arch Linux, Manjaro, EndeavourOS, x64 |

Passo a passo, instalação silenciosa, desinstalação e o ambiente de desenvolvimento em cada sistema:
[`INSTALL.pt-BR.md`](INSTALL.pt-BR.md). Os limites que dependem do sistema (Wayland)
estão em [Observações por sistema](#observações-por-sistema).

## Documentação

- **Instalação** (usuário final e ambiente de desenvolvimento): [`INSTALL.pt-BR.md`](INSTALL.pt-BR.md)
- Manual do usuário: [`documentation/MANUAL_DO_USUARIO.md`](documentation/MANUAL_DO_USUARIO.md) (também em
  **Ajuda › Manual do usuário**, F1; versões em [inglês](documentation/MANUAL_DO_USUARIO.en.md),
  [espanhol](documentation/MANUAL_DO_USUARIO.es.md), [francês](documentation/MANUAL_DO_USUARIO.fr.md),
  [alemão](documentation/MANUAL_DO_USUARIO.de.md) e [português de Portugal](documentation/MANUAL_DO_USUARIO.pt-PT.md))
- Documentação técnica: [`documentation/DOCUMENTACAO_TECNICA.md`](documentation/DOCUMENTACAO_TECNICA.md)
- Instalador e assinatura de código: [`documentation/INSTALADOR.md`](documentation/INSTALADOR.md)
- Publicação na Microsoft Store: [`documentation/MICROSOFT_STORE.md`](documentation/MICROSOFT_STORE.md)
- Modelos de IA: [`documentation/MODELOS_IA.md`](documentation/MODELOS_IA.md)
- Homologação (CA001–CA024): [`documentation/HOMOLOGACAO.md`](documentation/HOMOLOGACAO.md)
- Dependências e licenças: [`documentation/DEPENDENCIAS.md`](documentation/DEPENDENCIAS.md) e
  [`THIRD-PARTY-NOTICES.txt`](THIRD-PARTY-NOTICES.txt)
- Política de privacidade: [`POLITICA_DE_PRIVACIDADE.md`](POLITICA_DE_PRIVACIDADE.md)
- Especificação: [`ESPECIFICACAO_TECNICA_E_FUNCIONAL.zip`](ESPECIFICACAO_TECNICA_E_FUNCIONAL.zip)

## Funcionalidades

### Interface e idiomas

- Interface e manual em **alemão, espanhol, francês, inglês, português (Brasil) e português (Portugal)**. Na primeira
  execução, a janela de **boas-vindas** pede nome, idioma, tema e se o programa deve verificar atualizações; trocar o
  idioma reinicia o programa nele.
- Abre direto no editor, com um projeto vazio; o menu **Arquivo** lista os cinco projetos recentes.
- Barra de título própria, temas **Claro**, **Escuro** e **Igual ao sistema**, biblioteca em abas e painel
  **Propriedades** em altura total  No canto inferior direito, atalhos de um clique para o **Manual do usuário** e o
  **Assistente virtual**.
- **Visualizar**: modos de layout (Padrão, Linha do tempo, Vídeo), qualidade da reprodução, zoom do monitor (Ajuste a
  400%), reprodução em loop e régua em pixels.
- Atalhos de teclado configuráveis, com aviso de conflito.
- Os diálogos cabem na área útil de telas pequenas: encolhem, o conteúdo rola e os botões ficam sempre à vista.
- Acessibilidade: nomes para leitores de tela (UI Automation, AT-SPI) em controles, listas e grades.

### Mídia e projetos

- Importa vídeo (MP4, MOV, MKV, WebM, AVI, MXF e outros), áudio (MP3, WAV, AAC, FLAC, Opus e outros), imagem (JPG, PNG,
  WebP, TIFF, **SVG** e outros), GIF animado e sequência de imagens numeradas.
- **Proxies** de 540p para pré-visualizar vídeos pesados; a exportação usa sempre o original.
- Projetos `.med` vinculados ou com as mídias **empacotadas**, gravação atômica com verificação SHA-256, **salvamento
  automático** e recuperação após travamento, cópias de segurança e localização de mídias ausentes.
- **Pacotes locais** (`.medpack`) de figurinhas, títulos e modelos de projeto, com o pacote **Básico** de 40
  figurinhas incluído.

### Linha do tempo

- Várias trilhas de vídeo, áudio, texto, imagem e legenda; trilhas bloqueadas, ocultas e silenciadas.
- Dividir e **juntar os cortes**, aparar, copiar, colar no cursor, duplicar, excluir, **excluir e fechar o espaço** e
  **excluir e juntar** (em todas as trilhas).
- **Ímã de alinhamento**, **edição em cascata (ripple)**, agrupar e vincular clipes, cor por clipe, marcadores, zoom e
  desfazer/refazer com histórico.
- **Velocidade** constante e em curva, **reproduzir ao contrário**, quadro congelado e manter o tom da voz.
- **Camadas de ajuste**, **clipes compostos**, **tela dividida** com modelos, **multicâmera** (Alt+1 a Alt+4) e clipes
  desativados.

### Imagem, cor e composição

- **Novos efeitos visuais** em oito famílias (cor e imagem, cinematográficos, iluminação, distorção e glitch, partículas e ambiente, movimento de câmera, composição, transformação visual): 11 tipos de efeito com 59 predefinições prontas, determinísticos por uma **semente**, para o monitor e a exportação darem o mesmo resultado.

- Posição, escala, rotação, opacidade, **perspectiva 2.5D**, modos de mistura e keyframes em todas as propriedades.
- **Recorte** e **Aplicar recorte ao vídeo** (o projeto e a exportação passam a ter o tamanho recortado).
- **Reenquadrar automaticamente** para 9:16, 1:1, 4:5 ou 16:9, acompanhando o rosto, o corpo ou o centro do quadro.
- Efeitos com miniaturas: desfoque, nitidez, vinheta, granulado, **chroma key**, **refinar bordas**, **reenquadrar
  360°**, **correção de lente**, **redução de ruído de vídeo**, **visualizador de áudio** e outros; comparação
  antes/depois no monitor.
- Cor: **correção automática de cor**, **paletas de cor de um clique**, **predefinições**, ajustes de cor, balanço de branco, **curvas**, **rodas de cor**, **LUT 3D (.cube)**, **HSL**
  por faixa de cor, **HDR** e **combinar cor** entre clipes.
- **Máscaras** (retângulo, elipse, livre, com forma-chave), máscaras só para efeitos, **rastreamento de movimento** e
  **estabilização**.
- **Máscaras inteligentes** (IA local, SAM 2.1): o **Pincel inteligente** desenha a máscara de um objeto com alguns
  cliques, **Acompanhar objeto** faz a máscara seguir o objeto no vídeo (para sozinho num corte de cena e mostra o tempo
  estimado) e **Usar o objeto** desfoca o fundo, deixa o fundo em preto e branco, isola o objeto, corrige só a cor dele com um
  clique, o leva para uma camada própria ou o **remove do vídeo** (o MI-GAN preenche o espaço com o fundo, na placa de vídeo); o acompanhamento
  pode **continuar no próximo plano** depois de um corte de cena.
- Elementos gráficos (formas e SVG), **textos** com modelos (título, tarja, créditos rolantes), fontes próprias,
  animações de entrada e saída e títulos salvos.
- **Transições** entre clipes.

### Áudio

- **Mixer** com volume, panorâmica, mudo, solo e medidores de nível.
- Keyframes de volume, fades, **normalização de loudness** (EBU R128), **remover silêncios**, **marcar batidas** e
  **cortar vídeos nas batidas**, **sincronizar pelo áudio** e **atenuação automática** da música sob a fala.
- Efeitos: equalizador, compressor, redução de ruído, eco, reverberação, telefone/rádio, distorção e **mudar a voz**.
- **Aprimorar voz** e **Embelezar voz** como efeitos em tempo real (o áudio original nunca é reescrito), quatro
  **cenários** prontos (vlog externo, entrevista em grupo, locução em ambiente interno, voz com música de fundo)
  calibrados pela medição do áudio do clipe, redução de ruído por IA opcional e **separação de voz e música**.

### Inteligência artificial (local)

- **Remover fundo** (MODNet, incluído) com fundo transparente, cor, desfoque ou outra mídia; máscaras calculadas em
  segundo plano e **rastrear pessoa**.
- **Gerar legendas** a partir da fala (Whisper), **isolar voz** e **reduzir ruído** (GTCRN), **remover trechos sem
  fala** (Silero VAD), **detectar cenas** (TransNetV2), **melhorar imagem** 2× (Swin2SR) e **retocar** rostos com
  beleza, maquiagem e desfoque (MediaPipe Face Mesh V2).
- **Correção automática de cor** e **paletas de cor de um clique** (sem modelo), **melhoria de imagem** também com
  Real-ESRGAN e APISR (4×) e **ampliação de vídeo (4×)**, com o modelo recomendado para a sua placa de vídeo e memória e
  tempo estimado.
- **Máscaras inteligentes** (SAM 2.1 Tiny): seleção de objetos com um pincel e acompanhamento do objeto no vídeo.
- **IA na nuvem opcional** (Central de IA, desligada por padrão): OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, ElevenLabs,
  Magnific, HeyGen, Kie.ai, Alibaba Cloud Model Studio, BytePlus ModelArk (Seedance, Seedream e Seed Audio) e Vidu, com a sua própria
  chave de API. Compare preços, simule o custo, defina limites de gasto, acompanhe e cancele tarefas, anime uma imagem no editor e
  oculte das listas os modelos que você não usa. Nada é enviado sem o seu consentimento a cada operação.
- **Assistente virtual** (Ajuda › Assistente virtual, Shift+F1): responde dúvidas sobre o programa e a edição de vídeo
  a partir do manual, no idioma da interface, e sobre as **IAs do editor**: provedores, modelos, o que fazem e seus preços
  na Central de IA, as IAs locais e comparações entre elas. Com o modelo opcional **Phi-4-mini** instalado, escreve a resposta em
  linguagem natural e cita a seção do manual; sem ele, mostra as seções encontradas.
- Os modelos opcionais são baixados uma única vez, pelo próprio programa, das origens oficiais (HTTPS e SHA-256).
  Rodam na placa de vídeo (DirectML no Windows) ou no processador (Linux).

### Gravação e exportação

- **Zoom na gravação de tela** (Windows): um toque em **Ctrl+Alt** amplia a tela gravada em 25 %, dobra o cursor e acompanha o mouse; outro toque volta ao normal. A janela de gravação mostra os atalhos antes de começar.

- **Gravar tela, webcam e microfone** ao mesmo tempo, com escolha do monitor, webcam num canto, contagem regressiva e
  **F10** para parar. No Linux a tela é gravada no Xorg (X11); no Wayland a gravação de tela fica indisponível, e a
  webcam e o microfone continuam funcionando.
- **Texto para fala** com as vozes do sistema (SAPI no Windows e `espeak-ng` no Linux).
- **Exportar** com modelos para YouTube, Shorts, Instagram, TikTok, WhatsApp, Facebook e outros, além de modelos
  próprios; MP4, MOV, MKV, WebM, AVI, MPEG-2 e GIF; H.264, H.265, AV1, VP9, ProRes, FFV1 e outros; codificação pela
  placa de vídeo (NVENC, AMF e QSV no Windows, NVENC e QSV no Linux) ou por software; canal alfa, intervalo, divisão em partes e legendas (SRT/VTT ou
  queimadas).
- **Fila de renderização** em segundo plano, com retomada de exportações interrompidas.
- **Exportar o quadro atual** em PNG ou JPEG.
- Legendas: importar e exportar SRT/VTT e editor de legendas.

### Configurações e privacidade

- Detecção do hardware com recomendações, qualidade da pré-visualização, proxies automáticos, aceleração pela placa de
  vídeo, dispositivo da IA, limite e limpeza do cache.
- **Sem telemetria.** A rede é usada só para **Verificar atualizações** (envia apenas o idioma da interface e o sistema operacional) e para
  baixar os modelos de IA quando o usuário clica em **Instalar**. Testes automatizados garantem que nenhuma outra parte
  do programa acessa a rede, e arquivos de terceiros (vídeos, SVG, projetos baixados) não conseguem abrir conexões.

## Tecnologias

| Área | Tecnologia |
|---|---|
| Plataforma | C# e .NET 10 (`net10.0`), publicado *self-contained* para `win-x64` e `linux-x64` a partir de uma única base de código |
| Interface | Avalonia 12 com o tema Fluent, MVVM com CommunityToolkit.Mvvm 8.4 |
| Composição e serviços | Microsoft.Extensions.Hosting 10 (injeção de dependências), Serilog (logs locais em arquivo) |
| Vídeo e áudio | FFmpeg 9 (build compartilhado) via FFmpeg.AutoGen 9 (decodificação, codificação e mux); a ferramenta `ffmpeg` grava a tela (gdigrab e DirectShow no Windows, x11grab no Linux) |
| Reprodução de áudio | SDL3 (Linux) e NAudio 2.2 (WASAPI, Windows), relógio mestre da pré-visualização |
| Imagem e visão | OpenCvSharp 4.13 (rastreamento e estabilização), SkiaSharp 4 e HarfBuzz (texto e formas), Svg.Skia 5.2 (SVG), compositor próprio em CPU (2.5D) |
| IA | ONNX Runtime 1.24 com DirectML (GPU no Windows) ou CPU: MODNet, MediaPipe Face Mesh V2, Silero VAD, GTCRN, TransNetV2, Swin2SR, Real-ESRGAN, APISR, SAM 2.1 Tiny, MI-GAN, LaMa; Whisper.net 1.9 (legendas) |
| Assistente virtual | Base de conhecimento dos seis manuais com busca BM25 local; ONNX Runtime GenAI 0.14 (DirectML no Windows, CPU nos demais) com Phi-4-mini-instruct int4 |
| Formato de projeto | `.med` (ZIP com `manifest.json` e `project.json`, versionado com migrações), tempo em *flicks* (`long`) |
| Idiomas | Tradução da árvore visual em tempo de carga (`Translator`, arquivos `.tsv` por idioma) |
| Integração com o sistema | Código atrás de `OperatingSystem.Is…()`; atalho global F10 com SharpHook; preferências no registro do Windows ou, no Linux, num arquivo JSON |
| Testes | xUnit, NetArchTest (camadas e privacidade), Avalonia.Headless (interface), coverlet; bateria `offline-check.ps1` em execução (Windows e Linux) |
| Instaladores | Windows: WiX Toolset 6 (MSI e Setup.exe com o Visual C++ Redistributable) e MSIX para a Microsoft Store; Linux: `.deb`, `.rpm` e pacote do Pacman |
| CI | GitHub Actions em win-x64 e linux-x64: compilação, testes, pacotes e testes de instalação |

## Estrutura

```
src/        Desktop (Avalonia), Presentation (view models), Application, Domain, Core, Infrastructure, ModelDownloads e os motores
            (Project, Media, Timeline, Image, Audio, AI, Rendering)
tests/      UnitTests, IntegrationTests, MediaTests, DesktopTests (+ Shared)
resources/  modelos de exportação, transições, efeitos, LUTs, miniaturas das galerias (previews), fontes, catálogo de modelos de IA e traduções
scripts/    dependências, avisos de terceiros, instaladores, extração de textos e bateria offline
installer/  Msi/ (MSI), Bundle/ (Setup.exe) e Store/ (MSIX)
documentation/
```

Como compilar, testar e gerar os instaladores: [`INSTALL.pt-BR.md`](INSTALL.pt-BR.md).

## Observações por sistema

- **Linux é validado só pelo CI** (não há máquina virtual local); avise se encontrar alguma diferença.
- **Linux, Wayland**: o sistema não deixa outros programas capturarem a tela; por isso a gravação de tela fica
  indisponível (com aviso) e o **F10** só funciona com o programa em primeiro plano. Para gravar a tela, escolha uma
  sessão **Xorg** na tela de entrada.
- **Linux, IA** roda no processador, e a codificação por VA-API ainda não está ligada.
- **Onde ficam os seus dados** (configurações, projetos recentes, salvamento automático, cache, modelos de IA): no
  Windows, `%APPDATA%\MeuEditorDeVideo` e `%LOCALAPPDATA%\MeuEditorDeVideo`; no Linux, `~/.config/MeuEditorDeVideo` e
  `~/.local/share/MeuEditorDeVideo`. Desinstalar não os apaga.

## Perguntas Frequentes (FAQ)

**Quem pode utilizar esse software?**

Todos podem utilizar, desde que tenham as tecnologias necessárias instaladas no computador.

**Quem pode contribuir?**

Qualquer desenvolvedor pode contribuir, seguindo o código de conduta descrito no arquivo
[`CODE_OF_CONDUCT.md`](CODE_OF_CONDUCT.md).

## Licença

O Meu Editor de Vídeo é software livre, distribuído sob a **GNU General Public License, versão 3 ou posterior
(GPL-3.0-or-later)**. Você pode usar, estudar, modificar e redistribuir o programa nos termos dessa licença. O texto
completo está em [`LICENSE.md`](LICENSE.md). Os componentes de terceiros e as respectivas licenças estão em
[`THIRD-PARTY-NOTICES.txt`](THIRD-PARTY-NOTICES.txt).

## Autor

**Diego Mendes Rodrigues** — [LinkedIn](https://www.linkedin.com/in/diegomendesrodrigues/)

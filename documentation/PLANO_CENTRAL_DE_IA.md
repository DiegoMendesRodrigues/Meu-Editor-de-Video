# Plano de implantação da Central de IA (Local + Nuvem)

Documento de planejamento. **Estado em 05/12/2026:** as fases 0 a 8 foram implementadas no código e na documentação; o que ainda depende de contas reais de provedores, de teste em Linux e de revisão humana está em [CHECKLIST_CENTRAL_DE_IA.md](CHECKLIST_CENTRAL_DE_IA.md). Adaptadores e fontes: [NUVEM_ADAPTADORES.md](NUVEM_ADAPTADORES.md).

- Base: `main` em `a9303a8`, versão 1.4.1, árvore limpa (conferir SHA e `Directory.Build.props` no início de cada fase).
- Origem: diagnóstico, especificação e plano de execução da Central de IA, complemento v1.4 (catálogo unificado e capacidades por endpoint) e as quatro telas de referência. Onde os documentos divergem, vale o complemento v1.4 e este plano.
- Versão alvo: 1.5.0.

## 1. Decisões confirmadas

1. **Ordem em fatias verticais** (seção 4), em vez da ordem horizontal dos documentos.
2. **Provedores e fabricantes são ids em texto**, vindos de um catálogo em dados. Não há enum fechado de provedores. Adicionar provedor, fabricante, modelo ou endpoint não altera o núcleo de orquestração.
3. **Primeiros adaptadores:** Kie.ai (agregador, fluxo de job assíncrono) e um provedor de linguagem (OpenAI ou Anthropic). Exige chave de teste na fase 4.
4. **A nuvem vem desligada.** O usuário a ativa de forma explícita, e pode desligá-la globalmente e por provedor.
5. **Catálogo remoto publicado no site**, pelo mesmo `index.json` dos pacotes de idioma, com hash conferido no aplicativo. **Sem assinatura digital na primeira versão** (seção 6).
6. **Persistência** (seção 5): JSON e JSON Lines, sem banco de dados.
7. **Proveniência do asset gerado dentro do `.med`**, com migração em `MedMigrations.cs` (seção 5).

## 2. Princípios obrigatórios

- IA Local e IA na Nuvem são ambientes independentes (estado, catálogo, credenciais, capacidades).
- Local-first: antes de oferecer nuvem, verificar se o recurso é atendido localmente.
- Sem envio silencioso e sem fallback remoto automático. Todo envio exige consentimento contextual (provedor, modelo, arquivos ou quadros, finalidade, custo estimado, retenção conhecida).
- O aplicativo continua funcionando offline: abrir, editar, renderizar e usar IA local não dependem da nuvem nem de catálogo remoto.
- API keys ficam no cofre do sistema operacional. Nunca em JSON, log, ViewModel ou tela.
- Capacidade pertence ao endpoint, não ao nome comercial do modelo. Só é habilitada se houver endpoint validado.
- Respostas e mídias recebidas são conteúdo não confiável: validar tipo real, tamanho e caminho; nunca executar.
- Custo é estimado antes e registrado depois, com distinção entre estimado, reportado e reconciliado.

## 3. Arquitetura

| Projeto | Ação |
|---|---|
| `Domain` | Preservar. Ganha só o campo opcional de origem do asset e os comandos de inserção de mídia gerada (com undo). |
| `Core` | `Core/AI/Cloud/*`: contratos (fabricante, modelo, provedor, `AIModelAccess`, endpoint, capacidade, preço, job, disclosure) e `ISecretStore`. Sem HTTP. |
| `Application` | `Application/AI/*`: casos de uso, política local-first, orçamento, consentimento, orquestração. Só vê interfaces do `Core`. |
| `AIEngine` | Preservar. IA local, sem rede. |
| `CloudAIEngine` (novo) | Único assembly de produto, além do `ModelDownloads`, autorizado a usar HTTP. Depende só do `Core`, como o `ModelDownloads`. Adaptadores, jobs, catálogo remoto, upload e download. |
| `Infrastructure` | Implementações de `ISecretStore` (Windows Credential Manager, Linux Secret Service), armazenamento local de preferências, histórico e jobs. |
| `Presentation` | ViewModels e navegação. Nunca recebem API keys. |
| `Desktop` | Views, diálogo de consentimento, composição de DI (`AddCloudAi…`). |

Regras de arquitetura (NetArchTest e `PrivacyTests`):

- `CloudAIEngine` fica fora de `ProductAssemblies` e ganha teste próprio: só depende do `Core`, usa HTTP e nada de sockets, WebSockets ou e-mail.
- `ModelDownloads` mantém seu teste atual.
- `Domain`, `Core`, `Application`, `AIEngine`, `Infrastructure`, `Presentation` e `Desktop` continuam sem rede.
- Atualizar `tests/MeuEditorDeVideo.UnitTests/Architecture/PrivacyTests.cs` e `tests/MeuEditorDeVideo.DesktopTests/PrivacyTests.cs`.

Integração na interface existente (o aplicativo não tem tela inicial nem barra lateral):

- A Central de IA é um `PageViewModel` aberto por `INavigationService.NavigateTo<T>()`, com item no menu Ferramentas.
- Seções (abas internas): Visão geral, Provedores, Catálogo de modelos, Comparador, Simulador de custos, Histórico de consumo, Tarefas, Configurações de IA.
- O diálogo de consentimento entra em `IDialogService` (atualizar as fakes em `UnitTests/Application/*Tests.cs` e `DesktopTests/Support/*Fakes.cs`) e na lista de `DialogsTests.TelaBaixa.cs`.
- O Assistente de edição existente passa a distinguir, com selo, "Processado localmente" de "Enviado ao provedor X".
- Textos com `AutomationProperties.Name`, tema claro e escuro, compiled bindings com `x:DataType`.

Observações sobre as telas de referência: os dados mostrados (modelos, preços, provedores, "Nano Banana" sob "Claude", "Sora", "Seedance 3.0") são ilustrativos e não entram em catálogo. Faltam nas telas Kie.ai e ElevenLabs. O câmbio USD/BRL exige taxa e data da conversão. O aviso de que assinaturas de produto (ChatGPT Plus, Claude Pro) não dão acesso às APIs deve aparecer na tela de Provedores.

## 4. Fases

Cada fase termina com: `dotnet build` com 0 avisos, `dotnet test` completo, testes de arquitetura e privacidade verdes, CI Windows e Linux verde.

| Fase | Conteúdo | Saída verificável |
|---|---|---|
| **0 – Baseline** | Conferir `main`, SHA e versão. Build e testes no Windows, CI Linux. Relatório de divergências documentais (por exemplo, `DOCUMENTACAO_TECNICA.md` cita 1.1.0). | Relatório e SHA registrados |
| **1 – Contratos e catálogo** | `Core/AI/Cloud/*`. Esquema JSON versionado do catálogo remoto (separado de `resources/ai-models/modelos.json`), com campo reservado `assinatura`. `AIModelIdentityResolver` e validação de parâmetros por esquema do endpoint. Teste de arquitetura do `CloudAIEngine`. | Contratos compilam; catálogo validado por esquema |
| **2 – Segredos e consentimento** | `ISecretStore` (Save/Get/Delete/Exists) com Windows Credential Manager e Linux Secret Service. Sem cofre disponível, a nuvem fica indisponível; nunca grava texto puro. Consentimento por operação. Chave global e por provedor. Rascunho da política de privacidade. | Testes de redação de logs, cofre ausente, consentimento negado |
| **3 – UI com provedor falso** (em paralelo à fase 4) | Páginas da Central de IA e diálogo de consentimento, com um provedor de teste para desenvolver sem pagar API. | Testes `Avalonia.Headless` (estados, bloqueio, localização, temas) |
| **4 – CloudAIEngine e primeiros adaptadores** | HTTP isolado (HttpClient por provedor, timeouts, limites de resposta, redação de cabeçalhos, hosts permitidos fixos no código). Adaptador Kie.ai e um de linguagem. Catálogo-base embutido e atualização remota (seção 6). | `PrivacyTests` atualizado; testes de contrato com `HttpMessageHandler` falso; nada de API paga no CI |
| **5 – Custos, orçamento e jobs** | Estimativa, reserva de orçamento, polling com backoff e jitter, `Retry-After`, cancelamento real ou parcial, recuperação após reinício, envio duplicado e timeout ambíguo. | Testes de jobs e de orçamento concorrente |
| **6 – Demais provedores** | OpenAI/Anthropic (o que faltar), fal.ai, Runware, WaveSpeedAI, ElevenLabs, e depois Magnific e HeyGen (adicionados em 07/12/2026) e Alibaba Model Studio, BytePlus ModelArk (Seedance, Seedream e Seed Audio) e Vidu (adicionados até 15/12/2026). Kling só após confirmar o canal oficial ou agregador, o endpoint que fatura e os termos. | Um adaptador por entrega, validado na documentação oficial vigente |
| **7 – Multimodal e editor** | Formulário dinâmico pelo esquema do endpoint. Resultado baixado, validado e importado na biblioteca. Inserção na timeline por comando com undo/redo, no padrão de `PlaceGeneratedAudioCommand`. Origem gravada no `.med`. | Testes de inserção reversível, MIME falso, arquivo excessivo, download parcial |
| **8 – Privacidade e lançamento** | Reescrever `POLITICA_DE_PRIVACIDADE.md` (hoje afirma que tudo é local). Atualizar README, `DOCUMENTACAO_TECNICA.md`, `MODELOS_IA.md` e os seis manuais (títulos idênticos). Traduções nos 6 idiomas embutidos e nos pacotes instalados (subir `version`). `offline-check`. Instaladores e pacotes Linux. | Checklist de aceite |

Paralelismo: fase 0, depois fase 1. As fases 2, 3 e 4 podem rodar em sessões separadas (Infrastructure, Presentation/Desktop, CloudAIEngine). As fases 5 em diante são sequenciais.

## 5. Persistência

Mantém o padrão do repositório: JSON com gravação atômica, sem banco de dados.

| Dado | Onde | Observação |
|---|---|---|
| Preferências não secretas (nuvem ligada, provedores habilitados, limites de orçamento) | Nova seção no `settings.json` | Padrão neutro: nuvem desligada. Chave de API nunca entra aqui. |
| Catálogo remoto | `nuvem/catalogo.json` em `AppPaths` (dados locais) | Guarda também o último catálogo válido, para uso offline. |
| Histórico, consumo e custos | JSON Lines, um arquivo por mês, só com anexos | O orçamento do mês é a soma do arquivo. |
| Jobs em andamento | `nuvem/jobs.json`, gravação atômica | Retoma tarefas após reiniciar. |
| API keys | Cofre do sistema operacional | |

Reserva de orçamento contra envios simultâneos por `lock` em memória (aplicativo de instância única). Se o volume crescer, trocar por SQLite mexe só na camada de armazenamento. Caminhos vêm de `AppPaths`; o `scripts/ci/testar-instalador.ps1` precisa repetir as mesmas pastas.

Proveniência no `.med`:

- `MediaAsset` ganha o campo opcional `Origem` (nulo por padrão): provedor, modelo, endpoint, id do job e data.
- O prompt **não** é gravado por padrão; fica como opção explícita.
- Subir `MedMigrator.Current`, migração em `Format/MedMigrations.cs`, nova fixture `.med` (mantendo `v1.4.med`) e atualizar `identificadores-persistidos.txt` (`MED_ATUALIZAR_IDENTIFICADORES=1`).

## 6. Catálogo remoto sem assinatura (primeira versão)

A assinatura digital não entra agora. A segurança vem de:

1. **Destinos fixos no código.** Cada adaptador tem lista fixa de hosts permitidos. O catálogo traz só dados (nomes, parâmetros, preços), nunca URLs de execução. Endereço fora da lista é recusado. O consentimento mostra o destino lido do código.
2. **Catálogo-base embutido no aplicativo**, em cada release. Funciona offline e é a fonte confiável por padrão.
3. **Atualização remota opcional por HTTPS**: hash do `index.json` conferido, esquema validado, limites de sanidade (por exemplo, variação de preço fora do esperado vira aviso), versão anterior recusada e nada do conteúdo é executado.
4. **Pior caso:** preços ou modelos falsos exibidos. Não muda o destino dos dados nem executa código. O preço mostrado é estimativa; a cobrança vem do provedor.

O esquema reserva o campo `assinatura`. Para ligar a verificação depois: ECDSA P-256 com SHA-256 (nativo do .NET), duas chaves públicas embutidas para rotação e chave privada só com o responsável pela publicação, fora do repositório e do CI.

## 7. Riscos

- Cofre no Linux depende de D-Bus e `libsecret`; pode faltar em sessões sem desktop. A biblioteca precisa ser compatível com GPL-3.0-or-later e passar em `generate-notices.ps1`.
- APIs, preços e capacidades mudam: cada adaptador só é escrito depois de validar a documentação oficial vigente e registrar fonte e data.
- Cancelamento, idempotência e retenção variam por endpoint e ficam registrados por endpoint. A interface diz "acompanhamento interrompido" quando não há cancelamento real.
- Kling e Seedance: confirmar canal, quem fatura e quem recebe os dados antes de declarar adaptador.
- Testes e demonstrações usam só mídia sintética. Nada confidencial de clientes, parceiros ou Esri entra em prompt ou vídeo de teste.
- Pacotes de idioma: todo texto novo exige tradução nos 6 idiomas embutidos e nos pacotes instalados.

## 8. Critérios de aceite

- Recursos locais seguem funcionando offline, sem regressão.
- Nuvem desligada por padrão; desligável globalmente e por provedor.
- Nenhum conteúdo sai sem consentimento contextual.
- Chaves só no cofre; ausentes de settings, logs, exceções e interface.
- Um modelo oferecido por vários provedores aparece uma vez no catálogo, com as opções de acesso e preços de cada endpoint.
- Capacidades só habilitadas com endpoint validado; formulários montados pelo esquema do endpoint.
- Estimativa e limite de orçamento mostrados antes de qualquer job cobrado.
- Resultados baixados, validados, importados na biblioteca e inseridos na timeline com undo.
- Política de privacidade, manuais e documentação técnica refletem os dois ambientes.
- Testes de arquitetura provam que só `CloudAIEngine` e `ModelDownloads` usam rede.
- Build e testes passam no Windows 11 e no Linux, incluindo Secret Service ausente.

## 9. Fase 9 do plano de efeitos: "Animar esta imagem" (imagem para vídeo)

Primeira capacidade remota tratada como efeito aplicável a um clipe. Decisões:

- **Por capacidade.** A interface (`AnimarImagemViewModel`) só conhece `CloudCapabilities.ImageToVideo`, o esquema do endpoint e os contratos de `Core`/Presentation; Alibaba, BytePlus, Vidu, fal.ai, WaveSpeed, Runware e outros entram pelo catálogo, sem código novo.
- **Persistência.** Reaproveita o registro de tarefas de nuvem em `%LOCALAPPDATA%\MeuEditorDeVideo\nuvem\jobs.json` (o mesmo do consumo e da Central), e não o `.med`: a tarefa pertence à conta do usuário e ao provedor, não ao arquivo do projeto, e o formato do projeto não muda. `AiJobRecord.EditContext` guarda só ids (mídia e clipe de origem, destino do resultado).
- **Consentimento.** O diálogo de consentimento por operação já existente é a confirmação explícita; a finalidade carrega duração, resolução e região, e o host de destino vem do adaptador.
- **Acompanhamento.** Consulta a cada 10 s com recuo e jitter nas leituras, limite automático de 2 h e "Verificar agora"; envio nunca repetido sozinho.
- **Cancelamento.** Só onde o provedor tem rota (`SupportsCancel`); senão "parar de esperar", com o aviso de que ele pode cobrar. Alibaba cancela só tarefas ainda na fila (`POST /api/v1/tasks/{id}/cancel`); BytePlus só as na fila (DELETE); Vidu tem rota própria. Se o cancelamento não for confirmado, a tarefa vira `CancelRequested` (`cancel-refused`) e continua sendo acompanhada até o resultado (que é baixado); o segundo Cancelar para o acompanhamento (`tracking-stopped`), e tarefas paradas há menos de 2 h voltam a ser acompanhadas ao abrir o aplicativo (`ReopenStopped`).
- **Resultado.** Mídia nova com `Origin` (sem prompt), inserida depois do clipe original ou só na biblioteca; falhas de rede ou do provedor deixam a tarefa registrada e nunca tocam no projeto.
- **Fora do escopo (limitação).** Só clipes de imagem; animar o quadro de um vídeo no cursor fica para depois (exportar o quadro como imagem resolve).
- **Não confirmado.** Nada disso foi exercitado contra a API real do Alibaba: campos, rotas e limites vêm da documentação consultada em 13/12/2026 e de respostas simuladas.

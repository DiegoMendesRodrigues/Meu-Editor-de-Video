# Adaptadores da IA na nuvem

Referência dos adaptadores de provedor do `CloudAIEngine` (Central de IA). Arquitetura geral e regras: seção "IA na nuvem" de [DOCUMENTACAO_TECNICA.md](DOCUMENTACAO_TECNICA.md). Plano: [PLANO_CENTRAL_DE_IA.md](PLANO_CENTRAL_DE_IA.md).

**Estado de validação.** Os adaptadores foram escritos a partir da documentação **oficial** de cada provedor consultada em 05/12/2026 e testados só com respostas simuladas (`HttpMessageHandler` falso). **Nenhum foi exercitado contra a API real com uma conta**: por isso todos os endpoints do catálogo-base têm `validatedAt` nulo e disponibilidade "em avaliação", a Central de IA os mostra como "aguardando validação" e não deixa usá-los. Preços e modelos mudam com frequência: confira nas páginas oficiais antes de habilitar um acesso, preencha `validatedAt` depois de um teste real e suba a `version` do catálogo.

## Regras comuns a todos

- Host de API **fixo** no adaptador; o catálogo só traz caminhos relativos. Downloads de resultado só dos hosts permitidos listados abaixo, por HTTPS, na porta padrão, sem enviar a chave e sem seguir redirecionamentos.
- A chave é lida do cofre só dentro da chamada (`RequireKey`) e nunca aparece em log, exceção ou mensagem (`CloudRedaction`; mensagens fixas por código).
- Parâmetros: cada adaptador aceita só os nomes que o seu código conhece. Campos que enviariam dados a outro destino (webhook, URL de upload, `source_url`) nunca são enviados.
- Envio cobrado nunca é repetido sozinho. 5xx, timeout e queda de conexão no envio são **ambíguos**: a tarefa fica `Unknown`. Leitura repete com recuo, jitter e `Retry-After`.
- `ReportedCost` só é preenchido quando o provedor devolve o custo real da tarefa (hoje, o Runware com `includeCost`); nos demais o orçamento usa a estimativa pelo catálogo.

## Provedores

| Provedor | `ProviderId` | Host da API | Hosts de download permitidos | Operações | Cancelamento |
|---|---|---|---|---|---|
| Kie.ai (agregador) | `kie-ai` | `api.kie.ai` (upload: `kieai.redpandaai.co`) | `tempfile.aiquickdraw.com`, `tempfile.redpandaai.co` | Imagem por tarefa assíncrona (`createTask`, consulta, resultado), upload de arquivos, saldo | Não confirmado pela API |
| Anthropic | `anthropic` | `api.anthropic.com` | — (resposta síncrona de texto) | Texto (Messages API) | Não se aplica (síncrono) |
| OpenAI | `openai` | `api.openai.com` | — (imagem vem em base64; URL de resultado é recusada) | Texto (Responses API, `store:false`) e imagem (Images API) | Não se aplica (síncrono) |
| fal.ai | `fal-ai` | `queue.fal.run` (teste de chave: `api.fal.ai`) | `v3.fal.media`, `v3b.fal.media` | Fila genérica por endpoint do modelo (texto/imagem para vídeo e imagem) | `PUT .../cancel`: só o 200 confirma |
| Runware | `runware` | `api.runware.ai` (caminho `/v1`) | `im.runware.ai`, `vm.runware.ai` | Imagem e vídeo por tarefa assíncrona (`getResponse`); só HTTP, sem WebSocket | Não documentado |
| WaveSpeedAI | `wavespeed` | `api.wavespeed.ai` | `cdn.wavespeed.ai` | Imagem e vídeo por previsão assíncrona, upload (legado), saldo | Não existe |
| ElevenLabs | `elevenlabs` | `api.elevenlabs.io` | — (áudio na própria resposta) | Texto para fala e fala para texto | Não documentado |

Kling e Seedance **não têm adaptador próprio**: são modelos, não provedores. Só entram no catálogo como modelos acessados por um provedor (por exemplo Kie.ai, fal.ai, Runware ou WaveSpeedAI) depois que o canal, quem cobra e quem recebe os dados forem confirmados na documentação oficial desse provedor.

## Detalhes e pontos em aberto, por provedor

**Kie.ai.** Autenticação por `Authorization: Bearer`. Fontes: https://docs.kie.ai/market/quickstart, https://docs.kie.ai/market/common/get-task-detail, https://docs.kie.ai/file-upload-api/quickstart, https://docs.kie.ai/common-api/get-account-credits, https://docs.kie.ai/market/flux2/pro-text-to-image, https://docs.kie.ai/market/google/nano-banana-2-lite, preços em https://kie.ai/pricing. A cobrança é por crédito e a retenção de mídia e registros é temporária: baixar o resultado assim que a tarefa terminar. Os hosts de download vêm das respostas oficiais; outro host é recusado até ser acrescentado à lista.

**Anthropic.** Fonte: https://platform.claude.com/docs/en/api/overview; termos comerciais e privacidade em https://www.anthropic.com/legal/commercial-terms e https://privacy.claude.com/en/articles/7996866.

**OpenAI.** Fontes (05/12/2026): https://developers.openai.com/api/reference/overview, .../api/docs/guides/error-codes (o 429 também cobre crédito esgotado e limite de gasto: o adaptador trata como `billing`, sem esperar), .../api/reference/resources/responses/methods/create, .../api/reference/resources/images/methods/generate, .../api/docs/guides/your-data (a API não treina modelos por padrão; logs de abuso por até 30 dias), .../api/docs/pricing. Em aberto: o campo `status` e o bloco `usage` do objeto de resposta não foram confirmados (o adaptador aceita `status` ausente, `completed`, `incomplete` ou `failed`); a página de preços não traz preço por imagem; os nomes dos modelos vêm literalmente da página de preços do dia e devem ser conferidos; `max_output_tokens` conta também os tokens de raciocínio.

**fal.ai.** Autenticação por `Authorization: Key <chave>` (não Bearer). Fontes: https://fal.ai/docs/model-apis/model-endpoints/queue, .../api-reference/inference-api, .../model-apis/authentication, .../documentation/model-apis/request-errors, .../documentation/model-apis/pricing, .../platform-apis/v1/models/pricing. O `ProviderTaskId` é `owner~app~request_id`, porque estado e cancelamento exigem owner e app. O envio inclui o cabeçalho `X-Fal-Object-Lifecycle-Preference` (24 h) para reduzir a exposição das URLs públicas dos resultados; se a API recusar, remover a constante `LifecycleHeaderValue`. Arquivos de entrada são recusados (o fluxo de upload do fal não foi verificado). Em aberto: hosts do CDN além de `v3` e `v3b`; retenção do resultado; se prompts e entradas são usados para treinamento.

**Runware.** Corpo é um array de tarefas; o `taskUUID` é o `JobId` do pedido, e reenviar o mesmo UUID devolve `conflictTaskUUID` (aceito, sem nova cobrança). Fontes: https://runware.ai/docs/models-api/introduction.md, `authentication.md`, `task-polling.md`, `errors.md`, `rate-limits.md`, `task-details.md`, `pricing.md`, `model-schemas.md` e as páginas dos modelos. Imagens de entrada vão embutidas (Data URI, até 20 MB). Em aberto: formato exato da confirmação em modo assíncrono; `getResponse` para imagem; o teste de conexão (`getTaskDetails` de um UUID aleatório) é inferido; outros hosts de saída.

**WaveSpeedAI.** Fontes: https://wavespeed.ai/docs/rest-api, `/docs/submit-task`, `/docs/get-result`, `/docs/errors-retries-timeouts`, `/docs/error-codes`, `/docs/upload-files-api`, `/docs/check-balance`, `/docs/delete-task`, `/docs/pricing-api`, `/docs/refund-policy`, `/docs/data-retention-policy`. O caminho do endpoint precisa ser exatamente `/api/v3/` mais o modelo do pedido. Resultados ficam por até 7 dias. Em aberto: o host das URLs de saída (`cdn.wavespeed.ai` foi visto só num resumo de busca); inconsistência da documentação entre `/predictions/{id}` e `/result`; formato da resposta do upload; com `num_images` maior que 1 todas são cobradas, mas só a primeira é baixada.

**ElevenLabs.** Autenticação por cabeçalho `xi-api-key`. Fontes: https://elevenlabs.io/docs/api-reference/authentication, `/text-to-speech/convert`, `/speech-to-text/convert`, `/voices/search`, `/models/list`, `/docs/developers/resources/errors`, `/docs/developers/resources/zero-retention-mode`, preços em https://elevenlabs.io/pricing/api. O tipo do áudio recebido é decidido pelos bytes (MP3 e WAV), nunca pelo `Content-Type`; limite de 64 MB. O histórico fica ativo por padrão na conta do usuário (o texto de consentimento deve dizer isso); `enable_logging=false` (zero retenção) é só para Enterprise. Em aberto: `Retry-After` não é documentado; faixas de `stability`, `similarity_boost`, `style` e `speed` não foram expostas; se o provedor treina modelos com o conteúdo da API.

**Modelos da WaveSpeedAI no catálogo-base (versão 3).** Além de FLUX dev e Wan 2.2, entraram 23 acessos de texto e imagem para vídeo e de texto para imagem (Seedance 2.0, 2.5 e 2.5 Flash, Wan 2.7, 3.0 e 3.0 Prime, Kling 3.0 e 4.0, Veo 3.1 Fast, GPT Image 2 e 2.6 Flare, Nano Banana 2 e 2.1, Seedream 4.5 e 5.5, FLUX 2 Klein e FLUX 3.1). Os ids vêm da página https://wavespeed.ai/models e do `llms.txt` do provedor; os preços (por segundo de vídeo ou por imagem) são os dos cards da página, e ficam sem preço (desconhecido) onde a página não os mostrou. Todos têm só `prompt`, `image` (imagem para vídeo) e `seed` como parâmetros, **sem validação contra a API**: duração, resolução e proporção de cada modelo ainda precisam ser conferidas na página do modelo antes de habilitar. Ficaram de fora, por ora, as variantes de edição, extensão, referência, avatar, controle de movimento, 3D, voz e as famílias menores da lista do site.

## Validar um acesso (antes de habilitar)

1. Conferir a documentação e os preços oficiais atuais (os links acima).
2. Com uma conta de API de teste, executar uma operação barata e conferir: autenticação, parâmetros, estado da tarefa, download do resultado, custo reportado e, se existir, cancelamento.
3. Preencher `validatedAt` no endpoint e `availability` do acesso no `catalogo-base.json`, subir `version` e registrar aqui a data e o que foi observado.
4. Nunca colocar chave real no repositório, no CI ou em testes automatizados.

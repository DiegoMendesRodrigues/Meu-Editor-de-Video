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
| Kie.ai (agregador) | `kie-ai` | `api.kie.ai` (upload: `kieai.redpandaai.co`) | `tempfile.aiquickdraw.com`, `tempfile.redpandaai.co` | Imagem e vídeo por tarefa assíncrona (`createTask`, consulta, resultado), upload de imagens, saldo | Não confirmado pela API |
| Anthropic | `anthropic` | `api.anthropic.com` | — (resposta síncrona de texto) | Texto (Messages API) | Não se aplica (síncrono) |
| OpenAI | `openai` | `api.openai.com` | — (imagem vem em base64; URL de resultado é recusada) | Texto (Responses API, `store:false`) e imagem (Images API) | Não se aplica (síncrono) |
| fal.ai | `fal-ai` | `queue.fal.run` (teste de chave: `api.fal.ai`) | `v3.fal.media`, `v3b.fal.media` | Fila genérica por endpoint do modelo (texto/imagem para vídeo e imagem) | `PUT .../cancel`: só o 200 confirma |
| Runware | `runware` | `api.runware.ai` (caminho `/v1`) | `im.runware.ai`, `vm.runware.ai` | Imagem e vídeo por tarefa assíncrona (`getResponse`); só HTTP, sem WebSocket | Não documentado |
| WaveSpeedAI | `wavespeed` | `api.wavespeed.ai` | `cdn.wavespeed.ai` | Imagem e vídeo por previsão assíncrona, upload (legado), saldo | Não existe |
| ElevenLabs | `elevenlabs` | `api.elevenlabs.io` | — (áudio na própria resposta) | Texto para fala e fala para texto (síncronos) e vídeo (`/v1/flows/video`, assíncrono; quadro inicial e final embutidos em base64) | Não documentado |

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

**Modelos acrescentados em 05/12/2026 (catálogo-base versão 4).** Cada modelo foi conferido na documentação oficial do provedor; só entrou o que o adaptador sabe executar. Todos continuam "aguardando validação" e nenhum foi testado com chave real.

- **OpenAI:** GPT-6.2 Astra, GPT-6.1 Sol, GPT-6 Sol, GPT-6 Astra e GPT-5.6 Sol/Terra/Luna (Responses), e GPT-Image 2.6 e 2.5 nas variantes Sunburst e Flare. Os parâmetros do endpoint de imagem (`size`, `quality`, `output_format`) não foram confirmados para os modelos 2.5 e 2.6. Fora: Sora 2 e Sora 2 Pro (a documentação diz que os modelos e a Videos API foram desligados em 24/09/2026); GPT-4o mini TTS, GPT-Transcribe, GPT-Audio, Live, Realtime e Translate (exigem `/v1/audio/*` ou `/v1/realtime`, que o adaptador não tem).
- **Anthropic:** Claude Fable 5.2 e Claude Opus 5.5 (ids `claude-fable-5-2` e `claude-opus-5-5`, contexto de 1M). O endpoint `anthropic-messages` limita `max_tokens` a 8192, abaixo do que os modelos aceitam.
- **fal.ai:** só texto para imagem e texto para vídeo, porque o adaptador recusa arquivos de entrada: Seedream 5.0 (Pro e Lite), GPT Image 2.6 (Flare e Sunburst), FLUX 3 Image e FLUX 3 Max, Nano Banana 2.1, Krea 3, Qwen Image 3, Seedance 2.5, MiniMax H3 Max, Kling 4.0, Wan 3.0, LTX 2.5 (Pro e Fast) e PixVerse v6. A página do Kling 4.0 diz que o acesso por API está "coming soon"; o preço do Seedream 5.0 Pro é provisório; os preços do FLUX 3 Max, do PixVerse v6 e do MiniMax H3 Max diferem entre a página do modelo e a página de preços (anotado em `conditions`); GPT Image 2.6 e Nano Banana 2.1 são cobrados por token e ficaram sem preço por imagem.
- **Runware:** Kling 4.0, Kling IMAGE 4.0, Krea 3, Seedance 2.5, Gemini Omni, FLUX 3 Video, FLUX 3 Image, MiniMax H3, MiniMax H3 Image e Meta Muse Image, com preços do `x-pricing` do schema de cada modelo. Kimi K3, Qwen4, Gemini 4 e MiniMax M4 não existem no índice oficial; os modelos de texto da Runware usam `textInference`, que o adaptador não executa. O MiniMax H3 Image é cobrado por token.
- **ElevenLabs:** Eleven v4, v4 Turbo, v3 Conversational, Flash v2 e Scribe v3, no mesmo endpoint de voz e de transcrição. v4 Turbo e v3 Conversational são documentados como tempo real: confirmar se o endpoint HTTP os aceita. Fora: Scribe v2 Medical (falta incluir o id em `SpeechModels` do adaptador), Scribe ao vivo e em tempo real, Speech to Speech e os modelos de imagem e vídeo (a API tem `/v1/flows/image` e `/v1/flows/video`, que o adaptador não executa; o custo é em créditos).
- **Sem model_id na documentação (não incluídos):** Nano Banana 2.1, Krea 2, Recraft V4.x, Veo 3.1 Lite, Kling 3.0, O3 e O1, MiniMax H3, LTX 2 Fast, Wan 2.6 e 2.5 e FLUX 3 como modelos da ElevenLabs.
- **Planos ChatGPT Plus/Pro e Claude Pro:** são assinaturas de consumidor, sem acesso à API; o aplicativo usa chave de API, então não há o que integrar.

**Seedance 2.0 Mini (catálogo-base versões 5 a 7).** Conferido em 05/12/2026 na documentação oficial: existe em cinco provedores e entrou nos cinco. Na fal.ai só texto para vídeo, porque o adaptador dela recusa arquivos de entrada.

| Provedor | Id | Estado no app | Preço por segundo (USD) |
|---|---|---|---|
| WaveSpeedAI | `bytedance/seedance-2.0-mini/text-to-video` e `/image-to-video` | Entrou (texto e imagem para vídeo; 480p a 4k) | 480p 0,048; 720p 0,096; 1080p 0,24; 4k 0,48 (já com 20% de desconto vigente) |
| Runware | AIR `bytedance:seedance@2.0-mini` | Entrou (texto e imagem para vídeo; 480p e 720p) | 480p 0,038; 720p 0,0817 |
| fal.ai | `bytedance/seedance-2.0/mini/text-to-video` | Entrou só texto para vídeo (o adaptador recusa arquivos de entrada) | 480p ≈ 0,0721; 720p ≈ 0,1547 (cobrança real por token) |
| Kie.ai | `bytedance/seedance-2-mini` (`/api/v1/jobs/createTask`) | Entrou (texto e imagem para vídeo; 480p e 720p) | 480p ≈ 0,019; 720p ≈ 0,041 (créditos) |
| ElevenLabs | `bytedance-seedance-v2-mini` (`/v1/flows/video`) | Entrou (texto e imagem para vídeo, 480p e 720p), sem preço: a cobrança é em créditos e a documentação não informa o valor | não informado |

OpenAI e Anthropic não oferecem o modelo. **Pontos em aberto do vídeo da ElevenLabs** (`/v1/flows/video`): exige plano Pro ou superior e a aprovação dos modelos ByteDance na conta; o host da `content_url` assinada (válida por cerca de 1 h) não está documentado, por isso o download só aceita o host da API até a validação com uma conta real (acrescentar o host visto em `AllowedDownloadHosts`); o valor em créditos, os códigos 401, 402, 404 e 429, os limites de taxa e a faixa de `duration_secs` não foram confirmados; não há cancelamento. O vídeo da Kie.ai usa o mesmo adaptador genérico das imagens (a Kie só aceita imagens no upload; vídeo e áudio de referência não são enviados); os hosts de download de vídeo vêm da lista fixa de imagens e podem precisar de ajuste. Os nomes e tipos dos parâmetros diferem entre provedores (por exemplo `duration` é texto na fal.ai e inteiro nos demais), por isso cada acesso tem o seu próprio conjunto. Na WaveSpeedAI o vídeo de referência soma tempo cobrado.

## Validar um acesso (antes de habilitar)

1. Conferir a documentação e os preços oficiais atuais (os links acima).
2. Com uma conta de API de teste, executar uma operação barata e conferir: autenticação, parâmetros, estado da tarefa, download do resultado, custo reportado e, se existir, cancelamento.
3. Preencher `validatedAt` no endpoint e `availability` do acesso no `catalogo-base.json`, subir `version` e registrar aqui a data e o que foi observado.
4. Nunca colocar chave real no repositório, no CI ou em testes automatizados.

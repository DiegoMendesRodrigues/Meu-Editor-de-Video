# Revisão das traduções da Central de IA

As traduções dos textos da Central de IA para os 11 idiomas (en, de, es, fr, pt-PT e os pacotes it-IT, id-ID, tr-TR, fil-PH, nl-NL, da-DK) foram feitas por IA e **ainda não foram revisadas por falantes nativos**. Esta pasta tem uma planilha por idioma para essa revisão.

## O que tem em cada planilha

Os 388 textos que entraram na interface desde o início da Central de IA (rótulos, avisos, mensagens de erro, consentimento). Colunas, separadas por ponto e vírgula (abre direto no Excel):

| Coluna | Conteúdo |
|---|---|
| `id` | Identificador do texto (não mudar) |
| Português (Brasil) | O texto de origem |
| Tradução | A tradução atual |
| Correção sugerida | Preenchida por quem revisa, só nas linhas que precisam mudar |
| Observação | Contexto ou dúvida |

## Como aplicar as correções

1. Quem revisa preenche **Correção sugerida** e devolve a planilha.
2. Em `resources/i18n/<idioma>.tsv` (en, de, es, fr, pt-PT) ou `resources/languages/<código>/strings.tsv` (pacotes), troque a tradução da linha cujo `id` é o da planilha. Mantenha os marcadores `{0}`, `{1}`… exatamente como estão.
3. Nos pacotes, suba a `version` em `language.json` e rode `python scripts/build-language-pack.py --all`.
4. Rode `dotnet test`: `TranslatorTests` confere ids e marcadores.

## Pontos para quem revisa

- Público leigo: linguagem simples, sem jargão de API quando houver uma palavra comum.
- Nomes de produtos e provedores (OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, Kie.ai, ElevenLabs, ChatGPT Plus, Claude Pro) não se traduzem.
- Textos com `{0}`, `{1}`: os valores entram no lugar do marcador; a ordem das palavras pode mudar, os marcadores não.
- No francês foi usado "vous"; no espanhol, "tú" em alguns textos: confirmar o tratamento preferido.
- No dinamarquês, confirmar "Ryd" e "Vælg" como termos de botão.
- No pt-PT, vocabulário de Portugal ("ficheiro", "ecrã").

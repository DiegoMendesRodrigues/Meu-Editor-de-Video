# Central de IA: critérios de aceite e estado

Estado em 05/12/2026, contra os critérios da seção 18 da especificação e o plano em [PLANO_CENTRAL_DE_IA.md](PLANO_CENTRAL_DE_IA.md). "Verificado" quer dizer coberto por teste automatizado no Windows. O que depende de conta real de provedor ou de uma máquina Linux está marcado como **pendente**, e **não deve ser dado como pronto** sem essa verificação.

| Critério | Estado | Evidência |
|---|---|---|
| Recursos locais continuam funcionando offline e sem regressão | Verificado | Suíte completa verde (unitários, integração, mídia, interface). Rede só nos dois assemblies permitidos. |
| Nuvem desligada por padrão; desligável globalmente e por provedor | Verificado | `CloudAiSettings`, `CloudAiGate`, testes de `CloudSecurityTests` e da Central de IA. |
| Nenhum conteúdo sai sem consentimento contextual | Verificado | `CloudConsentGuard` (impressão digital do envio), diálogo de consentimento, testes de consentimento negado e de envio alterado. |
| Chaves só no cofre do sistema; ausentes de settings, logs, exceções e interface | Verificado no Windows | `WindowsCredentialSecretStore` testado de verdade; `SecretRedactor`; testes de vazamento em cada adaptador. **Linux (Secret Service): testado só com executor falso; pendente validar em distribuição real**, inclusive com o serviço ausente. |
| Catálogo distingue capacidade real por endpoint e registra origem e data | Verificado | `CloudCatalogValidator` (capacidade disponível exige endpoint validado; caminho relativo; HTTPS). |
| Um modelo em vários provedores aparece uma vez, com as opções de acesso e preços de cada endpoint | Verificado | Testes do catálogo e da página de catálogo. |
| Estimativas e limites de custo antes de jobs cobrados | Verificado | `CloudBudgetService` (por operação, dia e mês, com reserva), simulador, testes de moeda diferente e preço desconhecido. |
| Resultados baixados, validados, importados na biblioteca e inseridos na linha do tempo com desfazer | Verificado (com simulação do provedor) | `GeneratedMediaValidator`, `GeneratedMediaImporter`, `PlaceGeneratedMediaCommand`. **Baixar um resultado real de cada provedor está pendente** (hosts de download vêm da documentação, não de teste real). |
| Jobs: histórico, estado, timeout ambíguo, duplicidade, cancelamento honesto, retomada após reiniciar | Verificado | `AiJobManager`, `JsonCloudJobStore`, `JsonlCloudUsageStore`. |
| Política de privacidade, manuais, documentação técnica e testes refletem a arquitetura dual | Verificado | `POLITICA_DE_PRIVACIDADE.md`, 6 manuais embutidos e 6 dos pacotes de idioma, `DOCUMENTACAO_TECNICA.md`, `MODELOS_IA.md`, READMEs, `NUVEM_ADAPTADORES.md`. Traduções feitas por IA e **sem revisão de falante nativo**. |
| Testes de arquitetura provam que só `CloudAIEngine` e `ModelDownloads` usam rede | Verificado | `PrivacyTests` (Architecture e DesktopTests). |
| Formato `.med` com origem da mídia, sem quebrar arquivos antigos | Verificado | Migração 1.4 → 1.5, fixtures `v1.4.med` e `v1.5.med`, teste de ida e volta sem o texto do pedido. |
| Build e testes Windows/Linux passam; dependências nativas e Secret Service tratadas por plataforma | Windows verificado; **Linux pendente** | Linux é validado só pelo CI (`build.yml`) depois do push. |
| Todos os provedores com status explícito: implementado, aguardando validação oficial ou indisponível; não simular conexão | Verificado | Todos os endpoints do catálogo-base estão "em avaliação" (aguardando validação). Kling: sem adaptador próprio, só como modelo de um provedor, quando o canal for confirmado. Seedance tem adaptador próprio na BytePlus (ModelArk); Seedream e Seed Audio (BytePlus) e os modelos Q4 Preview, Q3, Q2 e Q1 da Vidu (vídeo, imagem e áudio) também. O que ainda precisa de teste com chave real: Seedream e Seed Audio, imagem e áudio da Vidu, Q4 Preview e os modos de referência. |

## O que ainda depende de você (não é código)

1. **Contas de teste** de cada provedor que você quiser habilitar (Kie.ai, OpenAI ou Anthropic, fal.ai, Runware, WaveSpeedAI, ElevenLabs, Magnific, HeyGen, Alibaba Model Studio, BytePlus ModelArk, Vidu): validar cada endpoint (ver "Validar um acesso" em [NUVEM_ADAPTADORES.md](NUVEM_ADAPTADORES.md)), conferir os hosts de download e os preços, e só então preencher `validatedAt`.
2. **Revisão de termos, privacidade e licenças** de cada provedor antes de disponibilizar cada integração (plano, fase 8). O aplicativo mostra "desconhecido" para o que não sabe, mas o texto de retenção de cada provedor ainda precisa ser conferido por uma pessoa.
3. **Revisão das traduções** da Central de IA e dos manuais por falantes nativos.
4. **Rodar o CI Linux** (push) e, numa distribuição real, testar o cofre (com e sem Secret Service), a instalação e a Central de IA.
5. **`offline-check`** em máquina com o aplicativo instalado, com a nuvem desligada (o padrão), para confirmar que nenhuma conexão externa aparece: o script não foi executado aqui porque abre o aplicativo e mexe nos dados do usuário.
6. **Assinatura do catálogo remoto** (opcional, adiada): o campo existe no formato; ligar a verificação exige gerar o par de chaves e publicar `catalogo.json.sig`.
7. **Versão do aplicativo e publicação:** a versão em `Directory.Build.props` é `1.6.0` (lançamento de 16 de dezembro de 2026; a Central estreou na 1.5.0): instaladores, release do GitHub, site e Microsoft Store seguem os procedimentos de `INSTALADOR.md` e `MICROSOFT_STORE.md`.

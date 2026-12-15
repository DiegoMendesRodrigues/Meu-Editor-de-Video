# Política de privacidade — Meu Editor de Vídeo

Última atualização: 5 de dezembro de 2026

Esta política se aplica ao aplicativo **Meu Editor de Vídeo** para Windows e Linux, desenvolvido por Diego Mendes Rodrigues,
distribuído pela Microsoft Store, pelo instalador próprio e pelos pacotes para Linux.

## Resumo

O Meu Editor de Vídeo **não coleta, não armazena em servidores e não compartilha** dados pessoais. Por padrão, todo o
processamento — inclusive os recursos de inteligência artificial — acontece no seu computador.

Existe **um recurso opcional que envia dados a terceiros: a IA na nuvem da Central de IA**. Ela vem **desligada** e só
funciona depois de você ligá-la, cadastrar a sua própria chave de API de um provedor e autorizar cada envio. Detalhes na
seção **IA na nuvem (opcional)**.

## Dados processados pelo aplicativo

- **Seus arquivos** (vídeos, fotos, áudios, textos, legendas e projetos `.med`) são abertos e processados somente no
  seu computador. Nada é enviado para a internet, exceto no caso da IA na nuvem, descrito abaixo, e somente com a sua autorização.
- **Configurações e arquivos de trabalho** (projetos recentes, preferências, cache de miniaturas e de proxies, cópias
  de recuperação, registros de erro, modelos de IA instalados e, se você usar a IA na nuvem, o histórico local de tarefas
  e de consumo) ficam gravados apenas no seu computador, nas pastas de dados do aplicativo. Você pode apagá-los a
  qualquer momento pelas configurações do aplicativo ou ao desinstalá-lo.
- O aplicativo **não usa conta**, **não exibe anúncios**, **não coleta dados de uso** e **não envia telemetria nem
  relatórios de erro**.

## Uso da internet

Sem a IA na nuvem, o aplicativo só acessa a internet em três situações.

**Verificar atualizações:** quando você usa **Ajuda › Verificar atualizações** ou, se a opção estiver ligada, a cada 30
dias ao abrir o programa. A consulta envia apenas o idioma da interface e o sistema operacional (Windows ou
Linux), para mostrar o link de download certo. Desligue a verificação automática nas configurações.

**Modelos de IA:** quando você abre a ferramenta **Baixar modelos de IA** e clica em **Instalar**. Nesse momento, ele baixa os arquivos dos modelos escolhidos diretamente dos endereços oficiais dos seus
autores (huggingface.co e github.com), por conexão segura (HTTPS), e confere a integridade de cada arquivo.

**Idiomas:** quando você abre **Instalar um novo idioma** em Configurações, o aplicativo lê a lista de idiomas no site oficial
(meueditordevideos.aplicativoia.online) e, se você escolher um, baixa o pacote dele por conexão segura (HTTPS), conferindo a
integridade do arquivo. Nada do seu projeto é enviado. Depois de instalado, o idioma funciona sem internet.

Nessas conexões, nenhum dado seu ou do seu projeto é enviado. Os servidores desses sites recebem apenas as informações
técnicas inerentes a qualquer download (como o endereço IP e o pedido do arquivo), conforme as políticas de
privacidade dos próprios sites. Depois de instalados, os modelos funcionam sem internet.

## IA na nuvem (opcional)

A **Central de IA** (Ferramentas › Central de IA) permite usar modelos de provedores externos — hoje OpenAI, Anthropic,
fal.ai, Runware, WaveSpeedAI, Magnific, HeyGen, Kie.ai, ElevenLabs, Alibaba Cloud (Model Studio), BytePlus (ModelArk) e Vidu, e outros que forem acrescentados ao catálogo — para gerar imagem, vídeo,
voz e texto. Esse recurso é diferente de todo o resto do aplicativo, porque **dados saem do seu computador**.

**O que garantimos:**

- **Desligada por padrão.** A IA na nuvem só funciona depois de você ligar a chave geral e habilitar cada provedor. Você
  pode desligá-la, no todo ou por provedor, a qualquer momento. O editor e todos os recursos locais funcionam sem ela e sem internet.
- **Sem envio silencioso.** Antes de cada envio, o aplicativo mostra o provedor e o endereço de destino, o modelo, cada
  arquivo, quadro ou texto que será enviado, a finalidade, o custo estimado e o que se sabe sobre a retenção. Só a sua
  confirmação autoriza, e ela vale apenas para aquele envio. Não há troca automática da IA local pela nuvem.
- **Sem intermediário.** O aplicativo envia os dados diretamente ao endereço do provedor escolhido, por conexão segura
  (HTTPS). O endereço de destino de cada provedor é fixo no programa e não pode ser alterado por arquivo de catálogo.
  Não existe servidor do aplicativo ou do desenvolvedor no caminho.
- **Sua chave, o seu cofre.** A chave de API é guardada somente no cofre de credenciais do sistema (Credential Manager no
  Windows, Secret Service no Linux), nunca em arquivo de configuração, de projeto ou de registro. Sem cofre disponível, a
  IA na nuvem não funciona. A chave só é enviada ao provedor a que pertence.
- **O que fica no computador.** Histórico de tarefas e de consumo (provedor, modelo, estado, custo estimado e reportado,
  identificador da tarefa), sem a chave e sem o texto dos pedidos. A mídia gerada que você importa passa a fazer parte do
  projeto, com a indicação de origem (provedor, modelo e tarefa); o texto do pedido não é gravado no projeto por padrão.
- **Arquivos que você escolhe enviar.** Imagens, vídeos e áudios de referência só saem do computador se você os escolher no
  formulário e confirmar a janela de consentimento, que mostra o nome, o tipo e o tamanho de cada um (nunca a pasta). O
  aplicativo confere a extensão e o conteúdo antes de enviar. Alguns provedores (hoje ElevenLabs e Runware, para vídeo e áudio
  de referência) guardam o arquivo enviado na **sua conta** até ele ser apagado: o aplicativo o apaga quando a tarefa termina
  e, se não houver conexão naquele momento, repete a tentativa depois; os identificadores desses arquivos ficam no histórico
  local de tarefas até a limpeza. Outros provedores guardam o arquivo pelo prazo das regras deles (segundo a documentação,
  24 horas na Kie.ai e 7 dias na WaveSpeedAI). Na Vidu, imagens locais seguem dentro da própria requisição (codificadas em Base64), sem endereço público.
- **Conteúdo recebido não é confiável.** Antes de importar, o aplicativo confere o tipo real, o tamanho e o local do arquivo
  baixado e nunca executa o que recebe.
- **Sem telemetria.** O aplicativo não envia ao desenvolvedor informação sobre o seu uso da IA na nuvem.

**O que não controlamos:** o que cada provedor faz com os dados depois de recebê-los — retenção, uso, treinamento de modelos,
local de processamento e cobrança — é definido pelos termos e pela política de privacidade do próprio provedor, e você
contrata o provedor diretamente, com a sua conta de API. Antes de usar um provedor, leia a política dele; quando o aplicativo
não conseguir saber algo (por exemplo, se há retenção), ele mostra "desconhecido" em vez de supor. Apagar o histórico local
não apaga cópias que o provedor tenha guardado. Não envie conteúdo que você não tem o direito de enviar nem dados pessoais
de terceiros sem base legal e sem informar os envolvidos.

**Endereços contatados com a IA na nuvem ligada:** apenas os dos provedores que você habilitou, e os endereços de download
dos resultados que eles próprios devolvem, quando pertencem a uma lista fixa do programa (por exemplo, os resultados da BytePlus vêm de endereços da própria BytePlus ou do serviço de armazenamento dela, em volces.com, e ficam disponíveis por 24 horas; o aplicativo baixa o arquivo para o seu computador). Para atualizar o catálogo de
modelos e preços, o aplicativo pode consultar o site oficial do programa, só quando você pede, sem enviar dados do projeto.

## Microsoft Store

Quando o aplicativo é obtido pela Microsoft Store, a Microsoft pode coletar informações sobre a aquisição, a
instalação e falhas, conforme a [Declaração de Privacidade da Microsoft](https://privacy.microsoft.com/pt-br/privacystatement).
Essas informações não são coletadas pelo aplicativo nem enviadas ao desenvolvedor de forma que identifique você.

## Seus direitos

O aplicativo não mantém dados seus em servidores do desenvolvedor, então não há o que acessar, corrigir ou excluir ali. Os dados
locais estão no seu computador e você os controla. Quanto aos dados enviados a um provedor de IA na nuvem, os direitos (acesso,
correção, exclusão, oposição, conforme a LGPD ou a lei aplicável) são exercidos junto ao próprio provedor.

## Crianças

O aplicativo não coleta dados de nenhum usuário, inclusive de crianças. A IA na nuvem não deve ser usada por menores sem a
supervisão do responsável, nos termos de cada provedor.

## Alterações nesta política

Mudanças nesta política serão publicadas neste mesmo endereço, com a data de atualização.

## Contato

Dúvidas sobre esta política: diego.m.rodrigues@gmail.com.

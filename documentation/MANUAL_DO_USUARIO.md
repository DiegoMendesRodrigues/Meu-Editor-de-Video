# Manual do usuário — Meu Editor de Vídeo

Este manual explica como instalar, usar e configurar o Meu Editor de Vídeo. Ele foi escrito para quem nunca editou vídeo antes. Os nomes de menus e botões são os mesmos que aparecem na tela.

Os textos em **negrito** são nomes de menus, botões e opções. O símbolo › separa os níveis de um menu: **Arquivo › Exportar…** significa abrir o menu Arquivo e escolher Exportar.

## Novidades das versões 1.6.0, 1.5.0 e 1.4.1

**Versão 1.6.0 (16 de dezembro de 2026): IA local para cor, voz, ampliação e máscaras.** A IA local roda no seu computador, sem enviar nada para a internet; só a Central de IAs, opcional, usa provedores externos.

- **Cor com IA:** **Corrigir cor automaticamente**, paletas de cor de um clique e **Combinar cor** na aba **IA Local › Cor**; a melhoria de imagem agora aceita também modelos Real-ESRGAN e APISR.
- **Ampliar vídeo (4×):** amplia o trecho do clipe com o modelo escolhido para o seu computador (placa de vídeo ou processador), com tempo estimado.
- **Voz:** **Aprimorar voz** e **Embelezar voz** em tempo real, cenários prontos calibrados pelo áudio do clipe, redução de ruído por IA e separação de voz e música. O áudio original continua na linha do tempo, em uma trilha silenciada.
- **Máscaras inteligentes:** o **Pincel inteligente** desenha a máscara do objeto com alguns cliques; **Acompanhar objeto** faz a máscara seguir o objeto no vídeo (e para sozinha num corte de cena); **Usar o objeto** aplica cor, desfoque ou preto e branco só no objeto ou só no fundo.
- **Remover objeto, cor do objeto e camada própria:** com uma máscara, **Remover o objeto** (MI-GAN) preenche o espaço com o fundo, **Corrigir a cor do objeto** corrige só a cor dele e **Objeto em camada própria** o leva para uma trilha acima. O acompanhamento ganhou **Continuar no próximo plano** e a estimativa de tempo mais exata.
- **Mais efeitos visuais:** onze efeitos novos em oito famílias (Cor e imagem, Cinematográficos, Iluminação, Distorção e glitch, Partículas e ambiente, Movimento e câmera, Composição e Transformação visual), com 59 predefinições prontas nas galerias da biblioteca: **Duotone**, **Isolar cor**, **Tilt-shift**, **Foco suave**, **Cinema**, **Iluminação**, **Sinal digital**, **Ambiente**, **Câmera**, **Composição** e **Estilo artístico**. Os efeitos com sorteio têm uma **Semente**, para o resultado ser igual no monitor e na exportação.
- **Acessórios no rosto:** em **Vídeo › Retocar**, o novo efeito **Acessórios no rosto** prende ao rosto óculos, chapéus, coroa, orelhas, bigode, barba, nariz de palhaço e máscara (15 modelos 2D, desenhados para o programa). O acessório acompanha o rosto no vídeo, quadro a quadro.
- **Zoom na gravação de tela:** durante a gravação, um toque em **Ctrl+Alt** amplia a tela em 25 %, dobra o tamanho do cursor e faz a imagem acompanhar o mouse; outro toque volta ao normal. A janela de gravação mostra as teclas de atalho antes de começar (no Windows).
- **Três provedores novos de IA remota:** **Alibaba** (Wan 3.0, Wan 2.7 e Wan 2.6, com um gerenciador de regiões), **BytePlus** (Seedance 2.5, 2.0 e 1.0) e **Vidu** (Vidu Q3 Pro, Q3 Turbo e Q3 Pro Fast). Veja a **Central de IAs Remotas e na Nuvem**.
- **Remover objeto mais rápido e mais seguro:** o modelo MI-GAN (cerca de 27 MB) preenche o fundo na placa de vídeo, em cerca de 0,04 s por quadro, e o programa avisa quando o acompanhamento da máscara termina antes do fim do clipe. O **Assistente virtual** também abre dentro da Central de IAs.
- O **Assistente virtual** agora também responde sobre as IAs: provedores, modelos, preços e comparações da Central de IA e as IAs locais.
- Um traço azul separa as seções das abas de Propriedades, e as tarefas demoradas mostram um aviso de andamento no topo do painel.
- **Imagem e áudio na BytePlus e na Vidu:** além de vídeo, os dois provedores agora geram imagens e áudio pela Central de IAs.
- **Central de IAs mais organizada:** oculte das listas os modelos que você não usa, continue acompanhando uma tarefa quando o provedor recusa o cancelamento e veja no simulador e no comparador as unidades de cobrança escritas por extenso.
- **O editor lembra onde você estava:** o painel de Propriedades, o layout, o zoom e os textos dos formulários de IA continuam como estavam quando você volta da Central de IAs.

**Versão 1.5.0 (7 de dezembro de 2026): IAs remotas e na nuvem.** A grande novidade é a **Central de IAs Remotas e na Nuvem**, que conecta o editor a provedores externos de inteligência artificial (OpenAI, Anthropic, fal.ai, Runware, ElevenLabs, WaveSpeedAI, Magnific, HeyGen e Kie.ai) para gerar imagem, vídeo e voz e escrever textos, com a sua própria chave de API. Ela vem desligada, e nada sai do seu computador sem a sua autorização a cada envio. Veja os detalhes em **Central de IAs Remotas e na Nuvem**, na seção **Inteligência artificial**.

![Catálogo de modelos, com os filtros, a lista de modelos e o formulário do modelo escolhido.](imagens/pt-BR/central-catalogo.jpg)

- **Visão geral, Provedores e Catálogo de modelos:** cadastre a chave de cada provedor, veja o saldo e filtre os modelos por provedor, tipo de conteúdo e o que o modelo faz.
- **Comparador de preços e Simulador de custos:** estime o custo antes de enviar qualquer coisa.
- **Consentimento a cada envio, limites de custo e Histórico de consumo:** você vê o que será enviado, controla quanto gasta e acompanha o consumo por período e por provedor.
- **Tarefas e Visualizador de testes:** acompanhe a geração, cancele quando o provedor permitir e veja e ouça o resultado antes de decidir o que fazer com ele.
- **Biblioteca de resultados:** cada resultado concluído é baixado uma única vez para a pasta Library, com miniatura, filtros e botões para inserir no projeto.
- **IA remota no editor:** a aba **IA Remota** do painel de Propriedades envia pedidos às IAs remotas usando o clipe selecionado e as suas mídias, e coloca o resultado sozinho na biblioteca do projeto e na linha do tempo.
- **Modelos de IAs Locais:** o menu **Ferramentas › Modelos de IAs Locais** gerencia os modelos que rodam no seu computador, que continuam funcionando sem internet.

**Versão 1.4.1 (4 de dezembro de 2026).**

- O download dos modelos de IA tenta de novo sozinho depois de uma falha de rede e explica o que fazer quando o arquivo saiu do ar.
- A janela de fala (legendas e voz) já vem com o idioma da interface e inclui francês e alemão.
- As galerias de **Filtros**, **Efeitos** e **Cor** mostram miniaturas feitas com quadros de vídeo reais, e a aba **IA Local** mostra o resultado do **Remover fundo**.
- Mais seis idiomas podem ser instalados a partir do site (italiano, indonésio, turco, tagalo, neerlandês e dinamarquês), com o manual no mesmo idioma.
- O programa roda no Windows 11 e no Linux (Debian 12 ou mais novo, Ubuntu 22.04 ou mais novo), com pacotes para Debian e Ubuntu, Fedora e Arch Linux.
- Corrigido o erro ao fechar o editor, e textos e traduções revisados nos seis idiomas.

## Primeiros passos

O Meu Editor de Vídeo roda no Windows 11 de 64 bits e no Linux de 64 bits (Debian 12 ou mais novo, Ubuntu 22.04 ou mais novo). No Windows, use um dos dois arquivos de instalação:

- **MeuEditorDeVideo-…-Setup.exe**: instalador completo. Recomendado para a maioria das pessoas.
- **MeuEditorDeVideo-…-x64.msi**: pacote do Windows Installer, para quem prefere instalar pelo padrão do Windows.

Execute o arquivo, siga as telas e, ao final, abra o programa pelo menu Iniciar. Não é preciso instalar mais nada separadamente.

> Se o Windows mostrar o aviso "O Windows protegeu o computador", clique em "Mais informações" e depois em "Executar assim mesmo". Esse aviso aparece em programas sem certificado de assinatura digital.

No **Linux**, instale o pacote **meu-editor-de-video_…_amd64.deb** com o comando `sudo apt install ./meu-editor-de-video_…_amd64.deb`; o apt instala junto as bibliotecas necessárias. Depois, abra o programa pelo menu de aplicativos ou com o comando `meu-editor-de-video`. Para a narração de textos, instale também o pacote `espeak-ng`.

### Requisitos do computador

Estes são os requisitos previstos na especificação do produto:

- **Mínimo:** Windows 11 de 64 bits, processador Intel Core i5 ou AMD Ryzen 5, 16 GB de memória RAM, placa de vídeo compatível com Direct3D e SSD com pelo menos 512 GB.
- **Recomendado:** Windows 11 de 64 bits, processador Intel Core i7 ou AMD Ryzen 7, 32 GB ou mais de memória RAM, placa de vídeo NVIDIA RTX ou AMD Radeon com 8 GB ou mais de memória de vídeo e SSD NVMe de 1 TB ou mais.

Uma placa de vídeo dedicada não é obrigatória para o programa funcionar, mas deixa a pré-visualização, a exportação e os recursos de inteligência artificial bem mais rápidos.

No Linux valem a mesma memória e o mesmo armazenamento, e os recursos de inteligência artificial rodam no processador.

### Ao abrir o programa

![Janela Bem-vindo ao Meu Editor de Vídeos, mostrada na primeira vez.](imagens/pt-BR/boas-vindas.jpg)

Na primeira vez (ou se alguma preferência estiver faltando ou vazia nas preferências do programa), aparece a janela **Bem-vindo ao Meu Editor de Vídeos**. Preencha **Nome Completo**, **Idioma do sistema**, **Tema** (Claro, Escuro ou Acompanhar o sistema operacional) e **Verificar mensalmente pelas novas atualizações** (Sim ou Não) e clique em **Salvar as preferências**. Todos os campos são obrigatórios e a janela só fecha depois de salvar. Se você escolher outro idioma, o programa reinicia nele. Depois, as preferências podem ser mudadas em **Ferramentas › Configurações… › Geral**.

O programa abre direto na tela de edição, com um projeto novo e vazio chamado "Sem título". Se existir uma cópia de um projeto que não foi fechado corretamente, o programa pergunta se você quer recuperá-la (veja a seção Salvar, salvamento automático e recuperação).

Os últimos cinco projetos abertos aparecem no menu **Arquivo**, entre separadores. Clique num deles para abrir. Se o arquivo tiver sido movido ou apagado, o programa avisa e o tira da lista.

### Criar um projeto

![Janela Novo projeto, com o modelo, o nome, a pasta e as configurações do vídeo.](imagens/pt-BR/criar.jpg)

1. Escolha **Arquivo › Novo projeto…**.
2. Escreva um nome em "Nome do projeto".
3. Escolha a pasta onde o projeto será guardado em "Pasta do projeto" (use **Procurar…** se quiser).
4. Escolha um "Modelo de projeto". Os modelos já trazem a resolução, a proporção e a taxa de quadros indicadas. Há modelos para vídeo horizontal (Full HD, 4K e cinema), vertical e quadrado, e modelos para plataformas como YouTube, Instagram, TikTok, WhatsApp e Facebook.
5. Se preferir, ajuste a resolução, a proporção, a taxa de quadros (FPS) e o perfil de cores manualmente.
6. Em "Armazenamento das mídias", escolha uma opção:
   - **Vincular mídias (arquivos ficam onde estão)**: o projeto guarda apenas o caminho dos arquivos. É o mais leve, mas os arquivos precisam continuar no mesmo lugar.
   - **Empacotar mídias no projeto (.med independente)**: as mídias são copiadas para dentro do projeto. Use se quiser levar o projeto para outro computador.
7. Clique em **Criar projeto**.

### Abrir um projeto existente

![Menu Arquivo, com Abrir… e a lista de projetos recentes.](imagens/pt-BR/abrir-existente.jpg)

Há três maneiras:

- Escolha **Arquivo › Abrir…** e selecione o arquivo .med.
- Clique num dos projetos recentes no menu **Arquivo**.
- Dê um duplo clique no arquivo .med no Explorador de Arquivos. O programa abre o projeto automaticamente.

## A tela de edição

Depois de criar ou abrir um projeto, a tela de edição aparece. Ela é dividida em áreas:

![Janela de edição: biblioteca, monitor, painel Propriedades e linha do tempo.](imagens/pt-BR/edicao.jpg)

- **Barra superior** (no topo da janela): à esquerda, os menus **Arquivo**, **Editar**, **Visualizar**, **Projeto**, **Ferramentas** e **Ajuda** e os botões **Salvar**, **Desfazer** e **Refazer**; no centro, o nome do projeto; à direita, **Tema**, **Fila de renderização**, **Exportar** e os botões de minimizar, maximizar e fechar a janela. Arraste a barra para mover a janela e dê um duplo clique nela para maximizar ou restaurar.
- **Biblioteca de mídias** (à esquerda): no alto ficam as abas Biblioteca de Mídias, Vídeos, Imagens, Áudios, Elementos Gráficos, Textos, Transições, Efeitos e Cor. Passe o mouse sobre uma aba para ver o nome completo. As mídias importadas aparecem em grade, com miniatura e duração.
- **Pré-visualização** (no centro, em cima): mostra o resultado do vídeo. Em cima ficam a resolução da pré-visualização, o botão Proxy e o botão **Maximizar o monitor**, que faz a pré-visualização cobrir a biblioteca e a linha do tempo (o painel Propriedades continua visível; clique de novo para restaurar); embaixo, a barra de posição (arraste para ir a qualquer ponto), os botões de reproduzir, pausar e avançar quadro a quadro, o volume, a captura de quadro (salva o quadro atual em PNG ou JPEG, na resolução do projeto; também em **Arquivo › Exportar quadro atual…**) e a tela cheia.
- **Propriedades** (à direita): mostra as informações e as configurações do item selecionado. Está dividida em abas: **Projeto** (resolução, taxa de quadros, duração, quantidade de mídias e clipes, arquivo), **Mídia**, **Vídeo**, **Texto**, **Composição**, **IA Local**, **IA Remota**, **Áudio**, **Efeitos**, **Cor** e **Histórico**. No canto inferior direito, os atalhos **Manual do usuário** e **Assistente virtual** abrem a ajuda com um clique.
- **Linha do tempo** (embaixo): onde você monta o vídeo. Cada linha horizontal é uma trilha. Há uma barra de ferramentas logo acima dela.

> Quando o nome do projeto aparece com a marca "● não salvo", existem alterações que ainda não foram gravadas. Use **Arquivo › Salvar** ou Ctrl+S.

### Recolher e abrir o painel de Propriedades

![Painel de Propriedades recolhido: só a faixa de ícones das abas, à direita.](imagens/pt-BR/painel-recolhido.jpg)

O painel de Propriedades, à direita, pode ficar recolhido: no lugar dele aparece uma faixa estreita só com os ícones das abas (Projeto, Mídia, Vídeo, Texto, Composição, IA Local, IA Remota, Áudio, Efeitos, Cor, Histórico) e, embaixo, os atalhos **Manual do usuário** e **Assistente virtual**. O programa abre assim, e com o painel recolhido a pré-visualização e a linha do tempo ganham espaço.

- **Recolher:** com o painel aberto, clique no botão **»** no canto superior direito dele. (No modo de layout **Vídeo** o painel não se recolhe.)
- **Abrir de novo:** clique no botão **«** no alto da faixa; o painel volta com a largura que tinha.
- **Abrir direto numa aba:** clique no ícone da aba que quer (por exemplo, **Cor**) e o painel abre já nela. **Manual do usuário** e **Assistente virtual** abrem a ajuda sem expandir o painel.

### Menus

![Menu Ferramentas aberto na barra de menus do editor.](imagens/pt-BR/menus.jpg)

- **Arquivo**: novo projeto, **novo a partir de modelo**, abrir, importar mídia, importar sequência de imagens, salvar, salvar como, criar cópia de segurança, exportar, fila de renderização, exportar quadro atual (PNG ou JPEG) e os cinco projetos recentes.
- **Editar**: desfazer e refazer; selecionar tudo; dividir; **juntar os cortes** (desfaz uma divisão: clique na régua sobre o ponto do corte; só fica disponível quando os dois lados são a continuação da mesma mídia, sem ajustes diferentes); recortar, copiar, colar no cursor e duplicar; excluir, excluir e fechar o espaço (só na trilha do clipe) e **excluir e juntar** (fecha o espaço em todas as trilhas, mantendo a sincronia; trilhas bloqueadas não se movem e a operação é recusada se um clipe de outra trilha ocupar parte do trecho removido).
- **Visualizar**:
  - **Modo do layout**: **Padrão**; **Linha do tempo** (a linha do tempo ocupa toda a largura); **Vídeo** (o monitor ocupa a metade direita, na altura toda).
  - **Qualidade de reprodução**: Automática, Completa, 1/2 ou 1/4.
  - **Nível de zoom no vídeo**: Ajuste (cabe no monitor) ou 10% a 400%; acima do tamanho do monitor aparecem barras de rolagem.
  - **Reproduzir/Pausar**, **Parar** (volta ao ponto onde a reprodução começou) e **Intervalo de reprodução em loop** (repete a seleção da linha do tempo ou, sem seleção, o projeto inteiro).
  - **Régua**: réguas em pixels do vídeo no alto e à esquerda da imagem.
- **Projeto**: empacotar mídias no projeto, **reenquadrar automaticamente**, **salvar como modelo**, **camada de ajuste**, **clipe composto**, **tela dividida**, **multicâmera** e localizar mídias ausentes (veja [Camadas de ajuste, clipes compostos, tela dividida e multicâmera](#camadas-de-ajuste-clipes-compostos-tela-dividida-e-multicâmera)).
  - **Salvar como modelo…** guarda uma cópia do projeto salvo nos seus modelos. **Arquivo › Novo a partir de modelo…** escolhe um modelo (seu ou de um pacote), pergunta onde salvar o projeto novo e abre a cópia; o modelo continua intacto.
  - **Reenquadrar automaticamente…** muda o formato do projeto (9:16 para Reels, TikTok e Shorts; 1:1; 4:5; 16:9) e reposiciona cada clipe de vídeo e imagem para cobrir o novo quadro. Em **Acompanhar**, escolha **Rosto**, **Corpo inteiro** ou **Centro do quadro**. Para acompanhar a pessoa, o programa usa o modelo de remoção de fundo e cria keyframes de posição, que você pode ajustar depois na aba Vídeo. Os textos ficam como estão. O andamento aparece na aba **IA Local**, e tudo se desfaz com um único Ctrl+Z.
- **Ferramentas**: mixer de áudio, editor de legendas, importar e exportar legendas, **texto para fala**, **analisar mídia**, **gravar tela, webcam e microfone**, **pacotes de conteúdo**, modelos de IA e configurações.
  - **Gravar tela, webcam e microfone…** grava a área de trabalho, uma webcam num canto da tela e o som de um microfone, tudo ao mesmo tempo, num arquivo MP4. Com mais de um monitor, escolha em **Tela a gravar** qual tela gravar (ou todas). Depois, em **O que gravar**, escolha **Tela inteira** ou **Apenas uma janela**; neste caso, escolha em **Janela a gravar** uma das janelas abertas na tela escolhida (janelas minimizadas não aparecem; deixe-a aberta e visível durante a gravação). A webcam ocupa um décimo da largura da tela gravada. Ao clicar em **Gravar**, o programa é minimizado e uma contagem 5, 4, 3, 2, 1 aparece no centro da tela antes de a gravação começar. Para parar, pressione **F10** (funciona com qualquer programa em primeiro plano); o programa volta a aparecer. A gravação vai para a pasta **Gravações** (ao lado do projeto ou em Vídeos › Meu Editor de Vídeo), entra na biblioteca (categoria Gravações) e, se a opção estiver marcada, na linha do tempo no cursor. Sem a tela, grava só a webcam. No Linux com Wayland, a tela não pode ser gravada e o F10 só funciona com o programa em primeiro plano. **Zoom durante a gravação (Windows):** com a gravação em andamento, dê um toque em **Ctrl+Alt** (as duas teclas juntas, sem outra tecla) para ampliar a tela em 25 %: o cursor dobra de tamanho, fica no centro da imagem ampliada e a imagem acompanha o mouse. Um novo toque volta ao normal. O zoom vai para o arquivo gravado. As teclas aparecem na janela antes de gravar e podem ser mudadas em **Configurações › Atalhos**.
  - **Pacotes de conteúdo…** instala, exporta e remove pacotes de figurinhas, títulos e modelos de projeto (arquivos .medpack). Um pacote é um ZIP com as pastas `figurinhas` (PNG, GIF, WebP, JPEG ou SVG), `titulos` (.medtitle) e `modelos` (.med) e, opcionalmente, um `pacote.json` com o nome (por exemplo `{"nome": "Festa Junina"}`). Os itens que você mesmo salva ficam no pacote **Meus itens**; use **Exportar…** para compartilhá-lo.
  - **Texto para fala…** transforma um texto em narração com as vozes instaladas no computador, sem internet. Digite o texto, escolha a **Voz** e a **Velocidade** e clique em **Gerar e inserir**: o áudio vai para a biblioteca (categoria Narração) e entra na posição do cursor, na primeira trilha de áudio livre ou numa trilha nova chamada Narração. Para ter mais vozes, como as em português, instale-as em **Configurações do Windows › Hora e idioma › Fala**. No Linux, a narração usa o espeak-ng (instale o pacote `espeak-ng`).
  - **Analisar mídia** dá etiquetas a todas as mídias da biblioteca: tipo, orientação (horizontal, vertical, quadrado), resolução (HD, Full HD, 4K), duração (curto, longo) e som. Com os modelos instalados, também **fala** ou **sem fala**, o número de **cenas** e **pessoa** ou **sem pessoas**. As etiquetas aparecem ao passar o mouse sobre a mídia e a caixa **Pesquisar…** da biblioteca também procura nelas.
- **Ajuda**: **Manual do usuário** (F1), **Assistente virtual** (Shift+F1), **Atalhos de teclado…**, **Informações do sistema…**, **Abrir pasta de logs**, **Licenças de terceiros**, **Sobre o Meu Editor de Vídeo**, **Suporte Técnico** (abre a página de atendimento no navegador, no idioma do programa), **Verificar atualizações** (consulta pela internet se a versão publicada é igual à instalada e, conforme seja igual ou diferente, mostra "Você está com a versão mais recente!" ou a janela **Nova versão disponível**, com a versão, os idiomas, os sistemas suportados, o autor e os links para baixar na Microsoft Store e no site AplicativosIA.Online; ao clicar em **Fechar essa janela**, a data da verificação é guardada). Em **Sobre o Meu Editor de Vídeo**, o ícone do LinkedIn abre o perfil do autor no navegador. Lá ficam também os links **Visite nosso website** (o site do programa, no idioma da interface) e **Visite o GitHub do Meu Editor de Vídeo** (o código-fonte).

O **Manual do usuário** abre este manual dentro do programa, sem internet. A lista à esquerda leva a cada assunto e Ctrl+F procura uma palavra. A janela pode ficar aberta enquanto você edita.

**Atalhos de teclado…** mostra os atalhos em uso, inclusive os que você mudou. **Informações do sistema…** mostra a versão, o Windows, o processador, a memória, a placa de vídeo, os modelos de IA e as pastas do programa; o botão **Copiar** leva tudo para a área de transferência, útil ao pedir ajuda.

## Importar mídia

Importar é trazer para o projeto os arquivos que você vai usar, como vídeos, fotos, músicas e gravações. Os arquivos originais não são alterados.

### Formatos aceitos

![Biblioteca de mídias com a resolução e a taxa de quadros de cada arquivo.](imagens/pt-BR/formatos.jpg)

- **Vídeo**: MP4, M4V, MOV, MKV, WebM, AVI, WMV, FLV, MPG e MPEG, M2TS, MTS, TS, 3GP, OGV, MXF e VOB.
- **Áudio**: MP3, WAV, AAC, M4A, FLAC, OGG, OGA, Opus, WMA, AIFF, AIF, AC3 e AMR.
- **Imagem**: JPG e JPEG, PNG, BMP, TIF e TIFF, WebP, TGA, JFIF e SVG.
- **GIF animado**: GIF.
- **Sequência de imagens**: uma série de fotos numeradas, como foto_0001.png, foto_0002.png e assim por diante.

Arquivos de outros formatos são recusados, com a mensagem "Formato de arquivo não suportado.".

### Como importar

![Editor com a biblioteca de mídias e o botão Importar Mídia.](imagens/pt-BR/importar.jpg)

1. Clique em **Importar Mídia** no painel da biblioteca, ou use **Arquivo › Importar mídia…** (atalho Ctrl+I).
2. Escolha um ou vários arquivos e confirme.
3. Acompanhe o progresso. A mensagem "Importando 3 de 10" mostra quantos arquivos já foram lidos.

Você também pode arrastar arquivos ou pastas do Explorador de Arquivos e soltá-los sobre a biblioteca de mídias. Quando o arquivo está sobre a área certa, aparece a indicação "Solte para importar".

Para uma sequência de imagens, use **Arquivo › Importar sequência de imagens…**. O programa reconhece a numeração automaticamente.

Cada mídia importada ganha uma miniatura. Ao selecionar uma mídia, a aba **Mídia** das propriedades mostra duração, resolução, taxa de quadros e outros dados do arquivo.

### Organizar a biblioteca

![Menu de contexto de uma mídia da biblioteca.](imagens/pt-BR/organizar.jpg)

- Use a caixa **Pesquisar…** para encontrar uma mídia pelo nome, pela categoria ou pelas etiquetas criadas em **Ferramentas › Analisar mídia** (por exemplo "fala", "pessoa" ou "vertical").
- Clique com o botão direito numa mídia para **Renomear…**, **Definir categoria…**, **Remover categoria**, **Adicionar à linha do tempo** ou **Remover do projeto**.
- Remover uma mídia do projeto não apaga o arquivo do computador.

### Mídia ausente

![Aviso de mídias não encontradas, com os botões Localizar… e Procurar em pasta…](imagens/pt-BR/ausente.jpg)

Se um arquivo foi movido, renomeado ou apagado, o projeto mostra o aviso "Algumas mídias do projeto não foram encontradas" ao ser aberto. O aviso também aparece na barra de status como "Mídias ausentes", com a quantidade de mídias afetadas. Para resolver:

1. Clique em **Localizar…** para indicar o arquivo, ou em **Procurar em pasta…** para o programa procurar nas pastas e subpastas que você escolher.
2. Se não quiser localizar agora, clique em **Continuar sem as mídias**. Os trechos ficam marcados como ausentes e podem ser localizados depois.

Você pode abrir essa janela a qualquer momento em **Projeto › Localizar mídias ausentes…**. Num projeto baixado da internet, o programa não procura mídias nem LUTs que estejam em outro computador da rede, porque só consultar esse computador já enviaria a ele os dados de acesso do Windows: essas mídias aparecem como ausentes, e as LUTs ficam desativadas. Se confiar na origem do projeto, localize as mídias nesta janela e ative as LUTs no painel **Propriedades**.

Para evitar esse problema ao levar o projeto para outro computador, use **Projeto › Empacotar mídias no projeto…**. Ele copia as mídias para dentro do arquivo do projeto.

### Proxies (versões leves para edição)

Um proxy é uma cópia leve de um vídeo grande, em 540p, usada só para a pré-visualização ficar mais fluida. A exportação sempre usa o arquivo original.

- Para criar um proxy, clique com o botão direito no vídeo na biblioteca e escolha **Gerar proxy de edição (540p)**.
- Para apagar um proxy, escolha **Excluir proxy**.
- No monitor, a opção **Usar proxies na pré-visualização** liga ou desliga o uso dos proxies.
- Em **Ferramentas › Configurações…**, você pode pedir que os proxies sejam gerados automaticamente para vídeos acima de 1080p.

## Editar na linha do tempo

A linha do tempo é onde o vídeo é montado da esquerda para a direita. O **cursor** (uma linha vertical) mostra o instante que está sendo visto na pré-visualização. Os pedaços de mídia colocados nas trilhas são chamados de clipes.

### Colocar mídias na linha do tempo

![Clipes de vídeo, áudio e texto colocados nas trilhas da linha do tempo.](imagens/pt-BR/colocar.jpg)

- Arraste uma mídia da biblioteca para uma trilha.
- Ou selecione a mídia na biblioteca e clique em **Adicionar à linha do tempo**, na barra de ferramentas. Imagens e áudios entram na posição do cursor: a imagem vai para uma trilha de Imagem livre, senão para uma trilha de vídeo vazia; o áudio vai para uma trilha de áudio livre nesse trecho. Se nenhuma servir, o programa cria uma trilha nova.

### Mover, cortar e dividir

![Menu de contexto de um clipe, com Dividir, Velocidade… e Excluir e fechar espaço.](imagens/pt-BR/mover.jpg)

- **Mover**: arraste o clipe para outro lugar da trilha ou para outra trilha do mesmo tipo.
- **Aparar o início ou o fim**: arraste a borda do clipe para encurtar ou alongar o trecho usado.
- **Dividir**: posicione o cursor no ponto desejado e clique em **Dividir** na barra de ferramentas, ou pressione S. O clipe é cortado em duas partes nesse ponto.
- **Juntar os cortes** (menu Editar): junta de novo as duas partes de um clipe dividido. Posicione o cursor sobre o ponto do corte; só funciona quando as duas partes são a continuação da mesma mídia, sem ajustes diferentes.
- **Excluir**: selecione o clipe e pressione Delete. Também é possível usar o botão **Excluir seleção**.
- **Excluir e fechar espaço**: apaga o clipe e puxa os clipes seguintes para preencher o vazio. Use Shift+Delete.
- **Cortar e ampliar**: selecione um clipe de vídeo ou imagem e clique no botão de corte na barra de botões da linha do tempo. Na janela que abre, arraste sobre o quadro para marcar a área que deve ficar no vídeo: arraste dentro da área para movê-la, use as alças dos cantos e das bordas para mudar o tamanho, ou arraste fora dela para desenhar outra. A barra de tempo percorre o clipe para escolher um quadro de referência. Em **Proporção**, escolha **Livre**, a proporção do projeto, a original ou uma fixa (16:9, 9:16, 1:1, 4:3, 3:4, 4:5); com proporção fixa, só os cantos mudam o tamanho. **Tamanho** mostra a área em pixels do vídeo. Ao clicar em **Aplicar**, a área marcada é ampliada para ocupar o quadro, centralizada; se a proporção dela for diferente da do projeto, sobram faixas. O giro e os keyframes de posição e escala do clipe são removidos, e o tamanho do projeto não muda. **Redefinir** volta ao quadro inteiro. Ctrl+Z desfaz.
- **Adicionar texto simples**: o botão **T** da barra de botões da linha do tempo cria um texto simples na posição do cursor e já abre a aba **Texto** das propriedades para você digitar e formatar.
- **Ferramentas de desenho**: o botão de formas abre um menu com **Retângulo**, **Seta**, **Elipse**, **Triângulo**, **Linha** e **Polígono**. A forma escolhida entra na posição do cursor, com 5 segundos, numa trilha de gráficos livre, e a aba **Vídeo** das propriedades abre para ajustar tamanho, cor e contorno.
- **Copiar, recortar, colar e duplicar**: use Ctrl+C, Ctrl+X, Ctrl+V e Ctrl+D. Ao colar, o clipe vai para a posição do cursor.

### Ímã e edição em cascata

![Barra de ferramentas da linha do tempo, com o ímã de alinhamento ligado.](imagens/pt-BR/ima.jpg)

- **Ímã de alinhamento** (tecla N): quando ligado, o clipe "gruda" nas bordas de outros clipes e no cursor, o que facilita encaixar as partes sem deixar espaços. O botão fica na barra de ferramentas.
- **Edição em cascata (ripple)**: quando ligada, mover ou aparar um clipe empurra os clipes seguintes, sem deixar buracos. A **linha do tempo magnética** (botão ao lado do ripple) vai além: depois de cada edição, os clipes das trilhas de vídeo e de imagem se encaixam um no outro, sem lacunas e sem sobreposições, na ordem de início; o primeiro clipe da trilha fica onde estava, o áudio ligado a um vídeo acompanha o deslocamento (se não colidir com outro clipe) e trilhas de áudio, texto, legendas, efeitos e trilhas bloqueadas não mudam. Ao ligar, o que já está na linha do tempo é encaixado de uma vez, e **Desfazer** volta ao estado anterior.

### Trilhas

![Botão Adicionar trilha aberto, com os tipos de trilha.](imagens/pt-BR/trilhas.jpg)

As trilhas são as linhas horizontais da linha do tempo. Para adicionar uma trilha, clique no botão **Adicionar trilha** e escolha o tipo (toda trilha nova, criada por você ou pelo programa, entra no topo, acima de todas as outras):

- **Trilha de vídeo**
- **Trilha de áudio**
- **Trilha de imagem**
- **Trilha de texto**
- **Trilha de legenda**
- **Trilha de efeitos**

Em cada trilha, no cabeçalho à esquerda, há três botões:

- **Ocultar**: esconde a trilha na pré-visualização.
- **Mudo**: silencia a trilha de áudio.
- **Bloquear**: impede alterações na trilha, para evitar mexer no que já está pronto.

Clique com o botão direito no nome da trilha para **Renomear trilha…** ou **Remover trilha**. Para mudar a ordem das trilhas, arraste o nome de uma trilha para cima ou para baixo (ou use **Mover trilha para cima** e **Mover trilha para baixo** no mesmo menu). A trilha de cima aparece na frente.

### Agrupar e vincular

- **Agrupar** (Ctrl+G): une vários clipes para que se movam juntos. Use **Desagrupar** (Ctrl+Shift+G) para separar.
- **Vincular áudio e vídeo**: faz o áudio de um vídeo seguir o vídeo. Use **Desvincular áudio e vídeo** para separar.

### Velocidade do clipe

Clique com o botão direito no clipe e escolha **Velocidade…** para deixá-lo mais rápido ou mais lento. Na aba **Vídeo** das propriedades, a lista de velocidades vai de 0,25× (câmera lenta) a 8× (acelerado).

### Ativar e desativar clipes

![Clipe desativado na linha do tempo, esmaecido e com o símbolo ⊘.](imagens/pt-BR/ativar.jpg)

Clique com o botão direito no clipe e escolha **Ativar/desativar clipe**. Um clipe desativado continua na linha do tempo (esmaecido e com o símbolo ⊘), mas não aparece nem soa na reprodução e na exportação.

### Camadas de ajuste, clipes compostos, tela dividida e multicâmera

![Menu Projeto, com camada de ajuste, clipe composto, tela dividida e multicâmera.](imagens/pt-BR/camadas.jpg)

- **Camada de ajuste** (**Projeto › Adicionar camada de ajuste**): cria, no cursor, um clipe de 5 segundos numa trilha de efeitos. Os efeitos e a correção de cor colocados nele valem para **todas as trilhas abaixo**, durante o tempo do clipe. Selecione a camada e adicione efeitos nas abas **Efeitos** e **Cor**. A opacidade da camada dosa o efeito e as máscaras limitam a área. Estique ou mova a camada como qualquer clipe.
- **Clipe composto** (**Projeto › Criar clipe composto…** ou menu de contexto): junta os clipes selecionados (com os áudios vinculados) num único clipe, que se move, corta e recebe efeitos como um só. As trilhas e as posições originais ficam guardadas dentro dele. **Desfazer clipe composto** devolve os clipes à linha do tempo, em trilhas novas, só com o trecho que o clipe composto mostrava. O som do clipe composto acompanha a velocidade, a curva de velocidade (Time Warp) e a inversão do próprio clipe composto, como o de um clipe comum.
- **Tela dividida** (**Projeto › Tela dividida**): selecione de 2 a 4 clipes de vídeo ou imagem, cada um numa trilha diferente, e escolha um modelo: **2 lado a lado**, **2 empilhados**, **3 colunas**, **3 faixas**, **1 grande e 2 pequenos** ou **4 em grade**. Cada clipe (na ordem das trilhas, de cima para baixo) é ampliado para cobrir a sua parte do quadro e recortado no excesso. Ajuste depois a posição e o recorte na aba Vídeo.
- **Multicâmera** (**Projeto › Multicâmera**): coloque cada câmera numa trilha de vídeo, sincronizadas (por exemplo, com **Sincronizar pelo áudio**). Durante a reprodução ou parado, escolha **Câmera 1** a **Câmera 4** (Alt+1 a Alt+4, com o foco na linha do tempo) para mostrar aquela câmera **a partir do cursor**: o programa corta todas as câmeras no cursor e desativa as outras. A câmera 1 é a trilha de vídeo mais alta com clipe no cursor. O áudio não muda.

### Cor do clipe

Para identificar clipes de um jeito visual, selecione um ou mais clipes, clique com o botão direito e escolha **Cor do clipe**. A cor fica salva no projeto e pode ser desfeita com Ctrl+Z. Escolha **Automática (pelo tipo)** para voltar à cor padrão (vídeo, imagem, áudio ou texto).

Projetos com cores de clipe usam o formato 1.3. Versões anteriores do programa abrem esses projetos com um aviso e ignoram as cores.

### Marcadores

Marcadores são lembretes na régua de tempo, úteis para anotar pontos importantes, como o início de uma fala.

- Posicione o cursor e clique em **Adicionar marcador** ou pressione M.
- Clique com o botão direito no marcador para **Renomear marcador…** ou **Remover marcador**.

### Zoom da linha do tempo

Use os botões de zoom na barra de ferramentas, ou os atalhos:

- Aproximar: Ctrl + tecla de mais (ou + do teclado numérico)
- Afastar: Ctrl + tecla de menos (ou - do teclado numérico)
- Ajustar à janela: Shift+Z

### Desfazer e refazer

- **Desfazer** (Ctrl+Z) e **Refazer** (Ctrl+Y ou Ctrl+Shift+Z) voltam e avançam as últimas ações.
- A aba **Histórico**, nas propriedades, mostra a lista de ações feitas. Clique numa delas para voltar o projeto àquele ponto.

### Navegar pelo vídeo

- Espaço: reproduz ou pausa.
- Setas para a esquerda e para a direita: voltam ou avançam um quadro.
- Shift com as setas: voltam ou avançam um segundo.
- Cima e baixo: vão para o corte anterior e para o próximo corte.
- Home e End: vão para o início e para o fim.

## Efeitos visuais, texto e transições

Para aplicar um efeito, selecione o clipe na linha do tempo e use as abas das propriedades. Você também pode usar as seções da biblioteca, como **Efeitos**, **Cor** e **Transições**: clique duas vezes num item para aplicá-lo no cursor ou ao clipe selecionado, ou use o botão **Aplicar ao clipe selecionado**. Efeitos e transições também valem para imagens, figurinhas e textos, e a aba **Cor** ajusta as cores de imagens e figurinhas. Ao inserir um clipe, o painel de propriedades abre sozinho na aba certa: **Texto** para textos, **Vídeo** para vídeos, imagens e figurinhas, e **Áudio** para áudios.

![Biblioteca de transições ao lado do monitor e da linha do tempo.](imagens/pt-BR/transicoes.jpg)

A seção **Efeitos** da biblioteca mostra os efeitos de vídeo prontos em miniaturas, separados por categoria (escolha a categoria na lista acima das miniaturas): **Tendências**, **Aberturas**, **Encerramentos**, **Amor**, **Festa**, **Borda**, **Destaque**, **Distorção**, **Falha digital**, **Cintilação**, **Grunge**, **Lupa**, **Luz**, **Retrô**, **Tremido**, **Slides**, **Tela dividida**, **Temporizador**, **Visor** e **Utilitários** (desfoque, nitidez, vinheta, chroma key e os outros efeitos básicos). Cada miniatura mostra o efeito aplicado a um quadro de vídeo real; nos efeitos de movimento, como o **Tremido**, a miniatura sobrepõe instantes vizinhos para indicar o movimento. Os efeitos são animados pelo tempo do clipe: as **Aberturas** revelam o vídeo no início do clipe, os **Encerramentos** o escondem no fim e o **Temporizador** acompanha a duração do clipe. Depois de aplicado, o efeito aparece na aba **Efeitos** das propriedades, onde você escolhe o estilo, a intensidade, a velocidade, a cor e outros ajustes.

A seção **Filtros** da biblioteca (ao lado de **Efeitos**) traz looks prontos que mudam de uma vez a cor, o clima e o estilo do vídeo ou da imagem, sem ajustar cada parâmetro. Escolha a categoria na lista acima das miniaturas: **Básico**, **Destaques**, **Monocromático**, **Estilo de vida**, **Cinematográfico**, **Retrô**, **Primavera**, **Ambientes internos**, **Noturno** e **Criativos**. Cada miniatura mostra o filtro aplicado a um quadro de vídeo real de uma praia. Selecione o clipe e clique duas vezes no filtro (ou use **Aplicar ao clipe selecionado**). O filtro é feito de efeitos comuns (ajustes de cor, curvas, rodas de cor, vinheta, granulado, brilho suave), que aparecem na aba **Efeitos** das propriedades: lá você ajusta ou remove cada um.

### Aba Vídeo

![Aba Vídeo das propriedades do clipe, com a transformação e o 3D.](imagens/pt-BR/aba-video.jpg)

Esta aba reúne as configurações de movimento e tempo do clipe:

- **Transformação**: posição X e Y, escala, rotação e opacidade. Ao lado de cada valor há um botão ◇ que cria um keyframe. Também dá para fazer isso direto no monitor: com o clipe selecionado na linha do tempo, arraste-o dentro do vídeo para movê-lo, arraste a alça redonda acima da caixa para girá-lo (com Shift, de 15° em 15°) e, em imagens, figurinhas, vídeos e formas, arraste um canto para mudar o tamanho. Textos só se movem e giram.
- **Keyframes**: um keyframe guarda um valor num instante específico. Quando há keyframes, o programa muda o valor gradualmente entre eles. Use **Keyframe anterior** e **Próximo keyframe** para navegar entre eles, e **Interpolação** para escolher a curva: Suave (entrada e saída), Linear, Acelerando, Desacelerando ou Manter (salto).
- **3D (perspectiva)**: giro X, giro Y e profundidade, para dar sensação de profundidade ao clipe. O botão **Virar cartão 3D** faz o clipe girar como um cartão. Não é um modelo 3D completo.
- **Animações prontas**: efeitos de movimento prontos para aplicar, como entrar pela esquerda, aparecer com zoom, Ken Burns (zoom lento), pulsar, girar, balançar, quicar e surgir e sumir.
- **Recorte**: corta as bordas do vídeo pela esquerda, pelo topo, pela direita e pela base. Os controles só escondem as bordas; o tamanho do projeto continua o mesmo. Para o vídeo realmente ficar com o tamanho recortado, clique em **Aplicar recorte ao vídeo**: o projeto passa a ter o tamanho da área recortada, em pixels do vídeo original (uma gravação 1920×1080 sem 25% da esquerda fica com 1440×1080), a área recortada preenche o quadro e a exportação sai com essas dimensões. Textos e outros clipes acompanham. O clipe não pode estar girado nem ter keyframes de posição ou escala. Ctrl+Z desfaz.
- **Mistura**: modo de mistura com outras camadas, como Multiplicar, Tela, Sobrepor, Luz suave, Adicionar, Escurecer, Clarear e Diferença. Logo abaixo, **Track Matte** usa outra trilha como fonte fosca (máscara) do clipe, para preenchimentos de texto, revelações de logotipo, transições de luma e efeitos em camadas: escolha em **Selecionar trilha** a trilha que serve de máscara (vídeo, imagem, texto ou legenda) e em **Compor usando** o modo, **Alpha Matte** (aparece onde a trilha cobre, pela transparência) ou **Luma Matte** (aparece onde a trilha é clara; o escuro some); **Inverter** mostra o clipe onde a trilha não cobre. Enquanto um clipe usa a trilha como máscara, ela não aparece sozinha, e sem clipe da trilha-fonte no instante a máscara fica vazia.
- **Fades**: **Entrada gradual** e **Saída gradual**, de 0 a 10 segundos, para o clipe surgir e desaparecer suavemente.
- **Velocidade**: velocidades predefinidas ou outra velocidade. Abaixo de 1×, a opção **Câmera lenta suavizada** mistura quadros vizinhos para reduzir os saltos. **Reproduzir ao contrário** mostra o clipe do fim para o começo, com o áudio vinculado também invertido (também no menu de contexto do clipe; o clipe ganha o símbolo ◀ na linha do tempo). Não vale para quadros congelados. Ao contrário, o programa decodifica o trecho anterior em blocos e usa até 192 MB de memória por vídeo; em vídeos longos, use proxies para a reprodução ficar mais fluida.
  - **Câmera lenta por interpolação (fluxo óptico)**: abaixo de 1×, cria os quadros intermediários acompanhando o movimento, o que fica mais fluido que a simples mistura. Não precisa de modelo, mas deixa a reprodução e a exportação mais lentas.
  - **Curva**: curva de velocidade (speed ramping). Escolha **Montagem**, **Herói**, **Bala**, **Pulo**, **Acelerar** ou **Desacelerar** para o clipe acelerar e desacelerar dentro dele, sem mudar a duração nem o trecho usado do vídeo. **Constante (sem curva)** volta ao normal. Para uma câmera lenta que acelera e desacelera suavemente (Time Warp), escolha **Lenta no meio**, **Acelera no fim** ou **Pulso**, ou marque **Time Warp: suavizar a curva** em qualquer curva; o gráfico abaixo é um editor da curva: o eixo horizontal é o tempo do clipe e o vertical a velocidade (de 0,1× a 10×, com a linha tracejada em 1×). Arraste um ponto para mudar o instante e a velocidade dele; clique duas vezes num lugar vazio para criar um ponto e clique duas vezes num ponto (ou selecione-o e use Delete) para removê-lo, sempre sobrando pelo menos dois pontos. Com o teclado, Tab passa de um ponto ao outro e as setas movem o ponto selecionado (com Shift, em passos maiores). O texto abaixo do gráfico mostra o ponto selecionado em números, e um arraste inteiro vale um único Desfazer. A duração do clipe na linha do tempo não muda. Com curva, o áudio do clipe acompanha a velocidade (fica mais agudo quando acelera e mais grave quando desacelera; a opção de preservar o tom não vale com curva). Ao dividir ou aparar o clipe, cada parte continua com o pedaço certo da curva, sem mudar o que aparece em cada instante; **Juntar os cortes** volta a juntar partes da mesma curva.
  - **Desfoque de movimento**: rastro de movimento quando a posição, a escala ou a rotação estão animadas por keyframes. Em 100%, o rastro cobre o intervalo de um quadro inteiro.
- **Congelar quadro**, **Repetir trecho**, **Preencher quadro**, **Girar 90°** e **Espelhar** na horizontal e na vertical.
- **Transição de entrada**: aplica uma transição entre este clipe e o clipe que vem antes dele na mesma trilha. Para usar, os dois clipes precisam estar encostados. Você escolhe a transição e a **Duração da transição**. Se não houver clipe encostado antes (uma imagem, figurinha ou texto isolado), a transição é de entrada: começa no início do clipe e o revela sobre as trilhas de baixo.

- **Rastreamento de câmera**: escolha **Cabeça** ou **Corpo**, e uma câmera virtual acompanha essa parte da pessoa. Ajuste:
  - **Corte automático (zoom)**: aproxima a imagem do alvo.
  - **Seguir o movimento**: quanto a câmera segue o alvo (em 0%, ela fica no centro).
  - **Agitar**: tremor de câmera em torno do alvo.
  - **Fundo desfocado**: desfoca tudo o que não é a pessoa.

  O rastreamento usa o mesmo modelo de recorte de pessoa da aba **IA Local** (instale-o em **Modelos de IA**, se ainda não tiver). Sem o modelo ou sem pessoa no quadro, a câmera fica no centro e o fundo não é desfocado. O efeito também aparece na lista de efeitos aplicados da aba **Efeitos**.
- **Retocar**: retoque do rosto da pessoa, quadro a quadro. Clique em **Beleza**, **Maquiagem** ou **Desfocar rostos** para adicionar o efeito ao clipe; os ajustes aparecem logo abaixo.
  - **Desfocar rostos**: encontra o rosto em cada quadro e o esconde com **Desfoque**, **Pixelizar** ou **Tarja preta**. Ajuste a **Intensidade** e o **Tamanho da área**. Funciona com um rosto por quadro.
  - **Beleza**: **Pele · suavizar** e **Pele · clarear**, **Linhas de expressão** e **Bolsas abaixo dos olhos** (suavizam essas áreas), e ajustes de forma: **Rosto · afinar**, **Olhos · aumentar**, **Nariz · afinar**, **Boca · tamanho** e **Sobrancelhas · erguer** (valores negativos fazem o contrário).
  - **Maquiagem**: escolha um **Look** pronto (Natural, Glamour, Noite ou Rosado) ou **Nenhum**, e ajuste cada item: **Cílios**, **Sombra de olhos**, **Delineador**, **Sobrancelhas**, **Batom**, **Blush**, **Contorno**, **Realces**, **Cor dos olhos** e **Sardas**. Sombra, sobrancelhas, batom, blush e íris têm cor própria. Um item com valor acima de 0% usa o seu valor e a sua cor; com 0%, vale o que o look define.
  - **Acessórios no rosto**: escolha um acessório na galeria e ajuste **Escala**, **Deslocar na horizontal**, **Deslocar na vertical**, **Girar** e **Opacidade**. Com **Seguir a inclinação da cabeça** ligado, o acessório gira junto com o rosto. O efeito é 2D (posição, tamanho e giro no plano) e usa o maior rosto do quadro; sem rosto, nada aparece.

  O retoque usa o modelo **Face Mesh V2**, que localiza 478 pontos do rosto. Instale-o em **Ferramentas › Modelos de IAs Locais › Baixar modelos…** (cerca de 5 MB). Se o modelo de recorte de pessoa estiver instalado, ele ajuda a encontrar a cabeça no quadro. Sem o modelo Face Mesh ou sem rosto visível, o quadro fica como está. O retoque funciona melhor com o rosto de frente e ocupando uma boa parte da imagem.

As transições disponíveis são: Corte seco, Dissolver, Escurecer e clarear (fade), Zoom, Deslizar (para a esquerda, a direita, cima e baixo), Empurrar (para a esquerda e para a direita), Cortina (para a esquerda, a direita, cima e baixo), Círculo, Losango, Relógio e Persianas.

### Efeitos

![Efeitos de vídeo por categoria na biblioteca e a aba Efeitos das propriedades.](imagens/pt-BR/efeitos.jpg)

A aba **Efeitos** tem duas partes. Em cima, uma grade com uma miniatura de cada efeito, que mostra o resultado num quadro de vídeo real: clique numa delas para adicionar o efeito ao clipe. Embaixo, a lista **Efeitos aplicados**, na ordem em que os efeitos são processados. Cada efeito da lista tem controles deslizantes para os ajustes, e os botões **Mover para cima**, **Mover para baixo** e **Remover efeito**. A seta à esquerda do nome mostra ou oculta os ajustes. Dê um duplo clique num controle deslizante para voltar ao valor padrão. Nos ajustes de cor, uma faixa colorida sob o controle mostra o efeito do valor (por exemplo, azul a laranja na temperatura).

Efeitos visuais disponíveis:

- **Desfoque**, **Nitidez**, **Vinheta**, **Preto e branco**, **Sépia**, **Negativo**, **Pixelizar**, **Granulado**, **Posterizar** e **Brilho suave**.
- **Chroma key**: remove um fundo verde, azul ou de outra cor escolhida. Tem tolerância, suavidade da transição, suavização das bordas, remoção do reflexo da cor e a opção de deixar o fundo transparente ou com cor sólida.
- **Refinar bordas**: contrai ou expande a borda da transparência, suaviza e limpa a cor das bordas. Use depois do chroma key ou de uma máscara.
- **Reenquadrar 360°**: transforma um vídeo 360° (equirretangular, com largura igual ao dobro da altura) numa vista comum. Ajuste a **Direção**, a **Inclinação**, o **Giro** e o **Campo de visão** e escolha a **Proporção da vista** (16:9, 9:16, 1:1, 4:3 ou 4:5). Crie keyframes nesses valores para a câmera virtual se mover pelo vídeo.
- **Correção de lente**: corrige a curvatura das linhas retas causada por lentes grande-angulares e câmeras de ação (valores negativos) ou por teleobjetivas (positivos). **Zoom para esconder as bordas** amplia a imagem para tirar os cantos vazios.
- **Redução de ruído de vídeo**: suaviza o granulado de gravações com pouca luz. **Preservar detalhes** mantém mais textura.
- **Famílias de efeitos prontos:** nas galerias da biblioteca, os efeitos novos ficam em oito famílias: **Cor e imagem**, **Cinematográficos**, **Iluminação**, **Distorção e glitch**, **Partículas e ambiente**, **Movimento e câmera**, **Composição** e **Transformação visual**. Cada família tem predefinições; ao aplicar uma, os ajustes aparecem na lista **Efeitos aplicados** e podem ser mudados.
- **Cor e imagem:** **Duotone** (duas cores, uma nas sombras e outra nos realces), **Isolar cor** (só uma cor fica colorida), **Tilt-shift** (uma faixa nítida e o resto desfocado, como numa miniatura) e **Foco suave**.
- **Efeitos com estilos** (cada um tem um seletor de estilo e ajustes): **Cinema** (grão de filme, queima de filme, anamórfico, bokeh, aberração cromática), **Iluminação** (raios, varredura de luz, flash, pulso), **Sinal digital** (ruído, interferência, tela de tubo, corrupção de dados), **Ambiente** (poeira, névoa, fumaça, faíscas, brasas, glitter, folhas), **Câmera** (desfoque de movimento e de zoom, dolly zoom, câmera na mão, rastros, linhas de velocidade), **Composição** (cantos arredondados, reflexo na água, moldura dupla) e **Estilo artístico** (desenho animado, esboço, quadrinhos, contorno neon, silhueta, câmera térmica, holograma, raio-X, aquarela, pintura a óleo).
- Os efeitos com sorteio (grão, faíscas, ruído e outros) têm o ajuste **Semente (muda o sorteio)**: com a mesma semente o resultado é igual no monitor e na exportação, e outra semente muda o sorteio. Esses efeitos se animam sozinhos conforme o tempo do clipe.
- **Visualizador de áudio**: barras (normais ou espelhadas) ou uma onda que dançam com o som de uma música. Ao adicionar, escolha a música da biblioteca; ela precisa estar na linha do tempo. Ajuste o número de barras, a altura, a cor e a opacidade. Use num clipe de vídeo ou imagem (por exemplo, um fundo).

Nas abas **Efeitos** e **Cor**, a opção **Comparar antes/depois no monitor** mostra, à esquerda de uma linha no monitor, o vídeo sem efeitos e sem correção de cor, para você comparar. Arraste a alça da linha para a direita ou para a esquerda para mudar a divisão.

**Animar um ajuste de efeito:** ao lado de cada controle deslizante de efeito visual há um botão ◇ (keyframe). Posicione o cursor no instante desejado e clique nele: o ajuste passa a ser animado e o botão vira ◆ onde há keyframe. Daí em diante, mover o controle em outro instante cria ou atualiza o keyframe ali, e o programa muda o valor gradualmente entre eles (antes do primeiro e depois do último keyframe vale o valor do keyframe mais próximo). Com o ajuste animado aparecem também os botões ◀ e ▶ (ir ao keyframe anterior ou seguinte), e ✕ (remover toda a animação do ajuste, mantendo o valor do instante atual). Clicar no ◆ remove o keyframe do instante. Os keyframes aparecem como losangos na base do clipe na linha do tempo e acompanham o clipe quando você o move. Ao dividir o clipe, cada parte fica com a animação certa; ao aparar o início, a animação acompanha o conteúdo; mudar a velocidade não altera os tempos dos keyframes. Só controles deslizantes de efeitos visuais podem ser animados (não seletores de estilo, cores, curvas nem efeitos de áudio). Um arquivo salvo com animação de efeitos e aberto numa versão anterior do programa perde só essa animação.

Os cartões das opções já aplicadas ao clipe ficam com a borda em destaque. Um duplo clique num cartão aplicado desaplica a opção: remove o efeito ou, numa predefinição de cor, os ajustes que ela criou (desde que você não os tenha alterado).

### Cor

![Painel Cor com os ajustes do clipe selecionado.](imagens/pt-BR/cor.jpg)

A aba **Cor** começa pelas **Predefinições**: Preto e branco, Noir, Cinema, Vívido, Quente, Frio, Desbotado, Retrô e Claro e arejado. Clique numa miniatura, que mostra o estilo aplicado a um quadro de vídeo real, para aplicar o estilo ao clipe. A predefinição entra na lista de correções aplicadas como ajustes comuns, que você pode alterar ou remover; **Desfazer** (Ctrl+Z) volta tudo de uma vez.

Abaixo, em **Ferramentas de cor** (e na seção **Cor** da biblioteca), ficam as ferramentas de correção de cor:

- **Ajustes de cor**: exposição, brilho, contraste, saturação, temperatura, tonalidade (verde ou magenta), matiz, sombras e realces.
- **Balanço de branco**: indique a cor que deveria ser cinza neutro, e o programa corrige a dominante.
- **Curvas**: curvas de tons do vídeo inteiro e por canal (vermelho, verde e azul).
- **Rodas de cor**: ajuste separado das sombras, dos tons médios e dos realces.
- **LUT 3D (.cube)**: aplica uma tabela de cores no formato .cube, muito usada para dar um estilo ao vídeo. Escolha a intensidade com o controle deslizante.
- **HSL**: ajusta matiz, saturação e luminância de cada faixa de cor (vermelho, laranja, amarelo, verde, ciano, azul, roxo e magenta) sem mexer nas outras, por exemplo só o azul do céu. Cinzas, preto e branco não mudam.
- **HDR**: aspecto HDR, que recupera sombras e realces e reforça os detalhes. Tem intensidade, sombras, realces, detalhes e vivacidade.
- **Visão noturna**: melhora vídeos feitos à noite. Em **Escura**, clareia as sombras e recupera detalhes sem estourar as luzes; em **Iluminada**, reduz o ruído e controla letreiros e postes muito claros. Tem tipo de cena, intensidade, reduzir ruído e proteger realces.
- **Corrigir cor automaticamente** e **Paletas de cor**: na aba **IA Local**, na seção **Cor**, o botão **Corrigir cor automaticamente** analisa alguns quadros do clipe e acrescenta um efeito **Ajustes de cor** com exposição, contraste, dominante de cor e saturação já acertados (sem modelo de IA, só neste computador); se a cor já estiver equilibrada, nada é alterado. Abaixo, as **Paletas de cor** (Preto e branco, Cinema, Quente, Frio e outras) aplicam um estilo com um clique. Os valores continuam editáveis na aba **Cor**, e **Desfazer** (Ctrl+Z) volta tudo.
- **Combinar cor**: iguala a cor e o contraste de um clipe aos de outro. Selecione o clipe e use **Combinar cor com o clipe anterior** na aba **IA Local**: o programa compara três quadros de cada clipe e cria o efeito, com ganho e deslocamento por canal. Ajuste a **Intensidade** para um meio-termo.


![Aba IA Local, seção Cor: Corrigir cor automaticamente, paletas de cor de um clique e Combinar cor com o clipe anterior.](imagens/pt-BR/ia-local-cor.jpg)

### Máscaras, rastreamento e estabilização

![Aba Composição, com máscaras, rastreamento de movimento e estabilização.](imagens/pt-BR/mascaras.jpg)

Esses recursos ficam na aba **Composição**. Eles funcionam para vídeos, imagens, textos e elementos gráficos.

- **Máscaras**: crie uma forma com **+ Retângulo**, **+ Elipse** ou **+ Livre** (pontos, com Ctrl+clique no monitor). A máscara recorta o que aparece do clipe. Você pode somar, subtrair ou fazer a interseção de máscaras, inverter a máscara e suavizar o contorno.
- **Pincel inteligente**: em **+ Pincel inteligente**, passe o pincel sobre qualquer objeto no monitor (uma pessoa, um chapéu, um carro) e a IA desenha a máscara dele na hora. Clique ou arraste para incluir; **Alt+clique** ou botão direito exclui o que ficou de fora. **Enter** (ou **Aceitar**, na barra sobre o monitor) cria a máscara, **Esc** cancela e **Backspace** desfaz o último ponto. A máscara criada é uma máscara livre comum: ajuste os pontos, a suavização, a inversão e a forma-chave como nas outras. O quadro usado é o do cursor, e mover o cursor cancela o pincel. Se o modelo de seleção inteligente (SAM 2, cerca de 190 MB) ainda não estiver instalado, a própria seção mostra o botão **Instalar o modelo de seleção inteligente**. Tudo roda neste computador.
- **Acompanhar o objeto no vídeo**: com uma máscara livre selecionada, em **Acompanhar o objeto no vídeo** escolha o **Sentido** (do cursor até o fim, até o início, ou clipe inteiro) e o **Modo** (Rápido, Equilibrado ou Preciso) e clique em **Acompanhar objeto**. A máscara segue o objeto e ganha formas-chave. Para corrigir, ajuste a forma num quadro e acompanhe de novo dali. Com placa de vídeo leva cerca de 0,2 s por quadro processado; no processador, cerca de 2 s. O acompanhamento mostra o tempo estimado antes de começar e para sozinho num corte de cena (a máscara não é alterada dali em diante). Se o objeto desaparece num corte de cena, o acompanhamento para ali; **Continuar no próximo plano** leva o cursor ao primeiro quadro do plano seguinte e liga o pincel inteligente, já com um ponto onde o objeto estava, para você marcar o objeto de novo e acompanhar dali. O tempo estimado se ajusta ao tempo medido no último acompanhamento, sem contar o carregamento do modelo.
- **Usar o objeto**: com uma máscara selecionada, os botões **Cor só no objeto**, **Desfocar o fundo**, **Fundo em preto e branco** e **Isolar o objeto** combinam a máscara (opções Inverter e Máscara de cor) com um efeito em uma só edição, e a máscara acompanhada continua valendo ao longo do vídeo. Os efeitos do clipe passam a valer só dentro (ou só fora) da máscara. Mais três botões: **Corrigir a cor do objeto** analisa só os pixels do objeto (seguindo a máscara animada) e aplica a correção de cor nele, em um clique; **Objeto em camada própria** copia o objeto para uma trilha nova acima do clipe, para mover, girar, ampliar ou aplicar efeitos nele sem mexer no fundo; e **Remover o objeto** preenche a área da máscara, em todos os quadros do clipe, com o fundo que provavelmente existe atrás dela (modelo MI-GAN, instalado pelo botão que aparece ali mesmo; roda na placa de vídeo, cerca de 0,04 s por quadro (no processador, cerca de 0,5 s), e o tempo estimado aparece antes de começar; se o acompanhamento da máscara termina antes do fim do clipe, o programa avisa. O modelo LaMa, mais lento e só no processador, continua aceito se já estiver instalado). O vídeo novo substitui o do clipe, sem a máscara, e **Desfazer** volta ao original.
- **Máscara de cor (só efeitos)**: marcada, a máscara não recorta o clipe; ela limita a correção de cor e os efeitos à área dela (por exemplo, clarear só o rosto ou desfocar só uma placa). A borda suavizada da máscara faz a transição.
- **Forma-chave**: com o botão **◇ Forma-chave**, a máscara muda de forma ao longo do tempo.
- **Rastreamento de movimento**: marque um objeto no monitor, clique em **Rastrear** e o programa acompanha esse objeto. Outro clipe pode então **Seguir** o movimento, com a opção **Seguir**. Use **Soltar** para desligar.
- **Ancorar ao rosto**: com um texto, imagem, forma ou figurinha selecionado (numa trilha acima de um vídeo com uma pessoa), escolha o vídeo, o **ponto do rosto** (centro dos olhos, olho esquerdo ou direito, nariz, boca, testa, queixo ou bochechas; esquerdo e direito são como você vê na tela) e clique em **Ancorar**. O programa mede o rosto uma vez, no seu computador, e o elemento passa a acompanhar o ponto. Ajuste o **Deslocamento X** e **Y**, a **Suavização** e marque **Acompanhar a escala do rosto** e **Acompanhar a inclinação da cabeça** se quiser. A linha de estado mostra **Rosto encontrado** ou **Sem rosto neste quadro**: sem rosto, o elemento fica 0,5 s na última posição e depois some, e reaparece quando o rosto volta. Só o rosto principal do quadro é seguido. **Refazer análise** mede de novo, **Soltar** desliga e **Limpar análise** também apaga a medida do vídeo. Isso usa o modelo de pontos do rosto (o mesmo de **Vídeo › Retocar**); sem ele, o botão **Instalar o modelo de pontos do rosto** aparece na própria aba. Nada é enviado para a nuvem.
- **Estabilização**: **Analisar e estabilizar** mede o movimento da câmera e compensa os tremores. Ajuste a **Suavidade** e a **Ampliação** da imagem. Use **Remover estabilização** para desfazer.


![Pincel inteligente no monitor: o contorno do objeto aparece na hora, com a barra Desfazer ponto, Aceitar e Cancelar fora do vídeo.](imagens/pt-BR/mascaras-pincel.jpg)

![Aba Composição: Usar o objeto (Cor só no objeto, Desfocar o fundo, Fundo em preto e branco, Isolar o objeto) e Acompanhar o objeto no vídeo, com sentido, modo e tempo estimado.](imagens/pt-BR/mascaras-acompanhar.jpg)

![Aba Composição, seção Máscaras: **+ Pincel inteligente**, **+ Retângulo**, **+ Elipse** e **+ Livre**, a máscara na lista e os botões para editar, criar forma-chave e remover.](imagens/pt-BR/mascaras-formas.jpg)

![Aba Composição: combinação, seguir, inverter, máscara de cor (só efeitos), contorno suave, suavizar borda, contrair/expandir e opacidade.](imagens/pt-BR/mascaras-ajustes.jpg)

![Aba Composição: Rastreamento de movimento, Seguir movimento e Estabilização.](imagens/pt-BR/rastreamento.jpg)

### Elementos gráficos e formas

![Seção Elementos Gráficos da biblioteca, com formas e figurinhas.](imagens/pt-BR/graficos.jpg)

Na seção **Elementos Gráficos** da biblioteca, clique duas vezes numa forma para inseri-la no cursor. As formas disponíveis são: Retângulo, Retângulo arredondado, Círculo, Linha, Seta, Estrela, Hexágono, Balão de fala e Coração. Você pode ajustar o preenchimento e a cor do contorno na aba **Composição**.

Também é possível importar um gráfico vetorial pelo botão **Importar SVG…**.

Em **Stickers** há 14 desenhos próprios do programa (estrela, coração, chama, raio, coroa pequena, óculos de coração, lábios, balões de fala e de pensamento, seta, ponto de exclamação, brilho, nuvem e lágrima). Clique num sticker para inseri-lo no cursor por 4 segundos (ele entra também na biblioteca, na categoria Stickers) e use **Ancorar ao rosto ou rastreio…** para abrir a aba **Composição** com ele selecionado e prendê-lo a um ponto do rosto ou a um rastreamento.

Em **Figurinhas** aparecem as figurinhas dos pacotes instalados. O programa já vem com o pacote **Básico**, com 96 figurinhas: de uso comum (setas, círculo de destaque, certo e errado, balões de fala, coração, estrela, emojis, botões Inscreva-se e Curtir, selos como Novo e Oferta, entre outras), formas geométricas (círculo, quadrado, retângulo, triângulo, losango, pentágono e hexágono), pinos de mapa com o topo quadrado, redondo, hexagonal, em losango, estrela, coração ou triângulo, e pinos de pontos de interesse da cidade (aeroporto, estações de ônibus, trem e metrô, hospital, polícia, bombeiros, escola, museu, parque, restaurante, hotel, entre outros). Ele não pode ser removido, mas pode ser exportado. Clique numa delas para inseri-la no cursor por 3 segundos, com 40% do tamanho (ajuste na aba Vídeo), numa trilha de imagem livre (ou numa trilha nova chamada Figurinhas). A imagem entra também na biblioteca, na categoria Figurinhas.

### Textos e legendas

![Seção Textos da biblioteca e a aba Texto do título selecionado.](imagens/pt-BR/textos.jpg)

### Inserir textos

Na seção **Textos** da biblioteca, clique duas vezes num modelo para inseri-lo no cursor:

- **Texto simples**: texto em negrito com sombra suave.
- **Título**: título grande no centro, com entrada em zoom.
- **Tarja (lower third)**: nome e cargo no canto inferior esquerdo, com caixa e barra de destaque.
- **Créditos rolantes**: lista de créditos que sobe pela tela durante o clipe.
- **Legenda**: legenda na trilha de legendas, com caixa escura na base do quadro.

Selecione o texto na linha do tempo para editar. A aba **Texto** das propriedades tem:

- **Conteúdo**: o texto. Pressione Enter para quebrar a linha.
- **Fonte**: fontes do Windows ou fontes adicionadas ao programa com **+ Fonte** (arquivos .ttf ou .otf).
- **Negrito**, **Itálico** e **Sublinhado**.
- **Cores** do texto, do contorno, da caixa de fundo e da sombra. Use o formato #RRGGBB ou #AARRGGBB para definir a cor.
- **Alinhamento** e **Ponto de apoio**.
- **Animação de entrada** e **Animação de saída**: por exemplo, esmaecer, deslizar ou zoom.

A posição, a escala, a rotação e a opacidade do texto ficam na aba **Vídeo**.

Para reaproveitar um texto pronto (estilo, animações e duração), selecione-o e use **Salvar texto selecionado como título…** na seção Textos (ou no menu de contexto do clipe). Ele aparece em **Títulos salvos**; escolha-o e clique em **Inserir título salvo** para colocá-lo no cursor. Títulos de pacotes instalados aparecem na mesma lista.

### Legendas

Legendas são textos com horário, organizados na trilha de legenda. Para trabalhar com elas:

- **Ferramentas › Importar legendas (SRT/VTT)…**: traz um arquivo de legendas pronto (SRT, VTT ou ASS/SSA). As legendas importadas e as geradas pela IA entram numa trilha de legendas própria, que você gerencia, estiliza, alinha e exporta à parte.
- **Ferramentas › Exportar legendas (SRT/VTT)…**: salva as legendas do projeto como arquivo SRT, VTT ou ASS; na exportação do vídeo, o arquivo de legendas ao lado também pode ser SubStation Alpha (.ass).
- **Ferramentas › Editor de legendas**: abre uma janela para ver e editar todas as legendas. É possível adicionar, remover e editar o texto e os horários, ir para uma legenda específica e deslocar todas de uma vez, em segundos.
- **Gerar legendas**: cria legendas automaticamente a partir da fala. Veja a seção Inteligência artificial.

Ao exportar o vídeo, é possível escolher entre salvar um arquivo de legendas ao lado do vídeo ou desenhar as legendas no próprio vídeo (legendas queimadas).

## Áudio

### Mixer de áudio

Abra o mixer em **Ferramentas › Mixer de áudio** ou pelo botão da barra de ferramentas. Ele mostra uma coluna para cada trilha de áudio, com:

- **Volume** (fader) e **panorâmica** (esquerda e direita). Clique duas vezes no fader ou na panorâmica para voltar ao padrão.
- **M** (mudo): silencia a trilha.
- **S** (solo): deixa só as trilhas com solo tocando.
- Medidores de nível, que se movem durante a reprodução.

### Aba Áudio do clipe

![Aba Áudio do clipe, com a forma de onda, o volume e a normalização.](imagens/pt-BR/aba-audio.jpg)

Selecione um clipe de áudio, ou um vídeo com som, e use a aba **Áudio**:

- **Forma de onda**: no topo da aba aparece o áudio do clipe, com o cursor da linha do tempo em vermelho. Clique ou arraste sobre ela para ir a outro momento do áudio; o cursor da linha do tempo e o monitor acompanham.
- **Volume**: 100% é o volume original. Com o botão ◇, você cria um keyframe de volume. Assim é possível abaixar a música durante uma fala, por exemplo.
- **Entrada gradual** e **Saída gradual**: fades de 0 a 10 segundos, para o som começar e terminar suavemente.
- **Normalizar loudness**: ajusta o volume para um alvo de loudness (padrão EBU R128), sem passar de um pico seguro. Escolha o **Alvo de loudness** antes de aplicar.
- **Remover silêncios**: corta os trechos silenciosos do clipe. Ajuste o **Limiar**, abaixo do qual o som é considerado silêncio, e a **Duração mínima** do silêncio.
- **Batidas**: com a música selecionada, **Marcar batidas** cria um marcador em cada batida e **Cortar vídeos nas batidas** divide os clipes de vídeo e imagem que tocam junto com ela em cada batida (para montagens no ritmo). Ajuste a **Sensibilidade**: mais alta encontra mais batidas.
- **Atenuar sob a fala**: com a música selecionada, clique em **Atenuar sob a fala** e o programa abaixa o volume dela nos trechos em que há fala nas outras trilhas (narração, entrevista). Escolha a **Redução** (padrão −12 dB) e a **Transição** (duração da descida e da subida). O resultado são keyframes de volume, que você pode ajustar; **Remover atenuação** apaga essa animação. Com o modelo de detecção de fala instalado, a detecção é mais precisa; sem ele, o programa usa o nível do som.
- **Sincronizar pelo áudio**: se você gravou o mesmo momento com duas câmeras ou com um gravador de som, selecione os dois clipes e clique em **Sincronizar**. O programa alinha os dois sons. O clipe da trilha mais acima fica parado, e o outro é movido.
- **Manter o tom na velocidade**: quando o clipe é acelerado ou desacelerado, a voz continua com tom natural.

### Efeitos de áudio

![Efeitos de áudio na aba Áudio, abaixo da atenuação e da sincronização.](imagens/pt-BR/efeitos-audio.jpg)

Na mesma aba, em **Adicionar efeito de áudio**, estão os efeitos:

- **Equalizador**: graves, médios e agudos, com corte de graves.
- **Compressor**: aproxima os trechos fortes dos fracos, com limiar, razão, ataque, liberação e ganho de compensação.
- **Redução de ruído**: diminui chiados e ruídos constantes, como ventilador ou ar-condicionado. Tem intensidade e sensibilidade.
- **Eco**: repetições do som com atraso.
- **Reverberação**: simula o som de uma sala.
- **Telefone / rádio**: som de telefone ou rádio antigo.
- **Distorção**: saturação do som.
- **Mudar a voz**: vozes prontas (**Grave**, **Agudo**, **Esquilo**, **Monstro** e **Robô**) ou, em **Personalizado**, o **Tom** em semitons e a intensidade do **Robô**. A velocidade não muda.

Os efeitos são aplicados na ordem em que aparecem na lista **Efeitos de áudio aplicados**.

## Inteligência artificial

![Aba IA Local das propriedades, com Fundo e pessoas, Cenas e Cor.](imagens/pt-BR/ia.jpg)

Os recursos de inteligência artificial descritos nesta seção rodam somente no seu computador. Nenhum vídeo, áudio, imagem ou texto é enviado para a internet. A IA na nuvem é um recurso à parte, opcional e desligado por padrão: veja **Central de IA (IA na nuvem)**, o tópico seguinte.

Os recursos ficam na aba **IA Local** das propriedades, quando você seleciona um clipe na linha do tempo. Os modelos locais são gerenciados em **Ferramentas › Modelos de IAs Locais**. A aba **IA Remota** (painel de Propriedades, à direita) é da IA remota: escolha um modelo dos provedores habilitados (os que já têm chave), use o clipe selecionado na linha do tempo (o arquivo inteiro) e as mídias da aba Biblioteca como entradas, e envie. O envio pede o seu consentimento e aparece também na Central de IAs Remotas e na Nuvem (Tarefas, Histórico de consumo, Biblioteca). O resultado é revisto dentro do monitor do editor, com **Rever no monitor**, e **Inserir na linha do tempo** o leva ao projeto.

### Modelos necessários

Cada recurso usa um modelo de IA. O modelo do **Remover fundo** já vem com o programa. Os demais precisam ser instalados, uma única vez, pela ferramenta **Baixar modelos de IA**. Quando o modelo de um recurso não está instalado, o botão fica desativado e aparece a mensagem "Indisponível — instale o modelo em Ferramentas › Modelos de IA.".

![Janela Baixar modelos de IA com os modelos opcionais.](imagens/pt-BR/modelos-ia.jpg)

| Recurso | Modelo | Precisa instalar | Processa em |
|---|---|---|---|
| Remover fundo | MODNet | Não, já vem com o programa | CPU ou GPU |
| Calcular máscaras em segundo plano | MODNet | Não, já vem com o programa | CPU ou GPU |
| Rastrear pessoa | MODNet | Não, já vem com o programa | CPU ou GPU |
| Gerar legendas | Whisper large-v3 turbo | Sim, cerca de 550 MB | Somente CPU |
| Isolar voz | GTCRN | Sim, cerca de 0,5 MB | Somente CPU |
| Reduzir ruído com IA | GTCRN | Sim, cerca de 0,5 MB | Somente CPU |
| Remover trechos sem fala | Silero VAD 5 | Sim, cerca de 2,3 MB | Somente CPU |
| Detectar cenas | TransNetV2 | Sim, cerca de 31 MB | CPU ou GPU |
| Melhorar imagem | Swin2SR leve 2× | Sim, cerca de 8 MB | CPU ou GPU |
| Ampliar vídeo 4× (rápido) | Real-ESRGAN geral | Sim, cerca de 2 MB | CPU ou GPU |
| Ampliar vídeo 4× (completo) | Real-ESRGAN RRDBNet | Sim, cerca de 64 MB | CPU ou GPU (placa dedicada) |
| Ampliar vídeo 4× (anime) | APISR | Sim, cerca de 6 MB | CPU ou GPU |
| Retocar (beleza e maquiagem) e desfocar rostos | Face Mesh V2 | Sim, cerca de 5 MB | Somente CPU |
| Pincel inteligente e acompanhar objeto | SAM 2.1 Tiny | Sim, cerca de 181 MB | CPU ou GPU |
| Remover objeto | MI-GAN (LaMa) | Sim, cerca de 27 MB (LaMa: 198 MB) | CPU ou GPU |
| Assistente virtual (respostas em linguagem natural) | Phi-4-mini-instruct | Sim, cerca de 3,2 GB | CPU ou GPU |

A detecção de cenas funciona mesmo sem o modelo TransNetV2, comparando as imagens do vídeo. Nesse caso, a precisão é menor.

O reconhecimento de fala (legendas) usa o Silero VAD para encontrar os trechos com fala. Ao instalar o Whisper, o Silero VAD é instalado junto, automaticamente.

> Os modelos da tabela ocupam espaço no disco e também memória ao serem usados. O Whisper, por exemplo, precisa de cerca de 1,5 GB de memória livre.

### Remover fundo

![Aba Inteligência artificial, com Remover fundo no topo.](imagens/pt-BR/remover-fundo.jpg)

Separa a pessoa do fundo e deixa o fundo transparente, ou o substitui por outra coisa. Use na aba **IA Local**, com **Remover fundo com IA**. A imagem acima do botão mostra o resultado: a pessoa recortada, sobre o xadrez que indica a transparência.

- **Novo fundo**: escolha **Transparente**, **Cor sólida**, **Desfoque** ou **Imagem ou vídeo da biblioteca**. Neste último caso, escolha o arquivo em **Mídia do fundo**.
- **Manter**: deixe a pessoa (primeiro plano) ou o fundo, para remover a pessoa.
- **Ajustes**: o limiar da máscara, a contração ou expansão da borda, a suavização da borda e a suavização entre quadros ficam na aba **Efeitos**, em **Efeitos aplicados**. A suavização entre quadros reduz o tremor da borda de um quadro para o outro.

O modelo foi treinado principalmente para retratos. Em cenas com objetos parecidos com pessoas, ele pode manter partes do fundo.

Use **Calcular máscaras em segundo plano** para processar o clipe inteiro antes. Assim a reprodução e a exportação ficam mais rápidas. O resultado fica guardado no cache.

Use **Rastrear pessoa com IA** para criar um rastreamento da pessoa. Depois, na aba **Composição**, você pode vincular textos ou elementos gráficos a ela.

### Gerar legendas

![Aba IA Local, seção Legendas automáticas: o idioma da fala e o botão Gerar legendas.](imagens/pt-BR/ia-local-legendas.jpg)

Cria legendas automaticamente a partir da fala do clipe.

1. Selecione o clipe e vá à aba **IA Local**.
2. Em **Idioma da fala**, escolha Português, Inglês, Espanhol, Francês, Alemão ou o idioma automático. A lista já vem com o idioma da interface selecionado.
3. Clique em **Gerar legendas com IA**.
4. As legendas aparecem na trilha de legenda. Revise-as no **Editor de legendas**.

O reconhecimento roda no processador, e leva cerca de 4 minutos para um vídeo de 10 minutos. Acompanhe o andamento na barra de progresso da aba.

### Isolar voz e reduzir ruído

![Aba IA Local, seção Voz: silenciar o áudio original, isolar a voz e reduzir ruído, com a intensidade.](imagens/pt-BR/ia-local-isolar-voz.jpg)

- **Isolar voz com IA**: separa a voz do ambiente. O programa cria duas trilhas novas, uma com a voz e outra com o ambiente.
- **Reduzir ruído com IA**: diminui o ruído de fundo, com a **Intensidade da redução de ruído** escolhida. Útil para gravações com chiado ou zumbido.
- **Aprimorar voz**: acrescenta à pilha do clipe de áudio redução de ruído, equalizador (corte de graves e presença) e compressor, já calibrados. Os controles **Clareza** e **Riqueza** (0 a 100) ajustam os efeitos na hora, durante a reprodução. Nenhum arquivo de áudio é reescrito, e os efeitos continuam editáveis na aba **Efeitos**; **Remover aprimoramento** tira todos de uma vez.
- **Cenários prontos**: **Vlog externo** (mais redução de ruído e corte de graves, para vento e trânsito), **Entrevista em grupo** (vozes mais parelhas, sem reverberação), **Locução em ambiente interno** (voz cheia e quente, com reverberação curta) e **Voz com música de fundo**. Cada cenário só escolhe os valores de **Clareza**, **Riqueza** e **Embelezamento**; depois você ajusta à vontade. Em **Voz com música de fundo**, o programa também procura a fala no clipe de voz (modelo de detecção de fala) e abaixa a música que toca junto, em outra trilha de áudio, nos trechos com fala, como em **Atenuar sob a fala**. Sem música ou sem o modelo, só a voz é ajustada e o programa avisa.
- **Calibragem e IA nos cenários**: com **Calibrar pelo áudio do clipe** ligado, o programa mede o som original (ruído de fundo, rumor de graves como vento e trânsito, tom da voz, variação de volume e reverberação da sala) e ajusta **Clareza**, **Riqueza** e **Embelezamento** a essas medidas, em vez de usar valores fixos; sem fala clara, usa os valores do cenário. Com **Reduzir ruído com IA antes**, o áudio passa uma vez pela redução de ruído por IA (GTCRN), numa trilha nova (o original é silenciado se a caixa Silenciar o áudio original estiver marcada), e os efeitos em tempo real vão para o áudio novo, sem a redução de ruído comum. Em **Voz com música de fundo**, se a música está misturada na mesma faixa, o programa separa voz e ambiente com o mesmo modelo, trata a voz e abaixa o ambiente nos trechos com fala. Isso exige o modelo de melhoria de voz; **Desfazer** (Ctrl+Z) volta cada etapa.
- **Embelezar voz**: dá calor, brilho e uma reverberação curta à voz, também em tempo real, com o controle **Embelezamento** (0 a 100) e o botão **Remover embelezamento**. A redução de ruído por IA (GTCRN) continua sendo um passo que processa o trecho e se aplica uma vez; o aprimoramento e o embelezamento são efeitos em tempo real.

Essas operações são feitas com o áudio do clipe, do jeito que ele soa na linha do tempo. A marcação **Silenciar o áudio original** evita ouvir o som antigo junto com o novo.


![Aba IA Local: Voz, Aprimorar voz (cenários prontos, clareza e riqueza) e Embelezar voz.](imagens/pt-BR/ia-local-voz.jpg)

### Remover trechos sem fala

Encontra os trechos sem fala e os remove do clipe. Use **Pausa mínima** para definir a duração mínima de pausa que será cortada, e depois clique em **Remover trechos sem fala com IA**. Este recurso precisa do modelo Silero VAD instalado; sem ele, o botão fica indisponível. Para cortar silêncios sem IA, use a aba **Áudio** (**Remover silêncios**).

### Detectar cenas

Procura as mudanças de cena do vídeo e cria um marcador em cada uma.

1. Selecione o clipe e vá à aba **IA Local**.
2. Ajuste a **Sensibilidade** das cenas. Quanto maior, mais cenas são encontradas.
3. Marque **Dividir o clipe em cada cena**, se quiser que o clipe seja cortado em cada cena.
4. Clique em **Detectar cenas**.

### Melhorar imagem

Amplia uma foto em 2× reconstruindo os detalhes. Selecione a imagem, vá à aba **IA Local** e clique em **Melhorar imagem com IA**. Se o modelo ainda não estiver instalado, o botão **Instalar o modelo de melhoria** aparece na própria aba. O clipe passa a usar a nova imagem. Para voltar à original, use **Desfazer**. Sem o modelo Swin2SR, a função usa um dos modelos de ampliação de vídeo já instalados (Real-ESRGAN ou APISR): fotos de até 2 megapixels saem 4× maiores e as maiores saem 2×.

Amplia o trecho do clipe de vídeo em 4× reconstruindo os detalhes, e gera um novo vídeo (com o áudio original) que passa a ser usado pelo clipe; para voltar ao original, use **Desfazer**. Selecione o clipe, vá à aba **IA Local**, seção **Ampliar vídeo (4×)**, escolha o modelo e clique em **Ampliar vídeo**. O aplicativo avalia o seu computador (placa de vídeo, memória) e indica o modelo mais adequado, com uma estimativa de tempo: o **Real-ESRGAN rápido** serve para vídeos comuns e computadores sem placa dedicada; o **Real-ESRGAN completo** dá a melhor fidelidade em vídeos reais, mas pede placa de vídeo dedicada; o **APISR** é para anime e desenhos. A opção **Limitar a 4K** reduz o resultado a 3840 × 2160 quando 4× passaria disso. O trabalho roda neste computador, quadro a quadro, e pode ser cancelado.


![Aba IA Local: Ampliar vídeo (4×), com a recomendação do modelo para o computador, o tempo estimado e o botão de instalar o modelo.](imagens/pt-BR/ia-local-ampliar.jpg)

### Cancelar um processamento

Enquanto um recurso de IA está rodando, aparece uma barra de progresso. Clique em **Cancelar processamento de IA** para interromper.

### Assistente virtual

Tira dúvidas sobre o programa e sobre edição de vídeo com base neste manual, no idioma do programa e sem internet. Abra em **Ajuda › Assistente virtual** (Shift+F1): o painel aparece à direita do editor. Digite a pergunta e pressione Enter (Shift+Enter quebra a linha); sem conversa, o painel sugere algumas perguntas. O assistente também abre dentro da Central de IAs, pelo botão **Assistente virtual**.

![Assistente virtual respondendo a uma pergunta, com a seção do manual indicada.](imagens/pt-BR/assistente.jpg)

- Além do manual, o assistente conhece as **IAs do editor**: os provedores, os modelos, o que cada um faz, os preços e os parâmetros da **Central de IA**, e as **IAs locais** (o que cada modelo habilita, tamanho, licença e uso). Pergunte, por exemplo, "qual modelo gera vídeo a partir de texto e quanto custa em cada provedor?", "qual IA local reduz o ruído da voz?" ou "IA local ou IA na nuvem: qual escolher?". Os valores vêm do catálogo em uso, com a data de verificação; o assistente não inventa preço que o catálogo não traz.
- Com o modelo de linguagem **Phi-4-mini** instalado, o assistente escreve uma resposta curta usando só os trechos do manual que encontrou e mostra a **Fonte no manual**: clique nela para abrir o manual nessa seção. O botão de parar interrompe a resposta.
- Sem o modelo, o assistente mostra as seções do manual que tratam do assunto, com um trecho de cada e o botão **Abrir no manual**. O aviso no alto do painel instala o modelo (cerca de 3,2 GB, baixados uma única vez das origens oficiais) sem sair do editor; **Agora não** esconde o aviso.
- O modelo usa a placa de vídeo quando o **Dispositivo da IA** é **GPU (DirectML)** (em **Configurações › Desempenho**) ou o processador. A primeira pergunta demora alguns segundos a mais, porque o modelo é carregado; ao fechar o painel, ele sai da memória.
- **Nova conversa** apaga a conversa. As respostas podem conter erros: confira na seção indicada.

## Central de IA (IA na nuvem)

A **Central de IAs Remotas e na Nuvem** reúne, num só lugar, a IA que roda no seu computador e a IA na nuvem. Abra em **Ferramentas › Central de IAs Remotas e na Nuvem**. A IA na nuvem é **opcional e vem desligada**: enquanto você não ligar, nada sai do seu computador, e o editor e todos os recursos de IA descritos acima funcionam normalmente, até sem internet. O botão **Assistente virtual**, no canto direito da faixa de abas da Central, abre o assistente num painel à direita, sobre o conteúdo; ele responde com base no manual e no catálogo de IAs.

![Visão geral da Central de IAs Remotas e na Nuvem, com o provedor, o gasto do mês e as ações rápidas.](imagens/pt-BR/central-visao-geral.jpg)

A Central tem nove seções, em abas no alto: **Visão geral**, **Biblioteca**, **Provedores**, **Catálogo de modelos**, **Comparador**, **Simulador de custos**, **Histórico de consumo**, **Tarefas** e **Configurações de IA**. O botão **Voltar ao editor** volta à janela de edição. As próximas subseções explicam cada parte; para o passo a passo de um exemplo completo, veja **Exemplo: vídeo e imagem com IA remota**.

- **O que é a nuvem.** Provedores como OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, Magnific, HeyGen, Kie.ai e ElevenLabs oferecem modelos que geram imagem, vídeo e voz ou escrevem textos. Para usá-los você precisa de uma conta de API **do próprio provedor**, com cobrança separada: assinaturas de aplicativos de consumo (como ChatGPT Plus ou Claude Pro) não dão acesso às APIs.
- **Visão geral.** Mostra se a nuvem está ligada ou desligada (**Ligar ou desligar a nuvem**), quantos provedores estão conectados e quantos acessos estão prontos, o gasto do mês em relação ao limite e as **Ações rápidas**: **Criar vídeo**, **Criar imagem**, **Criar roteiro** e **Narração (TTS)**. A caixa de informação do alto fecha com o **✕** e não volta a aparecer. Enquanto nenhuma chave de API tiver sido informada, as ações rápidas, o **Comparador** e o **Simulador de custos** ficam desativados (a dica "Nenhum provedor habilitado" explica).
- **Desligar.** Desligue a chave geral para bloquear tudo, ou desabilite um provedor. Apagar o histórico local não apaga o que o provedor tenha guardado: consulte a política dele.

### Provedores, catálogo, comparador e simulador

![Seção Provedores, com a chave de API, o saldo e o estado de cada provedor.](imagens/pt-BR/central-provedores.jpg)

Em **Provedores**, escolha o provedor, cole a chave de API em **Cole a chave de API** e clique em **Guardar chave**: o programa testa a chave no provedor e liga a nuvem e esse provedor (você pode desligá-los quando quiser). A chave fica guardada no cofre de credenciais do sistema (Credential Manager no Windows, Secret Service no Linux), nunca em arquivo de configuração ou de projeto. Se o sistema não tiver cofre, a IA na nuvem fica indisponível; o resto do programa não muda. **Remover chave** apaga a chave do cofre. Cada provedor mostra o texto **Pronto para o uso** com o saldo real da conta quando o provedor informa um (em dólares, créditos ou caracteres, conforme o provedor) ou o valor que ainda cabe nos seus limites de custo.

Três provedores foram acrescentados: **Alibaba** (Model Studio, com os modelos Wan 3.0, Wan 2.7 e Wan 2.6), **BytePlus** (ModelArk, com o Seedance 2.5, 2.0 e 1.0) e **Vidu** (Vidu Q3 Pro, Q3 Turbo e Q3 Pro Fast). O **Alibaba** separa os recursos por região, e a chave de API, o modelo habilitado e o endereço precisam ser da mesma região. Por isso o cartão do Alibaba, em **Provedores**, tem o gerenciador de regiões: escolha a **Região** (Singapura, Pequim, Virgínia, Tóquio, Frankfurt ou Hong Kong), informe o **Workspace ID** e a **Chave de API** e clique em **Guardar e validar**. O programa monta sozinho o endereço certo da região (você não digita endereço), mostra os modelos disponíveis nela, valida a conexão e guarda a chave só no cofre do sistema, uma por região. Dá para configurar mais de uma região; ao enviar um pedido, escolha em qual delas ele vai. Os botões **?** ao lado de **Região**, **Workspace ID** e **Chave de API** explicam cada identificador e onde encontrá-lo no console do provedor. Os preços do Vidu e do BytePlus são estimativas convertidas das tabelas oficiais e aparecem como aguardando validação até serem conferidos com uma chave real. Dica sobre o Alibaba: o **Workspace ID** é o primeiro trecho do **API Host** que o console mostra em Workspace Management (no endereço `meu-workspace.ap-southeast-1.maas.aliyuncs.com`, é `meu-workspace`); se preferir, cole o API Host inteiro no campo. Não use o **AccessKey ID** (começa com `LTAI`), que é outra credencial. A **BytePlus** agora também gera **imagens** (Seedream 5.5, 5.0 Pro, 5.0 Flash, 5.0 Lite, 4.5 e 4.0) e **áudio** (Seed-Audio 1.5: texto para áudio, áudio ou imagem de referência e separação de trilhas; na separação, todas as trilhas entram na biblioteca do projeto). A **Vidu** passou a oferecer vídeo Q4 Preview, Q3, Q2, Q1 e 2.0 (inclusive com imagens de referência), **imagens** (Q2 e Q1) e **áudio** (Audio 1.0, texto para áudio e efeitos sonoros com tempos). Ao **Cancelar** uma tarefa que o provedor não consegue cancelar, o aplicativo continua acompanhando e baixa o resultado ao concluir (a tarefa pode ser cobrada); um segundo clique em **Cancelar** para de esperar. **Como usar a Vidu:** a API da Vidu é um produto à parte, cobrado por **créditos** comprados em pacotes no site da plataforma (platform.vidu.com); uma assinatura do site ou do aplicativo comum da Vidu não dá créditos de API. Crie a conta, gere a **chave de API** no console, compre créditos e cole a chave no cartão da Vidu, em **Provedores**. Cada geração gasta créditos da conta, e o aplicativo mostra a estimativa antes de enviar. Os preços do aplicativo são estimativas aguardando validação (1 crédito equivale a US$ 0,005 na tabela oficial; os pacotes podem sair mais baratos por crédito). Sem créditos na conta, a geração não é feita.

![Catálogo de modelos, com os filtros, a lista de modelos e o formulário do modelo escolhido.](imagens/pt-BR/central-catalogo.jpg)

O **Catálogo de modelos** mostra cada modelo uma vez, com os provedores que o oferecem, os preços de cada um e as capacidades de cada acesso. Use os **Filtros** (**Provedor**, **Tipo de conteúdo** e **O que o modelo faz**), a busca **Buscar modelo, recurso ou descrição…**, o filtro **Exibir** (todos, habilitados ou não habilitados) e **Ordenar por**; **Limpar filtros** volta ao começo. Cada modelo mostra se está **Habilitado** ou **Não habilitado**. Um acesso que ainda não foi validado com uma chave real aparece como aguardando validação; ele pode ser usado assim que o provedor tiver chave, mas o envio pode falhar, e o programa avisa isso antes de você consentir. Ao escolher um modelo, o formulário ao lado mostra os campos dele (prompt, proporção, duração, arquivos de referência…), com o botão **?** que explica cada campo e limites que o programa confere antes do envio. Para tirar um modelo das listas de uso (**IA remota** no editor e **Animar esta imagem**) sem apagá-lo do catálogo, abra o modelo e clique em **Ocultar este modelo das listas**. Para vê-lo de novo, escolha **Ocultos** no filtro **Exibir** e clique em **Mostrar este modelo nas listas**.

![Comparador de preços, com o menor preço entre os provedores de um mesmo modelo.](imagens/pt-BR/central-comparador.jpg)

O **Comparador de preços** coloca lado a lado os provedores que oferecem o mesmo modelo e destaca o **Menor preço**. O **Simulador de custos** estima uma operação antes de você enviar: escolha o modelo, a **Quantidade** (segundos de vídeo, imagens, caracteres…) e o número de **× execuções**, e veja o custo estimado, junto com o gasto do mês. Nada é enviado nessas telas. Os valores são estimativas; a cobrança vem do provedor e pode variar.

![Simulador de custos, com a estimativa de uma geração de vídeo.](imagens/pt-BR/central-simulador.jpg)

### Enviar um pedido e o consentimento

Escolha o modelo no **Catálogo de modelos**, preencha o formulário e clique em enviar. **Consentimento a cada envio:** antes de enviar qualquer coisa, o programa mostra uma janela com o provedor e o endereço de destino, o modelo, os arquivos e o texto que serão enviados, a finalidade, o custo estimado e o que se sabe sobre a retenção dos dados. Só **Enviar** autoriza, e a autorização vale apenas para aquele envio: se arquivo, modelo ou finalidade mudarem, o programa pergunta de novo. Nunca há envio automático nem troca silenciosa da IA local pela nuvem.

![Janela de consentimento, com o provedor, o modelo, o texto enviado e o custo estimado.](imagens/pt-BR/central-consentimento.jpg)

- **Arquivos de entrada.** Alguns modelos aceitam imagens, vídeos ou áudios de referência. No formulário do modelo, **Escolher arquivo…** abre o seletor do sistema e **Da biblioteca** lista as mídias do projeto aberto. O programa confere a extensão, o tipo e o conteúdo (um arquivo renomeado é recusado) e mostra, na janela de consentimento, só o nome, o tipo e o tamanho de cada arquivo, nunca a pasta. Alguns provedores guardam o arquivo enviado na sua conta até ele ser apagado: o programa o apaga quando a tarefa termina e, se não houver conexão naquele momento, tenta de novo depois. Enquanto estiver lá, o arquivo ocupa o espaço da sua conta no provedor.
- **Orçamento.** Em **Configurações de IA**, defina limites de custo por operação, por dia e por mês. O programa bloqueia o envio que passaria do limite e, por padrão, também o de preço desconhecido (**Bloquear o envio quando o preço for desconhecido**). O **Histórico de consumo** mostra o que foi estimado e o que o provedor reportou.

![Configurações de IA, com a chave geral da nuvem e os limites de custo.](imagens/pt-BR/central-configuracoes.jpg)

### Tarefas, Biblioteca e Histórico de consumo

Geração de vídeo e de imagem costuma levar minutos. Em **Tarefas** você acompanha o estado de cada pedido (em execução, concluída, com falha) e, se o provedor permitir, cancela. Quando o provedor não oferece cancelamento, o programa avisa que apenas o acompanhamento foi interrompido e que o provedor ainda pode concluir e cobrar. Se a conexão cair no meio do envio, a tarefa fica como incerta e **não é reenviada sozinha**, para você não pagar duas vezes: confira o estado antes de tentar de novo. Os provedores guardam os resultados por pouco tempo; traga o arquivo assim que a tarefa terminar. A aba mostra as tarefas das últimas 48 horas; as terminadas há mais tempo saem do histórico de tarefas (o consumo registrado e os arquivos da Biblioteca ficam). **Atualizar** consulta os provedores, **Limpar concluídas** e **Limpar com falhas** removem do histórico as tarefas terminadas ou com falha (com confirmação), e **Excluir seleção** (Delete) apaga as tarefas escolhidas.

![Tarefas na nuvem, com um vídeo e uma imagem concluídos, uma tarefa em execução e uma com falha.](imagens/pt-BR/central-tarefas.jpg)

- **Resultado.** Cada tarefa concluída mostra, abaixo do custo, o tipo e o nome do arquivo gerado. **Inserir na linha de tarefas** baixa o arquivo, confere o tipo e o tamanho e o coloca no **Visualizador de testes**, ao lado da lista: um monitor e uma linha de tarefas (a mesma linha do tempo do editor) de um projeto temporário, só da página, que não mexe no projeto aberto e some ao sair dela. Use-o para ver e ouvir o que a IA gerou antes de decidir. **Inserir na linha do tempo** importa o arquivo para a biblioteca do projeto, na categoria **IA (nuvem)** (o projeto guarda de onde ele veio, mas não o texto do pedido), e o coloca no cursor, em uma trilha livre e desbloqueada (ou numa trilha nova); **Desfazer** desfaz. **Cancelar** e **Excluir** ficam lado a lado, com o mesmo tamanho.
- **Biblioteca.** Quando uma tarefa é concluída, o aplicativo baixa o resultado sozinho, uma única vez, para a pasta **Library**, dentro da pasta de projetos configurada (o nome da pasta é sempre este, em qualquer idioma), em uma subpasta por provedor, que o aplicativo cria se não existirem. O arquivo se chama "data hora modelo tipo nome recebido do provedor", com a data sem barras nem dois-pontos. A Biblioteca é compartilhada por todos os projetos. A seção **Biblioteca** (logo depois de Visão geral) lista os resultados com uma miniatura à esquerda, filtros de datas, provedor e **Tipo** (cada opção mostra quantos resultados existem), e cada linha tem **Excluir** (apaga o arquivo do computador), **Inserir na linha da biblioteca** (mostra no visualizador da Biblioteca, que tem a sua própria linha, separada da seção Tarefas, sem tocar no projeto) e **Inserir na linha do tempo** (importa para o projeto aberto e coloca no fim da sequência).

![Biblioteca de resultados das IAs, com as miniaturas, os filtros e os botões de cada resultado.](imagens/pt-BR/central-biblioteca.jpg)

O **Histórico de consumo** lista cada operação com a data e a hora, o modelo, o provedor, o tipo e o arquivo, e o valor com a origem (estimado ou reportado pelo provedor). Escolha o período em **De** e **Até** (o mês atual vem selecionado) e o provedor; o **Total do período** e o consumo de cada provedor aparecem acima da lista.

![Histórico de consumo, com os filtros, o total do período e a lista de operações.](imagens/pt-BR/central-historico.jpg)

### IA remota no editor

A aba **IA Remota** do painel de Propriedades (à direita) envia pedidos às IAs remotas sem sair da edição. Escolha um modelo entre os dos provedores habilitados, use como entrada o clipe selecionado na linha do tempo (o arquivo inteiro) ou mídias da aba Biblioteca, escreva o pedido e envie. O envio pede o seu consentimento e aparece também na Central (Tarefas, Histórico de consumo e Biblioteca). Quando a tarefa termina, o resultado é baixado, entra sozinho na biblioteca do projeto e é colocado na linha do tempo, e o editor avisa isso; **Rever no monitor** mostra o resultado no monitor, e **Inserir na linha do tempo** o leva ao projeto. **Desfazer** desfaz a inserção.

**Animar esta imagem.** No alto da aba **IA Remota**, o cartão **Animar esta imagem** transforma um clipe de **imagem** da linha do tempo em um vídeo curto. Selecione o clipe, escolha o **Modelo de IA** (aparecem só os modelos que animam imagens e cujo provedor já tem chave; nos provedores por região, como o Alibaba, escolha também a **Região**), escreva, se quiser, como a imagem deve se mover, e ajuste a **Duração** e a **Resolução** dentro dos limites do modelo. A tela mostra o custo estimado (ou **Preço não confirmado**, quando o catálogo não traz o preço) e avisa para onde a imagem será enviada.

- O envio só acontece depois de você confirmar no diálogo, que mostra o provedor, o modelo, o destino, o custo estimado, a duração e a resolução, e avisa que a imagem será enviada à nuvem. Sem confirmação, nada sai do computador. Com a nuvem desligada ou sem chave, o botão fica desabilitado e a tela diz o motivo e leva a **Provedores**.
- A tarefa continua mesmo que você feche o aplicativo: ao reabrir, ela reaparece em **Animações**, onde dá para **Verificar agora**, **Importar o vídeo** ou **Descartar**. Nada de chave ou de endereço assinado é guardado no projeto.
- O vídeo gerado entra como uma **mídia nova** da biblioteca (com a origem registrada) e, se a opção estiver marcada, na linha do tempo logo depois do clipe original. A imagem original não é alterada. **Cancelar ou parar de esperar** cancela no provedor quando ele permite; quando não permite, só deixa de acompanhar, e o provedor ainda pode concluir e cobrar.
- Só imagens podem ser animadas por aqui. Para animar o quadro de um vídeo, exporte o quadro como imagem e importe-o.

![Aba IA Remota das propriedades, com um modelo de vídeo escolhido e o pedido.](imagens/pt-BR/ia-remota-editor.jpg)

### Exemplo: vídeo e imagem com IA remota

Este exemplo usa dois modelos de provedores diferentes. Antes de começar, ligue a nuvem e guarde a chave de API de cada provedor, como descrito em **Provedores, catálogo, comparador e simulador**.

1. **Vídeo de 4 segundos com duas pessoas andando na praia (Seedance 2.0 Mini).** No **Catálogo de modelos**, escolha o **Seedance 2.0 Mini** e um provedor com chave (por exemplo, o de menor preço no **Comparador**). Escreva o pedido (por exemplo, "duas pessoas andando juntas numa praia ao entardecer, ondas suaves, plano aberto"), escolha a resolução 720p, a duração de 4 segundos e, se quiser, desligue o áudio gerado. Confira a estimativa de custo (cerca de US$ 0,33 para 4 segundos em 720p) e clique para enviar.
2. **Imagem de um adolescente na floresta (Nano Banana 2).** Escolha o **Nano Banana 2**, escreva o pedido (por exemplo, "retrato realista de um adolescente numa floresta verde, luz suave entre as árvores") e envie.
3. Na janela de consentimento, confira o provedor, o texto e o custo e clique em **Enviar**. Acompanhe em **Tarefas**: o vídeo costuma levar um ou dois minutos, e a imagem, segundos.
4. Quando as tarefas terminarem, o resultado é baixado para a **Biblioteca**. Use **Inserir na linha de tarefas** para ver e ouvir antes de decidir e **Inserir na linha do tempo** para levar ao projeto.

![Quadro do vídeo de exemplo gerado com o Seedance 2.0 Mini: duas pessoas andando na praia.](imagens/pt-BR/ia-exemplo-video.jpg)

![Imagem de exemplo gerada com o Nano Banana 2: um adolescente na floresta.](imagens/pt-BR/ia-exemplo-imagem.jpg)

## Exportar o vídeo

Exportar é gerar o arquivo final do vídeo. Clique em **Exportar** no canto superior direito da janela, ou use **Arquivo › Exportar…** (atalho Ctrl+E).

### Modelos de exportação

Na lista à esquerda da janela de exportação, escolha um modelo. Cada modelo já traz a configuração adequada para uma plataforma:

![Janela Exportar vídeo com os modelos de exportação e os parâmetros.](imagens/pt-BR/exportacao.jpg)

- YouTube
- YouTube Shorts
- Instagram Feed
- Instagram Reels
- TikTok
- WhatsApp Status
- WhatsApp compartilhamento
- Facebook Feed
- Facebook Reels
- Apresentações
- Computadores e notebooks
- Exportação personalizada

Ajuste os parâmetros e, se quiser, clique em **Salvar como novo…** para guardar sua configuração. Os modelos próprios aparecem com o selo "Meu modelo" e podem ser editados, duplicados ou excluídos. Os modelos padrão não podem ser apagados, mas você pode usar **Restaurar padrão** para voltar a configuração original de um modelo, ou **Restaurar todos**.

### Parâmetros

- **Formato do arquivo**: MP4, MOV (QuickTime), MKV, WebM, AVI, MPEG-2 (.mpg) e GIF animado. Nem todo formato aceita todos os codecs. Se a combinação não for possível, a janela avisa.
- **Codificador**: **Automático (placa de vídeo quando disponível)**, **Placa de vídeo** ou **Software (mais compatível)**. O modo Software é o mais seguro para arquivos que precisam abrir em qualquer aparelho.
- **Codec de vídeo**: H.264 (AVC), H.265 (HEVC), AV1, VP9, Apple ProRes, FFV1, QuickTime Animation, Motion JPEG, MPEG-2 ou GIF. Para a maioria dos casos, escolha H.264.
- **Perfil**: Padrão, High, Main ou Baseline do codec. Mantenha Padrão se não souber.
- **Controle de taxa**: **Taxa variável (VBR)**, **Taxa constante (CBR)** ou **Qualidade constante**. Com a qualidade constante, use valores entre 18 e 23, onde números menores significam melhor qualidade.
- **Taxa de bits do vídeo (kbps)**: quanto maior, maior a qualidade e o tamanho do arquivo. Para a internet, use o valor sugerido pelo modelo.
- **Resolução**: marque **Usar a resolução do projeto** ou informe a largura e a altura em pixels.
- **Taxa de quadros**: **Do projeto**, ou uma das taxas padrão (23,976, 24, 25, 29,97, 30, 50, 59,94 e 60 FPS).
- **Codec de áudio**, **Taxa de amostragem** (44,1 kHz, 48 kHz ou 96 kHz), **Canais** (Mono, Estéreo ou 5.1) e **Taxa de bits do áudio (kbps)**.
- **Exportar transparência (canal alfa)**: mantém o fundo transparente. Use com ProRes 4444, QuickTime Animation, FFV1, VP9 ou GIF.

### Intervalo e divisão do arquivo

- **Intervalo**: escolha **Sequência inteira** para exportar o projeto todo, ou **Intervalo personalizado** para exportar só um trecho. Defina o **Início** e o **Fim**, ou use **Início no cursor**.
- **Dividir em arquivos**: divide a exportação em partes de até determinada duração em segundos, ou com um limite de tamanho em MB. Útil para plataformas com limite de tamanho.

### Legendas na exportação

Em **Legendas**, escolha **Nenhum**, **SubRip (.srt)** ou **WebVTT (.vtt)** para salvar um arquivo de legendas ao lado do vídeo. Marque **Desenhar as legendas no vídeo (legendas queimadas)** para que as legendas fiquem gravadas na imagem.

### Destino e início

1. Escolha a **Pasta de destino** e o **Nome do arquivo**.
2. Marque **Renderizar em segundo plano**, se quiser continuar editando enquanto o vídeo é gerado.
3. Clique em **Exportar** para iniciar.

### Fila de renderização

Cada exportação entra na fila de renderização. Abra a fila com o botão **Fila de renderização** ou em **Arquivo › Fila de renderização…**. Para cada item, a fila mostra o estado, o progresso, a velocidade e o tempo restante:

- **Na fila**: aguardando a vez.
- **Renderizando**: em andamento.
- **Concluída**: pronto. Use **Abrir arquivo exportado** ou **Mostrar na pasta**.
- **Interrompida**: pode ser continuada com **Retomar**. Ao retomar, o programa aproveita os blocos já gerados.
- **Falhou**: a mensagem explica o motivo.
- **Cancelada**: interrompida pelo usuário.

Use **Cancelar exportação** para parar um item, **Remover da fila** para tirá-lo da lista e **Limpar concluídas** para esvaziar os itens já prontos.

## Salvar, salvamento automático e recuperação

![Aba Geral das configurações, com o salvamento automático.](imagens/pt-BR/salvar.jpg)

### Salvar o projeto

- **Arquivo › Salvar** (Ctrl+S): grava as alterações no arquivo do projeto.
- **Arquivo › Salvar como…** (Ctrl+Shift+S): grava uma cópia do projeto com outro nome ou em outra pasta. O projeto passa a ter o nome do arquivo, que aparece no título da janela.
- **Arquivo › Criar cópia de segurança**: cria uma cópia de segurança do projeto no momento atual. O programa guarda até 10 cópias de cada projeto, na pasta de cópias de segurança do aplicativo.

O arquivo do projeto tem a extensão .med. Os arquivos das mídias originais não são alterados pelo programa.

### Salvamento automático

Por padrão, o programa salva uma cópia de recuperação a cada 5 minutos. Você pode desligar essa opção, ou mudar o intervalo, em **Ferramentas › Configurações…**, na aba **Geral**.

A cópia de recuperação não substitui o arquivo do projeto. Ela só é oferecida quando o programa é aberto depois de um fechamento inesperado, como queda de energia ou travamento.

### Recuperar um projeto

Se o programa foi fechado sem salvar, ao abri-lo de novo aparece a pergunta "Recuperar projeto":

- **Sim**: abre o projeto com as últimas alterações.
- **Não**: abre um projeto vazio; a cópia continua guardada e é oferecida de novo na próxima vez.

> Recomenda-se salvar manualmente com Ctrl+S com frequência, mesmo com o salvamento automático ligado.

## Configurações e desempenho

![Janela Configurações, na aba Cache.](imagens/pt-BR/configuracoes.jpg)

Abra as configurações em **Ferramentas › Configurações…** (atalho Ctrl+,). As configurações são divididas em quatro abas. Nada é gravado até você clicar em **Salvar**.

### Aba Geral

- **Usuário › Nome completo**: o seu nome.
- **Idioma do sistema › Idioma**: Alemão, Espanhol, Francês, Inglês, Português (Brasil) ou Português (Portugal). Na primeira execução, o programa usa o idioma do Windows, se for um desses, ou o inglês. Ao salvar, o programa reinicia no novo idioma: antes pergunta sobre alterações não salvas e depois reabre o projeto, se ele estiver salvo. O manual também abre no idioma escolhido. Para adicionar outro idioma, clique em **Instalar um novo idioma**: o programa mostra os idiomas publicados no site, baixa e confere o pacote escolhido e já passa a usá-lo, com o manual no mesmo idioma.
- **Tema**: **Escuro**, **Claro** ou **Igual ao Windows**. Você também pode alternar pelo botão **Tema** na barra superior.
- **Verificar por atualizações › Verificar mensalmente**: **Sim** (padrão) ou **Não**. A data da última verificação aparece ao lado. Com **Sim**, ao abrir o programa ele verifica sozinho se há versão nova quando já passaram mais de 30 dias da última verificação. A consulta envia só o idioma da interface e o sistema operacional; sem internet, nada aparece.
- **Abrir o último projeto ao iniciar**.
- **Pastas padrão**: a pasta dos projetos e a pasta das exportações.
- **Salvamento automático**: ligar ou desligar a cópia de recuperação e definir o intervalo.

O nome, o idioma, o tema e a preferência de atualizações ficam no Registro do Windows, em `HKEY_CURRENT_USER\Software\Meu Editor de Vídeo`.

### Aba Desempenho

![Aba Desempenho, com o hardware detectado.](imagens/pt-BR/desempenho.jpg)

- **Hardware detectado**: mostra o processador, a memória, as placas de vídeo, os discos e se a placa de vídeo pode decodificar e codificar vídeo. O programa também indica as limitações do computador e uma recomendação de uso.
- **Pré-visualização**: a **Qualidade padrão da pré-visualização** pode ser **Automática**, **Completa**, **1/2 da resolução** ou **1/4 da resolução**. Na opção Automática, o programa escolhe conforme o computador e o projeto, e reduz a resolução durante a reprodução se o computador não acompanhar. A **Memória para quadros da pré-visualização** define quanto espaço usar para guardar quadros prontos.
- **Proxies**: **Usar proxies na pré-visualização quando existirem** e **Gerar proxies automaticamente para vídeos acima de 1080p**.
- **Aceleração**: **Usar a placa de vídeo para decodificar e codificar vídeo** e **Renderizar a fila de exportação em segundo plano**.
- **Inteligência artificial**: o **Dispositivo da IA** pode ser **GPU (DirectML), com recuo para a CPU**, ou **Somente CPU**. Com a opção de GPU, se a placa ou o driver falhar, o modelo é carregado no processador automaticamente. O botão **Gerenciar modelos…** abre a janela de modelos de IA.

### Aba Cache

O cache guarda miniaturas, formas de onda, proxies e máscaras de IA, para que não precisem ser recalculados. Nesta aba você vê quanto espaço cada área usa, define o **Limite do cache** em GB (padrão de 4 GB), e pode usar **Aplicar o limite agora** ou **Limpar cache**.

Quando o limite é ultrapassado, os itens usados há mais tempo são apagados. Os projetos e as mídias originais nunca são apagados pela limpeza do cache.

### Aba Atalhos

Esta aba mostra todas as ações do programa, agrupadas por categoria. Para trocar um atalho:

1. Clique no campo do atalho.
2. Pressione a nova combinação de teclas.
3. Clique em **Salvar**.

Se a combinação já estiver em uso por outra ação, o programa avisa e não deixa salvar. Use **Padrão** numa ação para voltar ao atalho original, ou **Restaurar todos os padrões** para desfazer todas as mudanças. Os menus sempre mostram o atalho em uso.

## Atalhos de teclado

Estes são os atalhos padrão. Você pode mudá-los em **Ferramentas › Configurações… › Atalhos**, menos os da gravação de tela, que são fixos.

| Ação | Atalho |
|---|---|
| Novo projeto | Ctrl+N |
| Abrir projeto | Ctrl+O |
| Salvar | Ctrl+S |
| Salvar como | Ctrl+Shift+S |
| Importar mídia | Ctrl+I |
| Exportar | Ctrl+E |
| Desfazer | Ctrl+Z |
| Refazer | Ctrl+Y ou Ctrl+Shift+Z |
| Configurações | Ctrl+, |
| Manual do usuário | F1 |
| Assistente virtual | Shift+F1 |
| Reproduzir / pausar | Espaço |
| Tela cheia | F11 (Esc ou F11 para sair) |
| Quadro anterior | ← |
| Próximo quadro | → |
| Voltar 1 segundo | Shift+← |
| Avançar 1 segundo | Shift+→ |
| Ir para o início | Home |
| Ir para o fim | End |
| Corte anterior | ↑ |
| Próximo corte | ↓ |
| Dividir clipe no cursor | S ou Ctrl+K |
| Excluir | Delete ou Backspace |
| Excluir e fechar o espaço | Shift+Delete |
| Copiar | Ctrl+C |
| Recortar | Ctrl+X |
| Colar | Ctrl+V |
| Duplicar | Ctrl+D |
| Selecionar tudo | Ctrl+A |
| Agrupar | Ctrl+G |
| Desagrupar | Ctrl+Shift+G |
| Adicionar marcador | M |
| Zoom da gravação de tela (liga e desliga) | Ctrl+Alt (um toque) |
| Ligar/desligar ímã | N |
| Aproximar a linha do tempo | Ctrl++ (tecla de mais) |
| Afastar a linha do tempo | Ctrl+- (tecla de menos) |
| Ajustar à janela | Shift+Z |
| Multicâmera: câmera 1 a 4 | Alt+1 a Alt+4 |
| Parar a gravação de tela | F10 |
| Fechar a janela de gravação (sem gravação em andamento) | Esc |

## Privacidade

O Meu Editor de Vídeo foi feito para funcionar no seu computador:

- Seus vídeos, fotos, áudios, textos e projetos são processados somente no seu computador.
- Os recursos de inteligência artificial também rodam no seu computador. Nenhum conteúdo é enviado para a internet, a menos que você ligue a IA na nuvem (veja abaixo).
- O programa não coleta dados de uso e não envia telemetria.
- O programa não se atualiza sozinho: ele só verifica se há versão nova, e você decide se a instala.

Existem quatro exceções. Em **Ajuda › Verificar atualizações** (e a cada 30 dias, se a opção estiver ligada), o programa consulta o site dele enviando apenas o idioma da interface e o sistema operacional. Quando você clica em **Instalar** na ferramenta **Baixar modelos de IA**, o programa baixa os arquivos dos modelos de IA dos sites oficiais dos seus autores, que são os endereços huggingface.co e github.com. Só os modelos escolhidos são baixados, e nenhum dado do seu projeto é enviado. Depois de instalados, os modelos funcionam sem internet. Você também pode instalar pacotes de modelo já baixados, com **Instalar pacote…**, sem usar a internet. Quando você abre **Instalar um novo idioma** em **Configurações**, o programa lê no site dele a lista de idiomas e baixa o pacote do idioma que você escolher; nenhum dado seu ou do seu projeto é enviado.

A quarta exceção é a **IA na nuvem** da **Central de IA**, que é opcional e vem desligada. Só depois que você a liga, cadastra a chave de API de um provedor e confirma a janela de consentimento, o programa envia ao provedor escolhido exatamente o que essa janela mostrou (arquivos, quadros ou texto), diretamente ao endereço do provedor, por conexão segura. O programa não usa servidor intermediário e não guarda a chave fora do cofre de credenciais do sistema. O que o provedor faz com os dados (retenção, uso) segue os termos e a política de privacidade dele, e a cobrança é feita por ele. Você pode desligar a IA na nuvem a qualquer momento.

Para ver as licenças e os componentes de terceiros usados, abra **Ajuda › Sobre o Meu Editor de Vídeo**. O texto completo das licenças fica em **Ajuda › Licenças de terceiros**.

## Solução de problemas

### O recurso de IA está "Indisponível"

O modelo do recurso ainda não foi instalado. Vá em **Ferramentas › Modelos de IAs Locais**, clique em **Baixar modelos…**, escolha os modelos e clique em **Instalar**. A ferramenta instala primeiro as dependências, se houver. Para o recurso Remover fundo, nenhuma instalação é necessária.

### A IA na nuvem não envia ou a tarefa falhou

Confira, na **Central de IAs Remotas e na Nuvem**, se a nuvem e o provedor estão ligados, se a chave de API foi guardada (**Provedores**, **Guardar chave**) e se o limite de custo não foi atingido (**Configurações de IA**). Em **Tarefas**, a tarefa com falha mostra o motivo informado pelo provedor e uma dica para os casos mais comuns, como cobrança pendente ou chave recusada. Sem internet, nada é cobrado e o editor continua funcionando. Se a conexão caiu no meio do envio, a tarefa fica como incerta e não é reenviada sozinha: confira o estado antes de tentar de novo.

### A instalação de um modelo foi interrompida

Abra **Baixar modelos…** de novo e clique em **Instalar**. O download continua de onde parou. Se o arquivo baixado estiver incompleto ou alterado, ele é descartado e baixado outra vez.

### A pré-visualização está travando ou lenta

- No alto do monitor, em **Resolução da pré-visualização**, escolha **1/2** ou **1/4**.
- Ative o uso de proxies, criando proxies dos vídeos grandes com **Gerar proxy de edição (540p)**.
- Feche outros programas pesados enquanto edita.
- Em **Configurações › Desempenho**, confira se a aceleração por placa de vídeo está ligada.

A exportação sempre usa a resolução original, por isso um vídeo pode travar na pré-visualização e ainda assim ser exportado corretamente.

### Uma mídia aparece como ausente

O arquivo foi movido, renomeado ou apagado. Use **Projeto › Localizar mídias ausentes…** para indicar o novo caminho. Para evitar isso, use **Empacotar mídias no projeto** antes de mover o projeto.

### "Formato de arquivo não suportado"

O programa não lê esse formato. Converta o arquivo para um formato comum, como MP4 (vídeo) ou MP3 e WAV (áudio), com outro programa de conversão, e importe de novo.

### A exportação falhou

- Leia a mensagem na fila de renderização. Ela indica o motivo.
- Se aparecer a mensagem de codec incompatível com o formato, escolha outro codec ou outro formato.
- Se o erro envolver a placa de vídeo, escolha o codificador **Software (mais compatível)** e exporte de novo.
- Se o arquivo não abrir em outros aparelhos, use o modelo **Computadores e notebooks** ou o formato MP4 com H.264.

### Perdi alterações depois de um travamento

Ao abrir o programa, responda **Sim** à pergunta "Recuperar projeto". Se ela não aparecer, procure a cópia de segurança do projeto, que fica na pasta de cópias de segurança do aplicativo, dentro de `%LOCALAPPDATA%\MeuEditorDeVideo\backups`.

### O programa não abre ou apresenta erros

Os registros de funcionamento (logs) ficam na pasta `%LOCALAPPDATA%\MeuEditorDeVideo\logs`. Para abri-la, use **Ajuda › Abrir pasta de logs** (ou pressione Windows + R, cole esse caminho e pressione Enter). Ao pedir ajuda, envie o arquivo de registro mais recente junto com o texto de **Ajuda › Informações do sistema…**. Os registros não contêm o conteúdo dos seus vídeos. No Linux, a pasta é `~/.local/share/MeuEditorDeVideo/logs`.

### No Linux, a gravação de tela não funciona

No Linux com Wayland (o padrão no Ubuntu e no Debian com GNOME), o sistema não permite que outros programas capturem a tela: a gravação da tela fica indisponível (com um aviso) e o F10 só funciona com o programa em primeiro plano. A câmera e o microfone continuam funcionando. Para gravar a tela, saia da sessão e, na tela de entrada, escolha a sessão **Xorg** (por exemplo, "Ubuntu em Xorg").

### Dúvidas sobre a versão instalada

Abra **Ajuda › Sobre o Meu Editor de Vídeo** para ver a versão do programa, a licença, as informações de privacidade e a lista de componentes e modelos de IA usados. Na mesma janela, **Visite nosso website** abre o site do Meu Editor de Vídeo no seu idioma e **GitHub** abre o código-fonte. Para falar com o suporte, use **Ajuda › Suporte Técnico**.

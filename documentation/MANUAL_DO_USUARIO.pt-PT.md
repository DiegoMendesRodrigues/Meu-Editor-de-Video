# Manual do utilizador — Meu Editor de Vídeo

Este manual explica como instalar, usar e configurar o Meu Editor de Vídeo. Ele foi escrito para quem nunca editou vídeo antes. Os nomes de menus e botões são os mesmos que aparecem no ecrã.

Os textos em **negrito** são nomes de menus, botões e opções. O símbolo › separa os níveis de um menu: **Ficheiro › Exportar…** significa abrir o menu Ficheiro e escolher Exportar.

## Novidades das versões 1.6.0, 1.5.0 e 1.4.1

**Versão 1.6.0 (16 de dezembro de 2026): IA local para cor, voz, ampliação e máscaras.** A IA local corre no seu computador, sem enviar nada para a internet; só a Central de IAs, opcional, usa fornecedores externos.

- **Cor com IA:** **Corrigir a cor automaticamente**, paletas de cor com um clique e **Combinar cor** no separador **IA Local › Cor**; a melhoria de imagem aceita agora também modelos Real-ESRGAN e APISR.
- **Ampliar vídeo (4×):** amplia o trecho do clipe com o modelo escolhido para o seu computador (placa gráfica ou processador), com tempo estimado.
- **Voz:** **Aprimorar voz** e **Embelezar voz** em tempo real, cenários prontos calibrados pelo áudio do clipe, redução de ruído por IA e separação de voz e música. O áudio original continua na linha de tempo, numa pista silenciada.
- **Máscaras inteligentes:** o **Pincel inteligente** desenha a máscara do objeto com alguns cliques; **Acompanhar objeto** faz a máscara seguir o objeto no vídeo (e para sozinho num corte de cena); **Usar o objeto** aplica cor, desfoque ou preto e branco só no objeto ou só no fundo.
- **Remover objeto, cor do objeto e camada própria:** com uma máscara, **Remover o objeto** (MI-GAN) preenche o espaço com o fundo, **Corrigir a cor do objeto** corrige só a cor dele e **Objeto em camada própria** leva-o para uma pista acima. O acompanhamento ganhou **Continuar no plano seguinte** e a estimativa de tempo mais exata.
- **Mais efeitos visuais:** onze efeitos novos em oito famílias (Cor e imagem, Cinematográficos, Iluminação, Distorção e glitch, Partículas e ambiente, Movimento e câmara, Composição e Transformação visual), com 59 predefinições prontas nas galerias da biblioteca: **Duotone**, **Isolar cor**, **Tilt-shift**, **Foco suave**, **Cinema**, **Iluminação**, **Sinal digital**, **Ambiente**, **Câmara**, **Composição** e **Estilo artístico**. Os efeitos com sorteio têm uma **Semente**, para o resultado ser igual no monitor e na exportação.
- **Acessórios no rosto:** em **Vídeo › Retocar**, o novo efeito **Acessórios no rosto** prende ao rosto óculos, chapéus, coroa, orelhas, bigode, barba, nariz de palhaço e máscara (15 modelos 2D, desenhados para o programa). O acessório acompanha o rosto no vídeo, fotograma a fotograma.
- **Zoom na gravação de ecrã:** durante a gravação, um toque em **Ctrl+Alt** amplia o ecrã em 25 %, duplica o tamanho do cursor e faz a imagem acompanhar o rato; outro toque volta ao normal. A janela de gravação mostra as teclas de atalho antes de começar (no Windows).
- **Três novos fornecedores de IA remota:** **Alibaba** (Wan 3.0, Wan 2.7 e Wan 2.6, com um gestor de regiões), **BytePlus** (Seedance 2.5, 2.0 e 1.0) e **Vidu** (Vidu Q3 Pro, Q3 Turbo e Q3 Pro Fast). Consulte a **Central de IAs Remotas e na Nuvem**.
- **Remover objeto mais rápido e mais seguro:** o modelo MI-GAN (cerca de 27 MB) preenche o fundo na placa gráfica, em cerca de 0,04 s por imagem, e o programa avisa quando o seguimento da máscara termina antes do fim do clipe. O **Assistente virtual** também abre dentro da Central de IAs.
- O **Assistente virtual** passa também a responder sobre as IAs: fornecedores, modelos, preços e comparações da Central de IA e as IAs locais.
- Um traço azul separa as secções dos separadores de Propriedades, e as tarefas demoradas mostram um aviso de progresso no topo do painel.
- **Imagem e áudio na BytePlus e na Vidu:** além de vídeo, os dois fornecedores geram agora imagens e áudio pela Central de IAs.
- **Central de IAs mais organizada:** oculte das listas os modelos que não usa, continue a acompanhar uma tarefa quando o fornecedor recusa o cancelamento e veja no simulador e no comparador as unidades de faturação escritas por extenso.
- **O editor lembra-se de onde estava:** o painel de Propriedades, o esquema, o zoom e os textos dos formulários de IA continuam como estavam quando volta da Central de IAs.

**Versão 1.5.0 (7 de dezembro de 2026): IAs remotas e na nuvem.** A grande novidade é a **Central de IAs Remotas e na Nuvem**, que liga o editor a fornecedores externos de inteligência artificial (OpenAI, Anthropic, fal.ai, Runware, ElevenLabs, WaveSpeedAI, Magnific, HeyGen e Kie.ai) para gerar imagem, vídeo e voz e escrever textos, com a sua própria chave de API. Vem desligada, e nada sai do seu computador sem a sua autorização em cada envio. Veja os detalhes em **Central de IAs Remotas e na Nuvem**, na secção **Inteligência artificial**.

![Catálogo de modelos, com os filtros, a lista de modelos e o formulário do modelo escolhido.](imagens/pt-PT/central-catalogo.jpg)

- **Visão geral, Fornecedores e Catálogo de modelos:** registe a chave de cada fornecedor, veja o saldo e filtre os modelos por fornecedor, tipo de conteúdo e aquilo que o modelo faz.
- **Comparador de preços e Simulador de custos:** estime o custo antes de enviar seja o que for.
- **Consentimento em cada envio, limites de custo e Histórico de consumo:** vê o que vai ser enviado, controla quanto gasta e acompanha o consumo por período e por fornecedor.
- **Tarefas e Visualizador de testes:** acompanhe a geração, cancele quando o fornecedor o permitir e veja e ouça o resultado antes de decidir o que fazer com ele.
- **Biblioteca de resultados:** cada resultado concluído é transferido uma única vez para a pasta Library, com miniatura, filtros e botões para inserir no projeto.
- **IA remota no editor:** o separador **IA Remota** do painel Propriedades envia pedidos às IAs remotas usando o clipe selecionado e os seus multimédia, e coloca o resultado automaticamente na biblioteca do projeto e na linha temporal.
- **Modelos de IAs Locais:** o menu **Ferramentas › Modelos de IAs Locais** gere os modelos que são executados no seu computador, que continuam a funcionar sem internet.

**Versão 1.4.1 (4 de dezembro de 2026).**

- A transferência dos modelos de IA tenta novamente de forma automática depois de uma falha de rede e explica o que fazer quando o ficheiro deixou de estar disponível.
- A janela de fala (legendas e voz) já vem com o idioma da interface e inclui francês e alemão.
- As galerias de **Filtros**, **Efeitos** e **Cor** mostram miniaturas feitas com fotogramas de vídeo reais, e o separador **IA Local** mostra o resultado do **Remover fundo**.
- Podem ser instalados mais seis idiomas a partir do site (italiano, indonésio, turco, tagalo, neerlandês e dinamarquês), com o manual no mesmo idioma.
- O programa funciona no Windows 11 e no Linux (Debian 12 ou mais recente, Ubuntu 22.04 ou mais recente), com pacotes para Debian e Ubuntu, Fedora e Arch Linux.
- Corrigido o erro ao fechar o editor, e textos e traduções revistos nos seis idiomas.

## Primeiros passos

O Meu Editor de Vídeo é executado no Windows 11 de 64 bits e no Linux de 64 bits (Debian 12 ou mais recente, Ubuntu 22.04 ou mais recente). No Windows, use um dos dois ficheiros de instalação:

- **MeuEditorDeVideo-…-Setup.exe**: instalador completo. Recomendado para a maioria das pessoas.
- **MeuEditorDeVideo-…-x64.msi**: pacote do Windows Installer, para quem prefere instalar pelo padrão do Windows.

Execute o ficheiro, siga os ecrãs e, ao final, abra o programa pelo menu Iniciar. Não é preciso instalar mais nada separadamente.

> Se o Windows mostrar o aviso "O Windows protegeu o computador", clique em "Mais informações" e depois em "Executar mesmo assim". Esse aviso aparece em programas sem certificado de assinatura digital.

No **Linux**, instale o pacote **meu-editor-de-video_…_amd64.deb** com o comando `sudo apt install ./meu-editor-de-video_…_amd64.deb`; o apt instala também as bibliotecas necessárias. Depois, abra o programa pelo menu de aplicações ou com o comando `meu-editor-de-video`. Para a narração de textos, instale também o pacote `espeak-ng`.

### Requisitos do computador

Estes são os requisitos previstos na especificação do produto:

- **Mínimo:** Windows 11 de 64 bits, processador Intel Core i5 ou AMD Ryzen 5, 16 GB de memória RAM, placa gráfica compatível com Direct3D e SSD com pelo menos 512 GB.
- **Recomendado:** Windows 11 de 64 bits, processador Intel Core i7 ou AMD Ryzen 7, 32 GB ou mais de memória RAM, placa gráfica NVIDIA RTX ou AMD Radeon com 8 GB ou mais de memória de vídeo e SSD NVMe de 1 TB ou mais.

Uma placa gráfica dedicada não é obrigatória para o programa funcionar, mas deixa a pré-visualização, a exportação e os recursos de inteligência artificial bem mais rápidos.

No Linux valem a mesma memória e o mesmo armazenamento, e os recursos de inteligência artificial são executados no processador.

### Ao abrir o programa

![Janela Bem-vindo ao Meu Editor de Vídeos, mostrada na primeira vez.](imagens/pt-PT/boas-vindas.jpg)

Na primeira vez (ou se alguma preferência estiver em falta ou vazia nas preferências do programa), aparece a janela **Bem-vindo ao Meu Editor de Vídeos**. Preencha **Nome Completo**, **Idioma do sistema**, **Tema** (Claro, Escuro ou Acompanhar o sistema operativo) e **Verificar mensalmente se há novas atualizações** (Sim ou Não) e clique em **Guardar as preferências**. Todos os campos são obrigatórios e a janela só fecha depois de guardar. Se escolher outro idioma, o programa reinicia nele. Depois, as preferências podem ser mudadas em **Ferramentas › Definições… › Geral**.

O programa abre diretamente no ecrã de edição, com um projeto novo e vazio chamado "Sem título". Se existir uma cópia de um projeto que não foi fechado corretamente, o programa pergunta se o utilizador quer recuperá-la (veja a secção Guardar, gravação automática e recuperação).

Os últimos cinco projetos abertos aparecem no menu **Ficheiro**, entre separadores. Clique num deles para abrir. Se o ficheiro tiver sido movido ou apagado, o programa avisa e tira-o da lista.

### Criar um projeto

![Janela Novo projeto, com o modelo, o nome, a pasta e as definições do vídeo.](imagens/pt-PT/criar.jpg)

1. Escolha **Ficheiro › Novo projeto…**.
2. Escreva um nome em "Nome do projeto".
3. Escolha a pasta onde o projeto será guardado em "Pasta do projeto" (use **Procurar…** se quiser).
4. Escolha um "Modelo de projeto". Os modelos já trazem a resolução, a proporção e a taxa de fotogramas indicadas. Há modelos para vídeo horizontal (Full HD, 4K e cinema), vertical e quadrado, e modelos para plataformas como YouTube, Instagram, TikTok, WhatsApp e Facebook.
5. Se preferir, ajuste a resolução, a proporção, a taxa de fotogramas (FPS) e o perfil de cores manualmente.
6. Em "Armazenamento dos ficheiros multimédia", escolha uma opção:
   - **Ligar multimédia (os ficheiros ficam onde estão)**: o projeto guarda apenas o caminho dos ficheiros. É o mais leve, mas os ficheiros precisam de continuar no mesmo lugar.
   - **Empacotar multimédia no projeto (.med independente)**: os ficheiros multimédia são copiados para dentro do projeto. Use se quiser levar o projeto para outro computador.
7. Clique em **Criar projeto**.

### Abrir um projeto existente

![Menu Ficheiro, com Abrir… e a lista de projetos recentes.](imagens/pt-PT/abrir-existente.jpg)

Há três maneiras:

- Escolha **Ficheiro › Abrir…** e selecione o ficheiro .med.
- Clique num dos projetos recentes no menu **Ficheiro**.
- Dê um duplo clique no ficheiro .med no Explorador de Ficheiros. O programa abre o projeto automaticamente.

## O ecrã de edição

Depois de criar ou abrir um projeto, o ecrã de edição aparece. Ele está dividido em áreas:

![Janela de edição: biblioteca, monitor, painel Propriedades e linha temporal.](imagens/pt-PT/edicao.jpg)

- **Barra superior** (no topo da janela): à esquerda, os menus **Ficheiro**, **Editar**, **Ver**, **Projeto**, **Ferramentas** e **Ajuda** e os botões **Guardar**, **Anular** e **Refazer**; no centro, o nome do projeto; à direita, **Tema**, **Fila de renderização**, **Exportar** e os botões de minimizar, maximizar e fechar a janela. Arraste a barra para mover a janela e dê um duplo clique nela para maximizar ou restaurar.
- **Biblioteca de ficheiros multimédia** (à esquerda): no alto ficam os separadores Biblioteca de Multimédia, Vídeos, Imagens, Áudios, Elementos Gráficos, Textos, Transições, Efeitos e Cor. Passe o rato sobre um separador para ver o nome completo. Os ficheiros multimédia importados aparecem em grelha, com miniatura e duração.
- **Pré-visualização** (no centro, em cima): mostra o resultado do vídeo. Em cima ficam a resolução da pré-visualização, o botão Proxy e o botão **Maximizar o monitor**, que faz a pré-visualização cobrir a biblioteca e a linha temporal (o painel Propriedades continua visível; clique novamente para restaurar); em baixo, a barra de posição (arraste para ir a qualquer ponto), os botões de reproduzir, pausar e avançar fotograma a fotograma, o volume, a captura de fotograma (guarda o fotograma atual em PNG ou JPEG, na resolução do projeto; também em **Ficheiro › Exportar fotograma atual…**) e o ecrã inteiro.
- **Propriedades** (à direita): mostra as informações e as definições do item selecionado. Está dividida em separadores: **Projeto** (resolução, taxa de fotogramas, duração, quantidade de ficheiros multimédia e clipes, ficheiro), **Multimédia**, **Vídeo**, **Texto**, **Composição**, **IA Local**, **IA Remota**, **Áudio**, **Efeitos**, **Cor** e **Histórico**. No canto inferior direito, os atalhos **Manual do utilizador** e **Assistente virtual** abrem a ajuda com um clique.
- **Linha temporal** (em baixo): onde o utilizador monta o vídeo. Cada linha horizontal é uma faixa. Há uma barra de ferramentas logo acima dela.

> Quando o nome do projeto aparece com a marca "● não guardado", existem alterações que ainda não foram gravadas. Use **Ficheiro › Guardar** ou Ctrl+S.

### Recolher e abrir o painel Propriedades

![Painel Propriedades recolhido: só a faixa de ícones dos separadores, à direita.](imagens/pt-PT/painel-recolhido.jpg)

O painel Propriedades, à direita, pode ficar recolhido: no lugar dele aparece uma faixa estreita só com os ícones dos separadores (Projeto, Multimédia, Vídeo, Texto, Composição, IA Local, IA Remota, Áudio, Efeitos, Cor, Histórico) e, em baixo, os atalhos **Manual do utilizador** e **Assistente virtual**. O programa abre assim, e com o painel recolhido a pré-visualização e a linha temporal ganham espaço.

- **Recolher:** com o painel aberto, clique no botão **»** no canto superior direito dele. (No modo de disposição **Vídeo** o painel não recolhe.)
- **Abrir de novo:** clique no botão **«** no alto da faixa; o painel volta com a largura que tinha.
- **Abrir diretamente num separador:** clique no ícone do separador que quer (por exemplo, **Cor**) e o painel abre já nele. **Manual do utilizador** e **Assistente virtual** abrem a ajuda sem expandir o painel.

### Menus

![Menu Ferramentas aberto na barra de menus do editor.](imagens/pt-PT/menus.jpg)

- **Ficheiro**: novo projeto, **novo a partir de modelo**, abrir, importar multimédia, importar sequência de imagens, guardar, guardar como, criar cópia de segurança, exportar, fila de renderização, exportar fotograma atual (PNG ou JPEG) e os cinco projetos recentes.
- **Editar**: desfazer e refazer; selecionar tudo; dividir; **juntar os cortes** (desfaz uma divisão: clique na régua sobre o ponto do corte; só fica disponível quando os dois lados são a continuação da mesma multimédia, sem ajustes diferentes); recortar, copiar, colar no cursor e duplicar; eliminar, eliminar e fechar o espaço (só na faixa do clipe) e **eliminar e juntar** (fecha o espaço em todas as faixas, mantendo a sincronia; faixas bloqueadas não se movem e a operação é recusada se um clipe de outra faixa ocupar parte do trecho removido).
- **Ver**:
  - **Modo do layout**: **Predefinido**; **Linha temporal** (a linha temporal ocupa toda a largura); **Vídeo** (o monitor ocupa a metade direita, na altura toda).
  - **Qualidade de reprodução**: Automática, Completa, 1/2 ou 1/4.
  - **Nível de zoom no vídeo**: Ajuste (cabe no monitor) ou 10% a 400%; acima do tamanho do monitor aparecem barras de deslocamento.
  - **Reproduzir/Pausar**, **Parar** (volta ao ponto onde a reprodução começou) e **Intervalo de reprodução em loop** (repete a seleção da linha temporal ou, sem seleção, o projeto inteiro).
  - **Régua**: réguas em píxeis do vídeo no alto e à esquerda da imagem.
- **Projeto**: empacotar ficheiros multimédia no projeto, **reenquadrar automaticamente**, **guardar como modelo**, **camada de ajuste**, **clipe composto**, **ecrã dividido**, **multicâmara** e localizar ficheiros multimédia ausentes (veja [Camadas de ajuste, clipes compostos, ecrã dividido e multicâmara](#camadas-de-ajuste-clipes-compostos-ecrã-dividido-e-multicâmara)).
  - **Guardar como modelo…** guarda uma cópia do projeto guardado nos seus modelos. **Ficheiro › Novo a partir de modelo…** escolhe um modelo (seu ou de um pacote), pergunta onde guardar o projeto novo e abre a cópia; o modelo continua intacto.
  - **Reenquadrar automaticamente…** muda o formato do projeto (9:16 para Reels, TikTok e Shorts; 1:1; 4:5; 16:9) e reposiciona cada clipe de vídeo e imagem para cobrir o novo fotograma. Em **Acompanhar**, escolha **Rosto**, **Corpo inteiro** ou **Centro do fotograma**. Para acompanhar a pessoa, o programa usa o modelo de remoção de fundo e cria keyframes de posição, que o utilizador pode ajustar depois no separador Vídeo. Os textos ficam como estão. O andamento aparece no separador **IA Local**, e tudo se desfaz com um único Ctrl+Z.
- **Ferramentas**: mixer de áudio, editor de legendas, importar e exportar legendas, **texto para fala**, **analisar multimédia**, **gravar ecrã, webcam e microfone**, **pacotes de conteúdo**, modelos de IA e definições.
  - **Gravar ecrã, webcam e microfone…** grava a área de trabalho, uma webcam num canto do ecrã e o som de um microfone, tudo ao mesmo tempo, num ficheiro MP4. Com mais de um monitor, escolha em **Ecrã a gravar** qual ecrã gravar (ou todos). Depois, em **O que gravar**, escolha **Ecrã inteiro** ou **Apenas uma janela**; neste caso, escolha em **Janela a gravar** uma das janelas abertas no ecrã escolhido (janelas minimizadas não aparecem; mantenha-a aberta e visível durante a gravação). A webcam ocupa um décimo da largura do ecrã gravado. Ao clicar em **Gravar**, o programa é minimizado e uma contagem 5, 4, 3, 2, 1 aparece no centro do ecrã antes de a gravação começar. Para parar, prima **F10** (funciona com qualquer programa em primeiro plano); o programa volta a aparecer. A gravação vai para a pasta **Gravações** (ao lado do projeto ou em Vídeos › Meu Editor de Vídeo), entra na biblioteca (categoria Gravações) e, se a opção estiver marcada, na linha temporal no cursor. Sem o ecrã, grava só a webcam. No Linux com Wayland, o ecrã não pode ser gravado e o F10 só funciona com o programa em primeiro plano. **Zoom durante a gravação (Windows):** com a gravação em curso, dê um toque em **Ctrl+Alt** (as duas teclas juntas, sem outra tecla) para ampliar o ecrã em 25 %: o cursor duplica de tamanho, fica no centro da imagem ampliada e a imagem acompanha o rato. Um novo toque volta ao normal. O zoom fica no ficheiro gravado. As teclas aparecem na janela antes de gravar e podem ser alteradas em **Definições › Atalhos**.
  - **Pacotes de conteúdo…** instala, exporta e remove pacotes de autocolantes, títulos e modelos de projeto (ficheiros .medpack). Um pacote é um ZIP com as pastas `figurinhas` (PNG, GIF, WebP, JPEG ou SVG), `titulos` (.medtitle) e `modelos` (.med) e, opcionalmente, um `pacote.json` com o nome (por exemplo `{"nome": "Festa de Verão"}`). Os itens que o utilizador mesmo guarda ficam no pacote **Os meus itens**; use **Exportar…** para partilhá-lo.
  - **Texto para fala…** transforma um texto em narração com as vozes instaladas no computador, sem internet. Escreva o texto, escolha a **Voz** e a **Velocidade** e clique em **Gerar e inserir**: o áudio vai para a biblioteca (categoria Narração) e entra na posição do cursor, na primeira faixa de áudio livre ou numa faixa nova chamada Narração. Para ter mais vozes, como as em português, instale-as em **Definições do Windows › Hora e idioma › Fala**. No Linux, a narração usa o espeak-ng (instale o pacote `espeak-ng`).
  - **Analisar ficheiro** dá etiquetas a todos os ficheiros multimédia da biblioteca: tipo, orientação (horizontal, vertical, quadrado), resolução (HD, Full HD, 4K), duração (curto, longo) e som. Com os modelos instalados, também **fala** ou **sem fala**, o número de **cenas** e **pessoa** ou **sem pessoas**. As etiquetas aparecem ao passar o rato sobre a multimédia e a caixa **Pesquisar…** da biblioteca também procura nelas.
- **Ajuda**: **Manual do utilizador** (F1), **Assistente virtual** (Shift+F1), **Atalhos de teclado…**, **Informações do sistema…**, **Abrir pasta de logs**, **Licenças de terceiros**, **Acerca do Meu Editor de Vídeo**, **Suporte Técnico** (abre a página de atendimento no navegador, no idioma do programa), **Verificar atualizações** (consulta pela internet se a versão publicada é igual à instalada e, conforme seja igual ou diferente, mostra "Tem a versão mais recente!" ou a janela **Nova versão disponível**, com a versão, os idiomas, os sistemas suportados, o autor e as ligações para transferir na Microsoft Store e no site AplicativosIA.Online; ao clicar em **Fechar esta janela**, a data da verificação é guardada). Em **Acerca do Meu Editor de Vídeo**, o ícone do LinkedIn abre o perfil do autor no navegador. Aí ficam também as ligações **Visite o nosso website** (o site do programa, no idioma da interface) e **Visite o GitHub do Meu Editor de Vídeo** (o código-fonte).

O **Manual do utilizador** abre este manual dentro do programa, sem internet. A lista à esquerda leva a cada assunto e Ctrl+F procura uma palavra. A janela pode ficar aberta enquanto o utilizador edita.

**Atalhos de teclado…** mostra os atalhos em uso, inclusive os que o utilizador mudou. **Informações do sistema…** mostra a versão, o Windows, o processador, a memória, a placa gráfica, os modelos de IA e as pastas do programa; o botão **Copiar** leva tudo para a área de transferência, útil ao pedir ajuda.

## Importar multimédia

Importar é trazer para o projeto os ficheiros que o utilizador vai usar, como vídeos, fotos, músicas e gravações. Os ficheiros originais não são alterados.

### Formatos aceites

![Biblioteca de multimédia com a resolução e a taxa de fotogramas de cada ficheiro.](imagens/pt-PT/formatos.jpg)

- **Vídeo**: MP4, M4V, MOV, MKV, WebM, AVI, WMV, FLV, MPG e MPEG, M2TS, MTS, TS, 3GP, OGV, MXF e VOB.
- **Áudio**: MP3, WAV, AAC, M4A, FLAC, OGG, OGA, Opus, WMA, AIFF, AIF, AC3 e AMR.
- **Imagem**: JPG e JPEG, PNG, BMP, TIF e TIFF, WebP, TGA, JFIF e SVG.
- **GIF animado**: GIF.
- **Sequência de imagens**: uma série de fotos numeradas, como foto_0001.png, foto_0002.png e assim por diante.

Ficheiros de outros formatos são recusados, com a mensagem "Formato de ficheiro não suportado.".

### Como importar

![Editor com a biblioteca de multimédia e o botão Importar multimédia.](imagens/pt-PT/importar.jpg)

1. Clique em **Importar multimédia** no painel da biblioteca, ou use **Ficheiro › Importar multimédia…** (atalho Ctrl+I).
2. Escolha um ou vários ficheiros e confirme.
3. Acompanhe o progresso. A mensagem "A importar 3 de 10" mostra quantos ficheiros já foram lidos.

O utilizador também pode arrastar ficheiros ou pastas do Explorador de Ficheiros e soltá-los sobre a biblioteca de ficheiros multimédia. Quando o ficheiro está sobre a área certa, aparece a indicação "Solte para importar".

Para uma sequência de imagens, use **Ficheiro › Importar sequência de imagens…**. O programa reconhece a numeração automaticamente.

Cada multimédia importada ganha uma miniatura. Ao selecionar uma multimédia, o separador **Multimédia** das propriedades mostra duração, resolução, taxa de fotogramas e outros dados do ficheiro.

### Organizar a biblioteca

![Menu de contexto de um elemento da biblioteca.](imagens/pt-PT/organizar.jpg)

- Use a caixa **Pesquisar…** para encontrar uma multimédia pelo nome, pela categoria ou pelas etiquetas criadas em **Ferramentas › Analisar ficheiro** (por exemplo "fala", "pessoa" ou "vertical").
- Clique com o botão direito numa multimédia para **Mudar o nome…**, **Definir categoria…**, **Remover categoria**, **Adicionar à linha temporal** ou **Remover do projeto**.
- Remover uma multimédia do projeto não apaga o ficheiro do computador.

### Multimédia ausente

![Aviso de multimédia não encontrada, com os botões Localizar… e Procurar numa pasta…](imagens/pt-PT/ausente.jpg)

Se um ficheiro foi movido, renomeado ou apagado, o projeto mostra o aviso "Alguns ficheiros multimédia do projeto não foram encontrados" ao ser aberto. O aviso também aparece na barra de estado como "Multimédia ausentes", com a quantidade de ficheiros multimédia afetados. Para resolver:

1. Clique em **Localizar…** para indicar o ficheiro, ou em **Procurar em pasta…** para o programa procurar nas pastas e subpastas que o utilizador escolher.
2. Se não quiser localizar agora, clique em **Continuar sem os ficheiros multimédia**. Os trechos ficam marcados como ausentes e podem ser localizados depois.

O utilizador pode abrir essa janela a qualquer momento em **Projeto › Localizar ficheiros em falta…**. Num projeto transferido da internet, o programa não procura ficheiros multimédia nem LUT que estejam noutro computador da rede, porque só consultar esse computador já lhe enviaria os dados de acesso do Windows: esses ficheiros aparecem como ausentes e essas LUT ficam desativadas. Se confiar na origem do projeto, localize os ficheiros nesta janela e ative as LUT no painel **Propriedades**.

Para evitar esse problema ao levar o projeto para outro computador, use **Projeto › Incluir ficheiros no projeto…**. Ele copia os ficheiros multimédia para dentro do ficheiro do projeto.

### Proxies (versões leves para edição)

Um proxy é uma cópia leve de um vídeo grande, em 540p, usada só para a pré-visualização ficar mais fluida. A exportação sempre usa o ficheiro original.

- Para criar um proxy, clique com o botão direito no vídeo na biblioteca e escolha **Gerar proxy de edição (540p)**.
- Para apagar um proxy, escolha **Eliminar proxy**.
- No monitor, a opção **Usar proxies na pré-visualização** liga ou desliga o uso dos proxies.
- Em **Ferramentas › Definições…**, o utilizador pode pedir que os proxies sejam gerados automaticamente para vídeos acima de 1080p.

## Editar na linha temporal

A linha temporal é onde o vídeo é montado da esquerda para a direita. O **cursor** (uma linha vertical) mostra o instante que está a ser visto na pré-visualização. Os pedaços de multimédia colocados nas faixas são chamados de clipes.

### Colocar ficheiros multimédia na linha temporal

![Clipes de vídeo, áudio e texto colocados nas faixas da linha temporal.](imagens/pt-PT/colocar.jpg)

- Arraste uma multimédia da biblioteca para uma faixa.
- Ou selecione a multimédia na biblioteca e clique em **Adicionar à linha temporal**, na barra de ferramentas. Imagens e áudios entram na posição do cursor: a imagem vai para uma faixa de Imagem livre, senão para uma faixa de vídeo vazia; o áudio vai para uma faixa de áudio livre nesse trecho. Se nenhuma servir, o programa cria uma faixa nova.

### Mover, cortar e dividir

![Menu de contexto de um clipe, com Dividir, Velocidade… e Eliminar e fechar o espaço.](imagens/pt-PT/mover.jpg)

- **Mover**: arraste o clipe para outro lugar da faixa ou para outra faixa do mesmo tipo.
- **Aparar o início ou o fim**: arraste a borda do clipe para encurtar ou alongar o trecho usado.
- **Dividir**: posicione o cursor no ponto desejado e clique em **Dividir** na barra de ferramentas, ou prima S. O clipe é cortado em duas partes nesse ponto.
- **Juntar os cortes** (menu Editar): volta a juntar as duas partes de um clipe dividido. Posicione o cursor sobre o ponto do corte; só funciona quando as duas partes são a continuação da mesma multimédia, sem ajustes diferentes.
- **Eliminar**: selecione o clipe e prima Delete. Também é possível usar o botão **Eliminar seleção**.
- **Eliminar e fechar espaço**: apaga o clipe e puxa os clipes seguintes para preencher o vazio. Use Shift+Delete.
- **Cortar e ampliar**: selecione um clipe de vídeo ou imagem e clique no botão de corte na barra de botões da linha temporal. Na janela que abre, arraste sobre o fotograma para marcar a área que deve ficar no vídeo: arraste dentro da área para a mover, use as pegas dos cantos e das margens para mudar o tamanho, ou arraste fora dela para desenhar outra. A barra de tempo percorre o clipe para escolher um fotograma de referência. Em **Proporção**, escolha **Livre**, a proporção do projeto, a original ou uma fixa (16:9, 9:16, 1:1, 4:3, 3:4, 4:5); com proporção fixa, só os cantos mudam o tamanho. **Tamanho** mostra a área em píxeis do vídeo. Ao clicar em **Aplicar**, a área marcada é ampliada para ocupar o fotograma, centrada; se a proporção dela for diferente da do projeto, sobram faixas. A rotação e os keyframes de posição e escala do clipe são removidos, e o tamanho do projeto não muda. **Repor** volta ao fotograma inteiro. Ctrl+Z desfaz.
- **Adicionar texto simples**: o botão **T** da barra de botões da linha temporal cria um texto simples na posição do cursor e abre logo o separador **Texto** das propriedades para escrever e formatar.
- **Ferramentas de desenho**: o botão de formas abre um menu com **Retângulo**, **Seta**, **Elipse**, **Triângulo**, **Linha** e **Polígono**. A forma escolhida entra na posição do cursor, com 5 segundos, numa faixa de gráficos livre, e o separador **Vídeo** das propriedades abre para ajustar tamanho, cor e contorno.
- **Copiar, recortar, colar e duplicar**: use Ctrl+C, Ctrl+X, Ctrl+V e Ctrl+D. Ao colar, o clipe vai para a posição do cursor.

### Íman e edição em cascata

![Barra de ferramentas da linha temporal, com o íman de alinhamento ligado.](imagens/pt-PT/ima.jpg)

- **Íman de alinhamento** (tecla N): quando ligado, o clipe "gruda" nas bordas de outros clipes e no cursor, o que facilita encaixar as partes sem deixar espaços. O botão fica na barra de ferramentas.
- **Edição em cascata (ripple)**: quando ligada, mover ou aparar um clipe empurra os clipes seguintes, sem deixar buracos.

### Faixas

![Botão Adicionar faixa aberto, com os tipos de faixa.](imagens/pt-PT/trilhas.jpg)

As faixas são as linhas horizontais da linha temporal. Para adicionar uma faixa, clique no botão **Adicionar faixa** e escolha o tipo (todas as faixas novas, criadas pelo utilizador ou pelo programa, entram no topo, acima de todas as outras):

- **Faixa de vídeo**
- **Faixa de áudio**
- **Faixa de imagem**
- **Faixa de texto**
- **Faixa de legenda**
- **Faixa de efeitos**

Em cada faixa, no cabeçalho à esquerda, há três botões:

- **Ocultar**: esconde a faixa na pré-visualização.
- **Mudo**: silencia a faixa de áudio.
- **Bloquear**: impede alterações na faixa, para evitar mexer no que já está pronto.

Clique com o botão direito no nome da faixa para **Mudar o nome da faixa…** ou **Remover faixa**. Para mudar a ordem das faixas, arraste o nome de uma faixa para cima ou para baixo (ou use **Mover faixa para cima** e **Mover faixa para baixo** no mesmo menu). A faixa de cima aparece à frente.

### Agrupar e vincular

- **Agrupar** (Ctrl+G): une vários clipes para que se movam juntos. Use **Desagrupar** (Ctrl+Shift+G) para separar.
- **Ligar áudio e vídeo**: faz o áudio de um vídeo seguir o vídeo. Use **Desligar áudio e vídeo** para separar.

### Velocidade do clipe

Clique com o botão direito no clipe e escolha **Velocidade…** para deixá-lo mais rápido ou mais lento. No separador **Vídeo** das propriedades, a lista de velocidades vai de 0,25× (câmara lenta) a 8× (acelerado).

### Ativar e desativar clipes

![Clipe desativado na linha temporal, esbatido e com o símbolo ⊘.](imagens/pt-PT/ativar.jpg)

Clique com o botão direito no clipe e escolha **Ativar/desativar clipe**. Um clipe desativado continua na linha temporal (esbatido e com o símbolo ⊘), mas não aparece nem soa na reprodução e na exportação.

### Camadas de ajuste, clipes compostos, ecrã dividido e multicâmara

![Menu Projeto, com camada de ajuste, clipe composto, ecrã dividido e multicâmara.](imagens/pt-PT/camadas.jpg)

- **Camada de ajuste** (**Projeto › Adicionar camada de ajuste**): cria, no cursor, um clipe de 5 segundos numa faixa de efeitos. Os efeitos e a correção de cor colocados nele valem para **todas as faixas abaixo**, durante o tempo do clipe. Selecione a camada e adicione efeitos nos separadores **Efeitos** e **Cor**. A opacidade da camada dosa o efeito e as máscaras limitam a área. Estique ou mova a camada como qualquer clipe.
- **Clipe composto** (**Projeto › Criar clipe composto…** ou menu de contexto): junta os clipes selecionados (com os áudios vinculados) num único clipe, que se move, corta e recebe efeitos como um só. As faixas e as posições originais ficam guardadas dentro dele. **Desfazer clipe composto** devolve os clipes à linha temporal, em faixas novas, só com o trecho que o clipe composto mostrava. O som do clipe composto acompanha a velocidade, a curva de velocidade (Time Warp) e a inversão do próprio clipe composto, como o de um clipe normal.
- **Ecrã dividido** (**Projeto › Ecrã dividido**): selecione de 2 a 4 clipes de vídeo ou imagem, cada um numa faixa diferente, e escolha um modelo: **2 lado a lado**, **2 empilhados**, **3 colunas**, **3 faixas**, **1 grande e 2 pequenos** ou **4 em grelha**. Cada clipe (na ordem das faixas, de cima para baixo) é ampliado para cobrir a sua parte do fotograma e recortado no excesso. Ajuste depois a posição e o recorte no separador Vídeo.
- **Multicâmara** (**Projeto › Multicâmara**): coloque cada câmara numa faixa de vídeo, sincronizadas (por exemplo, com **Sincronizar pelo áudio**). Durante a reprodução ou parado, escolha **Câmara 1** a **Câmara 4** (Alt+1 a Alt+4, com o foco na linha temporal) para mostrar aquela câmara **a partir do cursor**: o programa corta todas as câmaras no cursor e desativa as outras. A câmara 1 é a faixa de vídeo mais alta com clipe no cursor. O áudio não muda.

### Cor do clipe

Para identificar clipes de um jeito visual, selecione um ou mais clipes, clique com o botão direito e escolha **Cor do clipe**. A cor fica guardada no projeto e pode ser desfeita com Ctrl+Z. Escolha **Automática (pelo tipo)** para voltar à cor padrão (vídeo, imagem, áudio ou texto).

Projetos com cores de clipe usam o formato 1.3. Versões anteriores do programa abrem esses projetos com um aviso e ignoram as cores.

### Marcadores

Marcadores são lembretes na régua de tempo, úteis para anotar pontos importantes, como o início de uma fala.

- Posicione o cursor e clique em **Adicionar marcador** ou prima M.
- Clique com o botão direito no marcador para **Mudar o nome do marcador…** ou **Remover marcador**.

### Zoom da linha temporal

Use os botões de zoom na barra de ferramentas, ou os atalhos:

- Aproximar: Ctrl + tecla mais (ou + do teclado numérico)
- Afastar: Ctrl + tecla de menos (ou - do teclado numérico)
- Ajustar à janela: Shift+Z

### Desfazer e refazer

- **Anular** (Ctrl+Z) e **Refazer** (Ctrl+Y ou Ctrl+Shift+Z) voltam e avançam as últimas ações.
- O separador **Histórico**, nas propriedades, mostra a lista de ações feitas. Clique numa delas para voltar o projeto àquele ponto.

### Navegar pelo vídeo

- Espaço: reproduz ou pausa.
- Setas para a esquerda e para a direita: voltam ou avançam um fotograma.
- Shift com as setas: voltam ou avançam um segundo.
- Cima e baixo: vão para o corte anterior e para o próximo corte.
- Home e End: vão para o início e para o fim.

## Efeitos visuais, texto e transições

Para aplicar um efeito, selecione o clipe na linha temporal e use os separadores das propriedades. O utilizador também pode usar as secções da biblioteca, como **Efeitos**, **Cor** e **Transições**: clique duas vezes num item para aplicá-lo no cursor ou ao clipe selecionado, ou use o botão **Aplicar ao clipe selecionado**. Efeitos e transições também se aplicam a imagens, autocolantes e textos, e o separador **Cor** ajusta as cores de imagens e autocolantes. Ao inserir um clipe, o painel de propriedades abre-se sozinho no separador certo: **Texto** para textos, **Vídeo** para vídeos, imagens e autocolantes, e **Áudio** para áudios.

![Biblioteca de transições ao lado do monitor e da linha temporal.](imagens/pt-PT/transicoes.jpg)

A secção **Efeitos** da biblioteca mostra os efeitos de vídeo prontos em miniaturas, separados por categoria (escolha a categoria na lista acima das miniaturas): **Tendências**, **Aberturas**, **Encerramentos**, **Amor**, **Festa**, **Moldura**, **Destaque**, **Distorção**, **Falha digital**, **Cintilação**, **Grunge**, **Lupa**, **Luz**, **Retro**, **Tremido**, **Diapositivos**, **Ecrã dividido**, **Temporizador**, **Visor** e **Utilitários** (desfocagem, nitidez, vinheta, chroma key e os outros efeitos básicos). Cada miniatura mostra o efeito aplicado a uma imagem de vídeo real; nos efeitos de movimento, como o **Tremido**, a miniatura sobrepõe instantes vizinhos para indicar o movimento. Os efeitos são animados pelo tempo do clipe: as **Aberturas** revelam o vídeo no início do clipe, os **Encerramentos** escondem-no no fim e o **Temporizador** acompanha a duração do clipe. Depois de aplicado, o efeito aparece no separador **Efeitos** das propriedades, onde o utilizador escolhe o estilo, a intensidade, a velocidade, a cor e outros ajustes.

A secção **Filtros** da biblioteca (ao lado de **Efeitos**) traz looks prontos que mudam de uma vez a cor, o ambiente e o estilo do vídeo ou da imagem, sem ajustar cada parâmetro. Escolha a categoria na lista acima das miniaturas: **Básico**, **Destaques**, **Monocromático**, **Estilo de vida**, **Cinematográfico**, **Retro**, **Primavera**, **Interiores**, **Noturno** e **Criativos**. Cada miniatura mostra o filtro aplicado a uma imagem de vídeo real de uma praia. Selecione o clipe e faça duplo clique no filtro (ou use **Aplicar ao clipe selecionado**). O filtro é feito de efeitos comuns (ajustes de cor, curvas, rodas de cor, vinheta, grão, brilho suave), que aparecem no separador **Efeitos** das propriedades: aí pode ajustar ou remover cada um.

### Separador Vídeo

![Separador Vídeo das propriedades do clipe, com a transformação e o 3D.](imagens/pt-PT/aba-video.jpg)

Este separador reúne as definições de movimento e tempo do clipe:

- **Transformação**: posição X e Y, escala, rotação e opacidade. Ao lado de cada valor há um botão ◇ que cria um keyframe. Também é possível fazê-lo diretamente no monitor: com o clipe selecionado na linha temporal, arraste-o dentro do vídeo para o mover, arraste a pega redonda acima da caixa para o rodar (com Shift, de 15° em 15°) e, em imagens, autocolantes, vídeos e formas, arraste um canto para mudar o tamanho. Os textos só se movem e rodam.
- **Keyframes**: um keyframe guarda um valor num instante específico. Quando há keyframes, o programa muda o valor gradualmente entre eles. Use **Keyframe anterior** e **Próximo keyframe** para navegar entre eles, e **Interpolação** para escolher a curva: Suave (entrada e saída), Linear, A acelerar, A desacelerar ou Manter (salto).
- **3D (perspetiva)**: rotação X, rotação Y e profundidade, para dar sensação de profundidade ao clipe. O botão **Virar cartão 3D** faz o clipe girar como um cartão. Não é um modelo 3D completo.
- **Animações predefinidas**: efeitos de movimento prontos para aplicar, como entrar pela esquerda, aparecer com zoom, Ken Burns (zoom lento), pulsar, girar, balançar, saltitar e surgir e desaparecer.
- **Recorte**: corta as bordas do vídeo pela esquerda, pelo topo, pela direita e pela base. Os controlos só escondem as bordas; o tamanho do projeto continua o mesmo. Para o vídeo realmente ficar com o tamanho recortado, clique em **Aplicar recorte ao vídeo**: o projeto passa a ter o tamanho da área recortada, em píxeis do vídeo original (uma gravação 1920×1080 sem 25% da esquerda fica com 1440×1080), a área recortada preenche o fotograma e a exportação sai com essas dimensões. Textos e outros clipes acompanham. O clipe não pode estar rodado nem ter keyframes de posição ou escala. Ctrl+Z desfaz.
- **Mistura**: modo de mistura com outras camadas, como Multiplicar, Ecrã, Sobrepor, Luz suave, Adicionar, Escurecer, Clarear e Diferença.
- **Fades**: **Entrada gradual** e **Saída gradual**, de 0 a 10 segundos, para o clipe surgir e desaparecer suavemente.
- **Velocidade**: velocidades predefinidas ou outra velocidade. Abaixo de 1×, a opção **Câmara lenta suavizada** mistura fotogramas vizinhos para reduzir os saltos. **Reproduzir ao contrário** mostra o clipe do fim para o começo, com o áudio vinculado também invertido (também no menu de contexto do clipe; o clipe ganha o símbolo ◀ na linha temporal). Não vale para fotogramas congelados. Em vídeos longos, use proxies para a reprodução ao contrário ficar fluida.
  - **Câmara lenta por interpolação (fluxo ótico)**: abaixo de 1×, cria os fotogramas intermédios acompanhando o movimento, o que fica mais fluido que a simples mistura. Não precisa de modelo, mas deixa a reprodução e a exportação mais lentas.
  - **Curva**: curva de velocidade (speed ramping). Escolha **Montagem**, **Herói**, **Bala**, **Salto**, **Acelerar** ou **Desacelerar** para o clipe acelerar e desacelerar dentro dele, sem mudar a duração nem o trecho usado do vídeo. **Constante (sem curva)** volta ao normal. Para uma câmara lenta que acelera e desacelera suavemente (Time Warp), escolha **Lenta no meio**, **Acelera no fim** ou **Pulso**, ou marque **Time Warp: suavizar a curva** em qualquer curva; o gráfico abaixo é um editor da curva: o eixo horizontal é o tempo do clipe e o vertical a velocidade (de 0,1× a 10×, com a linha tracejada em 1×). Arraste um ponto para mudar o instante e a velocidade dele; clique duas vezes num local vazio para criar um ponto e clique duas vezes num ponto (ou selecione-o e use Delete) para o remover, ficando sempre pelo menos dois pontos. Com o teclado, Tab passa de um ponto ao outro e as setas movem o ponto selecionado (com Shift, em passos maiores). O texto abaixo do gráfico mostra o ponto selecionado em números, e um arrastamento inteiro vale um único Anular. A duração do clipe na linha temporal não muda. Com curva, o áudio do clipe acompanha a velocidade (fica mais agudo quando acelera e mais grave quando desacelera; a opção de preservar o tom não vale com curva). Ao dividir ou aparar o clipe, cada parte continua com o pedaço certo da curva, sem mudar o que aparece em cada instante; **Juntar os cortes** volta a juntar partes da mesma curva.
  - **Desfocagem de movimento**: rastro de movimento quando a posição, a escala ou a rotação estão animadas por keyframes. Em 100%, o rastro cobre o intervalo de um fotograma inteiro.
- **Congelar fotograma**, **Repetir trecho**, **Preencher fotograma**, **Girar 90°** e **Espelhar** na horizontal e na vertical.
- **Transição de entrada**: aplica uma transição entre este clipe e o clipe que vem antes dele na mesma faixa. Para usar, os dois clipes precisam de estar encostados. O utilizador escolhe a transição e a **Duração da transição**. Se não houver um clipe encostado antes (uma imagem, autocolante ou texto isolado), a transição é de entrada: começa no início do clipe e revela-o sobre as faixas de baixo.

- **Seguimento de câmara**: escolha **Cabeça** ou **Corpo**, e uma câmara virtual acompanha essa parte da pessoa. Ajuste:
  - **Corte automático (zoom)**: aproxima a imagem do alvo.
  - **Seguir o movimento**: quanto a câmara segue o alvo (em 0%, ela fica no centro).
  - **Agitar**: tremor de câmara em torno do alvo.
  - **Fundo desfocado**: desfoca tudo o que não é a pessoa.

  O seguimento usa o mesmo modelo de recorte de pessoa do separador **IA Local** (instale-o em **Modelos de IA**, se ainda não tiver). Sem o modelo ou sem pessoa no fotograma, a câmara fica no centro e o fundo não é desfocado. O efeito também aparece na lista de efeitos aplicados do separador **Efeitos**.
- **Retocar**: retoque do rosto da pessoa, fotograma a fotograma. Clique em **Beleza**, **Maquilhagem** ou **Desfocar rostos** para adicionar o efeito ao clipe; os ajustes aparecem logo abaixo.
  - **Desfocar rostos**: encontra o rosto em cada fotograma e esconde-o com **Desfocagem**, **Pixelizar** ou **Faixa preta**. Ajuste a **Intensidade** e o **Tamanho da área**. Funciona com um rosto por fotograma.
  - **Beleza**: **Pele · suavizar** e **Pele · clarear**, **Linhas de expressão** e **Papos debaixo dos olhos** (suavizam essas áreas), e ajustes de forma: **Rosto · afinar**, **Olhos · aumentar**, **Nariz · afinar**, **Boca · tamanho** e **Sobrancelhas · erguer** (valores negativos fazem o contrário).
  - **Maquilhagem**: escolha um **Look** pronto (Natural, Glamour, Noite ou Rosado) ou **Nenhum**, e ajuste cada item: **Pestanas**, **Sombra de olhos**, **Eyeliner**, **Sobrancelhas**, **Batom**, **Blush**, **Contorno**, **Realces**, **Cor dos olhos** e **Sardas**. Sombra, sobrancelhas, batom, blush e íris têm cor própria. Um item com valor acima de 0% usa o seu valor e a sua cor; com 0%, vale o que o look define.
  - **Acessórios no rosto**: escolha um acessório na galeria e ajuste **Escala**, **Deslocar na horizontal**, **Deslocar na vertical**, **Rodar** e **Opacidade**. Com **Seguir a inclinação da cabeça** ligado, o acessório roda junto com o rosto. O efeito é 2D (posição, tamanho e rotação no plano) e usa o maior rosto do fotograma; sem rosto, nada aparece.

  O retoque usa o modelo **Face Mesh V2**, que localiza 478 pontos do rosto. Instale-o em **Ferramentas › Modelos de IA › Transferir modelos…** (cerca de 5 MB). Se o modelo de recorte de pessoa estiver instalado, ele ajuda a encontrar a cabeça no fotograma. Sem o modelo Face Mesh ou sem rosto visível, o fotograma fica como está. O retoque funciona melhor com o rosto de frente e ocupando uma boa parte da imagem.

As transições disponíveis são: Corte seco, Dissolver, Escurecer e clarear (fade), Zoom, Deslizar (para a esquerda, a direita, cima e baixo), Empurrar (para a esquerda e para a direita), Cortina (para a esquerda, a direita, cima e baixo), Círculo, Losango, Relógio e Persianas.

### Efeitos

![Efeitos de vídeo por categoria na biblioteca e o separador Efeitos das propriedades.](imagens/pt-PT/efeitos.jpg)

O separador **Efeitos** tem duas partes. Em cima, uma grelha com uma miniatura de cada efeito, que mostra o resultado numa imagem de vídeo real: clique numa delas para adicionar o efeito ao clipe. Em baixo, a lista **Efeitos aplicados**, na ordem em que os efeitos são processados. Cada efeito da lista tem controlos deslizantes para os ajustes, e os botões **Mover para cima**, **Mover para baixo** e **Remover efeito**. A seta à esquerda do nome mostra ou oculta os ajustes. Dê um duplo clique num controlo deslizante para voltar ao valor padrão. Nos ajustes de cor, uma faixa colorida sob o controlo mostra o efeito do valor (por exemplo, azul a laranja na temperatura).

Efeitos visuais disponíveis:

- **Desfocagem**, **Nitidez**, **Vinheta**, **Preto e branco**, **Sépia**, **Negativo**, **Pixelizar**, **Granulado**, **Posterizar** e **Brilho suave**.
- **Chroma key**: remove um fundo verde, azul ou de outra cor escolhida. Tem tolerância, suavidade da transição, suavização das bordas, remoção do reflexo da cor e a opção de deixar o fundo transparente ou com cor sólida.
- **Refinar margens**: contrai ou expande a borda da transparência, suaviza e limpa a cor das bordas. Use depois do chroma key ou de uma máscara.
- **Reenquadrar 360°**: transforma um vídeo 360° (equirretangular, com largura igual ao dobro da altura) numa vista comum. Ajuste a **Direção**, a **Inclinação**, o **Rotação** e o **Campo de visão** e escolha a **Proporção da vista** (16:9, 9:16, 1:1, 4:3 ou 4:5). Crie keyframes nesses valores para a câmara virtual se mover pelo vídeo.
- **Correção de lente**: corrige a curvatura das linhas retas causada por lentes grande-angulares e câmaras de ação (valores negativos) ou por teleobjetivas (positivos). **Zoom para esconder as bordas** amplia a imagem para tirar os cantos vazios.
- **Redução de ruído de vídeo**: suaviza o granulado de gravações com pouca luz. **Preservar detalhes** mantém mais textura.
- **Famílias de efeitos prontos:** nas galerias da biblioteca, os novos efeitos ficam em oito famílias: **Cor e imagem**, **Cinematográficos**, **Iluminação**, **Distorção e glitch**, **Partículas e ambiente**, **Movimento e câmara**, **Composição** e **Transformação visual**. Cada família tem predefinições; ao aplicar uma, os ajustes aparecem na lista **Efeitos aplicados** e podem ser alterados.
- **Cor e imagem:** **Duotone** (duas cores, uma nas sombras e outra nos realces), **Isolar cor** (só uma cor fica colorida), **Tilt-shift** (uma faixa nítida e o resto desfocado, como numa miniatura) e **Foco suave**.
- **Efeitos com estilos** (cada um tem um seletor de estilo e ajustes): **Cinema** (grão de película, queima de película, anamórfico, bokeh, aberração cromática), **Iluminação** (raios, varrimento de luz, flash, pulso), **Sinal digital** (ruído, interferência, ecrã de tubo, corrupção de dados), **Ambiente** (pó, névoa, fumo, faíscas, brasas, glitter, folhas), **Câmara** (desfocagem de movimento e de zoom, dolly zoom, câmara à mão, rastos, linhas de velocidade), **Composição** (cantos arredondados, reflexo na água, moldura dupla) e **Estilo artístico** (desenho animado, esboço, banda desenhada, contorno néon, silhueta, câmara térmica, holograma, raios-X, aguarela, pintura a óleo).
- Os efeitos com sorteio (grão, faíscas, ruído e outros) têm o ajuste **Semente (muda o sorteio)**: com a mesma semente o resultado é igual no monitor e na exportação, e outra semente muda o sorteio. Estes efeitos animam-se sozinhos conforme o tempo do clipe.
- **Visualizador de áudio**: barras (normais ou espelhadas) ou uma onda que dançam com o som de uma música. Ao adicionar, escolha a música da biblioteca; ela precisa de estar na linha temporal. Ajuste o número de barras, a altura, a cor e a opacidade. Use num clipe de vídeo ou imagem (por exemplo, um fundo).

Nos separadores **Efeitos** e **Cor**, a opção **Comparar antes/depois no monitor** mostra, à esquerda de uma linha no monitor, o vídeo sem efeitos e sem correção de cor, para o utilizador comparar. Arraste a pega da linha para a direita ou para a esquerda para mudar a divisão.

**Animar um ajuste de efeito:** ao lado de cada controlo deslizante de efeito visual há um botão ◇ (keyframe). Posicione o cursor no instante pretendido e clique nele: o ajuste passa a ser animado e o botão passa a ◆ onde há keyframe. A partir daí, mover o controlo noutro instante cria ou atualiza o keyframe aí, e o programa altera o valor gradualmente entre eles (antes do primeiro e depois do último keyframe vale o valor do keyframe mais próximo). Com o ajuste animado aparecem também os botões ◀ e ▶ (ir para o keyframe anterior ou seguinte) e ✕ (remover toda a animação do ajuste, mantendo o valor do instante atual). Clicar no ◆ remove o keyframe do instante. Os keyframes aparecem como losangos na base do clipe na linha temporal e acompanham o clipe quando o move. Ao dividir o clipe, cada parte fica com a animação correta; ao aparar o início, a animação acompanha o conteúdo; alterar a velocidade não altera os tempos dos keyframes. Só os controlos deslizantes de efeitos visuais podem ser animados (não seletores de estilo, cores, curvas nem efeitos de áudio). Um ficheiro guardado com animação de efeitos e aberto numa versão anterior do programa perde apenas essa animação.

Os cartões das opções já aplicadas ao clipe ficam com a borda em destaque. Um duplo clique num cartão aplicado desaplica a opção: remove o efeito ou, numa predefinição de cor, os ajustes que ela criou (desde que o utilizador não os tenha alterado).

### Cor

![Painel Cor com os ajustes do clipe selecionado.](imagens/pt-PT/cor.jpg)

O separador **Cor** começa pelas **Predefinições**: Preto e branco, Noir, Cinema, Vívido, Quente, Frio, Desbotado, Retrô e Claro e arejado. Clique numa miniatura, que mostra o estilo aplicado a uma imagem de vídeo real, para aplicar o estilo ao clipe. A predefinição entra na lista de correções aplicadas como ajustes comuns, que o utilizador pode alterar ou remover; **Anular** (Ctrl+Z) volta tudo de uma vez.

Abaixo, em **Ferramentas de cor** (e na secção **Cor** da biblioteca), ficam as ferramentas de correção de cor:

- **Ajustes de cor**: exposição, brilho, contraste, saturação, temperatura, tonalidade (verde ou magenta), matiz, sombras e realces.
- **Equilíbrio de brancos**: indique a cor que deveria ser cinzento neutro, e o programa corrige a dominante.
- **Curvas**: curvas de tons do vídeo inteiro e por canal (vermelho, verde e azul).
- **Rodas de cor**: ajuste separado das sombras, dos tons médios e dos realces.
- **LUT 3D (.cube)**: aplica uma tabela de cores no formato .cube, muito usada para dar um estilo ao vídeo. Escolha a intensidade com o controlo deslizante.
- **HSL**: ajusta matiz, saturação e luminância de cada faixa de cor (vermelho, laranja, amarelo, verde, ciano, azul, roxo e magenta) sem mexer nas outras, por exemplo só o azul do céu. Cinzentos, preto e branco não mudam.
- **HDR**: aspeto HDR, que recupera sombras e realces e reforça os detalhes. Tem intensidade, sombras, realces, detalhes e vivacidade.
- **Visão noturna**: melhora vídeos feitos à noite. Em **Escura**, clareia as sombras e recupera detalhes sem estourar as luzes; em **Iluminada**, reduz o ruído e controla letreiros e candeeiros muito claros. Tem tipo de cena, intensidade, reduzir ruído e proteger realces.
- **Corrigir cor automaticamente** e **Paletas de cor**: no separador **IA Local**, na secção **Cor**, o botão **Corrigir cor automaticamente** analisa algumas imagens do clipe e acrescenta um efeito **Ajustes de cor** com exposição, contraste, dominante de cor e saturação já acertados (sem modelo de IA, só neste computador); se a cor já estiver equilibrada, nada é alterado. Abaixo, as **Paletas de cor** (Preto e branco, Cinema, Quente, Frio e outras) aplicam um estilo com um clique. Os valores continuam editáveis no separador **Cor**, e **Anular** (Ctrl+Z) volta tudo.
- **Combinar cor**: iguala a cor e o contraste de um clipe aos de outro. Selecione o clipe e use **Combinar cor com o clipe anterior** no separador **IA Local**: o programa compara três fotogramas de cada clipe e cria o efeito, com ganho e deslocamento por canal. Ajuste a **Intensidade** para um meio-termo.


![Separador IA Local, secção Cor: Corrigir a cor automaticamente, paletas de cor com um clique e Combinar cor com o clipe anterior.](imagens/pt-PT/ia-local-cor.jpg)

### Máscaras, seguimento e estabilização

![Separador Composição, com máscaras, seguimento de movimento e estabilização.](imagens/pt-PT/mascaras.jpg)

Esses recursos ficam no separador **Composição**. Eles funcionam para vídeos, imagens, textos e elementos gráficos.

- **Máscaras**: crie uma forma com **+ Retângulo**, **+ Elipse** ou **+ Livre** (pontos, com Ctrl+clique no monitor). A máscara recorta o que aparece do clipe. O utilizador pode somar, subtrair ou fazer a interseção de máscaras, inverter a máscara e suavizar o contorno.
- **Pincel inteligente**: em **+ Pincel inteligente**, passe o pincel sobre qualquer objeto no monitor (uma pessoa, um chapéu, um carro) e a IA desenha a máscara dele na hora. Clique ou arraste para incluir; **Alt+clique** ou botão direito exclui o que ficou de fora. **Enter** (ou **Aceitar**, na barra sobre o monitor) cria a máscara, **Esc** cancela e **Backspace** anula o último ponto. A máscara criada é uma máscara livre comum: ajuste os pontos, a suavização, a inversão e a forma-chave como nas outras. A imagem usada é a do cursor, e mover o cursor cancela o pincel. Se o modelo de seleção inteligente (SAM 2, cerca de 190 MB) ainda não estiver instalado, a própria secção mostra o botão **Instalar o modelo de seleção inteligente**. Tudo corre neste computador.
- **Acompanhar o objeto no vídeo**: com uma máscara livre selecionada, em **Acompanhar o objeto no vídeo** escolha o **Sentido** (do cursor até ao fim, até ao início, ou clipe inteiro) e o **Modo** (Rápido, Equilibrado ou Preciso) e clique em **Acompanhar objeto**. A máscara segue o objeto e ganha formas-chave. Para corrigir, ajuste a forma numa imagem e acompanhe de novo dali. Com placa gráfica demora cerca de 0,2 s por imagem processada; no processador, cerca de 2 s. O acompanhamento mostra o tempo estimado antes de começar e para sozinho num corte de cena (dali em diante a máscara não é alterada). Se o objeto desaparece num corte de cena, o acompanhamento para aí; **Continuar no plano seguinte** leva o cursor à primeira imagem do plano seguinte e liga o pincel inteligente, já com um ponto onde o objeto estava, para marcar de novo o objeto e acompanhar dali. O tempo estimado ajusta-se ao tempo medido no último acompanhamento, sem contar o carregamento do modelo.
- **Usar o objeto**: com uma máscara selecionada, os botões **Cor só no objeto**, **Desfocar o fundo**, **Fundo a preto e branco** e **Isolar o objeto** combinam a máscara (opções Inverter e Máscara de cor) com um efeito numa só edição, e a máscara acompanhada continua a valer ao longo do vídeo. Os efeitos do clipe passam a valer só dentro (ou só fora) da máscara. Mais três botões: **Corrigir a cor do objeto** analisa só os píxeis do objeto (seguindo a máscara animada) e aplica nele a correção de cor, com um clique; **Objeto em camada própria** copia o objeto para uma pista nova acima do clipe, para o mover, rodar, ampliar ou aplicar efeitos sem mexer no fundo; e **Remover o objeto** preenche a área da máscara, em todas as imagens do clipe, com o fundo que provavelmente existe atrás dela (modelo MI-GAN, instalado pelo botão que aparece ali mesmo; corre na placa gráfica, cerca de 0,04 s por imagem (no processador, cerca de 0,5 s), e o tempo estimado aparece antes de começar; se o seguimento da máscara termina antes do fim do clipe, o programa avisa. O modelo LaMa, mais lento e só no processador, continua aceite se já estiver instalado). O vídeo novo substitui o do clipe, sem a máscara, e **Anular** volta ao original.
- **Máscara de cor (só efeitos)**: marcada, a máscara não recorta o clipe; ela limita a correção de cor e os efeitos à área dela (por exemplo, clarear só o rosto ou desfocar só uma placa). A borda suavizada da máscara faz a transição.
- **Forma-chave**: com o botão **◇ Forma-chave**, a máscara muda de forma ao longo do tempo.
- **Seguimento de movimento**: marque um objeto no monitor, clique em **Seguir** e o programa acompanha esse objeto. Outro clipe pode então **Seguir** o movimento, com a opção **Seguir**. Use **Soltar** para desligar.
- **Ancorar ao rosto**: com um texto, imagem, forma ou figurinha selecionado (numa faixa acima de um vídeo com uma pessoa), escolha o vídeo, o **ponto do rosto** (centro dos olhos, olho esquerdo ou direito, nariz, boca, testa, queixo ou bochechas; esquerdo e direito são como vê no ecrã) e clique em **Ancorar**. O programa mede o rosto uma vez, no seu computador, e o elemento passa a acompanhar o ponto. Ajuste o **Deslocamento X** e **Y**, a **Suavização** e marque **Acompanhar a escala do rosto** e **Acompanhar a inclinação da cabeça** se quiser. A linha de estado mostra **Rosto encontrado** ou **Sem rosto neste fotograma**: sem rosto, o elemento fica 0,5 s na última posição e depois desaparece, e reaparece quando o rosto volta. Só o rosto principal do fotograma é seguido. **Refazer análise** mede de novo, **Soltar** desliga e **Limpar análise** também apaga a medição do vídeo. Isto usa o modelo de pontos do rosto (o mesmo de **Vídeo › Retocar**); sem ele, o botão **Instalar o modelo de pontos do rosto** aparece no próprio separador. Nada é enviado para a nuvem.
- **Estabilização**: **Analisar e estabilizar** mede o movimento da câmara e compensa os tremores. Ajuste a **Suavidade** e a **Ampliação** da imagem. Use **Remover estabilização** para desfazer.


![Pincel inteligente no monitor: o contorno do objeto aparece logo, com a barra Desfazer ponto, Aceitar e Cancelar fora do vídeo.](imagens/pt-PT/mascaras-pincel.jpg)

![Separador Composição: Usar o objeto (Cor só no objeto, Desfocar o fundo, Fundo a preto e branco, Isolar o objeto) e Acompanhar o objeto no vídeo, com sentido, modo e tempo estimado.](imagens/pt-PT/mascaras-acompanhar.jpg)

![Separador Composição, secção Máscaras: **+ Pincel inteligente**, **+ Retângulo**, **+ Elipse** e **+ Livre**, a máscara na lista e os botões para a editar, criar uma forma-chave e a remover.](imagens/pt-PT/mascaras-formas.jpg)

![Separador Composição: combinação, seguir, inverter, máscara de cor (só efeitos), contorno suave, suavizar borda, contrair/expandir e opacidade.](imagens/pt-PT/mascaras-ajustes.jpg)

![Separador Composição: Rastreio de movimento, Seguir movimento e Estabilização.](imagens/pt-PT/rastreamento.jpg)

### Elementos gráficos e formas

![Secção Elementos gráficos da biblioteca, com formas e autocolantes.](imagens/pt-PT/graficos.jpg)

Na secção **Elementos Gráficos** da biblioteca, clique duas vezes numa forma para inseri-la no cursor. As formas disponíveis são: Retângulo, Retângulo arredondado, Círculo, Linha, Seta, Estrela, Hexágono, Balão de fala e Coração. O utilizador pode ajustar o preenchimento e a cor do contorno no separador **Composição**.

Também é possível importar um gráfico vetorial pelo botão **Importar SVG…**.

Em **Autocolantes** há 14 desenhos próprios do programa (estrela, coração, chama, raio, coroa pequena, óculos de coração, lábios, balões de fala e de pensamento, seta, ponto de exclamação, brilho, nuvem e lágrima). Clique num autocolante para o inserir no cursor durante 4 segundos (entra também na biblioteca, na categoria Autocolantes) e use **Ancorar ao rosto ou seguimento…** para abrir o separador **Composição** com ele selecionado e prendê-lo a um ponto do rosto ou a um seguimento.

Em **Autocolantes** aparecem os autocolantes dos pacotes instalados. O programa já vem com o pacote **Básico**, com 96 autocolantes: de uso comum (setas, círculo de destaque, certo e errado, balões de fala, coração, estrela, emojis, botões Inscreva-se e Curtir, selos como Novo e Oferta, entre outros), formas geométricas (círculo, quadrado, retângulo, triângulo, losango, pentágono e hexágono), pinos de mapa com o topo quadrado, redondo, hexagonal, em losango, estrela, coração ou triângulo, e pinos de pontos de interesse da cidade (aeroporto, estações de autocarro, comboio e metro, hospital, polícia, bombeiros, escola, museu, parque, restaurante, hotel, entre outros). Ele não pode ser removido, mas pode ser exportado. Clique num deles para o inserir no cursor por 3 segundos, com 40% do tamanho (ajuste no separador Vídeo), numa faixa de imagem livre (ou numa faixa nova chamada Autocolantes). A imagem entra também na biblioteca, na categoria Autocolantes.

### Textos e legendas

![Secção Textos da biblioteca e o separador Texto do título selecionado.](imagens/pt-PT/textos.jpg)

### Inserir textos

Na secção **Textos** da biblioteca, clique duas vezes num modelo para inseri-lo no cursor:

- **Texto simples**: texto em negrito com sombra suave.
- **Título**: título grande no centro, com entrada em zoom.
- **Tarja (lower third)**: nome e cargo no canto inferior esquerdo, com caixa e barra de destaque.
- **Créditos em rolagem**: lista de créditos que sobe pelo ecrã durante o clipe.
- **Legenda**: legenda na faixa de legendas, com caixa escura na base do fotograma.

Selecione o texto na linha temporal para editar. O separador **Texto** das propriedades tem:

- **Conteúdo**: o texto. Prima Enter para quebrar a linha.
- **Tipo de letra**: fontes do Windows ou fontes adicionadas ao programa com **+ Tipo de letra** (ficheiros .ttf ou .otf).
- **Negrito**, **Itálico** e **Sublinhado**.
- **Cores** do texto, do contorno, da caixa de fundo e da sombra. Use o formato #RRGGBB ou #AARRGGBB para definir a cor.
- **Alinhamento** e **Ponto de apoio**.
- **Animação de entrada** e **Animação de saída**: por exemplo, desvanecer, deslizar ou zoom.

A posição, a escala, a rotação e a opacidade do texto ficam no separador **Vídeo**.

Para reaproveitar um texto pronto (estilo, animações e duração), selecione-o e use **Guardar texto selecionado como título…** na secção Textos (ou no menu de contexto do clipe). Ele aparece em **Títulos guardados**; escolha-o e clique em **Inserir título guardado** para colocá-lo no cursor. Títulos de pacotes instalados aparecem na mesma lista.

### Legendas

Legendas são textos com horário, organizados na faixa de legenda. Para trabalhar com elas:

- **Ferramentas › Importar legendas (SRT/VTT)…**: traz um ficheiro de legendas pronto.
- **Ferramentas › Exportar legendas (SRT/VTT)…**: guarda as legendas do projeto como ficheiro SRT ou VTT.
- **Ferramentas › Editor de legendas**: abre uma janela para ver e editar todas as legendas. É possível adicionar, remover e editar o texto e os horários, ir para uma legenda específica e deslocar todas de uma vez, em segundos.
- **Gerar legendas**: cria legendas automaticamente a partir da fala. Veja a secção Inteligência artificial.

Ao exportar o vídeo, é possível escolher entre guardar um ficheiro de legendas ao lado do vídeo ou desenhar as legendas no próprio vídeo (legendas gravadas na imagem).

## Áudio

### Mixer de áudio

Abra o mixer em **Ferramentas › Mesa de mistura de áudio** ou pelo botão da barra de ferramentas. Ele mostra uma coluna para cada faixa de áudio, com:

- **Volume** (fader) e **panorâmica** (esquerda e direita). Clique duas vezes no fader ou na panorâmica para voltar ao padrão.
- **M** (mudo): silencia a faixa.
- **S** (solo): deixa só as faixas com solo a tocar.
- Medidores de nível, que se movem durante a reprodução.

### Separador Áudio do clipe

![Separador Áudio do clipe, com a forma de onda, o volume e a normalização.](imagens/pt-PT/aba-audio.jpg)

Selecione um clipe de áudio, ou um vídeo com som, e use o separador **Áudio**:

- **Forma de onda**: no topo do separador aparece o áudio do clipe, com o cursor da linha temporal a vermelho. Clique ou arraste sobre ela para ir a outro momento do áudio; o cursor da linha temporal e o monitor acompanham.
- **Volume**: 100% é o volume original. Com o botão ◇, o utilizador cria um keyframe de volume. Assim é possível baixar a música durante uma fala, por exemplo.
- **Entrada gradual** e **Saída gradual**: fades de 0 a 10 segundos, para o som começar e terminar suavemente.
- **Normalizar loudness**: ajusta o volume para um alvo de loudness (padrão EBU R128), sem passar de um pico seguro. Escolha o **Alvo de loudness** antes de aplicar.
- **Remover silêncios**: corta os trechos silenciosos do clipe. Ajuste o **Limiar**, abaixo do qual o som é considerado silêncio, e a **Duração mínima** do silêncio.
- **Batidas**: com a música selecionada, **Marcar batidas** cria um marcador em cada batida e **Cortar vídeos nas batidas** divide os clipes de vídeo e imagem que tocam junto com ela em cada batida (para montagens no ritmo). Ajuste a **Sensibilidade**: mais alta encontra mais batidas.
- **Atenuar sob a fala**: com a música selecionada, clique em **Atenuar sob a fala** e o programa baixa o volume dela nos trechos em que há fala nas outras faixas (narração, entrevista). Escolha a **Redução** (padrão −12 dB) e a **Transição** (duração da descida e da subida). O resultado são keyframes de volume, que o utilizador pode ajustar; **Remover atenuação** apaga essa animação. Com o modelo de deteção de fala instalado, a deteção é mais precisa; sem ele, o programa usa o nível do som.
- **Sincronizar pelo áudio**: se o utilizador gravou o mesmo momento com duas câmaras ou com um gravador de som, selecione os dois clipes e clique em **Sincronizar**. O programa alinha os dois sons. O clipe da faixa mais acima fica parado, e o outro é movido.
- **Manter o tom na velocidade**: quando o clipe é acelerado ou desacelerado, a voz continua com tom natural.

### Efeitos de áudio

![Efeitos de áudio no separador Áudio, abaixo da atenuação e da sincronização.](imagens/pt-PT/efeitos-audio.jpg)

No mesmo separador, em **Adicionar efeito de áudio**, estão os efeitos:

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

![Separador IA Local das propriedades, com Fundo e pessoas, Cenas e Cor.](imagens/pt-PT/ia.jpg)

Os recursos de inteligência artificial descritos nesta secção são executados apenas no seu computador. Nenhum vídeo, áudio, imagem ou texto é enviado para a internet. A IA na nuvem é um recurso à parte, opcional e desligado por predefinição: veja **Central de IA (IA na nuvem)**, o tópico seguinte.

Os recursos ficam no separador **IA Local** das propriedades, quando o utilizador seleciona um clipe na linha temporal. Os modelos locais são geridos em **Ferramentas › Modelos de IAs Locais**. O separador **IA Remota** (painel Propriedades, à direita) é das IAs remotas: escolha um modelo dos fornecedores ativados, use o clipe selecionado na linha temporal e os multimédia do separador Biblioteca como entradas, e envie; o pedido pede o seu consentimento.

### Modelos necessários

Cada recurso usa um modelo de IA. O modelo do **Remover fundo** já vem com o programa. Os restantes precisam de ser instalados, uma única vez, pela ferramenta **Transferir modelos de IA**. Quando o modelo de um recurso não está instalado, o botão fica desativado e aparece a mensagem "Indisponível — instale o modelo em Ferramentas › Modelos de IA.".

![Janela Transferir modelos de IA com os modelos opcionais.](imagens/pt-PT/modelos-ia.jpg)

| Recurso | Modelo | Precisa de instalar | Processa em |
|---|---|---|---|
| Remover fundo | MODNet | Não, já vem com o programa | CPU ou GPU |
| Calcular máscaras em segundo plano | MODNet | Não, já vem com o programa | CPU ou GPU |
| Rastrear pessoa | MODNet | Não, já vem com o programa | CPU ou GPU |
| Gerar legendas | Whisper large-v3 turbo | Sim, cerca de 550 MB | Apenas CPU |
| Isolar voz | GTCRN | Sim, cerca de 0,5 MB | Apenas CPU |
| Reduzir ruído com IA | GTCRN | Sim, cerca de 0,5 MB | Apenas CPU |
| Remover trechos sem fala | Silero VAD 5 | Sim, cerca de 2,3 MB | Apenas CPU |
| Detetar cenas | TransNetV2 | Sim, cerca de 31 MB | CPU ou GPU |
| Melhorar imagem | Swin2SR leve 2× | Sim, cerca de 8 MB | CPU ou GPU |
| Ampliar vídeo 4× (rápido) | Real-ESRGAN geral | Sim, cerca de 2 MB | CPU ou GPU |
| Ampliar vídeo 4× (completo) | Real-ESRGAN RRDBNet | Sim, cerca de 64 MB | CPU ou GPU (placa dedicada) |
| Ampliar vídeo 4× (anime) | APISR | Sim, cerca de 6 MB | CPU ou GPU |
| Retocar (beleza e maquilhagem) e desfocar rostos | Face Mesh V2 | Sim, cerca de 5 MB | Apenas CPU |
| Pincel inteligente e acompanhar objeto | SAM 2.1 Tiny | Sim, cerca de 181 MB | CPU ou GPU |
| Remover objeto | MI-GAN (LaMa) | Sim, cerca de 27 MB (LaMa: 198 MB) | CPU ou GPU |
| Assistente virtual (respostas em linguagem natural) | Phi-4-mini-instruct | Sim, cerca de 3,2 GB | CPU ou GPU |

A deteção de cenas funciona mesmo sem o modelo TransNetV2, comparando as imagens do vídeo. Nesse caso, a precisão é menor.

O reconhecimento de fala (legendas) usa o Silero VAD para encontrar os trechos com fala. Ao instalar o Whisper, o Silero VAD é instalado junto, automaticamente.

> Os modelos da tabela ocupam espaço no disco e também memória ao serem usados. O Whisper, por exemplo, precisa de cerca de 1,5 GB de memória livre.

### Remover fundo

![Separador Inteligência artificial, com Remover fundo no topo.](imagens/pt-PT/remover-fundo.jpg)

Separa a pessoa do fundo e deixa o fundo transparente, ou substitui-o por outra coisa. Use no separador **IA Local**, com **Remover fundo com IA**. A imagem acima do botão mostra o resultado: a pessoa recortada, sobre o xadrez que indica a transparência.

- **Novo fundo**: escolha **Transparente**, **Cor sólida**, **Desfocagem** ou **Imagem ou vídeo da biblioteca**. Neste último caso, escolha o ficheiro em **Ficheiro de fundo**.
- **Manter**: deixe a pessoa (primeiro plano) ou o fundo, para remover a pessoa.
- **Ajustes**: o limiar da máscara, a contração ou expansão da borda, a suavização da borda e a suavização entre fotogramas ficam no separador **Efeitos**, em **Efeitos aplicados**. A suavização entre fotogramas reduz o tremor da borda de um fotograma para o outro.

O modelo foi treinado principalmente para retratos. Em cenas com objetos parecidos com pessoas, ele pode manter partes do fundo.

Use **Calcular máscaras em segundo plano** para processar o clipe inteiro antes. Assim a reprodução e a exportação ficam mais rápidas. O resultado fica guardado no cache.

Use **Seguir pessoa com IA** para criar um seguimento da pessoa. Depois, no separador **Composição**, o utilizador pode vincular textos ou elementos gráficos a ela.

### Gerar legendas

![Separador IA Local, secção Legendas automáticas: o idioma da fala e o botão Gerar legendas.](imagens/pt-PT/ia-local-legendas.jpg)

Cria legendas automaticamente a partir da fala do clipe.

1. Selecione o clipe e vá ao separador **IA Local**.
2. Em **Idioma da fala**, escolha Português, Inglês, Espanhol, Francês, Alemão ou o idioma automático. A lista já vem com o idioma da interface selecionado.
3. Clique em **Gerar legendas com IA**.
4. As legendas aparecem na faixa de legenda. Revise-as no **Editor de legendas**.

O reconhecimento é executado no processador, e leva cerca de 4 minutos para um vídeo de 10 minutos. Acompanhe o andamento na barra de progresso do separador.

### Isolar voz e reduzir ruído

![Separador IA Local, secção Voz: silenciar o áudio original, isolar a voz e reduzir o ruído, com a intensidade.](imagens/pt-PT/ia-local-isolar-voz.jpg)

- **Isolar voz com IA**: separa a voz do ambiente. O programa cria duas faixas novas, uma com a voz e outra com o ambiente.
- **Reduzir ruído com IA**: diminui o ruído de fundo, com a **Intensidade da redução de ruído** escolhida. Útil para gravações com chiado ou zumbido.
- **Aprimorar voz**: acrescenta à pilha do clipe de áudio redução de ruído, equalizador (corte de graves e presença) e compressor, já calibrados. Os controlos **Clareza** e **Riqueza** (0 a 100) ajustam os efeitos na hora, durante a reprodução. Nenhum ficheiro de áudio é reescrito, e os efeitos continuam editáveis no separador **Efeitos**; **Remover aprimoramento** tira todos de uma vez.
- **Cenários prontos**: **Vlog exterior** (mais redução de ruído e corte de graves, para vento e trânsito), **Entrevista em grupo** (vozes mais uniformes, sem reverberação), **Locução em ambiente interior** (voz cheia e quente, com reverberação curta) e **Voz com música de fundo**. Cada cenário só escolhe os valores de **Clareza**, **Riqueza** e **Embelezamento**; depois ajusta à vontade. Em **Voz com música de fundo**, o programa também procura a fala no clipe de voz (modelo de deteção de fala) e baixa a música que toca em simultâneo, noutra pista de áudio, nos trechos com fala, como em **Atenuar sob a fala**. Sem música ou sem o modelo, só a voz é ajustada e o programa avisa.
- **Calibragem e IA nos cenários**: com **Calibrar pelo áudio do clipe** ligado, o programa mede o som original (ruído de fundo, rumor de graves como vento e trânsito, tom da voz, variação de volume e reverberação da sala) e ajusta **Clareza**, **Riqueza** e **Embelezamento** a essas medidas, em vez de usar valores fixos; sem fala clara, usa os valores do cenário. Com **Reduzir ruído com IA antes**, o áudio passa uma vez pela redução de ruído por IA (GTCRN), numa pista nova (o original é silenciado), e os efeitos em tempo real vão para o áudio novo, sem a redução de ruído comum. Em **Voz com música de fundo**, se a música está misturada na mesma pista, o programa separa voz e ambiente com o mesmo modelo, trata a voz e baixa o ambiente nos trechos com fala. Isto exige o modelo de melhoria de voz; **Anular** (Ctrl+Z) volta cada passo.
- **Embelezar voz**: dá calor, brilho e uma reverberação curta à voz, também em tempo real, com o controlo **Embelezamento** (0 a 100) e o botão **Remover embelezamento**. A redução de ruído por IA (GTCRN) continua a ser um passo que processa o trecho e se aplica uma vez; o aprimoramento e o embelezamento são efeitos em tempo real.

Essas operações são feitas com o áudio do clipe, do jeito que ele soa na linha temporal. A marcação **Silenciar o áudio original** evita ouvir o som antigo junto com o novo.


![Separador IA Local: Voz, Aprimorar voz (cenários prontos, clareza e riqueza) e Embelezar voz.](imagens/pt-PT/ia-local-voz.jpg)

### Remover trechos sem fala

Encontra os trechos sem fala e remove-os do clipe. Use **Pausa mínima** para definir a duração mínima de pausa que será cortada, e depois clique em **Remover trechos sem fala com IA**. Este recurso precisa do modelo Silero VAD instalado; sem ele, o botão fica indisponível. Para cortar silêncios sem IA, use o separador **Áudio** (**Remover silêncios**).

### Detetar cenas

Procura as mudanças de cena do vídeo e cria um marcador em cada uma.

1. Selecione o clipe e vá ao separador **IA Local**.
2. Ajuste a **Sensibilidade** das cenas. Quanto maior, mais cenas são encontradas.
3. Marque **Dividir o clipe em cada cena**, se quiser que o clipe seja cortado em cada cena.
4. Clique em **Detetar cenas**.

### Melhorar imagem

Amplia uma foto em 2× reconstruindo os detalhes. Selecione a imagem, vá ao separador **IA Local** e clique em **Melhorar imagem com IA**. O clipe passa a usar a nova imagem. Para voltar à original, use **Anular**. Sem o modelo Swin2SR, a função usa um dos modelos de ampliação de vídeo já instalados (Real-ESRGAN ou APISR): fotos até 2 megapixéis saem 4× maiores e as maiores saem 2×.

Amplia o trecho do clipe de vídeo em 4× reconstruindo os detalhes, e gera um novo vídeo (com o áudio original) que passa a ser usado pelo clipe; para voltar ao original, use **Anular**. Selecione o clipe, vá ao separador **IA Local**, secção **Ampliar vídeo (4×)**, escolha o modelo e clique em **Ampliar vídeo**. A aplicação avalia o seu computador (placa gráfica, memória) e indica o modelo mais adequado, com uma estimativa de tempo: o **Real-ESRGAN rápido** serve para vídeos comuns e computadores sem placa dedicada; o **Real-ESRGAN completo** dá a melhor fidelidade em vídeos reais, mas exige placa gráfica dedicada; o **APISR** é para anime e desenhos animados. A opção **Limitar a 4K** reduz o resultado a 3840 × 2160 quando 4× ultrapassaria esse valor. O trabalho é feito neste computador, fotograma a fotograma, e pode ser cancelado.


![Separador IA Local: Ampliar vídeo (4×), com o modelo recomendado para o computador, o tempo estimado e o botão para instalar o modelo.](imagens/pt-PT/ia-local-ampliar.jpg)

### Cancelar um processamento

Enquanto um recurso de IA está a rodar, aparece uma barra de progresso. Clique em **Cancelar processamento de IA** para interromper.

### Assistente virtual

Esclarece dúvidas sobre o programa e sobre edição de vídeo com base neste manual, no idioma do programa e sem internet. Abra em **Ajuda › Assistente virtual** (Shift+F1): o painel aparece à direita do editor. Escreva a pergunta e prima Enter (Shift+Enter muda de linha); sem conversa, o painel sugere algumas perguntas. O assistente também abre dentro da Central de IAs, pelo botão **Assistente virtual**.

![Assistente virtual a responder a uma pergunta, com a secção do manual indicada.](imagens/pt-PT/assistente.jpg)

- Além do manual, o assistente conhece as **IAs do editor**: os fornecedores, os modelos, o que cada um faz, os preços e os parâmetros da **Central de IA**, e as **IAs locais** (o que cada modelo habilita, tamanho, licença e utilização). Pergunte, por exemplo, "qual modelo gera vídeo a partir de texto e quanto custa em cada fornecedor?", "qual IA local reduz o ruído da voz?" ou "IA local ou IA na nuvem: qual escolher?". Os valores vêm do catálogo em uso, com a data de verificação; o assistente não inventa um preço que o catálogo não traz.
- Com o modelo de linguagem **Phi-4-mini** instalado, o assistente escreve uma resposta curta usando apenas os excertos do manual que encontrou e mostra a **Fonte no manual**: clique nela para abrir o manual nessa secção. O botão de parar interrompe a resposta.
- Sem o modelo, o assistente mostra as secções do manual que tratam do assunto, com um excerto de cada uma e o botão **Abrir no manual**. O aviso no topo do painel instala o modelo (cerca de 3,2 GB, transferidos uma única vez das origens oficiais) sem sair do editor; **Agora não** esconde o aviso.
- O modelo usa a placa gráfica quando o **Dispositivo da IA** é **GPU (DirectML)** (em **Definições › Desempenho**) ou, caso contrário, o processador. A primeira pergunta demora alguns segundos mais, porque o modelo é carregado; ao fechar o painel, ele sai da memória.
- **Nova conversa** apaga a conversa. As respostas podem conter erros: confirme na secção indicada.

## Central de IA (IA na nuvem)

A **Central de IA** reúne, num só lugar, a IA que é executada no seu computador e a IA na nuvem. Abra-a em **Ferramentas › Central de IA**. A IA na nuvem é **opcional e vem desligada**: enquanto não a ligar, nada sai do seu computador, e o editor e todos os recursos de IA descritos acima funcionam normalmente, mesmo sem internet. O botão **Assistente virtual**, no canto direito da faixa de separadores da Central, abre o assistente num painel à direita, sobre o conteúdo; responde com base no manual e no catálogo de IAs.

![Visão geral da Central de IAs Remotas e na Nuvem, com o fornecedor, a despesa do mês e as ações rápidas.](imagens/pt-PT/central-visao-geral.jpg)

A Central tem nove secções, em separadores no topo: **Visão geral**, **Biblioteca**, **Fornecedores**, **Catálogo de modelos**, **Comparador**, **Simulador de custos**, **Histórico de consumo**, **Tarefas** e **Definições de IA**. O botão **Voltar ao editor** regressa à janela de edição. As subsecções seguintes explicam cada parte; para o passo a passo de um exemplo completo, veja **Exemplo: vídeo e imagem com IA remota**.

- **O que é a nuvem.** Fornecedores como OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, Magnific, HeyGen, Kie.ai e ElevenLabs oferecem modelos que geram imagem, vídeo e voz ou escrevem textos. Para os utilizar, precisa de uma conta de API **do próprio fornecedor**, com cobrança separada: as subscrições de aplicações de consumo (como ChatGPT Plus ou Claude Pro) não dão acesso às APIs.
- **Visão geral.** Mostra se a nuvem está ligada ou desligada (**Ligar ou desligar a nuvem**), quantos fornecedores estão ligados e quantos acessos estão prontos, a despesa do mês em relação ao limite e as **Ações rápidas**: **Criar vídeo**, **Criar imagem**, **Criar guião** e **Narração (TTS)**. A caixa de informação do topo fecha-se com o **✕** e não volta a aparecer. Enquanto nenhuma chave de API tiver sido introduzida, as ações rápidas, o **Comparador** e o **Simulador de custos** ficam desativados (a dica "Nenhum fornecedor ativado" explica porquê).
- **Desligar.** Desligue a chave geral para bloquear tudo, ou desative um fornecedor. Apagar o histórico local não apaga o que o fornecedor tenha guardado: consulte a política dele.

### Fornecedores, catálogo, comparador e simulador

![Secção Fornecedores, com a chave de API, o saldo e o estado de cada fornecedor.](imagens/pt-PT/central-provedores.jpg)

Em **Fornecedores**, escolha o fornecedor, cole a chave de API em **Cole a chave de API** e clique em **Guardar chave**: o programa testa a chave no fornecedor e liga a nuvem e esse fornecedor (pode desligá-los quando quiser). A chave fica guardada no cofre de credenciais do sistema (Credential Manager no Windows, Secret Service no Linux), nunca num ficheiro de configuração ou de projeto. Se o sistema não tiver cofre, a IA na nuvem fica indisponível; o resto do programa não muda. **Remover chave** apaga a chave do cofre. Cada fornecedor mostra o texto **Pronto a utilizar** com o saldo real da conta quando o fornecedor o indica (em dólares, créditos ou carateres, consoante o fornecedor) ou o valor que ainda cabe nos seus limites de custo.

Foram acrescentados três fornecedores: **Alibaba** (Model Studio, com os modelos Wan 3.0, Wan 2.7 e Wan 2.6), **BytePlus** (ModelArk, com o Seedance 2.5, 2.0 e 1.0) e **Vidu** (Vidu Q3 Pro, Q3 Turbo e Q3 Pro Fast). O **Alibaba** separa os recursos por região, e a chave de API, o modelo ativado e o endereço têm de ser da mesma região. Por isso, o cartão do Alibaba, em **Fornecedores**, tem o gestor de regiões: escolha a **Região** (Singapura, Pequim, Virgínia, Tóquio, Frankfurt ou Hong Kong), indique o **Workspace ID** e a **Chave de API** e clique em **Guardar e validar**. O programa monta sozinho o endereço certo da região (não escreve nenhum endereço), mostra os modelos disponíveis nela, valida a ligação e guarda a chave apenas no cofre do sistema, uma por região. É possível configurar mais de uma região; ao enviar um pedido, escolha em qual delas vai. Os botões **?** junto de **Região**, **Workspace ID** e **Chave de API** explicam cada identificador e onde o encontrar na consola do fornecedor. Os preços da Vidu e da BytePlus são estimativas convertidas das tabelas oficiais e aparecem como a aguardar validação até serem confirmados com uma chave real. Dica sobre o Alibaba: o **Workspace ID** é o primeiro troço do **API Host** que a consola mostra em Workspace Management (em `meu-workspace.ap-southeast-1.maas.aliyuncs.com`, é `meu-workspace`); se preferir, cole o API Host inteiro no campo. Não use o **AccessKey ID** (começa por `LTAI`), que é outra credencial. O **BytePlus** passa também a gerar **imagens** (Seedream 5.5, 5.0 Pro, 5.0 Flash, 5.0 Lite, 4.5 e 4.0) e **áudio** (Seed-Audio 1.5: texto para áudio, áudio ou imagem de referência e separação de pistas; na separação, todas as pistas entram na biblioteca do projeto). A **Vidu** passa a oferecer vídeo Q4 Preview, Q3, Q2, Q1 e 2.0 (inclusive com imagens de referência), **imagens** (Q2 e Q1) e **áudio** (Audio 1.0, texto para áudio e efeitos sonoros com tempos). Ao **Cancelar** uma tarefa que o fornecedor não consegue cancelar, a aplicação continua a acompanhá-la e transfere o resultado quando terminar (a tarefa pode ser cobrada); um segundo clique em **Cancelar** deixa de esperar. **Como usar a Vidu:** a API da Vidu é um produto à parte, cobrado por **créditos** comprados em pacotes no site da plataforma (platform.vidu.com); uma subscrição do site ou da aplicação comum da Vidu não dá créditos de API. Crie a conta, gere a **chave de API** na consola, compre créditos e cole a chave no cartão da Vidu, em **Fornecedores**. Cada geração gasta créditos da conta, e a aplicação mostra a estimativa antes de enviar. Os preços da aplicação são estimativas a aguardar validação (1 crédito equivale a US$ 0,005 na tabela oficial; os pacotes podem sair mais baratos por crédito). Sem créditos na conta, a geração não é feita.

![Catálogo de modelos, com os filtros, a lista de modelos e o formulário do modelo escolhido.](imagens/pt-PT/central-catalogo.jpg)

O **Catálogo de modelos** mostra cada modelo uma só vez, com os fornecedores que o oferecem, os preços de cada um e as capacidades de cada acesso. Use os **Filtros** (**Fornecedor**, **Tipo de conteúdo** e **O que o modelo faz**), a pesquisa **Pesquisar modelo, recurso ou descrição…**, o filtro **Mostrar** (todos, ativados ou não ativados) e **Ordenar por**; **Limpar filtros** volta ao início. Cada modelo mostra se está **Ativado** ou **Não ativado**. Um acesso que ainda não foi validado com uma chave real aparece como a aguardar validação; pode ser usado assim que o fornecedor tiver chave, mas o envio pode falhar, e o programa avisa disso antes de dar o seu consentimento. Ao escolher um modelo, o formulário ao lado mostra os campos dele (prompt, proporção, duração, ficheiros de referência…), com o botão **?** que explica cada campo e os limites que o programa verifica antes do envio. Para tirar um modelo das listas de utilização (**IA remota** no editor e **Animar esta imagem**) sem o apagar do catálogo, abra o modelo e clique em **Ocultar este modelo das listas**. Para o voltar a ver, escolha **Ocultos** no filtro **Mostrar** e clique em **Mostrar este modelo nas listas**.

![Comparador de preços, com o menor preço entre os fornecedores de um mesmo modelo.](imagens/pt-PT/central-comparador.jpg)

O **Comparador de preços** coloca lado a lado os fornecedores que oferecem o mesmo modelo e destaca o **Menor preço**. O **Simulador de custos** estima uma operação antes de a enviar: escolha o modelo, a **Quantidade** (segundos de vídeo, imagens, carateres…) e o número de **× execuções**, e veja o custo estimado, junto com a despesa do mês. Nada é enviado nestes ecrãs. Os valores são estimativas; a cobrança vem do fornecedor e pode variar.

![Simulador de custos, com a estimativa de uma geração de vídeo.](imagens/pt-PT/central-simulador.jpg)

### Enviar um pedido e o consentimento

Escolha o modelo no **Catálogo de modelos**, preencha o formulário e clique em enviar. **Consentimento em cada envio:** antes de enviar seja o que for, o programa mostra uma janela com o fornecedor e o endereço de destino, o modelo, os ficheiros e o texto que serão enviados, a finalidade, o custo estimado e o que se sabe sobre a retenção dos dados. Só **Enviar** autoriza, e a autorização vale apenas para esse envio: se o ficheiro, o modelo ou a finalidade mudarem, o programa pergunta de novo. Nunca há envio automático nem troca silenciosa da IA local pela nuvem.

![Janela de consentimento, com o fornecedor, o modelo, o texto enviado e o custo estimado.](imagens/pt-PT/central-consentimento.jpg)

- **Ficheiros de entrada.** Alguns modelos aceitam imagens, vídeos ou áudios de referência. No formulário do modelo, **Escolher ficheiro…** abre o seletor do sistema e **Da biblioteca** lista os conteúdos multimédia do projeto aberto. O programa confere a extensão, o tipo e o conteúdo (um ficheiro renomeado é recusado) e mostra, na janela de consentimento, apenas o nome, o tipo e o tamanho de cada ficheiro, nunca a pasta. Alguns fornecedores guardam o ficheiro enviado na sua conta até ele ser apagado: o programa apaga-o quando a tarefa termina e, se não houver ligação nesse momento, tenta de novo mais tarde. Enquanto lá estiver, o ficheiro ocupa o espaço da sua conta no fornecedor.
- **Orçamento.** Em **Definições de IA**, defina limites de custo por operação, por dia e por mês. O programa bloqueia o envio que ultrapassaria o limite e, por predefinição, também o envio de preço desconhecido (**Bloquear o envio quando o preço for desconhecido**). O **Histórico de consumo** mostra o que foi estimado e o que o fornecedor informou.

![Definições de IA, com a chave geral da nuvem e os limites de custo.](imagens/pt-PT/central-configuracoes.jpg)

### Tarefas, Biblioteca e Histórico de consumo

A geração de vídeo e de imagem costuma demorar minutos. Em **Tarefas** acompanha o estado de cada pedido (em execução, concluída, com falha) e, se o fornecedor o permitir, cancela. Quando o fornecedor não oferece cancelamento, o programa avisa que apenas o acompanhamento foi interrompido e que o fornecedor ainda pode concluir e cobrar. Se a ligação cair a meio do envio, a tarefa fica como incerta e **não é reenviada automaticamente**, para não pagar duas vezes: verifique o estado antes de tentar de novo. Os fornecedores guardam os resultados por pouco tempo; traga o ficheiro assim que a tarefa terminar. O separador mostra as tarefas das últimas 48 horas; as terminadas há mais tempo saem do histórico de tarefas (o consumo registado e os ficheiros da Biblioteca mantêm-se). **Atualizar** consulta os fornecedores, **Limpar concluídas** e **Limpar com falhas** removem do histórico as tarefas terminadas ou com falha (com confirmação), e **Eliminar seleção** (Delete) apaga as tarefas escolhidas.

![Tarefas na nuvem, com um vídeo e uma imagem concluídos, uma tarefa em execução e uma com falha.](imagens/pt-PT/central-tarefas.jpg)

- **Resultado.** Cada tarefa concluída mostra, abaixo do custo, o tipo e o nome do ficheiro gerado. **Inserir na linha de tarefas** transfere o ficheiro, verifica o tipo e o tamanho e coloca-o no **Visualizador de testes**, ao lado da lista: um monitor e uma linha de tarefas (a mesma linha temporal do editor) de um projeto temporário, só da página, que não mexe no projeto aberto e desaparece ao sair dela. Use-o para ver e ouvir o que a IA gerou antes de decidir. **Inserir na linha do tempo** importa o ficheiro para a biblioteca do projeto, na categoria **IA (nuvem)** (o projeto guarda a origem dele, mas não o texto do pedido), e coloca-o no cursor, numa pista livre e desbloqueada (ou numa pista nova); **Anular** desfaz. **Cancelar** e **Eliminar** ficam lado a lado, com o mesmo tamanho.
- **Biblioteca.** Quando uma tarefa é concluída, a aplicação transfere o resultado automaticamente, uma única vez, para a pasta **Library**, dentro da pasta de projetos configurada (o nome da pasta é sempre este, em qualquer idioma), numa subpasta por fornecedor, que a aplicação cria se não existirem. O ficheiro chama-se "data hora modelo tipo nome recebido do fornecedor", com a data sem barras nem dois pontos. A Biblioteca é partilhada por todos os projetos. A secção **Biblioteca** (logo a seguir à Visão geral) lista os resultados com uma miniatura à esquerda, filtros de datas, fornecedor e **Tipo** (cada opção mostra quantos resultados existem), e cada linha tem **Eliminar** (apaga o ficheiro do computador), **Inserir na linha da biblioteca** (mostra no visualizador da Biblioteca, que tem a sua própria linha, separada da secção Tarefas, sem tocar no projeto) e **Inserir na linha do tempo** (importa para o projeto aberto e coloca no fim da sequência).

![Biblioteca de resultados das IAs, com as miniaturas, os filtros e os botões de cada resultado.](imagens/pt-PT/central-biblioteca.jpg)

O **Histórico de consumo** lista cada operação com a data e a hora, o modelo, o fornecedor, o tipo e o ficheiro, e o valor com a origem (estimado ou comunicado pelo fornecedor). Escolha o período em **De** e **Até** (o mês atual vem selecionado) e o fornecedor; o **Total do período** e o consumo de cada fornecedor aparecem acima da lista.

![Histórico de consumo, com os filtros, o total do período e a lista de operações.](imagens/pt-PT/central-historico.jpg)

### IA remota no editor

O separador **IA Remota** do painel Propriedades (à direita) envia pedidos às IAs remotas sem sair da edição. Escolha um modelo entre os dos fornecedores ativados, use como entrada o clipe selecionado na linha temporal (o ficheiro inteiro) ou multimédia do separador Biblioteca, escreva o pedido e envie. O envio pede o seu consentimento e aparece também na Central (Tarefas, Histórico de consumo e Biblioteca). Quando a tarefa termina, o resultado é transferido, entra automaticamente na biblioteca do projeto e é colocado na linha temporal, e o editor avisa-o disso; **Rever no monitor** mostra o resultado no monitor, e **Inserir na linha do tempo** leva-o para o projeto. **Anular** desfaz a inserção.

**Animar esta imagem.** No topo do separador **IA Remota**, o cartão **Animar esta imagem** transforma um clipe de **imagem** da linha temporal num vídeo curto. Selecione o clipe, escolha o **Modelo de IA** (só aparecem os modelos que animam imagens e cujo fornecedor já tem chave; nos fornecedores por região, como o Alibaba, escolha também a **Região**), escreva, se quiser, como a imagem se deve mover, e ajuste a **Duração** e a **Resolução** dentro dos limites do modelo. O ecrã mostra o custo estimado (ou **Preço não confirmado**, quando o catálogo não traz o preço) e avisa para onde a imagem será enviada.

- O envio só acontece depois de confirmar no diálogo, que mostra o fornecedor, o modelo, o destino, o custo estimado, a duração e a resolução, e avisa que a imagem será enviada para a nuvem. Sem confirmação, nada sai do computador. Com a nuvem desligada ou sem chave, o botão fica desativado e o ecrã indica o motivo e leva a **Fornecedores**.
- A tarefa continua mesmo que feche a aplicação: ao reabrir, reaparece em **Animações**, onde pode **Verificar agora**, **Importar o vídeo** ou **Descartar**. Nenhuma chave nem endereço assinado é guardado no projeto.
- O vídeo gerado entra como um **multimédia novo** da biblioteca (com a origem registada) e, se a opção estiver marcada, na linha temporal logo a seguir ao clipe original. A imagem original não é alterada. **Cancelar ou deixar de esperar** cancela no fornecedor quando este o permite; quando não permite, apenas deixa de acompanhar, e o fornecedor ainda pode concluir e cobrar.
- Só é possível animar imagens aqui. Para animar o fotograma de um vídeo, exporte o fotograma como imagem e importe-o.

![Separador IA Remota das propriedades, com um modelo de vídeo escolhido e o pedido.](imagens/pt-PT/ia-remota-editor.jpg)

### Exemplo: vídeo e imagem com IA remota

Este exemplo usa dois modelos de fornecedores diferentes. Antes de começar, ligue a nuvem e guarde a chave de API de cada fornecedor, como descrito em **Fornecedores, catálogo, comparador e simulador**.

1. **Vídeo de 4 segundos com duas pessoas a andar na praia (Seedance 2.0 Mini).** No **Catálogo de modelos**, escolha o **Seedance 2.0 Mini** e um fornecedor com chave (por exemplo, o de menor preço no **Comparador**). Escreva o pedido (por exemplo, "duas pessoas a andar juntas numa praia ao entardecer, ondas suaves, plano aberto"), escolha a resolução 720p, a duração de 4 segundos e, se quiser, desligue o áudio gerado. Verifique a estimativa de custo (cerca de 0,33 US$ para 4 segundos em 720p) e clique para enviar.
2. **Imagem de um adolescente na floresta (Nano Banana 2).** Escolha o **Nano Banana 2**, escreva o pedido (por exemplo, "retrato realista de um adolescente numa floresta verde, luz suave entre as árvores") e envie.
3. Na janela de consentimento, verifique o fornecedor, o texto e o custo e clique em **Enviar**. Acompanhe em **Tarefas**: o vídeo costuma demorar um ou dois minutos, e a imagem, segundos.
4. Quando as tarefas terminarem, o resultado é transferido para a **Biblioteca**. Use **Inserir na linha de tarefas** para ver e ouvir antes de decidir e **Inserir na linha do tempo** para levar para o projeto.

![Fotograma do vídeo de exemplo gerado com o Seedance 2.0 Mini: duas pessoas a andar na praia.](imagens/pt-PT/ia-exemplo-video.jpg)

![Imagem de exemplo gerada com o Nano Banana 2: um adolescente na floresta.](imagens/pt-PT/ia-exemplo-imagem.jpg)

## Exportar o vídeo

Exportar é gerar o ficheiro final do vídeo. Clique em **Exportar** no canto superior direito da janela, ou use **Ficheiro › Exportar…** (atalho Ctrl+E).

### Modelos de exportação

Na lista à esquerda da janela de exportação, escolha um modelo. Cada modelo já traz a configuração adequada para uma plataforma:

![Janela Exportar vídeo com os modelos de exportação e os parâmetros.](imagens/pt-PT/exportacao.jpg)

- YouTube
- YouTube Shorts
- Instagram Feed
- Instagram Reels
- TikTok
- WhatsApp Status
- WhatsApp partilha
- Facebook Feed
- Facebook Reels
- Apresentações
- Computadores e portáteis
- Exportação personalizada

Ajuste os parâmetros e, se quiser, clique em **Guardar como novo…** para guardar a sua configuração. Os modelos próprios aparecem com o selo "Meu modelo" e podem ser editados, duplicados ou eliminados. Os modelos padrão não podem ser apagados, mas o utilizador pode usar **Restaurar predefinição** para voltar a configuração original de um modelo, ou **Restaurar todos**.

### Parâmetros

- **Formato do ficheiro**: MP4, MOV (QuickTime), MKV, WebM, AVI, MPEG-2 (.mpg) e GIF animado. Nem todo formato aceita todos os codecs. Se a combinação não for possível, a janela avisa.
- **Codificador**: **Automático (placa gráfica quando disponível)**, **Placa gráfica** ou **Software (mais compatível)**. O modo Software é o mais seguro para ficheiros que precisam de abrir em qualquer dispositivo.
- **Codec de vídeo**: H.264 (AVC), H.265 (HEVC), AV1, VP9, Apple ProRes, FFV1, QuickTime Animation, Motion JPEG, MPEG-2 ou GIF. Para a maioria dos casos, escolha H.264.
- **Perfil**: Padrão, High, Main ou Baseline do codec. Mantenha Padrão se não souber.
- **Controlo de taxa**: **Taxa variável (VBR)**, **Taxa constante (CBR)** ou **Qualidade constante**. Com a qualidade constante, use valores entre 18 e 23, onde números menores significam melhor qualidade.
- **Taxa de bits do vídeo (kbps)**: quanto maior, maior a qualidade e o tamanho do ficheiro. Para a internet, use o valor sugerido pelo modelo.
- **Resolução**: marque **Usar a resolução do projeto** ou indique a largura e a altura em píxeis.
- **Taxa de fotogramas**: **Do projeto**, ou uma das taxas padrão (23,976, 24, 25, 29,97, 30, 50, 59,94 e 60 FPS).
- **Codec de áudio**, **Taxa de amostragem** (44,1 kHz, 48 kHz ou 96 kHz), **Canais** (Mono, Estéreo ou 5.1) e **Taxa de bits do áudio (kbps)**.
- **Exportar transparência (canal alfa)**: mantém o fundo transparente. Use com ProRes 4444, QuickTime Animation, FFV1, VP9 ou GIF.

### Intervalo e divisão do ficheiro

- **Intervalo**: escolha **Sequência inteira** para exportar o projeto todo, ou **Intervalo personalizado** para exportar só um trecho. Defina o **Início** e o **Fim**, ou use **Início no cursor**.
- **Dividir em ficheiros**: divide a exportação em partes de até determinada duração em segundos, ou com um limite de tamanho em MB. Útil para plataformas com limite de tamanho.

### Legendas na exportação

Em **Legendas**, escolha **Nenhum**, **SubRip (.srt)** ou **WebVTT (.vtt)** para guardar um ficheiro de legendas ao lado do vídeo. Marque **Desenhar as legendas no vídeo (legendas gravadas na imagem)** para que as legendas fiquem gravadas na imagem.

### Destino e início

1. Escolha a **Pasta de destino** e o **Nome do ficheiro**.
2. Marque **Renderizar em segundo plano**, se quiser continuar a editar enquanto o vídeo é gerado.
3. Clique em **Exportar** para iniciar.

### Fila de renderização

Cada exportação entra na fila de renderização. Abra a fila com o botão **Fila de renderização** ou em **Ficheiro › Fila de renderização…**. Para cada item, a fila mostra o estado, o progresso, a velocidade e o tempo restante:

- **Na fila**: a aguardar a vez.
- **A renderizar**: em andamento.
- **Concluída**: pronto. Use **Abrir ficheiro exportado** ou **Mostrar na pasta**.
- **Interrompida**: pode ser continuada com **Retomar**. Ao retomar, o programa aproveita os blocos já gerados.
- **Falhou**: a mensagem explica o motivo.
- **Cancelada**: interrompida pelo utilizador.

Use **Cancelar exportação** para parar um item, **Remover da fila** para tirá-lo da lista e **Limpar concluídas** para esvaziar os itens já prontos.

## Guardar, gravação automática e recuperação

![Separador Geral das definições, com a gravação automática.](imagens/pt-PT/salvar.jpg)

### Guardar o projeto

- **Ficheiro › Guardar** (Ctrl+S): grava as alterações no ficheiro do projeto.
- **Ficheiro › Guardar como…** (Ctrl+Shift+S): grava uma cópia do projeto com outro nome ou noutra pasta. O projeto passa a ter o nome do ficheiro, que aparece no título da janela.
- **Ficheiro › Criar cópia de segurança**: cria uma cópia de segurança do projeto no momento atual. O programa guarda até 10 cópias de cada projeto, na pasta de cópias de segurança do programa.

O ficheiro do projeto tem a extensão .med. Os ficheiros multimédia originais não são alterados pelo programa.

### Gravação automática

Por padrão, o programa guarda uma cópia de recuperação a cada 5 minutos. O utilizador pode desligar essa opção, ou mudar o intervalo, em **Ferramentas › Definições…**, no separador **Geral**.

A cópia de recuperação não substitui o ficheiro do projeto. Ela só é oferecida quando o programa é aberto depois de um fecho inesperado, como queda de energia ou bloqueio.

### Recuperar um projeto

Se o programa foi fechado sem guardar, ao abri-lo novamente aparece a pergunta "Recuperar projeto":

- **Sim**: abre o projeto com as últimas alterações.
- **Não**: abre um projeto vazio; a cópia continua guardada e é proposta novamente na próxima vez.

> Recomenda-se guardar manualmente com Ctrl+S com frequência, mesmo com a gravação automática ligado.

## Definições e desempenho

![Janela Definições, no separador Cache.](imagens/pt-PT/configuracoes.jpg)

Abra as definições em **Ferramentas › Definições…** (atalho Ctrl+,). As definições são divididas em quatro separadores. Nada é gravado até o utilizador clicar em **Guardar**.

### Separador Geral

- **Utilizador › Nome completo**: o seu nome.
- **Idioma do sistema › Idioma**: Alemão, Espanhol, Francês, Inglês, Português (Brasil) ou Português (Portugal). Na primeira execução, o programa usa o idioma do Windows, se for um desses, ou o inglês. Ao guardar, o programa reinicia no novo idioma: antes pergunta sobre alterações não guardadas e depois reabre o projeto, se estiver guardado. O manual também abre no idioma escolhido. Para adicionar outro idioma, clique em **Instalar um novo idioma**: o programa mostra os idiomas publicados no site, descarrega e verifica o pacote escolhido e passa logo a usá-lo, com o manual no mesmo idioma.
- **Tema**: **Escuro**, **Claro** ou **Igual ao Windows**. O utilizador também pode alternar pelo botão **Tema** na barra superior.
- **Verificar por atualizações › Verificar mensalmente**: **Sim** (padrão) ou **Não**. A data da última verificação aparece ao lado. Com **Sim**, ao abrir o programa ele verifica sozinho se há versão nova quando já passaram mais de 30 dias da última verificação. A consulta envia só o idioma da interface e o sistema operativo; sem internet, nada aparece.
- **Abrir o último projeto ao iniciar**.
- **Pastas predefinidas**: a pasta dos projetos e a pasta das exportações.
- **Gravação automática**: ligar ou desligar a cópia de recuperação e definir o intervalo.

O nome, o idioma, o tema e a preferência de atualizações ficam no Registo do Windows, em `HKEY_CURRENT_USER\Software\Meu Editor de Vídeo`.

### Separador Desempenho

![Separador Desempenho, com o hardware detetado.](imagens/pt-PT/desempenho.jpg)

- **Hardware detetado**: mostra o processador, a memória, as placas gráficas, os discos e se a placa gráfica pode descodificar e codificar vídeo. O programa também indica as limitações do computador e uma recomendação de uso.
- **Pré-visualização**: a **Qualidade predefinida da pré-visualização** pode ser **Automática**, **Completa**, **1/2 da resolução** ou **1/4 da resolução**. Na opção Automática, o programa escolhe conforme o computador e o projeto, e reduz a resolução durante a reprodução se o computador não acompanhar. A **Memória para fotogramas da pré-visualização** define quanto espaço usar para guardar fotogramas prontos.
- **Proxies**: **Usar proxies na pré-visualização quando existirem** e **Gerar proxies automaticamente para vídeos acima de 1080p**.
- **Aceleração**: **Usar a placa gráfica para descodificar e codificar vídeo** e **Renderizar a fila de exportação em segundo plano**.
- **Inteligência artificial**: o **Dispositivo da IA** pode ser **GPU (DirectML), com recuo para a CPU**, ou **Apenas CPU**. Com a opção de GPU, se a placa ou o controlador falhar, o modelo é carregado no processador automaticamente. O botão **Gerir modelos…** abre a janela de modelos de IA.

### Separador Cache

O cache guarda miniaturas, formas de onda, proxies e máscaras de IA, para que não precisem ser recalculados. Neste separador o utilizador vê quanto espaço cada área usa, define o **Limite do cache** em GB (padrão de 4 GB), e pode usar **Aplicar o limite agora** ou **Limpar cache**.

Quando o limite é ultrapassado, os itens usados há mais tempo são apagados. Os projetos e os ficheiros multimédia originais nunca são apagados pela limpeza do cache.

### Separador Atalhos

Este separador mostra todas as ações do programa, agrupadas por categoria. Para trocar um atalho:

1. Clique no campo do atalho.
2. Prima a nova combinação de teclas.
3. Clique em **Guardar**.

Se a combinação já estiver em uso por outra ação, o programa avisa e não deixa guardar. Use **Predefinido** numa ação para voltar ao atalho original, ou **Restaurar todas as predefinições** para desfazer todas as mudanças. Os menus sempre mostram o atalho em uso.

## Atalhos de teclado

Estes são os atalhos padrão. O utilizador pode mudá-los em **Ferramentas › Definições… › Atalhos**, exceto os da gravação de ecrã, que são fixos.

| Ação | Atalho |
|---|---|
| Novo projeto | Ctrl+N |
| Abrir projeto | Ctrl+O |
| Guardar | Ctrl+S |
| Guardar como | Ctrl+Shift+S |
| Importar multimédia | Ctrl+I |
| Exportar | Ctrl+E |
| Desfazer | Ctrl+Z |
| Refazer | Ctrl+Y ou Ctrl+Shift+Z |
| Definições | Ctrl+, |
| Manual do utilizador | F1 |
| Assistente virtual | Shift+F1 |
| Reproduzir / pausar | Espaço |
| Ecrã inteiro | F11 (Esc ou F11 para sair) |
| Fotograma anterior | ← |
| Próximo fotograma | → |
| Voltar 1 segundo | Shift+← |
| Avançar 1 segundo | Shift+→ |
| Ir para o início | Home |
| Ir para o fim | End |
| Corte anterior | ↑ |
| Próximo corte | ↓ |
| Dividir clipe no cursor | S ou Ctrl+K |
| Eliminar | Delete ou Backspace |
| Eliminar e fechar o espaço | Shift+Delete |
| Copiar | Ctrl+C |
| Recortar | Ctrl+X |
| Colar | Ctrl+V |
| Duplicar | Ctrl+D |
| Selecionar tudo | Ctrl+A |
| Agrupar | Ctrl+G |
| Desagrupar | Ctrl+Shift+G |
| Adicionar marcador | M |
| Zoom da gravação de ecrã (liga e desliga) | Ctrl+Alt (um toque) |
| Ligar/desligar íman | N |
| Aproximar a linha temporal | Ctrl++ (tecla mais) |
| Afastar a linha temporal | Ctrl+- (tecla de menos) |
| Ajustar à janela | Shift+Z |
| Multicâmara: câmara 1 a 4 | Alt+1 a Alt+4 |
| Parar a gravação de ecrã | F10 |
| Fechar a janela de gravação (sem gravação em curso) | Esc |

## Privacidade

O Meu Editor de Vídeo foi feito para funcionar no seu computador:

- Os seus vídeos, fotos, áudios, textos e projetos são processados apenas no seu computador.
- Os recursos de inteligência artificial também são executados no seu computador. Nenhum conteúdo é enviado para a internet, a menos que ligue a IA na nuvem (veja abaixo).
- O programa não recolhe dados de uso e não envia telemetria.
- O programa não se atualiza sozinho: apenas verifica se há uma versão nova, e o utilizador decide se a instala.

Existem quatro exceções. Em **Ajuda › Verificar atualizações** (e a cada 30 dias, se a opção estiver ligada), o programa consulta o seu site enviando apenas o idioma da interface e o sistema operativo. Quando o utilizador clica em **Instalar** na ferramenta **Transferir modelos de IA**, o programa transfere os ficheiros dos modelos de IA dos sites oficiais dos seus autores, que são os endereços huggingface.co e github.com. Só os modelos escolhidos são transferidos, e nenhum dado do seu projeto é enviado. Depois de instalados, os modelos funcionam sem internet. O utilizador também pode instalar pacotes de modelo já transferidos, com **Instalar pacote…**, sem usar a internet. Quando abre **Instalar um novo idioma** em **Definições**, o programa lê no seu site a lista de idiomas e descarrega o pacote do idioma que escolher; nenhum dado seu ou do seu projeto é enviado.

A quarta exceção é a **IA na nuvem** da **Central de IA**, que é opcional e vem desligada. Só depois de a ligar, de introduzir a chave de API de um fornecedor e de confirmar a janela de consentimento, o programa envia ao fornecedor escolhido exatamente o que essa janela mostrou (ficheiros, fotogramas ou texto), diretamente ao endereço do fornecedor, por ligação segura. O programa não usa servidor intermediário e não guarda a chave fora do cofre de credenciais do sistema. O que o fornecedor faz com os dados (retenção, utilização) segue os termos e a política de privacidade dele, e a cobrança é feita por ele. Pode desligar a IA na nuvem a qualquer momento.

Para ver as licenças e os componentes de terceiros usados, abra **Ajuda › Acerca do Meu Editor de Vídeo**. O texto completo das licenças fica em **Ajuda › Licenças de terceiros**.

## Resolução de problemas

### O recurso de IA está "Indisponível"

O modelo do recurso ainda não foi instalado. Vá a **Ferramentas › Modelos de IA…**, clique em **Transferir modelos…**, escolha os modelos e clique em **Instalar**. A ferramenta instala primeiro as dependências, se houver. Para o recurso Remover fundo, nenhuma instalação é necessária.

### A IA na nuvem não envia ou a tarefa falhou

Verifique, na **Central de IAs Remotas e na Nuvem**, se a nuvem e o fornecedor estão ligados, se a chave de API foi guardada (**Fornecedores**, **Guardar chave**) e se o limite de custo não foi atingido (**Definições de IA**). Em **Tarefas**, a tarefa com falha mostra o motivo indicado pelo fornecedor e uma dica para os casos mais comuns, como cobrança pendente ou chave recusada. Sem internet, nada é cobrado e o editor continua a funcionar. Se a ligação caiu a meio do envio, a tarefa fica como incerta e não é reenviada automaticamente: verifique o estado antes de tentar de novo.

### A instalação de um modelo foi interrompida

Abra **Transferir modelos…** novamente e clique em **Instalar**. A transferência continua de onde parou. Se o ficheiro transferido estiver incompleto ou alterado, ele é descartado e transferido outra vez.

### A pré-visualização está aos soluços ou lenta

- No alto do monitor, em **Resolução da pré-visualização**, escolha **1/2** ou **1/4**.
- Ative o uso de proxies, criando proxies dos vídeos grandes com **Gerar proxy de edição (540p)**.
- Feche outros programas pesados enquanto edita.
- Em **Definições › Desempenho**, verifique se a aceleração por placa gráfica está ligada.

A exportação sempre usa a resolução original, por isso um vídeo pode bloquear na pré-visualização e ainda assim ser exportado corretamente.

### Uma multimédia aparece como ausente

O ficheiro foi movido, renomeado ou apagado. Use **Projeto › Localizar ficheiros em falta…** para indicar o novo caminho. Para evitar isso, use **Incluir ficheiros multimédia no projeto** antes de mover o projeto.

### "Formato de ficheiro não suportado"

O programa não lê esse formato. Converta o ficheiro para um formato comum, como MP4 (vídeo) ou MP3 e WAV (áudio), com outro programa de conversão, e importe novamente.

### A exportação falhou

- Leia a mensagem na fila de renderização. Ela indica o motivo.
- Se aparecer a mensagem de codec incompatível com o formato, escolha outro codec ou outro formato.
- Se o erro envolver a placa gráfica, escolha o codificador **Software (mais compatível)** e exporte novamente.
- Se o ficheiro não abrir em outros dispositivos, use o modelo **Computadores e portáteis** ou o formato MP4 com H.264.

### Perdi alterações depois de um bloqueio

Ao abrir o programa, responda **Sim** à pergunta "Recuperar projeto". Se ela não aparecer, procure a cópia de segurança do projeto, que fica na pasta de cópias de segurança do programa, dentro de `%LOCALAPPDATA%\MeuEditorDeVideo\backups`.

### O programa não abre ou apresenta erros

Os registos de funcionamento (logs) ficam na pasta `%LOCALAPPDATA%\MeuEditorDeVideo\logs`. Para abri-la, use **Ajuda › Abrir pasta de logs** (ou prima Windows + R, cole esse caminho e prima Enter). Ao pedir ajuda, envie o ficheiro de registo mais recente junto com o texto de **Ajuda › Informações do sistema…**. Os registos não contêm o conteúdo dos seus vídeos. No Linux, a pasta é `~/.local/share/MeuEditorDeVideo/logs`.

### No Linux, a gravação do ecrã não funciona

No Linux com Wayland (o padrão no Ubuntu e no Debian com GNOME), o sistema não permite que outros programas capturem o ecrã: a gravação do ecrã fica indisponível (com um aviso) e o F10 só funciona com o programa em primeiro plano. A câmara e o microfone continuam a funcionar. Para gravar o ecrã, termine a sessão e, no ecrã de entrada, escolha a sessão **Xorg** (por exemplo, "Ubuntu em Xorg").

### Dúvidas sobre a versão instalada

Abra **Ajuda › Acerca do Meu Editor de Vídeo** para ver a versão do programa, a licença, as informações de privacidade e a lista de componentes e modelos de IA usados. Na mesma janela, **Visite o nosso website** abre o site do Meu Editor de Vídeo no seu idioma e **GitHub** abre o código-fonte. Para falar com o suporte, use **Ajuda › Suporte Técnico**.

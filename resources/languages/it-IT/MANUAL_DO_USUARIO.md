# Manuale utente — Meu Editor de Vídeo

Questo manuale spiega come installare, usare e configurare Meu Editor de Vídeo. È scritto per chi non ha mai montato un video. I nomi di menu e pulsanti sono gli stessi che compaiono sullo schermo.

I testi in **grassetto** sono nomi di menu, pulsanti e opzioni. Il simbolo › separa i livelli di un menu: **File › Esporta…** significa aprire il menu File e scegliere Esporta.

## Novità delle versioni 1.6.0, 1.5.0 e 1.4.1

**Versione 1.6.0 (16 dicembre 2026): IA locale per colore, voce, ingrandimento e maschere.** L'IA locale gira sul tuo computer e non invia nulla a internet; solo il Centro delle IA, facoltativo, usa provider esterni.

- **Colore con l'IA:** **Correggi il colore automaticamente**, palette di colori con un clic e **Abbina colore** nella scheda **IA locale › Colore**; il miglioramento dell'immagine ora accetta anche i modelli Real-ESRGAN e APISR.
- **Ingrandire il video (4×):** ingrandisce il tratto della clip con il modello scelto per il tuo computer (scheda video o processore), con il tempo stimato.
- **Voce:** **Migliora la voce** e **Abbellisci la voce** in tempo reale, scenari pronti calibrati sull'audio della clip, riduzione del rumore con l'IA e separazione di voce e musica. L'audio originale resta nella linea temporale, in una traccia silenziata.
- **Maschere intelligenti:** il **Pennello intelligente** disegna la maschera dell'oggetto con pochi clic; **Traccia oggetto** fa seguire alla maschera l'oggetto nel video (e si ferma da sola a uno stacco di scena); **Usa l'oggetto** applica colore, sfocatura o bianco e nero solo all'oggetto o solo allo sfondo.
- **Rimuovere l'oggetto, colore dell'oggetto e livello proprio:** con una maschera, **Rimuovi l'oggetto** (MI-GAN) riempie lo spazio con lo sfondo, **Correggi il colore dell'oggetto** corregge solo il suo colore e **Oggetto su un livello proprio** lo porta su una traccia superiore. Il tracciamento ha ottenuto **Continua nell'inquadratura successiva** e la stima del tempo più precisa.
- **Più effetti visivi:** undici nuovi effetti in otto famiglie (Colore e immagine, Cinematografici, Illuminazione, Distorsione e glitch, Particelle e atmosfera, Movimento e camera, Composizione e Trasformazione visiva), con 59 preset pronti nelle gallerie della libreria: **Duotone**, **Isola colore**, **Tilt-shift**, **Messa a fuoco morbida**, **Cinema**, **Illuminazione**, **Segnale digitale**, **Ambiente**, **Camera**, **Composizione** e **Stile artistico**. Gli effetti con sorteggio hanno un **Seed**, perché il risultato sia identico nel monitor e nell'esportazione.
- **Accessori sul viso:** in **Video › Ritocco**, il nuovo effetto **Accessori sul viso** applica al viso occhiali, cappelli, corona, orecchie, baffi, barba, naso da clown e maschera (15 modelli 2D, disegnati per il programma). L'accessorio segue il viso nel video, fotogramma per fotogramma.
- **Zoom nella registrazione dello schermo:** durante la registrazione, un tocco su **Ctrl+Alt** ingrandisce lo schermo del 25 %, raddoppia la dimensione del cursore e fa seguire al mouse l'immagine; un altro tocco torna alla normalità. La finestra di registrazione mostra i tasti di scelta rapida prima di iniziare (su Windows).
- **Tre nuovi provider di IA remota:** **Alibaba** (Wan 3.0, Wan 2.7 e Wan 2.6, con un gestore di regioni), **BytePlus** (Seedance 2.5, 2.0 e 1.0) e **Vidu** (Vidu Q3 Pro, Q3 Turbo e Q3 Pro Fast). Vedi il **Centro delle IA remote e nel cloud**.
- **Rimuovere l'oggetto più veloce e più sicuro:** il modello MI-GAN (circa 27 MB) riempie lo sfondo sulla scheda video, in circa 0,04 s per fotogramma, e il programma avvisa quando il tracciamento della maschera finisce prima della fine della clip. L'**Assistente virtuale** si apre anche dentro il Centro delle IA.
- L'**Assistente virtuale** ora risponde anche sulle IA: provider, modelli, prezzi e confronti del Centro delle IA e le IA locali.
- Un tratto blu separa le sezioni delle schede delle Proprietà, e le attività lunghe mostrano un avviso di avanzamento in cima al pannello.
- **Immagini e audio con BytePlus e Vidu:** oltre ai video, i due provider ora generano immagini e audio dal Centro delle IA.
- **Centro delle IA più ordinato:** nascondi dagli elenchi i modelli che non usi, continua a seguire un'attività quando il provider rifiuta l'annullamento e vedi le unità di fatturazione scritte per esteso nel simulatore e nel comparatore.
- **L'editor ricorda dov'eri:** il pannello Proprietà, il layout, lo zoom e i testi dei moduli di IA restano com'erano quando torni dal Centro delle IA.

**Versione 1.5.0 (7 dicembre 2026): IA remote e nel cloud.** La grande novità è il **Centro delle IA remote e nel cloud**, che collega l'editor a provider esterni di intelligenza artificiale (OpenAI, Anthropic, fal.ai, Runware, ElevenLabs, WaveSpeedAI, Magnific, HeyGen e Kie.ai) per generare immagini, video e voci e per scrivere testi, con la tua chiave API. È disattivato per impostazione predefinita, e nulla lascia il tuo computer senza la tua autorizzazione a ogni invio. Trovi i dettagli in **Centro delle IA remote e nel cloud**, nella sezione **Intelligenza artificiale**.

![Catalogo dei modelli, con i filtri, l'elenco dei modelli e il modulo del modello scelto.](imagens/en/central-catalogo.jpg)

- **Panoramica, Provider e Catalogo dei modelli:** registra la chiave di ogni provider, controlla il saldo e filtra i modelli per provider, tipo di contenuto e cosa fa il modello.
- **Confronto dei prezzi e Simulatore di costi:** stima il costo prima di inviare qualsiasi cosa.
- **Consenso a ogni invio, limiti di costo e Cronologia dei consumi:** vedi che cosa verrà inviato, controlli quanto spendi e segui il consumo per periodo e per provider.
- **Attività e Visualizzatore di test:** segui la generazione, annulla quando il provider lo permette e guarda e ascolta il risultato prima di decidere che cosa farne.
- **Libreria dei risultati:** ogni risultato completato viene scaricato una sola volta nella cartella Library, con miniatura, filtri e pulsanti per inserirlo nel progetto.
- **IA remota nell'editor:** la scheda **IA remota** del pannello Proprietà invia richieste alle IA remote usando la clip selezionata e i tuoi file multimediali, e inserisce da sola il risultato nella libreria del progetto e nella linea temporale.
- **Modelli di IA locali:** il menu **Strumenti › Modelli di IA locali** gestisce i modelli che girano sul tuo computer e che continuano a funzionare senza internet.

**Versione 1.4.1 (4 dicembre 2026).**

- Il download dei modelli di IA riprova da solo dopo un errore di rete e spiega che cosa fare quando il file non è più online.
- La finestra del parlato (sottotitoli e voce) ora usa la lingua dell'interfaccia e include francese e tedesco.
- Le gallerie di **Filtri**, **Effetti** e **Colore** mostrano miniature create con fotogrammi di video reali, e la scheda **IA locale** mostra il risultato di **Rimuovi sfondo**.
- Altre sei lingue possono essere installate dal sito (italiano, indonesiano, turco, tagalog, olandese e danese), con il manuale nella stessa lingua.
- Il programma funziona su Windows 11 e su Linux (Debian 12 o successivo, Ubuntu 22.04 o successivo), con pacchetti per Debian e Ubuntu, Fedora e Arch Linux.
- Corretto l'errore alla chiusura dell'editor, e testi e traduzioni rivisti nelle sei lingue.

## Primi passi

Meu Editor de Vídeo funziona su Windows 11 a 64 bit e su Linux a 64 bit (Debian 12 o successivo, Ubuntu 22.04 o successivo). Su Windows, usa uno dei due file di installazione:

- **MeuEditorDeVideo-…-Setup.exe**: installer completo. Consigliato alla maggior parte delle persone.
- **MeuEditorDeVideo-…-x64.msi**: pacchetto di Windows Installer, per chi preferisce installare con il metodo standard di Windows.

Esegui il file, segui le schermate e, al termine, apri il programma dal menu Start. Non serve installare nient'altro separatamente.

> Se Windows mostra l'avviso "Windows ha protetto il PC", fai clic su "Ulteriori informazioni" e poi su "Esegui comunque". Questo avviso compare per i programmi privi di certificato di firma digitale.

Su **Linux**, installa il pacchetto **meu-editor-de-video_…_amd64.deb** con il comando `sudo apt install ./meu-editor-de-video_…_amd64.deb`; apt installa insieme anche le librerie necessarie. Poi apri il programma dal menu delle applicazioni o con il comando `meu-editor-de-video`. Per la narrazione dei testi, installa anche il pacchetto `espeak-ng`.

### Requisiti del computer

Questi sono i requisiti previsti nelle specifiche del prodotto:

- **Minimo:** Windows 11 a 64 bit, processore Intel Core i5 o AMD Ryzen 5, 16 GB di memoria RAM, scheda video compatibile con Direct3D e SSD con almeno 512 GB.
- **Consigliato:** Windows 11 a 64 bit, processore Intel Core i7 o AMD Ryzen 7, 32 GB o più di memoria RAM, scheda video NVIDIA RTX o AMD Radeon con 8 GB o più di memoria video e SSD NVMe da 1 TB o più.

Una scheda video dedicata non è obbligatoria per il funzionamento del programma, ma rende l'anteprima, l'esportazione e le funzioni di intelligenza artificiale molto più veloci.

Su Linux valgono la stessa memoria e lo stesso spazio di archiviazione, e le funzioni di intelligenza artificiale girano sul processore.

### All'apertura del programma

![Finestra Benvenuto in Meu Editor de Vídeos, mostrata al primo avvio.](imagens/en/boas-vindas.jpg)

Al primo avvio (o se manca qualche preferenza o è vuota nelle preferenze del programma) compare la finestra **Benvenuto in Meu Editor de Vídeos**. Compila **Nome completo**, **Lingua del sistema**, **Tema** (Chiaro, Scuro o Segui il sistema operativo) e **Cerca nuovi aggiornamenti ogni mese** (Sì o No) e fai clic su **Salva le preferenze**. Tutti i campi sono obbligatori e la finestra si chiude solo dopo il salvataggio. Se scegli un'altra lingua, il programma si riavvia in quella lingua. In seguito, le preferenze possono essere modificate in **Strumenti › Impostazioni… › Generale**.

Il programma si apre direttamente nella schermata di montaggio, con un progetto nuovo e vuoto chiamato "Senza titolo". Se esiste una copia di un progetto che non è stato chiuso correttamente, il programma chiede se vuoi recuperarla (vedi la sezione Salvataggio, salvataggio automatico e recupero).

Gli ultimi cinque progetti aperti compaiono nel menu **File**, tra separatori. Fai clic su uno di essi per aprirlo. Se il file è stato spostato o eliminato, il programma te lo segnala e lo toglie dall'elenco.

### Creare un progetto

![Finestra Nuovo progetto, con il modello, il nome, la cartella e le impostazioni del video.](imagens/en/criar.jpg)

1. Scegli **File › Nuovo progetto…**.
2. Scrivi un nome in "Nome del progetto".
3. Scegli la cartella in cui verrà salvato il progetto in "Cartella del progetto" (usa **Sfoglia…** se vuoi).
4. Scegli un "Modello di progetto". I modelli includono già la risoluzione, le proporzioni e la frequenza di fotogrammi indicate. Esistono modelli per video orizzontale (Full HD, 4K e cinema), verticale e quadrato, e modelli per piattaforme come YouTube, Instagram, TikTok, WhatsApp e Facebook.
5. Se preferisci, regola manualmente la risoluzione, le proporzioni, la frequenza di fotogrammi (FPS) e il profilo colore.
6. In "Archiviazione dei file multimediali", scegli un'opzione:
   - **Collega i file multimediali (i file restano dove sono)**: il progetto conserva solo il percorso dei file. È l'opzione più leggera, ma i file devono restare nello stesso posto.
   - **Includi i file multimediali nel progetto (.med autonomo)**: i file multimediali vengono copiati all'interno del progetto. Usala se vuoi portare il progetto su un altro computer.
7. Fai clic su **Crea progetto**.

### Aprire un progetto esistente

![Menu File, con Apri… e l'elenco dei progetti recenti.](imagens/en/abrir-existente.jpg)

Ci sono tre modi:

- Scegli **File › Apri…** e seleziona il file .med.
- Fai clic su uno dei progetti recenti nel menu **File**.
- Fai doppio clic sul file .med in Esplora file. Il programma apre il progetto automaticamente.

## La schermata di montaggio

Dopo aver creato o aperto un progetto, compare la schermata di montaggio. È divisa in aree:

![Finestra di montaggio: libreria, monitor, pannello Proprietà e linea temporale.](imagens/en/edicao.jpg)

- **Barra superiore** (in cima alla finestra): a sinistra, i menu **File**, **Modifica**, **Visualizza**, **Progetto**, **Strumenti** e **Aiuto** e i pulsanti **Salva**, **Annulla** e **Ripeti**; al centro, il nome del progetto; a destra, **Tema**, **Coda di rendering**, **Esporta** e i pulsanti per ridurre a icona, ingrandire e chiudere la finestra. Trascina la barra per spostare la finestra e fai doppio clic su di essa per ingrandirla o ripristinarla.
- **Libreria multimediale** (a sinistra): in alto ci sono le schede Libreria multimediale, Video, Immagini, Audio, Elementi grafici, Testi, Transizioni, Effetti e Colore. Passa il mouse su una scheda per vedere il nome completo. I file multimediali importati compaiono in una griglia, con miniatura e durata.
- **Anteprima** (al centro, in alto): mostra il risultato del video. In alto ci sono la risoluzione dell'anteprima, il pulsante Proxy e il pulsante **Massimizza il monitor**, che fa coprire all'anteprima la libreria e la linea temporale (il pannello Proprietà resta visibile; fai di nuovo clic per ripristinare); in basso, la barra di posizione (trascina per andare in qualsiasi punto), i pulsanti per riprodurre, mettere in pausa e avanzare fotogramma per fotogramma, il volume, l'acquisizione di un fotogramma (salva il fotogramma corrente in PNG o JPEG, alla risoluzione del progetto; anche in **File › Esporta fotogramma corrente…**) e lo schermo intero.
- **Proprietà** (a destra): mostra le informazioni e le impostazioni dell'elemento selezionato. È divisa in schede: **Progetto** (risoluzione, frequenza di fotogrammi, durata, numero di file multimediali e clip, file), **Media**, **Video**, **Testo**, **Composizione**, **IA locale**, **IA remota**, **Audio**, **Effetti**, **Colore** e **Cronologia**. Nell'angolo in basso a destra, le scorciatoie **Manuale utente** e **Assistente virtuale** aprono la guida con un clic.
- **Linea temporale** (in basso): dove monti il video. Ogni riga orizzontale è una traccia. Subito sopra c'è una barra degli strumenti.

> Quando il nome del progetto compare con il contrassegno "● non salvato", ci sono modifiche non ancora registrate. Usa **File › Salva** oppure Ctrl+S.

### Comprimere e riaprire il pannello Proprietà

![Pannello Proprietà compresso: solo la striscia con le icone delle schede, a destra.](imagens/en/painel-recolhido.jpg)

Il pannello Proprietà, a destra, può restare compresso: al suo posto appare una striscia stretta con le sole icone delle schede (Progetto, Media, Video, Testo, Composizione, IA locale, IA remota, Audio, Effetti, Colore, Cronologia) e, in basso, le scorciatoie **Manuale utente** e **Assistente virtuale**. Il programma si apre così, e con il pannello compresso l'anteprima e la linea temporale guadagnano spazio.

- **Comprimere:** con il pannello aperto, fai clic sul pulsante **»** nell'angolo in alto a destra. (Nella modalità di layout **Video** il pannello non si comprime.)
- **Riaprire:** fai clic sul pulsante **«** in cima alla striscia; il pannello torna con la larghezza che aveva.
- **Aprire direttamente su una scheda:** fai clic sull'icona della scheda che vuoi (per esempio **Colore**) e il pannello si apre già su di essa. **Manuale utente** e **Assistente virtuale** aprono la guida senza espandere il pannello.

### Menu

![Menu Strumenti aperto nella barra dei menu dell'editor.](imagens/en/menus.jpg)

- **File**: nuovo progetto, **nuovo da modello**, apri, importa file multimediali, importa sequenza di immagini, salva, salva come, crea copia di backup, esporta, coda di rendering, esporta fotogramma corrente (PNG o JPEG) e i cinque progetti recenti.
- **Modifica**: annulla e ripeti; seleziona tutto; dividi; **unisci i tagli** (annulla una divisione: fai clic sul righello sopra il punto del taglio; è disponibile solo quando i due lati sono la continuazione dello stesso file multimediale, senza regolazioni diverse); ritaglia, copia, incolla sul cursore e duplica; elimina, elimina e chiudi lo spazio (solo sulla traccia della clip) ed **elimina e unisci** (chiude lo spazio su tutte le tracce, mantenendo la sincronia; le tracce bloccate non si spostano e l'operazione viene rifiutata se una clip di un'altra traccia occupa una parte del tratto rimosso).
- **Visualizza**:
  - **Modalità layout**: **Predefinito**; **Linea temporale** (la linea temporale occupa tutta la larghezza); **Video** (il monitor occupa la metà destra, in tutta l'altezza).
  - **Qualità di riproduzione**: Automatica, Completa, 1/2 o 1/4.
  - **Livello di zoom nel video**: Regolazione (si adatta al monitor) oppure dal 10% al 400%; oltre la dimensione del monitor compaiono le barre di scorrimento.
  - **Riproduci/Pausa**, **Interrompi** (torna al punto in cui è iniziata la riproduzione) e **Intervallo di riproduzione in loop** (ripete la selezione della linea temporale oppure, senza selezione, l'intero progetto).
  - **Righello**: righelli in pixel del video in alto e a sinistra dell'immagine.
- **Progetto**: includi i file multimediali nel progetto, **riquadra automaticamente**, **salva come modello**, **livello di regolazione**, **clip composta**, **schermo diviso**, **multicamera** e individua file multimediali mancanti (vedi [Livelli di regolazione, clip composte, schermo diviso e multicamera](#livelli-di-regolazione-clip-composte-schermo-diviso-e-multicamera)).
  - **Salva come modello…** salva una copia del progetto salvato tra i tuoi modelli. **File › Nuovo da modello…** sceglie un modello (tuo o di un pacchetto), chiede dove salvare il nuovo progetto e apre la copia; il modello resta intatto.
  - **Riquadra automaticamente…** cambia il formato del progetto (9:16 per Reels, TikTok e Shorts; 1:1; 4:5; 16:9) e riposiziona ogni clip video e immagine in modo da coprire il nuovo quadro. In **Segui**, scegli **Volto**, **Figura intera** o **Centro del fotogramma**. Per seguire la persona, il programma usa il modello di rimozione dello sfondo e crea keyframe di posizione, che puoi regolare in seguito nella scheda Video. I testi restano come sono. L'avanzamento compare nella scheda **IA locale**, e tutto si annulla con un solo Ctrl+Z.
- **Strumenti**: mixer audio, editor di sottotitoli, importa ed esporta sottotitoli, **sintesi vocale**, **analizza file multimediale**, **registra schermo, webcam e microfono**, **pacchetti di contenuti**, modelli di IA e impostazioni.
  - **Registra schermo, webcam e microfono…** registra il desktop, una webcam in un angolo dello schermo e l'audio di un microfono, tutto contemporaneamente, in un file MP4. Con più di un monitor, scegli in **Schermo da registrare** quale schermo registrare (oppure tutti). Poi, in **Cosa registrare**, scegli **Schermo intero** o **Una sola finestra**; in quest'ultimo caso, scegli in **Finestra da registrare** una delle finestre aperte sullo schermo scelto (le finestre ridotte a icona non compaiono; lasciala aperta e visibile durante la registrazione). La webcam occupa un decimo della larghezza dello schermo registrato. Quando fai clic su **Registra**, il programma viene ridotto a icona e un conto alla rovescia 5, 4, 3, 2, 1 compare al centro dello schermo prima dell'inizio della registrazione. Per fermarla, premi **F10** (funziona con qualsiasi programma in primo piano); il programma ricompare. La registrazione va nella cartella **Registrazioni** (accanto al progetto o in Video › Meu Editor de Vídeo), entra nella libreria (categoria Registrazioni) e, se l'opzione è selezionata, nella linea temporale sul cursore. Senza lo schermo, registra solo la webcam. Su Linux con Wayland, lo schermo non può essere registrato e F10 funziona solo con il programma in primo piano. **Zoom durante la registrazione (Windows):** con la registrazione in corso, dai un tocco su **Ctrl+Alt** (i due tasti insieme, senza altri tasti) per ingrandire lo schermo del 25 %: il cursore raddoppia di dimensione, resta al centro dell'immagine ingrandita e l'immagine segue il mouse. Un nuovo tocco torna alla normalità. Lo zoom finisce nel file registrato. I tasti compaiono nella finestra prima di registrare e possono essere cambiati in **Impostazioni › Scorciatoie**.
  - **Pacchetti di contenuti…** installa, esporta e rimuove pacchetti di sticker, titoli e modelli di progetto (file .medpack). Un pacchetto è uno ZIP con le cartelle `figurinhas` (PNG, GIF, WebP, JPEG o SVG), `titulos` (.medtitle) e `modelos` (.med) e, facoltativamente, un `pacote.json` con il nome (per esempio `{"nome": "Festa Junina"}`). Gli elementi che salvi tu stesso restano nel pacchetto **I miei elementi**; usa **Esporta…** per condividerlo.
  - **Sintesi vocale…** trasforma un testo in narrazione con le voci installate nel computer, senza internet. Digita il testo, scegli la **Voce** e la **Velocità** e fai clic su **Genera e inserisci**: l'audio va nella libreria (categoria Narrazione) e viene inserito nella posizione del cursore, nella prima traccia audio libera o in una nuova traccia chiamata Narrazione. Per avere più voci, come quelle in portoghese, installale in **Impostazioni di Windows › Ora e lingua › Voce**. Su Linux, la narrazione usa espeak-ng (installa il pacchetto `espeak-ng`).
  - **Analizza file multimediale** assegna etichette a tutti i file multimediali della libreria: tipo, orientamento (orizzontale, verticale, quadrato), risoluzione (HD, Full HD, 4K), durata (breve, lungo) e audio. Con i modelli installati, anche **parlato** o **senza parlato**, il numero di **scene** e **persona** o **senza persone**. Le etichette compaiono passando il mouse sul file multimediale e anche la casella **Cerca…** della libreria le utilizza nella ricerca.
- **Aiuto**: **Manuale utente** (F1), **Assistente virtuale** (Shift+F1), **Scorciatoie da tastiera…**, **Informazioni di sistema…**, **Apri cartella dei log**, **Licenze di terze parti**, **Informazioni su Meu Editor de Vídeo**, **Supporto tecnico** (apre la pagina di assistenza nel browser, nella lingua del programma), **Verifica aggiornamenti** (controlla via internet se la versione pubblicata è uguale a quella installata e, a seconda che sia uguale o diversa, mostra "Hai la versione più recente!" oppure la finestra **Nuova versione disponibile**, con la versione, le lingue, i sistemi supportati, l'autore e i link per scaricarla dal Microsoft Store e dal sito AplicativosIA.Online; quando fai clic su **Chiudi questa finestra**, la data della verifica viene salvata). In **Informazioni su Meu Editor de Vídeo**, l'icona di LinkedIn apre il profilo dell'autore nel browser. Lì si trovano anche i link **Visita il nostro sito web** (il sito del programma, nella lingua dell'interfaccia) e **Visita Meu Editor de Vídeo su GitHub** (il codice sorgente).

Il **Manuale utente** apre questo manuale all'interno del programma, senza internet. L'elenco a sinistra porta a ciascun argomento e Ctrl+F cerca una parola. La finestra può restare aperta mentre monti.

**Scorciatoie da tastiera…** mostra le scorciatoie in uso, comprese quelle che hai modificato. **Informazioni di sistema…** mostra la versione, Windows, il processore, la memoria, la scheda video, i modelli di IA e le cartelle del programma; il pulsante **Copia** porta tutto negli appunti, utile quando chiedi assistenza.

## Importare file multimediali

Importare significa portare nel progetto i file che userai, come video, foto, musica e registrazioni. I file originali non vengono modificati.

### Formati supportati

![Libreria multimediale con la risoluzione e la frequenza di fotogrammi di ogni file.](imagens/en/formatos.jpg)

- **Video**: MP4, M4V, MOV, MKV, WebM, AVI, WMV, FLV, MPG e MPEG, M2TS, MTS, TS, 3GP, OGV, MXF e VOB.
- **Audio**: MP3, WAV, AAC, M4A, FLAC, OGG, OGA, Opus, WMA, AIFF, AIF, AC3 e AMR.
- **Immagine**: JPG e JPEG, PNG, BMP, TIF e TIFF, WebP, TGA, JFIF e SVG.
- **GIF animata**: GIF.
- **Sequenza di immagini**: una serie di foto numerate, come foto_0001.png, foto_0002.png e così via.

I file di altri formati vengono rifiutati, con il messaggio "Formato di file non supportato.".

### Come importare

![Editor con la libreria multimediale e il pulsante Importa file multimediali.](imagens/en/importar.jpg)

1. Fai clic su **Importa file multimediali** nel pannello della libreria, oppure usa **File › Importa file multimediali…** (scorciatoia Ctrl+I).
2. Scegli uno o più file e conferma.
3. Segui l'avanzamento. Il messaggio "Importazione di 3 su 10" mostra quanti file sono già stati letti.

Puoi anche trascinare file o cartelle da Esplora file e rilasciarli sulla libreria multimediale. Quando il file si trova sull'area giusta, compare l'indicazione "Rilascia per importare".

Per una sequenza di immagini, usa **File › Importa sequenza di immagini…**. Il programma riconosce automaticamente la numerazione.

Ogni file multimediale importato riceve una miniatura. Quando selezioni un file multimediale, la scheda **Media** delle proprietà mostra durata, risoluzione, frequenza di fotogrammi e altri dati del file.

### Organizzare la libreria

![Menu contestuale di un file multimediale della libreria.](imagens/en/organizar.jpg)

- Usa la casella **Cerca…** per trovare un file multimediale per nome, per categoria o per le etichette create in **Strumenti › Analizza file multimediale** (per esempio "parlato", "persona" o "verticale").
- Fai clic con il tasto destro su un file multimediale per **Rinomina…**, **Imposta categoria…**, **Rimuovi categoria**, **Aggiungi alla linea temporale** o **Rimuovi dal progetto**.
- Rimuovere un file multimediale dal progetto non elimina il file dal computer.

### File multimediale mancante

![Avviso di file multimediali non trovati, con i pulsanti Individua… e Cerca nella cartella…](imagens/en/ausente.jpg)

Se un file è stato spostato, rinominato o eliminato, il progetto mostra all'apertura l'avviso "Alcuni file multimediali del progetto non sono stati trovati". L'avviso compare anche nella barra di stato come "Media mancanti", con il numero di file multimediali interessati. Per risolvere:

1. Fai clic su **Individua…** per indicare il file, oppure su **Cerca nella cartella…** perché il programma cerchi nelle cartelle e sottocartelle che scegli.
2. Se non vuoi individuarli adesso, fai clic su **Continua senza i file multimediali**. I tratti restano contrassegnati come mancanti e potranno essere individuati in seguito.

Puoi aprire questa finestra in qualsiasi momento da **Progetto › Individua file multimediali mancanti…**. In un progetto scaricato da internet, il programma non cerca file multimediali né LUT che si trovano su un altro computer della rete, perché la sola consultazione di quel computer gli invierebbe le credenziali di accesso di Windows: questi file multimediali compaiono come mancanti e le LUT restano disattivate. Se ti fidi dell'origine del progetto, individua i file multimediali in questa finestra e attiva le LUT nel pannello **Proprietà**.

Per evitare questo problema quando porti il progetto su un altro computer, usa **Progetto › Includi i file multimediali nel progetto…**. Copia i file multimediali all'interno del file del progetto.

### Proxy (versioni leggere per il montaggio)

Un proxy è una copia leggera di un video di grandi dimensioni, in 540p, usata solo per rendere più fluida l'anteprima. L'esportazione usa sempre il file originale.

- Per creare un proxy, fai clic con il tasto destro sul video nella libreria e scegli **Genera proxy di montaggio (540p)**.
- Per eliminare un proxy, scegli **Elimina proxy**.
- Nel monitor, l'opzione **Usa i proxy nell'anteprima** attiva o disattiva l'uso dei proxy.
- In **Strumenti › Impostazioni…**, puoi chiedere che i proxy vengano generati automaticamente per i video oltre i 1080p.

## Modificare sulla linea temporale

La linea temporale è il punto in cui il video viene montato da sinistra a destra. Il **cursore** (una linea verticale) indica l'istante che stai vedendo nell'anteprima. I pezzi di contenuto multimediale collocati nelle tracce si chiamano clip.

### Collocare i contenuti sulla linea temporale

![Clip video, audio e testo collocate nelle tracce della linea temporale.](imagens/en/colocar.jpg)

- Trascina un file multimediale dalla libreria su una traccia.
- Oppure seleziona il file nella libreria e fai clic su **Aggiungi alla linea temporale**, nella barra degli strumenti. Immagini e audio vengono inseriti nella posizione del cursore: l'immagine va in una traccia Immagine libera, altrimenti in una traccia video vuota; l'audio va in una traccia audio libera in quel punto. Se nessuna è adatta, il programma crea una nuova traccia.

### Spostare, tagliare e dividere

![Menu contestuale di una clip, con Dividi, Velocità… ed Elimina e chiudi lo spazio.](imagens/en/mover.jpg)

- **Spostare**: trascina la clip in un altro punto della traccia o su un'altra traccia dello stesso tipo.
- **Rifilare l'inizio o la fine**: trascina il bordo della clip per accorciare o allungare il tratto utilizzato.
- **Dividi**: posiziona il cursore nel punto desiderato e fai clic su **Dividi** nella barra degli strumenti, oppure premi S. La clip viene tagliata in due parti in quel punto.
- **Unisci i tagli** (menu Modifica): riunisce le due parti di una clip divisa. Posiziona il cursore sul punto di taglio; funziona solo quando le due parti sono la continuazione dello stesso file multimediale, senza regolazioni diverse.
- **Elimina**: seleziona la clip e premi Delete. Puoi anche usare il pulsante **Elimina selezione**.
- **Elimina e chiudi lo spazio**: cancella la clip e sposta le clip successive per riempire il vuoto. Usa Shift+Delete.
- **Ritaglia e ingrandisci**: seleziona una clip video o immagine e fai clic sul pulsante di ritaglio nella barra dei pulsanti della linea temporale. Nella finestra che si apre, trascina sul fotogramma per segnare l'area che deve restare nel video: trascina dentro l'area per spostarla, usa le maniglie degli angoli e dei bordi per cambiarne le dimensioni, oppure trascina fuori dall'area per disegnarne un'altra. La barra del tempo scorre la clip per scegliere un fotogramma di riferimento. In **Proporzioni**, scegli **Libero**, le proporzioni del progetto, quelle originali o una proporzione fissa (16:9, 9:16, 1:1, 4:3, 3:4, 4:5); con una proporzione fissa, solo gli angoli cambiano le dimensioni. **Dimensione** mostra l'area in pixel del video. Quando fai clic su **Applica**, l'area segnata viene ingrandita per occupare il fotogramma, centrata; se le sue proporzioni sono diverse da quelle del progetto, restano delle bande. La rotazione e i keyframe di posizione e scala della clip vengono rimossi, e le dimensioni del progetto non cambiano. **Ripristina** torna al fotogramma intero. Ctrl+Z annulla.
- **Aggiungi testo semplice**: il pulsante **T** della barra dei pulsanti della linea temporale crea un testo semplice nella posizione del cursore e apre subito la scheda **Testo** delle proprietà, così puoi scrivere e formattare.
- **Strumenti di disegno**: il pulsante delle forme apre un menu con **Rettangolo**, **Freccia**, **Ellisse**, **Triangolo**, **Linea** e **Poligono**. La forma scelta viene inserita nella posizione del cursore, con una durata di 5 secondi, in una traccia di grafica libera, e si apre la scheda **Video** delle proprietà per regolare dimensione, colore e contorno.
- **Copiare, tagliare, incollare e duplicare**: usa Ctrl+C, Ctrl+X, Ctrl+V e Ctrl+D. Quando incolli, la clip va nella posizione del cursore.

### Calamita e modifica a cascata

![Barra degli strumenti della linea temporale, con la calamita di allineamento attiva.](imagens/en/ima.jpg)

- **Calamita di allineamento** (tasto N): quando è attiva, la clip "si aggancia" ai bordi delle altre clip e al cursore, il che facilita l'incastro delle parti senza lasciare spazi. Il pulsante si trova nella barra degli strumenti.
- **Modifica a cascata (ripple)**: quando è attiva, spostare o rifilare una clip spinge le clip successive, senza lasciare buchi. La **linea temporale magnetica** (il pulsante accanto al ripple) va oltre: dopo ogni modifica, le clip delle tracce video e immagine si incastrano l'una nell'altra, senza lacune e senza sovrapposizioni, nell'ordine di inizio; la prima clip della traccia resta dov'era, l'audio collegato a un video segue lo spostamento (se non si scontra con un'altra clip) e le tracce audio, testo, sottotitoli, effetti e le tracce bloccate non cambiano. Quando la attivi, ciò che c'è già sulla linea temporale viene incastrato in una volta sola, e **Annulla** torna allo stato precedente.

### Tracce

![Pulsante Aggiungi traccia aperto, con i tipi di traccia.](imagens/en/trilhas.jpg)

Le tracce sono le righe orizzontali della linea temporale. Per aggiungere una traccia, fai clic sul pulsante **Aggiungi traccia** e scegli il tipo (ogni nuova traccia, creata da te o dal programma, viene inserita in cima, sopra tutte le altre):

- **Traccia video**
- **Traccia audio**
- **Traccia immagine**
- **Traccia testo**
- **Traccia sottotitoli**
- **Traccia effetti**

In ogni traccia, nell'intestazione a sinistra, ci sono tre pulsanti:

- **Nascondi**: nasconde la traccia nell'anteprima.
- **Muto**: silenzia la traccia audio.
- **Blocca**: impedisce modifiche alla traccia, per evitare di toccare ciò che è già pronto.

Fai clic con il pulsante destro sul nome della traccia per **Rinomina traccia…** o **Rimuovi traccia**. Per cambiare l'ordine delle tracce, trascina il nome di una traccia verso l'alto o verso il basso (oppure usa **Sposta traccia in alto** e **Sposta traccia in basso** nello stesso menu). La traccia in alto appare davanti.

### Raggruppare e collegare

- **Raggruppa** (Ctrl+G): unisce più clip in modo che si muovano insieme. Usa **Separa** (Ctrl+Shift+G) per dividerle.
- **Collega audio e video**: fa sì che l'audio di un video segua il video. Usa **Scollega audio e video** per separarli.

### Velocità della clip

Fai clic con il pulsante destro sulla clip e scegli **Velocità…** per renderla più veloce o più lenta. Nella scheda **Video** delle proprietà, l'elenco delle velocità va da 0,25× (rallentatore) a 8× (accelerato).

### Attivare e disattivare le clip

![Clip disattivata sulla linea temporale, attenuata e con il simbolo ⊘.](imagens/en/ativar.jpg)

Fai clic con il pulsante destro sulla clip e scegli **Attiva/disattiva clip**. Una clip disattivata resta sulla linea temporale (attenuata e con il simbolo ⊘), ma non compare e non si sente durante la riproduzione e l'esportazione.

### Livelli di regolazione, clip composte, schermo diviso e multicamera

![Menu Progetto, con livello di regolazione, clip composta, schermo diviso e multicamera.](imagens/en/camadas.jpg)

- **Livello di regolazione** (**Progetto › Aggiungi livello di regolazione**): crea, sul cursore, una clip di 5 secondi in una traccia effetti. Gli effetti e la correzione del colore applicati a questa clip valgono per **tutte le tracce sottostanti**, per la durata della clip. Seleziona il livello e aggiungi effetti nelle schede **Effetti** e **Colore**. L'opacità del livello dosa l'effetto e le maschere limitano l'area. Allunga o sposta il livello come qualsiasi clip.
- **Clip composta** (**Progetto › Crea clip composta…** o menu contestuale): unisce le clip selezionate (con gli audio collegati) in un'unica clip, che si sposta, si taglia e riceve effetti come un tutt'uno. Le tracce e le posizioni originali vengono conservate al suo interno. **Scomponi clip composta** riporta le clip sulla linea temporale, in nuove tracce, solo con il tratto che la clip composta mostrava. L'audio della clip composta segue la velocità, la curva di velocità (Time Warp) e l'inversione della clip composta stessa, come quello di una clip normale.
- **Schermo diviso** (**Progetto › Schermo diviso**): seleziona da 2 a 4 clip video o immagine, ciascuna in una traccia diversa, e scegli un modello: **2 affiancati**, **2 in verticale**, **3 colonne**, **3 fasce**, **1 grande e 2 piccoli** o **4 in griglia**. Ogni clip (nell'ordine delle tracce, dall'alto verso il basso) viene ingrandita per coprire la propria parte del fotogramma e ritagliata nell'eccesso. Regola poi la posizione e il ritaglio nella scheda Video.
- **Multicamera** (**Progetto › Multicamera**): colloca ogni camera in una traccia video, sincronizzate (per esempio con **Sincronizza tramite audio**). Durante la riproduzione o in pausa, scegli **Camera 1** fino a **Camera 4** (Alt+1 fino ad Alt+4, con il focus sulla linea temporale) per mostrare quella camera **a partire dal cursore**: il programma taglia tutte le camere sul cursore e disattiva le altre. La camera 1 è la traccia video più alta con una clip sul cursore. L'audio non cambia.

### Colore della clip

Per identificare le clip in modo visivo, seleziona una o più clip, fai clic con il pulsante destro e scegli **Colore della clip**. Il colore viene salvato nel progetto e può essere annullato con Ctrl+Z. Scegli **Automatica (in base al tipo)** per tornare al colore predefinito (video, immagine, audio o testo).

I progetti con colori delle clip usano il formato 1.3. Le versioni precedenti del programma aprono questi progetti con un avviso e ignorano i colori.

### Marcatori

I marcatori sono promemoria sul righello del tempo, utili per annotare punti importanti, come l'inizio di una battuta.

- Posiziona il cursore e fai clic su **Aggiungi marcatore** oppure premi M.
- Fai clic con il pulsante destro sul marcatore per **Rinomina marcatore…** o **Rimuovi marcatore**.

### Zoom della linea temporale

Usa i pulsanti di zoom nella barra degli strumenti, oppure le scorciatoie:

- Ingrandire: Ctrl + tasto più (o + del tastierino numerico)
- Rimpicciolire: Ctrl + tasto meno (o - del tastierino numerico)
- Adatta alla finestra: Shift+Z

### Annullare e ripetere

- **Annulla** (Ctrl+Z) e **Ripeti** (Ctrl+Y o Ctrl+Shift+Z) tornano indietro e avanti tra le ultime azioni.
- La scheda **Cronologia**, nelle proprietà, mostra l'elenco delle azioni eseguite. Fai clic su una di esse per riportare il progetto a quel punto.

### Navigare nel video

- Spazio: avvia o mette in pausa la riproduzione.
- Frecce sinistra e destra: tornano indietro o avanzano di un fotogramma.
- Shift con le frecce: tornano indietro o avanzano di un secondo.
- Su e giù: vanno al taglio precedente e al taglio successivo.
- Home e End: vanno all'inizio e alla fine.

## Effetti visivi, testo e transizioni

Per applicare un effetto, seleziona la clip sulla linea temporale e usa le schede delle proprietà. Puoi anche usare le sezioni della libreria, come **Effetti**, **Colore** e **Transizioni**: fai doppio clic su un elemento per applicarlo sul cursore o alla clip selezionata, oppure usa il pulsante **Applica al clip selezionato**. Effetti e transizioni valgono anche per immagini, sticker e testi, e la scheda **Colore** regola i colori di immagini e sticker. Quando inserisci una clip, il pannello delle proprietà si apre da solo sulla scheda giusta: **Testo** per i testi, **Video** per video, immagini e sticker, e **Audio** per gli audio.

![Libreria di transizioni accanto al monitor e alla linea temporale.](imagens/en/transicoes.jpg)

La sezione **Effetti** della libreria mostra in miniatura gli effetti video già pronti, divisi per categoria (scegli la categoria nell'elenco sopra le miniature): **Tendenze**, **Aperture**, **Chiusure**, **Amore**, **Festa**, **Bordo**, **Evidenziazione**, **Distorsione**, **Glitch digitale**, **Sfarfallio**, **Grunge**, **Lente d'ingrandimento**, **Luce**, **Retrò**, **Tremolio**, **Slide**, **Schermo diviso**, **Timer**, **Mirino** e **Utilità** (sfocatura, nitidezza, vignettatura, chroma key e gli altri effetti di base). Ogni miniatura mostra l'effetto applicato a un fotogramma di video reale; negli effetti di movimento, come **Tremolio**, la miniatura sovrappone istanti vicini per indicare il movimento. Gli effetti sono animati secondo il tempo della clip: le **Aperture** rivelano il video all'inizio della clip, le **Chiusure** lo nascondono alla fine e il **Timer** segue la durata della clip. Dopo l'applicazione, l'effetto compare nella scheda **Effetti** delle proprietà, dove scegli lo stile, l'intensità, la velocità, il colore e altre regolazioni.

La sezione **Filtri** della libreria (accanto a **Effetti**) offre look già pronti che cambiano in un colpo solo il colore, l'atmosfera e lo stile del video o dell'immagine, senza regolare ogni parametro. Scegli la categoria nell'elenco sopra le miniature: **Base**, **In evidenza**, **Monocromatico**, **Lifestyle**, **Cinematografico**, **Retrò**, **Primavera**, **Ambienti interni**, **Notturno** e **Creativi**. Ogni miniatura mostra il filtro applicato a un fotogramma di video reale di una spiaggia. Seleziona la clip e fai doppio clic sul filtro (oppure usa **Applica al clip selezionato**). Il filtro è composto da effetti comuni (regolazioni del colore, curve, ruote dei colori, vignettatura, grana, bagliore soffuso), che compaiono nella scheda **Effetti** delle proprietà: lì puoi regolare o rimuovere ciascuno di essi.

### Scheda Video

![Scheda Video delle proprietà della clip, con la trasformazione e il 3D.](imagens/en/aba-video.jpg)

Questa scheda raccoglie le impostazioni di movimento e di tempo della clip:

- **Trasformazione**: posizione X e Y, scala, rotazione e opacità. Accanto a ogni valore c'è un pulsante ◇ che crea un keyframe. Puoi farlo anche direttamente nel monitor: con la clip selezionata sulla linea temporale, trascinala dentro il video per spostarla, trascina la maniglia rotonda sopra il riquadro per ruotarla (con Shift, a scatti di 15°) e, in immagini, sticker, video e forme, trascina un angolo per cambiarne le dimensioni. I testi si possono solo spostare e ruotare.
- **Keyframe**: un keyframe memorizza un valore in un istante specifico. Quando ci sono dei keyframe, il programma cambia il valore gradualmente tra l'uno e l'altro. Usa **Keyframe precedente** e **Keyframe successivo** per spostarti tra di essi, e **Interpolazione** per scegliere la curva: Lieve (entrata e uscita), Lineare, Accelerando, Rallentando o Mantieni (salto).
- **3D (prospettiva)**: rotazione X, rotazione Y e profondità, per dare alla clip una sensazione di profondità. Il pulsante **Ribalta scheda 3D** fa ruotare la clip come una carta. Non è un modello 3D completo.
- **Animazioni predefinite**: effetti di movimento già pronti da applicare, come entrare da sinistra, comparire con zoom, Ken Burns (zoom lento), pulsare, ruotare, oscillare, rimbalzare e comparire e scomparire.
- **Ritaglio**: taglia i bordi del video da sinistra, dall'alto, da destra e dal basso. I controlli nascondono soltanto i bordi; le dimensioni del progetto restano le stesse. Perché il video abbia davvero le dimensioni ritagliate, fai clic su **Applica ritaglio al video**: il progetto assume le dimensioni dell'area ritagliata, in pixel del video originale (una registrazione 1920×1080 senza il 25% a sinistra diventa 1440×1080), l'area ritagliata riempie il fotogramma e l'esportazione esce con queste dimensioni. Testi e altre clip la seguono. La clip non può essere ruotata né avere keyframe di posizione o scala. Ctrl+Z annulla.
- **Miscela**: modalità di miscelazione con altri livelli, come Moltiplica, Scherma, Sovrapponi, Luce soffusa, Aggiungi, Scurisci, Schiarisci e Differenza. Subito sotto, **Track Matte** usa un'altra traccia come fonte matte (maschera) della clip, per riempimenti di testo, rivelazioni di logo, transizioni luma ed effetti a livelli: scegli in **Seleziona traccia** la traccia che serve da maschera (video, immagine, testo o sottotitoli) e in **Comporre usando** la modalità, **Alpha Matte** (compare dove la traccia copre, in base alla trasparenza) o **Luma Matte** (compare dove la traccia è chiara; lo scuro scompare); **Inverti** mostra la clip dove la traccia non copre. Finché una clip usa la traccia come maschera, questa non compare da sola, e senza una clip della traccia sorgente in quell'istante la maschera è vuota.
- **Dissolvenze**: **Dissolvenza in apertura** e **Dissolvenza in uscita**, da 0 a 10 secondi, perché la clip compaia e scompaia in modo graduale.
- **Velocità**: velocità predefinite o un'altra velocità. Sotto 1×, l'opzione **Slow motion fluido** mescola i fotogrammi vicini per ridurre gli scatti. **Riproduci al contrario** mostra la clip dalla fine all'inizio, con anche l'audio collegato invertito (anche nel menu contestuale della clip; la clip riceve il simbolo ◀ sulla linea temporale). Non vale per i fermo immagine. Al contrario, il programma decodifica il tratto precedente a blocchi e usa fino a 192 MB di memoria per video; nei video lunghi, usa i proxy perché la riproduzione risulti più fluida.
  - **Slow motion per interpolazione (flusso ottico)**: sotto 1×, crea i fotogrammi intermedi seguendo il movimento, il che risulta più fluido della semplice miscelazione. Non richiede un modello, ma rende più lente la riproduzione e l'esportazione.
  - **Curva**: curva di velocità (speed ramping). Scegli **Montaggio**, **Eroe**, **Proiettile**, **Salto**, **Accelera** o **Rallenta** perché la clip acceleri e rallenti al suo interno, senza cambiare la durata né il tratto di video utilizzato. **Costante (senza curva)** torna alla normalità. Per uno slow motion che accelera e rallenta in modo graduale (Time Warp), scegli **Lenta a metà**, **Accelera alla fine** o **Impulso**, oppure seleziona **Time Warp: leviga la curva** in qualsiasi curva; il grafico sottostante è un editor della curva: l'asse orizzontale è il tempo della clip e quello verticale la velocità (da 0,1× a 10×, con la linea tratteggiata a 1×). Trascina un punto per cambiarne l'istante e la velocità; fai doppio clic in un punto vuoto per creare un punto e fai doppio clic su un punto (oppure selezionalo e usa Delete) per rimuoverlo, restando sempre almeno due punti. Con la tastiera, Tab passa da un punto all'altro e le frecce spostano il punto selezionato (con Shift, a passi più grandi). Il testo sotto il grafico mostra il punto selezionato in numeri, e un intero trascinamento vale un solo Annulla. La durata della clip sulla linea temporale non cambia. Con una curva, l'audio della clip segue la velocità (diventa più acuto quando accelera e più grave quando rallenta; l'opzione di mantenere il tono non vale con una curva). Quando dividi o rifili la clip, ogni parte conserva il pezzo giusto della curva, senza cambiare ciò che compare in ogni istante; **Unisci i tagli** riunisce di nuovo parti della stessa curva.
  - **Sfocatura di movimento**: scia di movimento quando la posizione, la scala o la rotazione sono animate con keyframe. Al 100%, la scia copre l'intervallo di un fotogramma intero.
- **Fermo immagine**, **Ripeti segmento**, **Riempi fotogramma**, **Ruota di 90°** e **Rifletti** in orizzontale e in verticale.
- **Transizione in entrata**: applica una transizione tra questa clip e la clip che la precede nella stessa traccia. Per usarla, le due clip devono essere a contatto. Scegli la transizione e la **Durata della transizione**. Se non c'è una clip a contatto prima (un'immagine, uno sticker o un testo isolato), la transizione è di entrata: comincia all'inizio della clip e la rivela sopra le tracce sottostanti.

- **Tracciamento della camera**: scegli **Testa** o **Corpo**, e una camera virtuale segue quella parte della persona. Regola:
  - **Taglio automatico (zoom)**: avvicina l'immagine al bersaglio.
  - **Segui il movimento**: quanto la camera segue il bersaglio (allo 0%, resta al centro).
  - **Scuoti**: tremolio della camera attorno al bersaglio.
  - **Sfondo sfocato**: sfoca tutto ciò che non è la persona.

  Il tracciamento usa lo stesso modello di ritaglio della persona della scheda **IA locale** (installalo in **Modelli di IA**, se non lo hai ancora). Senza il modello o senza una persona nel fotogramma, la camera resta al centro e lo sfondo non viene sfocato. L'effetto compare anche nell'elenco degli effetti applicati della scheda **Effetti**.
- **Ritocco**: ritocco del volto della persona, fotogramma per fotogramma. Fai clic su **Bellezza**, **Trucco** o **Sfoca volti** per aggiungere l'effetto alla clip; le regolazioni compaiono subito sotto.
  - **Sfoca volti**: trova il volto in ogni fotogramma e lo nasconde con **Sfocatura**, **Pixelizza** o **Barra nera**. Regola l'**Intensità** e la **Dimensione dell'area**. Funziona con un volto per fotogramma.
  - **Bellezza**: **Pelle · levigare** e **Pelle · schiarire**, **Linee di espressione** e **Borse sotto gli occhi** (attenuano queste zone), e regolazioni della forma: **Viso · assottiglia**, **Occhi · ingrandire**, **Naso · assottigliare**, **Bocca · dimensione** e **Sopracciglia · solleva** (i valori negativi fanno il contrario).
  - **Trucco**: scegli un **Look** già pronto (Naturale, Glamour, Notte o Rosato) oppure **Nessuno**, e regola ogni voce: **Ciglia**, **Ombretto**, **Eyeliner**, **Sopracciglia**, **Rossetto**, **Blush**, **Contorno**, **Luci**, **Colore degli occhi** e **Lentiggini**. Ombretto, sopracciglia, rossetto, blush e iride hanno un colore proprio. Una voce con valore superiore allo 0% usa il proprio valore e il proprio colore; con lo 0%, vale ciò che definisce il look.
  - **Accessori sul viso**: scegli un accessorio nella galleria e regola **Scala**, **Sposta in orizzontale**, **Sposta in verticale**, **Ruota** e **Opacità**. Con **Segui l'inclinazione della testa** attivo, l'accessorio ruota insieme al viso. L'effetto è 2D (posizione, dimensione e rotazione sul piano) e usa il viso più grande del fotogramma; senza viso, non compare nulla.

  Il ritocco usa il modello **Face Mesh V2**, che individua 478 punti del volto. Installalo in **Strumenti › Modelli di IA locali › Scarica modelli…** (circa 5 MB). Se il modello di ritaglio della persona è installato, aiuta a trovare la testa nel fotogramma. Senza il modello Face Mesh o senza un volto visibile, il fotogramma resta com'è. Il ritocco funziona meglio con il volto di fronte e che occupa una buona parte dell'immagine.

Le transizioni disponibili sono: Taglio netto, Dissolvenza incrociata, Dissolvenza in nero e in chiaro (fade), Zoom, Scorrimento (a sinistra, a destra, in alto e in basso), Spinta (a sinistra e a destra), Tendina (a sinistra, a destra, in alto e in basso), Cerchio, Rombo, Orologio e Veneziana.

### Effetti

![Effetti video per categoria nella libreria e scheda Effetti delle proprietà.](imagens/en/efeitos.jpg)

La scheda **Effetti** ha due parti. In alto, una griglia con una miniatura di ogni effetto, che mostra il risultato su un fotogramma di video reale: fai clic su una di esse per aggiungere l'effetto alla clip. In basso, l'elenco **Effetti applicati**, nell'ordine in cui gli effetti vengono elaborati. Ogni effetto dell'elenco ha cursori per le regolazioni e i pulsanti **Sposta in alto**, **Sposta in basso** e **Rimuovi effetto**. La freccia a sinistra del nome mostra o nasconde le regolazioni. Fai doppio clic su un cursore per tornare al valore predefinito. Nelle regolazioni del colore, una fascia colorata sotto il cursore mostra l'effetto del valore (per esempio, da blu ad arancione nella temperatura).

Effetti visivi disponibili:

- **Sfocatura**, **Nitidezza**, **Vignettatura**, **Bianco e nero**, **Seppia**, **Negativo**, **Pixelizza**, **Granuloso**, **Posterizza** e **Bagliore soffuso**.
- **Chroma key**: rimuove uno sfondo verde, blu o di un altro colore a scelta. Ha tolleranza, morbidezza della transizione, levigatura dei bordi, rimozione del riflesso del colore e l'opzione di lasciare lo sfondo trasparente o con un colore pieno.
- **Rifinisci bordi**: contrae o espande il bordo della trasparenza, lo ammorbidisce e ripulisce il colore dei bordi. Usalo dopo il chroma key o una maschera.
- **Riquadra 360°**: trasforma un video a 360° (equirettangolare, con larghezza pari al doppio dell'altezza) in una vista comune. Regola la **Direzione**, l'**Inclinazione**, la **Rotazione** e il **Campo visivo** e scegli le **Proporzioni della vista** (16:9, 9:16, 1:1, 4:3 o 4:5). Crea keyframe su questi valori perché la camera virtuale si muova nel video.
- **Correzione dell'obiettivo**: corregge la curvatura delle linee rette causata dagli obiettivi grandangolari e dalle action camera (valori negativi) o dai teleobiettivi (positivi). **Zoom per nascondere i bordi** ingrandisce l'immagine per eliminare gli angoli vuoti.
- **Riduzione del rumore video**: attenua la grana delle riprese con poca luce. **Mantieni i dettagli** conserva più texture.
- **Famiglie di effetti già pronti:** nelle gallerie della libreria, i nuovi effetti sono in otto famiglie: **Colore e immagine**, **Cinematografici**, **Illuminazione**, **Distorsione e glitch**, **Particelle e atmosfera**, **Movimento e camera**, **Composizione** e **Trasformazione visiva**. Ogni famiglia ha dei preset; quando ne applichi uno, le regolazioni compaiono nell'elenco **Effetti applicati** e possono essere modificate.
- **Colore e immagine:** **Duotone** (due colori, uno nelle ombre e uno nelle luci), **Isola colore** (solo un colore resta a colori), **Tilt-shift** (una fascia nitida e il resto sfocato, come in una miniatura) e **Messa a fuoco morbida**.
- **Effetti con stili** (ognuno ha un selettore di stile e delle regolazioni): **Cinema** (grana della pellicola, bruciatura della pellicola, anamorfico, bokeh, aberrazione cromatica), **Illuminazione** (raggi, scansione di luce, flash, impulso), **Segnale digitale** (rumore, interferenza, schermo a tubo, corruzione dei dati), **Ambiente** (polvere, nebbia, fumo, scintille, braci, glitter, foglie), **Camera** (sfocatura di movimento e di zoom, dolly zoom, camera a mano, scie, linee di velocità), **Composizione** (angoli arrotondati, riflesso nell'acqua, doppia cornice) e **Stile artistico** (cartone animato, schizzo, fumetto, contorno neon, silhouette, termocamera, ologramma, raggi X, acquerello, pittura a olio).
- Gli effetti con sorteggio (grana, scintille, rumore e altri) hanno la regolazione **Seed (cambia il sorteggio)**: con lo stesso seed il risultato è identico nel monitor e nell'esportazione, e un altro seed cambia il sorteggio. Questi effetti si animano da soli secondo il tempo della clip.
- **Visualizzatore audio**: barre (normali o speculari) o un'onda che danzano con il suono di un brano. Quando lo aggiungi, scegli il brano dalla libreria; deve essere sulla linea temporale. Regola il numero di barre, l'altezza, il colore e l'opacità. Usalo su una clip video o immagine (per esempio, uno sfondo).

Nelle schede **Effetti** e **Colore**, l'opzione **Confronta prima/dopo sul monitor** mostra, a sinistra di una linea nel monitor, il video senza effetti e senza correzione del colore, così puoi confrontare. Trascina la maniglia della linea verso destra o verso sinistra per cambiare la divisione.

**Animare una regolazione di un effetto:** accanto a ogni cursore di effetto visivo c'è un pulsante ◇ (keyframe). Posiziona il cursore sull'istante desiderato e fai clic su di esso: la regolazione diventa animata e il pulsante diventa ◆ dove c'è un keyframe. Da quel momento, muovere il cursore in un altro istante crea o aggiorna il keyframe in quel punto, e il programma cambia il valore gradualmente tra l'uno e l'altro (prima del primo e dopo l'ultimo keyframe vale il valore del keyframe più vicino). Con la regolazione animata compaiono anche i pulsanti ◀ e ▶ (vai al keyframe precedente o successivo) e ✕ (rimuovi tutta l'animazione della regolazione, mantenendo il valore dell'istante corrente). Fare clic su ◆ rimuove il keyframe dell'istante. I keyframe compaiono come rombi alla base della clip sulla linea temporale e seguono la clip quando la sposti. Quando dividi la clip, ogni parte conserva l'animazione giusta; quando rifili l'inizio, l'animazione segue il contenuto; cambiare la velocità non altera i tempi dei keyframe. Si possono animare solo i cursori degli effetti visivi (non i selettori di stile, i colori, le curve né gli effetti audio). Un file salvato con animazione degli effetti e aperto in una versione precedente del programma perde solo questa animazione.

Le schede delle opzioni già applicate alla clip hanno il bordo evidenziato. Un doppio clic su una scheda applicata disapplica l'opzione: rimuove l'effetto oppure, in un preset di colore, le regolazioni che ha creato (purché tu non le abbia modificate).

### Colore

![Pannello Colore con le regolazioni della clip selezionata.](imagens/en/cor.jpg)

La scheda **Colore** inizia con i **Preset**: Bianco e nero, Noir, Cinema, Vivido, Caldo, Freddo, Sbiadito, Retrò e Chiaro e luminoso. Fai clic su una miniatura, che mostra lo stile applicato a un fotogramma di video reale, per applicare lo stile alla clip. Il preset entra nell'elenco delle correzioni applicate come regolazioni comuni, che puoi modificare o rimuovere; **Annulla** (Ctrl+Z) annulla tutto in una volta.

Più in basso, in **Strumenti colore** (e nella sezione **Colore** della libreria), si trovano gli strumenti di correzione del colore:

- **Regolazioni colore**: esposizione, luminosità, contrasto, saturazione, temperatura, tonalità (verde o magenta), tinta, ombre e luci.
- **Bilanciamento del bianco**: indica il colore che dovrebbe essere grigio neutro, e il programma corregge la dominante.
- **Curve**: curve dei toni dell'intero video e per canale (rosso, verde e blu).
- **Ruote dei colori**: regolazione separata di ombre, mezzitoni e luci.
- **LUT 3D (.cube)**: applica una tabella di colori nel formato .cube, molto usata per dare uno stile al video. Scegli l'intensità con il cursore.
- **HSL**: regola tinta, saturazione e luminanza di ogni gamma di colore (rosso, arancione, giallo, verde, ciano, blu, viola e magenta) senza toccare le altre, per esempio solo il blu del cielo. Grigi, nero e bianco non cambiano.
- **HDR**: aspetto HDR, che recupera ombre e luci e rafforza i dettagli. Ha intensità, ombre, luci, dettagli e vividezza.
- **Visione notturna**: migliora i video girati di notte. In **Scura**, schiarisce le ombre e recupera i dettagli senza bruciare le luci; in **Illuminata**, riduce il rumore e controlla insegne e lampioni molto chiari. Ha tipo di scena, intensità, riduci rumore e proteggi luci.
- **Correggi il colore automaticamente** e **Palette di colori**: nella scheda **IA locale**, nella sezione **Colore**, il pulsante **Correggi il colore automaticamente** analizza alcuni fotogrammi della clip e aggiunge un effetto **Regolazioni colore** con esposizione, contrasto, dominante di colore e saturazione già a posto (senza modello di IA, solo su questo computer); se il colore è già equilibrato, non viene modificato nulla. Sotto, le **Palette di colori** (Bianco e nero, Cinema, Caldo, Freddo e altre) applicano uno stile con un clic. I valori restano modificabili nella scheda **Colore**, e **Annulla** (Ctrl+Z) annulla tutto.
- **Abbina colore**: uniforma il colore e il contrasto di una clip a quelli di un'altra. Seleziona la clip e usa **Abbina colore alla clip precedente** nella scheda **IA locale**: il programma confronta tre fotogrammi di ciascuna clip e crea l'effetto, con guadagno e spostamento per canale. Regola l'**Intensità** per ottenere una via di mezzo.


![Scheda IA locale, sezione Colore: Correggi il colore automaticamente, palette di colori con un clic e Abbina colore alla clip precedente.](imagens/en/ia-local-cor.jpg)

### Maschere, tracciamento e stabilizzazione

![Scheda Composizione, con maschere, tracciamento del movimento e stabilizzazione.](imagens/en/mascaras.jpg)

Queste funzioni si trovano nella scheda **Composizione**. Funzionano per video, immagini, testi ed elementi grafici.

- **Maschere**: crea una forma con **+ Rettangolo**, **+ Ellisse** o **+ Libera** (punti, con Ctrl+clic nel monitor). La maschera ritaglia ciò che appare della clip. Puoi sommare, sottrarre o fare l'intersezione di maschere, invertire la maschera e ammorbidire il contorno.
- **Pennello intelligente**: in **+ Pennello intelligente**, passa il pennello su qualsiasi oggetto nel monitor (una persona, un cappello, un'auto) e l'IA ne disegna subito la maschera. Fai clic o trascina per includere; **Alt+clic** o il tasto destro esclude ciò che è rimasto fuori. **Invio** (oppure **Accetta**, nella barra sopra il monitor) crea la maschera, **Esc** annulla e **Backspace** annulla l'ultimo punto. La maschera creata è una normale maschera libera: regola i punti, la levigatura, l'inversione e la forma chiave come nelle altre. Il fotogramma usato è quello del cursore, e spostare il cursore annulla il pennello. Se il modello di selezione intelligente (SAM 2, circa 190 MB) non è ancora installato, la sezione stessa mostra il pulsante **Installa il modello di selezione intelligente**. Tutto gira su questo computer.
- **Traccia l'oggetto nel video**: con una maschera libera selezionata, in **Traccia l'oggetto nel video** scegli la **Direzione** (dal cursore alla fine, all'inizio, oppure clip intera) e la **Modalità** (Veloce, Bilanciato o Preciso) e fai clic su **Traccia oggetto**. La maschera segue l'oggetto e riceve delle forme chiave. Per correggere, regola la forma in un fotogramma e traccia di nuovo da lì. Con la scheda video richiede circa 0,2 s per fotogramma elaborato; sul processore, circa 2 s. Il tracciamento mostra il tempo stimato prima di iniziare e si ferma da solo a uno stacco di scena (da lì in poi la maschera non viene modificata). Se l'oggetto scompare a uno stacco di scena, il tracciamento si ferma lì; **Continua nell'inquadratura successiva** porta il cursore al primo fotogramma dell'inquadratura seguente e attiva il pennello intelligente, già con un punto dove si trovava l'oggetto, perché tu segni di nuovo l'oggetto e tracci da lì. Il tempo stimato si adatta al tempo misurato nell'ultimo tracciamento, escluso il caricamento del modello.
- **Usa l'oggetto**: con una maschera selezionata, i pulsanti **Colore solo sull'oggetto**, **Sfoca lo sfondo**, **Sfondo in bianco e nero** e **Isola l'oggetto** combinano la maschera (opzioni Inverti e Maschera colore) con un effetto in un'unica modifica, e la maschera tracciata continua a valere lungo il video. Gli effetti della clip valgono solo dentro (o solo fuori) la maschera. Altri tre pulsanti: **Correggi il colore dell'oggetto** analizza solo i pixel dell'oggetto (seguendo la maschera animata) e applica a esso la correzione del colore, con un clic; **Oggetto su un livello proprio** copia l'oggetto in una nuova traccia sopra la clip, per spostarlo, ruotarlo, ingrandirlo o applicargli effetti senza toccare lo sfondo; e **Rimuovi l'oggetto** riempie l'area della maschera, in tutti i fotogrammi della clip, con lo sfondo che probabilmente c'è dietro (modello MI-GAN, installato dal pulsante che compare lì stesso; gira sulla scheda video, circa 0,04 s per fotogramma (sul processore, circa 0,5 s), e il tempo stimato compare prima di iniziare; se il tracciamento della maschera finisce prima della fine della clip, il programma avvisa. Il modello LaMa, più lento e solo sul processore, resta accettato se è già installato). Il nuovo video sostituisce quello della clip, senza la maschera, e **Annulla** torna all'originale.
- **Maschera colore (solo effetti)**: se attivata, la maschera non ritaglia la clip; limita la correzione del colore e gli effetti alla sua area (per esempio, schiarire solo il volto o sfocare solo una targa). Il bordo ammorbidito della maschera crea la transizione.
- **Forma chiave**: con il pulsante **◇ Forma chiave**, la maschera cambia forma nel tempo.
- **Tracciamento del movimento**: segna un oggetto nel monitor, fai clic su **Traccia** e il programma segue quell'oggetto. Un'altra clip può quindi **Segui** il movimento, con l'opzione **Segui**. Usa **Rilascia** per disattivare.
- **Ancora al viso**: con un testo, un'immagine, una forma o uno sticker selezionato (in una traccia sopra un video con una persona), scegli il video, il **punto del viso** (centro degli occhi, occhio sinistro o destro, naso, bocca, fronte, mento o guance; sinistro e destro sono come li vedi sullo schermo) e fai clic su **Ancora**. Il programma misura il viso una sola volta, sul tuo computer, e l'elemento inizia a seguire il punto. Regola lo **Scostamento X** e **Y**, la **Levigatura** e seleziona **Segui la scala del viso** e **Segui l'inclinazione della testa** se vuoi. La riga di stato mostra **Viso trovato** o **Nessun viso in questo fotogramma**: senza viso, l'elemento resta 0,5 s nell'ultima posizione e poi scompare, e ricompare quando il viso torna. Viene seguito solo il viso principale del fotogramma. **Ripeti analisi** misura di nuovo, **Rilascia** disattiva e **Cancella analisi** cancella anche la misura del video. Questo usa il modello dei punti del viso (lo stesso di **Video › Ritocco**); senza di esso, il pulsante **Installa il modello dei punti del viso** compare nella scheda stessa. Nulla viene inviato al cloud.
- **Stabilizzazione**: **Analizza e stabilizza** misura il movimento della camera e compensa le vibrazioni. Regola la **Morbidezza** e l'**Ingrandimento** dell'immagine. Usa **Rimuovi stabilizzazione** per annullare.


![Pennello intelligente nel monitor: il contorno dell'oggetto compare subito, con la barra Annulla punto, Accetta e Annulla fuori dal video.](imagens/en/mascaras-pincel.jpg)

![Scheda Composizione: Usa l'oggetto (Colore solo sull'oggetto, Sfoca lo sfondo, Sfondo in bianco e nero, Isola l'oggetto) e Traccia l'oggetto nel video, con direzione, modalità e tempo stimato.](imagens/en/mascaras-acompanhar.jpg)

![Scheda Composizione, sezione Maschere: **+ Pennello intelligente**, **+ Rettangolo**, **+ Ellisse** e **+ Libera**, la maschera nell'elenco e i pulsanti per modificare, creare una forma chiave e rimuovere.](imagens/en/mascaras-formas.jpg)

![Scheda Composizione: combinazione, segui, inverti, maschera colore (solo effetti), contorno morbido, ammorbidisci bordo, contrai/espandi e opacità.](imagens/en/mascaras-ajustes.jpg)

![Scheda Composizione: Tracciamento del movimento, Segui il movimento e Stabilizzazione.](imagens/en/rastreamento.jpg)

### Elementi grafici e forme

![Sezione Elementi grafici della libreria, con forme e sticker.](imagens/en/graficos.jpg)

Nella sezione **Elementi grafici** della libreria, fai doppio clic su una forma per inserirla sul cursore. Le forme disponibili sono: Rettangolo, Rettangolo arrotondato, Cerchio, Linea, Freccia, Stella, Esagono, Fumetto e Cuore. Puoi regolare il riempimento e il colore del contorno nella scheda **Composizione**.

È anche possibile importare una grafica vettoriale con il pulsante **Importa SVG…**.

In **Stickers** ci sono 14 disegni propri del programma (stella, cuore, fiamma, fulmine, piccola corona, occhiali a cuore, labbra, fumetti di parola e di pensiero, freccia, punto esclamativo, scintillio, nuvola e lacrima). Fai clic su uno sticker per inserirlo sul cursore per 4 secondi (entra anche nella libreria, nella categoria Stickers) e usa **Ancora al viso o al tracciamento…** per aprire la scheda **Composizione** con esso selezionato e fissarlo a un punto del viso o a un tracciamento.

In **Sticker** compaiono gli sticker dei pacchetti installati. Il programma include già il pacchetto **Base**, con 96 sticker: di uso comune (frecce, cerchio di evidenziazione, giusto e sbagliato, fumetti, cuore, stella, emoji, pulsanti Iscriviti e Mi piace, bollini come Novità e Offerta, tra gli altri), forme geometriche (cerchio, quadrato, rettangolo, triangolo, rombo, pentagono ed esagono), segnaposto di mappa con la sommità quadrata, rotonda, esagonale, a rombo, a stella, a cuore o a triangolo, e segnaposto di punti di interesse della città (aeroporto, stazioni di autobus, treno e metropolitana, ospedale, polizia, vigili del fuoco, scuola, museo, parco, ristorante, hotel, tra gli altri). Non può essere rimosso, ma può essere esportato. Fai clic su uno di essi per inserirlo sul cursore per 3 secondi, con il 40% della dimensione (regolabile nella scheda Video), in una traccia immagine libera (o in una nuova traccia chiamata Sticker). L'immagine entra anche nella libreria, nella categoria Sticker.

### Testi e sottotitoli

![Sezione Testi della libreria e scheda Testo del titolo selezionato.](imagens/en/textos.jpg)

### Inserire testi

Nella sezione **Testi** della libreria, fai doppio clic su un modello per inserirlo sul cursore:

- **Testo semplice**: testo in grassetto con ombra morbida.
- **Titolo**: titolo grande al centro, con entrata in zoom.
- **Barra titolo (lower third)**: nome e ruolo nell'angolo in basso a sinistra, con riquadro e barra di evidenziazione.
- **Titoli di coda scorrevoli**: elenco di crediti che sale sullo schermo durante la clip.
- **Sottotitolo**: sottotitolo nella traccia dei sottotitoli, con riquadro scuro nella parte bassa del fotogramma.

Seleziona il testo sulla linea temporale per modificarlo. La scheda **Testo** delle proprietà contiene:

- **Contenuto**: il testo. Premi Invio per andare a capo.
- **Carattere**: caratteri di Windows o caratteri aggiunti al programma con **+ Carattere** (file .ttf o .otf).
- **Grassetto**, **Corsivo** e **Sottolineato**.
- **Colori** del testo, del contorno, del riquadro di sfondo e dell'ombra. Usa il formato #RRGGBB o #AARRGGBB per definire il colore.
- **Allineamento** e **Punto di ancoraggio**.
- **Animazione di entrata** e **Animazione di uscita**: per esempio, dissolvenza, scorrimento o zoom.

La posizione, la scala, la rotazione e l'opacità del testo si trovano nella scheda **Video**.

Per riutilizzare un testo già pronto (stile, animazioni e durata), selezionalo e usa **Salva il testo selezionato come titolo…** nella sezione Testi (o nel menu contestuale della clip). Compare in **Titoli salvati**; sceglilo e fai clic su **Inserisci titolo salvato** per collocarlo sul cursore. I titoli dei pacchetti installati compaiono nello stesso elenco.

### Sottotitoli

I sottotitoli sono testi con un orario, organizzati nella traccia dei sottotitoli. Per lavorare con essi:

- **Strumenti › Importa sottotitoli (SRT/VTT)…**: porta un file di sottotitoli già pronto (SRT, VTT o ASS/SSA). I sottotitoli importati e quelli generati dall'IA entrano in una traccia di sottotitoli propria, che puoi gestire, stilizzare, allineare ed esportare a parte.
- **Strumenti › Esporta sottotitoli (SRT/VTT)…**: salva i sottotitoli del progetto come file SRT, VTT o ASS; nell'esportazione del video, il file di sottotitoli accanto può essere anche SubStation Alpha (.ass).
- **Strumenti › Editor di sottotitoli**: apre una finestra per vedere e modificare tutti i sottotitoli. Puoi aggiungere, rimuovere e modificare il testo e gli orari, andare a un sottotitolo specifico e spostarli tutti insieme, in secondi.
- **Genera sottotitoli**: crea i sottotitoli automaticamente a partire dal parlato. Vedi la sezione Intelligenza artificiale.

Quando esporti il video, puoi scegliere se salvare un file di sottotitoli accanto al video oppure disegnare i sottotitoli direttamente nel video (sottotitoli incorporati).

## Audio

### Mixer audio

Apri il mixer da **Strumenti › Mixer audio** oppure dal pulsante della barra degli strumenti. Mostra una colonna per ogni traccia audio, con:

- **Volume** (fader) e **panoramica** (sinistra e destra). Fai doppio clic sul fader o sulla panoramica per tornare al valore predefinito.
- **M** (muto): silenzia la traccia.
- **S** (solo): lascia in riproduzione solo le tracce con il solo attivo.
- Indicatori di livello, che si muovono durante la riproduzione.

### Scheda Audio della clip

![Scheda Audio della clip, con la forma d'onda, il volume e la normalizzazione.](imagens/en/aba-audio.jpg)

Seleziona una clip audio, oppure un video con audio, e usa la scheda **Audio**:

- **Forma d'onda**: in cima alla scheda compare l'audio della clip, con il cursore della linea temporale in rosso. Fai clic o trascina su di essa per andare a un altro momento dell'audio; il cursore della linea temporale e il monitor seguono.
- **Volume**: 100% è il volume originale. Con il pulsante ◇ crei un keyframe di volume. Così puoi abbassare la musica durante un parlato, per esempio.
- **Dissolvenza in apertura** e **Dissolvenza in uscita**: dissolvenze da 0 a 10 secondi, perché il suono inizi e finisca in modo graduale.
- **Normalizza loudness**: regola il volume su un obiettivo di loudness (standard EBU R128), senza superare un picco di sicurezza. Scegli l'**Obiettivo di loudness** prima di applicare.
- **Rimuovi silenzi**: taglia le parti silenziose della clip. Regola la **Soglia**, al di sotto della quale il suono è considerato silenzio, e la **Durata minima** del silenzio.
- **Battiti**: con la musica selezionata, **Segna i battiti** crea un marcatore su ogni battito e **Taglia i video sui beat** divide le clip video e immagine che suonano insieme a essa su ogni battito (per montaggi a ritmo). Regola la **Sensibilità**: più è alta, più battiti trova.
- **Attenua sotto il parlato**: con la musica selezionata, fai clic su **Attenua sotto il parlato** e il programma ne abbassa il volume nelle parti in cui c'è parlato nelle altre tracce (voce narrante, intervista). Scegli la **Riduzione** (predefinita −12 dB) e la **Transizione** (durata della discesa e della risalita). Il risultato sono keyframe di volume, che puoi regolare; **Rimuovi attenuazione** cancella questa animazione. Con il modello di rilevamento del parlato installato, il rilevamento è più preciso; senza, il programma usa il livello del suono.
- **Sincronizza tramite audio**: se hai registrato lo stesso momento con due videocamere o con un registratore audio, seleziona le due clip e fai clic su **Sincronizza**. Il programma allinea i due suoni. La clip della traccia più in alto resta ferma e l'altra viene spostata.
- **Mantieni l'intonazione alla velocità**: quando la clip viene accelerata o rallentata, la voce mantiene un'intonazione naturale.

### Effetti audio

![Effetti audio nella scheda Audio, sotto l'attenuazione e la sincronizzazione.](imagens/en/efeitos-audio.jpg)

Nella stessa scheda, in **Aggiungi effetto audio**, trovi gli effetti:

- **Equalizzatore**: bassi, medi e acuti, con taglio dei bassi.
- **Compressore**: avvicina le parti forti a quelle deboli, con soglia, rapporto, attacco, rilascio e guadagno di compensazione.
- **Riduzione del rumore**: attenua fruscii e rumori costanti, come un ventilatore o l'aria condizionata. Ha intensità e sensibilità.
- **Eco**: ripetizioni del suono con ritardo.
- **Riverbero**: simula il suono di una stanza.
- **Telefono / radio**: suono di telefono o di una vecchia radio.
- **Distorsione**: saturazione del suono.
- **Cambia voce**: voci predefinite (**Bassi**, **Acuto**, **Scoiattolo**, **Mostro** e **Robot**) oppure, in **Personalizzato**, la **Tonalità** in semitoni e l'intensità del **Robot**. La velocità non cambia.

Gli effetti vengono applicati nell'ordine in cui compaiono nell'elenco **Effetti audio applicati**.

## Intelligenza artificiale

![Scheda IA locale delle proprietà, con Sfondo e persone, Scene e Colore.](imagens/en/ia.jpg)

Le funzioni di intelligenza artificiale descritte in questa sezione funzionano solo sul tuo computer. Nessun video, audio, immagine o testo viene inviato a internet. L'IA nel cloud è una funzione a sé, facoltativa e disattivata di default: vedi **Centrale IA (IA nel cloud)**, più avanti in questa sezione.

Le funzioni si trovano nella scheda **IA locale** delle proprietà, quando selezioni una clip sulla linea temporale. I modelli locali si gestiscono in **Strumenti › Modelli di IA locali**. La scheda **IA remota** (pannello Proprietà, a destra) è quella dell'IA remota: scegli un modello tra i provider abilitati (quelli che hanno già una chiave), usa la clip selezionata sulla linea temporale (l'intero file) e i file multimediali della scheda Libreria come input, e invia. L'invio richiede il tuo consenso e compare anche nel Centro delle IA remote e nel cloud (Attività, Cronologia dei consumi, Libreria). Il risultato si rivede dentro il monitor dell'editor, con **Rivedi nel monitor**, e **Inserisci nella linea temporale** lo porta nel progetto.

### Modelli necessari

Ogni funzione usa un modello di IA. Il modello di **Rimuovi sfondo** è già incluso nel programma. Gli altri vanno installati, una sola volta, con lo strumento **Scarica modelli IA**. Quando il modello di una funzione non è installato, il pulsante è disattivato e compare il messaggio "Non disponibile — installa il modello in Strumenti › Modelli di IA.".

![Finestra Scarica modelli IA con i modelli opzionali.](imagens/en/modelos-ia.jpg)

| Funzione | Modello | Richiede l'installazione | Elabora su |
|---|---|---|---|
| Rimuovi sfondo | MODNet | No, già incluso nel programma | CPU o GPU |
| Calcola le maschere in background | MODNet | No, già incluso nel programma | CPU o GPU |
| Traccia persona | MODNet | No, già incluso nel programma | CPU o GPU |
| Genera sottotitoli | Whisper large-v3 turbo | Sì, circa 550 MB | Solo CPU |
| Isola voce | GTCRN | Sì, circa 0,5 MB | Solo CPU |
| Riduci rumore con IA | GTCRN | Sì, circa 0,5 MB | Solo CPU |
| Rimuovi segmenti senza parlato | Silero VAD 5 | Sì, circa 2,3 MB | Solo CPU |
| Rileva scene | TransNetV2 | Sì, circa 31 MB | CPU o GPU |
| Migliora immagine | Swin2SR leggero 2× | Sì, circa 8 MB | CPU o GPU |
| Ingrandisci video 4× (veloce) | Real-ESRGAN generale | Sì, circa 2 MB | CPU o GPU |
| Ingrandisci video 4× (completo) | Real-ESRGAN RRDBNet | Sì, circa 64 MB | CPU o GPU (scheda dedicata) |
| Ingrandisci video 4× (anime) | APISR | Sì, circa 6 MB | CPU o GPU |
| Ritocca (bellezza e trucco) e sfoca i volti | Face Mesh V2 | Sì, circa 5 MB | Solo CPU |
| Pennello intelligente e traccia oggetto | SAM 2.1 Tiny | Sì, circa 181 MB | CPU o GPU |
| Rimuovi oggetto | MI-GAN (LaMa) | Sì, circa 27 MB (LaMa: 198 MB) | CPU o GPU |
| Assistente virtuale (risposte in linguaggio naturale) | Phi-4-mini-instruct | Sì, circa 3,2 GB | CPU o GPU |

Il rilevamento delle scene funziona anche senza il modello TransNetV2, confrontando le immagini del video. In questo caso la precisione è minore.

Il riconoscimento del parlato (sottotitoli) usa Silero VAD per trovare le parti con parlato. Quando installi Whisper, Silero VAD viene installato insieme, in automatico.

> I modelli della tabella occupano spazio su disco e anche memoria quando vengono usati. Whisper, per esempio, richiede circa 1,5 GB di memoria libera.

### Rimuovi sfondo

![Scheda Intelligenza artificiale, con Rimuovi sfondo in alto.](imagens/en/remover-fundo.jpg)

Separa la persona dallo sfondo e rende lo sfondo trasparente, oppure lo sostituisce con qualcos'altro. Usalo nella scheda **IA locale**, con **Rimuovi sfondo con IA**. L'immagine sopra il pulsante mostra il risultato: la persona ritagliata, sulla scacchiera che indica la trasparenza.

- **Nuovo sfondo**: scegli **Trasparente**, **Colore pieno**, **Sfocatura** oppure **Immagine o video della libreria**. In quest'ultimo caso, scegli il file in **Media di sfondo**.
- **Mantieni**: lascia la persona (primo piano) oppure lo sfondo, per rimuovere la persona.
- **Regolazioni**: la soglia della maschera, la contrazione o l'espansione del bordo, la sfumatura del bordo e la sfumatura tra i fotogrammi si trovano nella scheda **Effetti**, in **Effetti applicati**. La sfumatura tra i fotogrammi riduce il tremolio del bordo da un fotogramma all'altro.

Il modello è stato addestrato soprattutto su ritratti. In scene con oggetti simili a persone, può mantenere parti dello sfondo.

Usa **Calcola le maschere in background** per elaborare prima l'intera clip. In questo modo riproduzione ed esportazione diventano più veloci. Il risultato viene conservato nella cache.

Usa **Traccia persona con IA** per creare un tracciamento della persona. Poi, nella scheda **Composizione**, puoi collegare testi o elementi grafici a essa.

### Genera sottotitoli

![Scheda IA locale, sezione Sottotitoli automatici: la lingua del parlato e il pulsante Genera sottotitoli.](imagens/en/ia-local-legendas.jpg)

Crea automaticamente i sottotitoli a partire dal parlato della clip.

1. Seleziona la clip e vai alla scheda **IA locale**.
2. In **Lingua del parlato**, scegli portoghese, inglese, spagnolo, francese, tedesco o la lingua automatica. L'elenco ha già selezionata la lingua dell'interfaccia.
3. Fai clic su **Genera sottotitoli con IA**.
4. I sottotitoli compaiono nella traccia dei sottotitoli. Rivedili nell'**Editor di sottotitoli**.

Il riconoscimento viene eseguito sul processore e richiede circa 4 minuti per un video di 10 minuti. Segui l'avanzamento nella barra di progresso della scheda.

### Isola voce e riduci rumore

![Scheda IA locale, sezione Voce: disattivare l'audio originale, isolare la voce e ridurre il rumore, con l'intensità.](imagens/en/ia-local-isolar-voz.jpg)

- **Isola voce con IA**: separa la voce dall'ambiente. Il programma crea due nuove tracce, una con la voce e una con l'ambiente.
- **Riduci rumore con IA**: attenua il rumore di fondo, con l'**Intensità della riduzione del rumore** scelta. Utile per registrazioni con fruscio o ronzio.
- **Migliora la voce**: aggiunge alla pila della clip audio riduzione del rumore, equalizzatore (taglio dei bassi e presenza) e compressore, già calibrati. I controlli **Chiarezza** e **Ricchezza** (da 0 a 100) regolano gli effetti subito, durante la riproduzione. Nessun file audio viene riscritto, e gli effetti restano modificabili nella scheda **Effetti**; **Rimuovi miglioramento** li toglie tutti insieme.
- **Scenari pronti**: **Vlog all'aperto** (più riduzione del rumore e taglio dei bassi, per vento e traffico), **Intervista di gruppo** (voci più uniformi, senza riverbero), **Voce fuori campo in ambiente interno** (voce piena e calda, con riverbero breve) e **Voce con musica di sottofondo**. Ogni scenario sceglie solo i valori di **Chiarezza**, **Ricchezza** e **Abbellimento**; poi li regoli a piacere. In **Voce con musica di sottofondo**, il programma cerca anche il parlato nella clip di voce (modello di rilevamento del parlato) e abbassa la musica che suona insieme, in un'altra traccia audio, nei tratti con parlato, come in **Attenua sotto il parlato**. Senza musica o senza il modello, viene regolata solo la voce e il programma avvisa.
- **Calibrazione e IA negli scenari**: con **Calibra in base all'audio della clip** attivo, il programma misura il suono originale (rumore di fondo, rombo dei bassi come vento e traffico, tono della voce, variazione di volume e riverbero della stanza) e regola **Chiarezza**, **Ricchezza** e **Abbellimento** su queste misure, invece di usare valori fissi; senza parlato chiaro, usa i valori dello scenario. Con **Riduci prima il rumore con l'IA**, l'audio passa una volta dalla riduzione del rumore con IA (GTCRN), in una nuova traccia (l'originale viene silenziato se la casella Disattiva l'audio originale è selezionata), e gli effetti in tempo reale vanno sul nuovo audio, senza la normale riduzione del rumore. In **Voce con musica di sottofondo**, se la musica è mescolata nella stessa traccia, il programma separa voce e ambiente con lo stesso modello, tratta la voce e abbassa l'ambiente nei tratti con parlato. Questo richiede il modello di miglioramento della voce; **Annulla** (Ctrl+Z) torna indietro di ogni passaggio.
- **Abbellisci la voce**: dà calore, brillantezza e un riverbero breve alla voce, anch'esso in tempo reale, con il controllo **Abbellimento** (da 0 a 100) e il pulsante **Rimuovi abbellimento**. La riduzione del rumore con IA (GTCRN) resta un passaggio che elabora il tratto e si applica una sola volta; il miglioramento e l'abbellimento sono effetti in tempo reale.

Queste operazioni vengono eseguite sull'audio della clip, così come suona sulla linea temporale. La casella **Disattiva l'audio originale** evita di sentire il vecchio suono insieme al nuovo.


![Scheda IA locale: Voce, Migliora la voce (scenari pronti, chiarezza e ricchezza) e Abbellisci la voce.](imagens/en/ia-local-voz.jpg)

### Rimuovi segmenti senza parlato

Trova i segmenti senza parlato e li rimuove dalla clip. Usa **Pausa minima** per definire la durata minima di pausa che verrà tagliata, poi fai clic su **Rimuovi segmenti senza parlato con IA**. Questa funzione richiede il modello Silero VAD installato; senza, il pulsante non è disponibile. Per tagliare i silenzi senza IA, usa la scheda **Audio** (**Rimuovi silenzi**).

### Rileva scene

Cerca i cambi di scena del video e crea un marcatore su ciascuno.

1. Seleziona la clip e vai alla scheda **IA locale**.
2. Regola la **Sensibilità** delle scene. Più è alta, più scene vengono trovate.
3. Seleziona **Dividi la clip a ogni scena**, se vuoi che la clip venga tagliata a ogni scena.
4. Fai clic su **Rileva scene**.

### Migliora immagine

Ingrandisce una foto 2× ricostruendo i dettagli. Seleziona l'immagine, vai alla scheda **IA locale** e fai clic su **Migliora immagine con IA**. Se il modello non è ancora installato, il pulsante **Installa il modello di miglioramento** compare nella scheda stessa. La clip passa a usare la nuova immagine. Per tornare all'originale, usa **Annulla**. Senza il modello Swin2SR, la funzione usa uno dei modelli di ingrandimento video già installati (Real-ESRGAN o APISR): le foto fino a 2 megapixel escono 4× più grandi e quelle più grandi escono 2×.

Ingrandisce 4× il tratto della clip video ricostruendo i dettagli, e genera un nuovo video (con l'audio originale) che la clip passa a usare; per tornare all'originale, usa **Annulla**. Seleziona la clip, vai alla scheda **IA locale**, sezione **Ingrandisci video (4×)**, scegli il modello e fai clic su **Ingrandisci video**. L'applicazione valuta il tuo computer (scheda video, memoria) e indica il modello più adatto, con una stima del tempo: **Real-ESRGAN veloce** va bene per i video comuni e per i computer senza scheda dedicata; **Real-ESRGAN completo** dà la migliore fedeltà nei video reali, ma richiede una scheda video dedicata; **APISR** è per anime e cartoni animati. L'opzione **Limita a 4K** riduce il risultato a 3840 × 2160 quando 4× andrebbe oltre. Il lavoro viene eseguito su questo computer, fotogramma per fotogramma, e può essere annullato.


![Scheda IA locale: Ingrandisci video (4×), con la raccomandazione del modello per il computer, il tempo stimato e il pulsante per installare il modello.](imagens/en/ia-local-ampliar.jpg)

### Annullare un'elaborazione

Mentre una funzione di IA è in esecuzione, compare una barra di progresso. Fai clic su **Annulla elaborazione IA** per interrompere.

### Assistente virtuale

Risponde ai dubbi sul programma e sul montaggio video in base a questo manuale, nella lingua del programma e senza internet. Aprilo da **Aiuto › Assistente virtuale** (Shift+F1): il pannello compare a destra dell'editor. Digita la domanda e premi Invio (Shift+Invio va a capo); senza conversazione, il pannello suggerisce alcune domande. L'assistente si apre anche dentro il Centro delle IA, con il pulsante **Assistente virtuale**.

![Assistente virtuale che risponde a una domanda, con la sezione del manuale indicata.](imagens/en/assistente.jpg)

- Oltre al manuale, l'assistente conosce le **IA dell'editor**: i provider, i modelli, che cosa fa ciascuno, i prezzi e i parametri della **Centrale IA**, e le **IA locali** (che cosa abilita ogni modello, dimensione, licenza e uso). Chiedi, per esempio, "quale modello genera video a partire da un testo e quanto costa presso ogni provider?", "quale IA locale riduce il rumore della voce?" oppure "IA locale o IA nel cloud: quale scegliere?". I valori provengono dal catalogo in uso, con la data di verifica; l'assistente non inventa prezzi che il catalogo non riporta.
- Con il modello linguistico **Phi-4-mini** installato, l'assistente scrive una risposta breve usando solo i brani del manuale che ha trovato e mostra la **Fonte nel manuale**: fai clic su di essa per aprire il manuale in quella sezione. Il pulsante di stop interrompe la risposta.
- Senza il modello, l'assistente mostra le sezioni del manuale che trattano l'argomento, con un estratto di ciascuna e il pulsante **Apri nel manuale**. L'avviso in cima al pannello installa il modello (circa 3,2 GB, scaricati una sola volta dalle fonti ufficiali) senza uscire dall'editor; **Non ora** nasconde l'avviso.
- Il modello usa la scheda video quando il **Dispositivo IA** è **GPU (DirectML)** (in **Impostazioni › Prestazioni**) oppure il processore. La prima domanda richiede qualche secondo in più, perché il modello viene caricato; alla chiusura del pannello, esce dalla memoria.
- **Nuova conversazione** cancella la conversazione. Le risposte possono contenere errori: verifica nella sezione indicata.

## Centrale IA (IA nel cloud)

Il **Centro delle IA remote e nel cloud** riunisce, in un unico posto, l'IA che gira sul tuo computer e l'IA nel cloud. Aprilo da **Strumenti › Centro delle IA remote e nel cloud**. L'IA nel cloud è **facoltativa e disattivata per impostazione predefinita**: finché non la attivi, nulla lascia il tuo computer, e l'editor e tutte le funzioni di IA descritte sopra funzionano normalmente, anche senza internet. Il pulsante **Assistente virtuale**, nell'angolo destro della fascia di schede del Centro, apre l'assistente in un pannello a destra, sopra il contenuto; risponde in base al manuale e al catalogo delle IA.

![Panoramica del Centro delle IA remote e nel cloud, con il provider, la spesa del mese e le azioni rapide.](imagens/en/central-visao-geral.jpg)

Il Centro ha nove sezioni, in schede in alto: **Panoramica**, **Libreria**, **Provider**, **Catalogo dei modelli**, **Confronto**, **Simulatore di costi**, **Cronologia dei consumi**, **Attività** e **Impostazioni IA**. Il pulsante **Torna all'editor** riporta alla finestra di montaggio. Le prossime sottosezioni spiegano ogni parte; per la procedura passo passo di un esempio completo, vedi **Esempio: video e immagine con IA remota**.

- **Che cos'è il cloud.** Provider come OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, Magnific, HeyGen, Kie.ai ed ElevenLabs offrono modelli che generano immagini, video e voci oppure scrivono testi. Per usarli ti serve un account API **del provider stesso**, con fatturazione separata: gli abbonamenti alle app di consumo (come ChatGPT Plus o Claude Pro) non danno accesso alle API.
- **Panoramica.** Mostra se il cloud è attivo o disattivato (**Attiva o disattiva il cloud**), quanti provider sono collegati e quanti accessi sono pronti, la spesa del mese rispetto al limite e le **Azioni rapide**: **Crea video**, **Crea immagine**, **Crea copione** e **Narrazione (TTS)**. Il riquadro informativo in alto si chiude con la **✕** e non ricompare. Finché non è stata inserita nessuna chiave API, le azioni rapide, il **Confronto** e il **Simulatore di costi** restano disattivati (il suggerimento "Nessun provider abilitato" lo spiega).
- **Disattivare.** Disattiva l'interruttore generale per bloccare tutto, oppure disabilita un provider. Cancellare la cronologia locale non cancella ciò che il provider ha conservato: consulta la sua politica.

### Provider, catalogo, confronto e simulatore

![Sezione Provider, con la chiave API, il saldo e lo stato di ogni provider.](imagens/en/central-provedores.jpg)

In **Provider**, scegli il provider, incolla la chiave API in **Incolla la chiave API** e fai clic su **Salva chiave**: il programma verifica la chiave presso il provider e attiva il cloud e quel provider (puoi disattivarli quando vuoi). La chiave viene conservata nell'archivio credenziali del sistema (Credential Manager su Windows, Secret Service su Linux), mai in un file di configurazione o di progetto. Se il sistema non ha un archivio credenziali, l'IA nel cloud non è disponibile; il resto del programma non cambia. **Rimuovi chiave** cancella la chiave dall'archivio. Ogni provider mostra il testo **Pronto per l'uso** con il saldo reale dell'account quando il provider lo comunica (in dollari, crediti o caratteri, a seconda del provider) oppure l'importo che rientra ancora nei tuoi limiti di costo.

Sono stati aggiunti tre provider: **Alibaba** (Model Studio, con i modelli Wan 3.0, Wan 2.7 e Wan 2.6), **BytePlus** (ModelArk, con Seedance 2.5, 2.0 e 1.0) e **Vidu** (Vidu Q3 Pro, Q3 Turbo e Q3 Pro Fast). **Alibaba** separa le risorse per regione, e la chiave API, il modello abilitato e l'indirizzo devono essere della stessa regione. Per questo la scheda di Alibaba, in **Provider**, ha il gestore delle regioni: scegli la **Regione** (Singapore, Pechino, Virginia, Tokyo, Francoforte o Hong Kong), indica il **Workspace ID** e la **Chiave API** e fai clic su **Salva e convalida**. Il programma monta da solo l'indirizzo giusto della regione (non digiti nessun indirizzo), mostra i modelli disponibili in essa, convalida la connessione e conserva la chiave solo nell'archivio del sistema, una per regione. È possibile configurare più di una regione; quando invii una richiesta, scegli a quale va. I pulsanti **?** accanto a **Regione**, **Workspace ID** e **Chiave API** spiegano ogni identificativo e dove trovarlo nella console del provider. I prezzi di Vidu e BytePlus sono stime convertite dalle tabelle ufficiali e compaiono come in attesa di convalida finché non vengono verificati con una chiave reale. Suggerimento su Alibaba: il **Workspace ID** è la prima parte dell'**API Host** che la console mostra in Workspace Management (nell'indirizzo `meu-workspace.ap-southeast-1.maas.aliyuncs.com`, è `meu-workspace`); se preferisci, incolla nel campo l'intero API Host. Non usare l'**AccessKey ID** (inizia con `LTAI`), che è un'altra credenziale. **BytePlus** ora genera anche **immagini** (Seedream 5.5, 5.0 Pro, 5.0 Flash, 5.0 Lite, 4.5 e 4.0) e **audio** (Seed-Audio 1.5: da testo ad audio, audio o immagine di riferimento e separazione delle tracce; nella separazione, tutte le tracce entrano nella libreria del progetto). **Vidu** ha iniziato a offrire video Q4 Preview, Q3, Q2, Q1 e 2.0 (anche con immagini di riferimento), **immagini** (Q2 e Q1) e **audio** (Audio 1.0, da testo ad audio ed effetti sonori con tempi). Quando **Annulli** un'attività che il provider non riesce ad annullare, l'applicazione continua a seguirla e scarica il risultato al termine (l'attività può essere addebitata); un secondo clic su **Annulla** smette di attendere. **Come usare Vidu:** l'API di Vidu è un prodotto a parte, addebitato in **crediti** acquistati in pacchetti sul sito della piattaforma (platform.vidu.com); un abbonamento al sito o all'app comune di Vidu non dà crediti API. Crea l'account, genera la **chiave API** nella console, acquista crediti e incolla la chiave nella scheda di Vidu, in **Provider**. Ogni generazione consuma crediti dell'account, e l'applicazione mostra la stima prima dell'invio. I prezzi dell'applicazione sono stime in attesa di convalida (1 credito equivale a 0,005 USD nella tabella ufficiale; i pacchetti possono costare meno per credito). Senza crediti nell'account, la generazione non viene eseguita.

![Catalogo dei modelli, con i filtri, l'elenco dei modelli e il modulo del modello scelto.](imagens/en/central-catalogo.jpg)

Il **Catalogo dei modelli** mostra ogni modello una sola volta, con i provider che lo offrono, i prezzi di ciascuno e le capacità di ogni accesso. Usa i **Filtri** (**Provider**, **Tipo di contenuto** e **Cosa fa il modello**), la ricerca **Cerca modello, funzione o descrizione…**, il filtro **Mostra** (tutti, abilitati o non abilitati) e **Ordina per**; **Cancella filtri** riporta tutto all'inizio. Ogni modello indica se è **Abilitato** o **Non abilitato**. Un accesso non ancora convalidato con una chiave reale appare come in attesa di convalida; può essere usato appena il provider ha una chiave, ma l'invio può non riuscire, e il programma te lo segnala prima che tu dia il consenso. Quando scegli un modello, il modulo accanto mostra i suoi campi (prompt, proporzioni, durata, file di riferimento…), con il pulsante **?** che spiega ogni campo e i limiti che il programma controlla prima dell'invio. Per togliere un modello dagli elenchi di utilizzo (**IA remota** nell'editor e **Anima questa immagine**) senza eliminarlo dal catalogo, apri il modello e fai clic su **Nascondi questo modello dagli elenchi**. Per rivederlo, scegli **Nascosti** nel filtro **Mostra** e fai clic su **Mostra questo modello negli elenchi**.

![Confronto dei prezzi, con il prezzo minore tra i provider di uno stesso modello.](imagens/en/central-comparador.jpg)

Il **Confronto dei prezzi** affianca i provider che offrono lo stesso modello ed evidenzia il **Prezzo minore**. Il **Simulatore di costi** stima un'operazione prima dell'invio: scegli il modello, la **Quantità** (secondi di video, immagini, caratteri…) e il numero di **× esecuzioni**, e vedi il costo stimato, insieme alla spesa del mese. In queste schermate non viene inviato nulla. I valori sono stime; l'addebito viene dal provider e può variare.

![Simulatore di costi, con la stima di una generazione di video.](imagens/en/central-simulador.jpg)

### Inviare una richiesta e il consenso

Scegli il modello nel **Catalogo dei modelli**, compila il modulo e fai clic su invia. **Consenso a ogni invio:** prima di inviare qualsiasi cosa, il programma mostra una finestra con il provider e l'indirizzo di destinazione, il modello, i file e il testo che verranno inviati, la finalità, il costo stimato e ciò che si sa sulla conservazione dei dati. Solo **Invia** autorizza, e l'autorizzazione vale solo per quell'invio: se file, modello o finalità cambiano, il programma chiede di nuovo. Non c'è mai invio automatico né sostituzione silenziosa dell'IA locale con il cloud.

![Finestra di consenso, con il provider, il modello, il testo inviato e il costo stimato.](imagens/en/central-consentimento.jpg)

- **File di ingresso.** Alcuni modelli accettano immagini, video o audio di riferimento. Nel modulo del modello, **Scegli file…** apre il selettore del sistema e **Dalla libreria** elenca i media del progetto aperto. Il programma controlla l'estensione, il tipo e il contenuto (un file rinominato viene rifiutato) e mostra, nella finestra di consenso, solo il nome, il tipo e la dimensione di ogni file, mai la cartella. Alcuni provider conservano il file inviato nel tuo account finché non viene cancellato: il programma lo cancella al termine dell'attività e, se in quel momento non c'è connessione, riprova più tardi. Finché resta lì, il file occupa lo spazio del tuo account presso il provider.
- **Budget.** In **Impostazioni IA**, imposta i limiti di costo per operazione, per giorno e per mese. Il programma blocca l'invio che supererebbe il limite e, per impostazione predefinita, anche quello a prezzo sconosciuto (**Bloccare l'invio quando il prezzo è sconosciuto**). La **Cronologia dei consumi** mostra ciò che è stato stimato e ciò che il provider ha riportato.

![Impostazioni IA, con l'interruttore generale del cloud e i limiti di costo.](imagens/en/central-configuracoes.jpg)

### Attività, Libreria e Cronologia dei consumi

La generazione di video e di immagini richiede di solito qualche minuto. In **Attività** segui lo stato di ogni richiesta (in esecuzione, completata, con errore) e, se il provider lo permette, la annulli. Quando il provider non offre l'annullamento, il programma avvisa che è stato interrotto solo il monitoraggio e che il provider può ancora completare l'operazione e addebitarla. Se la connessione cade a metà dell'invio, l'attività resta come incerta e **non viene reinviata da sola**, perché tu non paghi due volte: controlla lo stato prima di riprovare. I provider conservano i risultati per poco tempo; scarica il file appena l'attività termina. La scheda mostra le attività delle ultime 48 ore; quelle terminate da più tempo escono dalla cronologia delle attività (il consumo registrato e i file della Libreria restano). **Aggiorna** interroga i provider, **Cancella completate** e **Cancella con errori** rimuovono dalla cronologia le attività terminate o con errore (con conferma), ed **Elimina selezione** (Delete) cancella le attività scelte.

![Attività nel cloud, con un video e un'immagine completati, un'attività in esecuzione e una con errore.](imagens/en/central-tarefas.jpg)

- **Risultato.** Ogni attività completata mostra, sotto il costo, il tipo e il nome del file generato. **Inserisci nella linea delle attività** scarica il file, controlla il tipo e la dimensione e lo mette nel **Visualizzatore di test**, accanto all'elenco: un monitor e una linea delle attività (la stessa linea temporale dell'editor) di un progetto temporaneo, solo di quella pagina, che non tocca il progetto aperto e sparisce quando esci. Usalo per vedere e ascoltare ciò che l'IA ha generato prima di decidere. **Inserisci nella linea temporale** importa il file nella libreria del progetto, nella categoria **IA (cloud)** (il progetto conserva da dove proviene, ma non il testo della richiesta), e lo mette sul cursore, in una traccia libera e sbloccata (o in una traccia nuova); **Annulla** lo annulla. **Annulla** ed **Elimina** stanno affiancati, con la stessa dimensione.
- **Libreria.** Quando un'attività si completa, l'applicazione scarica da sola il risultato, una sola volta, nella cartella **Library**, dentro la cartella dei progetti configurata (il nome della cartella è sempre questo, in qualsiasi lingua), in una sottocartella per provider, che l'applicazione crea se non esistono. Il file si chiama "data ora modello tipo nome ricevuto dal provider", con la data senza barre né due punti. La Libreria è condivisa da tutti i progetti. La sezione **Libreria** (subito dopo Panoramica) elenca i risultati con una miniatura a sinistra, filtri di date, provider e **Tipo** (ogni opzione indica quanti risultati esistono), e ogni riga ha **Elimina** (cancella il file dal computer), **Inserisci nella linea della libreria** (mostra nel visualizzatore della Libreria, che ha una propria linea, separata dalla sezione Attività, senza toccare il progetto) e **Inserisci nella linea temporale** (importa nel progetto aperto e mette alla fine della sequenza).

![Libreria dei risultati delle IA, con le miniature, i filtri e i pulsanti di ogni risultato.](imagens/en/central-biblioteca.jpg)

La **Cronologia dei consumi** elenca ogni operazione con la data e l'ora, il modello, il provider, il tipo e il file, e l'importo con l'origine (stimato o comunicato dal provider). Scegli il periodo in **Da** e **A** (il mese corrente è già selezionato) e il provider; il **Totale del periodo** e il consumo di ogni provider compaiono sopra l'elenco.

![Cronologia dei consumi, con i filtri, il totale del periodo e l'elenco delle operazioni.](imagens/en/central-historico.jpg)

### IA remota nell'editor

La scheda **IA remota** del pannello Proprietà (a destra) invia richieste alle IA remote senza uscire dal montaggio. Scegli un modello tra quelli dei provider abilitati, usa come input la clip selezionata nella linea temporale (il file intero) o i file multimediali della scheda Libreria, scrivi la richiesta e invia. L'invio chiede il tuo consenso e compare anche nel Centro (Attività, Cronologia dei consumi e Libreria). Quando l'attività termina, il risultato viene scaricato, entra da solo nella libreria del progetto e viene messo nella linea temporale, e l'editor lo segnala; **Rivedi nel monitor** mostra il risultato nel monitor, e **Inserisci nella linea temporale** lo porta nel progetto. **Annulla** annulla l'inserimento.

**Anima questa immagine.** In cima alla scheda **IA remota**, la scheda **Anima questa immagine** trasforma una clip di **immagine** della linea temporale in un breve video. Seleziona la clip, scegli il **Modello di IA** (compaiono solo i modelli che animano immagini e il cui provider ha già una chiave; nei provider per regione, come Alibaba, scegli anche la **Regione**), scrivi, se vuoi, come l'immagine deve muoversi, e regola la **Durata** e la **Risoluzione** entro i limiti del modello. La schermata mostra il costo stimato (oppure **Prezzo non confermato**, quando il catalogo non riporta il prezzo) e avvisa dove verrà inviata l'immagine.

- L'invio avviene solo dopo la tua conferma nella finestra di dialogo, che mostra il provider, il modello, la destinazione, il costo stimato, la durata e la risoluzione, e avvisa che l'immagine verrà inviata al cloud. Senza conferma, nulla esce dal computer. Con il cloud disattivato o senza chiave, il pulsante è disabilitato e la schermata ne spiega il motivo e porta a **Provider**.
- L'attività continua anche se chiudi l'applicazione: alla riapertura, riappare in **Animazioni**, dove puoi **Verifica ora**, **Importa il video** o **Scarta**. Nessuna chiave né indirizzo firmato viene conservato nel progetto.
- Il video generato entra come un **nuovo file multimediale** della libreria (con l'origine registrata) e, se l'opzione è selezionata, nella linea temporale subito dopo la clip originale. L'immagine originale non viene modificata. **Annulla o smetti di attendere** annulla presso il provider quando lo permette; quando non lo permette, smette solo di seguire, e il provider può ancora completare e addebitare.
- Da qui si possono animare solo immagini. Per animare il fotogramma di un video, esporta il fotogramma come immagine e importalo.

![Scheda IA remota delle proprietà, con un modello di video scelto e la richiesta.](imagens/en/ia-remota-editor.jpg)

### Esempio: video e immagine con IA remota

Questo esempio usa due modelli di provider diversi. Prima di iniziare, attiva il cloud e salva la chiave API di ogni provider, come descritto in **Provider, catalogo, confronto e simulatore**.

1. **Video di 4 secondi con due persone che camminano sulla spiaggia (Seedance 2.0 Mini).** Nel **Catalogo dei modelli**, scegli **Seedance 2.0 Mini** e un provider con chiave (per esempio quello con il prezzo minore nel **Confronto**). Scrivi la richiesta (per esempio, "due persone che camminano insieme su una spiaggia al tramonto, onde lievi, campo largo"), scegli la risoluzione 720p, la durata di 4 secondi e, se vuoi, disattiva l'audio generato. Controlla la stima del costo (circa 0,33 USD per 4 secondi in 720p) e fai clic per inviare.
2. **Immagine di un adolescente nel bosco (Nano Banana 2).** Scegli **Nano Banana 2**, scrivi la richiesta (per esempio, "ritratto realistico di un adolescente in un bosco verde, luce morbida tra gli alberi") e invia.
3. Nella finestra di consenso, controlla il provider, il testo e il costo e fai clic su **Invia**. Segui l'avanzamento in **Attività**: il video richiede di solito uno o due minuti, e l'immagine pochi secondi.
4. Quando le attività terminano, il risultato viene scaricato nella **Libreria**. Usa **Inserisci nella linea delle attività** per vedere e ascoltare prima di decidere e **Inserisci nella linea temporale** per portarlo nel progetto.

![Fotogramma del video di esempio generato con Seedance 2.0 Mini: due persone che camminano sulla spiaggia.](imagens/en/ia-exemplo-video.jpg)

![Immagine di esempio generata con Nano Banana 2: un adolescente nel bosco.](imagens/en/ia-exemplo-imagem.jpg)

## Esportare il video

Esportare significa generare il file finale del video. Fai clic su **Esporta** nell'angolo in alto a destra della finestra, oppure usa **File › Esporta…** (scorciatoia Ctrl+E).

### Modelli di esportazione

Nell'elenco a sinistra della finestra di esportazione, scegli un modello. Ogni modello porta già la configurazione adatta a una piattaforma:

![Finestra Esporta video con i modelli di esportazione e i parametri.](imagens/en/exportacao.jpg)

- YouTube
- YouTube Shorts
- Instagram Feed
- Instagram Reels
- TikTok
- WhatsApp Status
- Condivisione WhatsApp
- Facebook Feed
- Facebook Reels
- Presentazioni
- Computer desktop e portatili
- Esportazione personalizzata

Regola i parametri e, se vuoi, fai clic su **Salva come nuovo…** per conservare la tua configurazione. I modelli personali compaiono con l'etichetta "Il mio modello" e possono essere modificati, duplicati o eliminati. I modelli predefiniti non possono essere cancellati, ma puoi usare **Ripristina predefinito** per tornare alla configurazione originale di un modello, oppure **Ripristina tutti**.

### Parametri

- **Formato del file**: MP4, MOV (QuickTime), MKV, WebM, AVI, MPEG-2 (.mpg) e GIF animata. Non tutti i formati accettano tutti i codec. Se la combinazione non è possibile, la finestra ti avvisa.
- **Codificatore**: **Automatico (scheda video, se disponibile)**, **Scheda video** oppure **Software (più compatibile)**. La modalità Software è la più sicura per i file che devono aprirsi su qualsiasi dispositivo.
- **Codec video**: H.264 (AVC), H.265 (HEVC), AV1, VP9, Apple ProRes, FFV1, QuickTime Animation, Motion JPEG, MPEG-2 o GIF. Nella maggior parte dei casi, scegli H.264.
- **Profilo**: Predefinito, High, Main o Baseline del codec. Lascia Predefinito se non sai quale scegliere.
- **Controllo del bitrate**: **Bitrate variabile (VBR)**, **Bitrate costante (CBR)** o **Qualità costante**. Con la qualità costante, usa valori tra 18 e 23, dove numeri più bassi significano qualità migliore.
- **Bitrate del video (kbps)**: più è alto, maggiori sono la qualità e la dimensione del file. Per internet, usa il valore suggerito dal modello.
- **Risoluzione**: seleziona **Usa la risoluzione del progetto** oppure indica larghezza e altezza in pixel.
- **Frequenza fotogrammi**: **Dal progetto**, oppure una delle frequenze standard (23,976, 24, 25, 29,97, 30, 50, 59,94 e 60 FPS).
- **Codec audio**, **Frequenza di campionamento** (44,1 kHz, 48 kHz o 96 kHz), **Canali** (Mono, Stereo o 5.1) e **Bitrate dell'audio (kbps)**.
- **Esporta trasparenza (canale alfa)**: mantiene lo sfondo trasparente. Usalo con ProRes 4444, QuickTime Animation, FFV1, VP9 o GIF.

### Intervallo e divisione del file

- **Intervallo**: scegli **Intera sequenza** per esportare tutto il progetto, oppure **Intervallo personalizzato** per esportare solo un tratto. Definisci **Inizio** e **Fine**, oppure usa **Inizio al cursore**.
- **Dividi in file**: divide l'esportazione in parti fino a una certa durata in secondi, oppure con un limite di dimensione in MB. Utile per le piattaforme con limite di dimensione.

### Sottotitoli nell'esportazione

In **Sottotitoli**, scegli **Nessuno**, **SubRip (.srt)** o **WebVTT (.vtt)** per salvare un file di sottotitoli accanto al video. Seleziona **Disegna i sottotitoli sul video (sottotitoli incorporati)** perché i sottotitoli restino impressi nell'immagine.

### Destinazione e avvio

1. Scegli la **Cartella di destinazione** e il **Nome del file**.
2. Seleziona **Rendering in background**, se vuoi continuare a montare mentre il video viene generato.
3. Fai clic su **Esporta** per iniziare.

### Coda di rendering

Ogni esportazione entra nella coda di rendering. Apri la coda con il pulsante **Coda di rendering** oppure da **File › Coda di rendering…**. Per ogni elemento, la coda mostra lo stato, il progresso, la velocità e il tempo rimanente:

- **In coda**: in attesa del proprio turno.
- **Rendering**: in corso.
- **Completata**: pronto. Usa **Apri file esportato** o **Mostra nella cartella**.
- **Interrotta**: può essere continuata con **Riprendi**. Alla ripresa, il programma riutilizza i blocchi già generati.
- **Non riuscito**: il messaggio ne spiega il motivo.
- **Annullata**: interrotta dall'utente.

Usa **Annulla esportazione** per fermare un elemento, **Rimuovi dalla coda** per toglierlo dall'elenco e **Cancella completate** per svuotare gli elementi già pronti.

## Salvataggio, salvataggio automatico e recupero

![Scheda Generale delle impostazioni, con il salvataggio automatico.](imagens/en/salvar.jpg)

### Salvare il progetto

- **File › Salva** (Ctrl+S): scrive le modifiche nel file del progetto.
- **File › Salva come…** (Ctrl+Shift+S): scrive una copia del progetto con un altro nome o in un'altra cartella. Il progetto assume il nome del file, che compare nel titolo della finestra.
- **File › Crea copia di backup**: crea una copia di backup del progetto nello stato attuale. Il programma conserva fino a 10 copie per ogni progetto, nella cartella dei backup dell'applicazione.

Il file del progetto ha l'estensione .med. I file multimediali originali non vengono modificati dal programma.

### Salvataggio automatico

Per impostazione predefinita, il programma salva una copia di recupero ogni 5 minuti. Puoi disattivare questa opzione, o cambiare l'intervallo, in **Strumenti › Impostazioni…**, nella scheda **Generale**.

La copia di recupero non sostituisce il file del progetto. Viene proposta solo quando il programma viene aperto dopo una chiusura imprevista, come un'interruzione di corrente o un blocco.

### Recuperare un progetto

Se il programma è stato chiuso senza salvare, quando lo riapri compare la domanda "Recupera progetto":

- **Sì**: apre il progetto con le ultime modifiche.
- **No**: apre un progetto vuoto; la copia resta conservata e viene proposta di nuovo la volta successiva.

> Si consiglia di salvare manualmente con Ctrl+S di frequente, anche con il salvataggio automatico attivo.

## Impostazioni e prestazioni

![Finestra Impostazioni, nella scheda Cache.](imagens/en/configuracoes.jpg)

Apri le impostazioni in **Strumenti › Impostazioni…** (scorciatoia Ctrl+,). Le impostazioni sono divise in quattro schede. Non viene salvato nulla finché non fai clic su **Salva**.

### Scheda Generale

- **Utente › Nome completo**: il tuo nome.
- **Lingua del sistema › Lingua**: Tedesco, Spagnolo, Francese, Inglese, Portoghese (Brasile) o Portoghese (Portogallo). Al primo avvio, il programma usa la lingua di Windows, se è una di queste, oppure l'inglese. Quando salvi, il programma si riavvia nella nuova lingua: prima chiede cosa fare con le modifiche non salvate e poi riapre il progetto, se è salvato. Anche il manuale si apre nella lingua scelta. Per aggiungere un’altra lingua, fai clic su **Installa una nuova lingua**: il programma mostra le lingue pubblicate sul sito, scarica e verifica il pacchetto scelto e inizia subito a usarlo, con il manuale nella stessa lingua.
- **Tema**: **Scuro**, **Chiaro** o **Come Windows**. Puoi anche passare da un tema all'altro con il pulsante **Tema** nella barra superiore.
- **Verifica aggiornamenti › Verifica ogni mese**: **Sì** (predefinito) o **No**. La data dell'ultima verifica compare accanto. Con **Sì**, all'apertura il programma verifica da solo se c'è una nuova versione, quando sono passati più di 30 giorni dall'ultima verifica. La richiesta invia solo la lingua dell'interfaccia e il sistema operativo; senza internet non compare nulla.
- **Apri l'ultimo progetto all'avvio**.
- **Cartelle predefinite**: la cartella dei progetti e la cartella delle esportazioni.
- **Salvataggio automatico**: attivare o disattivare la copia di recupero e definire l'intervallo.

Il nome, la lingua, il tema e la preferenza sugli aggiornamenti restano nel Registro di Windows, in `HKEY_CURRENT_USER\Software\Meu Editor de Vídeo`.

### Scheda Prestazioni

![Scheda Prestazioni, con l'hardware rilevato.](imagens/en/desempenho.jpg)

- **Hardware rilevato**: mostra il processore, la memoria, le schede video, i dischi e se la scheda video può decodificare e codificare video. Il programma indica anche i limiti del computer e un consiglio d'uso.
- **Anteprima**: la **Qualità predefinita dell'anteprima** può essere **Automatica**, **Completa**, **1/2 della risoluzione** o **1/4 della risoluzione**. Con l'opzione Automatica, il programma sceglie in base al computer e al progetto, e riduce la risoluzione durante la riproduzione se il computer non regge il ritmo. La **Memoria per i fotogrammi dell'anteprima** definisce quanto spazio usare per conservare i fotogrammi già pronti.
- **Proxy**: **Usa i proxy nell'anteprima quando disponibili** e **Genera automaticamente proxy per i video oltre 1080p**.
- **Accelerazione**: **Usa la scheda video per decodificare e codificare il video** e **Esegui il rendering della coda di esportazione in background**.
- **Intelligenza artificiale**: il **Dispositivo IA** può essere **GPU (DirectML), con ripiego sulla CPU**, oppure **Solo CPU**. Con l'opzione GPU, se la scheda o il driver non funziona, il modello viene caricato automaticamente sul processore. Il pulsante **Gestisci modelli…** apre la finestra dei modelli di IA.

### Scheda Cache

La cache conserva miniature, forme d'onda, proxy e maschere di IA, in modo che non debbano essere ricalcolati. In questa scheda vedi quanto spazio usa ogni area, definisci il **Limite della cache** in GB (predefinito 4 GB) e puoi usare **Applica subito il limite** o **Svuota cache**.

Quando il limite viene superato, gli elementi usati meno di recente vengono eliminati. I progetti e i file multimediali originali non vengono mai eliminati dalla pulizia della cache.

### Scheda Scorciatoie

Questa scheda mostra tutte le azioni del programma, raggruppate per categoria. Per cambiare una scorciatoia:

1. Fai clic sul campo della scorciatoia.
2. Premi la nuova combinazione di tasti.
3. Fai clic su **Salva**.

Se la combinazione è già usata da un'altra azione, il programma avvisa e non ti lascia salvare. Usa **Predefinito** su un'azione per tornare alla scorciatoia originale, oppure **Ripristina tutti i predefiniti** per annullare tutte le modifiche. I menu mostrano sempre la scorciatoia in uso.

## Scorciatoie da tastiera

Queste sono le scorciatoie predefinite. Puoi cambiarle in **Strumenti › Impostazioni… › Scorciatoie**, tranne quelle della registrazione dello schermo, che sono fisse.

| Azione | Scorciatoia |
|---|---|
| Nuovo progetto | Ctrl+N |
| Apri progetto | Ctrl+O |
| Salva | Ctrl+S |
| Salva come | Ctrl+Shift+S |
| Importa file multimediali | Ctrl+I |
| Esporta | Ctrl+E |
| Annulla | Ctrl+Z |
| Ripeti | Ctrl+Y o Ctrl+Shift+Z |
| Impostazioni | Ctrl+, |
| Manuale utente | F1 |
| Assistente virtuale | Shift+F1 |
| Riproduci / pausa | Spazio |
| Schermo intero | F11 (Esc o F11 per uscire) |
| Fotogramma precedente | ← |
| Fotogramma successivo | → |
| Indietro di 1 secondo | Shift+← |
| Avanti di 1 secondo | Shift+→ |
| Vai all'inizio | Home |
| Vai alla fine | End |
| Taglio precedente | ↑ |
| Taglio successivo | ↓ |
| Dividi clip sul cursore | S o Ctrl+K |
| Elimina | Delete o Backspace |
| Elimina e chiudi lo spazio | Shift+Delete |
| Copia | Ctrl+C |
| Ritaglia | Ctrl+X |
| Incolla | Ctrl+V |
| Duplica | Ctrl+D |
| Seleziona tutto | Ctrl+A |
| Raggruppa | Ctrl+G |
| Separa | Ctrl+Shift+G |
| Aggiungi marcatore | M |
| Zoom della registrazione dello schermo (attiva e disattiva) | Ctrl+Alt (un tocco) |
| Attiva/disattiva calamita | N |
| Ingrandisci la linea temporale | Ctrl++ (tasto più) |
| Riduci la linea temporale | Ctrl+- (tasto meno) |
| Adatta alla finestra | Shift+Z |
| Multicamera: camera da 1 a 4 | Alt+1 a Alt+4 |
| Interrompi la registrazione dello schermo | F10 |
| Chiudi la finestra di registrazione (senza registrazione in corso) | Esc |

## Privacy

Meu Editor de Vídeo è stato progettato per funzionare sul tuo computer:

- I tuoi video, le foto, gli audio, i testi e i progetti vengono elaborati solo sul tuo computer.
- Anche le funzioni di intelligenza artificiale girano sul tuo computer. Nessun contenuto viene inviato a internet, a meno che tu non attivi l'IA nel cloud (vedi sotto).
- Il programma non raccoglie dati di utilizzo e non invia telemetria.
- Il programma non si aggiorna da solo: verifica soltanto se c'è una nuova versione, e sei tu a decidere se installarla.

Esistono quattro eccezioni. In **Aiuto › Verifica aggiornamenti** (e ogni 30 giorni, se l'opzione è attiva), il programma interroga il proprio sito inviando solo la lingua dell'interfaccia e il sistema operativo. Quando fai clic su **Installa** nello strumento **Scarica modelli IA**, il programma scarica i file dei modelli di IA dai siti ufficiali dei loro autori, cioè gli indirizzi huggingface.co e github.com. Vengono scaricati solo i modelli scelti e nessun dato del tuo progetto viene inviato. Una volta installati, i modelli funzionano senza internet. Puoi anche installare pacchetti di modelli già scaricati, con **Installa pacchetto…**, senza usare internet. Quando apri **Installa una nuova lingua** in **Impostazioni**, il programma legge dal suo sito l’elenco delle lingue e scarica il pacchetto della lingua che scegli; non viene inviato alcun dato tuo o del tuo progetto.

La quarta eccezione è l'**IA nel cloud** della **Centrale IA**, facoltativa e disattivata per impostazione predefinita. Solo dopo che l'hai attivata, hai inserito la chiave API di un provider e confermato la finestra di consenso, il programma invia al provider scelto esattamente ciò che quella finestra ha mostrato (file, fotogrammi o testo), direttamente all'indirizzo del provider, tramite connessione sicura. Il programma non usa server intermedi e non conserva la chiave fuori dall'archivio credenziali del sistema. Ciò che il provider fa con i dati (conservazione, utilizzo) segue i suoi termini e la sua informativa sulla privacy, e la fatturazione è a carico del provider. Puoi disattivare l'IA nel cloud in qualsiasi momento.

Per vedere le licenze e i componenti di terze parti utilizzati, apri **Aiuto › Informazioni su Meu Editor de Vídeo**. Il testo completo delle licenze si trova in **Aiuto › Licenze di terze parti**.

## Risoluzione dei problemi

### La funzione di IA è "Non disponibile"

Il modello della funzione non è ancora stato installato. Vai in **Strumenti › Modelli di IA locali**, fai clic su **Scarica modelli…**, scegli i modelli e fai clic su **Installa**. Lo strumento installa prima le dipendenze, se ce ne sono. Per la funzione Rimuovi sfondo non è necessaria alcuna installazione.

### L'IA nel cloud non invia o l'attività non è riuscita

Controlla, nel **Centro delle IA remote e nel cloud**, che il cloud e il provider siano attivi, che la chiave API sia stata salvata (**Provider**, **Salva chiave**) e che il limite di costo non sia stato raggiunto (**Impostazioni IA**). In **Attività**, l'attività con errore mostra il motivo comunicato dal provider e un suggerimento per i casi più comuni, come un pagamento in sospeso o una chiave rifiutata. Senza internet, non viene addebitato nulla e l'editor continua a funzionare. Se la connessione è caduta a metà dell'invio, l'attività resta come incerta e non viene reinviata da sola: controlla lo stato prima di riprovare.

### L'installazione di un modello è stata interrotta

Apri di nuovo **Scarica modelli…** e fai clic su **Installa**. Il download riprende da dove si era fermato. Se il file scaricato è incompleto o alterato, viene scartato e scaricato di nuovo.

### L'anteprima si blocca o è lenta

- In alto nel monitor, in **Risoluzione dell'anteprima**, scegli **1/2** o **1/4**.
- Attiva l'uso dei proxy, creando proxy dei video di grandi dimensioni con **Genera proxy di montaggio (540p)**.
- Chiudi gli altri programmi pesanti mentre monti.
- In **Impostazioni › Prestazioni**, verifica che l'accelerazione con la scheda video sia attiva.

L'esportazione usa sempre la risoluzione originale, quindi un video può bloccarsi nell'anteprima ed essere comunque esportato correttamente.

### Un file multimediale risulta mancante

Il file è stato spostato, rinominato o eliminato. Usa **Progetto › Individua file multimediali mancanti…** per indicare il nuovo percorso. Per evitare il problema, usa **Includi i file multimediali nel progetto** prima di spostare il progetto.

### "Formato di file non supportato"

Il programma non legge questo formato. Converti il file in un formato comune, come MP4 (video) o MP3 e WAV (audio), con un altro programma di conversione, e importalo di nuovo.

### L'esportazione non è riuscita

- Leggi il messaggio nella coda di rendering. Indica il motivo.
- Se compare il messaggio di codec incompatibile con il formato, scegli un altro codec o un altro formato.
- Se l'errore riguarda la scheda video, scegli il codificatore **Software (più compatibile)** ed esporta di nuovo.
- Se il file non si apre su altri dispositivi, usa il modello **Computer desktop e portatili** o il formato MP4 con H.264.

### Ho perso delle modifiche dopo un blocco

Quando apri il programma, rispondi **Sì** alla domanda "Recupera progetto". Se non compare, cerca la copia di backup del progetto, che si trova nella cartella dei backup dell'applicazione, dentro `%LOCALAPPDATA%\MeuEditorDeVideo\backups`.

### Il programma non si apre o presenta errori

I registri di funzionamento (log) si trovano nella cartella `%LOCALAPPDATA%\MeuEditorDeVideo\logs`. Per aprirla, usa **Aiuto › Apri cartella dei log** (oppure premi Windows + R, incolla questo percorso e premi Invio). Quando chiedi assistenza, invia il file di registro più recente insieme al testo di **Aiuto › Informazioni di sistema…**. I registri non contengono il contenuto dei tuoi video. Su Linux, la cartella è `~/.local/share/MeuEditorDeVideo/logs`.

### Su Linux, la registrazione dello schermo non funziona

Su Linux con Wayland (l'impostazione predefinita su Ubuntu e Debian con GNOME), il sistema non permette ad altri programmi di catturare lo schermo: la registrazione dello schermo non è disponibile (con un avviso) e F10 funziona solo con il programma in primo piano. La fotocamera e il microfono continuano a funzionare. Per registrare lo schermo, esci dalla sessione e, nella schermata di accesso, scegli la sessione **Xorg** (ad esempio "Ubuntu su Xorg").

### Dubbi sulla versione installata

Apri **Aiuto › Informazioni su Meu Editor de Vídeo** per vedere la versione del programma, la licenza, le informazioni sulla privacy e l'elenco dei componenti e dei modelli di IA utilizzati. Nella stessa finestra, **Visita il nostro sito web** apre il sito di Meu Editor de Vídeo nella tua lingua e **GitHub** apre il codice sorgente. Per parlare con il supporto, usa **Aiuto › Supporto tecnico**.

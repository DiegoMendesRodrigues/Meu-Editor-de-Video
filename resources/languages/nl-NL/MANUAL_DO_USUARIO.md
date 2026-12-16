# Gebruikershandleiding — Meu Editor de Vídeo

Deze handleiding legt uit hoe je Meu Editor de Vídeo installeert, gebruikt en instelt. Ze is geschreven voor wie nog nooit video heeft bewerkt. De namen van menu's en knoppen zijn dezelfde als die op het scherm verschijnen.

Teksten in **vet** zijn namen van menu's, knoppen en opties. Het symbool › scheidt de niveaus van een menu: **Bestand › Exporteren…** betekent: open het menu Bestand en kies Exporteren.

## Nieuw in versies 1.6.0, 1.5.0 en 1.4.1

**Versie 1.6.0 (16 december 2026): lokale AI voor kleur, stem, vergroting en maskers.** De lokale AI draait op uw computer en stuurt niets naar internet; alleen het optionele AI-centrum gebruikt externe aanbieders.

- **Kleur met AI:** **Kleur automatisch corrigeren**, kleurenpaletten met één klik en **Kleur afstemmen** op het tabblad **Lokale AI › Kleur**; de beeldverbetering accepteert nu ook Real-ESRGAN- en APISR-modellen.
- **Video vergroten (4×):** vergroot het stuk van de clip met het model dat voor uw computer is gekozen (videokaart of processor), met geschatte tijd.
- **Stem:** **Stem verbeteren** en **Stem verfraaien** in realtime, kant-en-klare scenario's die zijn afgestemd op het geluid van de clip, ruisonderdrukking met AI en scheiding van stem en muziek. Het originele geluid blijft op de tijdlijn, op een gedempt spoor.
- **Slimme maskers:** het **Slim penseel** tekent het masker van het object met enkele klikken; **Object volgen** laat het masker het object in de video volgen (en stopt vanzelf bij een scènewisseling); **Object gebruiken** past kleur, vervaging of zwart-wit alleen op het object of alleen op de achtergrond toe.
- **Object verwijderen, kleur van het object en eigen laag:** met een masker vult **Object verwijderen** (MI-GAN) de ruimte met de achtergrond, corrigeert **Kleur van het object corrigeren** alleen de kleur ervan en brengt **Object op een eigen laag** het naar een spoor erboven. Het volgen kreeg **Doorgaan in de volgende opname** en een nauwkeurigere tijdschatting.
- **Meer visuele effecten:** elf nieuwe effecten in acht families (Kleur en beeld, Filmisch, Verlichting, Vervorming en glitch, Deeltjes en omgeving, Beweging en camera, Compositie en Visuele transformatie), met 59 kant-en-klare voorinstellingen in de galerijen van de bibliotheek: **Duotone**, **Kleur isoleren**, **Tilt-shift**, **Zachte focus**, **Bioscoop**, **Verlichting**, **Digitaal signaal**, **Omgeving**, **Camera**, **Compositie** en **Artistieke stijl**. De effecten met toeval hebben een **Seed**, zodat het resultaat in de monitor en bij de export gelijk is.
- **Accessoires op het gezicht:** in **Video › Retoucheren** zet het nieuwe effect **Accessoires op het gezicht** brillen, hoeden, kroon, oren, snor, baard, clownsneus en masker op het gezicht (15 2D-modellen, getekend voor het programma). Het accessoire volgt het gezicht in de video, frame voor frame.
- **Zoom bij schermopname:** tijdens de opname vergroot een tik op **Ctrl+Alt** het scherm met 25 %, verdubbelt de grootte van de cursor en laat het beeld de muis volgen; nog een tik zet alles terug. Het opnamevenster toont de sneltoetsen voordat u begint (op Windows).
- **Drie nieuwe aanbieders van externe AI:** **Alibaba** (Wan 3.0, Wan 2.7 en Wan 2.6, met een regiobeheerder), **BytePlus** (Seedance 2.5, 2.0 en 1.0) en **Vidu** (Vidu Q3 Pro, Q3 Turbo en Q3 Pro Fast). Zie het **Centrum voor externe en cloud-AI's**.
- **Object verwijderen sneller en veiliger:** het model MI-GAN (ongeveer 27 MB) vult de achtergrond op de videokaart, in ongeveer 0,04 s per frame, en het programma waarschuwt wanneer het volgen van het masker eindigt voor het einde van de clip. De **Virtuele assistent** opent ook binnen het Centrum voor AI's.
- De **Virtuele assistent** antwoordt nu ook over de AI's: aanbieders, modellen, prijzen en vergelijkingen van het Centrum voor AI en de lokale AI's.
- Een blauwe lijn scheidt de secties van de tabbladen van Eigenschappen, en de langdurige taken tonen een voortgangsmelding bovenaan het paneel.
- **Afbeeldingen en audio met BytePlus en Vidu:** naast video maken beide aanbieders nu ook afbeeldingen en audio via het AI-centrum.
- **Overzichtelijker AI-centrum:** verberg modellen die u niet gebruikt uit de lijsten, blijf een taak volgen wanneer de aanbieder het annuleren weigert en zie de factureringseenheden voluit geschreven in de simulator en de vergelijker.
- **De editor onthoudt waar u was:** het paneel Eigenschappen, de indeling, de zoom en de teksten in de AI-formulieren blijven zoals ze waren wanneer u terugkeert uit het AI-centrum.

**Versie 1.5.0 (7 december 2026): externe AI en AI in de cloud.** De grote nieuwigheid is het **Centrum voor externe en cloud-AI's**, dat de editor verbindt met externe aanbieders van kunstmatige intelligentie (OpenAI, Anthropic, fal.ai, Runware, ElevenLabs, WaveSpeedAI, Magnific, HeyGen en Kie.ai) om afbeeldingen, video en stem te genereren en teksten te schrijven, met uw eigen API-sleutel. Het staat standaard uit, en er verlaat niets uw computer zonder uw toestemming bij elke verzending. Zie de details in **Centrum voor externe en cloud-AI's**, in het gedeelte **Kunstmatige intelligentie**.

![Modelcatalogus, met de filters, de lijst met modellen en het formulier van het gekozen model.](imagens/en/central-catalogo.jpg)

- **Overzicht, Aanbieders en Modelcatalogus:** registreer de sleutel van elke aanbieder, bekijk het saldo en filter de modellen op aanbieder, soort inhoud en wat het model doet.
- **Prijsvergelijker en Kostensimulator:** schat de kosten voordat u iets verzendt.
- **Toestemming bij elke verzending, kostenlimieten en Verbruiksgeschiedenis:** u ziet wat er wordt verzonden, bepaalt hoeveel u uitgeeft en volgt het verbruik per periode en per aanbieder.
- **Taken en Testviewer:** volg de generatie, annuleer wanneer de aanbieder dat toestaat en bekijk en beluister het resultaat voordat u beslist wat u ermee doet.
- **Bibliotheek met resultaten:** elk voltooid resultaat wordt slechts één keer gedownload naar de map Library, met miniatuur, filters en knoppen om het in het project in te voegen.
- **Externe AI in de editor:** het tabblad **Externe AI** van het paneel Eigenschappen stuurt verzoeken naar de externe AI's met de geselecteerde clip en uw media, en plaatst het resultaat automatisch in de bibliotheek van het project en op de tijdlijn.
- **Lokale AI-modellen:** het menu **Hulpmiddelen › Lokale AI-modellen** beheert de modellen die op uw computer draaien en die zonder internet blijven werken.

**Versie 1.4.1 (4 december 2026).**

- Het downloaden van de AI-modellen probeert het automatisch opnieuw na een netwerkfout en legt uit wat u moet doen als het bestand offline is gehaald.
- Het spraakvenster (ondertitels en stem) gebruikt direct de taal van de interface en bevat nu Frans en Duits.
- De galerijen **Filters**, **Effecten** en **Kleur** tonen miniaturen gemaakt met echte videobeelden, en het tabblad **Lokale AI** toont het resultaat van **Achtergrond verwijderen**.
- Nog zes talen kunnen vanaf de site worden geïnstalleerd (Italiaans, Indonesisch, Turks, Tagalog, Nederlands en Deens), met de handleiding in dezelfde taal.
- Het programma draait op Windows 11 en Linux (Debian 12 of nieuwer, Ubuntu 22.04 of nieuwer), met pakketten voor Debian en Ubuntu, Fedora en Arch Linux.
- De fout bij het sluiten van de editor is verholpen, en teksten en vertalingen zijn herzien in de zes talen.

## Eerste stappen

Meu Editor de Vídeo draait op 64-bits Windows 11 en op 64-bits Linux (Debian 12 of nieuwer, Ubuntu 22.04 of nieuwer). Gebruik op Windows een van de twee installatiebestanden:

- **MeuEditorDeVideo-…-Setup.exe**: volledig installatieprogramma. Aanbevolen voor de meeste mensen.
- **MeuEditorDeVideo-…-x64.msi**: pakket voor Windows Installer, voor wie liever installeert via de standaardmethode van Windows.

Voer het bestand uit, volg de schermen en open daarna het programma via het menu Start. Je hoeft niets anders apart te installeren.

> Als Windows de melding "Windows heeft uw pc beschermd" toont, klik op "Meer info" en daarna op "Toch uitvoeren". Deze melding verschijnt bij programma's zonder digitaal certificaat.

Op **Linux** installeer je het pakket **meu-editor-de-video_…_amd64.deb** met het commando `sudo apt install ./meu-editor-de-video_…_amd64.deb`; apt installeert de benodigde bibliotheken er meteen bij. Open daarna het programma via het menu met toepassingen of met het commando `meu-editor-de-video`. Voor het voorlezen van teksten installeer je ook het pakket `espeak-ng`.

### Systeemvereisten van de computer

Dit zijn de vereisten die in de productspecificatie staan:

- **Minimaal:** 64-bits Windows 11, processor Intel Core i5 of AMD Ryzen 5, 16 GB werkgeheugen (RAM), videokaart die Direct3D ondersteunt en SSD van minstens 512 GB.
- **Aanbevolen:** 64-bits Windows 11, processor Intel Core i7 of AMD Ryzen 7, 32 GB of meer werkgeheugen (RAM), NVIDIA RTX- of AMD Radeon-videokaart met 8 GB of meer videogeheugen en NVMe-SSD van 1 TB of meer.

Een aparte videokaart is niet verplicht om het programma te laten werken, maar maakt het voorbeeld, de export en de AI-functies een stuk sneller.

Op Linux gelden hetzelfde werkgeheugen en dezelfde opslagruimte, en de AI-functies draaien op de processor.

### Bij het openen van het programma

![Venster Welkom bij Meu Editor de Vídeos, dat de eerste keer wordt getoond.](imagens/en/boas-vindas.jpg)

De eerste keer (of als een voorkeur ontbreekt of leeg is in de voorkeuren van het programma) verschijnt het venster **Welkom bij Meu Editor de Vídeos**. Vul **Volledige naam**, **Systeemtaal**, **Thema** (Licht, Donker of Het besturingssysteem volgen) en **Maandelijks controleren op nieuwe updates** (Ja of Nee) in en klik op **Voorkeuren opslaan**. Alle velden zijn verplicht en het venster sluit pas na het opslaan. Als je een andere taal kiest, start het programma opnieuw in die taal. Daarna kun je de voorkeuren wijzigen via **Hulpmiddelen › Instellingen… › Algemeen**.

Het programma opent direct het bewerkingsscherm, met een nieuw en leeg project genaamd "Zonder titel". Als er een kopie bestaat van een project dat niet goed is gesloten, vraagt het programma of je die wilt herstellen (zie het gedeelte Opslaan, automatisch opslaan en herstel).

De vijf laatst geopende projecten staan in het menu **Bestand**, gescheiden door streepjes. Klik op een project om het te openen. Als het bestand is verplaatst of verwijderd, waarschuwt het programma je en haalt het uit de lijst.

### Een project maken

![Venster Nieuw project, met het sjabloon, de naam, de map en de videoinstellingen.](imagens/en/criar.jpg)

1. Kies **Bestand › Nieuw project…**.
2. Typ een naam bij "Projectnaam".
3. Kies bij "Projectmap" de map waarin het project wordt opgeslagen (gebruik **Bladeren…** als je wilt).
4. Kies een "Projectsjabloon". De sjablonen bevatten al de aangegeven resolutie, beeldverhouding en framesnelheid. Er zijn sjablonen voor horizontale video (Full HD, 4K en cinema), verticale en vierkante video, en sjablonen voor platforms als YouTube, Instagram, TikTok, WhatsApp en Facebook.
5. Als je wilt, pas je de resolutie, beeldverhouding, framesnelheid (FPS) en het kleurprofiel handmatig aan.
6. Kies bij "Opslag van media" een optie:
   - **Media koppelen (bestanden blijven waar ze staan)**: het project bewaart alleen het pad naar de bestanden. Dit is het lichtst, maar de bestanden moeten op dezelfde plek blijven staan.
   - **Media in het project opnemen (zelfstandig .med)**: de media worden in het project gekopieerd. Gebruik dit als je het project naar een andere computer wilt meenemen.
7. Klik op **Project maken**.

### Een bestaand project openen

![Menu Bestand, met Openen… en de lijst met recente projecten.](imagens/en/abrir-existente.jpg)

Er zijn drie manieren:

- Kies **Bestand › Openen…** en selecteer het .med-bestand.
- Klik op een van de recente projecten in het menu **Bestand**.
- Dubbelklik op het .med-bestand in Verkenner. Het programma opent het project automatisch.

## Het bewerkingsscherm

Na het maken of openen van een project verschijnt het bewerkingsscherm. Het is verdeeld in gebieden:

![Bewerkingsvenster: bibliotheek, monitor, paneel Eigenschappen en tijdlijn.](imagens/en/edicao.jpg)

- **Bovenste balk** (bovenaan het venster): links de menu's **Bestand**, **Bewerken**, **Beeld**, **Project**, **Hulpmiddelen** en **Help** en de knoppen **Opslaan**, **Ongedaan maken** en **Opnieuw**; in het midden de projectnaam; rechts **Thema**, **Renderwachtrij**, **Exporteren** en de knoppen om het venster te minimaliseren, maximaliseren en sluiten. Sleep de balk om het venster te verplaatsen en dubbelklik erop om te maximaliseren of te herstellen.
- **Mediabibliotheek** (links): bovenaan staan de tabbladen Mediabibliotheek, Video's, Afbeeldingen, Audio, Grafische elementen, Teksten, Overgangen, Effecten en Kleur. Houd de muisaanwijzer boven een tabblad om de volledige naam te zien. Geïmporteerde media verschijnen in een raster, met miniatuur en duur.
- **Voorbeeld** (midden, bovenaan): toont het resultaat van de video. Bovenaan staan de resolutie van het voorbeeld, de knop Proxy en de knop **Monitor maximaliseren**, die het voorbeeld over de bibliotheek en de tijdlijn legt (het paneel Eigenschappen blijft zichtbaar; klik nogmaals om te herstellen). Onderaan staan de positiebalk (sleep naar elk gewenst punt), de knoppen afspelen, pauzeren en één beeld vooruit, het volume, het vastleggen van een beeld (slaat het huidige beeld op als PNG of JPEG, in de resolutie van het project; ook via **Bestand › Huidig beeld exporteren…**) en volledig scherm.
- **Eigenschappen** (rechts): toont de informatie en instellingen van het geselecteerde item. Het is verdeeld in tabbladen: **Project** (resolutie, framesnelheid, duur, aantal media en clips, bestand), **Media**, **Video**, **Tekst**, **Compositie**, **Lokale AI**, **Externe AI**, **Audio**, **Effecten**, **Kleur** en **Geschiedenis**. Rechtsonder staan de snelkoppelingen **Gebruikershandleiding** en **Virtuele assistent**, waarmee je met één klik de hulp opent.
- **Tijdlijn** (onderaan): hier stel je de video samen. Elke horizontale lijn is een spoor. Er staat een werkbalk net boven de tijdlijn.

> Wanneer de projectnaam de markering "● niet opgeslagen" toont, zijn er wijzigingen die nog niet zijn weggeschreven. Gebruik **Bestand › Opslaan** of Ctrl+S.

### Het paneel Eigenschappen samenvouwen en openen

![Ingeklapt paneel Eigenschappen: alleen de strook met tabbladpictogrammen, rechts.](imagens/en/painel-recolhido.jpg)

Het paneel Eigenschappen aan de rechterkant kan ingeklapt blijven: in plaats daarvan verschijnt een smalle strook met alleen de pictogrammen van de tabbladen (Project, Media, Video, Tekst, Compositie, Lokale AI, Externe AI, Audio, Effecten, Kleur, Geschiedenis) en onderaan de snelkoppelingen **Gebruikershandleiding** en **Virtuele assistent**. Het programma start zo, en met het ingeklapte paneel krijgen het voorbeeld en de tijdlijn meer ruimte.

- **Inklappen:** klik bij een geopend paneel op de knop **»** rechtsboven. (In de indelingsmodus **Video** wordt het paneel niet ingeklapt.)
- **Weer openen:** klik op de knop **«** bovenaan de strook; het paneel komt terug met de breedte die het had.
- **Direct op een tabblad openen:** klik op het pictogram van het gewenste tabblad (bijvoorbeeld **Kleur**) en het paneel opent direct daarop. **Gebruikershandleiding** en **Virtuele assistent** openen de hulp zonder het paneel uit te vouwen.

### Menu's

![Menu Hulpmiddelen geopend in de menubalk van de editor.](imagens/en/menus.jpg)

- **Bestand**: nieuw project, **nieuw op basis van sjabloon**, openen, media importeren, afbeeldingsreeks importeren, opslaan, opslaan als, reservekopie maken, exporteren, renderwachtrij, huidig beeld exporteren (PNG of JPEG) en de vijf recente projecten.
- **Bewerken**: ongedaan maken en opnieuw; alles selecteren; splitsen; **knipsels samenvoegen** (maakt een splitsing ongedaan: klik op de liniaal op het punt van het knipsel; is alleen beschikbaar wanneer beide kanten de voortzetting zijn van dezelfde media, zonder verschillende aanpassingen); bijsnijden, kopiëren, plakken op afspeelkop en dupliceren; verwijderen, verwijderen en de ruimte sluiten (alleen op het spoor van de clip) en **verwijderen en samenvoegen** (sluit de ruimte op alle sporen en behoudt de synchronisatie; vergrendelde sporen verschuiven niet en de bewerking wordt geweigerd als een clip op een ander spoor een deel van het verwijderde traject beslaat).
- **Beeld**:
  - **Indelingsmodus**: **Standaard**; **Tijdlijn** (de tijdlijn neemt de volledige breedte in beslag); **Video** (de monitor neemt de rechterhelft in, over de volledige hoogte).
  - **Afspeelkwaliteit**: Automatisch, Volledig, 1/2 of 1/4.
  - **Zoomniveau in de video**: Aanpassing (past in de monitor) of 10% tot 400%; boven de grootte van de monitor verschijnen schuifbalken.
  - **Afspelen/Pauzeren**, **Stoppen** (keert terug naar het punt waar het afspelen begon) en **Lusbereik afspelen** (herhaalt de selectie op de tijdlijn of, zonder selectie, het hele project).
  - **Liniaal**: linialen in pixels van de video boven en links van het beeld.
- **Project**: media in het project opnemen, **automatisch opnieuw kaderen**, **opslaan als sjabloon**, **aanpassingslaag**, **samengestelde clip**, **gesplitst scherm**, **multicamera** en ontbrekende media zoeken (zie [Aanpassingslagen, samengestelde clips, gesplitst scherm en multicamera](#camadas-de-ajuste-clipes-compostos-tela-dividida-e-multicamera)).
  - **Opslaan als sjabloon…** slaat een kopie op van het opgeslagen project in uw sjablonen. **Bestand › Nieuw op basis van sjabloon…** kiest een sjabloon (uw eigen of uit een pakket), vraagt waar het nieuwe project moet worden opgeslagen en opent de kopie; het sjabloon blijft intact.
  - **Automatisch opnieuw kaderen…** wijzigt het formaat van het project (9:16 voor Reels, TikTok en Shorts; 1:1; 4:5; 16:9) en positioneert elke videoclip en afbeelding opnieuw zodat het nieuwe kader wordt gevuld. Kies bij **Volgen** **Gezicht**, **Volledig lichaam** of **Midden van het kader**. Om de persoon te volgen, gebruikt het programma het model voor achtergrondverwijdering en maakt het positie-keyframes, die u later kunt aanpassen op het tabblad Video. De teksten blijven zoals ze zijn. De voortgang verschijnt op het tabblad **Lokale AI**, en alles wordt ongedaan gemaakt met één enkele Ctrl+Z.
- **Hulpmiddelen**: audiomixer, ondertitel-editor, ondertitels importeren en exporteren, **tekst-naar-spraak**, **media analyseren**, **scherm, webcam en microfoon opnemen**, **contentpakketten**, AI-modellen en instellingen.
  - **Scherm, webcam en microfoon opnemen…** neemt het bureaublad op, een webcam in een hoek van het scherm en het geluid van een microfoon, alles tegelijk, in één MP4-bestand. Met meer dan één monitor kiest u bij **Op te nemen scherm** welk scherm u opneemt (of alle). Kies daarna bij **Wat opnemen** **Hele scherm** of **Één venster**; in dit geval kiest u bij **Venster om op te nemen** een van de geopende vensters op het gekozen scherm (geminimaliseerde vensters verschijnen niet; laat het open en zichtbaar tijdens de opname). De webcam neemt een tiende van de breedte van het opgenomen scherm in beslag. Wanneer u op **Opnemen** klikt, wordt het programma geminimaliseerd en verschijnt in het midden van het scherm een aftelling 5, 4, 3, 2, 1 voordat de opname begint. Om te stoppen drukt u op **F10** (werkt met elk programma op de voorgrond); het programma verschijnt weer. De opname gaat naar de map **Opnamen** (naast het project of in Video's › Meu Editor de Vídeo), komt in de bibliotheek (categorie Opnamen) en, als de optie is aangevinkt, op de tijdlijn bij de afspeelkop. Zonder het scherm wordt alleen de webcam opgenomen. Op Linux met Wayland kan het scherm niet worden opgenomen en werkt F10 alleen wanneer het programma op de voorgrond staat. **Zoom tijdens de opname (Windows):** tik tijdens de opname één keer op **Ctrl+Alt** (de twee toetsen samen, zonder andere toets) om het scherm met 25 % te vergroten: de cursor wordt twee keer zo groot, blijft in het midden van het vergrote beeld en het beeld volgt de muis. Nog een tik zet alles terug. De zoom komt in het opgenomen bestand. De toetsen worden in het venster getoond voordat u opneemt en kunnen worden gewijzigd in **Instellingen › Sneltoetsen**.
  - **Contentpakketten…** installeert, exporteert en verwijdert pakketten met stickers, titels en projectsjablonen (.medpack-bestanden). Een pakket is een ZIP met de mappen `figurinhas` (PNG, GIF, WebP, JPEG of SVG), `titulos` (.medtitle) en `modelos` (.med) en optioneel een `pacote.json` met de naam (bijvoorbeeld `{"nome": "Festa Junina"}`). De items die u zelf opslaat, komen in het pakket **Mijn items**; gebruik **Exporteren…** om het te delen.
  - **Tekst-naar-spraak…** zet een tekst om in voice-over met de stemmen die op de computer zijn geïnstalleerd, zonder internet. Typ de tekst, kies de **Stem** en de **Snelheid** en klik op **Genereren en invoegen**: het geluid gaat naar de bibliotheek (categorie Voice-over) en komt op de positie van de afspeelkop, op het eerste vrije audiospoor of op een nieuw spoor genaamd Voice-over. Voor meer stemmen, zoals die in het Portugees, installeert u ze via **Instellingen van Windows › Tijd en taal › Spraak**. Op Linux gebruikt de voice-over espeak-ng (installeer het pakket `espeak-ng`).
  - **Media analyseren** geeft labels aan alle media in de bibliotheek: type, oriëntatie (liggend, staand, vierkant), resolutie (HD, Full HD, 4K), duur (kort, lang) en geluid. Met de geïnstalleerde modellen ook **spraak** of **geen spraak**, het aantal **scènes** en **persoon** of **geen personen**. De labels verschijnen wanneer u met de muis over de media gaat, en het vak **Zoeken…** van de bibliotheek zoekt er ook in.
- **Help**: **Gebruikershandleiding** (F1), **Virtuele assistent** (Shift+F1), **Toetsenbordsneltoetsen…**, **Systeeminformatie…**, **Logmap openen**, **Licenties van derden**, **Over Meu Editor de Vídeo**, **Technische ondersteuning** (opent de supportpagina in de browser, in de taal van het programma), **Controleren op updates** (controleert via internet of de gepubliceerde versie gelijk is aan de geïnstalleerde en toont, naargelang die gelijk of verschillend is, "U hebt de nieuwste versie!" of het venster **Nieuwe versie beschikbaar**, met de versie, de talen, de ondersteunde systemen, de auteur en de links om te downloaden in de Microsoft Store en op de site AplicativosIA.Online; wanneer u op **Sluit dit venster** klikt, wordt de datum van de controle opgeslagen). In **Over Meu Editor de Vídeo** opent het LinkedIn-icoon het profiel van de auteur in de browser. Daar staan ook de links **Bezoek onze website** (de website van het programma, in de taal van de interface) en **Bezoek de GitHub-pagina van Meu Editor de Vídeo** (de broncode).

De **Gebruikershandleiding** opent deze handleiding in het programma, zonder internet. De lijst links leidt naar elk onderwerp en met Ctrl+F zoekt u een woord. Het venster kan open blijven terwijl u bewerkt.

**Toetsenbordsneltoetsen…** toont de sneltoetsen in gebruik, ook de sneltoetsen die u hebt gewijzigd. **Systeeminformatie…** toont de versie, Windows, de processor, het geheugen, de videokaart, de AI-modellen en de mappen van het programma; met de knop **Kopiëren** gaat alles naar het klembord, handig wanneer u om hulp vraagt.

## Media importeren

Importeren betekent de bestanden die u gaat gebruiken naar het project halen, zoals video's, foto's, muziek en opnamen. De originele bestanden worden niet gewijzigd.

### Geaccepteerde formaten

![Mediabibliotheek met de resolutie en het aantal frames per seconde van elk bestand.](imagens/en/formatos.jpg)

- **Video**: MP4, M4V, MOV, MKV, WebM, AVI, WMV, FLV, MPG en MPEG, M2TS, MTS, TS, 3GP, OGV, MXF en VOB.
- **Audio**: MP3, WAV, AAC, M4A, FLAC, OGG, OGA, Opus, WMA, AIFF, AIF, AC3 en AMR.
- **Afbeelding**: JPG en JPEG, PNG, BMP, TIF en TIFF, WebP, TGA, JFIF en SVG.
- **Geanimeerde GIF**: GIF.
- **Afbeeldingsreeks**: een reeks genummerde foto's, zoals foto_0001.png, foto_0002.png enzovoort.

Bestanden in andere formaten worden geweigerd, met het bericht "Niet-ondersteund bestandsformaat.".

### Importeren

![Editor met de mediabibliotheek en de knop Media importeren.](imagens/en/importar.jpg)

1. Klik op **Media importeren** in het paneel van de bibliotheek, of gebruik **Bestand › Media importeren…** (sneltoets Ctrl+I).
2. Kies een of meer bestanden en bevestig.
3. Volg de voortgang. Het bericht "Importeren 3 van 10" toont hoeveel bestanden al zijn gelezen.

U kunt bestanden of mappen ook vanuit Verkenner slepen en op de mediabibliotheek loslaten. Wanneer het bestand boven het juiste gebied is, verschijnt de aanduiding "Loslaten om te importeren".

Gebruik voor een afbeeldingsreeks **Bestand › Afbeeldingsreeks importeren…**. Het programma herkent de nummering automatisch.

Elke geïmporteerde media krijgt een miniatuur. Wanneer u een media selecteert, toont het tabblad **Media** van de eigenschappen de duur, resolutie, het aantal frames per seconde en andere gegevens van het bestand.

### De bibliotheek ordenen

![Contextmenu van een media in de bibliotheek.](imagens/en/organizar.jpg)

- Gebruik het vak **Zoeken…** om een media te vinden op naam, categorie of de labels die zijn gemaakt in **Hulpmiddelen › Media analyseren** (bijvoorbeeld "spraak", "persoon" of "staand").
- Klik met de rechtermuisknop op een media om **Hernoemen…**, **Categorie instellen…**, **Categorie verwijderen**, **Aan tijdlijn toevoegen** of **Uit het project verwijderen** te kiezen.
- Een media uit het project verwijderen wist het bestand niet van de computer.

### Ontbrekende media

![Melding van niet-gevonden media, met de knoppen Zoeken… en Zoeken in map….](imagens/en/ausente.jpg)

Als een bestand is verplaatst, hernoemd of verwijderd, toont het project de melding "Sommige mediabestanden van het project zijn niet gevonden" bij het openen. De melding verschijnt ook in de statusbalk als "Ontbrekende media", met het aantal getroffen media. Om dit op te lossen:

1. Klik op **Zoeken…** om het bestand aan te wijzen, of op **Zoeken in map…** zodat het programma zoekt in de mappen en submappen die u kiest.
2. Als u nu niet wilt zoeken, klik op **Doorgaan zonder de media**. De fragmenten worden als ontbrekend gemarkeerd en kunnen later worden gezocht.

U kunt dit venster op elk moment openen via **Project › Ontbrekende media zoeken…**. Bij een project dat van internet is gedownload, zoekt het programma geen media of LUT's die op een andere computer in het netwerk staan, omdat alleen al die computer raadplegen de toegangsgegevens van Windows naar die computer zou sturen: deze media verschijnen als ontbrekend en de LUT's worden uitgeschakeld. Als u de bron van het project vertrouwt, zoek dan de media in dit venster en activeer de LUT's in het paneel **Eigenschappen**.

Om dit probleem te voorkomen wanneer u het project naar een andere computer brengt, gebruikt u **Project › Media in het project opnemen…**. Dit kopieert de media naar het projectbestand.

### Proxy's (lichte versies voor bewerking)

Een proxy is een lichte kopie van een grote video, in 540p, die alleen voor het voorbeeld wordt gebruikt zodat de voorvertoning vloeiender is. De export gebruikt altijd het originele bestand.

- Om een proxy te maken, klikt u met de rechtermuisknop op de video in de bibliotheek en kiest u **Bewerkingsproxy genereren (540p)**.
- Om een proxy te wissen, kiest u **Proxy verwijderen**.
- Op de monitor schakelt de optie **Proxy's in het voorbeeld gebruiken wanneer beschikbaar** het gebruik van de proxy's in of uit.
- In **Hulpmiddelen › Instellingen…** kunt u vragen dat proxy's automatisch worden gegenereerd voor video's boven 1080p.

## Bewerken op de tijdlijn

De tijdlijn is de plek waar de video van links naar rechts wordt opgebouwd. De **afspeelkop** (een verticale lijn) toont het moment dat in het voorbeeld wordt bekeken. De mediastukken die op de sporen worden geplaatst, heten clips.

### Media op de tijdlijn plaatsen

![Videoclips, audioclips en tekst op de sporen van de tijdlijn.](imagens/en/colocar.jpg)

- Sleep een media uit de bibliotheek naar een spoor.
- Of selecteer de media in de bibliotheek en klik op **Aan tijdlijn toevoegen** in de werkbalk. Afbeeldingen en audio komen op de positie van de afspeelkop terecht: de afbeelding gaat naar een vrij afbeeldingsspoor, anders naar een leeg videospoor; de audio gaat naar een vrij audiospoor op dat stuk. Als geen daarvan past, maakt het programma een nieuw spoor.

### Verplaatsen, bijsnijden en splitsen

![Contextmenu van een clip, met Splitsen, Snelheid… en Verwijderen en ruimte sluiten.](imagens/en/mover.jpg)

- **Verplaatsen**: sleep de clip naar een andere plek op het spoor of naar een ander spoor van hetzelfde type.
- **Begin of einde bijsnijden**: sleep de rand van de clip om het gebruikte stuk korter of langer te maken.
- **Splitsen**: zet de afspeelkop op het gewenste punt en klik op **Splitsen** in de werkbalk, of druk op S. De clip wordt op dat punt in twee delen geknipt.
- **Knipsels samenvoegen** (menu Bewerken): voegt de twee delen van een gesplitste clip weer samen. Zet de afspeelkop op het knippunt; dit werkt alleen als de twee delen de voortzetting van dezelfde media zijn, zonder verschillende instellingen.
- **Verwijderen**: selecteer de clip en druk op Delete. Je kunt ook de knop **Selectie verwijderen** gebruiken.
- **Verwijderen en ruimte sluiten**: wist de clip en schuift de volgende clips op om de leegte op te vullen. Gebruik Shift+Delete.
- **Bijsnijden en zoomen**: selecteer een videoclip of afbeelding en klik op de bijsnijdknop in de werkbalk van de tijdlijn. Sleep in het venster dat opent over het beeld om het gebied af te bakenen dat in de video moet blijven: sleep binnen het gebied om het te verplaatsen, gebruik de handgrepen van de hoeken en randen om het formaat te wijzigen, of sleep buiten het gebied om een ander gebied te tekenen. De tijdbalk loopt door de clip om een referentieframe te kiezen. Kies bij **Beeldverhouding** **Vrij**, de beeldverhouding van het project, de oorspronkelijke of een vaste (16:9, 9:16, 1:1, 4:3, 3:4, 4:5); bij een vaste beeldverhouding passen alleen de hoeken het formaat aan. **Grootte** toont het gebied in pixels van de video. Als je op **Toepassen** klikt, wordt het afgebakende gebied vergroot tot het hele beeld en gecentreerd; als de beeldverhouding afwijkt van die van het project, blijven er zwarte balken over. De draaiing en de keyframes van positie en schaal van de clip worden verwijderd; de grootte van het project verandert niet. **Herstellen** keert terug naar het volledige beeld. Ctrl+Z maakt ongedaan.
- **Eenvoudige tekst toevoegen**: de knop **T** in de werkbalk van de tijdlijn maakt een eenvoudige tekst op de positie van de afspeelkop en opent meteen het tabblad **Tekst** van de eigenschappen, zodat je kunt typen en opmaken.
- **Tekenhulpmiddelen**: de vormknop opent een menu met **Rechthoek**, **Pijl**, **Ellips**, **Driehoek**, **Lijn** en **Veelhoek**. De gekozen vorm komt op de positie van de afspeelkop, met 5 seconden, op een vrij Graphics-spoor, en het tabblad **Video** van de eigenschappen opent zodat je grootte, kleur en omtrek kunt aanpassen.
- **Kopiëren, knippen, plakken en dupliceren**: gebruik Ctrl+C, Ctrl+X, Ctrl+V en Ctrl+D. Bij het plakken gaat de clip naar de positie van de afspeelkop.

### Magneet en cascadebewerking

![Werkbalk van de tijdlijn, met de uitlijnmagneet ingeschakeld.](imagens/en/ima.jpg)

- **Uitlijnmagneet** (toets N): als die is ingeschakeld, "plakt" de clip aan de randen van andere clips en aan de afspeelkop, wat het makkelijker maakt om delen aan elkaar te passen zonder gaten. De knop staat in de werkbalk.
- **Cascadebewerking (ripple)**: als die is ingeschakeld, schuift het verplaatsen of bijsnijden van een clip de volgende clips op, zonder gaten achter te laten. De **magnetische tijdlijn** (knop naast de ripple) gaat verder: na elke bewerking sluiten de clips op de video- en afbeeldingssporen op elkaar aan, zonder gaten en zonder overlappingen, in volgorde van begin; de eerste clip van het spoor blijft waar hij was, de audio die aan een video is gekoppeld volgt de verschuiving (als die niet botst met een andere clip) en audio-, tekst-, ondertitel-, effectsporen en vergrendelde sporen veranderen niet. Bij het inschakelen wordt wat al op de tijdlijn staat in één keer aaneengesloten, en **Ongedaan maken** brengt de vorige toestand terug.

### Sporen

![Knop Spoor toevoegen geopend, met de soorten sporen.](imagens/en/trilhas.jpg)

De sporen zijn de horizontale lijnen van de tijdlijn. Klik om een spoor toe te voegen op de knop **Spoor toevoegen** en kies het type (elk nieuw spoor, door jou of door het programma gemaakt, komt bovenaan, boven alle andere):

- **Videospoor**
- **Audiospoor**
- **Beeldspoor**
- **Tekstspoor**
- **Ondertitelspoor**
- **Effectspoor**

In elk spoor staan links in de kop drie knoppen:

- **Verbergen**: verbergt het spoor in het voorbeeld.
- **Dempen**: dempt het audiospoor.
- **Vergrendelen**: voorkomt wijzigingen in het spoor, zodat je niet aan wat al klaar is komt.

Klik met de rechtermuisknop op de naam van het spoor voor **Spoor hernoemen…** of **Spoor verwijderen**. Om de volgorde van de sporen te wijzigen, sleep je de naam van een spoor omhoog of omlaag (of gebruik **Spoor omhoog verplaatsen** en **Spoor omlaag verplaatsen** in hetzelfde menu). Het spoor bovenaan staat voorop.

### Groeperen en koppelen

- **Groeperen** (Ctrl+G): voegt meerdere clips samen zodat ze samen bewegen. Gebruik **Groepering opheffen** (Ctrl+Shift+G) om ze weer te scheiden.
- **Audio en video koppelen**: zorgt dat de audio van een video de video volgt. Gebruik **Audio en video ontkoppelen** om ze te scheiden.

### Clipsnelheid

Klik met de rechtermuisknop op de clip en kies **Snelheid…** om hem sneller of langzamer te maken. Op het tabblad **Video** van de eigenschappen loopt de lijst met snelheden van 0,25× (slowmotion) tot 8× (versneld).

### Clips in- en uitschakelen

![Uitgeschakelde clip op de tijdlijn, vervaagd en met het symbool ⊘.](imagens/en/ativar.jpg)

Klik met de rechtermuisknop op de clip en kies **Clip in-/uitschakelen**. Een uitgeschakelde clip blijft op de tijdlijn (vervaagd en met het symbool ⊘), maar is tijdens het afspelen en bij de export niet zichtbaar en niet hoorbaar.

### Aanpassingslagen, samengestelde clips, gesplitst scherm en multicamera

![Menu Project, met aanpassingslaag, samengestelde clip, gesplitst scherm en multicamera.](imagens/en/camadas.jpg)

- **Aanpassingslaag** (**Project › Aanpassingslaag toevoegen**): maakt op de afspeelkop een clip van 5 seconden op een effectspoor. De effecten en de kleurcorrectie die je erop zet, gelden voor **alle sporen eronder**, gedurende de duur van de clip. Selecteer de laag en voeg effecten toe op de tabbladen **Effecten** en **Kleur**. De dekking van de laag bepaalt de sterkte van het effect en de maskers beperken het gebied. Rek de laag uit of verplaats hem zoals elke andere clip.
- **Samengestelde clip** (**Project › Samengestelde clip maken…** of het contextmenu): voegt de geselecteerde clips (met hun gekoppelde audio) samen tot één clip, die als één geheel wordt verplaatst, bijgesneden en voorzien van effecten. De oorspronkelijke sporen en posities worden erin bewaard. **Samengestelde clip ongedaan maken** zet de clips terug op de tijdlijn, op nieuwe sporen, en alleen met het stuk dat de samengestelde clip toonde. Het geluid van de samengestelde clip volgt de snelheid, de snelheidscurve (Time Warp) en de omkering van de samengestelde clip zelf, zoals bij een gewone clip.
- **Gesplitst scherm** (**Project › Gesplitst scherm**): selecteer 2 tot 4 video- of afbeeldingsclips, elk op een ander spoor, en kies een sjabloon: **2 naast elkaar**, **2 onder elkaar**, **3 kolommen**, **3 stroken**, **1 groot en 2 kleine** of **4 in een raster**. Elke clip (in de volgorde van de sporen, van boven naar beneden) wordt vergroot tot zijn deel van het beeld en wat erbuiten valt, wordt bijgesneden. Pas daarna de positie en de bijsnijding aan op het tabblad Video.
- **Multicamera** (**Project › Multicamera**): zet elke camera op een videospoor, gesynchroniseerd (bijvoorbeeld met **Synchroniseren op audio**). Kies tijdens het afspelen of wanneer het stilstaat **Camera 1** tot **Camera 4** (Alt+1 tot Alt+4, met de focus op de tijdlijn) om die camera te tonen **vanaf de afspeelkop**: het programma snijdt alle camera's op de afspeelkop en schakelt de andere uit. Camera 1 is het hoogste videospoor met een clip op de afspeelkop. Het geluid verandert niet.

### Clipkleur

Om clips visueel te herkennen, selecteer je een of meer clips, klik je met de rechtermuisknop en kies je **Clipkleur**. De kleur wordt in het project opgeslagen en kan met Ctrl+Z ongedaan worden gemaakt. Kies **Automatisch (op basis van type)** om terug te keren naar de standaardkleur (video, afbeelding, audio of tekst).

Projecten met clipkleuren gebruiken het formaat 1.3. Oudere versies van het programma openen deze projecten met een waarschuwing en negeren de kleuren.

### Markeringen

Markeringen zijn herinneringen op de tijdliniaal, handig om belangrijke punten aan te geven, zoals het begin van een spraak.

- Zet de afspeelkop en klik op **Markering toevoegen** of druk op M.
- Klik met de rechtermuisknop op de markering voor **Markering hernoemen…** of **Markering verwijderen**.

### Zoom van de tijdlijn

Gebruik de zoomknoppen in de werkbalk, of de sneltoetsen:

- Inzoomen: Ctrl + plustoets (of + op het numerieke toetsenblok)
- Uitzoomen: Ctrl + mintoets (of - op het numerieke toetsenblok)
- Passend in venster: Shift+Z

### Ongedaan maken en opnieuw

- **Ongedaan maken** (Ctrl+Z) en **Opnieuw** (Ctrl+Y of Ctrl+Shift+Z) gaan terug en vooruit naar de laatste handelingen.
- Het tabblad **Geschiedenis** van de eigenschappen toont de lijst met uitgevoerde handelingen. Klik op een handeling om het project terug te zetten op dat punt.

### Door de video navigeren

- Spatie: speelt af of pauzeert.
- Pijltjes links en rechts: gaan één frame terug of vooruit.
- Shift met de pijltjes: gaan één seconde terug of vooruit.
- Omhoog en omlaag: gaan naar de vorige snede en de volgende snede.
- Home en End: gaan naar het begin en het einde.

## Visuele effecten, tekst en overgangen

Om een effect toe te passen, selecteer je de clip op de tijdlijn en gebruik je de tabbladen van het eigenschappenpaneel. Je kunt ook de secties van de bibliotheek gebruiken, zoals **Effecten**, **Kleur** en **Overgangen**: dubbelklik op een item om het op de cursor of op de geselecteerde clip toe te passen, of gebruik de knop **Toepassen op geselecteerde clip**. Effecten en overgangen gelden ook voor afbeeldingen, stickers en teksten, en het tabblad **Kleur** past de kleuren van afbeeldingen en stickers aan. Wanneer je een clip invoegt, opent het eigenschappenpaneel zelf het juiste tabblad: **Tekst** voor teksten, **Video** voor video's, afbeeldingen en stickers, en **Audio** voor audio.

![Overgangenbibliotheek naast de monitor en de tijdlijn.](imagens/en/transicoes.jpg)

De sectie **Effecten** van de bibliotheek toont de kant-en-klare videoeffecten als miniaturen, gesorteerd per categorie (kies de categorie in de lijst boven de miniaturen): **Trends**, **Openingen**, **Afsluitingen**, **Liefde**, **Feest**, **Rand**, **Uitgelicht**, **Vervorming**, **Digitale storing**, **Flikkering**, **Grunge**, **Vergrootglas**, **Licht**, **Retro**, **Trillend**, **Slides**, **Gesplitst scherm**, **Timer**, **Vizier** en **Hulpprogramma's** (vervaging, scherpte, vignet, chroma key en de andere basiseffecten). Elke miniatuur toont het effect toegepast op een echt videoframe; bij bewegingseffecten, zoals **Trillend**, legt de miniatuur naburige momenten over elkaar om de beweging aan te geven. De effecten worden geanimeerd door de tijd van de clip: de **Openingen** onthullen de video aan het begin van de clip, de **Afsluitingen** verbergen hem aan het eind, en de **Timer** volgt de duur van de clip. Na toepassing verschijnt het effect op het tabblad **Effecten** van de eigenschappen, waar je de stijl, de intensiteit, de snelheid, de kleur en andere instellingen kiest.

De sectie **Filters** van de bibliotheek (naast **Effecten**) bevat kant-en-klare looks die in één keer de kleur, de sfeer en de stijl van de video of afbeelding veranderen, zonder elke parameter afzonderlijk aan te passen. Kies de categorie in de lijst boven de miniaturen: **Basis**, **Uitgelicht**, **Monochroom**, **Lifestyle**, **Cinematografisch**, **Retro**, **Lente**, **Binnenshuis**, **Nachtelijk** en **Creatief**. Elke miniatuur toont het filter toegepast op een echt videoframe van een strand. Selecteer de clip en dubbelklik op het filter (of gebruik **Toepassen op geselecteerde clip**). Het filter bestaat uit gewone effecten (kleurcorrecties, curves, kleurwielen, vignet, korrel, zachte gloed), die op het tabblad **Effecten** van de eigenschappen verschijnen: daar pas je elk effect aan of verwijder je het.

### Tabblad Video

![Tabblad Video van de clipeigenschappen, met de transformatie en de 3D.](imagens/en/aba-video.jpg)

Dit tabblad bevat de instellingen voor beweging en tijd van de clip:

- **Transformatie**: positie X en Y, schaal, rotatie en dekking. Naast elke waarde staat een knop ◇ die een keyframe maakt. Dat kan ook rechtstreeks in de monitor: met de clip geselecteerd op de tijdlijn sleep je hem binnen de video om hem te verplaatsen, sleep je het ronde handvat boven het kader om hem te draaien (met Shift in stappen van 15°) en sleep je bij afbeeldingen, stickers, video's en vormen een hoek om de grootte te wijzigen. Teksten kunnen alleen worden verplaatst en gedraaid.
- **Keyframes**: een keyframe bewaart een waarde op een specifiek moment. Wanneer er keyframes zijn, verandert het programma de waarde geleidelijk tussen de keyframes. Gebruik **Vorig keyframe** en **Volgend keyframe** om ertussen te navigeren, en **Keyframe-interpolatie** om de curve te kiezen: Zacht (in- en uitgaand), Lineair, Versnellen, Vertragen of Vasthouden (sprong).
- **3D (perspectief)**: draaiing X, draaiing Y en diepte, om de clip een gevoel van diepte te geven. De knop **3D-kaart omdraaien** laat de clip draaien als een kaart. Dit is geen volledig 3D-model.
- **Kant-en-klare animaties**: kant-en-klare bewegingseffecten om toe te passen, zoals van links binnenkomen, inzoomen, Ken Burns (langzame zoom), pulseren, draaien, schudden, stuiteren en verschijnen en verdwijnen.
- **Bijsnijden**: snijdt de randen van de video af aan de linker-, boven-, rechter- en onderkant. De bedieningselementen verbergen alleen de randen; de projectgrootte blijft gelijk. Klik op **Bijsnijden op video toepassen** om de video echt op het bijgesneden formaat te zetten: het project krijgt dan de grootte van het bijgesneden gebied, in pixels van de originele video (een opname van 1920×1080 zonder de linker 25% wordt 1440×1080), het bijgesneden gebied vult het beeld en de export heeft deze afmetingen. Teksten en andere clips volgen mee. De clip mag niet gedraaid zijn en geen keyframes voor positie of schaal hebben. Ctrl+Z maakt dit ongedaan.
- **Mix**: mengmodus met andere lagen, zoals Vermenigvuldigen, Scherm, Overlappen, Zacht licht, Toevoegen, Verdonkeren, Lichter maken en Verschil. Net eronder gebruikt **Track Matte** een ander spoor als matte (masker) van de clip, voor tekstvullingen, logo-onthullingen, luma-overgangen en effecten in lagen: kies bij **Spoor kiezen** het spoor dat als masker dient (video, afbeelding, tekst of ondertitel) en bij **Samenstellen met** de modus, **Alpha Matte** (verschijnt waar het spoor bedekt, via de transparantie) of **Luma Matte** (verschijnt waar het spoor licht is; het donkere verdwijnt); **Omkeren** toont de clip waar het spoor niet bedekt. Zolang een clip het spoor als masker gebruikt, verschijnt dat spoor niet zelf, en zonder clip van het bronspoor op dat moment is het masker leeg.
- **Fades**: **Infaden** en **Geleidelijk uitfaden**, van 0 tot 10 seconden, zodat de clip zacht kan verschijnen en verdwijnen.
- **Snelheid**: vooraf ingestelde snelheden of een andere snelheid. Onder 1× mengt de optie **Vloeiende slow motion** naburige frames om sprongen te verminderen. **Achteruit afspelen** toont de clip van het einde naar het begin, met de gekoppelde audio ook omgekeerd (ook in het contextmenu van de clip; de clip krijgt het symbool ◀ op de tijdlijn). Dit geldt niet voor bevroren frames. Bij achteruit afspelen decodeert het programma het voorgaande stuk in blokken en gebruikt het tot 192 MB geheugen per video; gebruik bij lange video's proxy's, zodat het afspelen soepeler verloopt.
  - **Slow motion met interpolatie (optische stroom)**: onder 1× maakt tussenliggende frames die de beweging volgen, wat vloeiender oogt dan een eenvoudige mix. Er is geen model nodig, maar afspelen en exporteren worden trager.
  - **Curve**: snelheidscurve (speed ramping). Kies **Montage**, **Held**, **Kogel**, **Sprong**, **Versnellen** of **Vertragen**, zodat de clip binnenin versnelt en vertraagt, zonder de duur of het gebruikte deel van de video te wijzigen. **Constant (geen curve)** zet het terug naar normaal. Voor een slow motion die soepel versnelt en vertraagt (Time Warp) kiest u **Langzaam in het midden**, **Versnelt aan het einde** of **Puls**, of vinkt u **Time Warp: de curve afvlakken** aan bij een willekeurige curve; de grafiek eronder is een editor van de curve: de horizontale as is de tijd van de clip en de verticale de snelheid (van 0,1× tot 10×, met de stippellijn bij 1×). Sleep een punt om het moment en de snelheid ervan te wijzigen; dubbelklik op een lege plek om een punt te maken en dubbelklik op een punt (of selecteer het en gebruik Delete) om het te verwijderen, waarbij er altijd minstens twee punten overblijven. Met het toetsenbord gaat Tab van het ene punt naar het andere en verplaatsen de pijltjes het geselecteerde punt (met Shift in grotere stappen). De tekst onder de grafiek toont het geselecteerde punt in cijfers, en een volledige sleepbeweging telt als één keer Ongedaan maken. De duur van de clip op de tijdlijn verandert niet. Met een curve volgt de audio van de clip de snelheid (wordt hoger bij versnellen en lager bij vertragen; de optie om de toonhoogte te behouden geldt niet bij een curve). Bij het splitsen of bijsnijden van de clip houdt elk deel het juiste stuk van de curve, zonder te veranderen wat op elk moment te zien is; **Knipsels samenvoegen** voegt delen van dezelfde curve weer samen.
  - **Bewegingsonscherpte**: bewegingsspoor wanneer positie, schaal of rotatie met keyframes zijn geanimeerd. Bij 100% beslaat het spoor het interval van een heel frame.
- **Frame bevriezen**, **Segment herhalen**, **Beeld vullen**, **90° draaien** en **Spiegelen** horizontaal en verticaal.
- **Inkomende overgang**: past een overgang toe tussen deze clip en de clip die er op dezelfde spoor voor staat. Om dit te gebruiken, moeten de twee clips aan elkaar grenzen. Je kiest de overgang en de **Duur van de overgang**. Als er geen aansluitende clip ervoor staat (een op zichzelf staande afbeelding, sticker of tekst), is de overgang een inkomende overgang: hij begint aan het begin van de clip en onthult hem over de sporen eronder.

- **Cameratracking**: kies **Hoofd** of **Lichaam**, en een virtuele camera volgt dat deel van de persoon. Pas aan:
  - **Automatische snede (zoom)**: zoomt het beeld naar het doel.
  - **De beweging volgen**: hoe sterk de camera het doel volgt (bij 0% blijft hij in het midden).
  - **Schudden**: cameratrilling rond het doel.
  - **Vervaagde achtergrond**: vervaagt alles wat niet de persoon is.

  Tracking gebruikt hetzelfde model voor persoonsuitsnijding als het tabblad **Lokale AI** (installeer het via **AI-modellen**, als je het nog niet hebt). Zonder model of zonder persoon in beeld blijft de camera in het midden en wordt de achtergrond niet vervaagd. Het effect verschijnt ook in de lijst met toegepaste effecten op het tabblad **Effecten**.
- **Retoucheren**: retouchering van het gezicht van de persoon, frame voor frame. Klik op **Schoonheid**, **Make-up** of **Gezichten vervagen** om het effect aan de clip toe te voegen; de instellingen verschijnen direct eronder.
  - **Gezichten vervagen**: zoekt het gezicht in elk frame en verbergt het met **Vervaging**, **Pixeleren** of **Zwarte balk**. Stel de **Intensiteit** en de **Gebiedsgrootte** in. Werkt met één gezicht per frame.
  - **Schoonheid**: **Huid · gladmaken** en **Huid · verhelderen**, **Lachlijnen** en **Wallen onder de ogen** (maken die gebieden zachter), en vormaanpassingen: **Gezicht · smaller**, **Ogen · vergroten**, **Neus · smaller**, **Mond · grootte** en **Wenkbrauwen · optillen** (negatieve waarden doen het tegenovergestelde).
  - **Make-up**: kies een kant-en-klare **Look** (Natuurlijk, Glamour, Nacht of Roze) of **Geen**, en pas elk onderdeel aan: **Wimpers**, **Oogschaduw**, **Eyeliner**, **Wenkbrauwen**, **Lippenstift**, **Blush**, **Omtrek**, **Hooglichten**, **Oogkleur** en **Sproeten**. Oogschaduw, wenkbrauwen, lippenstift, blush en iris hebben elk hun eigen kleur. Een onderdeel met een waarde boven 0% gebruikt zijn eigen waarde en kleur; bij 0% geldt wat de look bepaalt.
  - **Accessoires op het gezicht**: kies een accessoire in de galerij en pas **Schaal**, **Horizontaal verschuiven**, **Verticaal verschuiven**, **Draaien** en **Dekking** aan. Met **Hoofdkanteling volgen** ingeschakeld draait het accessoire mee met het gezicht. Het effect is 2D (positie, grootte en draaiing in het vlak) en gebruikt het grootste gezicht in het beeld; zonder gezicht verschijnt er niets.

  Retoucheren gebruikt het model **Face Mesh V2**, dat 478 punten van het gezicht vindt. Installeer het via **Hulpmiddelen › Lokale AI-modellen › Modellen downloaden…** (ongeveer 5 MB). Als het model voor persoonsuitsnijding is geïnstalleerd, helpt het om het hoofd in het beeld te vinden. Zonder het Face Mesh-model of zonder zichtbaar gezicht blijft het beeld zoals het is. Retoucheren werkt het best met een gezicht dat recht naar voren is gericht en een groot deel van het beeld beslaat.

De beschikbare overgangen zijn: Harde snede, Dissolve, Naar zwart faden en weer terug (fade), Zoom, Schuiven (naar links, rechts, boven en onder), Duwen (naar links en rechts), Gordijn (naar links, rechts, boven en onder), Cirkel, Ruit, Klok en Jaloezieën.

### Effecten

![Videoeffecten per categorie in de bibliotheek en het tabblad Effecten van de eigenschappen.](imagens/en/efeitos.jpg)

Het tabblad **Effecten** heeft twee delen. Bovenaan staat een raster met een miniatuur van elk effect, die het resultaat op een echt videoframe toont: klik erop om het effect aan de clip toe te voegen. Onderaan staat de lijst **Toegepaste effecten**, in de volgorde waarin de effecten worden verwerkt. Elk effect in de lijst heeft schuifregelaars voor de aanpassingen, en de knoppen **Omhoog verplaatsen**, **Omlaag verplaatsen** en **Effect verwijderen**. De pijl links van de naam toont of verbergt de aanpassingen. Dubbelklik op een schuifregelaar om terug te gaan naar de standaardwaarde. Bij de kleuraanpassingen toont een gekleurde balk onder de schuifregelaar het effect van de waarde (bijvoorbeeld blauw naar oranje bij de temperatuur).

Beschikbare visuele effecten:

- **Vervaging**, **Scherpte**, **Vignet**, **Zwart-wit**, **Sepia**, **Negatief**, **Pixeleren**, **Korrelig**, **Posteriseren** en **Zachte gloed**.
- **Chroma key**: verwijdert een groene, blauwe of andere gekozen achtergrondkleur. Heeft tolerantie, zachtheid van de overgang, verzachting van de randen, verwijdering van kleurweerkaatsing en de optie om de achtergrond transparant of in een effen kleur te laten.
- **Randen verfijnen**: trekt de rand van de transparantie in of breidt die uit, verzacht en zuivert de kleur van de randen. Gebruik dit na de chroma key of een masker.
- **360° opnieuw kaderen**: zet een 360°-video (equirectangulair, met een breedte die gelijk is aan het dubbele van de hoogte) om in een gewone weergave. Pas de **Richting**, de **Kanteling**, de **Draaiing** en het **Gezichtsveld** aan en kies de **Beeldverhouding van de weergave** (16:9, 9:16, 1:1, 4:3 of 4:5). Maak keyframes van deze waarden zodat de virtuele camera door de video beweegt.
- **Lenscorrectie**: corrigeert de kromming van rechte lijnen veroorzaakt door groothoeklenzen en actiecamera's (negatieve waarden) of door telelenzen (positieve waarden). **Zoom om de randen te verbergen** vergroot het beeld om lege hoeken weg te werken.
- **Videoruisonderdrukking**: verzacht de korrel van opnames bij weinig licht. **Details behouden** behoudt meer textuur.
- **Families van kant-en-klare effecten:** in de galerijen van de bibliotheek staan de nieuwe effecten in acht families: **Kleur en beeld**, **Filmisch**, **Verlichting**, **Vervorming en glitch**, **Deeltjes en omgeving**, **Beweging en camera**, **Compositie** en **Visuele transformatie**. Elke familie heeft voorinstellingen; bij het toepassen van een voorinstelling verschijnen de aanpassingen in de lijst **Toegepaste effecten** en kunnen ze worden gewijzigd.
- **Kleur en beeld:** **Duotone** (twee kleuren, een in de schaduwen en een in de highlights), **Kleur isoleren** (alleen een kleur blijft in kleur), **Tilt-shift** (een scherpe strook en de rest vervaagd, zoals bij een miniatuur) en **Zachte focus**.
- **Effecten met stijlen** (elk heeft een stijlkiezer en aanpassingen): **Bioscoop** (filmkorrel, filmbrand, anamorfisch, bokeh, chromatische aberratie), **Verlichting** (stralen, lichtveeg, flits, puls), **Digitaal signaal** (ruis, interferentie, beeldbuisscherm, datacorruptie), **Omgeving** (stof, mist, rook, vonken, gloeiende kooltjes, glitter, bladeren), **Camera** (bewegings- en zoomonscherpte, dollyzoom, handcamera, sporen, snelheidslijnen), **Compositie** (afgeronde hoeken, weerspiegeling in water, dubbel kader) en **Artistieke stijl** (tekenfilm, schets, stripboek, neonomtrek, silhouet, warmtecamera, hologram, röntgen, aquarel, olieverfschilderij).
- De effecten met toeval (korrel, vonken, ruis en andere) hebben de instelling **Seed (verandert de loting)**: met dezelfde seed is het resultaat in de monitor en bij de export gelijk, en een andere seed verandert de loting. Deze effecten animeren vanzelf volgens de tijd van de clip.
- **Audiovisualizer**: balken (normaal of gespiegeld) of een golf die meedansen met het geluid van een muziekstuk. Bij het toevoegen kies je het muziekstuk uit de bibliotheek; het moet op de tijdlijn staan. Pas het aantal balken, de hoogte, de kleur en de dekking aan. Gebruik dit op een videoclip of afbeeldingsclip (bijvoorbeeld een achtergrond).

Op de tabbladen **Effecten** en **Kleur** toont de optie **Voor/na vergelijken in de monitor** links van een lijn in de monitor de video zonder effecten en zonder kleurcorrectie, zodat je kunt vergelijken. Sleep het handvat van de lijn naar rechts of links om de verdeling te wijzigen.

**Een effectaanpassing animeren:** naast elke schuifregelaar van een visueel effect staat een knop ◇ (keyframe). Zet de afspeelkop op het gewenste moment en klik erop: de aanpassing wordt geanimeerd en de knop wordt ◆ waar een keyframe staat. Vanaf dan maakt of wijzigt het verplaatsen van de regelaar op een ander moment daar een keyframe, en het programma verandert de waarde geleidelijk tussen de keyframes (vóór het eerste en na het laatste keyframe geldt de waarde van het dichtstbijzijnde keyframe). Bij een geanimeerde aanpassing verschijnen ook de knoppen ◀ en ▶ (naar het vorige of volgende keyframe gaan) en ✕ (alle animatie van de aanpassing verwijderen, met behoud van de waarde van het huidige moment). Klikken op ◆ verwijdert het keyframe van dat moment. De keyframes verschijnen als ruitjes onderaan de clip op de tijdlijn en gaan mee met de clip wanneer je die verplaatst. Bij het splitsen van de clip krijgt elk deel de juiste animatie; bij het bijsnijden van het begin volgt de animatie de inhoud; het wijzigen van de snelheid verandert de tijden van de keyframes niet. Alleen schuifregelaars van visuele effecten kunnen worden geanimeerd (geen stijlkiezers, kleuren, curves of audio-effecten). Een bestand dat met effectanimatie is opgeslagen en in een eerdere versie van het programma wordt geopend, verliest alleen die animatie.

De kaarten van opties die al op de clip zijn toegepast, krijgen een opvallende rand. Dubbelklik op een toegepaste kaart om de optie ongedaan te maken: het effect wordt verwijderd, of bij een kleurvoorinstelling de aanpassingen die die heeft gemaakt (zolang je ze niet hebt gewijzigd).

### Kleur

![Deelvenster Kleur met de aanpassingen van de geselecteerde clip.](imagens/en/cor.jpg)

Het tabblad **Kleur** begint met de **Voorinstellingen**: Zwart-wit, Noir, Cinema, Levendig, Warm, Koel, Verbleekt, Retro en Licht en luchtig. Klik op een miniatuur, die de stijl op een echt videoframe toont, om de stijl op de clip toe te passen. De voorinstelling komt in de lijst met toegepaste correcties als gewone aanpassingen, die je kunt wijzigen of verwijderen; **Ongedaan maken** (Ctrl+Z) draait alles in één keer terug.

Hieronder, bij **Kleurhulpmiddelen** (en in de sectie **Kleur** van de bibliotheek), staan de hulpmiddelen voor kleurcorrectie:

- **Kleuraanpassingen**: belichting, helderheid, contrast, verzadiging, temperatuur, tint (groen of magenta), kleurtoon, schaduwen en highlights.
- **Witbalans**: geef de kleur aan die neutraal grijs zou moeten zijn, dan corrigeert het programma de kleurzweem.
- **Curves**: toonkrommen van de hele video en per kanaal (rood, groen en blauw).
- **Kleurenwielen**: afzonderlijk aanpassen van de schaduwen, de middentonen en de highlights.
- **3D-LUT (.cube)**: past een kleurtabel in het .cube-formaat toe, die veel wordt gebruikt om de video een stijl te geven. Kies de intensiteit met de schuifregelaar.
- **HSL**: past kleurtoon, verzadiging en luminantie van elk kleurbereik aan (rood, oranje, geel, groen, cyaan, blauw, paars en magenta) zonder de andere te wijzigen, bijvoorbeeld alleen het blauw van de lucht. Grijs, zwart en wit veranderen niet.
- **HDR**: HDR-uitstraling, die schaduwen en highlights herstelt en de details versterkt. Heeft intensiteit, schaduwen, highlights, details en levendigheid.
- **Nachtzicht**: verbetert video's die 's nachts zijn opgenomen. Bij **Donker** maakt het de schaduwen lichter en herstelt het details zonder de lichten te overbelichten; bij **Goed verlicht** vermindert het de ruis en beheerst het zeer heldere uithangborden en lantaarnpalen. Heeft scènetype, intensiteit, ruis verminderen en highlights beschermen.
- **Kleur automatisch corrigeren** en **Kleurenpaletten**: op het tabblad **Lokale AI**, in de sectie **Kleur**, analyseert de knop **Kleur automatisch corrigeren** enkele frames van de clip en voegt een effect **Kleuraanpassingen** toe met belichting, contrast, kleurzweem en verzadiging die al zijn afgesteld (zonder AI-model, alleen op deze computer); als de kleur al in balans is, verandert er niets. Daaronder passen de **Kleurenpaletten** (Zwart-wit, Cinema, Warm, Koel en andere) met één klik een stijl toe. De waarden blijven bewerkbaar op het tabblad **Kleur**, en **Ongedaan maken** (Ctrl+Z) draait alles terug.
- **Kleur afstemmen**: stemt de kleur en het contrast van een clip af op die van een andere. Selecteer de clip en gebruik **Kleur afstemmen op vorige clip** op het tabblad **Lokale AI**: het programma vergelijkt drie frames van elke clip en maakt het effect, met versterking en verschuiving per kanaal. Pas de **Intensiteit** aan voor een middenweg.


![Tabblad Lokale AI, sectie Kleur: Kleur automatisch corrigeren, kleurenpaletten met één klik en Kleur afstemmen op vorige clip.](imagens/en/ia-local-cor.jpg)

### Maskers, volgen en stabilisatie

![Tabblad Compositie, met maskers, bewegingsvolging en stabilisatie.](imagens/en/mascaras.jpg)

Deze functies staan op het tabblad **Compositie**. Ze werken voor video's, afbeeldingen, teksten en grafische elementen.

- **Maskers**: maak een vorm met **+ Rechthoek**, **+ Ellips** of **+ Vrije vorm** (punten, met Ctrl+klik in de monitor). Het masker snijdt af wat van de clip zichtbaar is. Je kunt maskers optellen, aftrekken of de doorsnede nemen, het masker omkeren en de contour verzachten.
- **Slim penseel**: bij **+ Slim penseel** haal je het penseel over een willekeurig object in de monitor (een persoon, een hoed, een auto) en de AI tekent het masker ervan meteen. Klik of sleep om op te nemen; **Alt+klik** of de rechtermuisknop sluit uit wat is blijven staan. **Enter** (of **Accepteren**, in de balk boven de monitor) maakt het masker, **Esc** annuleert en **Backspace** maakt het laatste punt ongedaan. Het gemaakte masker is een gewoon vrij masker: pas de punten, de verzachting, de omkering en de vormsleutel aan zoals bij de andere. Het gebruikte frame is dat van de cursor, en het verplaatsen van de cursor annuleert het penseel. Als het model voor slimme selectie (SAM 2, ongeveer 190 MB) nog niet is geïnstalleerd, toont de sectie zelf de knop **Model voor slimme selectie installeren**. Alles draait op deze computer.
- **Het object in de video volgen**: kies met een geselecteerd vrij masker bij **Het object in de video volgen** de **Richting** (van de cursor naar het einde, naar het begin, of de hele clip) en de **Modus** (Snel, Evenwichtig of Nauwkeurig) en klik op **Object volgen**. Het masker volgt het object en krijgt vormsleutels. Om te corrigeren past u de vorm op een frame aan en volgt u opnieuw vanaf daar. Met een videokaart duurt het ongeveer 0,2 s per verwerkt frame; op de processor ongeveer 2 s. Het volgen toont de geschatte tijd voordat het begint en stopt vanzelf bij een scènewisseling (het masker wordt vanaf daar niet meer gewijzigd). Als het object bij een scènewisseling verdwijnt, stopt het volgen daar; **Doorgaan in de volgende opname** brengt de cursor naar het eerste frame van de volgende opname en schakelt het slimme penseel in, al met een punt waar het object was, zodat u het object opnieuw markeert en vanaf daar volgt. De geschatte tijd past zich aan de gemeten tijd van het laatste volgen aan, zonder het laden van het model mee te rekenen.
- **Object gebruiken**: met een geselecteerd masker combineren de knoppen **Kleur alleen op het object**, **Achtergrond vervagen**, **Zwart-witte achtergrond** en **Object vrijstellen** het masker (opties Omkeren en Kleurmasker) met een effect in één bewerking, en het gevolgde masker blijft gelden gedurende de video. De effecten van de clip gelden dan alleen binnen (of alleen buiten) het masker. Nog drie knoppen: **Kleur van het object corrigeren** analyseert alleen de pixels van het object (volgens het geanimeerde masker) en past daar met één klik de kleurcorrectie op toe; **Object op een eigen laag** kopieert het object naar een nieuw spoor boven de clip, om het te verplaatsen, draaien, vergroten of van effecten te voorzien zonder de achtergrond aan te raken; en **Object verwijderen** vult het gebied van het masker, in alle frames van de clip, met de achtergrond die waarschijnlijk erachter zit (model MI-GAN, geïnstalleerd met de knop die daar zelf verschijnt; draait op de videokaart, ongeveer 0,04 s per frame (op de processor ongeveer 0,5 s), en de geschatte tijd verschijnt voordat het begint; als het volgen van het masker eindigt voor het einde van de clip, waarschuwt het programma. Het model LaMa, langzamer en alleen op de processor, wordt nog steeds geaccepteerd als het al is geïnstalleerd). De nieuwe video vervangt die van de clip, zonder het masker, en **Ongedaan maken** brengt het origineel terug.
- **Kleurmasker (alleen effecten)**: als dit is ingeschakeld, snijdt het masker de clip niet bij; het beperkt de kleurcorrectie en de effecten tot het gebied ervan (bijvoorbeeld alleen het gezicht lichter maken of alleen een bord vervagen). De verzachte rand van het masker zorgt voor de overgang.
- **Vormsleutel**: met de knop **◇ Vormsleutel** verandert het masker in de loop van de tijd van vorm.
- **Bewegingsvolging**: markeer een object in de monitor, klik op **Volgen** en het programma volgt dat object. Een andere clip kan dan de beweging volgen met de optie **Volgen**. Gebruik **Loslaten** om uit te schakelen.
- **Aan het gezicht verankeren**: kies met een geselecteerde tekst, afbeelding, vorm of sticker (op een spoor boven een video met een persoon) de video, het **gezichtspunt** (midden van de ogen, linker- of rechteroog, neus, mond, voorhoofd, kin of wangen; links en rechts zijn zoals u het op het scherm ziet) en klik op **Verankeren**. Het programma meet het gezicht één keer, op uw computer, en het element volgt dan het punt. Pas de **X-verschuiving** en **Y-verschuiving**, de **Afvlakking** aan en vink **De schaal van het gezicht volgen** en **Hoofdkanteling volgen** aan als u wilt. De statusregel toont **Gezicht gevonden** of **Geen gezicht in dit beeld**: zonder gezicht blijft het element 0,5 s op de laatste positie en verdwijnt dan, en het verschijnt weer wanneer het gezicht terugkomt. Alleen het hoofdgezicht in het beeld wordt gevolgd. **Opnieuw analyseren** meet opnieuw, **Loslaten** schakelt uit en **Analyse wissen** wist ook de meting van de video. Dit gebruikt het model voor gezichtspunten (hetzelfde als **Video › Retoucheren**); zonder dat model verschijnt de knop **Het gezichtspuntenmodel installeren** op het tabblad zelf. Er wordt niets naar de cloud verzonden.
- **Stabilisatie**: **Analyseren en stabiliseren** meet de beweging van de camera en compenseert trillingen. Pas de **Zachtheid** en de **Vergroting** van het beeld aan. Gebruik **Stabilisatie verwijderen** om ongedaan te maken.


![Slim penseel in de monitor: de contour van het object verschijnt meteen, met de balk Punt ongedaan maken, Accepteren en Annuleren buiten de video.](imagens/en/mascaras-pincel.jpg)

![Tabblad Compositie: Object gebruiken (Kleur alleen op het object, Achtergrond vervagen, Zwart-witte achtergrond, Object vrijstellen) en Het object in de video volgen, met richting, modus en geschatte tijd.](imagens/en/mascaras-acompanhar.jpg)

![Tabblad Compositie, sectie Maskers: **+ Slim penseel**, **+ Rechthoek**, **+ Ellips** en **+ Vrije vorm**, het masker in de lijst en de knoppen om te bewerken, een vormsleutel te maken en te verwijderen.](imagens/en/mascaras-formas.jpg)

![Tabblad Compositie: combinatie, volgen, omkeren, kleurmasker (alleen effecten), zachte contour, rand verzachten, inkrimpen/uitbreiden en dekking.](imagens/en/mascaras-ajustes.jpg)

![Tabblad Compositie: Bewegingsvolging, Beweging volgen en Stabilisatie.](imagens/en/rastreamento.jpg)

### Grafische elementen en vormen

![Sectie Grafische elementen van de bibliotheek, met vormen en stickers.](imagens/en/graficos.jpg)

In de sectie **Grafische elementen** van de bibliotheek dubbelklik je op een vorm om die op de cursor in te voegen. De beschikbare vormen zijn: Rechthoek, Afgeronde rechthoek, Cirkel, Lijn, Pijl, Ster, Zeshoek, Tekstballon en Hart. Je kunt de opvulling en de omtrekkleur aanpassen op het tabblad **Compositie**.

Je kunt ook een vectorafbeelding importeren met de knop **SVG importeren…**.

Onder **Stickers** staan 14 eigen tekeningen van het programma (ster, hart, vlam, bliksem, kleine kroon, hartjesbril, lippen, spraak- en gedachtewolkjes, pijl, uitroepteken, glinstering, wolk en traan). Klik op een sticker om die op de cursor in te voegen gedurende 4 seconden (hij komt ook in de bibliotheek, in de categorie Stickers) en gebruik **Aan het gezicht of aan tracking verankeren…** om het tabblad **Compositie** te openen met de sticker geselecteerd en hem vast te zetten aan een punt van het gezicht of aan een tracking.

Onder **Stickers** staan de stickers van de geïnstalleerde pakketten. Het programma bevat al het pakket **Basis**, met 96 stickers: voor algemeen gebruik (pijlen, markeringscirkel, goed en fout, tekstballonnen, hart, ster, emoji's, knoppen Abonneren en Leuk vinden, labels zoals Nieuw en Aanbieding, en meer), geometrische vormen (cirkel, vierkant, rechthoek, driehoek, ruit, vijfhoek en zeshoek), kaartspelden met een vierkante, ronde, zeshoekige, ruitvormige, sterachtige, hartvormige of driehoekige kop, en kaartspelden voor interessepunten in de stad (luchthaven, bushaltes, trein en metro, ziekenhuis, politie, brandweer, school, museum, park, restaurant, hotel, en meer). Het pakket kan niet worden verwijderd, maar wel worden geëxporteerd. Klik op een sticker om die op de cursor in te voegen gedurende 3 seconden, op 40% van de grootte (aan te passen op het tabblad **Video**), op een vrij beeldspoor (of op een nieuw spoor met de naam **Stickers**). De afbeelding komt ook in de bibliotheek, in de categorie **Stickers**.

### Teksten en ondertitels

![Sectie Teksten van de bibliotheek en het tabblad Tekst van de geselecteerde titel.](imagens/en/textos.jpg)

### Teksten invoegen

In de sectie **Teksten** van de bibliotheek dubbelklik je op een sjabloon om die op de cursor in te voegen:

- **Eenvoudige tekst**: vette tekst met een zachte schaduw.
- **Titel**: grote titel in het midden, met een zoominvoeranimatie.
- **Onderbalk (lower third)**: naam en functie linksonder, met vak en markeringsbalk.
- **Aftiteling**: lijst met aftiteling die tijdens de clip over het scherm omhoog schuift.
- **Ondertitel**: ondertitel op het ondertitelspoor, met een donker vak onderaan het beeld.

Selecteer de tekst op de tijdlijn om te bewerken. Het tabblad **Tekst** van de eigenschappen bevat:

- **Inhoud**: de tekst. Druk op Enter om een nieuwe regel te beginnen.
- **Lettertype**: lettertypen van Windows of lettertypen die je met **+ Lettertype** aan het programma toevoegt (bestanden .ttf of .otf).
- **Vet**, **Cursief** en **Onderstrepen**.
- **Kleuren** van de tekst, de omtrek, het achtergrondvak en de schaduw. Gebruik het formaat #RRGGBB of #AARRGGBB om de kleur in te stellen.
- **Uitlijning** en **Ankerpunt**.
- **Invoeranimatie** en **Uitvoeranimatie**: bijvoorbeeld faden, schuiven of zoom.

De positie, schaal, rotatie en dekking van de tekst staan op het tabblad **Video**.

Om een kant-en-klare tekst opnieuw te gebruiken (stijl, animaties en duur), selecteer je die en gebruik je **Geselecteerde tekst opslaan als titel…** in de sectie **Teksten** (of in het contextmenu van de clip). Die verschijnt bij **Opgeslagen titels**; kies hem en klik op **Opgeslagen titel invoegen** om hem op de cursor te zetten. Titels uit geïnstalleerde pakketten verschijnen in dezelfde lijst.

### Ondertitels

Ondertitels zijn teksten met tijdstip, geordend op het ondertitelspoor. Om ermee te werken:

- **Hulpmiddelen › Ondertitels importeren (SRT/VTT)…**: haalt een klaar ondertitelbestand binnen (SRT, VTT of ASS/SSA). De geïmporteerde ondertitels en die door de AI gegenereerd zijn komen op een eigen ondertitelspoor, dat u apart beheert, opmaakt, uitlijnt en exporteert.
- **Hulpmiddelen › Ondertitels exporteren (SRT/VTT)…**: slaat de ondertitels van het project op als SRT-, VTT- of ASS-bestand; bij het exporteren van de video kan het ondertitelbestand naast de video ook SubStation Alpha (.ass) zijn.
- **Hulpmiddelen › Ondertitel-editor**: opent een venster om alle ondertitels te bekijken en te bewerken. Je kunt ondertitels toevoegen en verwijderen, de tekst en de tijdstippen bewerken, naar een bepaalde ondertitel gaan en alle ondertitels in één keer verschuiven, in seconden.
- **Ondertitels genereren**: maakt automatisch ondertitels op basis van de spraak. Zie de sectie Kunstmatige intelligentie.

Bij het exporteren van de video kun je kiezen tussen het opslaan van een ondertitelbestand naast de video of het in de video zelf tekenen van de ondertitels (ingebrande ondertitels).

## Audio

### Audiomixer

Open de mixer via **Hulpmiddelen › Audiomixer** of met de knop op de werkbalk. Hij toont een kolom voor elk audiospoor, met:

- **Volume** (schuifregelaar) en **panorama** (links en rechts). Dubbelklik op de schuifregelaar of op het panorama om terug te gaan naar de standaardwaarde.
- **M** (dempen): dempt het spoor.
- **S** (solo): laat alleen de sporen met solo afspelen.
- Niveaumeters, die tijdens het afspelen bewegen.

### Tabblad Audio van de clip

![Tabblad Audio van de clip, met de audiogolfvorm, het volume en de normalisatie.](imagens/en/aba-audio.jpg)

Selecteer een audioclip, of een video met geluid, en gebruik het tabblad **Audio**:

- **Audiogolfvorm**: bovenaan het tabblad verschijnt het geluid van de clip, met de afspeelkop van de tijdlijn in rood. Klik erop of sleep erover om naar een ander moment van de audio te gaan; de afspeelkop van de tijdlijn en de monitor volgen mee.
- **Volume**: 100% is het oorspronkelijke volume. Met de knop ◇ maakt u een volume-keyframe. Zo kunt u de muziek bijvoorbeeld zachter zetten tijdens een gesprek.
- **Infaden** en **Geleidelijk uitfaden**: fades van 0 tot 10 seconden, zodat het geluid soepel begint en eindigt.
- **Loudness normaliseren**: past het volume aan naar een loudness-doel (standaard EBU R128), zonder een veilige piek te overschrijden. Kies het **Loudness-doel** voordat u dit toepast.
- **Stiltes verwijderen**: knipt de stille fragmenten van de clip weg. Stel de **Drempel** in, waaronder geluid als stilte wordt beschouwd, en de **Minimale duur** van de stilte.
- **Beats**: met de muziek geselecteerd maakt **Maten markeren** een markering op elke beat, en **Video's knippen op de beats** splitst de videoclips en afbeeldingen die met de muziek meespelen op elke beat (voor montages op het ritme). Stel de **Gevoeligheid** in: hoger betekent dat er meer beats worden gevonden.
- **Dempen onder spraak**: met de muziek geselecteerd klikt u op **Dempen onder spraak**, en het programma verlaagt het volume ervan in de fragmenten waarin op de andere sporen spraak is (voice-over, interview). Kies de **Vermindering** (standaard −12 dB) en de **Overgang** (duur van het dalen en het weer stijgen). Het resultaat zijn volume-keyframes, die u kunt aanpassen; **Demping verwijderen** wist deze animatie. Met het geïnstalleerde spraakdetectiemodel is de detectie nauwkeuriger; zonder dit model gebruikt het programma het geluidsniveau.
- **Synchroniseren op audio**: als u hetzelfde moment met twee camera's of met een geluidsrecorder hebt opgenomen, selecteer dan de twee clips en klik op **Synchroniseren**. Het programma lijnt de twee geluiden uit. De clip op het hoogste spoor blijft staan en de andere wordt verplaatst.
- **Toonhoogte behouden bij snelheid**: wanneer de clip wordt versneld of vertraagd, klinkt de stem met een natuurlijke toonhoogte.

### Audio-effecten

![Audio-effecten op het tabblad Audio, onder de demping en de synchronisatie.](imagens/en/efeitos-audio.jpg)

Op hetzelfde tabblad staan onder **Audio-effect toevoegen** de effecten:

- **Equalizer**: lage, middelste en hoge tonen, met afsnijding van de lage tonen.
- **Compressor**: brengt de harde passages dichter bij de zachte, met drempel, verhouding, attack, release en compensatieversterking.
- **Ruisonderdrukking**: vermindert gesis en constante geluiden, zoals van een ventilator of airconditioning. Heeft intensiteit en gevoeligheid.
- **Echo**: herhalingen van het geluid met vertraging.
- **Galm**: simuleert het geluid van een ruimte.
- **Telefoon / radio**: geluid van een oude telefoon of radio.
- **Vervorming**: verzadiging van het geluid.
- **Stem wijzigen**: kant-en-klare stemmen (**Laag**, **Hoog**, **Chipmunk**, **Monster** en **Robot**) of, bij **Aangepast**, de **Toonhoogte** in halve tonen en de intensiteit van de **Robot**. De snelheid verandert niet.

De effecten worden toegepast in de volgorde waarin ze staan in de lijst **Toegepaste audio-effecten**.

## Kunstmatige intelligentie

![Tabblad Lokale AI van de eigenschappen, met Achtergrond en personen, Scènes en Kleur.](imagens/en/ia.jpg)

De AI-functies die in deze sectie worden beschreven draaien alleen op uw eigen computer. Er wordt geen video, audio, afbeelding of tekst naar het internet verstuurd. AI in de cloud is een afzonderlijke, optionele functie die standaard is uitgeschakeld: zie **AI-centrum (AI in de cloud)**, het volgende onderwerp.

De functies staan op het tabblad **Lokale AI** van de eigenschappen, wanneer u een clip op de tijdlijn selecteert. De lokale modellen worden beheerd via **Hulpmiddelen › Lokale AI-modellen**. Het tabblad **Externe AI** (paneel Eigenschappen, rechts) is voor de externe AI: kies een model van de ingeschakelde aanbieders (die al een sleutel hebben), gebruik de op de tijdlijn geselecteerde clip (het hele bestand) en de media van het tabblad Bibliotheek als invoer, en verzend. De verzending vraagt om uw toestemming en verschijnt ook in het Centrum voor externe en cloud-AI's (Taken, Verbruiksgeschiedenis, Bibliotheek). Het resultaat wordt bekeken in de monitor van de editor, met **Controleren in de monitor**, en **Invoegen op de tijdlijn** brengt het naar het project.

### Benodigde modellen

Elke functie gebruikt een AI-model. Het model van **Achtergrond verwijderen** is al bij het programma geleverd. De overige moeten één keer worden geïnstalleerd met het hulpmiddel **AI-modellen downloaden**. Wanneer het model van een functie niet is geïnstalleerd, is de knop uitgeschakeld en verschijnt de melding "Niet beschikbaar — installeer het model via Hulpmiddelen › AI-modellen.".

![Venster AI-modellen downloaden met de optionele modellen.](imagens/en/modelos-ia.jpg)

| Functie | Model | Moet worden geïnstalleerd | Verwerkt op |
|---|---|---|---|
| Achtergrond verwijderen | MODNet | Nee, is al bij het programma geleverd | CPU of GPU |
| Maskers op de achtergrond berekenen | MODNet | Nee, is al bij het programma geleverd | CPU of GPU |
| Persoon volgen | MODNet | Nee, is al bij het programma geleverd | CPU of GPU |
| Ondertitels genereren | Whisper large-v3 turbo | Ja, ongeveer 550 MB | Alleen CPU |
| Stem isoleren | GTCRN | Ja, ongeveer 0,5 MB | Alleen CPU |
| Ruis verminderen met AI | GTCRN | Ja, ongeveer 0,5 MB | Alleen CPU |
| Segmenten zonder spraak verwijderen | Silero VAD 5 | Ja, ongeveer 2,3 MB | Alleen CPU |
| Scènes detecteren | TransNetV2 | Ja, ongeveer 31 MB | CPU of GPU |
| Afbeelding verbeteren | Swin2SR licht 2× | Ja, ongeveer 8 MB | CPU of GPU |
| Video 4× vergroten (snel) | Real-ESRGAN algemeen | Ja, ongeveer 2 MB | CPU of GPU |
| Video 4× vergroten (volledig) | Real-ESRGAN RRDBNet | Ja, ongeveer 64 MB | CPU of GPU (aparte videokaart) |
| Video 4× vergroten (anime) | APISR | Ja, ongeveer 6 MB | CPU of GPU |
| Retoucheren (schoonheid en make-up) en gezichten vervagen | Face Mesh V2 | Ja, ongeveer 5 MB | Alleen CPU |
| Slim penseel en object volgen | SAM 2.1 Tiny | Ja, ongeveer 181 MB | CPU of GPU |
| Object verwijderen | MI-GAN (LaMa) | Ja, ongeveer 27 MB (LaMa: 198 MB) | CPU of GPU |
| Virtuele assistent (antwoorden in natuurlijke taal) | Phi-4-mini-instruct | Ja, ongeveer 3,2 GB | CPU of GPU |

Scènedetectie werkt ook zonder het TransNetV2-model, door de beelden van de video met elkaar te vergelijken. In dat geval is de nauwkeurigheid lager.

Spraakherkenning (ondertitels) gebruikt Silero VAD om de fragmenten met spraak te vinden. Bij het installeren van Whisper wordt Silero VAD automatisch mee geïnstalleerd.

> De modellen in de tabel nemen schijfruimte in beslag, en ook geheugen wanneer ze worden gebruikt. Whisper heeft bijvoorbeeld ongeveer 1,5 GB vrij geheugen nodig.

### Achtergrond verwijderen

![Tabblad Kunstmatige intelligentie, met Achtergrond verwijderen bovenaan.](imagens/en/remover-fundo.jpg)

Scheidt de persoon van de achtergrond en maakt de achtergrond transparant, of vervangt deze door iets anders. Gebruik het tabblad **Lokale AI**, met **Achtergrond verwijderen met AI**. De afbeelding boven de knop toont het resultaat: de uitgeknipte persoon, op het schaakbordpatroon dat transparantie aangeeft.

- **Nieuwe achtergrond**: kies **Transparant**, **Egale kleur**, **Vervaging** of **Afbeelding of video uit de bibliotheek**. Bij die laatste kiest u het bestand bij **Achtergrondmedia**.
- **Behouden**: laat de persoon (voorgrond) of de achtergrond staan, om de persoon te verwijderen.
- **Aanpassingen**: de drempel van het masker, het inkrimpen of uitbreiden van de rand, het verzachten van de rand en het verzachten tussen frames staan op het tabblad **Effecten**, onder **Toegepaste effecten**. Het verzachten tussen frames vermindert het trillen van de rand van het ene frame naar het andere.

Het model is vooral getraind op portretten. In scènes met voorwerpen die op mensen lijken, kan het delen van de achtergrond behouden.

Gebruik **Maskers op de achtergrond berekenen** om de hele clip vooraf te verwerken. Zo verlopen het afspelen en het exporteren sneller. Het resultaat wordt in de cache opgeslagen.

Gebruik **Persoon volgen met AI** om een volging van de persoon te maken. Daarna kunt u op het tabblad **Compositie** teksten of grafische elementen aan haar koppelen.

### Ondertitels genereren

![Tabblad Lokale AI, sectie Automatische ondertitels: de spraaktaal en de knop Ondertitels genereren.](imagens/en/ia-local-legendas.jpg)

Maakt automatisch ondertitels op basis van de spraak in de clip.

1. Selecteer de clip en ga naar het tabblad **Lokale AI**.
2. Kies bij **Spraaktaal** Portugees, Engels, Spaans, Frans, Duits of de automatische taal. De lijst staat standaard op de geselecteerde interfacetaal.
3. Klik op **Ondertitels genereren met AI**.
4. De ondertitels verschijnen op het ondertitelspoor. Controleer ze in de **Ondertitel-editor**.

De herkenning draait op de processor en duurt ongeveer 4 minuten voor een video van 10 minuten. Volg de voortgang op de voortgangsbalk van het tabblad.

### Stem isoleren en ruis verminderen

![Tabblad Lokale AI, sectie Stem: de originele audio dempen, de stem isoleren en ruis verminderen, met de intensiteit.](imagens/en/ia-local-isolar-voz.jpg)

- **Stem isoleren met AI**: scheidt de stem van de omgeving. Het programma maakt twee nieuwe sporen aan, één met de stem en één met de omgeving.
- **Ruis verminderen met AI**: vermindert de achtergrondruis, met de gekozen **Sterkte van ruisonderdrukking**. Handig voor opnames met gesis of gezoem.
- **Stem verbeteren**: voegt aan de stapel van de audioclip ruisonderdrukking, equalizer (afsnijding van lage tonen en presence) en compressor toe, al afgesteld. De regelaars **Helderheid** en **Rijkdom** (0 tot 100) passen de effecten meteen aan, tijdens het afspelen. Er wordt geen audiobestand herschreven, en de effecten blijven bewerkbaar op het tabblad **Effecten**; **Verbetering verwijderen** haalt ze allemaal in één keer weg.
- **Kant-en-klare scenario's**: **Vlog buiten** (meer ruisonderdrukking en afsnijding van lage tonen, voor wind en verkeer), **Groepsinterview** (gelijkmatiger stemmen, zonder galm), **Voice-over binnenshuis** (volle, warme stem, met korte galm) en **Stem met achtergrondmuziek**. Elk scenario kiest alleen de waarden van **Helderheid**, **Rijkdom** en **Verfraaiing**; daarna past u ze naar wens aan. Bij **Stem met achtergrondmuziek** zoekt het programma ook de spraak in de stemclip (model voor spraakdetectie) en verlaagt het de muziek die tegelijk op een ander audiospoor speelt in de fragmenten met spraak, zoals bij **Dempen onder spraak**. Zonder muziek of zonder het model wordt alleen de stem aangepast en waarschuwt het programma.
- **Kalibratie en AI in de scenario's**: met **Kalibreren op de audio van de clip** ingeschakeld meet het programma het oorspronkelijke geluid (achtergrondruis, laag gerommel zoals wind en verkeer, toon van de stem, volumeverschillen en galm van de ruimte) en stemt het **Helderheid**, **Rijkdom** en **Verfraaiing** af op die metingen, in plaats van vaste waarden te gebruiken; zonder duidelijke spraak gebruikt het de waarden van het scenario. Met **Ruis eerst verminderen met AI** gaat de audio één keer door de AI-ruisonderdrukking (GTCRN), naar een nieuw spoor (het origineel wordt gedempt als het vakje Originele audio dempen is aangevinkt), en de realtime-effecten gaan naar de nieuwe audio, zonder de gewone ruisonderdrukking. Bij **Stem met achtergrondmuziek**, als de muziek in hetzelfde spoor is gemengd, scheidt het programma stem en omgeving met hetzelfde model, behandelt de stem en verlaagt de omgeving in de fragmenten met spraak. Dit vereist het model voor stemverbetering; **Ongedaan maken** (Ctrl+Z) draait elke stap terug.
- **Stem verfraaien**: geeft de stem warmte, glans en een korte galm, ook in realtime, met de regelaar **Verfraaiing** (0 tot 100) en de knop **Verfraaiing verwijderen**. De AI-ruisonderdrukking (GTCRN) blijft een stap die het fragment verwerkt en één keer wordt toegepast; de verbetering en de verfraaiing zijn realtime-effecten.

Deze bewerkingen worden uitgevoerd op de audio van de clip, zoals die op de tijdlijn klinkt. Met het vinkje **Originele audio dempen** hoort u het oude geluid niet samen met het nieuwe.


![Tabblad Lokale AI: Stem, Stem verbeteren (kant-en-klare scenario's, helderheid en rijkdom) en Stem verfraaien.](imagens/en/ia-local-voz.jpg)

### Segmenten zonder spraak verwijderen

Zoekt de segmenten zonder spraak en verwijdert ze uit de clip. Gebruik **Minimale pauze** om de kortste pauze in te stellen die wordt geknipt, en klik daarna op **Segmenten zonder spraak verwijderen met AI**. Deze functie heeft het model Silero VAD nodig; zonder dit model is de knop niet beschikbaar. Om stiltes zonder AI te knippen, gebruikt u het tabblad **Audio** (**Stiltes verwijderen**).

### Scènes detecteren

Zoekt de scènewisselingen van de video en maakt bij elke wisseling een markering.

1. Selecteer de clip en ga naar het tabblad **Lokale AI**.
2. Stel de **Gevoeligheid voor scènes** in. Hoe hoger, hoe meer scènes er worden gevonden.
3. Vink **De clip splitsen bij elke scène** aan als u wilt dat de clip bij elke scène wordt geknipt.
4. Klik op **Scènes detecteren**.

### Afbeelding verbeteren

Vergroot een foto 2× door de details te reconstrueren. Selecteer de afbeelding, ga naar het tabblad **Lokale AI** en klik op **Afbeelding verbeteren met AI**. Als het model nog niet is geïnstalleerd, verschijnt de knop **Het verbeteringsmodel installeren** op het tabblad zelf. De clip gebruikt daarna de nieuwe afbeelding. Om terug te gaan naar het origineel, gebruikt u **Ongedaan maken**. Zonder het Swin2SR-model gebruikt de functie een van de al geïnstalleerde modellen voor videovergroting (Real-ESRGAN of APISR): foto's tot 2 megapixel worden 4× groter en grotere worden 2×.

Vergroot het stuk van de videoclip 4× door de details te reconstrueren, en maakt een nieuwe video (met de originele audio) die de clip daarna gebruikt; om terug te gaan naar het origineel gebruikt u **Ongedaan maken**. Selecteer de clip, ga naar het tabblad **Lokale AI**, sectie **Video vergroten (4×)**, kies het model en klik op **Video vergroten**. De toepassing beoordeelt uw computer (videokaart, geheugen) en geeft het meest geschikte model aan, met een tijdschatting: **Real-ESRGAN snel** is voor gewone video's en computers zonder aparte videokaart; **Real-ESRGAN volledig** geeft de beste getrouwheid bij echte video's, maar vraagt een aparte videokaart; **APISR** is voor anime en tekenfilms. De optie **Beperken tot 4K** beperkt het resultaat tot 3840 × 2160 wanneer 4× daarboven zou uitkomen. Het werk draait op deze computer, frame voor frame, en kan worden geannuleerd.


![Tabblad Lokale AI: Video vergroten (4×), met de aanbeveling van het model voor de computer, de geschatte tijd en de knop om het model te installeren.](imagens/en/ia-local-ampliar.jpg)

### Een verwerking annuleren

Terwijl een AI-functie draait, verschijnt een voortgangsbalk. Klik op **AI-verwerking annuleren** om te stoppen.

### Virtuele assistent

Beantwoordt vragen over het programma en over videobewerking, op basis van deze handleiding, in de taal van het programma en zonder internet. Open de assistent via **Help › Virtuele assistent** (Shift+F1): het paneel verschijnt rechts van de editor. Typ de vraag en druk op Enter (Shift+Enter maakt een nieuwe regel); zonder gesprek stelt het paneel enkele vragen voor. De assistent opent ook binnen het AI-centrum, met de knop **Virtuele assistent**.

![Virtuele assistent die een vraag beantwoordt, met het aangegeven gedeelte van de handleiding.](imagens/en/assistente.jpg)

- Naast de handleiding kent de assistent de **AI's van de editor**: de aanbieders, de modellen, wat elk doet, de prijzen en de parameters van het **AI-centrum**, en de **lokale AI's** (wat elk model mogelijk maakt, grootte, licentie en gebruik). Vraag bijvoorbeeld "welk model genereert video op basis van tekst en wat kost het bij elke aanbieder?", "welke lokale AI vermindert de ruis van de stem?" of "lokale AI of AI in de cloud: wat kies ik?". De waarden komen uit de catalogus in gebruik, met de datum van controle; de assistent verzint geen prijs die de catalogus niet bevat.
- Met het taalmodel **Phi-4-mini** geïnstalleerd schrijft de assistent een kort antwoord, met alleen de fragmenten van de handleiding die hij heeft gevonden, en toont hij de **Bron in de handleiding**: klik erop om de handleiding bij dat gedeelte te openen. De stopknop onderbreekt het antwoord.
- Zonder het model toont de assistent de gedeelten van de handleiding die het onderwerp behandelen, elk met een fragment en de knop **Openen in de handleiding**. De melding bovenaan het paneel installeert het model (ongeveer 3,2 GB, eenmalig gedownload van de officiële bronnen) zonder de editor te verlaten; **Nu niet** verbergt de melding.
- Het model gebruikt de videokaart wanneer het **AI-apparaat** op **GPU (DirectML)** staat (onder **Instellingen › Prestaties**), anders de processor. De eerste vraag duurt een paar seconden langer, omdat het model wordt geladen; bij het sluiten van het paneel verdwijnt het uit het geheugen.
- **Nieuw gesprek** wist het gesprek. De antwoorden kunnen fouten bevatten: controleer ze in het aangegeven gedeelte.

## AI-centrum (AI in de cloud)

Het **Centrum voor externe en cloud-AI's** brengt de AI die op uw computer draait en de AI in de cloud samen op één plek. Open het via **Hulpmiddelen › Centrum voor externe en cloud-AI's**. AI in de cloud is **optioneel en staat uit**: zolang u die niet inschakelt, verlaat niets uw computer, en de editor en alle hierboven beschreven AI-functies werken gewoon, ook zonder internet. De knop **Virtuele assistent**, rechts in de tabbalk van het Centrum, opent de assistent in een paneel rechts, over de inhoud; hij antwoordt op basis van de handleiding en de catalogus van AI's.

![Overzicht van het Centrum voor externe en cloud-AI's, met de aanbieder, de uitgaven van de maand en de snelle acties.](imagens/en/central-visao-geral.jpg)

Het Centrum heeft negen onderdelen, in tabbladen bovenaan: **Overzicht**, **Bibliotheek**, **Aanbieders**, **Modelcatalogus**, **Vergelijker**, **Kostensimulator**, **Verbruiksgeschiedenis**, **Taken** en **AI-instellingen**. De knop **Terug naar de editor** keert terug naar het bewerkingsvenster. De volgende paragrafen leggen elk onderdeel uit; voor de stap-voor-stapuitleg van een volledig voorbeeld, zie **Voorbeeld: video en afbeelding met externe AI**.

- **Wat is de cloud.** Aanbieders zoals OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, Magnific, HeyGen, Kie.ai en ElevenLabs bieden modellen die beelden, video en stem genereren of teksten schrijven. Om ze te gebruiken hebt u een API-account **bij de aanbieder zelf** nodig, met aparte facturering: abonnementen van consumentenapps (zoals ChatGPT Plus of Claude Pro) geven geen toegang tot de API's.
- **Overzicht.** Toont of de cloud aan of uit staat (**Cloud in- of uitschakelen**), hoeveel aanbieders zijn verbonden en hoeveel toegangen klaar zijn, de uitgaven van de maand ten opzichte van de limiet en de **Snelle acties**: **Video maken**, **Afbeelding maken**, **Script maken** en **Voice-over (TTS)**. Het informatievak bovenaan sluit met de **✕** en verschijnt niet meer. Zolang er geen API-sleutel is ingevoerd, zijn de snelle acties, de **Vergelijker** en de **Kostensimulator** uitgeschakeld (de tip "Geen aanbieder ingeschakeld" legt het uit).
- **Uitschakelen.** Schakel de algemene schakelaar uit om alles te blokkeren, of schakel een aanbieder uit. Het lokale verloop wissen wist niet wat de aanbieder heeft bewaard: raadpleeg zijn beleid.

### Aanbieders, catalogus, vergelijker en simulator

![Onderdeel Aanbieders, met de API-sleutel, het saldo en de status van elke aanbieder.](imagens/en/central-provedores.jpg)

Kies in **Aanbieders** de aanbieder, plak de API-sleutel in **Plak de API-sleutel** en klik op **Sleutel opslaan**: het programma test de sleutel bij de aanbieder en schakelt de cloud en die aanbieder in (u kunt ze uitschakelen wanneer u wilt). De sleutel wordt bewaard in de wachtwoordkluis van het systeem (Credential Manager in Windows, Secret Service in Linux), nooit in een configuratie- of projectbestand. Als het systeem geen kluis heeft, is AI in de cloud niet beschikbaar; de rest van het programma verandert niet. **Sleutel verwijderen** wist de sleutel uit de kluis. Elke aanbieder toont de tekst **Klaar voor gebruik** met het echte saldo van het account wanneer de aanbieder er een opgeeft (in dollars, tegoeden of tekens, afhankelijk van de aanbieder) of het bedrag dat nog binnen uw kostenlimieten past.

Er zijn drie aanbieders toegevoegd: **Alibaba** (Model Studio, met de modellen Wan 3.0, Wan 2.7 en Wan 2.6), **BytePlus** (ModelArk, met Seedance 2.5, 2.0 en 1.0) en **Vidu** (Vidu Q3 Pro, Q3 Turbo en Q3 Pro Fast). **Alibaba** scheidt de bronnen per regio, en de API-sleutel, het ingeschakelde model en het adres moeten uit dezelfde regio komen. Daarom heeft de kaart van Alibaba, in **Aanbieders**, de regiobeheerder: kies de **Regio** (Singapore, Peking, Virginia, Tokio, Frankfurt of Hongkong), vul de **Workspace ID** en de **API-sleutel** in en klik op **Bewaren en valideren**. Het programma stelt zelf het juiste adres van de regio samen (u typt geen adres), toont de modellen die erin beschikbaar zijn, valideert de verbinding en bewaart de sleutel alleen in de kluis van het systeem, één per regio. Er kan meer dan één regio worden ingesteld; kies bij het verzenden van een verzoek in welke het gaat. De knoppen **?** naast **Regio**, **Workspace ID** en **API-sleutel** leggen elke identificatie uit en waar u die vindt in de console van de aanbieder. De prijzen van Vidu en BytePlus zijn schattingen, omgerekend uit de officiële tabellen, en verschijnen als wachtend op validatie totdat ze met een echte sleutel zijn gecontroleerd. Tip over Alibaba: de **Workspace ID** is het eerste deel van de **API Host** die de console toont in Workspace Management (in het adres `meu-workspace.ap-southeast-1.maas.aliyuncs.com` is dat `meu-workspace`); u kunt ook de hele API Host in het veld plakken. Gebruik niet de **AccessKey ID** (begint met `LTAI`), want dat is een andere referentie. **BytePlus** genereert nu ook **afbeeldingen** (Seedream 5.5, 5.0 Pro, 5.0 Flash, 5.0 Lite, 4.5 en 4.0) en **audio** (Seed-Audio 1.5: tekst naar audio, referentieaudio of -afbeelding en scheiden van sporen; bij het scheiden komen alle sporen in de bibliotheek van het project). **Vidu** biedt nu video Q4 Preview, Q3, Q2, Q1 en 2.0 (ook met referentieafbeeldingen), **afbeeldingen** (Q2 en Q1) en **audio** (Audio 1.0, tekst naar audio en geluidseffecten met timing). Als u een taak **Annuleert** die de aanbieder niet kan annuleren, blijft de toepassing de taak volgen en downloadt ze het resultaat zodra het klaar is (de taak kan in rekening worden gebracht); een tweede klik op **Annuleren** stopt met wachten. **Vidu gebruiken:** de API van Vidu is een apart product, gefactureerd in **tegoeden** die in pakketten worden gekocht op de site van het platform (platform.vidu.com); een abonnement op de site of de gewone app van Vidu geeft geen API-tegoeden. Maak het account aan, genereer de **API-sleutel** in de console, koop tegoeden en plak de sleutel in de kaart van Vidu, in **Aanbieders**. Elke generatie verbruikt tegoeden van het account, en de toepassing toont de schatting voordat ze verzendt. De prijzen in de toepassing zijn schattingen die op validatie wachten (1 tegoed komt overeen met US$ 0,005 in de officiële tabel; de pakketten kunnen per tegoed goedkoper uitvallen). Zonder tegoeden op het account wordt de generatie niet uitgevoerd.

![Modelcatalogus, met de filters, de lijst met modellen en het formulier van het gekozen model.](imagens/en/central-catalogo.jpg)

De **Modelcatalogus** toont elk model één keer, met de aanbieders die het aanbieden, de prijzen van elk en de mogelijkheden van elke toegang. Gebruik de **Filters** (**Aanbieder**, **Soort inhoud** en **Wat het model doet**), de zoekopdracht **Zoek model, mogelijkheid of beschrijving…**, het filter **Weergeven** (alle, ingeschakelde of niet-ingeschakelde) en **Sorteren op**; **Filters wissen** begint opnieuw. Elk model toont of het **Ingeschakeld** of **Niet ingeschakeld** is. Een toegang die nog niet met een echte sleutel is gevalideerd, staat als wachtend op validatie; hij kan worden gebruikt zodra de aanbieder een sleutel heeft, maar de verzending kan mislukken, en het programma waarschuwt daarvoor voordat u toestemming geeft. Als u een model kiest, toont het formulier ernaast de velden ervan (prompt, beeldverhouding, duur, referentiebestanden…), met de knop **?** die elk veld uitlegt, en limieten die het programma controleert vóór de verzending. Om een model uit de keuzelijsten (**AI op afstand** in de editor en **Deze afbeelding animeren**) te halen zonder het uit de catalogus te verwijderen, opent u het model en klikt u op **Dit model uit de lijsten verbergen**. Om het weer te zien, kiest u **Verborgen** in het filter **Weergeven** en klikt u op **Dit model in de lijsten tonen**.

![Prijsvergelijker, met de laagste prijs tussen de aanbieders van hetzelfde model.](imagens/en/central-comparador.jpg)

De **Prijsvergelijker** zet de aanbieders die hetzelfde model aanbieden naast elkaar en markeert de **Laagste prijs**. De **Kostensimulator** schat een bewerking voordat u verzendt: kies het model, de **Hoeveelheid** (seconden video, afbeeldingen, tekens…) en het aantal **× uitvoeringen**, en zie de geschatte kosten, samen met de uitgaven van de maand. Op deze schermen wordt niets verzonden. De waarden zijn schattingen; de facturering komt van de aanbieder en kan afwijken.

![Kostensimulator, met de schatting van een videogeneratie.](imagens/en/central-simulador.jpg)

### Een verzoek verzenden en de toestemming

Kies het model in de **Modelcatalogus**, vul het formulier in en klik op verzenden. **Toestemming bij elke verzending:** voordat er iets wordt verzonden, toont het programma een venster met de aanbieder en het bestemmingsadres, het model, de bestanden en de tekst die worden verzonden, het doel, de geschatte kosten en wat bekend is over de bewaring van gegevens. Alleen **Verzenden** geeft toestemming, en die geldt alleen voor die ene verzending: als bestand, model of doel verandert, vraagt het programma opnieuw. Er is nooit automatisch verzenden en nooit een stille overschakeling van de lokale AI naar de cloud.

![Toestemmingsvenster, met de aanbieder, het model, de verzonden tekst en de geschatte kosten.](imagens/en/central-consentimento.jpg)

- **Invoerbestanden.** Sommige modellen accepteren afbeeldingen, video's of audiobestanden als referentie. In het formulier van het model opent **Bestand kiezen…** de bestandskiezer van het systeem en toont **Uit de bibliotheek** de media van het geopende project. Het programma controleert de extensie, het type en de inhoud (een hernoemd bestand wordt geweigerd) en toont in het toestemmingsvenster alleen de naam, het type en de grootte van elk bestand, nooit de map. Sommige aanbieders bewaren het verzonden bestand in uw account totdat het wordt verwijderd: het programma verwijdert het wanneer de taak is afgerond en probeert het later opnieuw als er op dat moment geen verbinding is. Zolang het daar staat, neemt het bestand ruimte in beslag in uw account bij de aanbieder.
- **Budget.** Stel in **AI-instellingen** kostenlimieten in per bewerking, per dag en per maand. Het programma blokkeert een verzending die de limiet zou overschrijden en standaard ook een verzending met een onbekende prijs (**Verzending blokkeren wanneer de prijs onbekend is**). De **Verbruiksgeschiedenis** toont wat is geschat en wat de aanbieder heeft gemeld.

![AI-instellingen, met de algemene schakelaar van de cloud en de kostenlimieten.](imagens/en/central-configuracoes.jpg)

### Taken, Bibliotheek en Verbruiksgeschiedenis

Video- en beeldgeneratie duurt meestal minuten. Onder **Taken** volgt u de status van elk verzoek (bezig, voltooid, mislukt) en, als de aanbieder dat toestaat, annuleert u. Als de aanbieder geen annulering biedt, waarschuwt het programma dat alleen het volgen is onderbroken en dat de aanbieder de taak nog kan afronden en in rekening brengen. Als de verbinding tijdens de verzending wegvalt, staat de taak als onzeker en wordt ze **niet automatisch opnieuw verzonden**, zodat u niet dubbel betaalt: controleer de status voordat u het opnieuw probeert. Aanbieders bewaren resultaten maar kort; haal het bestand op zodra de taak klaar is. Het tabblad toont de taken van de laatste 48 uur; taken die langer geleden zijn beëindigd, verdwijnen uit de takengeschiedenis (het geregistreerde verbruik en de bestanden van de Bibliotheek blijven). **Vernieuwen** raadpleegt de aanbieders, **Voltooide wissen** en **Mislukte wissen** verwijderen de beëindigde of mislukte taken uit de geschiedenis (met bevestiging), en **Selectie verwijderen** (Delete) wist de gekozen taken.

![Cloudtaken, met een voltooide video en afbeelding, een lopende taak en een mislukte.](imagens/en/central-tarefas.jpg)

- **Resultaat.** Elke voltooide taak toont, onder de kosten, het type en de naam van het gegenereerde bestand. **Invoegen in takenlijn** downloadt het bestand, controleert het type en de grootte en plaatst het in de **Testviewer**, naast de lijst: een monitor en een takenlijn (dezelfde tijdlijn als die van de editor) van een tijdelijk project, alleen voor de pagina, dat het geopende project niet aanraakt en verdwijnt als u de pagina verlaat. Gebruik het om te zien en te horen wat de AI heeft gegenereerd voordat u beslist. **Invoegen op de tijdlijn** importeert het bestand in de bibliotheek van het project, in de categorie **AI (cloud)** (het project bewaart waar het vandaan komt, maar niet de tekst van het verzoek), en plaatst het op de cursor, op een vrij en ontgrendeld spoor (of op een nieuw spoor); **Ongedaan maken** maakt het ongedaan. **Annuleren** en **Verwijderen** staan naast elkaar, even groot.
- **Bibliotheek.** Wanneer een taak is voltooid, downloadt het programma het resultaat automatisch, slechts één keer, naar de map **Library**, binnen de ingestelde projectenmap (de naam van de map is altijd deze, in elke taal), in een submap per aanbieder, die het programma aanmaakt als ze niet bestaan. Het bestand heet "datum tijd model type naam ontvangen van de aanbieder", met de datum zonder schuine strepen of dubbele punten. De Bibliotheek wordt door alle projecten gedeeld. Het onderdeel **Bibliotheek** (direct na Overzicht) toont de resultaten met een miniatuur links, filters voor datums, aanbieder en **Type** (elke optie toont hoeveel resultaten er zijn), en elke regel heeft **Verwijderen** (wist het bestand van de computer), **Invoegen in de bibliotheeklijn** (toont in de viewer van de Bibliotheek, die een eigen lijn heeft, gescheiden van het onderdeel Taken, zonder het project aan te raken) en **Invoegen op de tijdlijn** (importeert in het geopende project en plaatst aan het einde van de reeks).

![Bibliotheek met resultaten van de AI's, met de miniaturen, de filters en de knoppen van elk resultaat.](imagens/en/central-biblioteca.jpg)

De **Verbruiksgeschiedenis** toont elke bewerking met datum en tijd, het model, de aanbieder, het type en het bestand, en het bedrag met de herkomst (geschat of opgegeven door de aanbieder). Kies de periode in **Van** en **Tot** (de huidige maand is geselecteerd) en de aanbieder; het **Totaal van de periode** en het verbruik van elke aanbieder staan boven de lijst.

![Verbruiksgeschiedenis, met de filters, het totaal van de periode en de lijst met bewerkingen.](imagens/en/central-historico.jpg)

### Externe AI in de editor

Het tabblad **Externe AI** van het paneel Eigenschappen (rechts) stuurt verzoeken naar de externe AI's zonder het bewerken te verlaten. Kies een model uit die van de ingeschakelde aanbieders, gebruik als invoer de op de tijdlijn geselecteerde clip (het hele bestand) of media van het tabblad Bibliotheek, schrijf het verzoek en verzend. De verzending vraagt om uw toestemming en verschijnt ook in het Centrum (Taken, Verbruiksgeschiedenis en Bibliotheek). Wanneer de taak is voltooid, wordt het resultaat gedownload, komt het automatisch in de bibliotheek van het project en wordt het op de tijdlijn geplaatst, en de editor meldt dat; **Controleren in de monitor** toont het resultaat in de monitor, en **Invoegen op de tijdlijn** brengt het naar het project. **Ongedaan maken** maakt het invoegen ongedaan.

**Deze afbeelding animeren.** Bovenaan het tabblad **Externe AI** verandert de kaart **Deze afbeelding animeren** een **afbeeldingsclip** van de tijdlijn in een korte video. Selecteer de clip, kies het **AI-model** (alleen de modellen die afbeeldingen animeren en waarvan de aanbieder al een sleutel heeft, verschijnen; kies bij aanbieders per regio, zoals Alibaba, ook de **Regio**), schrijf, als u wilt, hoe de afbeelding moet bewegen en pas de **Duur** en de **Resolutie** aan binnen de limieten van het model. Het scherm toont de geschatte kosten (of **Prijs niet bevestigd**, wanneer de catalogus de prijs niet bevat) en waarschuwt waarheen de afbeelding wordt verzonden.

- De verzending gebeurt pas nadat u in het dialoogvenster hebt bevestigd, dat de aanbieder, het model, de bestemming, de geschatte kosten, de duur en de resolutie toont en waarschuwt dat de afbeelding naar de cloud wordt verzonden. Zonder bevestiging verlaat niets de computer. Met de cloud uitgeschakeld of zonder sleutel is de knop uitgeschakeld en geeft het scherm de reden en leidt het naar **Aanbieders**.
- De taak loopt door, ook als u de toepassing sluit: bij het heropenen verschijnt ze weer in **Animaties**, waar u **Nu controleren**, **De video importeren** of **Verwerpen** kunt kiezen. Er wordt geen sleutel of ondertekend adres in het project bewaard.
- De gegenereerde video komt als **nieuwe media** in de bibliotheek (met de herkomst geregistreerd) en, als de optie is aangevinkt, op de tijdlijn direct na de oorspronkelijke clip. De oorspronkelijke afbeelding wordt niet gewijzigd. **Annuleren of niet meer wachten** annuleert bij de aanbieder wanneer die dat toestaat; wanneer dat niet kan, stopt het alleen met volgen, en de aanbieder kan de taak nog afronden en in rekening brengen.
- Alleen afbeeldingen kunnen hier worden geanimeerd. Om een frame van een video te animeren, exporteert u het frame als afbeelding en importeert u het.

![Tabblad Externe AI van de eigenschappen, met een gekozen videomodel en het verzoek.](imagens/en/ia-remota-editor.jpg)

### Voorbeeld: video en afbeelding met externe AI

Dit voorbeeld gebruikt twee modellen van verschillende aanbieders. Schakel voordat u begint de cloud in en sla de API-sleutel van elke aanbieder op, zoals beschreven in **Aanbieders, catalogus, vergelijker en simulator**.

1. **Video van 4 seconden met twee mensen die op het strand lopen (Seedance 2.0 Mini).** Kies in de **Modelcatalogus** het **Seedance 2.0 Mini** en een aanbieder met een sleutel (bijvoorbeeld die met de laagste prijs in de **Vergelijker**). Schrijf het verzoek (bijvoorbeeld "twee mensen die samen lopen op een strand bij zonsondergang, zachte golven, wijd shot"), kies de resolutie 720p, de duur van 4 seconden en schakel, als u wilt, het gegenereerde geluid uit. Controleer de kostenraming (ongeveer $ 0,33 voor 4 seconden in 720p) en klik om te verzenden.
2. **Afbeelding van een tiener in het bos (Nano Banana 2).** Kies **Nano Banana 2**, schrijf het verzoek (bijvoorbeeld "realistisch portret van een tiener in een groen bos, zacht licht tussen de bomen") en verzend.
3. Controleer in het toestemmingsvenster de aanbieder, de tekst en de kosten en klik op **Verzenden**. Volg de voortgang in **Taken**: de video duurt meestal een of twee minuten, en de afbeelding seconden.
4. Wanneer de taken zijn voltooid, wordt het resultaat gedownload naar de **Bibliotheek**. Gebruik **Invoegen in takenlijn** om te zien en te horen voordat u beslist en **Invoegen op de tijdlijn** om het naar het project te brengen.

![Beeld van de voorbeeldvideo gegenereerd met Seedance 2.0 Mini: twee mensen die op het strand lopen.](imagens/en/ia-exemplo-video.jpg)

![Voorbeeldafbeelding gegenereerd met Nano Banana 2: een tiener in het bos.](imagens/en/ia-exemplo-imagem.jpg)

## De video exporteren

Exporteren is het maken van het definitieve videobestand. Klik op **Exporteren** rechtsboven in het venster, of gebruik **Bestand › Exporteren…** (sneltoets Ctrl+E).

### Exportsjablonen

In de lijst links in het exportvenster kiest u een sjabloon. Elk sjabloon heeft al de juiste instellingen voor een platform:

![Venster Video exporteren met de exportsjablonen en de parameters.](imagens/en/exportacao.jpg)

- YouTube
- YouTube Shorts
- Instagram Feed
- Instagram Reels
- TikTok
- WhatsApp Status
- WhatsApp-delen
- Facebook Feed
- Facebook Reels
- Presentaties
- Desktops en laptops
- Aangepaste export

Pas de parameters aan en klik desgewenst op **Opslaan als nieuw sjabloon…** om uw configuratie te bewaren. Eigen sjablonen krijgen het label "Mijn sjabloon" en kunnen worden bewerkt, gedupliceerd of verwijderd. Standaardsjablonen kunnen niet worden verwijderd, maar u kunt **Standaard herstellen** gebruiken om de oorspronkelijke configuratie van een sjabloon terug te zetten, of **Alles herstellen**.

### Parameters

- **Bestandsformaat**: MP4, MOV (QuickTime), MKV, WebM, AVI, MPEG-2 (.mpg) en geanimeerde GIF. Niet elk formaat ondersteunt alle codecs. Als de combinatie niet mogelijk is, waarschuwt het venster.
- **Encoder**: **Automatisch (videokaart indien beschikbaar)**, **Videokaart** of **Software (meest compatibel)**. De modus Software is het veiligst voor bestanden die op elk apparaat moeten kunnen worden afgespeeld.
- **Videocodec**: H.264 (AVC), H.265 (HEVC), AV1, VP9, Apple ProRes, FFV1, QuickTime Animation, Motion JPEG, MPEG-2 of GIF. Kies voor de meeste gevallen H.264.
- **Profiel**: Standaard, High, Main of Baseline van de codec. Laat Standaard staan als u het niet weet.
- **Bitratebeheer**: **Variabele bitrate (VBR)**, **Constante bitrate (CBR)** of **Constante kwaliteit**. Bij constante kwaliteit gebruikt u waarden tussen 18 en 23; lagere getallen betekenen betere kwaliteit.
- **Videobitrate (kbps)**: hoe hoger, hoe beter de kwaliteit en hoe groter het bestand. Gebruik voor internet de waarde die het sjabloon voorstelt.
- **Resolutie**: vink **De projectresolutie gebruiken** aan of geef de breedte en de hoogte in pixels op.
- **Framesnelheid**: **Uit het project**, of een van de standaardsnelheden (23,976, 24, 25, 29,97, 30, 50, 59,94 en 60 FPS).
- **Audiocodec**, **Samplefrequentie** (44,1 kHz, 48 kHz of 96 kHz), **Kanalen** (Mono, Stereo of 5.1) en **Audiobitrate (kbps)**.
- **Transparantie exporteren (alfakanaal)**: behoudt de transparante achtergrond. Gebruik dit met ProRes 4444, QuickTime Animation, FFV1, VP9 of GIF.

### Interval en splitsen van het bestand

- **Interval**: kies **Volledige reeks** om het hele project te exporteren, of **Aangepast bereik** om alleen een fragment te exporteren. Stel het **Begin** en het **Einde** in, of gebruik **Begin bij afspeelkop**.
- **Splitsen in bestanden**: splitst de export in delen van maximaal een bepaalde duur in seconden, of met een limiet in MB. Handig voor platforms met een groottelimiet.

### Ondertitels bij export

Kies bij **Ondertitels** **Geen**, **SubRip (.srt)** of **WebVTT (.vtt)** om naast de video een ondertitelbestand op te slaan. Vink **Ondertitels in de video tekenen (ingebrande ondertitels)** aan om de ondertitels in het beeld op te slaan.

### Bestemming en start

1. Kies de **Doelmap** en de **Bestandsnaam**.
2. Vink **Op de achtergrond renderen** aan als u door wilt blijven bewerken terwijl de video wordt gegenereerd.
3. Klik op **Exporteren** om te starten.

### Renderwachtrij

Elke export komt in de renderwachtrij. Open de wachtrij met de knop **Renderwachtrij** of via **Bestand › Renderwachtrij…**. Voor elk item toont de wachtrij de status, de voortgang, de snelheid en de resterende tijd:

- **In de wachtrij**: wacht op de beurt.
- **Renderen**: bezig.
- **Voltooid**: klaar. Gebruik **Geëxporteerd bestand openen** of **In map tonen**.
- **Onderbroken**: kan worden hervat met **Hervatten**. Bij hervatten gebruikt het programma de blokken die al zijn gegenereerd.
- **Mislukt**: het bericht legt de reden uit.
- **Geannuleerd**: door de gebruiker onderbroken.

Gebruik **Export annuleren** om een item te stoppen, **Uit de wachtrij verwijderen** om het uit de lijst te halen, en **Voltooide wissen** om de klaarstaande items leeg te maken.

## Opslaan, automatisch opslaan en herstel

![Tabblad Algemeen van de instellingen, met het automatisch opslaan.](imagens/en/salvar.jpg)

### Het project opslaan

- **Bestand › Opslaan** (Ctrl+S): schrijft de wijzigingen naar het projectbestand.
- **Bestand › Opslaan als…** (Ctrl+Shift+S): slaat een kopie van het project op met een andere naam of in een andere map. Het project krijgt de bestandsnaam, die in de titel van het venster verschijnt.
- **Bestand › Reservekopie maken**: maakt op dit moment een reservekopie van het project. Het programma bewaart tot 10 kopieën van elk project, in de map met reservekopieën van de app.

Het projectbestand heeft de extensie .med. De bestanden van de originele media worden door het programma niet gewijzigd.

### Automatisch opslaan

Standaard slaat het programma elke 5 minuten een herstelkopie op. U kunt deze optie uitschakelen of het interval wijzigen via **Hulpmiddelen › Instellingen…**, op het tabblad **Algemeen**.

De herstelkopie vervangt het projectbestand niet. Ze wordt alleen aangeboden wanneer het programma wordt geopend na een onverwachte afsluiting, zoals een stroomstoring of een vastloper.

### Een project herstellen

Als het programma is afgesloten zonder op te slaan, verschijnt bij het opnieuw openen de vraag "Project herstellen":

- **Ja**: opent het project met de laatste wijzigingen.
- **Nee**: opent een leeg project; de kopie blijft bewaard en wordt de volgende keer opnieuw aangeboden.

> Het wordt aanbevolen om regelmatig handmatig op Ctrl+S te slaan, ook met automatisch opslaan ingeschakeld.

## Instellingen en prestaties

![Venster Instellingen, op het tabblad Cache.](imagens/en/configuracoes.jpg)

Open de instellingen via **Hulpmiddelen › Instellingen…** (sneltoets Ctrl+,). De instellingen zijn verdeeld over vier tabbladen. Er wordt niets opgeslagen totdat u op **Opslaan** klikt.

### Tabblad Algemeen

- **Gebruiker › Volledige naam**: uw naam.
- **Systeemtaal › Taal**: Duits, Spaans, Frans, Engels, Portugees (Brazilië) of Portugees (Portugal). Bij de eerste keer starten gebruikt het programma de taal van Windows als die een van deze is, anders Engels. Bij opslaan start het programma opnieuw in de nieuwe taal: eerst wordt gevraagd naar niet-opgeslagen wijzigingen en daarna wordt het project opnieuw geopend als het is opgeslagen. De handleiding opent ook in de gekozen taal. Om een andere taal toe te voegen, klikt u op **Een nieuwe taal installeren**: het programma toont de talen die op de site zijn gepubliceerd, downloadt het gekozen pakket, controleert het en gebruikt het meteen, met de handleiding in dezelfde taal.
- **Thema**: **Donker**, **Licht** of **Zoals Windows**. U kunt ook wisselen met de knop **Thema** in de bovenste balk.
- **Controleren op updates › Maandelijks controleren**: **Ja** (standaard) of **Nee**. De datum van de laatste controle staat ernaast. Met **Ja** controleert het programma bij het openen zelfstandig of er een nieuwe versie is, als er meer dan 30 dagen zijn verstreken sinds de laatste controle. De aanvraag stuurt alleen de taal van de interface en het besturingssysteem; zonder internet verschijnt er niets.
- **Laatste project openen bij het starten**.
- **Standaardmappen**: de map van de projecten en de map van de exports.
- **Automatisch opslaan**: de herstelkopie in- of uitschakelen en het interval instellen.

De naam, de taal, het thema en de updatevoorkeur worden opgeslagen in het Windows-register, in `HKEY_CURRENT_USER\Software\Meu Editor de Vídeo`.

### Tabblad Prestaties

![Tabblad Prestaties, met de gedetecteerde hardware.](imagens/en/desempenho.jpg)

- **Gedetecteerde hardware**: toont de processor, het geheugen, de videokaarten, de schijven en of de videokaart video kan decoderen en coderen. Het programma geeft ook de beperkingen van de computer aan en een gebruiksadvies.
- **Voorbeeld**: de **Standaardkwaliteit van het voorbeeld** kan **Automatisch**, **Volledig**, **1/2 van de resolutie** of **1/4 van de resolutie** zijn. Bij de optie Automatisch kiest het programma op basis van de computer en het project, en verlaagt het tijdens het afspelen de resolutie als de computer het niet bijhoudt. Met **Geheugen voor voorbeeldframes** bepaalt u hoeveel ruimte wordt gebruikt om klaarstaande frames op te slaan.
- **Proxy's**: **Proxy's in het voorbeeld gebruiken wanneer beschikbaar** en **Proxy's automatisch genereren voor video's boven 1080p**.
- **Versnelling**: **De videokaart gebruiken om video te decoderen en coderen** en **De exportwachtrij op de achtergrond renderen**.
- **Kunstmatige intelligentie**: het **AI-apparaat** kan **GPU (DirectML), met terugval naar de CPU** of **Alleen CPU** zijn. Bij de GPU-optie wordt het model automatisch op de processor geladen als de kaart of het stuurprogramma faalt. Met de knop **AI-modellen beheren…** opent u het venster met de AI-modellen.

### Tabblad Cache

De cache bewaart miniaturen, golfvormen, proxy's en AI-maskers, zodat die niet opnieuw berekend hoeven te worden. Op dit tabblad ziet u hoeveel ruimte elk onderdeel gebruikt, stelt u de **Cachelimiet** in GB in (standaard 4 GB) en kunt u **De limiet nu toepassen** of **Cache wissen** gebruiken.

Wanneer de limiet wordt overschreden, worden de items die het langst niet zijn gebruikt verwijderd. Projecten en originele media worden door het opschonen van de cache nooit verwijderd.

### Tabblad Sneltoetsen

Dit tabblad toont alle acties van het programma, gegroepeerd per categorie. Om een sneltoets te wijzigen:

1. Klik op het veld van de sneltoets.
2. Druk op de nieuwe toetscombinatie.
3. Klik op **Opslaan**.

Als de combinatie al door een andere actie wordt gebruikt, waarschuwt het programma en laat het niet opslaan. Gebruik **Standaard** bij een actie om terug te gaan naar de oorspronkelijke sneltoets, of **Alle standaardwaarden herstellen** om alle wijzigingen ongedaan te maken. De menu's tonen altijd de sneltoets die in gebruik is.

## Sneltoetsen

Dit zijn de standaard sneltoetsen. U kunt ze wijzigen via **Hulpmiddelen › Instellingen… › Sneltoetsen**, behalve die voor schermopname, die vast zijn.

| Actie | Sneltoets |
|---|---|
| Nieuw project | Ctrl+N |
| Project openen | Ctrl+O |
| Opslaan | Ctrl+S |
| Opslaan als | Ctrl+Shift+S |
| Media importeren | Ctrl+I |
| Exporteren | Ctrl+E |
| Ongedaan maken | Ctrl+Z |
| Opnieuw | Ctrl+Y of Ctrl+Shift+Z |
| Instellingen | Ctrl+, |
| Gebruikershandleiding | F1 |
| Virtuele assistent | Shift+F1 |
| Afspelen / pauzeren | Spatie |
| Volledig scherm | F11 (Esc of F11 om af te sluiten) |
| Vorig frame | ← |
| Volgend frame | → |
| 1 seconde terug | Shift+← |
| 1 seconde vooruit | Shift+→ |
| Ga naar het begin | Home |
| Ga naar het einde | End |
| Vorige snede | ↑ |
| Volgende snede | ↓ |
| Clip splitsen op afspeelkop | S of Ctrl+K |
| Verwijderen | Delete of Backspace |
| Verwijderen en de ruimte sluiten | Shift+Delete |
| Kopiëren | Ctrl+C |
| Bijsnijden | Ctrl+X |
| Plakken | Ctrl+V |
| Dupliceren | Ctrl+D |
| Alles selecteren | Ctrl+A |
| Groeperen | Ctrl+G |
| Groepering opheffen | Ctrl+Shift+G |
| Markering toevoegen | M |
| Zoom van de schermopname (aan en uit) | Ctrl+Alt (één tik) |
| Magneet in- of uitschakelen | N |
| Inzoomen op de tijdlijn | Ctrl++ (plustoets) |
| Uitzoomen op de tijdlijn | Ctrl+- (mintoets) |
| Passend in venster | Shift+Z |
| Multicamera: camera 1 t/m 4 | Alt+1 t/m Alt+4 |
| Schermopname stoppen | F10 |
| Sluit het opnamevenster (zonder lopende opname) | Esc |

## Privacy

Meu Editor de Vídeo is ontworpen om op je computer te werken:

- Je video's, foto's, audiobestanden, teksten en projecten worden alleen op je computer verwerkt.
- De AI-functies draaien ook op je computer. Er wordt geen inhoud naar internet gestuurd, tenzij je de AI in de cloud inschakelt (zie hieronder).
- Het programma verzamelt geen gebruiksgegevens en stuurt geen telemetrie.
- Het programma werkt zichzelf niet bij: het controleert alleen of er een nieuwe versie is, en jij beslist of je die installeert.

Er zijn vier uitzonderingen. Bij **Help › Controleren op updates** (en elke 30 dagen, als die optie is ingeschakeld) raadpleegt het programma zijn website en stuurt het alleen de taal van de interface en het besturingssysteem. Wanneer je op **Installeren** klikt bij het hulpmiddel **AI-modellen downloaden**, downloadt het programma de bestanden van de AI-modellen van de officiële websites van hun makers, namelijk de adressen huggingface.co en github.com. Alleen de gekozen modellen worden gedownload en er wordt geen gegevens van je project verstuurd. Na installatie werken de modellen zonder internet. Je kunt ook modelpakketten die al gedownload zijn installeren met **Pakket installeren…**, zonder internet te gebruiken. Wanneer je **Een nieuwe taal installeren** opent onder **Instellingen**, leest het programma op zijn website de lijst met talen en downloadt het pakket van de taal die je kiest; er wordt geen gegevens van jou of van je project verstuurd.

De vierde uitzondering is de **AI in de cloud** van het **AI-centrum**, die optioneel is en standaard is uitgeschakeld. Pas nadat je die hebt ingeschakeld, de API-sleutel van een aanbieder hebt opgeslagen en het toestemmingsvenster hebt bevestigd, stuurt het programma aan de gekozen aanbieder precies wat dat venster toonde (bestanden, beelden of tekst), rechtstreeks naar het adres van de aanbieder, via een beveiligde verbinding. Het programma gebruikt geen tussenserver en bewaart de sleutel niet buiten de wachtwoordkluis van het systeem. Wat de aanbieder met de gegevens doet (bewaring, gebruik) valt onder zijn voorwaarden en privacybeleid, en de facturering gebeurt door hem. Je kunt de AI in de cloud op elk moment uitschakelen.

Om de licenties en de gebruikte componenten van derden te bekijken, open je **Help › Over Meu Editor de Vídeo**. De volledige tekst van de licenties staat onder **Help › Licenties van derden**.

## Probleemoplossing

### De AI-functie staat op "Niet beschikbaar"

Het AI-model van deze functie is nog niet geïnstalleerd. Ga naar **Hulpmiddelen › Lokale AI-modellen**, klik op **Modellen downloaden…**, kies de modellen en klik op **Installeren**. Het hulpmiddel installeert eerst de afhankelijkheden, als die er zijn. Voor de functie Achtergrond verwijderen is geen installatie nodig.

### Cloud-AI verzendt niet of de taak is mislukt

Controleer in het **Centrum voor externe en cloud-AI's** of de cloud en de aanbieder zijn ingeschakeld, of de API-sleutel is opgeslagen (**Aanbieders**, **Sleutel opslaan**) en of de kostenlimiet niet is bereikt (**AI-instellingen**). Bij **Taken** toont de mislukte taak de door de aanbieder opgegeven reden en een tip voor de meest voorkomende gevallen, zoals openstaande facturering of een geweigerde sleutel. Zonder internet wordt er niets in rekening gebracht en blijft de editor werken. Als de verbinding tijdens de verzending is weggevallen, staat de taak als onzeker en wordt ze niet automatisch opnieuw verzonden: controleer de status voordat u het opnieuw probeert.

### De installatie van een model is onderbroken

Open **Modellen downloaden…** opnieuw en klik op **Installeren**. Het downloaden gaat verder waar het gestopt was. Als het gedownloade bestand onvolledig of gewijzigd is, wordt het weggegooid en opnieuw gedownload.

### Het voorbeeld hapert of is traag

- Kies bovenaan de monitor, onder **Resolutie van het voorbeeld**, **1/2** of **1/4**.
- Schakel het gebruik van proxy's in door proxy's van grote video's te maken met **Bewerkingsproxy genereren (540p)**.
- Sluit andere zware programma's af terwijl je bewerkt.
- Controleer onder **Instellingen › Prestaties** of de hardwareversnelling via de videokaart is ingeschakeld.

Exporteren gebruikt altijd de originele resolutie. Daarom kan een video in het voorbeeld hapern en toch correct worden geëxporteerd.

### Een media-item wordt als ontbrekend weergegeven

Het bestand is verplaatst, hernoemd of verwijderd. Gebruik **Project › Ontbrekende media zoeken…** om het nieuwe pad aan te geven. Om dit te voorkomen, gebruik je **Media in het project opnemen** voordat je het project verplaatst.

### "Niet-ondersteund bestandsformaat"

Het programma kan dit formaat niet lezen. Converteer het bestand met een ander conversieprogramma naar een veelgebruikt formaat, zoals MP4 (video) of MP3 en WAV (audio), en importeer het opnieuw.

### Het exporteren is mislukt

- Lees het bericht in de renderwachtrij. Daarin staat de reden.
- Als het bericht verschijnt dat een codec niet compatibel is met het formaat, kies dan een andere codec of een ander formaat.
- Als de fout met de videokaart te maken heeft, kies je de codeerder **Software (meest compatibel)** en exporteer je opnieuw.
- Als het bestand niet opent op andere apparaten, gebruik dan het model **Desktops en laptops** of het formaat MP4 met H.264.

### Wijzigingen verloren na een vastloper

Antwoord bij het openen van het programma **Ja** op de vraag "Project herstellen". Als die vraag niet verschijnt, zoek dan de back-up van het project in de back-upmap van de toepassing, in `%LOCALAPPDATA%\MeuEditorDeVideo\backups`.

### Het programma opent niet of geeft fouten weer

De logbestanden (logs) staan in de map `%LOCALAPPDATA%\MeuEditorDeVideo\logs`. Om die map te openen, gebruik je **Help › Logmap openen** (of druk op Windows + R, plak dit pad en druk op Enter). Stuur bij het vragen om hulp het meest recente logbestand mee, samen met de tekst van **Help › Systeeminformatie…**. De logbestanden bevatten niet de inhoud van je video's. Op Linux is de map `~/.local/share/MeuEditorDeVideo/logs`.

### Op Linux werkt schermopname niet

Op Linux met Wayland (de standaard op Ubuntu en op Debian met GNOME) staat het systeem niet toe dat andere programma's het scherm vastleggen: schermopname is niet beschikbaar (met een waarschuwing) en F10 werkt alleen wanneer het programma op de voorgrond staat. De camera en de microfoon blijven werken. Om het scherm op te nemen, meld je je af en kies je op het aanmeldscherm de sessie **Xorg** (bijvoorbeeld "Ubuntu in Xorg").

### Vragen over de geïnstalleerde versie

Open **Help › Over Meu Editor de Vídeo** om de programmaversie, de licentie, de privacygegevens en de lijst met componenten en AI-modellen die worden gebruikt te bekijken. In hetzelfde venster opent **Bezoek onze website** de website van Meu Editor de Vídeo in jouw taal, en **GitHub** opent de broncode. Voor contact met de ondersteuning gebruik je **Help › Technische ondersteuning**.

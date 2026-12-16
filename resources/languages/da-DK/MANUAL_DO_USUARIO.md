# Brugermanual — Meu Editor de Vídeo

Denne manual forklarer, hvordan du installerer, bruger og konfigurerer Meu Editor de Vídeo. Den er skrevet til dig, der aldrig har redigeret video før. Navnene på menuer og knapper er de samme, som vises på skærmen.

Tekst i **fed** er navne på menuer, knapper og valgmuligheder. Symbolet › adskiller niveauerne i en menu: **Fil › Eksportér…** betyder, at du åbner menuen Fil og vælger Eksportér.

## Nyheder i version 1.6.0, 1.5.0 og 1.4.1

**Version 1.6.0 (16. december 2026): lokal AI til farve, stemme, opskalering og masker.** Den lokale AI kører på din computer og sender intet til internettet; kun den valgfrie AI-central bruger eksterne udbydere.

- **Farve med AI:** **Korrigér farven automatisk**, farvepaletter med ét klik og **Tilpas farve** på fanen **Lokal AI › Farve**; billedforbedringen accepterer nu også Real-ESRGAN- og APISR-modeller.
- **Opskalér video (4×):** opskalerer klippets udsnit med den model, der er valgt til din computer (grafikkort eller processor), med et skønnet tidsforbrug.
- **Stemme:** **Forbedr stemme** og **Forskøn stemme** i realtid, færdige scenarier tilpasset klippets lyd, AI-støjreduktion og adskillelse af stemme og musik. Den oprindelige lyd bliver på tidslinjen, på et dæmpet spor.
- **Intelligente masker:** den **Intelligente pensel** tegner objektets maske med nogle få klik; **Følg objekt** får masken til at følge objektet i videoen (og den stopper selv ved et scenecut); **Brug objektet** anvender farve, sløring eller sort-hvid kun på objektet eller kun på baggrunden.
- **Fjern objekt, objektets farve og eget lag:** med en maske udfylder **Fjern objektet** (MI-GAN) området med baggrunden, **Ret objektets farve** retter kun dets farve, og **Objekt på eget lag** flytter det til et spor ovenover. Sporingen har fået **Fortsæt i næste optagelse** og et mere præcist tidsskøn.
- **Flere visuelle effekter:** elleve nye effekter i otte familier (Farve og billede, Filmiske, Belysning, Forvrængning og glitch, Partikler og stemning, Bevægelse og kamera, Sammensætning og Visuel forvandling), med 59 færdige forudindstillinger i bibliotekets gallerier: **Duotone**, **Isolér farve**, **Tilt-shift**, **Blød fokus**, **Biograf**, **Belysning**, **Digitalt signal**, **Stemning**, **Kamera**, **Sammensætning** og **Kunstnerisk stil**. Effekter med tilfældighed har en **Seed**, så resultatet er det samme i monitoren og ved eksport.
- **Ansigtstilbehør:** under **Video › Retusering** fæstner den nye effekt **Ansigtstilbehør** briller, hatte, krone, ører, overskæg, skæg, klovnenæse og maske (15 2D-modeller, tegnet til programmet) på ansigtet. Tilbehøret følger ansigtet i videoen, billede for billede.
- **Zoom ved skærmoptagelse:** under optagelsen forstørrer et tryk på **Ctrl+Alt** skærmen med 25 %, fordobler markørens størrelse og får billedet til at følge musen; endnu et tryk går tilbage til normal. Optagelsesvinduet viser genvejstasterne, før du starter (i Windows).
- **Tre nye udbydere af fjern-AI:** **Alibaba** (Wan 3.0, Wan 2.7 og Wan 2.6, med en regionsstyring), **BytePlus** (Seedance 2.5, 2.0 og 1.0) og **Vidu** (Vidu Q3 Pro, Q3 Turbo og Q3 Pro Fast). Se **Central for fjern- og cloud-AI**.
- **Hurtigere og sikrere Fjern objekt:** modellen MI-GAN (cirka 27 MB) udfylder baggrunden på grafikkortet, på cirka 0,04 s pr. billede, og programmet advarer, når maskens sporing slutter før klippets slutning. Den **Virtuelle assistent** åbner også inde i AI-centralen.
- Den **Virtuelle assistent** svarer nu også om AI'erne: udbydere, modeller, priser og sammenligninger i AI-centralen samt de lokale AI'er.
- En blå streg adskiller afsnittene i fanerne i Egenskaber, og langvarige opgaver viser en statusmeddelelse øverst i panelet.
- **Billeder og lyd med BytePlus og Vidu:** ud over video kan de to udbydere nu også generere billeder og lyd via AI-centralen.
- **Mere overskuelig AI-central:** skjul de modeller, du ikke bruger, fra listerne, følg fortsat en opgave, når udbyderen afviser annulleringen, og se afregningsenhederne skrevet helt ud i simulatoren og sammenligningen.
- **Editoren husker, hvor du var:** panelet Egenskaber, layoutet, zoomen og teksterne i AI-formularerne er uændrede, når du vender tilbage fra AI-centralen.

**Version 1.5.0 (7. december 2026): fjern-AI og AI i skyen.** Den store nyhed er **Central for fjern- og cloud-AI**, som forbinder editoren med eksterne udbydere af kunstig intelligens (OpenAI, Anthropic, fal.ai, Runware, ElevenLabs, WaveSpeedAI, Magnific, HeyGen og Kie.ai), så du kan generere billeder, video og stemme og skrive tekster med din egen API-nøgle. Den er slået fra som standard, og intet forlader din computer uden din tilladelse ved hver afsendelse. Se detaljerne i **Central for fjern- og cloud-AI** i afsnittet **Kunstig intelligens**.

![Modelkatalog, med filtrene, modellisten og formularen for den valgte model.](imagens/en/central-catalogo.jpg)

- **Overblik, Udbydere og Modelkatalog:** registrér nøglen for hver udbyder, se saldoen, og filtrér modellerne efter udbyder, type indhold og det, modellen gør.
- **Prissammenligner og Omkostningssimulator:** estimér omkostningen, før du sender noget.
- **Samtykke ved hver afsendelse, omkostningsgrænser og Forbrugshistorik:** du ser, hvad der sendes, styrer, hvor meget du bruger, og følger forbruget pr. periode og pr. udbyder.
- **Opgaver og Testseer:** følg genereringen, annullér, når udbyderen tillader det, og se og hør resultatet, før du beslutter, hvad du vil gøre med det.
- **Resultatbibliotek:** hvert afsluttet resultat hentes kun én gang til mappen Library, med miniature, filtre og knapper til at indsætte det i projektet.
- **Fjern-AI i editoren:** fanen **Ekstern AI** i panelet Egenskaber sender anmodninger til fjern-AI'erne med det valgte klip og dine medier og lægger selv resultatet i projektets bibliotek og på tidslinjen.
- **Lokale AI-modeller:** menuen **Værktøjer › Lokale AI-modeller** administrerer de modeller, der kører på din computer, og som fortsat virker uden internet.

**Version 1.4.1 (4. december 2026).**

- Download af AI-modeller prøver selv igen efter en netværksfejl og forklarer, hvad du skal gøre, når filen er forsvundet fra serveren.
- Talevinduet (undertekster og stemme) åbner nu med grænsefladens sprog og omfatter fransk og tysk.
- Gallerierne **Filtre**, **Effekter** og **Farve** viser miniaturer lavet med rigtige videobilleder, og fanen **Lokal AI** viser resultatet af **Fjern baggrund**.
- Yderligere seks sprog kan installeres fra webstedet (italiensk, indonesisk, tyrkisk, tagalog, nederlandsk og dansk), med manualen på samme sprog.
- Programmet kører på Windows 11 og Linux (Debian 12 eller nyere, Ubuntu 22.04 eller nyere) med pakker til Debian og Ubuntu, Fedora og Arch Linux.
- Fejlen ved lukning af editoren er rettet, og tekster og oversættelser er gennemgået på de seks sprog.

## Første skridt

Meu Editor de Vídeo kører på 64-bit Windows 11 og 64-bit Linux (Debian 12 eller nyere, Ubuntu 22.04 eller nyere). På Windows bruger du en af to installationsfiler:

- **MeuEditorDeVideo-…-Setup.exe**: komplet installationsprogram. Anbefales til de fleste.
- **MeuEditorDeVideo-…-x64.msi**: pakke til Windows Installer, til dig der foretrækker at installere efter Windows' standard.

Kør filen, følg skærmbillederne, og åbn til sidst programmet fra menuen Start. Der skal ikke installeres noget andet separat.

> Hvis Windows viser advarslen "Windows har beskyttet din pc", skal du klikke på "Flere oplysninger" og derefter på "Kør alligevel". Denne advarsel vises for programmer uden digitalt signeringscertifikat.

På **Linux** installerer du pakken **meu-editor-de-video_…_amd64.deb** med kommandoen `sudo apt install ./meu-editor-de-video_…_amd64.deb`; apt installerer de nødvendige biblioteker samtidig. Derefter åbner du programmet fra programmenuen eller med kommandoen `meu-editor-de-video`. Til oplæsning af tekst skal du også installere pakken `espeak-ng`.

### Computerkrav

Disse er kravene, som er angivet i produktspecifikationen:

- **Minimum:** Windows 11 64-bit, processor Intel Core i5 eller AMD Ryzen 5, 16 GB RAM, grafikkort kompatibelt med Direct3D og SSD med mindst 512 GB.
- **Anbefalet:** Windows 11 64-bit, processor Intel Core i7 eller AMD Ryzen 7, 32 GB eller mere RAM, grafikkort NVIDIA RTX eller AMD Radeon med 8 GB eller mere videohukommelse og NVMe-SSD på 1 TB eller mere.

Et dedikeret grafikkort er ikke nødvendigt, for at programmet kan køre, men det gør forhåndsvisningen, eksporten og AI-funktionerne betydeligt hurtigere.

På Linux gælder samme krav til hukommelse og lager, og AI-funktionerne kører på processoren.

### Når programmet åbnes

![Vinduet Velkommen til Meu Editor de Vídeo, som vises første gang.](imagens/en/boas-vindas.jpg)

Første gang (eller hvis en præference mangler eller er tom i programmets præferencer), vises vinduet **Velkommen til Meu Editor de Vídeo**. Udfyld **Fuldt navn**, **Systemsprog**, **Tema** (Lys, Mørk eller Følg operativsystemet) og **Kontrollér månedligt for nye opdateringer** (Ja eller Nej), og klik på **Gem præferencerne**. Alle felter er obligatoriske, og vinduet lukker først, når du har gemt. Hvis du vælger et andet sprog, genstarter programmet på det sprog. Senere kan præferencerne ændres under **Værktøjer › Indstillinger… › Generelt**.

Programmet åbner direkte i redigeringsvinduet med et nyt, tomt projekt kaldet "Uden titel". Hvis der findes en kopi af et projekt, der ikke blev lukket korrekt, spørger programmet, om du vil gendanne den (se afsnittet Gem, automatisk gemning og gendannelse).

De seneste fem projekter, du har åbnet, vises i menuen **Fil**, adskilt af skillelinjer. Klik på et af dem for at åbne det. Hvis filen er flyttet eller slettet, advarer programmet og fjerner den fra listen.

### Opret et projekt

![Vinduet Nyt projekt, med skabelonen, navnet, mappen og videoindstillingerne.](imagens/en/criar.jpg)

1. Vælg **Fil › Nyt projekt…**.
2. Skriv et navn i "Projektnavn".
3. Vælg den mappe, projektet skal gemmes i, under "Projektmappe" (brug **Gennemse…**, hvis du vil).
4. Vælg en "Projektskabelon". Skabelonerne indeholder allerede den angivne opløsning, billedforhold og billedfrekvens. Der er skabeloner til vandret video (Full HD, 4K og biograf), lodret og kvadratisk video samt skabeloner til platforme som YouTube, Instagram, TikTok, WhatsApp og Facebook.
5. Hvis du foretrækker det, kan du justere opløsning, billedforhold, billedfrekvens (FPS) og farveprofil manuelt.
6. Under "Mediernes lager" vælger du en af mulighederne:
   - **Forbind medier (filerne bliver, hvor de er)**: projektet gemmer kun filernes sti. Det er det letteste, men filerne skal blive på samme sted.
   - **Pak medier ind i projektet (selvstændig .med)**: medierne kopieres ind i projektet. Brug det, hvis du vil tage projektet med til en anden computer.
7. Klik på **Opret projekt**.

### Åbn et eksisterende projekt

![Menuen Fil, med Åbn… og listen over seneste projekter.](imagens/en/abrir-existente.jpg)

Der er tre måder:

- Vælg **Fil › Åbn…** og vælg .med-filen.
- Klik på et af de seneste projekter i menuen **Fil**.
- Dobbeltklik på .med-filen i Stifinder. Programmet åbner projektet automatisk.

## Redigeringsvinduet

Når du har oprettet eller åbnet et projekt, vises redigeringsvinduet. Det er opdelt i områder:

![Redigeringsvindue: medietek, monitor, panelet Egenskaber og tidslinje.](imagens/en/edicao.jpg)

- **Øverste bjælke** (øverst i vinduet): til venstre menuerne **Fil**, **Rediger**, **Vis**, **Projekt**, **Værktøjer** og **Hjælp** samt knapperne **Gem**, **Fortryd** og **Gentag**; i midten navnet på projektet; til højre **Tema**, **Renderingskø**, **Eksportér** og knapperne til at minimere, maksimere og lukke vinduet. Træk i bjælken for at flytte vinduet, og dobbeltklik på den for at maksimere eller gendanne.
- **Medietek** (til venstre): øverst står fanerne Medietek, Videoer, Billeder, Lyd, Grafiske elementer, Tekster, Overgange, Effekter og Farve. Hold musen over en fane for at se det fulde navn. Importerede medier vises i et gitter med miniature og varighed.
- **Forhåndsvisning** (midt i toppen): viser resultatet af videoen. Øverst står forhåndsvisningens opløsning, knappen Proxy og knappen **Maksimer skærmen**, som får forhåndsvisningen til at dække medietek og tidslinje (panelet Egenskaber er stadig synligt; klik igen for at gendanne). Nederst står positionslinjen (træk for at gå til et hvilket som helst punkt), knapperne til afspil, pause og næste billede for billede, lydstyrken, knappen Fang billede (gemmer det aktuelle billede som PNG eller JPEG i projektets opløsning; også under **Fil › Eksportér aktuel billedramme…**) og fuld skærm.
- **Egenskaber** (til højre): viser oplysningerne og indstillingerne for det valgte element. Den er opdelt i faner: **Projekt** (opløsning, billedfrekvens, varighed, antal medier og klip, fil), **Medie**, **Video**, **Tekst**, **Sammensætning**, **Lokal AI**, **Ekstern AI**, **Lyd**, **Effekter**, **Farve** og **Historik**. I nederste højre hjørne åbner genvejene **Brugermanual** og **Virtuel assistent** hjælpen med ét klik.
- **Tidslinje** (nederst): her samler du videoen. Hver vandret linje er et spor. Der er en værktøjslinje lige over den.

> Når projektnavnet vises med mærket "● ikke gemt", er der ændringer, der endnu ikke er gemt. Brug **Fil › Gem** eller Ctrl+S.

### Skjul og åbn panelet Egenskaber

![Panelet Egenskaber skjult: kun bjælken med fanernes ikoner, til højre.](imagens/en/painel-recolhido.jpg)

Panelet Egenskaber til højre kan skjules: i stedet vises en smal bjælke med kun fanernes ikoner (Projekt, Medie, Video, Tekst, Sammensætning, Lokal AI, Ekstern AI, Lyd, Effekter, Farve, Historik) og nederst genvejene **Brugermanual** og **Virtuel assistent**. Programmet starter sådan, og når panelet er skjult, får forhåndsvisningen og tidslinjen mere plads.

- **Skjul:** når panelet er åbent, klik på knappen **»** øverst til højre i det. (I layouttilstanden **Video** kan panelet ikke skjules.)
- **Åbn igen:** klik på knappen **«** øverst i bjælken; panelet kommer tilbage med den bredde, det havde.
- **Åbn direkte på en fane:** klik på ikonet for den ønskede fane (for eksempel **Farve**), og panelet åbner allerede på den. **Brugermanual** og **Virtuel assistent** åbner hjælpen uden at udvide panelet.

### Menuer

![Menuen Værktøjer åben på editorens menulinje.](imagens/en/menus.jpg)

- **Fil**: nyt projekt, **ny fra skabelon**, åbn, importer medie, importer billedsekvens, gem, gem som, opret sikkerhedskopi, eksportér, renderingskø, eksportér aktuel billedramme (PNG eller JPEG) og de fem seneste projekter.
- **Rediger**: fortryd og gentag; vælg alle; del; **sammenføj klip** (fortryder en deling: klik på linealen over snitpunktet; er kun tilgængelig når de to sider er fortsættelse af samme medie, uden forskellige justeringer); beskær, kopiér, indsæt ved afspilningshovedet og dupliker; slet, slet og luk mellemrummet (kun på klippets spor) og **slet og sammenføj** (lukker mellemrummet på alle spor og bevarer synkroniseringen; låste spor flyttes ikke, og handlingen afvises, hvis et klip på et andet spor optager en del af den fjernede strækning).
- **Vis**:
  - **Layouttilstand**: **Standard**; **Tidslinje** (tidslinjen fylder hele bredden); **Video** (monitoren fylder højre halvdel i fuld højde).
  - **Afspilningskvalitet**: Automatisk, Fuld, 1/2 eller 1/4.
  - **Zoomniveau i video**: Tilpas (passer i monitoren) eller 10% til 400%; over monitorens størrelse vises rullepaneler.
  - **Afspil/Pause**, **Stop** (går tilbage til det sted, hvor afspilningen startede) og **Afspilningsområde i loop** (gentager markeringen på tidslinjen, eller hele projektet hvis der ikke er nogen markering).
  - **Lineal**: linealer i videoens pixels øverst og til venstre for billedet.
- **Projekt**: pak medier ind i projektet, **automatisk omformatering**, **gem som skabelon**, **justeringslag**, **sammensat klip**, **delt skærm**, **multikamera** og find manglende medier (se [Justeringslag, sammensatte klip, delt skærm og multikamera](#justeringslag-sammensatte-klip-delt-skærm-og-multikamera)).
  - **Gem som skabelon…** gemmer en kopi af det gemte projekt i dine skabeloner. **Fil › Ny fra skabelon…** vælger en skabelon (din egen eller fra en pakke), spørger, hvor det nye projekt skal gemmes, og åbner kopien; skabelonen forbliver uændret.
  - **Automatisk omformatering…** ændrer projektets format (9:16 til Reels, TikTok og Shorts; 1:1; 4:5; 16:9) og placerer hvert video- og billedklip igen, så det dækker den nye ramme. Under **Følg** vælger du **Ansigt**, **Hel krop** eller **Billedets midte**. For at følge personen bruger programmet modellen til fjernelse af baggrund og opretter keyframes for position, som du senere kan justere på fanen Video. Teksterne bliver, som de er. Fremskridtet vises på fanen **Lokal AI**, og alt fortrydes med ét enkelt Ctrl+Z.
- **Værktøjer**: lydmixer, undertekstredigering, importer og eksportér undertekster, **tekst til tale**, **analysér medie**, **optag skærm, webcam og mikrofon**, **indholdspakker**, AI-modeller og indstillinger.
  - **Optag skærm, webcam og mikrofon…** optager skrivebordet, et webcam i et hjørne af skærmen og lyden fra en mikrofon, alt samtidig, i en MP4-fil. Med mere end én skærm vælger du under **Skærm der skal optages**, hvilken skærm der skal optages (eller alle). Derefter vælger du under **Hvad der skal optages** enten **Hele skærmen** eller **Kun ét vindue**; i sidstnævnte tilfælde vælger du under **Vindue der skal optages** et af de åbne vinduer på den valgte skærm (minimerede vinduer vises ikke; lad det være åbent og synligt under optagelsen). Webcammet fylder en tiendedel af bredden på den optagede skærm. Når du klikker på **Optag**, minimeres programmet, og en nedtælling 5, 4, 3, 2, 1 vises midt på skærmen, før optagelsen starter. For at stoppe trykker du på **F10** (virker med alle programmer i forgrunden); programmet vises igen. Optagelsen gemmes i mappen **Optagelser** (ved siden af projektet eller under Videoer › Meu Editor de Vídeo), kommer ind i biblioteket (kategorien Optagelser) og, hvis indstillingen er markeret, på tidslinjen ved afspilningshovedet. Uden skærm optages kun webcammet. På Linux med Wayland kan skærmen ikke optages, og F10 virker kun, når programmet er i forgrunden. **Zoom under optagelsen (Windows):** mens optagelsen kører, tryk én gang på **Ctrl+Alt** (de to taster sammen, uden nogen anden tast) for at forstørre skærmen med 25 %: markøren fordobles i størrelse, står i midten af det forstørrede billede, og billedet følger musen. Endnu et tryk går tilbage til normal. Zoomen kommer med i den optagede fil. Tasterne vises i vinduet før optagelsen og kan ændres under **Indstillinger › Genveje**.
  - **Indholdspakker…** installerer, eksporterer og fjerner pakker med klistermærker, titler og projektskabeloner (filer af typen .medpack). En pakke er en ZIP-fil med mapperne `figurinhas` (PNG, GIF, WebP, JPEG eller SVG), `titulos` (.medtitle) og `modelos` (.med) og eventuelt en `pacote.json` med navnet (for eksempel `{"nome": "Festa Junina"}`). De elementer, du selv gemmer, havner i pakken **Mine elementer**; brug **Eksportér…** for at dele den.
  - **Tekst til tale…** omdanner en tekst til voiceover med de stemmer, der er installeret på computeren, uden internet. Skriv teksten, vælg **Stemme** og **Hastighed**, og klik på **Generer og indsæt**: lyden går til biblioteket (kategorien Voiceover) og indsættes ved afspilningshovedet, på første ledige lydspor eller på et nyt spor kaldet Voiceover. For flere stemmer, herunder de portugisiske, installér dem under **Windows-indstillinger › Tid og sprog › Tale**. På Linux bruger voiceover espeak-ng (installér pakken `espeak-ng`).
  - **Analysér medie** giver etiketter til alle medier i biblioteket: type, retning (vandret, lodret, kvadrat), opløsning (HD, Full HD, 4K), varighed (kort, lang) og lyd. Med de installerede modeller også **tale** eller **uden tale**, antallet af **scener** og **person** eller **ingen personer**. Etiketterne vises, når du holder musen over mediet, og feltet **Søg…** i biblioteket søger også i dem.
- **Hjælp**: **Brugermanual** (F1), **Virtuel assistent** (Shift+F1), **Tastaturgenveje…**, **Systemoplysninger…**, **Åbn logmappen**, **Tredjepartslicenser**, **Om Meu Editor de Vídeo**, **Teknisk support** (åbner supportsiden i browseren, på programmets sprog), **Søg efter opdateringer** (tjekker på internettet, om den udgivne version er den samme som den installerede, og viser alt efter resultatet enten "Du har den nyeste version!" eller vinduet **Ny version tilgængelig** med versionen, sprogene, de understøttede systemer, forfatteren og links til at hente programmet i Microsoft Store og på webstedet AplicativosIA.Online; når du klikker på **Luk dette vindue**, gemmes datoen for kontrollen). I **Om Meu Editor de Vídeo** åbner LinkedIn-ikonet forfatterens profil i browseren. Der findes også links til **Besøg vores websted** (programmets websted på grænsefladens sprog) og **Besøg Meu Editor de Vídeo på GitHub** (kildekoden).

**Brugermanual** åbner denne manual i programmet, uden internet. Listen til venstre fører til hvert emne, og Ctrl+F søger efter et ord. Vinduet kan blive åbent, mens du redigerer.

**Tastaturgenveje…** viser de genveje, der er i brug, også dem du har ændret. **Systemoplysninger…** viser versionen, Windows, processoren, hukommelsen, grafikkortet, AI-modellerne og programmets mapper; knappen **Kopiér** lægger alt på udklipsholderen, hvilket er nyttigt, når du beder om hjælp.

## Importer medie

Import er at hente de filer ind i projektet, som du skal bruge, f.eks. videoer, fotos, musik og optagelser. De originale filer ændres ikke.

### Understøttede formater

![Medietek med opløsning og billedhastighed for hver fil.](imagens/en/formatos.jpg)

- **Video**: MP4, M4V, MOV, MKV, WebM, AVI, WMV, FLV, MPG og MPEG, M2TS, MTS, TS, 3GP, OGV, MXF og VOB.
- **Lyd**: MP3, WAV, AAC, M4A, FLAC, OGG, OGA, Opus, WMA, AIFF, AIF, AC3 og AMR.
- **Billede**: JPG og JPEG, PNG, BMP, TIF og TIFF, WebP, TGA, JFIF og SVG.
- **Animeret GIF**: GIF.
- **Billedsekvens**: en række nummererede fotos, f.eks. foto_0001.png, foto_0002.png og så videre.

Filer i andre formater afvises med meddelelsen "Filformatet understøttes ikke.".

### Sådan importerer du

![Editor med medietek og knappen Importer medier.](imagens/en/importar.jpg)

1. Klik på **Importer medier** i mediebibliotekets panel, eller brug **Fil › Importer medie…** (genvej Ctrl+I).
2. Vælg en eller flere filer, og bekræft.
3. Følg fremskridtet. Meddelelsen "Importerer 3 af 10" viser, hvor mange filer der allerede er læst.

Du kan også trække filer eller mapper fra Stifinder og slippe dem over mediebiblioteket. Når filen er over det rigtige område, vises "Slip for at importere".

Til en billedsekvens bruges **Fil › Importer billedsekvens…**. Programmet genkender nummereringen automatisk.

Hver importeret medie får en miniature. Når du vælger en medie, viser fanen **Medie** i egenskaberne varighed, opløsning, billedhastighed og andre data om filen.

### Organisér biblioteket

![Kontekstmenu for et medie i biblioteket.](imagens/en/organizar.jpg)

- Brug feltet **Søg…** til at finde en medie ud fra navn, kategori eller de etiketter, der oprettes under **Værktøjer › Analysér medie** (f.eks. "tale", "person" eller "lodret").
- Klik med højre museknap på en medie for at **Omdøb…**, **Angiv kategori…**, **Fjern kategori**, **Tilføj til tidslinjen** eller **Fjern fra projektet**.
- At fjerne en medie fra projektet sletter ikke filen fra computeren.

### Manglende medier

![Advarsel om medier, der ikke blev fundet, med knapperne Find… og Søg i mappe….](imagens/en/ausente.jpg)

Hvis en fil er blevet flyttet, omdøbt eller slettet, viser projektet meddelelsen "Nogle projektmedier blev ikke fundet", når det åbnes. Advarslen vises også i statuslinjen som "Manglende medier" med antallet af berørte medier. For at løse det:

1. Klik på **Find…** for at angive filen, eller på **Søg i mappe…** for at lade programmet lede i de mapper og undermapper, du vælger.
2. Hvis du ikke vil finde dem nu, klik på **Fortsæt uden medierne**. Segmenterne markeres som manglende og kan findes senere.

Du kan åbne vinduet når som helst under **Projekt › Find manglende medier…**. I et projekt hentet fra internettet søger programmet ikke efter medier eller LUT'er, der ligger på en anden computer i netværket, fordi selv blot at forespørge den computer ville sende Windows-adgangsdata til den: disse medier vises som manglende, og LUT'erne deaktiveres. Hvis du stoler på projektets kilde, kan du finde medierne i dette vindue og aktivere LUT'erne i panelet **Egenskaber**.

For at undgå dette problem, når du tager projektet med til en anden computer, brug **Projekt › Pak medier ind i projektet…**. Det kopierer medierne ind i projektfilen.

### Proxyer (lette versioner til redigering)

En proxy er en let kopi af en stor video, i 540p, som kun bruges, så forhåndsvisningen kan køre mere flydende. Eksporten bruger altid originalfilen.

- For at oprette en proxy, klik med højre museknap på videoen i biblioteket og vælg **Generer redigeringsproxy (540p)**.
- For at slette en proxy, vælg **Slet proxy**.
- På monitoren tænder eller slukker indstillingen **Brug proxyer i forhåndsvisningen** for brugen af proxyer.
- Under **Værktøjer › Indstillinger…** kan du bede om, at proxyer genereres automatisk for videoer over 1080p.

## Rediger på tidslinjen

Tidslinjen er stedet, hvor videoen samles fra venstre mod højre. **Markøren** (en lodret linje) viser det øjeblik, der ses i forhåndsvisningen. De mediestykker, der placeres på sporene, kaldes klip.

### Placer medier på tidslinjen

![Video-, lyd- og tekstklip placeret på tidslinjens spor.](imagens/en/colocar.jpg)

- Træk et medie fra biblioteket til et spor.
- Eller vælg mediet i biblioteket og klik på **Tilføj til tidslinjen** i værktøjslinjen. Billeder og lyd placeres ved markørens position: billedet går til et ledigt billedspor, ellers til et tomt videospor; lyden går til et ledigt lydspor i dette tidsrum. Hvis ingen af dem passer, opretter programmet et nyt spor.

### Flyt, forkort og del

![Klipmenu med Del, Hastighed… og Slet og luk mellemrum.](imagens/en/mover.jpg)

- **Flyt**: træk klippet til et andet sted på sporet eller til et andet spor af samme type.
- **Forkort start eller slut**: træk klippets kant for at forkorte eller forlænge den brugte del.
- **Del**: placer markøren på det ønskede punkt og klik på **Del** i værktøjslinjen, eller tryk på S. Klippet deles i to dele på dette punkt.
- **Sammenføj klip** (menuen Rediger): samler de to dele af et delt klip igen. Placer markøren over snitpunktet; det virker kun, når de to dele er fortsættelse af samme medie, uden forskellige justeringer.
- **Slet**: vælg klippet og tryk på Delete. Du kan også bruge knappen **Slet markering**.
- **Slet og luk mellemrum**: sletter klippet og trækker de følgende klip frem for at udfylde det tomme rum. Brug Shift+Delete.
- **Beskær og zoom**: vælg et videoklip eller et billedklip og klik på beskæringsknappen i tidslinjens knapbar. I vinduet der åbnes, træk over billedet for at markere det område, der skal blive i videoen: træk inde i området for at flytte det, brug håndtagene i hjørnerne og kanterne for at ændre størrelsen, eller træk uden for området for at tegne et nyt. Tidslinjens bjælke bladrer gennem klippet, så du kan vælge et referencebillede. Under **Billedformat** vælg **Ledig**, projektets billedformat, det originale eller et fast format (16:9, 9:16, 1:1, 4:3, 3:4, 4:5); med fast billedformat ændrer kun hjørnerne størrelsen. **Størrelse** viser områdets størrelse i videoens pixels. Når du klikker på **Anvend**, forstørres det markerede område, så det fylder billedet, centreret; hvis dets billedformat er anderledes end projektets, bliver der sorte bånd. Rotation og keyframes for klippets position og skala fjernes, og projektets størrelse ændres ikke. **Nulstil** går tilbage til hele billedet. Ctrl+Z fortryder.
- **Tilføj simpel tekst**: knappen **T** i tidslinjens knapbar opretter en simpel tekst ved markørens position og åbner straks fanen **Tekst** i egenskaberne, så du kan skrive og formatere.
- **Tegneværktøjer**: formknappen åbner en menu med **Rektangel**, **Pil**, **Ellipse**, **Trekant**, **Linje** og **Polygon**. Den valgte form placeres ved markørens position, i 5 sekunder, på et ledigt grafikspor, og fanen **Video** i egenskaberne åbnes, så du kan justere størrelse, farve og kontur.
- **Kopiér, beskær, indsæt og dupliker**: brug Ctrl+C, Ctrl+X, Ctrl+V og Ctrl+D. Ved indsættelse placeres klippet ved markørens position.

### Magnet og redigering i kæde

![Tidslinjens værktøjslinje med justeringsmagneten tændt.](imagens/en/ima.jpg)

- **Justeringsmagnet** (tast N): når den er tændt, "klæber" klippet til kanterne af andre klip og til markøren, hvilket gør det lettere at sætte delene sammen uden mellemrum. Knappen findes på værktøjslinjen.
- **Rippelredigering (ripple)**: når den er slået til, skubber flytning eller forkortning af et klip de følgende klip, uden at der opstår huller. Den **magnetiske tidslinje** (knappen ved siden af ripple) går videre: efter hver redigering falder klipene på video- og billedsporene sammen, uden mellemrum og uden overlap, i startrækkefølge; sporets første klip bliver, hvor det var, lyden, der er koblet til en video, følger forskydningen (hvis den ikke støder mod et andet klip), og lyd-, tekst-, undertekst-, effekt- og låste spor ændres ikke. Når du slår den til, falder det, der allerede ligger på tidslinjen, sammen på én gang, og **Fortryd** går tilbage til den foregående tilstand.

### Spor

![Knappen Tilføj spor åben, med sportyperne.](imagens/en/trilhas.jpg)

Sporene er de vandrette linjer på tidslinjen. For at tilføje et spor klik på knappen **Tilføj spor** og vælg typen (alle nye spor, oprettet af dig eller af programmet, placeres øverst, over alle andre):

- **Videospor**
- **Lydspor**
- **Billedspor**
- **Tekstspor**
- **Undertekstspor**
- **Effektspor**

I hvert spor, i overskriften til venstre, er der tre knapper:

- **Skjul**: skjuler sporet i forhåndsvisningen.
- **Gør stum**: gør lydsporet stumt.
- **Lås**: forhindrer ændringer i sporet, så du ikke ved en fejl ændrer det, der allerede er færdigt.

Højreklik på sporets navn for at vælge **Omdøb spor…** eller **Fjern spor**. For at ændre rækkefølgen af sporene, træk sporets navn op eller ned (eller brug **Flyt spor op** og **Flyt spor ned** i samme menu). Det øverste spor vises forrest.

### Gruppér og forbind

- **Gruppér** (Ctrl+G): samler flere klip, så de bevæger sig sammen. Brug **Fjern gruppering** (Ctrl+Shift+G) for at adskille dem.
- **Forbind lyd og video**: får lyden fra en video til at følge videoen. Brug **Fjern kobling mellem lyd og video** for at adskille dem.

### Klippets hastighed

Højreklik på klippet og vælg **Hastighed…** for at gøre det hurtigere eller langsommere. På fanen **Video** i egenskaberne går hastighedslisten fra 0,25× (slowmotion) til 8× (accelereret).

### Aktivér og deaktivér klip

![Deaktiveret klip på tidslinjen, bleget og med symbolet ⊘.](imagens/en/ativar.jpg)

Højreklik på klippet og vælg **Aktivér/deaktivér klip**. Et deaktiveret klip bliver på tidslinjen (bleget og med symbolet ⊘), men vises ikke og høres ikke ved afspilning og eksport.

### Justeringslag, sammensatte klip, delt skærm og multikamera

![Menuen Projekt med justeringslag, sammensat klip, delt skærm og multikamera.](imagens/en/camadas.jpg)

- **Justeringslag** (**Projekt › Tilføj justeringslag**): opretter ved markøren et klip på 5 sekunder på et effektspor. Effekterne og farvekorrektionen, du lægger på det, gælder for **alle spor under det**, i klippets varighed. Vælg laget og tilføj effekter på fanerne **Effekter** og **Farve**. Lagets opacitet dosérer effekten, og maskerne begrænser området. Stræk eller flyt laget som ethvert andet klip.
- **Sammensat klip** (**Projekt › Opret sammensat klip…** eller genvejsmenuen): samler de valgte klip (med de koblede lydklip) i ét klip, der flyttes, klippes og får effekter som ét. Sporene og de oprindelige positioner gemmes inde i det. **Fortryd sammensat klip** lægger klipene tilbage på tidslinjen, på nye spor, kun med den del det sammensatte klip viste. Lyden fra et sammensat klip følger det sammensatte klips egen hastighed, hastighedskurve (Time Warp) og omvending, ligesom lyden fra et almindeligt klip.
- **Delt skærm** (**Projekt › Delt skærm**): vælg 2 til 4 video- eller billedklip, hvert på et forskelligt spor, og vælg en skabelon: **2 side om side**, **2 stablet**, **3 kolonner**, **3 bånd**, **1 stor og 2 små** eller **4 i gitter**. Hvert klip (i sporrækkefølgen, oppefra og ned) forstørres, så det dækker sin del af billedet, og beskæres for overskuddet. Justér bagefter positionen og beskæringen på fanen Video.
- **Multikamera** (**Projekt › Multikamera**): placer hvert kamera på et videospor, synkroniseret (f.eks. med **Synkroniser via lyd**). Under afspilning eller i stopposition vælg **Kamera 1** til **Kamera 4** (Alt+1 til Alt+4, med fokus på tidslinjen) for at vise det kamera **fra markøren**: programmet klipper alle kameraerne ved markøren og deaktiverer de andre. Kamera 1 er det højeste videospor med et klip ved markøren. Lyden ændres ikke.

### Klipfarve

For at kende klip visuelt, vælg et eller flere klip, højreklik og vælg **Klipfarve**. Farven gemmes i projektet og kan fortrydes med Ctrl+Z. Vælg **Automatisk (efter type)** for at gå tilbage til standardfarven (video, billede, lyd eller tekst).

Projekter med klipfarver bruger format 1.3. Tidligere versioner af programmet åbner disse projekter med en advarsel og ignorerer farverne.

### Markører

Markører er påmindelser på tidslinjens lineal, nyttige til at notere vigtige punkter, som begyndelsen af en tale.

- Placer markøren og klik på **Tilføj markør** eller tryk på M.
- Højreklik på markøren for at vælge **Omdøb markør…** eller **Fjern markør**.

### Tidslinjens zoom

Brug zoomknapperne i værktøjslinjen, eller genvejene:

- Zoom ind: Ctrl + plustasten (eller + på det numeriske tastatur)
- Zoom ud: Ctrl + minustasten (eller - på det numeriske tastatur)
- Tilpas til vindue: Shift+Z

### Fortryd og gentag

- **Fortryd** (Ctrl+Z) og **Gentag** (Ctrl+Y eller Ctrl+Shift+Z) går tilbage og frem i de sidste handlinger.
- Fanen **Historik** i egenskaberne viser listen over udførte handlinger. Klik på en af dem for at vende projektet tilbage til det punkt.

### Navigér i videoen

- Mellemrum: afspil eller pause.
- Piletasterne venstre og højre: gå et billede tilbage eller frem.
- Shift med piletasterne: gå et sekund tilbage eller frem.
- Op og ned: gå til det forrige og det næste snit.
- Home og End: gå til begyndelsen og slutningen.

## Visuelle effekter, tekst og overgange

For at anvende en effekt skal du vælge klippet på tidslinjen og bruge fanerne i egenskaberne. Du kan også bruge sektionerne i biblioteket, såsom **Effekter**, **Farve** og **Overgange**: klik to gange på et element for at anvende det ved markøren eller på det valgte klip, eller brug knappen **Anvend på det valgte klip**. Effekter og overgange gælder også for billeder, klistermærker og tekster, og fanen **Farve** justerer farverne på billeder og klistermærker. Når du indsætter et klip, åbner egenskabspanelet automatisk på den rigtige fane: **Tekst** for tekster, **Video** for videoer, billeder og klistermærker, og **Lyd** for lydklip.

![Overgangsbiblioteket ved siden af monitoren og tidslinjen.](imagens/en/transicoes.jpg)

Sektionen **Effekter** i biblioteket viser de færdige videoeffekter som miniaturer, opdelt efter kategori (vælg kategorien i listen over miniaturerne): **Tendenser**, **Åbninger**, **Afslutninger**, **Kærlighed**, **Fest**, **Kant**, **Fremhævning**, **Forvrængning**, **Digital fejl**, **Glimt**, **Grunge**, **Forstørrelsesglas**, **Lys**, **Retro**, **Ryst**, **Slides**, **Delt skærm**, **Timer**, **Søger** og **Hjælpeværktøjer** (sløring, skarphed, vignet, chroma key og de øvrige grundlæggende effekter). Hver miniature viser effekten anvendt på et rigtigt videoudsnit; ved bevægelseseffekter, såsom **Ryst**, overlapper miniaturen nabo-øjeblikke for at vise bevægelsen. Effekterne animeres efter klippets tid: **Åbninger** afslører videoen i begyndelsen af klippet, **Afslutninger** skjuler den til sidst, og **Timer** følger klippets varighed. Når en effekt er anvendt, vises den på fanen **Effekter** i egenskaberne, hvor du vælger stil, intensitet, hastighed, farve og andre justeringer.

Sektionen **Filtre** i biblioteket (ved siden af **Effekter**) indeholder færdige looks, der på én gang ændrer farve, stemning og stil på video eller billede uden at justere hver parameter. Vælg kategorien i listen over miniaturerne: **Grundlæggende**, **Højlys**, **Monokrom**, **Livsstil**, **Filmisk**, **Retro**, **Forår**, **Indendørs**, **Nat** og **Kreative**. Hver miniature viser filteret anvendt på et rigtigt videoudsnit fra en strand. Vælg klippet og klik to gange på filteret (eller brug **Anvend på det valgte klip**). Filteret består af almindelige effekter (farvejusteringer, kurver, farvehjul, vignet, kornethed, blød lysstyrke), som vises på fanen **Effekter** i egenskaberne: der justerer eller fjerner du hver enkelt.

### Fanen Video

![Fanen Video i klipegenskaberne, med transformation og 3D.](imagens/en/aba-video.jpg)

Denne fane samler klippets bevægelses- og tidsindstillinger:

- **Transformation**: position X og Y, skala, rotation og opacitet. Ved siden af hver værdi er en knap ◇, der opretter et keyframe. Du kan også gøre det direkte på monitoren: med klippet valgt på tidslinjen trækker du det inde i videoen for at flytte det, trækker i det runde håndtag over boksen for at dreje det (med Shift i trin på 15°), og på billeder, klistermærker, videoer og former trækker du i et hjørne for at ændre størrelsen. Tekster kan kun flyttes og drejes.
- **Keyframes**: et keyframe gemmer en værdi på et bestemt tidspunkt. Når der er keyframes, ændrer programmet værdien gradvist mellem dem. Brug **Forrige nøglebillede** og **Næste keyframe** til at navigere mellem dem, og **Interpolation** til at vælge kurven: Glat (indgang og udgang), Lineær, Accelererende, Decelererende eller Behold (spring).
- **3D (perspektiv)**: rotation X, rotation Y og dybde, for at give klippet en fornemmelse af dybde. Knappen **3D-kortvending** får klippet til at dreje som et kort. Det er ikke en fuld 3D-model.
- **Færdige animationer**: klare bevægelseseffekter til at anvende, såsom indflyvning fra venstre, zoom ind, Ken Burns (langsom zoom), puls, drej, gynge, hop og tone ind og ud.
- **Beskæring**: skærer videokanterne af fra venstre, toppen, højre og bunden. Kontrollerne skjuler kun kanterne; projektets størrelse forbliver den samme. For at videoen virkelig får den beskårne størrelse, klik på **Anvend beskæring på videoen**: projektet får så størrelsen af det beskårne område, i pixels af den oprindelige video (en 1920×1080-optagelse uden de 25 % fra venstre bliver 1440×1080), det beskårne område fylder billedet, og eksporten får disse mål. Tekster og andre klip følger med. Klippet må ikke være drejet og må ikke have keyframes for position eller skala. Ctrl+Z fortryder.
- **Mix**: blandingstilstand med andre lag, såsom Multiplicer, Skærm, Overlay, Blødt lys, Addér, Mørkere, Lysere og Differens. Lige under bruger **Track Matte** et andet spor som matte (maske) for klippet, til tekstudfyldninger, logo-afsløringer, luma-overgange og lagdelte effekter: vælg under **Vælg spor** det spor, der skal være maske (video, billede, tekst eller undertekst), og under **Sammensæt med** tilstanden, **Alpha Matte** (vises, hvor sporet dækker, efter gennemsigtigheden) eller **Luma Matte** (vises, hvor sporet er lyst; det mørke forsvinder); **Invertér** viser klippet, hvor sporet ikke dækker. Mens et klip bruger sporet som maske, vises det ikke selv, og uden et klip på kildesporet i det øjeblik er masken tom.
- **Fades**: **Gradvis indtoning** og **Udtoning**, fra 0 til 10 sekunder, så klippet dukker op og forsvinder blidt.
- **Hastighed**: forudindstillede hastigheder eller en anden hastighed. Under 1× kan indstillingen **Udjævnet slowmotion** blande nabobilleder for at mindske hop. **Afspil baglæns** viser klippet fra slutningen mod begyndelsen, med det koblede lyd også vendt om (også i klippets genvejsmenu; klippet får symbolet ◀ på tidslinjen). Gælder ikke for frosne billeder. Baglæns afkoder programmet det foregående udsnit i blokke og bruger op til 192 MB hukommelse pr. video; i lange videoer bør du bruge proxyer, for at afspilningen bliver mere flydende.
  - **Slowmotion ved interpolation (optisk flow)**: under 1× skaber den mellemliggende billeder, der følger bevægelsen, hvilket virker mere flydende end den simple blanding. Den kræver ingen model, men gør afspilning og eksport langsommere.
  - **Kurve**: hastighedskurve (speed ramping). Vælg **Montage**, **Helt**, **Kugle**, **Hop**, **Accelerer** eller **Decelerer**, så klippet accelererer og decelererer inde i sig selv, uden at ændre varighed eller det brugte videoudsnit. **Konstant (uden kurve)** går tilbage til normal hastighed. For et slowmotion, der speeder blødt op og ned (Time Warp), vælg **Langsom i midten**, **Speeder op til sidst** eller **Puls**, eller markér **Time Warp: udjævn kurven** på en vilkårlig kurve; grafen nedenunder er en kurveeditor: den vandrette akse er klippets tid og den lodrette hastigheden (fra 0,1× til 10×, med den stiplede linje ved 1×). Træk et punkt for at ændre dets tidspunkt og hastighed; dobbeltklik et tomt sted for at oprette et punkt, og dobbeltklik et punkt (eller markér det og brug Delete) for at fjerne det, så der altid er mindst to punkter tilbage. Med tastaturet går Tab fra det ene punkt til det næste, og piletasterne flytter det markerede punkt (med Shift i større trin). Teksten under grafen viser det markerede punkt i tal, og et helt træk tæller som ét enkelt Fortryd. Klippets varighed på tidslinjen ændres ikke. Med kurve følger klippets lyd hastigheden (den bliver højere, når den speeder op, og dybere, når den bremser; indstillingen til at bevare tonehøjden gælder ikke med kurve). Når klippet deles eller forkortes, beholder hver del det rette stykke af kurven, uden at ændre det, der vises i hvert øjeblik; **Sammenføj snittene** samler igen dele af samme kurve.
  - **Bevægelsesslør**: bevægelsesspor, når position, skala eller rotation er animeret med keyframes. Ved 100 % dækker sporet et helt billedes interval.
- **Frys billede**, **Gentag segment**, **Udfyld billede**, **Drej 90°** og **Spejl** vandret og lodret.
- **Indgangsovergang**: anvender en overgang mellem dette klip og klippet før det på samme spor. For at bruge den skal de to klip ligge op ad hinanden. Du vælger overgangen og **Overgangsvarighed**. Hvis der ikke er et klip op ad før (et enkelt billede, klistermærke eller en tekst), er overgangen en indgangsovergang: den starter ved klippets begyndelse og afslører det over sporene nedenunder.

- **Kameraesporing**: vælg **Hoved** eller **Krop**, og et virtuelt kamera følger den del af personen. Juster:
  - **Automatisk klip (zoom)**: zoomer billedet ind på målet.
  - **Følg bevægelsen**: hvor meget kameraet følger målet (ved 0 % står det i midten).
  - **Ryst**: kamerarystelse omkring målet.
  - **Sløret baggrund**: slører alt, der ikke er personen.

  Sporingen bruger samme personudskæringsmodel som fanen **Lokal AI** (installér den under **AI-modeller**, hvis du ikke har den endnu). Uden modellen eller uden person i billedet står kameraet i midten, og baggrunden slører ikke. Effekten vises også i listen over anvendte effekter på fanen **Effekter**.
- **Retusering**: retusering af personens ansigt, billede for billede. Klik på **Skønhed**, **Makeup** eller **Slør ansigter** for at tilføje effekten til klippet; justeringerne vises lige under.
  - **Slør ansigter**: finder ansigtet i hvert billede og skjuler det med **Sløring**, **Pixelér** eller **Sort bjælke**. Juster **Intensitet** og **Områdestørrelse**. Virker med ét ansigt pr. billede.
  - **Skønhed**: **Hud · udglat** og **Hud · lysne**, **Mimiklinjer** og **Poser under øjnene** (udglatter disse områder), og formjusteringer: **Ansigt · slankere**, **Øjne · forstør**, **Næse · slankere**, **Mund · størrelse** og **Øjenbryn · hæv** (negative værdier gør det modsatte).
  - **Makeup**: vælg et færdigt **Look** (Naturlig, Glamour, Nat eller Rosa) eller **Ingen**, og juster hver enkelt del: **Øjenvipper**, **Øjenskygge**, **Eyeliner**, **Øjenbryn**, **Læbestift**, **Blush**, **Konturering**, **Highlights**, **Øjenfarve** og **Fregner**. Øjenskygge, øjenbryn, læbestift, blush og iris har egen farve. En del med værdi over 0 % bruger sin egen værdi og farve; ved 0 % gælder det, som look'et fastlægger.
  - **Ansigtstilbehør**: vælg et tilbehør i galleriet og justér **Skala**, **Forskyd vandret**, **Forskyd lodret**, **Roter** og **Uigennemsigtighed**. Med **Følg hovedets hældning** slået til drejer tilbehøret sammen med ansigtet. Effekten er 2D (position, størrelse og drejning i planet) og bruger det største ansigt i billedet; uden ansigt vises der intet.

  Retoucheringen bruger modellen **Face Mesh V2**, der finder 478 punkter i ansigtet. Installér den under **Værktøjer › AI-modeller › Hent modeller…** (ca. 5 MB). Hvis personudskæringsmodellen er installeret, hjælper den med at finde hovedet i billedet. Uden Face Mesh-modellen eller uden synligt ansigt forbliver billedet uændret. Retoucheringen virker bedst med ansigtet forfra og optagende en god del af billedet.

Tilgængelige overgange er: Hårdt klip, Opløsning, Udtoning og indtoning (fade), Zoom, Glid (til venstre, højre, op og ned), Skub (til venstre og højre), Gardin (til venstre, højre, op og ned), Cirkel, Rombe, Ur og Persienner.

### Effekter

![Videoeffekter efter kategori i biblioteket og fanen Effekter i egenskaberne.](imagens/en/efeitos.jpg)

Fanen **Effekter** har to dele. Øverst et gitter med en miniature af hver effekt, der viser resultatet på et rigtigt videobillede: klik på en af dem for at føje effekten til klippet. Nederst listen **Anvendte effekter**, i den rækkefølge effekterne behandles. Hver effekt på listen har skydere til justeringerne samt knapperne **Flyt op**, **Flyt ned** og **Fjern effekt**. Pilen til venstre for navnet viser eller skjuler justeringerne. Dobbeltklik på en skyder for at gå tilbage til standardværdien. Ved farvejusteringer viser en farvet bjælke under skyderen, hvad værdien betyder (f.eks. blå til orange ved temperatur).

Tilgængelige visuelle effekter:

- **Sløring**, **Skarphed**, **Vignet**, **Sort og hvid**, **Sepia**, **Negativ**, **Pixelér**, **Kornet**, **Posterisér** og **Blød glød**.
- **Chroma key**: fjerner en grøn, blå eller anden valgt baggrundsfarve. Har tolerance, blødhed i overgangen, udglatning af kanterne, fjernelse af farvespejling og valgmulighed for at gøre baggrunden gennemsigtig eller ensfarvet.
- **Forfin kanter**: trækker kanten af gennemsigtigheden sammen eller udvider den, udglatter og renser kanternes farve. Brug den efter chroma key eller en maske.
- **Omformatér 360°**: omdanner en 360°-video (ækvirektangulær, med bredde lig det dobbelte af højden) til en almindelig visning. Justér **Retning**, **Hældning**, **Rotation** og **Synsfelt**, og vælg **Visningens billedformat** (16:9, 9:16, 1:1, 4:3 eller 4:5). Opret keyframes for disse værdier, så det virtuelle kamera bevæger sig gennem videoen.
- **Linsekorrektion**: retter krumningen af lige linjer, som skyldes vidvinkelobjektiver og actionkameraer (negative værdier), eller teleobjektiver (positive værdier). **Zoom for at skjule kanterne** forstørrer billedet, så de tomme hjørner forsvinder.
- **Videostøjreduktion**: udglatter kornet i optagelser med lidt lys. **Bevar detaljer** bevarer mere tekstur.
- **Færdige effektfamilier:** i bibliotekets gallerier ligger de nye effekter i otte familier: **Farve og billede**, **Filmiske**, **Belysning**, **Forvrængning og glitch**, **Partikler og stemning**, **Bevægelse og kamera**, **Sammensætning** og **Visuel forvandling**. Hver familie har forudindstillinger; når du anvender en, vises justeringerne i listen **Anvendte effekter** og kan ændres.
- **Farve og billede:** **Duotone** (to farver, en i skyggerne og en i lysene), **Isolér farve** (kun én farve forbliver farvet), **Tilt-shift** (et skarpt bånd og resten sløret, som i en miniature) og **Blød fokus**.
- **Effekter med stilarter** (hver har en stilvælger og justeringer): **Biograf** (filmkorn, filmbrænd, anamorfisk, bokeh, kromatisk aberration), **Belysning** (stråler, lysfejning, blitz, puls), **Digitalt signal** (støj, interferens, billedrør, datakorruption), **Stemning** (støv, tåge, røg, gnister, gløder, glimmer, blade), **Kamera** (bevægelses- og zoomsløring, dollyzoom, håndholdt kamera, spor, hastighedslinjer), **Sammensætning** (afrundede hjørner, vandrefleksion, dobbelt ramme) og **Kunstnerisk stil** (tegnefilm, skitse, tegneserie, neonkontur, silhuet, varmekamera, hologram, røntgen, akvarel, oliemaleri).
- Effekter med tilfældighed (korn, gnister, støj og andre) har justeringen **Seed (ændrer tilfældigheden)**: med den samme seed er resultatet det samme i monitoren og ved eksport, og en anden seed ændrer tilfældigheden. Disse effekter animeres selv efter klippets tid.
- **Lydvisualisering**: søjler (normale eller spejlvendte) eller en bølge, der danser til lyden af en sang. Når den tilføjes, vælges sangen fra biblioteket; den skal ligge på tidslinjen. Justér antallet af søjler, højden, farven og uigennemsigtigheden. Brug den på et videoklip eller billedklip (f.eks. en baggrund).

På fanerne **Effekter** og **Farve** viser indstillingen **Sammenlign før/efter i monitoren** videoen uden effekter og uden farvekorrektion til venstre for en linje i monitoren, så du kan sammenligne. Træk håndtaget på linjen mod højre eller venstre for at ændre delingen.

**Animér en effektjustering:** ved siden af hver skyder for visuelle effekter er der en knap ◇ (keyframe). Placér afspilningshovedet på det ønskede tidspunkt og klik på den: justeringen bliver animeret, og knappen bliver til ◆, hvor der er en keyframe. Derefter opretter eller opdaterer det at flytte skyderen på et andet tidspunkt en keyframe der, og programmet ændrer værdien gradvist mellem dem (før den første og efter den sidste keyframe gælder værdien fra den nærmeste keyframe). Med en animeret justering vises også knapperne ◀ og ▶ (gå til den foregående eller næste keyframe) og ✕ (fjern hele justeringens animation og behold værdien fra det aktuelle tidspunkt). Et klik på ◆ fjerner keyframen på det tidspunkt. Keyframes vises som ruder i bunden af klippet på tidslinjen og følger klippet, når du flytter det. Når klippet deles, beholder hver del den rette animation; når starten forkortes, følger animationen indholdet; en ændring af hastigheden ændrer ikke keyframes' tidspunkter. Kun skydere for visuelle effekter kan animeres (ikke stilvælgere, farver, kurver eller lydeffekter). En fil gemt med effektanimation og åbnet i en tidligere version af programmet mister kun denne animation.

Kortene med de muligheder, der allerede er anvendt på klippet, får en fremhævet kant. Et dobbeltklik på et anvendt kort fjerner muligheden: det fjerner effekten, eller for en farveforudindstilling de justeringer, den har oprettet (så længe du ikke har ændret dem).

### Farve

![Panelet Farve med justeringerne for det valgte klip.](imagens/en/cor.jpg)

Fanen **Farve** starter med **Forudindstillinger**: Sort og hvid, Noir, Biograf, Livlig, Varm, Kølig, Udtonet, Retro og Lys og luftig. Klik på en miniature, som viser stilen anvendt på et rigtigt videobillede, for at anvende stilen på klippet. Forudindstillingen kommer på listen over anvendte korrektioner som almindelige justeringer, som du kan ændre eller fjerne. **Fortryd** (Ctrl+Z) fortryder det hele på én gang.

Nedenfor, under **Farveværktøjer** (og i sektionen **Farve** i biblioteket), findes værktøjerne til farvekorrektion:

- **Farvejusteringer**: eksponering, lysstyrke, kontrast, mætning, temperatur, nuance (grøn eller magenta), farvetone, skygger og højlys.
- **Hvidbalance**: angiv den farve, der skulle have været neutral gråtone, og programmet korrigerer farvedominansen.
- **Kurver**: tonekurver for hele videoen og for hver kanal (rød, grøn og blå).
- **Farvehjul**: separat justering af skygger, mellemtoner og højlys.
- **3D LUT (.cube)**: anvender en farvetabel i formatet .cube, som ofte bruges til at give videoen en stil. Vælg intensiteten med skyderen.
- **HSL**: justerer farvetone, mætning og luminans for hvert farveområde (rød, orange, gul, grøn, cyan, blå, lilla og magenta) uden at ændre de andre, f.eks. kun himlens blå. Gråtoner, sort og hvid ændres ikke.
- **HDR**: HDR-udseende, som gendanner skygger og højlys og forstærker detaljerne. Har intensitet, skygger, højlys, detaljer og livlighed.
- **Nattesyn**: forbedrer videoer optaget om natten. Under **Mørk** lysner den skyggerne og genskaber detaljer uden at overeksponere lysene; under **Oplyst** reducerer den støj og styrer meget lyse skilte og lygtepæle. Den har scenetype, intensitet, reducér støj og beskyt højlys.
- **Korrigér farven automatisk** og **Farvepaletter**: på fanen **Lokal AI**, i afsnittet **Farve**, analyserer knappen **Korrigér farven automatisk** nogle billeder fra klippet og tilføjer en effekt **Farvejusteringer** med eksponering, kontrast, farvestik og mætning allerede rettet (uden AI-model, kun på denne computer); hvis farven allerede er afbalanceret, ændres der intet. Nedenunder anvender **Farvepaletterne** (Sort-hvid, Biograf, Varm, Kold og andre) en stil med ét klik. Værdierne kan stadig redigeres på fanen **Farve**, og **Fortryd** (Ctrl+Z) går tilbage til alt.
- **Tilpas farve**: tilpasser et klips farve og kontrast til et andet klips. Vælg klippet og brug **Tilpas farve til forrige klip** på fanen **Lokal AI**: programmet sammenligner tre billeder fra hvert klip og opretter effekten med forstærkning og forskydning pr. kanal. Justér **Intensitet** for at finde en midtervej.


![Fanen Lokal AI, afsnittet Farve: Korrigér farven automatisk, farvepaletter med ét klik og Tilpas farve til forrige klip.](imagens/en/ia-local-cor.jpg)

### Masker, sporing og stabilisering

![Fanen Sammensætning, med masker, bevægelsessporing og stabilisering.](imagens/en/mascaras.jpg)

Disse funktioner findes på fanen **Sammensætning**. De virker for videoer, billeder, tekster og grafiske elementer.

- **Masker**: opret en form med **+ Rektangel**, **+ Ellipse** eller **+ Frihånd** (punkter, med Ctrl+klik i monitoren). Masken beskærer det, der vises af klippet. Du kan lægge masker sammen, trække dem fra eller bruge deres fællesområde, invertere masken og udglatte konturen.
- **Intelligent pensel**: under **+ Intelligent pensel** fører du penslen hen over et hvilket som helst objekt i monitoren (en person, en hat, en bil), og AI'en tegner dets maske med det samme. Klik eller træk for at medtage; **Alt+klik** eller højreklik udelukker det, der blev udeladt. **Enter** (eller **Accepter** i bjælken over monitoren) opretter masken, **Esc** annullerer, og **Backspace** fortryder det sidste punkt. Den oprettede maske er en almindelig fri maske: justér punkterne, udjævningen, inversionen og nøgleformen som på de andre. Billedet, der bruges, er det ved afspilningshovedet, og at flytte afspilningshovedet annullerer penslen. Hvis modellen til intelligent udvælgelse (SAM 2, cirka 190 MB) endnu ikke er installeret, viser afsnittet selv knappen **Installér modellen til intelligent udvælgelse**. Alt kører på denne computer.
- **Følg objektet i videoen**: med en fri maske markeret vælger du under **Følg objektet i videoen** **Retning** (fra afspilningshovedet til slutningen, til begyndelsen eller hele klippet) og **Tilstand** (Hurtig, Afbalanceret eller Præcis) og klikker på **Følg objekt**. Masken følger objektet og får nøgleformer. For at rette justerer du formen på ét billede og følger igen derfra. Med grafikkort tager det cirka 0,2 s pr. behandlet billede; på processoren cirka 2 s. Sporingen viser det skønnede tidsforbrug, før den begynder, og stopper selv ved et scenecut (masken ændres ikke derfra). Hvis objektet forsvinder i et scenecut, stopper sporingen der; **Fortsæt i næste optagelse** flytter afspilningshovedet til det første billede i den næste optagelse og slår den intelligente pensel til, allerede med et punkt, hvor objektet var, så du kan markere objektet igen og følge det derfra. Det skønnede tidsforbrug tilpasses den tid, der blev målt ved den sidste sporing, uden indlæsningen af modellen.
- **Brug objektet**: med en maske markeret kombinerer knapperne **Farve kun på objektet**, **Slør baggrunden**, **Sort-hvid baggrund** og **Isoler objektet** masken (indstillingerne Invertér og Farvemaske) med en effekt i én redigering, og den fulgte maske bliver ved med at gælde gennem videoen. Klippets effekter gælder så kun inden for (eller kun uden for) masken. Yderligere tre knapper: **Ret objektets farve** analyserer kun objektets pixels (efter den animerede maske) og anvender farvekorrektionen på det, med ét klik; **Objekt på eget lag** kopierer objektet til et nyt spor over klippet, så du kan flytte, dreje, forstørre eller give det effekter uden at røre baggrunden; og **Fjern objektet** udfylder maskens område, i alle klippets billeder, med den baggrund, der sandsynligvis findes bagved (modellen MI-GAN, installeret med knappen, der vises lige der; den kører på grafikkortet, cirka 0,04 s pr. billede (på processoren cirka 0,5 s), og det skønnede tidsforbrug vises, før det begynder; hvis maskens sporing slutter før klippets slutning, advarer programmet. Modellen LaMa, langsommere og kun på processoren, accepteres stadig, hvis den allerede er installeret). Den nye video erstatter klippets, uden masken, og **Fortryd** går tilbage til originalen.
- **Farvemaske (kun effekter)**: når den er markeret, beskærer masken ikke klippet; i stedet begrænser den farvekorrektionen og effekterne til dens område (f.eks. at lysne kun ansigtet eller sløre kun et skilt). Maskens udglattede kant skaber overgangen.
- **Formnøgle**: med knappen **◇ Formnøgle** ændrer masken form hen over tid.
- **Bevægelsessporing**: markér et objekt i monitoren, klik på **Spor**, og programmet følger objektet. Et andet klip kan derefter **Følg** bevægelsen med indstillingen **Følg**. Brug **Slip** for at slå den fra.
- **Forankr til ansigtet**: med en tekst, et billede, en figur eller en sticker markeret (på et spor over en video med en person) vælger du videoen, **ansigtspunktet** (midten af øjnene, venstre eller højre øje, næse, mund, pande, hage eller kinder; venstre og højre er, som du ser det på skærmen) og klikker på **Forankr**. Programmet måler ansigtet én gang, på din computer, og elementet følger derefter punktet. Justér **X-forskydning** og **Y**, **Udjævning**, og markér **Følg ansigtets størrelse** og **Følg hovedets hældning**, hvis du vil. Statuslinjen viser **Ansigt fundet** eller **Intet ansigt i dette billede**: uden ansigt bliver elementet 0,5 s på den sidste position og forsvinder så, og det vender tilbage, når ansigtet kommer igen. Kun billedets hovedansigt følges. **Gentag analyse** måler igen, **Slip** slår fra, og **Ryd analyse** sletter også videoens måling. Det bruger modellen med ansigtspunkter (den samme som under **Video › Retusering**); uden den vises knappen **Installér ansigtspunktmodellen** på selve fanen. Intet sendes til skyen.
- **Stabilisering**: **Analysér og stabilisér** måler kameraets bevægelse og kompenserer for rystelser. Justér **Blødhed** og billedets **Forstørrelse**. Brug **Fjern stabilisering** for at fortryde.


![Intelligent pensel i monitoren: objektets kontur vises med det samme, med bjælken Fortryd punkt, Accepter og Annullér uden for videoen.](imagens/en/mascaras-pincel.jpg)

![Fanen Sammensætning: Brug objektet (Farve kun på objektet, Slør baggrunden, Sort-hvid baggrund, Isoler objektet) og Følg objektet i videoen, med retning, tilstand og skønnet tidsforbrug.](imagens/en/mascaras-acompanhar.jpg)

![Fanen Sammensætning, afsnittet Masker: **+ Intelligent pensel**, **+ Rektangel**, **+ Ellipse** og **+ Fri**, masken i listen og knapperne til at redigere, oprette nøgleform og fjerne.](imagens/en/mascaras-formas.jpg)

![Fanen Sammensætning: kombination, følg, invertér, farvemaske (kun effekter), blød kontur, udjævn kant, træk sammen/udvid og uigennemsigtighed.](imagens/en/mascaras-ajustes.jpg)

![Fanen Sammensætning: Bevægelsessporing, Følg bevægelse og Stabilisering.](imagens/en/rastreamento.jpg)

### Grafiske elementer og figurer

![Sektionen Grafiske elementer i biblioteket, med figurer og klistermærker.](imagens/en/graficos.jpg)

I sektionen **Grafiske elementer** i biblioteket dobbeltklikker du på en figur for at indsætte den ved afspilningshovedet. De tilgængelige figurer er: Rektangel, Afrundet rektangel, Cirkel, Linje, Pil, Stjerne, Sekskant, Talebobbel og Hjerte. Du kan justere udfyldningen og konturfarven på fanen **Sammensætning**.

Du kan også importere en vektorgrafik med knappen **Importer SVG…**.

Under **Stickers** er der 14 tegninger, der hører til programmet (stjerne, hjerte, flamme, lyn, lille krone, hjertebriller, læber, tale- og tankebobler, pil, udråbstegn, glimt, sky og tåre). Klik på en sticker for at indsætte den ved afspilningshovedet i 4 sekunder (den kommer også ind i biblioteket, i kategorien Stickers), og brug **Forankr til ansigt eller sporing…** til at åbne fanen **Sammensætning** med den markeret og fæstne den til et ansigtspunkt eller en sporing.

Under **Klistermærker** vises klistermærkerne fra de installerede pakker. Programmet følger allerede med pakken **Grundlæggende** med 96 klistermærker: til almindelig brug (pile, fremhævningscirkel, rigtigt og forkert, talebobler, hjerte, stjerne, emojis, knapperne Abonnér og Synes godt om, mærkater som Ny og Tilbud med flere), geometriske figurer (cirkel, kvadrat, rektangel, trekant, rombe, femkant og sekskant), kortnåle med top i firkant, rund, sekskant, rombe, stjerne, hjerte eller trekant, samt kortnåle for byens interessepunkter (lufthavn, busstationer, tog og metro, hospital, politi, brandvæsen, skole, museum, park, restaurant, hotel med flere). Pakken kan ikke fjernes, men den kan eksporteres. Klik på et klistermærke for at indsætte det ved afspilningshovedet i 3 sekunder, i 40 % af størrelsen (justér på fanen Video), på et frit billedspor (eller på et nyt spor kaldet Klistermærker). Billedet kommer også ind i biblioteket, i kategorien Klistermærker.

### Tekster og undertekster

![Sektionen Tekster i biblioteket og fanen Tekst for den valgte titel.](imagens/en/textos.jpg)

### Indsæt tekster

I sektionen **Tekster** i biblioteket dobbeltklikker du på en skabelon for at indsætte den ved afspilningshovedet:

- **Almindelig tekst**: fed tekst med blød skygge.
- **Titel**: stor titel i midten med indgang med zoom.
- **Bundlinje (lower third)**: navn og stilling i nederste venstre hjørne, med boks og fremhævningsbjælke.
- **Rullende kreditter**: en liste over kreditter, der kører op over skærmen under klippet.
- **Undertekst**: undertekst på undertekstsporet, med mørk boks nederst i billedet.

Vælg teksten på tidslinjen for at redigere den. Fanen **Tekst** i egenskaberne har:

- **Indhold**: teksten. Tryk på Enter for at lave et linjeskift.
- **Skrifttype**: skrifttyper fra Windows eller skrifttyper, der er tilføjet programmet med **+ Skrifttype** (.ttf- eller .otf-filer).
- **Fed**, **Kursiv** og **Understregning**.
- **Farver** for teksten, konturen, baggrundsboksen og skyggen. Brug formatet #RRGGBB eller #AARRGGBB til at angive farven.
- **Justering** og **Ankerpunkt**.
- **Indgangsanimation** og **Udgangsanimation**: f.eks. udtoning, glidning eller zoom.

Tekstens position, skala, rotation og uigennemsigtighed findes på fanen **Video**.

For at genbruge en færdig tekst (stil, animationer og varighed) skal du vælge den og bruge **Gem den valgte tekst som titel…** i sektionen Tekster (eller i klippets genvejsmenu). Den vises under **Gemte titler**; vælg den og klik på **Indsæt gemt titel** for at indsætte den ved afspilningshovedet. Titler fra installerede pakker vises på samme liste.

### Undertekster

Undertekster er tekster med tidspunkter, organiseret på undertekstsporet. Sådan arbejder du med dem:

- **Værktøjer › Importer undertekster (SRT/VTT)…**: henter en færdig undertekstfil ind (SRT, VTT eller ASS/SSA). De importerede undertekster og dem, AI'en har genereret, lægges på et eget undertekstspor, som du administrerer, formaterer, justerer og eksporterer for sig.
- **Værktøjer › Eksportér undertekster (SRT/VTT)…**: gemmer projektets undertekster som en SRT-, VTT- eller ASS-fil; ved eksport af videoen kan undertekstfilen ved siden af også være SubStation Alpha (.ass).
- **Værktøjer › Undertekstredigering**: åbner et vindue, hvor du kan se og redigere alle underteksterne. Du kan tilføje, fjerne og redigere teksten og tidspunkterne, gå til en bestemt undertekst og forskyde alle på én gang, i sekunder.
- **Generer undertekster**: opretter undertekster automatisk ud fra talen. Se afsnittet Kunstig intelligens.

Når du eksporterer videoen, kan du vælge mellem at gemme en undertekstfil ved siden af videoen eller tegne underteksterne ind i selve videoen (indbrændte undertekster).

## Lyd

### Lydmixer

Åbn mixeren under **Værktøjer › Lydmixer** eller med knappen på værktøjslinjen. Den viser en kolonne for hvert lydspor med:

- **Lydstyrke** (fader) og **panorering** (venstre og højre). Dobbeltklik på faderen eller panoreringen for at gå tilbage til standard.
- **M** (dæmp): dæmper sporet.
- **S** (solo): lader kun sporene i solo høres.
- Niveaumålere, der bevæger sig under afspilningen.

### Fanen Lyd for klippet

![Fanen Lyd for klippet, med bølgeformen, lydstyrken og normaliseringen.](imagens/en/aba-audio.jpg)

Vælg et lydklip, eller en video med lyd, og brug fanen **Lyd**:

- **Bølgeform**: øverst på fanen vises klippets lyd, med afspilningshovedet på tidslinjen i rødt. Klik eller træk på den for at gå til et andet tidspunkt i lyden; afspilningshovedet på tidslinjen og monitoren følger med.
- **Lydstyrke**: 100 % er den oprindelige lydstyrke. Med knappen ◇ opretter du et keyframe for lydstyrke. Så kan du fx sænke musikken under en tale.
- **Gradvis indtoning** og **Udtoning**: fades fra 0 til 10 sekunder, så lyden begynder og slutter blødt.
- **Normalisér lydstyrke**: justerer lydstyrken til et loudness-mål (standard EBU R128), uden at overskride et sikkert toppunkt. Vælg **Lydstyrkemål (loudness)** før du anvender.
- **Fjern stilhed**: klipper de stille dele ud af klippet. Justér **Tærskel**, under hvilken lyden regnes som stilhed, og den **Mindste varighed** af stilheden.
- **Slag**: med musikken valgt, opretter **Markér slag** en markør ved hvert slag, og **Klip videoer på slagene** deler de video- og billedklip, der afspilles sammen med musikken, ved hvert slag (til klip i rytme). Justér **Følsomhed**: en højere værdi finder flere slag.
- **Dæmp under tale**: med musikken valgt, klik på **Dæmp under tale**, og programmet sænker dens lydstyrke i de dele, hvor der er tale på de andre spor (fortælling, interview). Vælg **Reduktion** (standard −12 dB) og **Overgang** (varigheden af nedtoningen og optoningen). Resultatet er keyframes for lydstyrke, som du kan justere; **Fjern nedtoning** sletter denne animation. Med taledetektionsmodellen installeret er registreringen mere præcis; uden den bruger programmet lydniveauet.
- **Synkroniser via lyd**: hvis du har optaget det samme øjeblik med to kameraer eller med en lydoptager, skal du vælge de to klip og klikke på **Synkroniser**. Programmet justerer de to lyde. Klippet på det øverste spor står stille, og det andet flyttes.
- **Behold tonehøjden ved hastighed**: når klippet fremskyndes eller bremses, bevarer stemmen en naturlig tonehøjde.

### Lydeffekter

![Lydeffekter på fanen Lyd, under dæmpningen og synkroniseringen.](imagens/en/efeitos-audio.jpg)

På samme fane finder du effekterne under **Tilføj lydeffekt**:

- **Equalizer**: bas, mellemtoner og diskant, med bas-afskæring.
- **Kompressor**: bringer de kraftige dele tættere på de svage, med tærskel, forhold, angreb, udløsning og kompensationsforstærkning.
- **Støjreduktion**: reducerer hvæsen og konstant støj, som fra en ventilator eller et aircondition. Har styrke og følsomhed.
- **Ekko**: gentagelser af lyden med forsinkelse.
- **Efterklang**: simulerer lyden i et rum.
- **Telefon / radio**: lyden af en telefon eller en gammel radio.
- **Forvrængning**: mætning af lyden.
- **Skift stemme**: færdige stemmer (**Dyb**, **Høj**, **Jordegern**, **Monster** og **Robot**) eller, under **Tilpasset**, **Tonehøjde** i halvtoner og styrken af **Robot**. Hastigheden ændres ikke.

Effekterne anvendes i den rækkefølge, de vises i listen **Anvendte lydeffekter**.

## Kunstig intelligens

![Fanen Lokal AI i egenskaberne, med Baggrund og personer, Scener og Farve.](imagens/en/ia.jpg)

Programmets funktioner for kunstig intelligens, der er beskrevet i denne sektion, kører kun på din computer. Ingen video, lyd, billede eller tekst sendes til internettet. AI i skyen er en valgfri tilføjelse, der er slået fra som standard: se **AI-central (AI i skyen)**, det følgende emne.

Funktionerne findes på fanen **Lokal AI** i egenskaberne, når du vælger et klip på tidslinjen. De lokale modeller administreres under **Værktøjer › Lokale AI-modeller**. Fanen **Ekstern AI** (panelet Egenskaber, til højre) hører til fjern-AI: vælg en model blandt de aktiverede udbyderes (dem, der allerede har en nøgle), brug det klip, der er valgt på tidslinjen (hele filen), og medierne fra fanen Bibliotek som input, og send. Afsendelsen beder om dit samtykke og vises også i Central for fjern- og cloud-AI (Opgaver, Forbrugshistorik, Bibliotek). Resultatet gennemses inde i editorens monitor med **Gennemse i monitoren**, og **Indsæt på tidslinjen** fører det ind i projektet.

### Nødvendige modeller

Hver funktion bruger en AI-model. Modellen til **Fjern baggrund** følger med programmet. De øvrige skal installeres én gang via værktøjet **Hent AI-modeller**. Når modellen til en funktion ikke er installeret, er knappen deaktiveret, og meddelelsen "Ikke tilgængelig — installér modellen under Værktøjer › AI-modeller." vises.

![Vinduet Hent AI-modeller med de valgfrie modeller.](imagens/en/modelos-ia.jpg)

| Funktion | Model | Skal installeres | Kører på |
|---|---|---|---|
| Fjern baggrund | MODNet | Nej, følger med programmet | CPU eller GPU |
| Beregn masker i baggrunden | MODNet | Nej, følger med programmet | CPU eller GPU |
| Spor person | MODNet | Nej, følger med programmet | CPU eller GPU |
| Generer undertekster | Whisper large-v3 turbo | Ja, ca. 550 MB | Kun CPU |
| Isolér stemme | GTCRN | Ja, ca. 0,5 MB | Kun CPU |
| Reducér støj med AI | GTCRN | Ja, ca. 0,5 MB | Kun CPU |
| Fjern segmenter uden tale | Silero VAD 5 | Ja, ca. 2,3 MB | Kun CPU |
| Find scener | TransNetV2 | Ja, ca. 31 MB | CPU eller GPU |
| Forbedr billede | Swin2SR let 2× | Ja, ca. 8 MB | CPU eller GPU |
| Opskalér video 4× (hurtig) | Real-ESRGAN generel | Ja, ca. 2 MB | CPU eller GPU |
| Opskalér video 4× (fuld) | Real-ESRGAN RRDBNet | Ja, ca. 64 MB | CPU eller GPU (dedikeret grafikkort) |
| Opskalér video 4× (anime) | APISR | Ja, ca. 6 MB | CPU eller GPU |
| Retouchering (skønhed og makeup) og sløring af ansigter | Face Mesh V2 | Ja, ca. 5 MB | Kun CPU |
| Intelligent pensel og følg objekt | SAM 2.1 Tiny | Ja, ca. 181 MB | CPU eller GPU |
| Fjern objekt | MI-GAN (LaMa) | Ja, ca. 27 MB (LaMa: 198 MB) | CPU eller GPU |
| Virtuel assistent (svar i naturligt sprog) | Phi-4-mini-instruct | Ja, ca. 3,2 GB | CPU eller GPU |

Find scener fungerer også uden modellen TransNetV2, ved at sammenligne billederne i videoen. I så fald er præcisionen lavere.

Talegenkendelsen (undertekster) bruger Silero VAD til at finde dele med tale. Når du installerer Whisper, installeres Silero VAD automatisk med.

> Modellerne i tabellen optager plads på disken og også hukommelse, når de bruges. Whisper kræver fx ca. 1,5 GB ledig hukommelse.

### Fjern baggrund

![Fanen AI, med Fjern baggrund øverst.](imagens/en/remover-fundo.jpg)

Adskiller personen fra baggrunden og gør baggrunden gennemsigtig, eller erstatter den med noget andet. Brug det på fanen **Lokal AI** med **Fjern baggrund med AI**. Billedet over knappen viser resultatet: personen udklippet på et skakternet, der viser gennemsigtigheden.

- **Ny baggrund**: vælg **Gennemsigtig**, **Ensfarvet**, **Sløring** eller **Billede eller video fra biblioteket**. I sidstnævnte tilfælde vælger du filen under **Baggrundsmedie**.
- **Behold**: behold personen (forgrunden) eller baggrunden, for at fjerne personen.
- **Justeringer**: maskens tærskel, sammentrækning eller udvidelse af kanten, kantudglatning og udglatning mellem billeder findes på fanen **Effekter**, under **Anvendte effekter**. Udglatning mellem billeder reducerer kantens rystelser fra ét billede til det næste.

Modellen er primært trænet på portrætter. I scener med objekter, der ligner personer, kan den beholde dele af baggrunden.

Brug **Beregn masker i baggrunden** for at behandle hele klippet på forhånd. Så bliver afspilningen og eksporten hurtigere. Resultatet gemmes i cachen.

Brug **Spor person med AI** til at oprette et spor af personens position. Derefter kan du på fanen **Sammensætning** knytte tekster eller grafiske elementer til personen.

### Generer undertekster

![Fanen Lokal AI, afsnittet Automatiske undertekster: talens sprog og knappen Generer undertekster.](imagens/en/ia-local-legendas.jpg)

Opretter undertekster automatisk ud fra klippets tale.

1. Vælg klippet, og gå til fanen **Lokal AI**.
2. Under **Talesprog** vælger du portugisisk, engelsk, spansk, fransk, tysk eller det automatiske sprog. Listen starter med det sprog, der er valgt i grænsefladen.
3. Klik på **Generer undertekster med AI**.
4. Underteksterne vises på undertekstsporet. Gennemgå dem i **Undertekstredigering**.

Genkendelsen kører på processoren og tager cirka 4 minutter for en video på 10 minutter. Følg fremdriften på fremdriftslinjen på fanen.

### Isolér stemme og reducér støj

![Fanen Lokal AI, afsnittet Stemme: gør den originale lyd stum, isolér stemmen og reducér støj, med intensiteten.](imagens/en/ia-local-isolar-voz.jpg)

- **Isolér stemme med AI**: adskiller stemmen fra omgivelserne. Programmet opretter to nye spor, ét med stemmen og ét med omgivelserne.
- **Reducér støj med AI**: reducerer baggrundsstøjen med den valgte **Styrke af støjreduktion**. Nyttig til optagelser med hvæsen eller summen.
- **Forbedr stemmen**: tilføjer støjreduktion, equalizer (basafskæring og tilstedeværelse) og kompressor, allerede kalibreret, til lydklippets stak. Kontrollerne **Klarhed** og **Fylde** (0 til 100) justerer effekterne med det samme, under afspilningen. Der omskrives ingen lydfil, og effekterne kan stadig redigeres på fanen **Effekter**; **Fjern forbedring** fjerner dem alle på én gang.
- **Færdige scenarier**: **Vlog udendørs** (mere støjreduktion og basafskæring, til vind og trafik), **Gruppeinterview** (mere jævne stemmer, uden efterklang), **Voice-over indendørs** (fyldig og varm stemme, med kort efterklang) og **Stemme med baggrundsmusik**. Hvert scenarie vælger kun værdierne for **Klarhed**, **Fylde** og **Forskønnelse**; bagefter justerer du frit. Under **Stemme med baggrundsmusik** søger programmet også efter tale i stemmeklippet (model til talegenkendelse) og sænker musikken, der spiller samtidig på et andet lydspor, i de dele med tale, som med **Dæmp under tale**. Uden musik eller uden modellen justeres kun stemmen, og programmet giver besked.
- **Kalibrering og AI i scenarierne**: med **Kalibrér efter klippets lyd** slået til måler programmet den oprindelige lyd (baggrundsstøj, basrumlen som vind og trafik, stemmens tone, lydstyrkevariation og rummets efterklang) og tilpasser **Klarhed**, **Fylde** og **Forskønnelse** til disse målinger i stedet for at bruge faste værdier; uden tydelig tale bruger det scenariets værdier. Med **Reducér støj med AI først** går lyden én gang gennem AI-støjreduktionen (GTCRN) på et nyt spor (originalen gøres stum, hvis feltet Gør den originale lyd stum er markeret), og realtidseffekterne går til den nye lyd, uden den almindelige støjreduktion. Under **Stemme med baggrundsmusik**, hvis musikken er blandet i det samme spor, adskiller programmet stemme og omgivelser med den samme model, behandler stemmen og sænker omgivelserne i de dele med tale. Det kræver modellen til stemmeforbedring; **Fortryd** (Ctrl+Z) går tilbage ét trin ad gangen.
- **Forskøn stemmen**: giver stemmen varme, glans og en kort efterklang, også i realtid, med kontrollen **Forskønnelse** (0 til 100) og knappen **Fjern forskønnelse**. AI-støjreduktionen (GTCRN) er stadig et trin, der behandler udsnittet og anvendes én gang; forbedringen og forskønnelsen er realtidseffekter.

Disse handlinger udføres med klippets lyd, sådan som den lyder på tidslinjen. Markeringen **Gør den originale lyd stum** forhindrer, at du hører den gamle lyd sammen med den nye.


![Fanen Lokal AI: Stemme, Forbedr stemmen (færdige scenarier, klarhed og fylde) og Forskøn stemmen.](imagens/en/ia-local-voz.jpg)

### Fjern segmenter uden tale

Finder dele uden tale og fjerner dem fra klippet. Brug **Minimumspause** til at angive den mindste pauselængde, der skal klippes, og klik derefter på **Fjern segmenter uden tale med AI**. Denne funktion kræver modellen Silero VAD installeret; uden den er knappen ikke tilgængelig. Vil du klippe stilhed uden AI, brug fanen **Lyd** (**Fjern stilhed**).

### Find scener

Finder skift af scene i videoen og opretter en markør ved hver enkelt.

1. Vælg klippet, og gå til fanen **Lokal AI**.
2. Justér **Følsomhed for scener**. Jo højere, desto flere scener findes.
3. Markér **Del klippet ved hver scene**, hvis klippet skal klippes ved hver scene.
4. Klik på **Find scener**.

### Forbedr billede

Forstørrer et foto 2× ved at genskabe detaljerne. Vælg billedet, gå til fanen **Lokal AI**, og klik på **Forbedr billede med AI**. Hvis modellen endnu ikke er installeret, vises knappen **Installér forbedringsmodellen** på selve fanen. Klippet bruger nu det nye billede. For at gå tilbage til originalen bruger du **Fortryd**. Uden modellen Swin2SR bruger funktionen en af de allerede installerede videoopskaleringsmodeller (Real-ESRGAN eller APISR): fotos på op til 2 megapixel bliver 4× større, og de større bliver 2×.

Forstørrer klippets videoudsnit 4× ved at genskabe detaljerne og genererer en ny video (med den originale lyd), som klippet derefter bruger; for at gå tilbage til originalen bruger du **Fortryd**. Vælg klippet, gå til fanen **Lokal AI**, afsnittet **Opskalér video (4×)**, vælg modellen og klik på **Opskalér video**. Programmet vurderer din computer (grafikkort, hukommelse) og angiver den mest passende model, med et skønnet tidsforbrug: **Real-ESRGAN hurtig** egner sig til almindelige videoer og computere uden dedikeret grafikkort; **Real-ESRGAN fuld** giver den bedste troværdighed i virkelige videoer, men kræver et dedikeret grafikkort; **APISR** er til anime og tegnefilm. Indstillingen **Begræns til 4K** reducerer resultatet til 3840 × 2160, når 4× ville overstige det. Arbejdet kører på denne computer, billede for billede, og kan annulleres.


![Fanen Lokal AI: Opskalér video (4×), med modelanbefalingen til computeren, det skønnede tidsforbrug og knappen til at installere modellen.](imagens/en/ia-local-ampliar.jpg)

### Annullér en behandling

Mens en funktion med AI kører, vises en fremdriftslinje. Klik på **Annullér AI-behandling** for at afbryde.

### Virtuel assistent

Besvarer spørgsmål om programmet og om videoredigering ud fra denne manual, på programmets sprog og uden internet. Åbn den under **Hjælp › Virtuel assistent** (Shift+F1): panelet vises til højre for editoren. Skriv spørgsmålet, og tryk på Enter (Shift+Enter giver et linjeskift). Uden en samtale foreslår panelet nogle spørgsmål. Assistenten åbner også inde i AI-centralen, med knappen **Virtuel assistent**.

![Virtuel assistent der svarer på et spørgsmål, med afsnittet i manualen angivet.](imagens/en/assistente.jpg)

- Ud over manualen kender assistenten **editorens AI'er**: udbyderne, modellerne, hvad hver enkelt gør, priserne og parametrene i **AI-centralen**, og de **lokale AI'er** (hvad hver model muliggør, størrelse, licens og brug). Spørg for eksempel "hvilken model genererer video ud fra tekst, og hvad koster den hos hver udbyder?", "hvilken lokal AI reducerer støjen i stemmen?" eller "lokal AI eller AI i skyen: hvilken skal jeg vælge?". Værdierne kommer fra det katalog, der er i brug, med kontroldatoen; assistenten opfinder ikke en pris, som kataloget ikke har.
- Med sprogmodellen **Phi-4-mini** installeret skriver assistenten et kort svar, der kun bruger de manualafsnit, den fandt, og viser **Kilde i manualen**: klik på den for at åbne manualen i det afsnit. Stopknappen afbryder svaret.
- Uden modellen viser assistenten de manualafsnit, der handler om emnet, med et uddrag fra hvert, og knappen **Åbn i manualen**. Advarslen øverst i panelet installerer sprogmodellen (ca. 3,2 GB, hentet én gang fra de officielle kilder) uden at du forlader editoren; **Ikke nu** skjuler advarslen.
- Modellen bruger grafikkortet, når **AI-enhed** er sat til **GPU (DirectML)** (under **Indstillinger › Ydeevne**), ellers processoren. Det første spørgsmål tager et par sekunder længere, fordi modellen indlæses. Når panelet lukkes, fjernes modellen fra hukommelsen.
- **Ny samtale** sletter samtalen. Svarene kan indeholde fejl, så kontrollér dem i det angivne afsnit.

## AI-central (AI i skyen)

**Central for fjern- og cloud-AI** samler på ét sted den AI, der kører på din computer, og AI i skyen. Åbn den under **Værktøjer › Central for fjern- og cloud-AI**. AI i skyen er **valgfri og slået fra**: så længe du ikke slår den til, forlader intet din computer, og editoren og alle AI-funktionerne beskrevet ovenfor virker normalt, også uden internet. Knappen **Virtuel assistent**, i højre hjørne af Centralens fanestribe, åbner assistenten i et panel til højre, over indholdet; den svarer ud fra manualen og AI-kataloget.

![Overblik over Central for fjern- og cloud-AI med udbyder, månedens forbrug og hurtighandlinger.](imagens/en/central-visao-geral.jpg)

Centralen har ni sektioner i faner øverst: **Overblik**, **Bibliotek**, **Udbydere**, **Modelkatalog**, **Sammenligner**, **Omkostningssimulator**, **Forbrugshistorik**, **Opgaver** og **AI-indstillinger**. Knappen **Tilbage til editoren** fører tilbage til redigeringsvinduet. De næste underafsnit forklarer hver del; en komplet trin-for-trin-gennemgang finder du i **Eksempel: video og billede med fjern-AI**.

- **Hvad skyen er.** Udbydere som OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, Magnific, HeyGen, Kie.ai og ElevenLabs tilbyder modeller, der genererer billeder, video og stemme eller skriver tekster. For at bruge dem skal du have en API-konto **hos udbyderen selv**, med separat betaling: abonnementer til forbrugerapps (som ChatGPT Plus eller Claude Pro) giver ikke adgang til API'erne.
- **Overblik.** Viser, om skyen er slået til eller fra (**Slå skyen til eller fra**), hvor mange udbydere der er forbundet, og hvor mange adgange der er klar, månedens forbrug i forhold til grænsen og **Hurtighandlinger**: **Opret video**, **Opret billede**, **Opret manuskript** og **Voice-over (TTS)**. Infofeltet øverst lukkes med **✕** og vises ikke igen. Så længe der ikke er angivet nogen API-nøgle, er hurtighandlingerne, **Sammenligner** og **Omkostningssimulator** deaktiveret (tippet "Ingen udbyder aktiveret" forklarer det).
- **Slå fra.** Slå den generelle nøgle fra for at blokere alt, eller deaktivér en udbyder. Sletning af den lokale historik sletter ikke det, udbyderen eventuelt har gemt: se dennes politik.

### Udbydere, katalog, sammenligner og simulator

![Sektionen Udbydere med API-nøgle, saldo og status for hver udbyder.](imagens/en/central-provedores.jpg)

Under **Udbydere** vælger du udbyderen, indsætter API-nøglen i **Indsæt API-nøglen** og klikker på **Gem nøgle**: programmet tester nøglen hos udbyderen og slår skyen og den udbyder til (du kan slå dem fra, når du vil). Nøglen gemmes i systemets nøglesamling (Credential Manager på Windows, Secret Service på Linux), aldrig i en konfigurations- eller projektfil. Hvis systemet ikke har en nøglesamling, er AI i skyen utilgængelig; resten af programmet ændres ikke. **Fjern nøgle** sletter nøglen fra samlingen. Hver udbyder viser teksten **Klar til brug** med kontoens faktiske saldo, når udbyderen oplyser en (i dollar, kreditter eller tegn, afhængigt af udbyderen), eller det beløb, der stadig er plads til inden for dine omkostningsgrænser.

Der er tilføjet tre udbydere: **Alibaba** (Model Studio, med modellerne Wan 3.0, Wan 2.7 og Wan 2.6), **BytePlus** (ModelArk, med Seedance 2.5, 2.0 og 1.0) og **Vidu** (Vidu Q3 Pro, Q3 Turbo og Q3 Pro Fast). **Alibaba** adskiller ressourcerne efter region, og API-nøglen, den aktiverede model og adressen skal være fra den samme region. Derfor har Alibaba-kortet under **Udbydere** regionsstyringen: vælg **Region** (Singapore, Beijing, Virginia, Tokyo, Frankfurt eller Hongkong), angiv **Workspace ID** og **API-nøgle**, og klik på **Gem og valider**. Programmet sammensætter selv den rigtige adresse for regionen (du skriver ingen adresse), viser de modeller, der er tilgængelige i den, validerer forbindelsen og gemmer nøglen kun i systemets boks, én pr. region. Det er muligt at konfigurere mere end én region; når du sender en anmodning, vælger du, hvilken af dem den går til. Knapperne **?** ved siden af **Region**, **Workspace ID** og **API-nøgle** forklarer hver identifikator og hvor du finder den i udbyderens konsol. Priserne for Vidu og BytePlus er skøn omregnet fra de officielle tabeller og vises som afventende validering, indtil de er kontrolleret med en rigtig nøgle. Tip om Alibaba: **Workspace ID** er det første stykke af den **API Host**, som konsollen viser i Workspace Management (i adressen `meu-workspace.ap-southeast-1.maas.aliyuncs.com` er det `meu-workspace`); hvis du foretrækker det, kan du indsætte hele API Host i feltet. Brug ikke **AccessKey ID** (begynder med `LTAI`), som er en anden legitimation. **BytePlus** genererer nu også **billeder** (Seedream 5.5, 5.0 Pro, 5.0 Flash, 5.0 Lite, 4.5 og 4.0) og **lyd** (Seed-Audio 1.5: tekst til lyd, lyd eller billede som reference og adskillelse af spor; ved adskillelse kommer alle sporene ind i projektets bibliotek). **Vidu** tilbyder nu video Q4 Preview, Q3, Q2, Q1 og 2.0 (også med referencebilleder), **billeder** (Q2 og Q1) og **lyd** (Audio 1.0, tekst til lyd og lydeffekter med tider). Når du **Annullerer** en opgave, som udbyderen ikke kan annullere, fortsætter programmet med at følge den og henter resultatet, når den er færdig (opgaven kan blive faktureret); et andet klik på **Annullér** stopper ventetiden. **Sådan bruger du Vidu:** Vidus API er et særskilt produkt, faktureret med **kreditter** købt i pakker på platformens websted (platform.vidu.com); et abonnement på webstedet eller i Vidus almindelige app giver ikke API-kreditter. Opret kontoen, generér **API-nøglen** i konsollen, køb kreditter, og indsæt nøglen i Vidu-kortet under **Udbydere**. Hver generering bruger kontoens kreditter, og programmet viser skønnet, før det sender. Programmets priser er skøn, der afventer validering (1 kredit svarer til 0,005 USD i den officielle tabel; pakkerne kan være billigere pr. kredit). Uden kreditter på kontoen udføres genereringen ikke.

![Modelkatalog med filtre, listen over modeller og formularen for den valgte model.](imagens/en/central-catalogo.jpg)

**Modelkatalog** viser hver model én gang, med de udbydere, der tilbyder den, priserne hos hver af dem og funktionerne for hver adgang. Brug **Filtre** (**Udbyder**, **Type indhold** og **Hvad modellen gør**), søgningen **Søg efter model, funktion eller beskrivelse…**, filteret **Vis** (alle, aktiverede eller ikke aktiverede) og **Sortér efter**; **Ryd filtre** går tilbage til start. Hver model viser, om den er **Aktiveret** eller **Ikke aktiveret**. En adgang, der endnu ikke er valideret med en rigtig nøgle, vises som afventer validering; den kan bruges, så snart udbyderen har en nøgle, men afsendelsen kan mislykkes, og programmet advarer om det, før du giver samtykke. Når du vælger en model, viser formularen ved siden af dens felter (prompt, billedformat, varighed, referencefiler…), med knappen **?**, der forklarer hvert felt og de grænser, programmet kontrollerer før afsendelsen. For at fjerne en model fra de lister, du vælger fra (**Fjern-AI** i editoren og **Animer dette billede**), uden at slette den fra kataloget, skal du åbne modellen og klikke på **Skjul denne model fra listerne**. For at se den igen skal du vælge **Skjulte** i filteret **Vis** og klikke på **Vis denne model på listerne**.

![Prissammenligner med laveste pris blandt udbyderne af den samme model.](imagens/en/central-comparador.jpg)

**Prissammenligner** stiller de udbydere, der tilbyder den samme model, side om side og fremhæver **Laveste pris**. **Omkostningssimulator** estimerer en handling, før du sender: vælg modellen, **Antal** (sekunder video, billeder, tegn…) og antallet af **× kørsler**, og se den estimerede omkostning sammen med månedens forbrug. Der sendes intet fra disse skærmbilleder. Værdierne er estimater; det er udbyderen, der opkræver betalingen, og beløbet kan variere.

![Omkostningssimulator med estimatet for en videogenerering.](imagens/en/central-simulador.jpg)

### Send en anmodning og samtykket

Vælg modellen i **Modelkatalog**, udfyld formularen, og klik på send. **Samtykke ved hver afsendelse:** før noget sendes, viser programmet et vindue med udbyderen og modtageradressen, modellen, filerne og teksten, der sendes, formålet, den anslåede omkostning og det, der vides om opbevaring af data. Kun **Send** giver tilladelse, og tilladelsen gælder kun for netop den afsendelse: ændres fil, model eller formål, spørger programmet igen. Der sker aldrig automatisk afsendelse, og den lokale AI skiftes aldrig lydløst ud med skyen.

![Samtykkevindue med udbyder, model, den sendte tekst og den anslåede omkostning.](imagens/en/central-consentimento.jpg)

- **Inputfiler.** Nogle modeller accepterer referencebilleder, -videoer eller -lydfiler. I modellens formular åbner **Vælg fil…** systemets filvælger, og **Fra biblioteket** viser medierne i det åbne projekt. Programmet kontrollerer filtypenavnet, typen og indholdet (en omdøbt fil afvises) og viser i samtykkevinduet kun navnet, typen og størrelsen på hver fil, aldrig mappen. Nogle udbydere gemmer den uploadede fil på din konto, indtil den slettes: programmet sletter den, når opgaven er færdig, og forsøger igen senere, hvis der ikke er forbindelse på det tidspunkt. Så længe filen ligger der, optager den plads på din konto hos udbyderen.
- **Budget.** Under **AI-indstillinger** sætter du omkostningsgrænser pr. handling, pr. dag og pr. måned. Programmet blokerer en afsendelse, der ville overskride grænsen, og som standard også en afsendelse med ukendt pris (**Bloker afsendelse, når prisen er ukendt**). **Forbrugshistorik** viser, hvad der blev estimeret, og hvad udbyderen har rapporteret.

![AI-indstillinger med skyens generelle nøgle og omkostningsgrænserne.](imagens/en/central-configuracoes.jpg)

### Opgaver, Bibliotek og Forbrugshistorik

Generering af video og billeder tager ofte flere minutter. Under **Opgaver** følger du status for hver anmodning (kører, gennemført, mislykket) og annullerer, hvis udbyderen tillader det. Når udbyderen ikke tilbyder annullering, advarer programmet om, at kun opfølgningen er stoppet, og at udbyderen stadig kan fuldføre opgaven og opkræve betaling. Hvis forbindelsen brydes midt i en afsendelse, står opgaven som usikker og **sendes ikke igen af sig selv**, så du ikke betaler to gange: kontrollér status, før du prøver igen. Udbyderne gemmer resultaterne i kort tid; hent filen, så snart opgaven er afsluttet. Fanen viser opgaverne fra de seneste 48 timer; dem, der blev afsluttet for længere tid siden, forsvinder fra opgavehistorikken (det registrerede forbrug og filerne i Biblioteket bliver). **Opdatér** forespørger udbyderne, **Ryd gennemførte** og **Ryd mislykkede** fjerner de afsluttede eller mislykkede opgaver fra historikken (med bekræftelse), og **Slet markering** (Delete) sletter de valgte opgaver.

![Skyopgaver med en færdig video og et færdigt billede, en kørende opgave og en mislykket.](imagens/en/central-tarefas.jpg)

- **Resultat.** Hver afsluttet opgave viser under omkostningen typen og navnet på den genererede fil. **Indsæt på opgavelinjen** henter filen, kontrollerer type og størrelse og lægger den i **Testseer** ved siden af listen: en monitor og en opgavelinje (den samme tidslinje som i editoren) i et midlertidigt projekt, kun for siden, som ikke rører det åbne projekt og forsvinder, når du forlader den. Brug den til at se og høre, hvad AI'en har genereret, før du beslutter dig. **Indsæt på tidslinjen** importerer filen til projektets bibliotek i kategorien **AI (sky)** (projektet husker, hvor den kom fra, men ikke prompt-teksten) og placerer den ved markøren på et ledigt og ulåst spor (eller på et nyt spor); **Fortryd** fortryder det. **Annullér** og **Slet** står side om side i samme størrelse.
- **Bibliotek.** Når en opgave er afsluttet, henter programmet selv resultatet, kun én gang, til mappen **Library** inde i den konfigurerede projektmappe (mappens navn er altid dette, uanset sprog), i en undermappe pr. udbyder, som programmet opretter, hvis de ikke findes. Filen hedder "dato klokkeslæt model type navn modtaget fra udbyderen", med datoen uden skråstreger og kolon. Biblioteket deles af alle projekter. Sektionen **Bibliotek** (lige efter Overblik) viser resultaterne med en miniature til venstre, filtre for datoer, udbyder og **Type** (hver mulighed viser, hvor mange resultater der findes), og hver række har **Slet** (sletter filen fra computeren), **Indsæt på bibliotekslinjen** (viser den i bibliotekets fremviser, som har sin egen linje, adskilt fra sektionen Opgaver, uden at røre projektet) og **Indsæt på tidslinjen** (importerer til det åbne projekt og placerer den i slutningen af sekvensen).

![Resultatbibliotek for AI'erne med miniaturer, filtre og knapperne for hvert resultat.](imagens/en/central-biblioteca.jpg)

**Forbrugshistorik** viser hver handling med dato og klokkeslæt, model, udbyder, type og fil samt beløbet med oprindelsen (estimeret eller rapporteret af udbyderen). Vælg perioden i **Fra** og **Til** (den aktuelle måned er valgt fra start) og udbyderen; **Total for perioden** og hver udbyders forbrug vises over listen.

![Forbrugshistorik med filtre, total for perioden og listen over handlinger.](imagens/en/central-historico.jpg)

### Fjern-AI i editoren

Fanen **Ekstern AI** i panelet Egenskaber (til højre) sender anmodninger til fjern-AI'erne uden at forlade redigeringen. Vælg en model blandt de aktiverede udbyderes modeller, brug som input det klip, der er valgt på tidslinjen (hele filen), eller medier fra fanen Bibliotek, skriv anmodningen, og send. Afsendelsen beder om dit samtykke og vises også i Centralen (Opgaver, Forbrugshistorik og Bibliotek). Når opgaven er færdig, hentes resultatet, lægges selv i projektets bibliotek og placeres på tidslinjen, og editoren giver besked om det; **Gennemse i monitoren** viser resultatet i monitoren, og **Indsæt på tidslinjen** fører det ind i projektet. **Fortryd** fortryder indsættelsen.

**Animer dette billede.** Øverst på fanen **Ekstern AI** forvandler kortet **Animer dette billede** et klip med et **billede** på tidslinjen til en kort video. Vælg klippet, vælg **AI-model** (kun de modeller vises, der kan animere billeder, og hvis udbyder allerede har en nøgle; hos udbydere med regioner, som Alibaba, vælger du også **Region**), skriv, hvis du vil, hvordan billedet skal bevæge sig, og justér **Varighed** og **Opløsning** inden for modellens grænser. Skærmen viser den skønnede pris (eller **Pris ikke bekræftet**, når kataloget ikke har prisen) og advarer om, hvortil billedet sendes.

- Afsendelsen sker først, når du har bekræftet i dialogen, der viser udbyderen, modellen, destinationen, den skønnede pris, varigheden og opløsningen og advarer om, at billedet sendes til skyen. Uden bekræftelse forlader intet computeren. Med skyen slået fra eller uden nøgle er knappen deaktiveret, og skærmen angiver årsagen og fører til **Udbydere**.
- Opgaven fortsætter, selv om du lukker programmet: når du åbner det igen, dukker den op under **Animationer**, hvor du kan **Tjek nu**, **Importér videoen** eller **Kassér**. Der gemmes ingen nøgle eller signeret adresse i projektet.
- Den genererede video kommer ind som et **nyt medie** i biblioteket (med oprindelsen registreret) og, hvis indstillingen er markeret, på tidslinjen lige efter det oprindelige klip. Det oprindelige billede ændres ikke. **Annuller eller stop med at vente** annullerer hos udbyderen, når den tillader det; når den ikke gør, holder det bare op med at følge opgaven, og udbyderen kan stadig gøre den færdig og fakturere.
- Kun billeder kan animeres her. For at animere et billede fra en video eksporterer du billedet som billede og importerer det.

![Fanen Ekstern AI i egenskaberne, med en valgt videomodel og anmodningen.](imagens/en/ia-remota-editor.jpg)

### Eksempel: video og billede med fjern-AI

Dette eksempel bruger to modeller fra forskellige udbydere. Før du begynder, slå skyen til og gem API-nøglen for hver udbyder, som beskrevet i **Udbydere, katalog, sammenligner og simulator**.

1. **Video på 4 sekunder med to personer, der går på stranden (Seedance 2.0 Mini).** Vælg **Seedance 2.0 Mini** i **Modelkatalog** og en udbyder med nøgle (for eksempel den billigste i **Sammenligner**). Skriv anmodningen (for eksempel "to personer, der går sammen på en strand ved solnedgang, bløde bølger, vidt udsnit"), vælg opløsningen 720p, varigheden 4 sekunder og, hvis du vil, slå den genererede lyd fra. Kontrollér omkostningsestimatet (cirka 0,33 USD for 4 sekunder i 720p), og klik for at sende.
2. **Billede af en teenager i skoven (Nano Banana 2).** Vælg **Nano Banana 2**, skriv anmodningen (for eksempel "realistisk portræt af en teenager i en grøn skov, blødt lys mellem træerne"), og send.
3. Kontrollér udbyderen, teksten og omkostningen i samtykkevinduet, og klik på **Send**. Følg med under **Opgaver**: videoen tager som regel et par minutter, og billedet nogle sekunder.
4. Når opgaverne er færdige, hentes resultatet til **Bibliotek**. Brug **Indsæt på opgavelinjen** til at se og høre, før du beslutter dig, og **Indsæt på tidslinjen** til at føre det ind i projektet.

![Billede fra eksempelvideoen genereret med Seedance 2.0 Mini: to personer, der går på stranden.](imagens/en/ia-exemplo-video.jpg)

![Eksempelbillede genereret med Nano Banana 2: en teenager i skoven.](imagens/en/ia-exemplo-imagem.jpg)

## Eksportér videoen

Eksport er at generere videoens endelige fil. Klik på **Eksportér** i øverste højre hjørne af vinduet, eller brug **Fil › Eksportér…** (genvej Ctrl+E).

### Eksportskabeloner

I listen til venstre i eksportvinduet vælger du en skabelon. Hver skabelon har allerede den rette konfiguration til en platform:

![Vinduet Eksportér video med eksportskabelonerne og parametrene.](imagens/en/exportacao.jpg)

- YouTube
- YouTube Shorts
- Instagram Feed
- Instagram Reels
- TikTok
- WhatsApp Status
- WhatsApp-deling
- Facebook Feed
- Facebook Reels
- Præsentationer
- Stationære computere og bærbare
- Tilpasset eksport

Juster parametrene, og klik om ønsket på **Gem som ny…** for at gemme din konfiguration. Dine egne skabeloner vises med mærket "Min skabelon" og kan redigeres, duplikeres eller slettes. Standardskabelonerne kan ikke slettes, men du kan bruge **Gendan standard** for at vende tilbage til en skabelons oprindelige konfiguration, eller **Gendan alle**.

### Parametre

- **Filformat**: MP4, MOV (QuickTime), MKV, WebM, AVI, MPEG-2 (.mpg) og animeret GIF. Ikke alle formater understøtter alle codecs. Hvis kombinationen ikke er mulig, advarer vinduet.
- **Encoder**: **Automatisk (grafikkort når tilgængeligt)**, **Grafikkort** eller **Software (mest kompatibel)**. Softwaretilstanden er den sikreste for filer, der skal kunne åbnes på alle enheder.
- **Videokodek**: H.264 (AVC), H.265 (HEVC), AV1, VP9, Apple ProRes, FFV1, QuickTime Animation, Motion JPEG, MPEG-2 eller GIF. I de fleste tilfælde vælger du H.264.
- **Profil**: Standard, High, Main eller Baseline for codec'en. Behold Standard, hvis du ikke er sikker.
- **Bitratestyring**: **Variabel bitrate (VBR)**, **Konstant bitrate (CBR)** eller **Konstant kvalitet**. Ved konstant kvalitet bruger du værdier mellem 18 og 23, hvor lavere tal betyder bedre kvalitet.
- **Videobitrate (kbps)**: jo højere, desto bedre kvalitet og større fil. Til internettet bruger du den værdi, som skabelonen foreslår.
- **Opløsning**: markér **Brug projektets opløsning** eller angiv bredde og højde i pixels.
- **Billedfrekvens**: **Fra projektet**, eller en af standardhastighederne (23,976, 24, 25, 29,97, 30, 50, 59,94 og 60 FPS).
- **Lydkodek**, **Samplingfrekvens** (44,1 kHz, 48 kHz eller 96 kHz), **Kanaler** (Mono, Stereo eller 5.1) og **Lydbitrate (kbps)**.
- **Eksportér gennemsigtighed (alfakanal)**: bevarer en gennemsigtig baggrund. Brug den med ProRes 4444, QuickTime Animation, FFV1, VP9 eller GIF.

### Interval og opdeling af fil

- **Interval**: vælg **Hele sekvensen** for at eksportere hele projektet, eller **Brugerdefineret interval** for kun at eksportere et udsnit. Angiv **Start** og **Slut**, eller brug **Start ved afspilningshovedet**.
- **Del i filer**: deler eksporten i dele på op til et bestemt antal sekunder, eller med en størrelsesgrænse i MB. Nyttigt til platforme med størrelsesgrænse.

### Undertekster ved eksport

Under **Undertekster** vælger du **Ingen**, **SubRip (.srt)** eller **WebVTT (.vtt)** for at gemme en undertekstfil ved siden af videoen. Markér **Tegn undertekster ind i videoen (indbrændte undertekster)** for at få underteksterne indarbejdet i billedet.

### Destination og start

1. Vælg **Destinationsmappe** og **Filnavn**.
2. Markér **Render i baggrunden**, hvis du vil fortsætte med at redigere, mens videoen genereres.
3. Klik på **Eksportér** for at starte.

### Renderingskø

Hver eksport lægges i renderingskøen. Åbn køen med knappen **Renderingskø** eller under **Fil › Renderingskø…**. For hvert element viser køen status, fremskridt, hastighed og resterende tid:

- **I køen**: venter på sin tur.
- **Renderer**: i gang.
- **Fuldført**: klar. Brug **Åbn eksporteret fil** eller **Vis i mappe**.
- **Afbrudt**: kan genoptages med **Genoptag**. Når du genoptager, udnytter programmet de blokke, der allerede er genereret.
- **Mislykkedes**: meddelelsen forklarer årsagen.
- **Annulleret**: afbrudt af brugeren.

Brug **Annullér eksport** for at stoppe et element, **Fjern fra køen** for at fjerne det fra listen og **Ryd gennemførte** for at tømme de elementer, som er klar.

## Gem, automatisk gem og gendannelse

![Fanen Generelt i indstillingerne, med automatisk gem.](imagens/en/salvar.jpg)

### Gem projektet

- **Fil › Gem** (Ctrl+S): gemmer ændringerne i projektfilen.
- **Fil › Gem som…** (Ctrl+Shift+S): gemmer en kopi af projektet med et andet navn eller i en anden mappe. Projektet får derefter filens navn, som vises i vinduets titel.
- **Fil › Opret sikkerhedskopi**: opretter en sikkerhedskopi af projektet i dets aktuelle tilstand. Programmet gemmer op til 10 kopier af hvert projekt i programmets mappe til sikkerhedskopier.

Projektfilen har filtypen .med. Programmet ændrer ikke de oprindelige mediefiler.

### Automatisk gem

Som standard gemmer programmet en gendannelseskopi hvert 5. minut. Du kan slå denne funktion fra eller ændre intervallet under **Værktøjer › Indstillinger…** på fanen **Generelt**.

Gendannelseskopien erstatter ikke projektfilen. Den tilbydes kun, når programmet åbnes igen efter en uventet lukning, f.eks. strømsvigt eller nedbrud.

### Gendan et projekt

Hvis programmet blev lukket uden at gemme, vises spørgsmålet "Gendan projekt", når du åbner det igen:

- **Ja**: åbner projektet med de seneste ændringer.
- **Nej**: åbner et tomt projekt; kopien bliver liggende og tilbydes igen næste gang.

> Det anbefales at gemme manuelt ofte med Ctrl+S, også når automatisk gem er slået til.

## Indstillinger og ydeevne

![Vinduet Indstillinger, på fanen Cache.](imagens/en/configuracoes.jpg)

Åbn indstillingerne under **Værktøjer › Indstillinger…** (genvej Ctrl+,). Indstillingerne er opdelt i fire faner. Intet gemmes, før du klikker på **Gem**.

### Fanen Generelt

- **Bruger › Fulde navn**: dit navn.
- **Systemsprog › Sprog**: Tysk, Spansk, Fransk, Engelsk, Portugisisk (Brasilien) eller Portugisisk (Portugal). Ved første start bruger programmet Windows-sproget, hvis det er et af disse, ellers engelsk. Når du gemmer, genstarter programmet i det nye sprog: først spørges der om ikke-gemte ændringer, og derefter genåbnes projektet, hvis det er gemt. Manualen åbnes også i det valgte sprog. Hvis du vil tilføje et andet sprog, skal du klikke på **Installer et nyt sprog**: programmet viser de sprog, der er udgivet på webstedet, downloader og kontrollerer den valgte pakke og begynder straks at bruge den, med manualen på samme sprog.
- **Tema**: **Mørk**, **Lys** eller **Som Windows**. Du kan også skifte med knappen **Tema** i den øverste værktøjslinje.
- **Søg efter opdateringer › Kontrollér månedligt**: **Ja** (standard) eller **Nej**. Datoen for den seneste kontrol vises ved siden af. Med **Ja** kontrollerer programmet selv, når det åbnes, om der findes en ny version, hvis der er gået mere end 30 dage siden sidste kontrol. Forespørgslen sender kun sprog for brugerfladen og operativsystemet; uden internetforbindelse vises intet.
- **Åbn det sidste projekt ved start**.
- **Standardmapper**: mappen til projekterne og mappen til eksporterne.
- **Automatisk gem**: slå gendannelseskopien til eller fra, og angiv intervallet.

Navn, sprog, tema og præference for opdateringer gemmes i Windows-registreringsdatabasen under `HKEY_CURRENT_USER\Software\Meu Editor de Vídeo`.

### Fanen Ydeevne

![Fanen Ydeevne, med den fundne hardware.](imagens/en/desempenho.jpg)

- **Fundet hardware**: viser processoren, hukommelsen, grafikkortene, diskene og om grafikkortet kan afkode og kode video. Programmet angiver også computerens begrænsninger og en anbefaling til brug.
- **Forhåndsvisning**: **Standardkvalitet for forhåndsvisning** kan være **Automatisk**, **Fuld**, **1/2 opløsning** eller **1/4 opløsning**. Ved valget Automatisk vælger programmet efter computer og projekt, og reducerer opløsningen under afspilning, hvis computeren ikke kan følge med. **Hukommelse til forhåndsvisningens billeder** angiver, hvor meget plads der bruges til at gemme færdige billeder.
- **Proxyer**: **Brug proxyer i forhåndsvisningen når de findes** og **Generer proxyer automatisk for videoer over 1080p**.
- **Acceleration**: **Brug grafikkortet til at afkode og kode video** og **Render eksportkøen i baggrunden**.
- **Kunstig intelligens**: **AI-enhed** kan være **GPU (DirectML), med tilbagefald til CPU** eller **Kun CPU**. Med GPU-valget indlæses modellen automatisk på processoren, hvis grafikkortet eller driveren fejler. Knappen **Administrer modeller…** åbner vinduet med AI-modeller.

### Fanen Cache

Cachen gemmer miniaturer, bølgeformer, proxyer og AI-masker, så de ikke skal genberegnes. På denne fane ser du, hvor meget plads hvert område bruger, angiver **Cachegrænse** i GB (standard 4 GB), og kan bruge **Anvend grænsen nu** eller **Ryd cache**.

Når grænsen overskrides, slettes de elementer, der sidst blev brugt for længst siden. Projekter og oprindelige medier slettes aldrig ved oprydning i cachen.

### Fanen Genveje

Denne fane viser alle programmets handlinger, grupperet efter kategori. Sådan ændrer du en genvej:

1. Klik i genvejsfeltet.
2. Tryk på den nye tastekombination.
3. Klik på **Gem**.

Hvis kombinationen allerede bruges af en anden handling, advarer programmet, og du kan ikke gemme. Brug **Standard** ved en handling for at vende tilbage til den oprindelige genvej, eller **Gendan alle standarder** for at fortryde alle ændringer. Menuerne viser altid den genvej, der er i brug.

## Tastaturgenveje

Dette er standardgenvejene. Du kan ændre dem under **Værktøjer › Indstillinger… › Genveje**, undtagen genvejene til skærmoptagelse, som er faste.

| Handling | Genvej |
|---|---|
| Nyt projekt | Ctrl+N |
| Åbn projekt | Ctrl+O |
| Gem | Ctrl+S |
| Gem som | Ctrl+Shift+S |
| Importer medie | Ctrl+I |
| Eksportér | Ctrl+E |
| Fortryd | Ctrl+Z |
| Gentag | Ctrl+Y eller Ctrl+Shift+Z |
| Indstillinger | Ctrl+, |
| Brugermanual | F1 |
| Virtuel assistent | Shift+F1 |
| Afspil / pause | Mellemrum |
| Fuld skærm | F11 (Esc eller F11 for at afslutte) |
| Forrige billede | ← |
| Næste billede | → |
| Spol 1 sekund tilbage | Shift+← |
| Frem 1 sekund | Shift+→ |
| Gå til start | Home |
| Gå til slut | End |
| Forrige snit | ↑ |
| Næste klipning | ↓ |
| Del klip ved playhead | S eller Ctrl+K |
| Slet | Delete eller Backspace |
| Slet og luk mellemrummet | Shift+Delete |
| Kopiér | Ctrl+C |
| Beskær | Ctrl+X |
| Indsæt | Ctrl+V |
| Dupliker | Ctrl+D |
| Vælg alle | Ctrl+A |
| Gruppér | Ctrl+G |
| Fjern gruppering | Ctrl+Shift+G |
| Tilføj markør | M |
| Zoom ved skærmoptagelse (slå til og fra) | Ctrl+Alt (ét tryk) |
| Slå magnet til/fra | N |
| Zoom ind på tidslinjen | Ctrl++ (plustasten) |
| Zoom ud på tidslinjen | Ctrl+- (minustasten) |
| Tilpas til vindue | Shift+Z |
| Multikamera: kamera 1 til 4 | Alt+1 til Alt+4 |
| Stop skærmoptagelse | F10 |
| Luk optagevinduet (uden optagelse i gang) | Esc |

## Privatliv

Meu Editor de Vídeo er lavet til at køre på din computer:

- Dine videoer, fotos, lyd, tekster og projekter behandles kun på din computer.
- AI-funktionerne kører også på din computer. Intet indhold sendes til internettet, medmindre du slår AI i skyen til (se nedenfor).
- Programmet indsamler ikke brugsdata og sender ingen telemetri.
- Programmet opdaterer sig ikke selv: det kontrollerer kun, om der findes en ny version, og du beslutter, om den skal installeres.

Der findes fire undtagelser. Under **Hjælp › Søg efter opdateringer** (og hver 30. dag, hvis indstillingen er slået til), kontrollerer programmet på sit websted og sender kun sproget i grænsefladen og operativsystemet. Når du klikker på **Installer** i værktøjet **Hent AI-modeller**, henter programmet filerne til AI-modellerne fra de officielle websteder hos deres udviklere, som er adresserne huggingface.co og github.com. Kun de valgte modeller hentes, og ingen data fra dit projekt sendes. Efter installationen virker modellerne uden internet. Du kan også installere modelpakker, der allerede er hentet, med **Installer pakke…**, uden at bruge internettet. Når du åbner **Installer et nyt sprog** under **Indstillinger**, læser programmet listen over sprog på sitet og henter pakken for det sprog, du vælger; ingen data fra dig eller dit projekt sendes.

Den fjerde undtagelse er **AI i skyen** i **AI-central**, som er valgfri og slået fra. Først når du har slået den til, indsat en API-nøgle hos en udbyder og bekræftet samtykkevinduet, sender programmet til den valgte udbyder præcis det, vinduet viste (filer, billeder eller tekst), direkte til udbyderens adresse over en sikker forbindelse. Programmet bruger ingen mellemserver og gemmer ikke nøglen uden for systemets nøglesamling. Hvad udbyderen gør med data (opbevaring, brug) følger dennes vilkår og privatlivspolitik, og det er udbyderen, der opkræver betalingen. Du kan slå AI i skyen fra når som helst.

Hvis du vil se licenserne og de tredjepartskomponenter, der bruges, skal du åbne **Hjælp › Om Meu Editor de Vídeo**. Den fulde tekst af licenserne findes under **Hjælp › Tredjepartslicenser**.

## Fejlfinding

### AI-funktionen vises som "Ikke tilgængelig"

Modellen til funktionen er endnu ikke installeret. Gå til **Værktøjer › AI-modeller…**, klik på **Hent modeller…**, vælg modellerne, og klik på **Installer**. Værktøjet installerer først afhængighederne, hvis der er nogen. Til funktionen Fjern baggrund er ingen installation nødvendig.

### AI i skyen sender ikke, eller opgaven mislykkedes

Kontrollér i **Central for fjern- og cloud-AI**, om skyen og udbyderen er slået til, om API-nøglen er gemt (**Udbydere**, **Gem nøgle**), og om omkostningsgrænsen ikke er nået (**AI-indstillinger**). Under **Opgaver** viser den mislykkede opgave årsagen oplyst af udbyderen og et tip til de mest almindelige tilfælde, som afventende betaling eller afvist nøgle. Uden internet opkræves intet, og editoren fortsætter med at virke. Hvis forbindelsen blev afbrudt midt i en afsendelse, står opgaven som usikker og sendes ikke igen af sig selv: kontrollér status, før du prøver igen.

### Installationen af en model blev afbrudt

Åbn **Hent modeller…** igen, og klik på **Installer**. Hentningen fortsætter, hvor den stoppede. Hvis den hentede fil er ufuldstændig eller ændret, kasseres den og hentes igen.

### Forhåndsvisningen hakker eller er langsom

- Øverst på monitoren vælger du **1/2** eller **1/4** under **Forhåndsvisningens opløsning**.
- Aktivér brug af proxyer ved at oprette proxyer til de store videoer med **Generer redigeringsproxy (540p)**.
- Luk andre krævende programmer, mens du redigerer.
- Under **Indstillinger › Ydeevne** kontrollerer du, at hardwareacceleration via grafikkortet er slået til.

Eksporten bruger altid den oprindelige opløsning, så en video kan hakke i forhåndsvisningen og alligevel blive eksporteret korrekt.

### Et medie vises som manglende

Filen er blevet flyttet, omdøbt eller slettet. Brug **Projekt › Find manglende medier…** til at angive den nye sti. For at undgå det skal du bruge **Pak medier ind i projektet**, før du flytter projektet.

### "Filformatet understøttes ikke"

Programmet kan ikke læse dette format. Konvertér filen til et almindeligt format, som MP4 (video) eller MP3 og WAV (lyd), med et andet konverteringsprogram, og importér den igen.

### Eksporten fejlede

- Læs meddelelsen i renderingskøen. Den viser årsagen.
- Hvis meddelelsen om, at codec'en er inkompatibel med formatet, vises, så vælg en anden codec eller et andet format.
- Hvis fejlen har med grafikkortet at gøre, vælger du encoderen **Software (mest kompatibel)** og eksporterer igen.
- Hvis filen ikke kan åbnes på andre enheder, så brug skabelonen **Stationære computere og bærbare** eller formatet MP4 med H.264.

### Jeg har mistet ændringer efter et nedbrud

Når du åbner programmet, skal du svare **Ja** på spørgsmålet "Gendan projekt". Hvis det ikke vises, skal du lede efter projektets sikkerhedskopi, som ligger i appens sikkerhedskopimappe i `%LOCALAPPDATA%\MeuEditorDeVideo\backups`.

### Programmet åbner ikke eller viser fejl

Logfilerne (logs) ligger i mappen `%LOCALAPPDATA%\MeuEditorDeVideo\logs`. For at åbne den skal du bruge **Hjælp › Åbn logmappen** (eller trykke på Windows + R, indsætte denne sti og trykke på Enter). Når du beder om hjælp, skal du sende den nyeste logfil sammen med teksten fra **Hjælp › Systemoplysninger…**. Logfilerne indeholder ikke indholdet af dine videoer. På Linux er mappen `~/.local/share/MeuEditorDeVideo/logs`.

### På Linux virker skærmoptagelse ikke

På Linux med Wayland (standard i Ubuntu og i Debian med GNOME) tillader systemet ikke andre programmer at optage skærmen: skærmoptagelse er utilgængelig (med en advarsel), og F10 virker kun, når programmet er i forgrunden. Kamera og mikrofon virker fortsat. For at optage skærmen skal du logge ud og på login-skærmen vælge sessionen **Xorg** (for eksempel "Ubuntu på Xorg").

### Spørgsmål om den installerede version

Åbn **Hjælp › Om Meu Editor de Vídeo** for at se programmets version, licensen, oplysningerne om privatliv og listen over komponenter og AI-modeller, der bruges. I samme vindue åbner **Besøg vores websted** sitet for Meu Editor de Vídeo på dit sprog, og **GitHub** åbner kildekoden. Hvis du vil kontakte supporten, skal du bruge **Hjælp › Teknisk support**.

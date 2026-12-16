# Manual ng user — Meu Editor de Vídeo

Ipinapaliwanag ng manwal na ito kung paano i-install, gamitin, at i-configure ang Meu Editor de Vídeo. Isinulat ito para sa mga taong hindi pa nakapag-edit ng video. Ang mga pangalan ng menu at button ay kapareho ng nakikita sa screen.

Ang mga tekstong nasa **bold** ay mga pangalan ng menu, button, at option. Ang simbolong › ay naghihiwalay sa mga antas ng menu: **File › I-export…** ay nangangahulugang buksan ang menu na File at piliin ang I-export.

## Mga bagong feature sa bersyon 1.6.0, 1.5.0 at 1.4.1

**Bersyon 1.6.0 (16 Disyembre 2026): lokal na AI para sa kulay, boses, pagpapalaki at mga mask.** Tumatakbo ang lokal na AI sa iyong computer at walang ipinapadala sa internet; ang opsyonal na Sentro ng AI lang ang gumagamit ng mga panlabas na provider.

- **AI para sa kulay:** **Awtomatikong itama ang kulay**, mga paleta ng kulay na isang click lang at **Itugma ang kulay** sa tab na **Lokal na AI › Kulay**; tumatanggap na rin ngayon ang pagpapahusay ng imahe ng mga modelong Real-ESRGAN at APISR.
- **Palakihin ang video (4×):** pinalalaki ang bahagi ng clip gamit ang modelong napili para sa iyong computer (graphics card o processor), na may tinatayang oras.
- **Boses:** **Pahusayin ang boses** at **Pagandahin ang boses** nang real time, mga handang senaryo na kinalibrate ayon sa audio ng clip, pagbabawas ng ingay gamit ang AI at paghihiwalay ng boses at musika. Nananatili sa timeline ang orihinal na audio, sa isang track na naka-mute.
- **Matatalinong mask:** ang **Matalinong brush** ay gumuguhit ng mask ng bagay sa ilang click lang; ang **Sundan ang bagay** ay ginagawang sumunod ang mask sa bagay sa video (at kusang humihinto sa pagputol ng eksena); ang **Gamitin ang bagay** ay naglalapat ng kulay, blur o itim-at-puti sa bagay lang o sa background lang.
- **Alisin ang bagay, kulay ng bagay at sariling layer:** gamit ang isang mask, pinupunan ng **Alisin ang bagay** (MI-GAN) ang puwang ng background, itinatama ng **Itama ang kulay ng bagay** ang kulay nito lang, at inililipat ito ng **Bagay sa sariling layer** sa track sa itaas. Nagkaroon ang pagsunod ng **Ituloy sa susunod na shot** at mas eksaktong pagtantiya ng oras.
- **Mas maraming visual effect:** labing-isang bagong effect sa walong pamilya (Kulay at larawan, Cinematic, Ilaw, Distortion at glitch, Mga particle at atmospera, Galaw at camera, Komposisyon at Visual na pagbabago), na may 59 handang preset sa mga gallery ng library: **Duotone**, **Ihiwalay ang kulay**, **Tilt-shift**, **Malambot na focus**, **Sinehan**, **Ilaw**, **Digital na signal**, **Atmospera**, **Camera**, **Komposisyon** at **Artistikong estilo**. Ang mga effect na may random na resulta ay may **Seed**, para pareho ang resulta sa monitor at sa export.
- **Mga aksesorya sa mukha:** sa **Video › Retouch**, ang bagong effect na **Mga aksesorya sa mukha** ay naglalagay sa mukha ng salamin, sumbrero, korona, tainga, bigote, balbas, ilong ng payaso at maskara (15 modelong 2D, iginuhit para sa programa). Sinusundan ng aksesorya ang mukha sa video, frame por frame.
- **Zoom sa pag-record ng screen:** habang nagre-record, ang isang pindot sa **Ctrl+Alt** ay nagpapalaki ng screen ng 25 %, dinodoble ang laki ng cursor at ginagawang sumunod ang imahe sa mouse; ibabalik ito sa normal ng isa pang pindot. Ipinapakita ng window ng pag-record ang mga shortcut key bago magsimula (sa Windows).
- **Tatlong bagong provider ng remote AI:** **Alibaba** (Wan 3.0, Wan 2.7 at Wan 2.6, may tagapamahala ng mga rehiyon), **BytePlus** (Seedance 2.5, 2.0 at 1.0) at **Vidu** (Vidu Q3 Pro, Q3 Turbo at Q3 Pro Fast). Tingnan ang **Sentro ng Remote at Cloud AI**.
- **Mas mabilis at mas ligtas na Alisin ang bagay:** pinupunan ng modelong MI-GAN (humigit-kumulang 27 MB) ang background sa graphics card, sa humigit-kumulang 0,04 s bawat frame, at nagbababala ang programa kapag natapos ang pagsunod ng mask bago matapos ang clip. Bumubukas na rin ang **Virtual assistant** sa loob ng Sentro ng AI.
- Sumasagot na rin ngayon ang **Virtual assistant** tungkol sa mga AI: mga provider, modelo, presyo at paghahambing ng Sentro ng AI at ang mga lokal na AI.
- Isang asul na guhit ang naghihiwalay sa mga seksyon ng mga tab ng Properties, at ang mga gawaing matagal ay nagpapakita ng abiso ng progreso sa itaas ng panel.
- **Larawan at audio sa BytePlus at Vidu:** bukod sa video, nakakagawa na rin ng larawan at audio ang dalawang provider sa Sentro ng AI.
- **Mas maayos na Sentro ng AI:** itago sa mga listahan ang mga modelong hindi mo ginagamit, patuloy na subaybayan ang gawain kapag tinanggihan ng provider ang pagkansela, at makita nang buo ang mga yunit ng singil sa simulator at sa paghahambing.
- **Naaalala ng editor kung nasaan ka:** nananatili ang panel na Properties, ang layout, ang zoom at ang mga teksto ng mga form ng AI kapag bumalik ka mula sa Sentro ng AI.

**Bersyon 1.5.0 (7 Disyembre 2026): mga remote at cloud AI.** Ang pinakamalaking bagong feature ay ang **Sentro ng Remote at Cloud AI**, na nag-uugnay sa editor sa mga external na provider ng artificial intelligence (OpenAI, Anthropic, fal.ai, Runware, ElevenLabs, WaveSpeedAI, Magnific, HeyGen at Kie.ai) para gumawa ng larawan, video at boses at magsulat ng teksto, gamit ang sarili mong API key. Naka-off ito bilang default, at walang lumalabas sa iyong computer nang walang pahintulot mo sa bawat pagpapadala. Tingnan ang mga detalye sa **Sentro ng Remote at Cloud AI**, sa seksyong **Artificial intelligence**.

![Katalogo ng mga modelo, may mga filter, listahan ng mga modelo at form ng napiling modelo.](imagens/en/central-catalogo.jpg)

- **Pangkalahatang-ideya, Mga provider at Katalogo ng modelo:** i-register ang key ng bawat provider, tingnan ang balanse at i-filter ang mga modelo ayon sa provider, uri ng nilalaman at kung ano ang ginagawa ng modelo.
- **Pampaghambing ng presyo at Simulator ng gastos:** tantiyahin ang gastos bago magpadala ng kahit ano.
- **Pahintulot sa bawat pagpapadala, mga limitasyon sa gastos at Kasaysayan ng pagkonsumo:** makikita mo kung ano ang ipapadala, makokontrol mo kung magkano ang gagastusin at masusubaybayan mo ang pagkonsumo ayon sa panahon at sa provider.
- **Mga gawain at Viewer ng pagsubok:** subaybayan ang paggawa, kanselahin kapag pinapayagan ng provider, at tingnan at pakinggan ang resulta bago magpasya kung ano ang gagawin dito.
- **Aklatan ng mga resulta:** ang bawat natapos na resulta ay dina-download nang isang beses sa folder na Library, may thumbnail, mga filter at mga button para ipasok sa proyekto.
- **Remote AI sa editor:** ang tab na **Remote na AI** ng panel na Properties (sa kanan) ay nagpapadala ng mga kahilingan sa mga remote AI gamit ang napiling clip at ang iyong mga media, at awtomatikong inilalagay ang resulta sa library ng proyekto at sa timeline.
- **Mga Lokal na Modelo ng AI:** ang menu na **Mga tool › Mga Lokal na Modelo ng AI** ang namamahala sa mga modelong tumatakbo sa iyong computer, na patuloy na gumagana nang walang internet.

**Bersyon 1.4.1 (4 Disyembre 2026).**

- Kusang sumusubok ulit ang pag-download ng mga modelo ng AI pagkatapos ng pagkabigo ng network, at ipinapaliwanag kung ano ang gagawin kapag wala na ang file sa online.
- Ang window ng speech (mga subtitle at boses) ay may wika na ng interface at kasama na ang French at German.
- Ang mga gallery ng **Mga filter**, **Mga effect** at **Kulay** ay nagpapakita ng mga thumbnail na gawa sa mga frame ng totoong video, at ipinapakita ng tab na **Lokal na AI** ang resulta ng **Alisin ang background**.
- Anim pang wika ang maaaring i-install mula sa site (Italian, Indonesian, Turkish, Tagalog, Dutch at Danish), na may manwal sa parehong wika.
- Tumatakbo ang programa sa Windows 11 at sa Linux (Debian 12 o mas bago, Ubuntu 22.04 o mas bago), na may mga package para sa Debian at Ubuntu, Fedora at Arch Linux.
- Naayos ang error sa pagsasara ng editor, at nirebisa ang mga teksto at pagsasalin sa anim na wika.

## Mga unang hakbang

Tumatakbo ang Meu Editor de Vídeo sa Windows 11 64-bit at sa Linux 64-bit (Debian 12 o mas bago, Ubuntu 22.04 o mas bago). Sa Windows, gamitin ang isa sa dalawang installation file:

- **MeuEditorDeVideo-…-Setup.exe**: kumpletong installer. Inirerekomenda para sa karamihan ng tao.
- **MeuEditorDeVideo-…-x64.msi**: package ng Windows Installer, para sa mas gustong mag-install gamit ang standard ng Windows.

Patakbuhin ang file, sundin ang mga screen, at sa dulo, buksan ang programa mula sa Start menu. Hindi na kailangang mag-install ng anumang hiwalay na bahagi.

> Kung magpakita ang Windows ng babala na "Pinrotektahan ng Windows ang iyong computer", i-click ang "Karagdagang impormasyon" at pagkatapos ang "Patakbuhin pa rin". Lumalabas ang babalang ito sa mga program na walang digital signature certificate.

Sa **Linux**, i-install ang package na **meu-editor-de-video_…_amd64.deb** gamit ang command na `sudo apt install ./meu-editor-de-video_…_amd64.deb`; ii-install din ng apt ang mga kailangang library. Pagkatapos, buksan ang programa mula sa application menu o gamit ang command na `meu-editor-de-video`. Para sa narasyon ng mga teksto, i-install din ang package na `espeak-ng`.

### Mga kinakailangan ng computer

Ito ang mga kinakailangang nakasaad sa specification ng produkto:

- **Minimum:** Windows 11 64-bit, processor Intel Core i5 o AMD Ryzen 5, 16 GB ng RAM, graphics card na compatible sa Direct3D, at SSD na hindi bababa sa 512 GB.
- **Inirerekomenda:** Windows 11 64-bit, processor Intel Core i7 o AMD Ryzen 7, 32 GB o higit pang RAM, graphics card na NVIDIA RTX o AMD Radeon na may 8 GB o higit pang video memory, at NVMe SSD na 1 TB o higit pa.

Hindi kailangan ng dedicated na graphics card para gumana ang programa, pero mas mabilis nitong gagawin ang preview, export, at mga feature ng artificial intelligence.

Sa Linux, pareho ang memorya at storage na kailangan, at tumatakbo sa processor ang mga feature ng AI.

### Pagbukas ng programa

![Window na Maligayang pagdating sa Meu Editor de Vídeos, ipinapakita sa unang pagbukas.](imagens/en/boas-vindas.jpg)

Sa unang pagbukas (o kung may nawawala o walang laman na kagustuhan sa programa), lilitaw ang window na **Maligayang pagdating sa Meu Editor de Vídeos**. Punan ang **Buong Pangalan**, **Wika ng sistema**, **Theme** (Maliwanag, Dark, o Sundan ang operating system), at **Suriin buwan-buwan ang mga bagong update** (Oo o Hindi), at i-click ang **I-save ang mga kagustuhan**. Lahat ng field ay kinakailangan, at hindi magsasara ang window hanggang ma-save. Kung pipili ka ng ibang wika, mag-re-restart ang programa sa wikang iyon. Pagkatapos, maaaring baguhin ang mga kagustuhan sa **Mga tool › Mga setting… › General**.

Nagbubukas ang programa nang diretso sa screen ng pag-edit, na may bagong walang-lamang na proyekto na pinangalanang "Walang title". Kung may kopya ng proyektong hindi naisara nang maayos, tatanungin ka ng programa kung gusto mo itong i-recover (tingnan ang seksyong I-save, awtomatikong pag-save at pag-recover).

Ang huling limang proyektong binuksan ay lumalabas sa menu na **File**, sa pagitan ng mga separator. I-click ang isa sa mga ito para buksan. Kung nailipat o nabura na ang file, magbababala ang programa at aalisin ito sa listahan.

### Gumawa ng proyekto

![Window na Bagong proyekto, may template, pangalan, folder, at mga setting ng video.](imagens/en/criar.jpg)

1. Piliin ang **File › Bagong proyekto…**.
2. Mag-type ng pangalan sa "Pangalan ng proyekto".
3. Piliin ang folder kung saan ise-save ang proyekto sa "Project folder" (gamitin ang **Mag-browse…** kung gusto).
4. Pumili ng "Project template". Kasama na sa mga template ang resolution, aspect ratio, at frame rate na nakasaad. May mga template para sa pahalang na video (Full HD, 4K, at cinema), patayo at square, at mga template para sa mga platform tulad ng YouTube, Instagram, TikTok, WhatsApp, at Facebook.
5. Kung gusto mo, manu-manong ayusin ang resolution, aspect ratio, frame rate (FPS), at color profile.
6. Sa "Storage ng media", pumili ng isang opsyon:
   - **I-link ang media (mananatili ang mga file kung nasaan sila)**: ang proyekto ay nag-iimbak lamang ng path ng mga file. Ito ang pinakamagaan, pero kailangang manatili ang mga file sa parehong lugar.
   - **I-pack ang media sa proyekto (hiwalay na .med)**: kinokopya ang mga media papasok sa proyekto. Gamitin ito kung gusto mong dalhin ang proyekto sa ibang computer.
7. I-click ang **Gumawa ng proyekto**.

### Magbukas ng umiiral na proyekto

![Menu na File, may Buksan… at listahan ng mga kamakailang proyekto.](imagens/en/abrir-existente.jpg)

May tatlong paraan:

- Piliin ang **File › Buksan…** at piliin ang .med file.
- I-click ang isa sa mga kamakailang proyekto sa menu na **File**.
- I-double-click ang .med file sa File Explorer. Awtomatikong bubuksan ng programa ang proyekto.

## Ang screen ng pag-edit

Pagkatapos gumawa o magbukas ng proyekto, lilitaw ang screen ng pag-edit. Hinahati ito sa mga bahagi:

![Window ng pag-edit: library, monitor, panel na Properties, at timeline.](imagens/en/edicao.jpg)

- **Itaas na bar** (sa tuktok ng window): sa kaliwa, ang mga menu na **File**, **I-edit**, **Tingnan**, **Proyekto**, **Mga tool** at **Tulong**, at ang mga button na **I-save**, **I-undo**, at **Redo**; sa gitna, ang pangalan ng proyekto; sa kanan, ang **Theme**, **Render queue**, **I-export**, at ang mga button na i-minimize, i-maximize, at isara ang window. I-drag ang bar para igalaw ang window, at i-double-click ito para i-maximize o ibalik ang dati.
- **Media Library** (sa kaliwa): sa itaas ang mga tab na Media Library, Mga video, Mga imahe, Mga audio, Graphic Elements, Texts, Transitions, Mga effect at Kulay. Ilagay ang mouse sa tab para makita ang buong pangalan. Lumalabas ang mga na-import na media sa grid, may thumbnail at tagal.
- **Preview** (sa gitna, sa itaas): ipinapakita ang resulta ng video. Sa itaas ang resolution ng preview, ang button na Proxy, at ang button na **I-maximize ang monitor**, na pinupuno ng preview ang library at timeline (nananatiling nakikita ang panel na Properties; i-click ulit para ibalik); sa ibaba, ang position bar (i-drag para pumunta sa anumang punto), ang mga button na i-play, i-pause, at sumulong frame por frame, ang Volume, ang frame capture (sine-save ang kasalukuyang frame bilang PNG o JPEG, sa resolution ng proyekto; available din sa **File › I-export ang kasalukuyang frame…**), at ang full screen.
- **Properties** (sa kanan): ipinapakita ang impormasyon at mga setting ng napiling item. Hinati ito sa mga tab: **Proyekto** (resolution, frame rate, tagal, bilang ng media at clip, file), **Media**, **Video**, **Text**, **Komposisyon**, **Lokal na AI**, **Remote na AI**, **Audio**, **Mga effect**, **Kulay** at **Kasaysayan**. Sa kanang ibabang sulok, ang mga shortcut na **User manual** at **Virtual assistant** ay nagbubukas ng tulong sa isang click.
- **Timeline** (sa ibaba): dito mo binubuo ang video. Ang bawat pahalang na linya ay isang track. May toolbar sa ibabaw nito.

> Kapag lumitaw ang pangalan ng proyekto na may markang "● hindi pa na-save", may mga pagbabagong hindi pa naisusulat. Gamitin ang **File › I-save** o Ctrl+S.

### I-collapse at buksan ang panel na Properties

![Naka-collapse ang panel na Properties: strip lang ng mga icon ng tab, sa kanan.](imagens/en/painel-recolhido.jpg)

Maaaring naka-collapse ang panel na Properties sa kanan: sa halip, lalabas ang makitid na strip na may mga icon lang ng mga tab (Proyekto, Media, Video, Text, Komposisyon, Lokal na AI, Remote na AI, Audio, Mga effect, Kulay, Kasaysayan) at, sa ibaba, ang mga shortcut na **User manual** at **Virtual assistant**. Ganito nagsisimula ang programa, at kapag naka-collapse ang panel, mas lumalaki ang espasyo ng preview at ng timeline.

- **I-collapse:** kapag bukas ang panel, i-click ang button na **»** sa kanang itaas nito. (Sa layout mode na **Video**, hindi nagko-collapse ang panel.)
- **Buksan muli:** i-click ang button na **«** sa itaas ng strip; babalik ang panel sa dating lapad nito.
- **Buksan nang direkta sa isang tab:** i-click ang icon ng tab na gusto mo (halimbawa, **Kulay**) at bubukas ang panel nang nasa tab na iyon. Binubuksan ng **User manual** at **Virtual assistant** ang tulong nang hindi pinapalawak ang panel.

### Mga menu

![Bukas na menu na Mga tool sa menu bar ng editor.](imagens/en/menus.jpg)

- **File**: bagong proyekto, **bago mula sa template**, buksan, i-import ang media, i-import ang sunod-sunod na imahe, i-save, i-save bilang, gumawa ng backup, i-export, render queue, i-export ang kasalukuyang frame (PNG o JPEG) at ang limang kamakailang proyekto.
- **I-edit**: i-undo at i-redo; piliin ang lahat; **Split**; **Pagsamahin ang mga putol** (binabawi ang split: i-click sa ruler sa puntong pinutulan; available lang kapag ang dalawang panig ay magkasunod na bahagi ng parehong media, nang walang magkaibang adjustment); **I-crop**, kopyahin, **I-paste sa playhead** at i-duplicate; burahin, **Burahin at isara ang puwang** (sa track lang ng clip) at **Burahin at pagsamahin** (isinasara ang puwang sa lahat ng track, pinapanatili ang sync; hindi gumagalaw ang mga naka-lock na track at tinatanggihan ang operasyon kung may clip sa ibang track na sumasakop sa bahagi ng tinanggal na saklaw).
- **Tingnan**:
  - **Layout mode**: **Default**; **Timeline** (sumasakop ang timeline sa buong lapad); **Video** (sumasakop ang monitor sa kanang kalahati, sa buong taas).
  - **Kalidad ng playback**: Awtomatiko, Kumpleto, 1/2 o 1/4.
  - **Antas ng zoom sa video**: Adjustment (kasya sa monitor) o 10% hanggang 400%; kapag mas malaki sa monitor, lumalabas ang mga scroll bar.
  - **Play/Pause**, **Ihinto** (bumabalik sa puntong sinimulan ang playback) at **Saklaw ng loop playback** (inuulit ang pinili sa timeline o, kung walang pinili, ang buong proyekto).
  - **Ruler**: mga ruler na nasa pixel ng video sa itaas at sa kaliwa ng imahe.
- **Proyekto**: i-package ang media sa proyekto, **Auto reframe**, **I-save bilang template**, **Adjustment layer**, **Compound clip**, **Split screen**, **Multicam** at hanapin ang nawawalang media (tingnan ang [Mga adjustment layer, compound clip, split screen at multicam](#adjustment-layer-compound-clip-split-screen-at-multicam)).
  - **I-save bilang template…** ay gumagawa ng kopya ng naka-save na proyekto sa iyong mga template. **File › Bago mula sa template…** ay pumipili ng template (sa iyo o mula sa package), nagtatanong kung saan i-save ang bagong proyekto at binubuksan ang kopya; nananatiling buo ang template.
  - **Auto reframe…** binabago ang format ng proyekto (9:16 para sa Reels, TikTok at Shorts; 1:1; 4:5; 16:9) at inilalagay muli ang bawat video at image clip para masakop ang bagong frame. Sa **Sundan**, piliin ang **Mukha**, **Buong katawan** o **Gitna ng frame**. Para sundan ang tao, gumagamit ang programa ng background removal model at gumagawa ng position keyframes na maaari mong ayusin pagkatapos sa tab na Video. Nananatili sa dati ang mga text. Lalabas ang progreso sa tab na **Lokal na AI**, at lahat ay mababawi gamit ang isang Ctrl+Z.
- **Mga tool**: audio mixer, subtitle editor, i-import at i-export ang mga subtitle, **text to speech**, **suriin ang media**, **i-record ang screen, webcam at mikropono**, **mga content pack**, mga AI model at mga setting.
  - **I-record ang screen, webcam at mikropono…** ay nagre-record ng desktop, isang webcam sa sulok ng screen at tunog mula sa mikropono, sabay-sabay, sa isang MP4 file. Kapag may higit sa isang monitor, piliin sa **Screen na ire-record** kung aling screen ang ire-record (o lahat). Pagkatapos, sa **Ang ire-record**, piliin ang **Buong screen** o **Isang window lang**; sa kasong ito, piliin sa **Window na ire-record** ang isa sa mga bukas na window sa napiling screen (hindi lumalabas ang mga minimized na window; panatilihin itong bukas at nakikita habang nagre-record). Ang webcam ay sumasakop ng isang ikasampu ng lapad ng nire-record na screen. Kapag na-click ang **I-record**, mami-minimize ang programa at lalabas ang countdown na 5, 4, 3, 2, 1 sa gitna ng screen bago magsimula ang recording. Para huminto, pindutin ang **F10** (gumagana sa anumang programa sa harapan); babalik ang programa. Mapupunta ang recording sa folder na **Mga Recording** (sa tabi ng proyekto o sa Videos › Meu Editor de Vídeo), papasok sa library (kategoryang Mga Recording) at, kung naka-check ang opsyon, sa timeline sa playhead. Kapag walang screen, webcam lang ang ire-record. Sa Linux na may Wayland, hindi maaaring i-record ang screen at gumagana lang ang F10 kapag nasa harapan ang programa. **Zoom habang nagre-record (Windows):** habang nagre-record, pindutin nang isang beses ang **Ctrl+Alt** (ang dalawang key nang sabay, walang ibang key) para palakihin ang screen ng 25 %: dumodoble ang laki ng cursor, nananatili ito sa gitna ng pinalaking imahe at sumusunod ang imahe sa mouse. Ibabalik sa normal ng isa pang pindot. Napupunta sa na-record na file ang zoom. Ang mga key ay lumalabas sa window bago mag-record at maaaring baguhin sa **Mga setting › Mga shortcut**.
  - **Mga content pack…** nag-i-install, nag-e-export at nag-aalis ng mga pack ng sticker, title at template ng proyekto (mga .medpack file). Ang pack ay ZIP na may mga folder na `figurinhas` (PNG, GIF, WebP, JPEG o SVG), `titulos` (.medtitle) at `modelos` (.med) at, opsyonal, isang `pacote.json` na may pangalan (halimbawa `{"nome": "Festa Junina"}`). Ang mga item na ikaw mismo ang nag-save ay nasa pack na **Mga sarili kong item**; gamitin ang **I-export…** para ibahagi ito.
  - **Text to speech…** ginagawang narasyon ang isang teksto gamit ang mga boses na naka-install sa computer, nang walang internet. I-type ang teksto, piliin ang **Boses** at **Speed** at i-click ang **Gawin at ipasok**: mapupunta ang audio sa library (kategoryang Narasyon) at papasok sa posisyon ng playhead, sa unang libreng audio track o sa bagong track na tinawag na Narasyon. Para magkaroon ng mas maraming boses, gaya ng mga boses na Portuges, i-install ang mga ito sa **Mga Setting ng Windows › Oras at wika › Speech**. Sa Linux, gumagamit ang narasyon ng espeak-ng (i-install ang package na `espeak-ng`).
  - **Suriin ang media** ay naglalagay ng tag sa lahat ng media sa library: uri, oryentasyon (pahalang, patayo, parisukat), resolution (HD, Full HD, 4K), tagal (maikli, mahaba) at tunog. Kapag may naka-install na model, may **usapan** o **walang usapan**, ang bilang ng **mga eksena** at **tao** o **walang tao**. Lumalabas ang mga tag kapag itinapat ang mouse sa media, at hinahanap din ng kahon na **Maghanap…** ng library ang mga ito.
- **Tulong**: **User manual** (F1), **Virtual assistant** (Shift+F1), **Mga keyboard shortcut…**, **Impormasyon ng sistema…**, **Buksan ang folder ng logs**, **Mga lisensya ng third-party**, **Tungkol sa Meu Editor de Vídeo**, **Technical support** (binubuksan ang pahina ng suporta sa browser, sa wika ng programa), **Suriin ang mga update** (tinitingnan sa internet kung pareho ang nai-publish na bersyon sa naka-install; depende kung pareho o iba, ipinapakita ang "Nasa pinakabagong bersyon ka na!" o ang window na **May bagong bersyon na available**, kasama ang bersyon, mga wika, mga suportadong sistema, ang may-akda at mga link para i-download sa Microsoft Store at sa site na AplicativosIA.Online; kapag na-click ang **Isara ang window na ito**, sine-save ang petsa ng pagsusuri). Sa **Tungkol sa Meu Editor de Vídeo**, binubuksan ng icon ng LinkedIn ang profile ng may-akda sa browser. Nandoon din ang mga link na **Bisitahin ang aming website** (site ng programa, sa wika ng interface) at **Bisitahin ang GitHub ng Meu Editor de Vídeo** (source code).

Binubuksan ng **User manual** ang manwal na ito sa loob ng programa, nang walang internet. Dinadala ka ng listahan sa kaliwa sa bawat paksa at hinahanap ng Ctrl+F ang isang salita. Maaaring manatiling bukas ang window habang nag-e-edit ka.

**Mga keyboard shortcut…** ay nagpapakita ng mga shortcut na ginagamit, kasama ang mga binago mo. **Impormasyon ng sistema…** ay nagpapakita ng bersyon, ng Windows, ng processor, memory, video card, mga AI model at mga folder ng programa; dinadala ng button na **Kopyahin** ang lahat sa clipboard, kapaki-pakinabang kapag humihingi ng tulong.

## I-import ang media

Ang pag-import ay pagdadala sa proyekto ng mga file na gagamitin mo, gaya ng mga video, larawan, musika at recording. Hindi nababago ang mga orihinal na file.

### Mga tinatanggap na format

![Library ng media na may resolution at frame rate ng bawat file.](imagens/en/formatos.jpg)

- **Video**: MP4, M4V, MOV, MKV, WebM, AVI, WMV, FLV, MPG at MPEG, M2TS, MTS, TS, 3GP, OGV, MXF at VOB.
- **Audio**: MP3, WAV, AAC, M4A, FLAC, OGG, OGA, Opus, WMA, AIFF, AIF, AC3 at AMR.
- **Imahe**: JPG at JPEG, PNG, BMP, TIF at TIFF, WebP, TGA, JFIF at SVG.
- **Animated GIF**: GIF.
- **Image sequence**: isang serye ng mga may numerong larawan, gaya ng foto_0001.png, foto_0002.png at iba pa.

Ang mga file ng ibang format ay tinatanggihan, na may mensaheng "Hindi suportadong format ng file.".

### Paano mag-import

![Editor na may library ng media at ang button na I-import ang Media.](imagens/en/importar.jpg)

1. I-click ang **I-import ang Media** sa panel ng library, o gamitin ang **File › I-import ang media…** (shortcut na Ctrl+I).
2. Pumili ng isa o maraming file at kumpirmahin.
3. Subaybayan ang progreso. Ipinapakita ng mensaheng "Ini-import ang 3 sa 10" kung ilang file na ang nabasa.

Maaari mo ring i-drag ang mga file o folder mula sa File Explorer at i-drop ang mga ito sa library ng media. Kapag nasa tamang lugar ang file, lalabas ang indikasyong "Bitawan para mag-import".

Para sa image sequence, gamitin ang **File › I-import ang sunod-sunod na imahe…**. Awtomatikong kinikilala ng programa ang numbering.

Bawat na-import na media ay nakakakuha ng thumbnail. Kapag pumili ka ng media, ipinapakita ng tab na **Media** ng properties ang tagal, resolution, frame rate at iba pang datos ng file.

### Ayusin ang library

![Context menu ng isang media sa library.](imagens/en/organizar.jpg)

- Gamitin ang kahon na **Maghanap…** para hanapin ang media sa pangalan, sa kategorya o sa mga tag na ginawa sa **Mga tool › Suriin ang media** (halimbawa "usapan", "tao" o "patayo").
- I-right-click ang media para sa **I-rename…**, **Itakda ang kategorya…**, **Alisin ang category**, **Idagdag sa timeline** o **Alisin sa proyekto**.
- Ang pag-alis ng media sa proyekto ay hindi binubura ang file sa computer.

### Nawawalang media

![Babala ng media na hindi nahanap, may mga button na Hanapin… at Hanapin sa folder…](imagens/en/ausente.jpg)

Kung nailipat, napalitan ng pangalan o nabura ang isang file, ipinapakita ng proyekto ang babalang "Hindi nahanap ang ilang media ng proyekto" kapag binuksan. Lumalabas din ang babala sa status bar bilang "Nawawalang media", kasama ang bilang ng apektadong media. Para ayusin:

1. I-click ang **Hanapin…** para ituro ang file, o ang **Hanapin sa folder…** para hanapin ng programa sa mga folder at subfolder na pipiliin mo.
2. Kung ayaw mo pang hanapin ngayon, i-click ang **Magpatuloy nang walang mga media**. Mamarkahan ang mga bahagi bilang nawawala at maaari pa ring hanapin sa ibang pagkakataon.

Maaari mong buksan ang window na ito anumang oras sa **Proyekto › Hanapin ang nawawalang media…**. Sa proyektong na-download mula sa internet, hindi naghahanap ang programa ng media o LUT na nasa ibang computer sa network, dahil ang pagtingin lang sa computer na iyon ay magpapadala na rito ng access data ng Windows: lumalabas na nawawala ang mga media na ito, at naka-disable ang mga LUT. Kung pinagkakatiwalaan mo ang pinagmulan ng proyekto, hanapin ang media sa window na ito at i-activate ang mga LUT sa panel na **Properties**.

Para maiwasan ang problemang ito kapag dinadala ang proyekto sa ibang computer, gamitin ang **Proyekto › I-package ang media sa proyekto…**. Kokopyahin nito ang mga media sa loob ng file ng proyekto.

### Mga proxy (magagaan na bersyon para sa pag-edit)

Ang proxy ay magaan na kopya ng malaking video, sa 540p, na ginagamit lang para maging mas maayos ang preview. Palaging ang orihinal na file ang ginagamit sa export.

- Para gumawa ng proxy, i-right-click ang video sa library at piliin ang **Gumawa ng editing proxy (540p)**.
- Para burahin ang proxy, piliin ang **Burahin ang proxy**.
- Sa monitor, ang opsyong **Gamitin ang proxy sa preview kapag mayroon** ay nag-o-on o nag-o-off ng paggamit ng mga proxy.
- Sa **Mga tool › Mga setting…**, maaari mong hilingin na awtomatikong gawin ang mga proxy para sa mga video na higit sa 1080p.

## Pag-edit sa timeline

Ang timeline ay kung saan binubuo ang video mula kaliwa pakanan. Ang **cursor** (isang patayong linya) ay nagpapakita ng sandaling nakikita sa preview. Ang mga piraso ng media na inilagay sa mga track ay tinatawag na mga clip.

### Maglagay ng media sa timeline

![Mga video, audio at text clip na nakalagay sa mga track ng timeline.](imagens/en/colocar.jpg)

- I-drag ang media mula sa library papunta sa isang track.
- O piliin ang media sa library at i-click ang **Idagdag sa timeline** sa toolbar. Ang mga larawan at audio ay pumapasok sa posisyon ng cursor: ang larawan ay napupunta sa libreng Image track, kung wala ay sa bakanteng video track; ang audio ay napupunta sa libreng audio track sa bahaging iyon. Kung wala sa mga ito ang angkop, gagawa ang programa ng bagong track.

### Ilipat, i-trim at hatiin

![Context menu ng isang clip, may Split, Bilis… at Burahin at isara ang puwang.](imagens/en/mover.jpg)

- **Ilipat**: i-drag ang clip sa ibang lugar ng track o sa ibang track ng parehong uri.
- **I-trim ang simula o dulo**: i-drag ang gilid ng clip para paikliin o pahabain ang ginamit na bahagi.
- **Split**: ilagay ang cursor sa gustong punto at i-click ang **Split** sa toolbar, o pindutin ang S. Mahahati sa dalawang bahagi ang clip sa puntong iyon.
- **Pagsamahin ang mga putol** (menu **I-edit**): muling pinagsasama ang dalawang bahagi ng hinating clip. Ilagay ang cursor sa punto ng putol; gumagana lang ito kapag ang dalawang bahagi ay magkasunod na bahagi ng parehong media, nang walang magkakaibang setting.
- **Burahin**: piliin ang clip at pindutin ang Delete. Maaari ding gamitin ang button na **Burahin ang pinili**.
- **Burahin at isara ang puwang**: binubura ang clip at hinihila ang mga susunod na clip para punan ang bakanteng espasyo. Gamitin ang Shift+Delete.
- **I-crop at i-zoom**: piliin ang video o image clip at i-click ang crop button sa toolbar ng timeline. Sa window na bubukas, i-drag sa ibabaw ng frame para markahan ang lugar na dapat manatili sa video: i-drag sa loob ng lugar para ilipat ito, gamitin ang mga handle sa mga sulok at gilid para baguhin ang laki, o i-drag sa labas nito para gumuhit ng bago. Dinadaanan ng time bar ang clip para pumili ng reference frame. Sa **Aspect ratio**, piliin ang **Libre**, ang aspect ratio ng proyekto, ang original, o isang nakapirming ratio (16:9, 9:16, 1:1, 4:3, 3:4, 4:5); kapag may nakapirming ratio, sa mga sulok lang nababago ang laki. Ipinapakita ng **Laki** ang lugar sa pixels ng video. Kapag na-click ang **Ilapat**, ang minarkahang lugar ay pinalalaki para punan ang frame, nakasentro; kung iba ang aspect ratio nito sa proyekto, may matitirang banda. Matatanggal ang rotation at ang position at scale keyframes ng clip, at hindi magbabago ang laki ng proyekto. Ibinabalik ng **I-reset** ang buong frame. Ctrl+Z para i-undo.
- **Magdagdag ng simpleng text**: ang button na **T** sa toolbar ng timeline ay gumagawa ng simpleng text sa posisyon ng cursor at agad binubuksan ang tab na **Text** ng properties para mai-type at ma-format mo ito.
- **Mga drawing tool**: ang shapes button ay nagbubukas ng menu na may **Rectangle**, **Arrow**, **Ellipse**, **Triangle**, **Linya** at **Polygon**. Ang napiling hugis ay papasok sa posisyon ng cursor, na may 5 segundo, sa isang libreng graphics track, at magbubukas ang tab na **Video** ng properties para ayusin ang laki, kulay at outline.
- **Kopyahin, i-cut, i-paste at i-duplicate**: gamitin ang Ctrl+C, Ctrl+X, Ctrl+V at Ctrl+D. Kapag i-paste, mapupunta ang clip sa posisyon ng cursor.

### Snapping magnet at ripple editing

![Toolbar ng timeline, na may naka-on na snapping magnet.](imagens/en/ima.jpg)

- **Snapping magnet** (key N): kapag naka-on, ang clip ay "dumidikit" sa mga gilid ng ibang clip at sa cursor, para mas madaling magkabit ang mga bahagi nang walang bakanteng espasyo. Nasa toolbar ang button.
- **Ripple editing**: kapag naka-on, ang paglipat o pag-trim ng clip ay nagtutulak sa mga susunod na clip, nang walang naiiwang butas. Ang **magnetic timeline** (ang button sa tabi ng ripple) ay mas malayo pa ang nagagawa: pagkatapos ng bawat edit, ang mga clip ng mga video at image track ay nagkakabit sa isa't isa, walang puwang at walang overlap, ayon sa pagkakasunod ng simula; nananatili sa dating lugar ang unang clip ng track, ang audio na nakakabit sa isang video ay sumusunod sa paggalaw (kung hindi ito babangga sa ibang clip), at hindi nagbabago ang mga audio, text, subtitle, effects track at ang mga naka-lock na track. Kapag in-on ito, sabay-sabay na ikinakabit ang lahat ng nasa timeline, at ibinabalik ng **I-undo** ang dating estado.

### Mga track

![Nakabukas ang button na Magdagdag ng track, kasama ang mga uri ng track.](imagens/en/trilhas.jpg)

Ang mga track ay ang pahalang na linya ng timeline. Para magdagdag ng track, i-click ang button na **Magdagdag ng track** at piliin ang uri (lahat ng bagong track, gawa mo man o ng programa, ay papasok sa itaas, sa ibabaw ng iba pa):

- **Video track**
- **Audio track**
- **Image track**
- **Text track**
- **Subtitle track**
- **Effects track**

Sa bawat track, sa header sa kaliwa, may tatlong button:

- **Itago ang track**: itinatago ang track sa preview.
- **I-mute ang track**: pinapatahimik ang audio track.
- **I-lock ang track**: pinipigilan ang mga pagbabago sa track, para hindi magalaw ang mga tapos na.

I-right-click ang pangalan ng track para piliin ang **I-rename ang track…** o **Alisin ang track**. Para baguhin ang ayos ng mga track, i-drag ang pangalan ng track pataas o pababa (o gamitin ang **Itaas ang track** at **Ibaba ang track** sa parehong menu). Ang track sa itaas ay lumalabas sa harap.

### I-group at i-link

- **I-group** (Ctrl+G): pinagsasama ang ilang clip para sabay-sabay silang gumalaw. Gamitin ang **I-ungroup** (Ctrl+Shift+G) para paghiwalayin.
- **I-link ang audio at video**: sumusunod ang audio ng video sa video. Gamitin ang **I-unlink ang audio at video** para paghiwalayin.

### Bilis ng clip

I-right-click ang clip at piliin ang **Bilis…** para gawin itong mas mabilis o mas mabagal. Sa tab na **Video** ng properties, mula 0.25× (slow motion) hanggang 8× (mabilis) ang listahan ng bilis.

### I-enable at i-disable ang mga clip

![Naka-disable na clip sa timeline, kupas at may simbolong ⊘.](imagens/en/ativar.jpg)

I-right-click ang clip at piliin ang **I-enable/i-disable ang clip**. Nananatili sa timeline ang naka-disable na clip (kupas at may simbolong ⊘), pero hindi ito lumalabas o tumutunog sa playback at sa export.

### Adjustment layer, compound clip, split screen at multicam

![Menu Proyekto, may adjustment layer, compound clip, split screen at multicam.](imagens/en/camadas.jpg)

- **Adjustment layer** (**Proyekto › Magdagdag ng adjustment layer**): gumagawa, sa cursor, ng 5 segundong clip sa isang effects track. Ang mga effect at color correction na inilagay dito ay umiiral sa **lahat ng track sa ibaba**, sa tagal ng clip. Piliin ang layer at magdagdag ng effects sa mga tab na **Mga effect** at **Kulay**. Ang opacity ng layer ang nagkokontrol ng lakas ng effect, at nililimitahan ng mga mask ang lugar. Iunat o ilipat ang layer gaya ng anumang clip.
- **Compound clip** (**Proyekto › Gumawa ng compound clip…** o context menu): pinagsasama ang mga napiling clip (kasama ang naka-link na audio) sa iisang clip, na gumagalaw, nati-trim at tumatanggap ng effects bilang isa. Nakatago sa loob nito ang mga track at ang orihinal na posisyon. Ibinabalik ng **I-undo ang compound clip** ang mga clip sa timeline, sa bagong mga track, na may bahagi lang na ipinapakita ng compound clip. Sumusunod ang tunog ng compound clip sa bilis, sa speed curve (Time Warp) at sa pagbaliktad ng mismong compound clip, gaya ng sa karaniwang clip.
- **Split screen** (**Proyekto › Split screen**): pumili ng 2 hanggang 4 na video o image clip, bawat isa sa magkakaibang track, at pumili ng layout: **2 magkatabi**, **2 nakasalansan**, **3 column**, **3 strip**, **1 malaki at 2 maliit** o **4 sa grid**. Bawat clip (sa ayos ng track, mula itaas pababa) ay pinalalaki para takpan ang bahagi nito ng frame at pinuputol ang sobra. Ayusin pagkatapos ang posisyon at crop sa tab na Video.
- **Multicam** (**Proyekto › Multicam**): ilagay ang bawat camera sa isang video track, naka-sync (halimbawa, gamit ang **I-sync gamit ang audio**). Habang nagpe-play o nakahinto, piliin ang **Camera 1** hanggang **Camera 4** (Alt+1 hanggang Alt+4, kapag nasa timeline ang focus) para ipakita ang camera na iyon **mula sa cursor**: pinuputol ng programa ang lahat ng camera sa cursor at dinidisable ang iba. Ang camera 1 ay ang pinakamataas na video track na may clip sa cursor. Hindi nagbabago ang audio.

### Kulay ng clip

Para matukoy ang mga clip sa paraang biswal, piliin ang isa o higit pang clip, i-right-click, at piliin ang **Kulay ng clip**. Naka-save ang kulay sa proyekto at puwedeng i-undo gamit ang Ctrl+Z. Piliin ang **Awtomatiko (ayon sa uri)** para bumalik sa default na kulay (video, image, audio o text).

Ang mga proyektong may kulay ng clip ay gumagamit ng format 1.3. Magbubukas ang mas lumang bersyon ng programa ng mga proyektong ito na may babala at babalewalain ang mga kulay.

### Mga marker

Ang mga marker ay mga paalala sa ruler ng oras, kapaki-pakinabang para markahan ang mahahalagang punto, gaya ng simula ng isang pagsasalita.

- Ilagay ang cursor at i-click ang **Magdagdag ng marker** o pindutin ang M.
- I-right-click ang marker para piliin ang **I-rename ang marker…** o **Alisin ang marker**.

### Zoom ng timeline

Gamitin ang mga zoom button sa toolbar, o ang mga shortcut:

- Mag-zoom in: Ctrl + plus key (o + sa numeric keypad)
- Mag-zoom out: Ctrl + minus key (o - sa numeric keypad)
- Ayusin sa window: Shift+Z

### I-undo at i-redo

- **I-undo** (Ctrl+Z) at **Redo** (Ctrl+Y o Ctrl+Shift+Z) ay bumabalik at inuulit ang mga huling aksyon.
- Ipinapakita ng tab na **Kasaysayan**, sa properties, ang listahan ng mga aksyong ginawa. I-click ang isa sa mga ito para ibalik ang proyekto sa puntong iyon.

### Mag-navigate sa video

- Space: nagpe-play o nagpi-pause.
- Left at right arrow: bumabalik o sumusulong ng isang frame.
- Shift kasama ang mga arrow key: bumabalik o sumusulong ng isang segundo.
- Up at down: pumupunta sa nakaraang putol at sa susunod na putol.
- Home at End: pumupunta sa simula at sa dulo.

## Mga visual effect, text, at transition

Para maglapat ng effect, piliin ang clip sa **Timeline** at gamitin ang mga tab ng **Properties**. Maaari mo ring gamitin ang mga seksyon ng library, gaya ng **Mga effect**, **Kulay** at **Mga transition**: i-double click ang isang item para ilapat ito sa cursor o sa napiling clip, o gamitin ang button na **Ilapat sa napiling clip**. Gumagana rin ang mga effect at transition sa mga larawan, sticker at text, at ang tab na **Kulay** ang nag-aayos ng mga kulay ng mga larawan at sticker. Kapag nagpasok ka ng clip, awtomatikong bubukas ang properties panel sa tamang tab: **Text** para sa mga text, **Video** para sa mga video, larawan at sticker, at **Audio** para sa mga audio.

![Library ng mga transition sa tabi ng monitor at ng timeline.](imagens/en/transicoes.jpg)

Ipinapakita ng seksyong **Mga effect** ng library ang mga handang video effect bilang mga thumbnail, nakahiwalay ayon sa kategorya (piliin ang kategorya sa listahan sa itaas ng mga thumbnail): **Trending**, **Mga Opener**, **Mga ending**, **Pag-ibig**, **Party**, **Border**, **Highlight**, **Distortion**, **Glitch**, **Flicker**, **Grunge**, **Magnifier**, **Liwanag**, **Retro**, **Shake**, **Slides**, **Split screen**, **Timer**, **Viewfinder** at **Mga utility** (blur, sharpen, vignette, chroma key at ang iba pang pangunahing effect). Ipinapakita ng bawat thumbnail ang effect na inilapat sa isang tunay na video frame; sa mga effect ng galaw, gaya ng **Shake**, pinagsasama ng thumbnail ang magkakatabing sandali para ipakita ang galaw. Ina-animate ang mga effect ayon sa tagal ng clip: inihahayag ng **Mga Opener** ang video sa simula ng clip, itinatago ito ng **Mga ending** sa dulo, at sumusunod ang **Timer** sa tagal ng clip. Kapag nailapat na, lalabas ang effect sa tab na **Mga effect** ng properties, kung saan pipiliin mo ang istilo, intensidad, bilis, kulay at iba pang ayos.

Ang seksyong **Mga filter** ng library (sa tabi ng **Mga effect**) ay may mga handang look na sabay na nagbabago ng kulay, mood at istilo ng video o larawan, nang hindi inaayos ang bawat parameter. Piliin ang kategorya sa listahan sa itaas ng mga thumbnail: **Basic**, **Featured**, **Monochrome**, **Lifestyle**, **Cinematic**, **Retro**, **Spring**, **Indoor**, **Nocturno** at **Creative**. Ipinapakita ng bawat thumbnail ang filter na inilapat sa isang tunay na video frame ng isang beach. Piliin ang clip at i-double click ang filter (o gamitin ang **Ilapat sa napiling clip**). Binubuo ang filter ng mga karaniwang effect (mga ayos ng kulay, curves, color wheels, vignette, grain, soft glow), na lalabas sa tab na **Mga effect** ng properties: doon mo maaaring ayusin o alisin ang bawat isa.

### Tab na Video

![Tab na Video ng properties ng clip, na may transformation at 3D.](imagens/en/aba-video.jpg)

Pinagsasama ng tab na ito ang mga setting ng galaw at oras ng clip:

- **Transform**: position X at Y, scale, rotation at opacity. Sa tabi ng bawat value ay may button na ◇ na gumagawa ng keyframe. Magagawa rin ito direkta sa monitor: kapag napili ang clip sa timeline, i-drag ito sa loob ng video para ilipat, i-drag ang bilog na handle sa itaas ng kahon para paikutin ito (may Shift, bawat 15°), at sa mga larawan, sticker, video at shape, i-drag ang isang sulok para baguhin ang laki. Ang text ay nagagalaw at naiikot lamang.
- **Keyframes**: nag-iimbak ang keyframe ng isang value sa isang partikular na sandali. Kapag may keyframes, unti-unting binabago ng programa ang value sa pagitan nila. Gamitin ang **Nakaraang keyframe** at **Susunod na keyframe** para mag-navigate sa pagitan nila, at ang **Interpolation** para piliin ang curve: Smooth (ease in at ease out), Linear, Bumibilis, Bumabagal o Hold (jump).
- **3D (perspective)**: X rotation, Y rotation at depth, para magbigay ng pakiramdam ng lalim sa clip. Pinapaikot ng button na **3D card flip** ang clip na parang card. Hindi ito buong 3D model.
- **Mga preset na animation**: handang motion effect na ilalapat, gaya ng pagpasok mula sa kaliwa, paglitaw na may zoom, Ken Burns (mabagal na zoom), pulse, rotate, umindayog, bounce, at lumitaw at mawala.
- **Crop**: pinuputol ang mga gilid ng video mula sa kaliwa, itaas, kanan at ibaba. Itinatago lang ng mga kontrol ang mga gilid; nananatiling pareho ang laki ng proyekto. Para talagang maging cropped ang laki ng video, i-click ang **Ilapat ang crop sa video**: magkakaroon ang proyekto ng laki ng cropped na area, sa pixels ng orihinal na video (ang isang 1920×1080 na recording na walang 25% sa kaliwa ay magiging 1440×1080), pupunuin ng cropped na area ang frame, at lalabas sa mga dimensyong iyon ang export. Susundan ito ng text at ng iba pang clip. Hindi dapat naka-rotate ang clip o may keyframes ng position o scale. Binabawi ng Ctrl+Z ito.
- **Mix**: blend mode kasama ng ibang layer, gaya ng Multiply, Screen, Overlay, Malambot na liwanag, Idagdag, Dim, Palakihin ang liwanag at Difference. Sa ibaba nito, ang **Track Matte** ay gumagamit ng ibang track bilang matte source (mask) ng clip, para sa mga text fill, logo reveal, luma transition at layered effect: piliin sa **Pumili ng track** ang track na magsisilbing mask (video, imahe, text o subtitle) at sa **I-composite gamit ang** ang mode, **Alpha Matte** (lumalabas kung saan sakop ng track, ayon sa transparency) o **Luma Matte** (lumalabas kung saan maliwanag ang track; nawawala ang madilim); ipinapakita ng **Baligtarin** ang clip kung saan hindi sakop ng track. Habang ginagamit ng isang clip ang track bilang mask, hindi ito lumalabas nang mag-isa, at kapag walang clip ang source track sa sandaling iyon, walang laman ang mask.
- **Fades**: **Fade in** at **Fade out**, mula 0 hanggang 10 segundo, para unti-unting lumitaw at mawala ang clip.
- **Speed**: mga preset na bilis o ibang bilis. Sa ilalim ng 1×, naghahalo ang opsyong **Makinis na slow motion** ng magkakatabing frame para bawasan ang pagtalon. Ipinapakita ng **I-play nang pabaliktad** ang clip mula sa dulo papunta sa simula, kasama ang nakakabit na audio na binaliktad din (pareho sa context menu ng clip; magkakaroon ang clip ng simbolong ◀ sa timeline). Hindi ito gumagana sa mga frozen frame. Kapag pabaliktad, dini-decode ng programa ang naunang bahagi nang paunti-unti at gumagamit ng hanggang 192 MB ng memorya bawat video; sa mahahabang video, gumamit ng proxies para maging mas maayos ang playback.
  - **Slow motion sa pamamagitan ng interpolation (optical flow)**: sa ilalim ng 1×, gumagawa ito ng mga intermediate frame ayon sa galaw, na mas makinis kaysa sa simpleng paghahalo. Hindi ito nangangailangan ng modelo, pero mas mabagal ang playback at export.
  - **Curve**: speed curve (speed ramping). Piliin ang **Montage**, **Hero**, **Bala**, **Jump**, **Bilisan** o **Pabagalin** para bumilis at bumagal ang clip sa loob nito, nang hindi binabago ang tagal o ang bahaging ginamit ng video. Ibinabalik ng **Constant (walang curve)** ang normal. Para sa slow motion na maayos na bumibilis at bumabagal (Time Warp), piliin ang **Mabagal sa gitna**, **Bumibilis sa dulo** o **Pulso**, o lagyan ng check ang **Time Warp: pakinisin ang curve** sa anumang curve; ang graph sa ibaba ay editor ng curve: ang pahalang na axis ay ang oras ng clip at ang patayo ay ang bilis (mula 0,1× hanggang 10×, na may putol-putol na linya sa 1×). I-drag ang isang punto para baguhin ang sandali at bilis nito; i-double click ang isang bakanteng lugar para gumawa ng punto at i-double click ang isang punto (o piliin ito at gamitin ang Delete) para alisin ito, na laging may matitirang hindi bababa sa dalawang punto. Gamit ang keyboard, inililipat ng Tab ang pagpili mula sa isang punto papunta sa isa pa at ginagalaw ng mga arrow key ang napiling punto (may Shift, sa mas malalaking hakbang). Ipinapakita ng text sa ibaba ng graph ang napiling punto sa mga numero, at ang isang buong pag-drag ay katumbas ng isang I-undo. Hindi nagbabago ang tagal ng clip sa timeline. Kapag may curve, sumusunod ang audio ng clip sa bilis (mas tumataas ang tono kapag bumibilis at mas bumababa kapag bumabagal; hindi gumagana kasama ng curve ang opsyong panatilihin ang pitch). Kapag hinati o in-trim ang clip, ang bawat bahagi ay nananatili sa tamang piraso ng curve, nang hindi nagbabago ang lumalabas sa bawat sandali; ang **Pagsamahin ang mga putol** ay muling nagdurugtong ng mga bahagi ng parehong curve.
  - **Motion blur**: motion trail kapag ang position, scale o rotation ay naka-animate sa pamamagitan ng keyframes. Sa 100%, sakop ng trail ang buong isang frame.
- **I-freeze ang frame**, **Ulitin ang segment**, **Punuin ang frame**, **Paikutin ng 90°** at **I-flip** nang pahalang at patayo.
- **Entrance transition**: naglalapat ng transition sa pagitan ng clip na ito at ng clip na nauna rito sa parehong track. Para magamit, dapat magkadikit ang dalawang clip. Pipiliin mo ang transition at ang **Tagal ng transition**. Kung walang magkadikit na clip bago (isang nakahiwalay na larawan, sticker o text), ang transition ay entrance: nagsisimula ito sa simula ng clip at inihahayag ito sa ibabaw ng mga track sa ibaba.

- **Camera tracking**: piliin ang **Ulo** o **Katawan**, at susundan ng virtual camera ang bahaging iyon ng tao. Ayusin:
  - **Awtomatikong cut (zoom)**: inilalapit ang imahe sa target.
  - **Sundan ang galaw**: gaano kasunod ng camera ang target (sa 0%, nananatili ito sa gitna).
  - **Yugyog**: camera shake sa paligid ng target.
  - **Blurred background**: nilalabo ang lahat ng hindi tao.

  Ginagamit ng tracking ang parehong person segmentation model ng tab na **Lokal na AI** (i-install ito sa **Mga AI model**, kung wala ka pa nito). Kapag walang modelo o walang tao sa frame, nasa gitna ang camera at hindi nilalabo ang background. Lumalabas din ang effect sa listahan ng mga inilapat na effect ng tab na **Mga effect**.
- **Retouch**: retoke sa mukha ng tao, frame by frame. I-click ang **Beauty**, **Makeup** o **Labuan ang mga mukha** para idagdag ang effect sa clip; lalabas ang mga ayos sa ibaba nito.
  - **Labuan ang mga mukha**: hinahanap ang mukha sa bawat frame at itinatago ito gamit ang **Blur**, **Pixelate** o **Black bar**. Ayusin ang **Intensidad** at ang **Laki ng area**. Gumagana ito sa isang mukha bawat frame.
  - **Beauty**: **Balat · pakinisin** at **Balat · pumuti**, **Mga linya ng expression** at **Mga eye bag** (pinapakinis ang mga bahaging ito), at mga ayos ng hugis: **Mukha · payatin**, **Mata · palakihin**, **Ilong · payatin**, **Bibig · laki** at **Kilay · itaas** (ang mga negatibong value ay kabaligtaran).
  - **Makeup**: pumili ng handang **Look** (Natural, Glamour, Gabi o Pinkish) o **Wala**, at ayusin ang bawat item: **Pilik-mata**, **Eye shadow**, **Eyeliner**, **Kilay**, **Lipstick**, **Blush**, **Outline**, **Highlights**, **Kulay ng mata** at **Freckles**. May sariling kulay ang Eye shadow, kilay, lipstick, blush at iris. Ang item na may value na higit sa 0% ay gumagamit ng sarili nitong value at kulay; sa 0%, ang itinakda ng look ang masusunod.
  - **Mga aksesorya sa mukha**: pumili ng aksesorya sa gallery at ayusin ang **Scale**, **Ilipat nang pahalang**, **Ilipat nang patayo**, **Rotate** at **Opacity**. Kapag naka-on ang **Sundan ang pagkiling ng ulo**, umiikot ang aksesorya kasabay ng mukha. 2D ang effect (posisyon, laki at pag-ikot sa plane) at ginagamit nito ang pinakamalaking mukha sa frame; kapag walang mukha, walang lumalabas.

  Ang retouch ay gumagamit ng modelong **Face Mesh V2**, na naghahanap ng 478 na punto ng mukha. I-install ito sa **Mga tool › Mga Lokal na Modelo ng AI › I-download ang mga modelo…** (mga 5 MB). Kung naka-install ang modelo ng person segmentation, nakakatulong ito sa paghanap ng ulo sa frame. Kung walang Face Mesh model o walang nakikitang mukha, mananatili ang frame gaya ng dati. Mas gumagana ang retouch kapag nakaharap ang mukha at sakop nito ang malaking bahagi ng imahe.

Ang mga available na transition ay: Matalim na cut, Dissolve, Fade to black and back, Zoom, Slide (pakaliwa, pakanan, pataas at pababa), Push (pakaliwa at pakanan), Curtain (pakaliwa, pakanan, pataas at pababa), Bilog, Diamond, Clock at Blinds.

### Mga effect

![Mga video effect ayon sa kategorya sa library at ang tab na Mga effect ng properties.](imagens/en/efeitos.jpg)

Ang tab na **Mga effect** ay may dalawang bahagi. Sa itaas, may grid na may thumbnail ng bawat effect, na nagpapakita ng resulta sa isang totoong video frame: i-click ang isa sa mga ito para idagdag ang effect sa clip. Sa ibaba, ang listahan ng **Mga inilapat na effect**, ayon sa pagkakasunod-sunod ng pagproseso ng mga effect. Bawat effect sa listahan ay may mga slider para sa mga adjustment, at ang mga button na **Itaas**, **Ibaba** at **Alisin ang effect**. Ang arrow sa kaliwa ng pangalan ay nagpapakita o nagtatago ng mga adjustment. I-double click ang isang slider para bumalik sa default na value. Sa mga adjustment ng kulay, ang color bar sa ilalim ng control ay nagpapakita ng epekto ng value (halimbawa, mula asul hanggang kahel sa Temperature).

Mga available na visual effect:

- **Blur**, **Sharpness**, **Vignette**, **Black and white**, **Sepia**, **Negative**, **Pixelate**, **May butil**, **Posterize** at **Malambot na glow**.
- **Chroma key**: tinatanggal ang green, asul, o ibang piniling kulay na background. May **Tolerance**, **Softness** ng transition, pagpapakinis ng mga gilid, pag-alis ng color spill, at ang opsyon na gawing transparent ang background o lagyan ng **Solid na kulay**.
- **Refine edges**: pinaliliit o pinalalaki ang gilid ng transparency, pinapakinis at nililinis ang kulay ng mga gilid. Gamitin pagkatapos ng chroma key o ng mask.
- **Reframe 360°**: ginagawang karaniwang view ang 360° na video (equirectangular, kung saan doble ang lapad kaysa taas). I-adjust ang **Direksyon**, ang **Tilt**, ang **Spin** at ang **Field of view**, at piliin ang **Aspect ratio ng view** (16:9, 9:16, 1:1, 4:3 o 4:5). Gumawa ng keyframes sa mga value na ito para gumalaw ang virtual camera sa video.
- **Lens correction**: itinatama ang curvature ng mga tuwid na linya na dulot ng wide-angle na lens at action camera (negatibong value) o ng telephoto na lens (positibong value). Ang **Zoom para itago ang mga gilid** ay nag-zoom sa imahe para alisin ang mga bakanteng sulok.
- **Video noise reduction**: pinapakinis ang butil ng mga recording sa mahinang ilaw. Ang **I-preserve ang detalye** ay nagpapanatili ng mas maraming texture.
- **Mga pamilya ng handang effect:** sa mga gallery ng library, ang mga bagong effect ay nasa walong pamilya: **Kulay at larawan**, **Cinematic**, **Ilaw**, **Distortion at glitch**, **Mga particle at atmospera**, **Galaw at camera**, **Komposisyon** at **Visual na pagbabago**. May mga preset ang bawat pamilya; kapag naglapat ka ng isa, lalabas ang mga adjustment sa listahang **Mga inilapat na effect** at maaari itong baguhin.
- **Kulay at larawan:** **Duotone** (dalawang kulay, isa sa mga anino at isa sa mga highlight), **Ihiwalay ang kulay** (isang kulay lang ang nananatiling may kulay), **Tilt-shift** (isang malinaw na guhit at malabo ang natitira, tulad ng sa miniature) at **Malambot na focus**.
- **Mga effect na may estilo** (bawat isa ay may pamili ng estilo at mga adjustment): **Sinehan** (film grain, film burn, anamorphic, bokeh, chromatic aberration), **Ilaw** (mga sinag, light sweep, flash, pulso), **Digital na signal** (ingay, interference, tube screen, data corruption), **Atmospera** (alikabok, hamog, usok, kislap, baga, glitter, mga dahon), **Camera** (motion blur at zoom blur, dolly zoom, handheld camera, mga trail, speed lines), **Komposisyon** (bilugang sulok, repleksyon sa tubig, dobleng frame) at **Artistikong estilo** (cartoon, sketch, comic, neon outline, silhouette, thermal camera, hologram, X-ray, watercolor, oil painting).
- Ang mga effect na may random na resulta (grain, kislap, ingay at iba pa) ay may adjustment na **Seed (binabago ang random na resulta)**: sa parehong seed, pareho ang resulta sa monitor at sa export, at binabago ng ibang seed ang random na resulta. Kusang nag-a-animate ang mga effect na ito ayon sa oras ng clip.
- **Audio visualizer**: mga bar (normal o mirrored) o isang wave na sumasayaw sa tunog ng kanta. Sa pagdagdag, piliin ang kanta mula sa library; dapat ito ay nasa timeline. I-adjust ang bilang ng mga bar, ang taas, ang kulay at ang **Opacity**. Gamitin sa video clip o image clip (halimbawa, isang background).

Sa mga tab na **Mga effect** at **Kulay**, ang opsyon na **Ikumpara bago/pagkatapos sa monitor** ay nagpapakita, sa kaliwa ng isang linya sa monitor, ng video na walang effect at walang color correction, para maikumpara mo. I-drag ang handle ng linya pakanan o pakaliwa para baguhin ang paghahati.

**I-animate ang adjustment ng isang effect:** sa tabi ng bawat slider ng visual effect ay may button na ◇ (keyframe). Ilagay ang cursor sa gustong sandali at i-click ito: nagiging animated ang adjustment at nagiging ◆ ang button kung saan may keyframe. Mula noon, ang paggalaw ng control sa ibang sandali ay gumagawa o nag-a-update ng keyframe doon, at unti-unting binabago ng programa ang value sa pagitan nila (bago ang una at pagkatapos ng huling keyframe, ang value ng pinakamalapit na keyframe ang umiiral). Kapag animated ang adjustment, lumalabas din ang mga button na ◀ at ▶ (pumunta sa nakaraan o susunod na keyframe), at ✕ (alisin ang buong animation ng adjustment, habang pinapanatili ang value ng kasalukuyang sandali). Ang pag-click sa ◆ ay nag-aalis ng keyframe sa sandaling iyon. Lumalabas ang mga keyframe bilang mga diamond sa ilalim ng clip sa timeline at sumasabay sa clip kapag inilipat mo ito. Kapag hinati ang clip, nananatili sa bawat bahagi ang tamang animation; kapag na-trim ang simula, sumusunod ang animation sa nilalaman; ang pagbabago ng bilis ay hindi nagbabago sa mga oras ng keyframe. Mga slider lang ng visual effect ang maaaring i-animate (hindi ang mga pamili ng estilo, kulay, curve o audio effect). Ang file na na-save na may animation ng effect at binuksan sa mas lumang bersyon ng programa ay nawawalan lang ng animation na iyon.

Ang mga card ng opsyon na nailapat na sa clip ay may naka-highlight na border. Ang double click sa isang nailapat na card ay nag-aalis ng opsyon: inaalis nito ang effect o, sa color preset, ang mga adjustment na ginawa nito (basta hindi mo pa ito nababago).

### Kulay

![Panel na Kulay na may mga adjustment ng napiling clip.](imagens/en/cor.jpg)

Ang tab na **Kulay** ay nagsisimula sa mga **Mga preset**: Black and white, Noir, Cinema, Vivid, Warm, Cool, Kupas, Retro at Maliwanag at presko. I-click ang isang thumbnail, na nagpapakita ng istilo na nailapat sa totoong video frame, para ilapat ang istilo sa clip. Ang preset ay napupunta sa listahan ng mga inilapat na correction bilang mga karaniwang adjustment, na maaari mong baguhin o alisin; ang **I-undo** (Ctrl+Z) ay nagbabalik ng lahat nang sabay-sabay.

Sa ibaba, sa **Mga color tool** (at sa seksyong **Kulay** ng library), nandoon ang mga color correction tool:

- **Mga adjustment ng kulay**: Exposure, Liwanag, Contrast, Saturation, Temperature, tint (berde o magenta), Hue, Shadows at Highlights.
- **White balance**: ituro ang kulay na dapat ay neutral gray, at itinatama ng programa ang color cast.
- **Mga curve**: tone curve ng buong video at kada channel (Pula, Berde at Asul).
- **Color wheels**: hiwalay na pag-adjust ng Shadows, ng mid-tones at ng Highlights.
- **3D LUT (.cube)**: naglalapat ng color table sa .cube format, na madalas gamitin para bigyan ng istilo ang video. Piliin ang Intensidad gamit ang slider.
- **HSL**: ina-adjust ang Hue, Saturation at Luminance ng bawat color range (Pula, Kahel, Dilaw, Berde, Cyan, Asul, Purple at Magenta) nang hindi ginagalaw ang iba, halimbawa asul lang ng langit. Hindi nagbabago ang mga gray, black at white.
- **HDR**: HDR look, na nagre-recover ng shadows at highlights at nagpapatingkad ng detalye. May Intensidad, Shadows, Highlights, Mga detalye at Vibrance.
- **Night vision**: pinapahusay ang mga video na kinunan sa gabi. Sa **Madilim**, pinapaliwanag ang mga anino at ibinabalik ang detalye nang hindi nasusunog ang mga ilaw; sa **Maliwanag**, binabawasan ang ingay at kinokontrol ang mga karatula at poste na sobrang liwanag. May uri ng eksena, intensidad, bawasan ang ingay at protektahan ang mga highlight.
- **Awtomatikong itama ang kulay** at **Mga paleta ng kulay**: sa tab na **Lokal na AI**, sa seksyong **Kulay**, sinusuri ng button na **Awtomatikong itama ang kulay** ang ilang frame ng clip at nagdaragdag ng effect na **Mga adjustment ng kulay** na may naitama nang exposure, contrast, color cast at saturation (walang AI model, sa computer na ito lang); kung balanse na ang kulay, walang binabago. Sa ibaba, ang mga **Mga paleta ng kulay** (Black and white, Cinema, Warm, Cool at iba pa) ay naglalapat ng istilo sa isang click. Nananatiling maaaring i-edit ang mga value sa tab na **Kulay**, at ibinabalik ng **I-undo** (Ctrl+Z) ang lahat.
- **Itugma ang kulay**: ginagawang kapareho ng isang clip ang kulay at contrast ng isa pa. Piliin ang clip at gamitin ang **Itugma ang kulay sa naunang clip** sa tab na **Lokal na AI**: ikinukumpara ng programa ang tatlong frame ng bawat clip at gumagawa ng effect, may gain at offset kada channel. I-adjust ang Intensidad para sa katamtamang antas.


![Tab na Lokal na AI, seksyong Kulay: Awtomatikong itama ang kulay, mga paleta ng kulay na isang click lang at Itugma ang kulay sa naunang clip.](imagens/en/ia-local-cor.jpg)

### Mga mask, tracking at stabilization

![Tab na Komposisyon, kasama ang mga mask, motion tracking at stabilization.](imagens/en/mascaras.jpg)

Nasa tab na **Komposisyon** ang mga feature na ito. Gumagana ang mga ito para sa mga video, larawan, text at graphic element.

- **Mga mask**: gumawa ng hugis gamit ang **+ Rectangle**, **+ Ellipse** o **+ Freehand** (mga punto, gamit ang Ctrl+click sa monitor). Pinuputol ng mask ang bahagi ng clip na nakikita. Puwede mong pagsamahin, ibawas o kunin ang intersection ng mga mask, i-invert ang mask, at pakinisin ang outline.
- **Matalinong brush**: sa **+ Matalinong brush**, ipasa ang brush sa anumang bagay sa monitor (isang tao, isang sumbrero, isang kotse) at agad na iginuguhit ng AI ang mask nito. Mag-click o mag-drag para isama; ang **Alt+click** o right-click ay nag-aalis ng naiwan sa labas. Ang **Enter** (o **Tanggapin**, sa bar sa ibabaw ng monitor) ay gumagawa ng mask, kinakansela ito ng **Esc** at binabawi ng **Backspace** ang huling punto. Ang nagawang mask ay karaniwang freehand mask: ayusin ang mga punto, ang pagpapakinis, ang pag-invert at ang shape key gaya ng sa iba. Ang frame na ginagamit ay ang nasa cursor, at ang paggalaw ng cursor ay kumakansela sa brush. Kung hindi pa naka-install ang modelo ng matalinong pagpili (SAM 2, mga 190 MB), ipinapakita mismo ng seksyon ang button na **I-install ang modelo ng matalinong pagpili**. Lahat ay tumatakbo sa computer na ito.
- **Sundan ang bagay sa video**: kapag napili ang isang freehand mask, sa **Sundan ang bagay sa video** piliin ang **Direksyon** (mula sa cursor hanggang sa dulo, hanggang sa simula, o buong clip) at ang **Mode** (Mabilis, Balanse o Tumpak) at i-click ang **Sundan ang bagay**. Sinusundan ng mask ang bagay at nagkakaroon ng mga shape key. Para itama, ayusin ang hugis sa isang frame at sundan muli mula roon. Kapag may graphics card, umaabot ito ng mga 0,2 s bawat prinosesong frame; sa processor, mga 2 s. Ipinapakita ng pagsunod ang tinatayang oras bago magsimula at kusang humihinto sa pagputol ng eksena (hindi na binabago ang mask mula roon). Kung mawala ang bagay sa isang pagputol ng eksena, humihinto roon ang pagsunod; ang **Ituloy sa susunod na shot** ay dinadala ang cursor sa unang frame ng susunod na shot at ino-on ang matalinong brush, na may punto na sa kinaroroonan ng bagay, para markahan mo ulit ang bagay at sundan mula roon. Ang tinatayang oras ay umaakma sa oras na nasukat sa huling pagsunod, hindi kasama ang pag-load ng modelo.
- **Gamitin ang bagay**: kapag napili ang isang mask, pinagsasama ng mga button na **Kulay sa bagay lang**, **I-blur ang background**, **Itim-at-puting background** at **Ihiwalay ang bagay** ang mask (mga opsyong Baligtarin at Color mask) at isang effect sa isang edit lang, at nananatiling may bisa sa buong video ang sinundang mask. Ang mga effect ng clip ay mananatiling may bisa sa loob lang (o sa labas lang) ng mask. May tatlo pang button: ang **Itama ang kulay ng bagay** ay sinusuri ang mga pixel lang ng bagay (kasunod ng animated na mask) at inilalapat ang color correction dito, sa isang click; ang **Bagay sa sariling layer** ay kinokopya ang bagay sa bagong track sa itaas ng clip, para ilipat, paikutin, palakihin o lagyan ng effect ito nang hindi ginagalaw ang background; at ang **Alisin ang bagay** ay pinupunan ang lugar ng mask, sa lahat ng frame ng clip, ng background na malamang na nasa likod nito (modelong MI-GAN, na ini-install ng button na lumalabas mismo roon; tumatakbo sa graphics card, mga 0,04 s bawat frame (sa processor, mga 0,5 s), at lumalabas ang tinatayang oras bago magsimula; kung matapos ang pagsunod ng mask bago ang dulo ng clip, nagbababala ang programa. Tinatanggap pa rin ang modelong LaMa, na mas mabagal at sa processor lang, kung naka-install na ito). Pinapalitan ng bagong video ang video ng clip, walang mask, at ibinabalik ng **I-undo** ang orihinal.
- **Color mask (mga epekto lang)**: kapag naka-check, hindi pinuputol ng mask ang clip; nililimitahan nito ang color correction at mga effect sa sarili nitong area (halimbawa, pagpapaliwanag lang ng mukha o pag-blur lang ng isang signboard). Ang pinakinis na gilid ng mask ang gumagawa ng transition.
- **Shape key**: gamit ang button na **◇ Shape key**, nagbabago ang hugis ng mask sa paglipas ng panahon.
- **Motion tracking**: markahan ang isang object sa monitor, i-click ang **Track**, at susundan ng programa ang object na iyon. Maaaring **Sundan** ng ibang clip ang galaw, gamit ang opsyon na **Sundan**. Gamitin ang **Bitawan** para i-off.
- **I-angkla sa mukha**: kapag may napiling text, larawan, hugis o sticker (sa track sa itaas ng isang video na may tao), piliin ang video, ang **punto ng mukha** (gitna ng mga mata, kaliwa o kanang mata, ilong, bibig, noo, baba o pisngi; ang kaliwa at kanan ay ayon sa nakikita mo sa screen) at i-click ang **I-angkla**. Isang beses sinusukat ng programa ang mukha, sa iyong computer, at sinusundan na ng elemento ang punto. Ayusin ang **X offset** at **Y**, ang **Pagpapakinis** at lagyan ng check ang **Sundan ang laki ng mukha** at **Sundan ang pagkiling ng ulo** kung gusto mo. Ipinapakita ng status line ang **May nakitang mukha** o **Walang mukha sa frame na ito**: kapag walang mukha, nananatili ang elemento nang 0,5 s sa huling posisyon at pagkatapos ay nawawala, at lumilitaw ulit kapag bumalik ang mukha. Ang pangunahing mukha lang ng frame ang sinusundan. Ang **Ulitin ang pagsusuri** ay sumusukat muli, ang **Bitawan** ay nag-o-off at binubura rin ng **I-clear ang pagsusuri** ang sukat ng video. Ginagamit nito ang modelo ng mga punto ng mukha (ang parehong ginagamit ng **Video › Retouch**); kung wala ito, lumalabas mismo sa tab ang button na **I-install ang modelo ng mga punto ng mukha**. Walang ipinapadala sa cloud.
- **Stabilization**: sinusukat ng **Suriin at patatagin** ang galaw ng camera at binabawi ang pagyanig. I-adjust ang **Softness** at ang **Magnification** ng imahe. Gamitin ang **Alisin ang stabilization** para i-undo.


![Matalinong brush sa monitor: lumalabas agad ang balangkas ng bagay, kasama ang bar ng Bawiin ang punto, Tanggapin at Kanselahin sa labas ng video.](imagens/en/mascaras-pincel.jpg)

![Tab na Komposisyon: Gamitin ang bagay (Kulay sa bagay lang, I-blur ang background, Itim-at-puting background, Ihiwalay ang bagay) at Sundan ang bagay sa video, na may direksyon, mode at tinatayang oras.](imagens/en/mascaras-acompanhar.jpg)

![Tab na Komposisyon, seksyong Mga mask: **+ Matalinong brush**, **+ Rectangle**, **+ Ellipse** at **+ Freehand**, ang mask sa listahan at ang mga button para mag-edit, gumawa ng shape key at mag-alis.](imagens/en/mascaras-formas.jpg)

![Tab na Komposisyon: pagsasama, pagsunod, pag-invert, color mask (mga epekto lang), malambot na outline, pagpapakinis ng gilid, pag-contract/pag-expand at opacity.](imagens/en/mascaras-ajustes.jpg)

![Tab na Komposisyon: Motion tracking, Sundan ang galaw at Stabilization.](imagens/en/rastreamento.jpg)

### Mga graphic element at hugis

![Seksyong Graphic Elements ng library, may mga hugis at sticker.](imagens/en/graficos.jpg)

Sa seksyong **Graphic Elements** ng library, i-double click ang isang hugis para ilagay ito sa cursor. Ang mga available na hugis ay: Rectangle, Rounded rectangle, Bilog, Linya, Arrow, Star, Hexagon, Speech bubble at Puso. Puwede mong i-adjust ang fill at kulay ng outline sa tab na **Komposisyon**.

Maaari ka ring mag-import ng vector graphic gamit ang button na **I-import ang SVG…**.

Sa **Mga sticker** may 14 na sariling drawing ng programa (bituin, puso, apoy, kidlat, maliit na korona, salamin na hugis puso, labi, speech at thought bubble, arrow, tandang padamdam, kislap, ulap at patak ng luha). Mag-click sa isang sticker para ipasok ito sa cursor nang 4 na segundo (pumapasok din ito sa library, sa kategoryang Mga sticker) at gamitin ang **I-angkla sa mukha o tracking…** para buksan ang tab na **Komposisyon** na napili ito at ikabit ito sa isang punto ng mukha o sa isang tracking.

Sa **Mga sticker** makikita ang mga sticker ng mga naka-install na pack. May kasama nang pack ang programa na **Basic**, na may 96 na sticker: pangkaraniwang gamit (mga arrow, bilog na pang-highlight, tama at mali, speech bubble, puso, bituin, emoji, button na Subscribe at Like, mga badge tulad ng New at Offer, at iba pa), geometric na hugis (bilog, parisukat, rectangle, tatsulok, rhombus, pentagon at hexagon), map pin na may tuktok na parisukat, bilog, hexagon, rhombus, bituin, puso o tatsulok, at pin ng mga point of interest sa lungsod (airport, bus station, tren at metro, ospital, pulis, bombero, paaralan, museo, parke, restawran, hotel, at iba pa). Hindi ito maaaring alisin, pero maaari itong i-export. I-click ang isa sa mga ito para ilagay ito sa cursor nang 3 segundo, na may 40% na laki (i-adjust sa tab na Video), sa isang free image track (o sa bagong track na tinawag na Mga sticker). Pumapasok din ang larawan sa library, sa kategoryang Mga sticker.

### Mga text at subtitle

![Seksyong Texts ng library at ang tab na Text ng napiling title.](imagens/en/textos.jpg)

### Magpasok ng text

Sa seksyong **Texts** ng library, i-double click ang isang template para ilagay ito sa cursor:

- **Plain text**: bold na text na may malambot na shadow.
- **Title**: malaking title sa gitna, may zoom na pagpasok.
- **Lower third**: pangalan at posisyon sa kaliwang ibabang sulok, may kahon at highlight bar.
- **Rolling credits**: listahan ng mga credit na umaakyat sa screen habang tumatakbo ang clip.
- **Subtitle**: subtitle sa subtitle track, may madilim na kahon sa ibaba ng frame.

Piliin ang text sa timeline para i-edit ito. Ang tab na **Text** ng properties ay may:

- **Nilalaman**: ang text. Pindutin ang Enter para mag-line break.
- **Font**: mga font ng Windows o mga font na idinagdag sa programa gamit ang **+ Font** (mga .ttf o .otf file).
- **Bold**, **Italic** at **Underline**.
- **Mga kulay** ng text, ng outline, ng background box at ng shadow. Gamitin ang format na #RRGGBB o #AARRGGBB para itakda ang kulay.
- **Alignment** at **Anchor point**.
- **In animation** at **Out animation**: halimbawa, fade, slide o zoom.

Ang position, scale, rotation at opacity ng text ay nasa tab na **Video**.

Para magamit muli ang isang handa nang text (istilo, animation at tagal), piliin ito at gamitin ang **I-save ang napiling teksto bilang title…** sa seksyong Texts (o sa context menu ng clip). Lalabas ito sa **Mga naka-save na title**; piliin ito at i-click ang **Ipasok ang naka-save na title** para ilagay ito sa cursor. Lumalabas sa parehong listahan ang mga title ng mga naka-install na pack.

### Mga subtitle

Ang mga subtitle ay mga text na may oras, na nakaayos sa subtitle track. Para gamitin ang mga ito:

- **Mga tool › I-import ang mga subtitle (SRT/VTT)…**: nagdadala ng handa nang subtitle file (SRT, VTT o ASS/SSA). Ang mga na-import na subtitle at ang mga ginawa ng AI ay pumapasok sa sarili nilang subtitle track, na ikaw mismo ang namamahala, nag-i-istilo, nag-a-align at nag-e-export nang hiwalay.
- **Mga tool › I-export ang mga subtitle (SRT/VTT)…**: sine-save ang mga subtitle ng proyekto bilang SRT, VTT o ASS file; sa pag-export ng video, ang subtitle file sa tabi nito ay maaari ring SubStation Alpha (.ass).
- **Mga tool › Subtitle editor**: nagbubukas ng window para tingnan at i-edit ang lahat ng subtitle. Puwedeng magdagdag, mag-alis, at mag-edit ng text at oras, pumunta sa isang partikular na subtitle, at i-shift ang lahat nang sabay-sabay, sa loob ng mga segundo.
- **Gumawa ng subtitle**: awtomatikong gumagawa ng subtitle mula sa pananalita. Tingnan ang seksyong Artificial intelligence.

Kapag ini-export ang video, puwede mong piliin kung magse-save ng subtitle file sa tabi ng video o iguguhit ang mga subtitle mismo sa video (burned-in na subtitle).

## Audio

### Audio mixer

Buksan ang mixer sa **Mga tool › Audio mixer** o sa button sa toolbar. Nagpapakita ito ng isang column para sa bawat audio track, na may:

- **Volume** (fader) at **Pan** (kaliwa at kanan). I-double click ang fader o ang pan para bumalik sa default.
- **M** (Mute): pinapatahimik ang track.
- **S** (Solo): ang mga track lang na may solo ang tumutugtog.
- Mga level meter na gumagalaw habang nagpe-playback.

### Tab ng Audio ng clip

![Tab ng Audio ng clip, na may waveform, volume at normalization.](imagens/en/aba-audio.jpg)

Pumili ng audio clip, o video na may tunog, at gamitin ang tab na **Audio**:

- **Waveform**: sa itaas ng tab makikita ang audio ng clip, kasama ang playhead ng timeline na nasa pula. I-click o i-drag dito para pumunta sa ibang bahagi ng audio; sumusunod ang playhead ng timeline at ang monitor.
- **Volume**: 100% ang orihinal na volume. Gamit ang button na ◇, gumagawa ka ng volume keyframe. Kaya posibleng pababain ang musika habang may nagsasalita, halimbawa.
- **Fade in** at **Fade out**: mga fade na 0 hanggang 10 segundo, para magsimula at matapos nang maayos ang tunog.
- **I-normalize ang loudness**: ina-adjust ang volume sa target na loudness (karaniwang EBU R128), nang hindi lumalampas sa ligtas na peak. Piliin ang **Target ng loudness** bago i-apply.
- **Alisin ang katahimikan**: pinuputol ang mga tahimik na bahagi ng clip. I-adjust ang **Threshold**, na siyang antas sa ibaba nito na ituturing na katahimikan, at ang **Pinakamababang tagal** ng katahimikan.
- **Mga beat**: kapag napili ang musika, ang **Markahan ang mga beat** ay naglalagay ng marker sa bawat beat, at ang **Hiwain ang mga video sa mga beat** ay hinahati ang mga video at image clip na tumutugtog kasabay nito sa bawat beat (para sa mga edit na sumusunod sa ritmo). I-adjust ang **Sensitivity**: mas mataas, mas maraming beat ang nahahanap.
- **Bawasan sa ilalim ng pagsasalita**: kapag napili ang musika, i-click ang **Bawasan sa ilalim ng pagsasalita** at ibababa ng programa ang volume nito sa mga bahaging may pagsasalita sa ibang track (narasyon, interview). Piliin ang **Reduction** (default na −12 dB) at ang **Transition** (tagal ng pagbaba at pagtaas). Ang resulta ay volume keyframes, na maaari mong i-adjust; binubura ng **Alisin ang ducking** ang animation na iyon. Kapag naka-install ang speech detection model, mas tumpak ang detection; kung wala, gumagamit ang programa ng antas ng tunog.
- **I-sync gamit ang audio**: kung nire-record mo ang parehong sandali gamit ang dalawang camera o may hiwalay na audio recorder, piliin ang dalawang clip at i-click ang **I-sync**. Ina-align ng programa ang dalawang tunog. Nananatiling nakapirmi ang clip sa pinakamataas na track, at ang isa ay inililipat.
- **Panatilihin ang pitch sa bilis**: kapag pinabilis o pinabagal ang clip, natural pa rin ang tono ng boses.

### Mga audio effect

![Mga audio effect sa tab na Audio, sa ibaba ng attenuation at ng sync.](imagens/en/efeitos-audio.jpg)

Sa parehong tab, sa **Magdagdag ng audio effect**, nandoon ang mga effect:

- **Equalizer**: bass, mids at treble, na may bass cut.
- **Compressor**: pinalalapit ang malalakas at mahihinang bahagi, na may threshold, ratio, attack, release at makeup gain.
- **Noise reduction**: pinapaliit ang hiss at tuloy-tuloy na ingay, tulad ng electric fan o aircon. May intensity at sensitivity.
- **Echo**: pag-uulit ng tunog na may delay.
- **Reverb**: ginagaya ang tunog ng isang kuwarto.
- **Telepono / radyo**: tunog ng lumang telepono o radyo.
- **Distortion**: saturation ng tunog.
- **Palitan ang boses**: mga handang boses (**Mababa**, **Mataas**, **Chipmunk**, **Monster** at **Robot**) o, sa **Custom**, ang **Pitch** sa semitones at ang lakas ng **Robot**. Hindi nagbabago ang bilis.

Ang mga effect ay ina-apply ayon sa pagkakasunod-sunod sa listahang **Mga inilapat na audio effect**.

## Artificial intelligence

![Tab na Lokal na AI ng properties, may Background at mga tao, Mga eksena at Kulay.](imagens/en/ia.jpg)

Ang mga feature ng artificial intelligence na inilarawan sa seksyong ito ay tumatakbo lamang sa iyong computer. Walang video, audio, larawan o teksto na ipinapadala sa internet. Ang AI sa cloud ay isang hiwalay na feature, opsyonal at naka-off bilang default: tingnan ang **Sentro ng AI (AI sa cloud)**, sa susunod na paksa.

Nasa tab na **Lokal na AI** ng properties ang mga feature, kapag pumili ka ng clip sa timeline. Ang mga lokal na modelo ay pinamamahalaan sa **Mga tool › Mga Lokal na Modelo ng AI**. Ang tab na **Remote na AI** (panel na Properties, sa kanan) ay para sa remote AI: pumili ng modelo mula sa mga naka-enable na provider (ang mga may key na), gamitin bilang input ang napiling clip sa timeline (ang buong file) at ang mga media ng tab na Aklatan, at ipadala. Humihingi ng pahintulot mo ang pagpapadala at lumalabas din ito sa Sentro ng Remote at Cloud AI (Mga gawain, Kasaysayan ng pagkonsumo, Aklatan). Sinusuri ang resulta sa loob ng monitor ng editor, gamit ang **Suriin sa monitor**, at dinadala ito sa proyekto ng **Ipasok sa timeline**.

### Kinakailangang mga model

Bawat feature ay gumagamit ng AI model. Kasama na sa programa ang model ng **Alisin ang background**. Ang iba ay kailangang i-install, minsan lang, gamit ang tool na **I-download ang mga modelo ng AI**. Kapag hindi naka-install ang model ng isang feature, naka-disable ang button at lalabas ang mensaheng "Hindi available — i-install ang modelo sa Tools › Mga AI Model.".

![Window na I-download ang mga modelo ng AI, kasama ang mga opsyonal na model.](imagens/en/modelos-ia.jpg)

| Feature | Model | Kailangang i-install | Pinoproseso sa |
|---|---|---|---|
| Alisin ang background | MODNet | Hindi, kasama na sa programa | CPU o GPU |
| I-compute ang mask sa background | MODNet | Hindi, kasama na sa programa | CPU o GPU |
| Track person | MODNet | Hindi, kasama na sa programa | CPU o GPU |
| Gumawa ng subtitle | Whisper large-v3 turbo | Oo, mga 550 MB | Processor lamang |
| I-isolate ang boses | GTCRN | Oo, mga 0,5 MB | Processor lamang |
| Bawasan ang ingay gamit ang AI | GTCRN | Oo, mga 0,5 MB | Processor lamang |
| Alisin ang mga segment na walang salita | Silero VAD 5 | Oo, mga 2,3 MB | Processor lamang |
| I-detect ang mga eksena | TransNetV2 | Oo, mga 31 MB | CPU o GPU |
| Pagandahin ang imahe | Swin2SR light 2× | Oo, mga 8 MB | CPU o GPU |
| Palakihin ang video 4× (mabilis) | Real-ESRGAN general | Oo, mga 2 MB | CPU o GPU |
| Palakihin ang video 4× (buo) | Real-ESRGAN RRDBNet | Oo, mga 64 MB | CPU o GPU (dedicated na card) |
| Palakihin ang video 4× (anime) | APISR | Oo, mga 6 MB | CPU o GPU |
| Retouch (beauty at makeup) at blur ng mga mukha | Face Mesh V2 | Oo, mga 5 MB | Processor lamang |
| Matalinong brush at pagsunod sa bagay | SAM 2.1 Tiny | Oo, mga 181 MB | CPU o GPU |
| Alisin ang bagay | MI-GAN (LaMa) | Oo, mga 27 MB (LaMa: 198 MB) | CPU o GPU |
| Virtual assistant (mga sagot sa natural na wika) | Phi-4-mini-instruct | Oo, mga 3,2 GB | CPU o GPU |

Gumagana pa rin ang scene detection kahit walang TransNetV2 model, dahil inihahambing nito ang mga frame ng video. Sa ganitong kaso, mas mababa ang katumpakan.

Ang speech recognition (subtitle) ay gumagamit ng Silero VAD para hanapin ang mga bahaging may salita. Kapag na-install ang Whisper, awtomatikong kasama ring ii-install ang Silero VAD.

> Ang mga model sa talahanayan ay kumukuha ng espasyo sa disk, at memorya rin kapag ginagamit. Halimbawa, ang Whisper ay nangangailangan ng mga 1,5 GB ng libreng memorya.

### Alisin ang background

![Tab na Artificial intelligence, na may Alisin ang background sa itaas.](imagens/en/remover-fundo.jpg)

Hinihiwalay ang tao sa background at ginagawang transparent ang background, o pinapalitan ito ng iba. Gamitin sa tab na **Lokal na AI**, gamit ang **Alisin ang background gamit ang AI**. Ang larawan sa itaas ng button ay nagpapakita ng resulta: ang taong naputol, sa ibabaw ng checkerboard na nagpapakita ng transparency.

- **Bagong background**: piliin ang **Transparent**, **Solid na kulay**, **Blur** o **Imahe o video mula sa library**. Sa huling opsyon, piliin ang file sa **Media ng background**.
- **Panatilihin**: iwanan ang tao (foreground) o ang background, para alisin ang tao.
- **Mga adjustment**: ang mask threshold, ang pag-contract o pag-expand ng gilid, ang edge smoothing at ang smoothing sa pagitan ng mga frame ay nasa tab na **Mga effect**, sa **Mga inilapat na effect**. Binabawasan ng smoothing sa pagitan ng mga frame ang pag-iling ng gilid mula sa isang frame patungo sa susunod.

Pangunahing sinanay ang model para sa mga portrait. Sa mga eksenang may bagay na kahawig ng tao, maaaring manatili ang ilang bahagi ng background.

Gamitin ang **I-compute ang mask sa background** para iproseso muna ang buong clip. Kaya mas mabilis ang playback at export. Naka-save ang resulta sa cache.

Gamitin ang **Track person gamit ang AI** para gumawa ng tracking ng tao. Pagkatapos, sa tab na **Komposisyon**, maaari mong i-link dito ang mga text o graphic element.

### Gumawa ng subtitle

![Tab na Lokal na AI, seksyong Awtomatikong subtitle: ang wika ng pananalita at ang button na Gumawa ng subtitle.](imagens/en/ia-local-legendas.jpg)

Gumagawa ng subtitle nang awtomatiko mula sa pananalita ng clip.

1. Piliin ang clip at pumunta sa tab na **Lokal na AI**.
2. Sa **Wika ng pananalita**, piliin ang Portuges, Ingles, Espanyol, Pranses, Aleman o ang awtomatikong wika. Nakalagay na sa listahan ang wika ng napiling interface.
3. I-click ang **Gumawa ng subtitle gamit ang AI**.
4. Lalabas ang mga subtitle sa subtitle track. Suriin ang mga ito sa **Subtitle editor**.

Tumatakbo ang recognition sa processor, at umaabot ng mga 4 na minuto para sa 10 minutong video. Subaybayan ang progreso sa progress bar ng tab.

### I-isolate ang boses at bawasan ang ingay

![Tab na Lokal na AI, seksyong Boses: i-mute ang orihinal na audio, i-isolate ang boses at bawasan ang ingay, kasama ang lakas.](imagens/en/ia-local-isolar-voz.jpg)

- **I-isolate ang boses gamit ang AI**: hinihiwalay ang boses sa paligid. Gumagawa ang programa ng dalawang bagong track, isa para sa boses at isa para sa paligid.
- **Bawasan ang ingay gamit ang AI**: binabawasan ang background noise, ayon sa napiling **Lakas ng pagbabawas ng ingay**. Kapaki-pakinabang para sa mga recording na may hiss o hum.
- **Pahusayin ang boses**: nagdaragdag sa stack ng audio clip ng noise reduction, equalizer (bass cut at presence) at compressor, na naka-calibrate na. Ina-adjust agad ng mga control na **Linaw** at **Lalim** (0 hanggang 100) ang mga effect habang nagpe-playback. Walang audio file na isinusulat muli, at nananatiling maaaring i-edit ang mga effect sa tab na **Mga effect**; ang **Alisin ang pagpapahusay** ay inaalis silang lahat nang sabay-sabay.
- **Mga handang senaryo**: **Vlog sa labas** (mas maraming noise reduction at bass cut, para sa hangin at trapiko), **Panayam ng grupo** (mas pantay na mga boses, walang reverb), **Voice-over sa loob ng bahay** (buo at maalab na boses, may maikling reverb) at **Boses na may background music**. Pinipili lang ng bawat senaryo ang mga value ng **Linaw**, **Lalim** at **Pagpapaganda**; pagkatapos ay ayusin mo ayon sa gusto mo. Sa **Boses na may background music**, hinahanap din ng programa ang pananalita sa voice clip (speech detection model) at ibinababa ang musikang sabay na tumutugtog, sa ibang audio track, sa mga bahaging may pananalita, gaya ng sa **Bawasan sa ilalim ng pagsasalita**. Kapag walang musika o walang modelo, ang boses lang ang inaayos at nagbababala ang programa.
- **Pag-calibrate at AI sa mga senaryo**: kapag naka-on ang **I-calibrate ayon sa audio ng clip**, sinusukat ng programa ang orihinal na tunog (background noise, dagundong ng bass tulad ng hangin at trapiko, tono ng boses, pagbabago ng lakas at reverb ng kuwarto) at inaayos ang **Linaw**, **Lalim** at **Pagpapaganda** ayon sa mga sukat na ito, sa halip na gumamit ng mga nakapirming value; kapag walang malinaw na pananalita, ginagamit ang mga value ng senaryo. Kapag naka-on ang **Bawasan ang ingay gamit ang AI bago**, isang beses na dumadaan ang audio sa AI noise reduction (GTCRN), sa bagong track (naka-mute ang orihinal kung naka-check ang kahong I-mute ang orihinal na audio), at ang mga real-time effect ay napupunta sa bagong audio, nang wala ang karaniwang noise reduction. Sa **Boses na may background music**, kung magkahalo ang musika sa iisang track, hinihiwalay ng programa ang boses at paligid gamit ang parehong modelo, inaayos ang boses at ibinababa ang paligid sa mga bahaging may pananalita. Nangangailangan ito ng voice enhancement model; ibinabalik ng **I-undo** (Ctrl+Z) ang bawat hakbang.
- **Pagandahin ang boses**: nagbibigay ng init, ningning at maikling reverb sa boses, real time din, gamit ang control na **Pagpapaganda** (0 hanggang 100) at ang button na **Alisin ang pagpapaganda**. Ang AI noise reduction (GTCRN) ay nananatiling isang hakbang na nagpoproseso sa bahagi at isang beses lang inilalapat; ang pagpapahusay at pagpapaganda ay mga real-time effect.

Isinasagawa ang mga operasyong ito gamit ang audio ng clip, ayon sa pagtunog nito sa timeline. Pinipigilan ng opsyong **I-mute ang orihinal na audio** na marinig ang lumang tunog kasabay ng bago.


![Tab na Lokal na AI: Boses, Pahusayin ang boses (mga handang senaryo, linaw at lalim) at Pagandahin ang boses.](imagens/en/ia-local-voz.jpg)

### Alisin ang mga segment na walang salita

Hinahanap ang mga bahaging walang pagsasalita at inaalis sa clip. Gamitin ang **Pinakamaikling pause** para itakda ang pinakamababang tagal ng pause na puputulin, at pagkatapos i-click ang **Alisin ang mga segment na walang salita gamit ang AI**. Kailangan ng feature na ito ang naka-install na Silero VAD model; kung wala, hindi available ang button. Para magputol ng katahimikan nang walang AI, gamitin ang tab na **Audio** (**Alisin ang katahimikan**).

### I-detect ang mga eksena

Hinahanap ang mga pagbabago ng eksena ng video at gumagawa ng marker sa bawat isa.

1. Piliin ang clip at pumunta sa tab na **Lokal na AI**.
2. I-adjust ang **Sensitivity** ng mga eksena. Kapag mas mataas, mas maraming eksena ang nahahanap.
3. Lagyan ng check ang **Hatiin ang klip sa bawat eksena** kung gusto mong hatiin ang clip sa bawat eksena.
4. I-click ang **I-detect ang mga eksena**.

### Pagandahin ang imahe

Pinalalaki ang isang larawan nang 2× sa pamamagitan ng muling paggawa ng mga detalye. Piliin ang imahe, pumunta sa tab na **Lokal na AI** at i-click ang **Pagandahin ang imahe gamit ang AI**. Kung hindi pa naka-install ang modelo, lalabas mismo sa tab ang button na **I-install ang modelo ng pagpapahusay**. Gagamitin na ng clip ang bagong imahe. Para bumalik sa orihinal, gamitin ang **I-undo**. Kapag walang modelong Swin2SR, gumagamit ang function ng isa sa mga modelo ng pagpapalaki ng video na naka-install na (Real-ESRGAN o APISR): ang mga larawang hanggang 2 megapixel ay lumalabas na 4× na mas malaki at ang mas malalaki ay 2×.

Pinalalaki ang bahagi ng video clip nang 4× sa pamamagitan ng muling paggawa ng mga detalye, at gumagawa ng bagong video (kasama ang orihinal na audio) na gagamitin na ng clip; para bumalik sa orihinal, gamitin ang **I-undo**. Piliin ang clip, pumunta sa tab na **Lokal na AI**, seksyong **Palakihin ang video (4×)**, piliin ang modelo at i-click ang **Palakihin ang video**. Sinusuri ng aplikasyon ang iyong computer (graphics card, memorya) at ipinapahiwatig ang pinakaangkop na modelo, may tinatayang oras: ang **Real-ESRGAN mabilis** ay para sa mga karaniwang video at computer na walang dedicated na card; ang **Real-ESRGAN buo** ang nagbibigay ng pinakamahusay na fidelity sa mga totoong video, pero nangangailangan ng dedicated na graphics card; ang **APISR** ay para sa anime at mga drawing. Ang opsyong **Limitahan sa 4K** ay binabawasan ang resulta sa 3840 × 2160 kapag lalampas dito ang 4×. Tumatakbo ang trabaho sa computer na ito, frame por frame, at maaaring kanselahin.


![Tab na Lokal na AI: Palakihin ang video (4×), may rekomendasyon ng modelo para sa computer, ang tinatayang oras at ang button para i-install ang modelo.](imagens/en/ia-local-ampliar.jpg)

### Kanselahin ang processing

Habang tumatakbo ang isang AI feature, lalabas ang progress bar. I-click ang **Kanselahin ang AI processing** para ihinto ito.

### Virtual assistant

Sumasagot sa mga tanong tungkol sa programa at sa pag-edit ng video batay sa manwal na ito, sa wika ng programa at nang walang internet. Buksan sa **Tulong › Virtual assistant** (Shift+F1): lalabas ang panel sa kanan ng editor. I-type ang tanong at pindutin ang Enter (Shift+Enter para sa bagong linya); kung walang usapan, nagmumungkahi ang panel ng ilang tanong. Bumubukas din ang assistant sa loob ng Sentro ng AI, sa pamamagitan ng button na **Virtual assistant**.

![Virtual assistant na sumasagot sa isang tanong, na may ipinakitang seksyon ng manwal.](imagens/en/assistente.jpg)

- Bukod sa manwal, alam ng assistant ang **mga AI ng editor**: ang mga provider, ang mga modelo, kung ano ang ginagawa ng bawat isa, ang mga presyo at ang mga parameter ng **Sentro ng AI**, at ang **mga lokal na AI** (kung ano ang pinapagana ng bawat modelo, laki, lisensya at paggamit). Magtanong, halimbawa, ng "aling modelo ang gumagawa ng video mula sa teksto at magkano ito sa bawat provider?", "aling lokal na AI ang nagbabawas ng ingay ng boses?" o "lokal na AI o AI sa cloud: alin ang pipiliin?". Galing ang mga halaga sa katalogong ginagamit, kasama ang petsa ng pag-verify; hindi nag-iimbento ang assistant ng presyong wala sa katalogo.
- Kapag naka-install ang language model na **Phi-4-mini**, sumusulat ang assistant ng maikling sagot gamit lamang ang mga bahagi ng manwal na nahanap nito, at ipinapakita ang **Pinagmulan sa manual**: i-click ito para buksan ang manwal sa seksyong iyon. Hihinto ang sagot kapag pinindot ang stop button.
- Kung walang model, ipinapakita ng assistant ang mga seksyon ng manwal na tumatalakay sa paksa, na may kaunting bahagi ng bawat isa at button na **Buksan sa manual**. Ang banner sa itaas ng panel ang nag-i-install ng model (mga 3,2 GB, dina-download nang isang beses mula sa mga opisyal na pinagmulan) nang hindi lumalabas sa editor; itinatago ng **Hindi muna** ang banner.
- Gumagamit ang model ng graphics card kapag ang **AI device** ay **GPU (DirectML)** (sa **Mga setting › Performance**), o ng processor. Ang unang tanong ay tumatagal ng ilang segundo pa, dahil ina-load ang model; kapag isinara ang panel, lalabas ito sa memorya.
- Binubura ng **Bagong usapan** ang usapan. Maaaring may mali ang mga sagot: tingnan sa nakasaad na seksyon.

## Sentro ng AI (AI sa cloud)

Pinagsasama ng **Sentro ng Remote at Cloud AI** sa iisang lugar ang AI na tumatakbo sa iyong computer at ang AI sa cloud. Buksan ito sa **Mga tool › Sentro ng Remote at Cloud AI**. Ang AI sa cloud ay **opsyonal at naka-off**: habang hindi mo ito binubuksan, walang lumalabas sa iyong computer, at gumagana nang normal ang editor at lahat ng feature ng AI na inilarawan sa itaas, kahit walang internet. Ang button na **Virtual assistant**, sa kanang sulok ng hanay ng mga tab ng Sentro, ay nagbubukas ng assistant sa panel sa kanan, sa ibabaw ng nilalaman; sumasagot ito batay sa manwal at sa katalogo ng mga AI.

![Pangkalahatang-ideya ng Sentro ng Remote at Cloud AI, na may provider, ang gastos ng buwan at mga mabilisang aksyon.](imagens/en/central-visao-geral.jpg)

May siyam na seksyon ang Sentro, sa mga tab sa itaas: **Pangkalahatang-ideya**, **Aklatan**, **Mga provider**, **Katalogo ng modelo**, **Pampaghambing**, **Simulator ng gastos**, **Kasaysayan ng pagkonsumo**, **Mga gawain** at **Mga Setting ng AI**. Ibinabalik ka ng button na **Bumalik sa editor** sa window ng pag-edit. Ipinapaliwanag ng mga susunod na subseksyon ang bawat bahagi; para sa hakbang-hakbang na kumpletong halimbawa, tingnan ang **Halimbawa: video at larawan gamit ang remote AI**.

- **Ano ang cloud.** Nag-aalok ang mga provider tulad ng OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, Magnific, HeyGen, Kie.ai at ElevenLabs ng mga model na gumagawa ng larawan, video at boses, o sumusulat ng teksto. Para magamit ang mga ito, kailangan mo ng API account **ng mismong provider**, na may hiwalay na singil: ang mga subscription sa consumer app (gaya ng ChatGPT Plus o Claude Pro) ay hindi nagbibigay ng access sa mga API.
- **Pangkalahatang-ideya.** Ipinapakita kung naka-on o naka-off ang cloud (**I-on o i-off ang cloud**), ilang provider ang nakakonekta at ilang access ang handa na, ang gastos ng buwan kumpara sa limitasyon, at ang **Mabilisang aksyon**: **Gumawa ng video**, **Gumawa ng larawan**, **Gumawa ng script** at **Narration (TTS)**. Isinasara ang kahon ng impormasyon sa itaas gamit ang **✕** at hindi na ito lilitaw ulit. Hangga't wala pang naibibigay na API key, naka-disable ang mga mabilisang aksyon, ang **Pampaghambing** at ang **Simulator ng gastos** (ipinapaliwanag ito ng hint na "Walang naka-enable na provider").
- **Pag-off.** I-off ang pangkalahatang key para harangin ang lahat, o i-disable ang isang provider. Hindi binubura ng pagbura sa lokal na kasaysayan ang anumang itinabi ng provider: tingnan ang patakaran nito.

### Mga provider, katalogo, pampaghambing at simulator

![Seksyong Mga provider, na may API key, balanse at estado ng bawat provider.](imagens/en/central-provedores.jpg)

Sa **Mga provider**, piliin ang provider, i-paste ang API key sa **I-paste ang API key** at i-click ang **I-save ang key**: sinusubukan ng programa ang key sa provider at ino-on ang cloud at ang provider na iyon (maaari mong i-off ang mga ito anumang oras). Nakaimbak ang key sa credential vault ng sistema (Credential Manager sa Windows, Secret Service sa Linux), hindi kailanman sa config o project file. Kung walang vault ang sistema, hindi magagamit ang AI sa cloud; walang magbabago sa iba pang bahagi ng programa. Binubura ng **Alisin ang key** ang key sa vault. Ipinapakita ng bawat provider ang tekstong **Handa nang gamitin** kasama ang totoong balanse ng account kapag nagbibigay ng isa ang provider (sa dolyar, credit o character, depende sa provider) o ang halagang kasya pa sa iyong mga limitasyon sa gastos.

Tatlong provider ang idinagdag: **Alibaba** (Model Studio, kasama ang mga modelong Wan 3.0, Wan 2.7 at Wan 2.6), **BytePlus** (ModelArk, kasama ang Seedance 2.5, 2.0 at 1.0) at **Vidu** (Vidu Q3 Pro, Q3 Turbo at Q3 Pro Fast). Pinaghihiwalay ng **Alibaba** ang mga resource ayon sa rehiyon, at ang API key, ang naka-enable na modelo at ang address ay dapat pare-parehong mula sa iisang rehiyon. Kaya ang card ng Alibaba, sa **Mga provider**, ay may tagapamahala ng mga rehiyon: piliin ang **Rehiyon** (Singapore, Beijing, Virginia, Tokyo, Frankfurt o Hong Kong), ilagay ang **Workspace ID** at ang **API key** at i-click ang **I-save at i-validate**. Kusang binubuo ng programa ang tamang address ng rehiyon (hindi ka magta-type ng address), ipinapakita ang mga modelong available doon, vina-validate ang koneksyon at sine-save ang key sa vault ng sistema lang, isa bawat rehiyon. Posibleng mag-configure ng higit sa isang rehiyon; kapag nagpadala ng kahilingan, piliin kung alin sa mga ito ang gagamitin. Ang mga button na **?** sa tabi ng **Rehiyon**, **Workspace ID** at **API key** ay nagpapaliwanag sa bawat identifier at kung saan ito makikita sa console ng provider. Ang mga presyo ng Vidu at BytePlus ay mga pagtatantyang kinonvert mula sa mga opisyal na talahanayan at lumalabas na naghihintay ng validation hanggang masuri ang mga ito gamit ang totoong key. Hint tungkol sa Alibaba: ang **Workspace ID** ay ang unang bahagi ng **API Host** na ipinapakita ng console sa Workspace Management (sa address na `meu-workspace.ap-southeast-1.maas.aliyuncs.com`, ito ay `meu-workspace`); kung mas gusto mo, i-paste ang buong API Host sa field. Huwag gamitin ang **AccessKey ID** (nagsisimula sa `LTAI`), na ibang credential. Gumagawa na rin ngayon ang **BytePlus** ng **mga larawan** (Seedream 5.5, 5.0 Pro, 5.0 Flash, 5.0 Lite, 4.5 at 4.0) at **audio** (Seed-Audio 1.5: text to audio, reference audio o larawan at paghihiwalay ng mga track; sa paghihiwalay, lahat ng track ay pumapasok sa library ng proyekto). Nag-aalok na rin ang **Vidu** ng video na Q4 Preview, Q3, Q2, Q1 at 2.0 (kabilang ang may reference na larawan), **mga larawan** (Q2 at Q1) at **audio** (Audio 1.0, text to audio at mga sound effect na may timing). Kapag **Kinansela** ang isang gawaing hindi kayang kanselahin ng provider, patuloy na susubaybayan ito ng aplikasyon at dina-download ang resulta kapag natapos (maaaring singilin ang gawain); ang pangalawang click sa **Kanselahin** ay humihinto sa paghihintay. **Paano gamitin ang Vidu:** ang API ng Vidu ay hiwalay na produkto, na sinisingil sa **mga credit** na binibili sa mga package sa site ng platform (platform.vidu.com); ang subscription sa site o sa karaniwang app ng Vidu ay hindi nagbibigay ng mga credit sa API. Gumawa ng account, bumuo ng **API key** sa console, bumili ng mga credit at i-paste ang key sa card ng Vidu, sa **Mga provider**. Bawat paggawa ay gumagastos ng mga credit ng account, at ipinapakita ng aplikasyon ang pagtatantya bago magpadala. Ang mga presyo ng aplikasyon ay mga pagtatantyang naghihintay ng validation (1 credit ay katumbas ng US$ 0,005 sa opisyal na talahanayan; maaaring mas mura bawat credit ang mga package). Kapag walang credit ang account, hindi isinasagawa ang paggawa.

![Katalogo ng modelo, na may mga filter, ang listahan ng mga modelo at ang form ng napiling modelo.](imagens/en/central-catalogo.jpg)

Ipinapakita ng **Katalogo ng modelo** ang bawat modelo nang isang beses, kasama ang mga provider na nag-aalok nito, ang mga presyo ng bawat isa at ang mga kakayahan ng bawat access. Gamitin ang **Mga filter** (**Provider**, **Uri ng nilalaman** at **Ano ang ginagawa ng modelo**), ang paghahanap na **Maghanap ng modelo, kakayahan o paglalarawan…**, ang filter na **Ipakita** (lahat, naka-enable o hindi naka-enable) at **Pag-uri-uriin ayon sa**; ibinabalik ka ng **I-clear ang mga filter** sa simula. Ipinapakita ng bawat modelo kung ito ay **Naka-enable** o **Hindi naka-enable**. Ang access na hindi pa napapatunayan gamit ang totoong key ay lumalabas bilang naghihintay ng validation; magagamit ito sa sandaling magkaroon ng key ang provider, pero maaaring mabigo ang pagpapadala, at binabalaan ka ng programa tungkol dito bago ka pumayag. Kapag pumili ka ng modelo, ipinapakita ng form sa tabi ang mga field nito (prompt, aspect ratio, tagal, mga reference file…), kasama ang button na **?** na nagpapaliwanag sa bawat field at sa mga limitasyong sinusuri ng programa bago ang pagpapadala. Para alisin ang isang modelo sa mga listahang pinipilian (**Malayong AI** sa editor at **I-animate ang larawang ito**) nang hindi ito binubura sa catalog, buksan ang modelo at i-click ang **Itago ang modelong ito sa mga listahan**. Para makita itong muli, piliin ang **Nakatago** sa filter na **Ipakita** at i-click ang **Ipakita ang modelong ito sa mga listahan**.

![Pampaghambing ng presyo, na may pinakamababang presyo sa mga provider ng iisang modelo.](imagens/en/central-comparador.jpg)

Pinagtatabi ng **Pampaghambing ng presyo** ang mga provider na nag-aalok ng parehong modelo at itinatampok ang **Pinakamababang presyo**. Tinatantiya ng **Simulator ng gastos** ang isang operasyon bago ka magpadala: piliin ang modelo, ang **Dami** (segundo ng video, larawan, character…) at ang bilang ng **× pagpapatakbo**, at tingnan ang tinatayang gastos, kasama ang gastos ng buwan. Walang ipinapadala sa mga screen na ito. Mga pagtatantya lang ang mga halaga; galing sa provider ang singil at maaari itong mag-iba.

![Simulator ng gastos, na may pagtatantya ng isang paggawa ng video.](imagens/en/central-simulador.jpg)

### Magpadala ng kahilingan at ang pahintulot

Piliin ang modelo sa **Katalogo ng modelo**, punan ang form at i-click ang magpadala. **Pahintulot sa bawat pagpapadala:** bago magpadala ng kahit ano, nagpapakita ang programa ng window na may provider at ang address ng destinasyon, ang modelo, ang mga file at ang tekstong ipapadala, ang layunin, ang tinatayang gastos at ang nalalaman tungkol sa pagtatabi ng data. Ang **Ipadala** lang ang nagbibigay ng pahintulot, at ang pahintulot ay para lang sa pagpapadalang iyon: kung magbago ang file, modelo o layunin, magtatanong ulit ang programa. Walang awtomatikong pagpapadala at walang tahimik na pagpapalit ng lokal na AI sa cloud.

![Window ng pahintulot, na may provider, modelo, ang tekstong ipapadala at ang tinatayang gastos.](imagens/en/central-consentimento.jpg)

- **Mga input file.** Tumatanggap ang ilang model ng mga reference na larawan, video o audio. Sa form ng model, ang **Pumili ng file…** ay nagbubukas ng file picker ng sistema at ang **Mula sa library** ay naglilista ng mga media ng nakabukas na proyekto. Sinusuri ng programa ang extension, ang uri at ang nilalaman (tinatanggihan ang file na pinalitan lang ng pangalan) at ipinapakita, sa window ng pahintulot, ang pangalan, uri at laki lang ng bawat file, hindi kailanman ang folder. Iniingatan ng ilang provider ang ipinadalang file sa iyong account hanggang mabura ito: binubura ito ng programa kapag natapos ang gawain at, kung walang koneksyon sa sandaling iyon, sinusubukan ulit pagkatapos. Habang naroon ito, kumakain ang file ng espasyo ng iyong account sa provider.
- **Budget.** Sa **Mga Setting ng AI**, magtakda ng limitasyon sa gastos bawat operasyon, bawat araw at bawat buwan. Hinaharangan ng programa ang pagpapadalang lalampas sa limitasyon at, bilang default, pati ang pagpapadalang hindi alam ang presyo (**Harangan ang pagpapadala kapag hindi alam ang presyo**). Ipinapakita ng **Kasaysayan ng pagkonsumo** ang tinantiyang gastos at ang iniulat ng provider.

![Mga Setting ng AI, na may pangkalahatang key ng cloud at ang mga limitasyon sa gastos.](imagens/en/central-configuracoes.jpg)

### Mga gawain, Aklatan at Kasaysayan ng pagkonsumo

Karaniwang inaabot ng ilang minuto ang paggawa ng video at larawan. Sa **Mga gawain**, masusubaybayan mo ang estado ng bawat kahilingan (tumatakbo, natapos, pumalya) at, kung pinapayagan ng provider, makakansela mo ito. Kapag walang cancellation ang provider, sinasabi ng programa na ang pagsubaybay lang ang tumigil at na maaari pa ring tapusin at singilin ng provider. Kung maputol ang koneksyon sa gitna ng pagpapadala, mananatiling hindi tiyak ang gawain at **hindi ito kusang ipinapadala ulit**, para hindi ka magbayad nang dalawang beses: tingnan ang estado bago subukan ulit. Sandali lang itinatabi ng mga provider ang mga resulta; kunin ang file pagkatapos na pagkatapos matapos ang gawain. Ipinapakita ng tab ang mga gawain sa nakalipas na 48 oras; ang mga natapos nang mas matagal ay inaalis sa kasaysayan ng mga gawain (nananatili ang naitalang pagkonsumo at ang mga file ng Aklatan). Kino-consult ng **I-refresh** ang mga provider, inaalis ng **I-clear ang mga natapos** at **Linisin ang pumalya** sa kasaysayan ang mga gawaing natapos o pumalya (may kumpirmasyon), at binubura ng **I-delete ang napili** (Delete) ang mga napiling gawain.

![Mga gawain sa cloud, na may natapos na video at larawan, isang tumatakbong gawain at isang pumalya.](imagens/en/central-tarefas.jpg)

- **Resulta.** Ipinapakita ng bawat natapos na gawain, sa ilalim ng gastos, ang uri at pangalan ng nagawang file. Dina-download ng **Ipasok sa linya ng mga gawain** ang file, sinusuri ang uri at laki nito at inilalagay ito sa **Viewer ng pagsubok**, sa tabi ng listahan: isang monitor at isang linya ng mga gawain (kapareho ng timeline ng editor) ng pansamantalang proyekto, para lang sa pahina, na hindi ginagalaw ang bukas na proyekto at nawawala kapag umalis ka sa pahina. Gamitin ito para makita at marinig ang ginawa ng AI bago magpasya. Ini-import ng **Ipasok sa timeline** ang file sa library ng proyekto, sa kategoryang **AI (cloud)** (itinatabi ng proyekto kung saan ito galing, pero hindi ang teksto ng kahilingan), at inilalagay ito sa cursor, sa libre at hindi naka-lock na track (o sa bagong track); binabawi ito ng **I-undo**. Magkatabi at magkapareho ang laki ng **Kanselahin** at **Delete**.
- **Aklatan.** Kapag natapos ang isang gawain, kusang dina-download ng aplikasyon ang resulta, nang isang beses lang, sa folder na **Library**, sa loob ng naka-configure na folder ng mga proyekto (palaging ito ang pangalan ng folder, sa anumang wika), sa isang subfolder bawat provider, na ginagawa ng aplikasyon kung wala pa. Ang pangalan ng file ay "petsa oras modelo uri pangalang natanggap mula sa provider", na ang petsa ay walang slash o colon. Pinagsasaluhan ng lahat ng proyekto ang Aklatan. Inililista ng seksyong **Aklatan** (kasunod agad ng Pangkalahatang-ideya) ang mga resulta na may thumbnail sa kaliwa, mga filter ng petsa, provider at **Uri** (ipinapakita ng bawat opsyon kung ilang resulta ang mayroon), at ang bawat hilera ay may **Delete** (binubura ang file sa computer), **Ipasok sa linya ng aklatan** (ipinapakita sa viewer ng Aklatan, na may sariling linya, hiwalay sa seksyong Mga gawain, nang hindi ginagalaw ang proyekto) at **Ipasok sa timeline** (ini-import sa bukas na proyekto at inilalagay sa dulo ng sequence).

![Aklatan ng mga resulta ng mga AI, na may mga thumbnail, mga filter at ang mga button ng bawat resulta.](imagens/en/central-biblioteca.jpg)

Inililista ng **Kasaysayan ng pagkonsumo** ang bawat operasyon na may petsa at oras, ang modelo, ang provider, ang uri at ang file, at ang halaga kasama ang pinagmulan nito (tinatantiya o iniulat ng provider). Piliin ang panahon sa **Mula** at **Hanggang** (napili na ang kasalukuyang buwan) at ang provider; lumilitaw sa itaas ng listahan ang **Kabuuan ng panahon** at ang pagkonsumo ng bawat provider.

![Kasaysayan ng pagkonsumo, na may mga filter, ang kabuuan ng panahon at ang listahan ng mga operasyon.](imagens/en/central-historico.jpg)

### Remote AI sa editor

Ang tab na **Remote na AI** ng panel na Properties (sa kanan) ay nagpapadala ng mga kahilingan sa mga remote AI nang hindi umaalis sa pag-edit. Pumili ng modelo mula sa mga modelo ng mga naka-enable na provider, gamitin bilang input ang napiling clip sa timeline (ang buong file) o mga media mula sa tab na Aklatan, isulat ang kahilingan at ipadala. Humihingi ng iyong pahintulot ang pagpapadala at lumalabas din ito sa Sentro (Mga gawain, Kasaysayan ng pagkonsumo at Aklatan). Kapag natapos ang gawain, dina-download ang resulta, kusang pumapasok sa library ng proyekto at inilalagay sa timeline, at sinasabi ito ng editor; ipinapakita ng **Suriin sa monitor** ang resulta sa monitor, at dinadala ito ng **Ipasok sa timeline** sa proyekto. Binabawi ng **I-undo** ang pagpasok.

**I-animate ang larawang ito.** Sa itaas ng tab na **Remote na AI**, ang card na **I-animate ang larawang ito** ay ginagawang maikling video ang isang clip ng **larawan** sa timeline. Piliin ang clip, piliin ang **Modelo ng AI** (ang lumalabas lang ay ang mga modelong nag-a-animate ng larawan at ang provider ay may key na; sa mga provider na ayon sa rehiyon, gaya ng Alibaba, piliin din ang **Rehiyon**), isulat, kung gusto mo, kung paano dapat gumalaw ang larawan, at i-adjust ang **Tagal** at ang **Resolution** sa loob ng mga limitasyon ng modelo. Ipinapakita ng screen ang tinatayang gastos (o **Hindi kumpirmado ang presyo**, kapag walang presyo ang katalogo) at nagbababala kung saan ipapadala ang larawan.

- Magaganap lang ang pagpapadala pagkatapos mong kumpirmahin sa dialog, na nagpapakita ng provider, modelo, destinasyon, tinatayang gastos, tagal at resolution, at nagbababala na ipapadala ang larawan sa cloud. Kung walang kumpirmasyon, walang lalabas sa computer. Kapag naka-off ang cloud o walang key, naka-disable ang button at sinasabi ng screen ang dahilan at dinadala ka sa **Mga provider**.
- Nagpapatuloy ang gawain kahit isara mo ang aplikasyon: kapag binuksan muli, lilitaw ulit ito sa **Mga Animation**, kung saan puwede mong **Suriin ngayon**, **I-import ang video** o **Itapon**. Walang key o signed address na itinatabi sa proyekto.
- Pumapasok ang nagawang video bilang **bagong media** ng library (na naitala ang pinagmulan) at, kung naka-check ang opsyon, sa timeline kasunod agad ng orihinal na clip. Hindi binabago ang orihinal na larawan. Ang **Kanselahin o itigil ang paghihintay** ay nagka-cancel sa provider kapag pinapayagan nito; kapag hindi, humihinto lang ang pagsubaybay, at maaari pa ring tapusin at singilin ng provider.
- Mga larawan lang ang maaaring i-animate dito. Para i-animate ang frame ng isang video, i-export ang frame bilang larawan at i-import ito.

![Tab na Remote na AI ng properties, na may napiling modelo ng video at ang kahilingan.](imagens/en/ia-remota-editor.jpg)

### Halimbawa: video at larawan gamit ang remote AI

Gumagamit ang halimbawang ito ng dalawang modelo mula sa magkaibang provider. Bago magsimula, i-on ang cloud at i-save ang API key ng bawat provider, ayon sa paglalarawan sa **Mga provider, katalogo, pampaghambing at simulator**.

1. **Video na 4 na segundo na may dalawang taong naglalakad sa dalampasigan (Seedance 2.0 Mini).** Sa **Katalogo ng modelo**, piliin ang **Seedance 2.0 Mini** at isang provider na may key (halimbawa, ang pinakamababa ang presyo sa **Pampaghambing**). Isulat ang kahilingan (halimbawa, "dalawang taong magkasamang naglalakad sa dalampasigan sa paglubog ng araw, banayad na alon, malawak na kuha"), piliin ang resolution na 720p, ang tagal na 4 na segundo at, kung gusto mo, i-off ang nabuong audio. Tingnan ang pagtatantya ng gastos (mga US$ 0,33 para sa 4 na segundo sa 720p) at i-click ang magpadala.
2. **Larawan ng isang tinedyer sa kagubatan (Nano Banana 2).** Piliin ang **Nano Banana 2**, isulat ang kahilingan (halimbawa, "makatotohanang larawan ng isang tinedyer sa luntiang kagubatan, banayad na liwanag sa pagitan ng mga puno") at ipadala.
3. Sa window ng pahintulot, tingnan ang provider, ang teksto at ang gastos at i-click ang **Ipadala**. Subaybayan sa **Mga gawain**: karaniwang inaabot ng isa o dalawang minuto ang video, at ilang segundo ang larawan.
4. Kapag natapos na ang mga gawain, dina-download ang resulta sa **Aklatan**. Gamitin ang **Ipasok sa linya ng mga gawain** para makita at marinig bago magpasya at ang **Ipasok sa timeline** para dalhin sa proyekto.

![Frame ng halimbawang video na ginawa gamit ang Seedance 2.0 Mini: dalawang taong naglalakad sa dalampasigan.](imagens/en/ia-exemplo-video.jpg)

![Halimbawang larawan na ginawa gamit ang Nano Banana 2: isang tinedyer sa kagubatan.](imagens/en/ia-exemplo-imagem.jpg)

## I-export ang video

Ang pag-export ay ang paggawa ng panghuling file ng video. I-click ang **I-export** sa kanang itaas ng window, o gamitin ang **File › I-export…** (shortcut Ctrl+E).

### Mga export template

Sa listahan sa kaliwa ng export window, pumili ng template. Bawat template ay may configuration na angkop para sa isang platform:

![Window na I-export ang video na may mga export template at parameter.](imagens/en/exportacao.jpg)

- YouTube
- YouTube Shorts
- Instagram Feed
- Instagram Reels
- TikTok
- WhatsApp Status
- WhatsApp sharing
- Facebook Feed
- Facebook Reels
- Presentations
- Computers and laptops
- Custom export

I-adjust ang mga parameter at, kung gusto mo, i-click ang **I-save bilang bago…** para i-save ang iyong configuration. Lumalabas ang sarili mong template na may badge na "Sarili kong template" at puwedeng i-edit, i-duplicate, o burahin. Hindi mabubura ang mga default na template, pero puwede mong gamitin ang **Ibalik sa default** para bumalik sa orihinal na configuration ng isang template, o **I-restore lahat**.

### Mga parameter

- **Format ng file**: MP4, MOV (QuickTime), MKV, WebM, AVI, MPEG-2 (.mpg) at animated GIF. Hindi lahat ng format ay tumatanggap ng lahat ng codec. Kung hindi posible ang kombinasyon, magbababala ang window.
- **Encoder**: **Awtomatiko (graphics card kapag available)**, **Graphics card**, o **Software (pinakakatugma)**. Ang Software mode ang pinakaligtas para sa mga file na kailangang mabuksan sa kahit anong device.
- **Video codec**: H.264 (AVC), H.265 (HEVC), AV1, VP9, Apple ProRes, FFV1, QuickTime Animation, Motion JPEG, MPEG-2, o GIF. Para sa karamihan ng kaso, piliin ang H.264.
- **Profile**: Default, High, Main, o Baseline ng codec. Iwanan sa Default kung hindi ka sigurado.
- **Rate control**: **Variable bitrate (VBR)**, **Constant bitrate (CBR)**, o **Constant quality**. Sa constant quality, gumamit ng value sa pagitan ng 18 at 23; mas maliit na numero ay mas magandang kalidad.
- **Video bitrate (kbps)**: mas mataas, mas maganda ang kalidad at mas malaki ang file. Para sa internet, gamitin ang value na mungkahi ng template.
- **Resolution**: lagyan ng check ang **Gamitin ang resolution ng proyekto** o ilagay ang lapad at taas sa pixels.
- **Frame rate**: **Mula sa proyekto**, o isa sa mga standard na rate (23,976, 24, 25, 29,97, 30, 50, 59,94 at 60 FPS).
- **Audio codec**, **Sample rate** (44,1 kHz, 48 kHz o 96 kHz), **Channels** (Mono, Stereo o 5.1) at **Audio bitrate (kbps)**.
- **I-export ang transparency (alpha channel)**: pinapanatili ang transparent na background. Gamitin kasama ng ProRes 4444, QuickTime Animation, FFV1, VP9 o GIF.

### Saklaw at paghati ng file

- **Pagitan**: piliin ang **Buong sequence** para i-export ang buong proyekto, o ang **Custom na saklaw** para i-export lang ang isang bahagi. Itakda ang **Simula** at **Dulo**, o gamitin ang **Simula sa playhead**.
- **Hatiin sa mga file**: hinahati ang export sa mga bahaging hanggang sa tiyak na tagal sa segundo, o may limit na laki sa MB. Nakakatulong ito para sa mga platform na may limit sa laki.

### Mga subtitle sa export

Sa **Mga subtitle**, piliin ang **Wala**, **SubRip (.srt)** o **WebVTT (.vtt)** para mag-save ng subtitle file sa tabi ng video. Lagyan ng check ang **Iguhit ang mga subtitle sa video (burned-in na subtitle)** para maisulat ang mga subtitle sa larawan.

### Destino at pagsisimula

1. Piliin ang **Destination folder** at ang **Pangalan ng file**.
2. Lagyan ng check ang **I-render sa background**, kung gusto mong magpatuloy sa pag-edit habang ginagawa ang video.
3. I-click ang **I-export** para simulan.

### Render queue

Bawat export ay napupunta sa render queue. Buksan ang queue gamit ang button na **Render queue** o sa **File › Render queue…**. Para sa bawat item, ipinapakita ng queue ang estado, progreso, bilis, at natitirang oras:

- **Nasa pila**: naghihintay ng pagkakataon.
- **Nire-render**: ginagawa pa.
- **Tapos na**: handa na. Gamitin ang **Buksan ang na-export na file** o **Ipakita sa folder**.
- **Naantala**: puwedeng ipagpatuloy gamit ang **Ipagpatuloy**. Kapag ipinagpatuloy, ginagamit ng programa ang mga block na nabuo na.
- **Nabigo**: ipinapaliwanag ng mensahe ang dahilan.
- **Nakansela**: itinigil ng user.

Gamitin ang **Kanselahin ang export** para itigil ang isang item, **Alisin sa pila** para tanggalin ito sa listahan, at **I-clear ang mga natapos** para burahin ang mga item na tapos na.

## I-save, autosave at recovery

![General tab ng Mga setting, na may autosave.](imagens/en/salvar.jpg)

### I-save ang proyekto

- **File › I-save** (Ctrl+S): ini-save ang mga pagbabago sa file ng proyekto.
- **File › I-save bilang…** (Ctrl+Shift+S): gumagawa ng kopya ng proyekto na may ibang pangalan o sa ibang folder. Magkakaroon na ng pangalan ng file ang proyekto, na makikita sa title ng window.
- **File › Gumawa ng backup**: gumagawa ng backup ng proyekto sa kasalukuyang sandali. Hanggang 10 backup ang itinatago ng programa para sa bawat proyekto, sa backup folder ng app.

Ang file ng proyekto ay may extension na .med. Hindi binabago ng programa ang mga orihinal na media file.

### Autosave

Bilang default, nagse-save ang programa ng recovery copy kada 5 minuto. Puwede mo itong i-off, o baguhin ang interval, sa **Mga tool › Mga setting…**, sa tab na **General**.

Hindi pinapalitan ng recovery copy ang file ng proyekto. Iniaalok lang ito kapag binuksan ang programa pagkatapos ng hindi inaasahang pagsara, gaya ng power outage o pag-freeze.

### I-recover ang proyekto

Kung nagsara ang programa nang hindi nagse-save, pagbukas nito muli ay lalabas ang tanong na "I-recover ang proyekto":

- **Oo**: binubuksan ang proyekto na may pinakahuling pagbabago.
- **Hindi**: nagbubukas ng walang laman na proyekto; nananatili ang kopya at iaalok muli sa susunod na pagkakataon.

> Inirerekomenda na madalas na manu-manong i-save gamit ang Ctrl+S, kahit naka-on ang autosave.

## Mga setting at performance

![Window na Mga setting, sa tab na Cache.](imagens/en/configuracoes.jpg)

Buksan ang mga setting sa **Mga tool › Mga setting…** (shortcut na Ctrl+,). Nahahati sa apat na tab ang mga setting. Walang nase-save hanggang i-click mo ang **I-save**.

### Tab na General

- **User › Buong pangalan**: ang pangalan mo.
- **Wika ng sistema › Wika**: Aleman, Espanyol, Pranses, Ingles, Portuges (Brazil), o Portuges (Portugal). Sa unang pagpapatakbo, gagamitin ng programa ang wika ng Windows kung isa sa mga ito, o Ingles. Kapag nag-save, magre-restart ang programa sa bagong wika: magtatanong muna ito tungkol sa mga hindi na-save na pagbabago, at pagkatapos ay bubuksan muli ang proyekto kung naka-save ito. Magbubukas din sa napiling wika ang manual. Para magdagdag ng ibang wika, i-click ang **Mag-install ng bagong wika**: ipinapakita ng programa ang mga wikang nai-publish sa website, dina-download at sinusuri ang napiling package, at ginagamit na agad ito, kasama ang manual sa parehong wika.
- **Theme**: **Dark**, **Maliwanag** o **Kapareho ng Windows**. Puwede mo ring palitan gamit ang button na **Theme** sa itaas na bar.
- **Suriin ang mga update › Suriin buwan-buwan**: **Oo** (default) o **Hindi**. Nakikita sa tabi ang petsa ng huling pagsusuri. Kapag **Oo**, kapag binuksan ang programa, kusa nitong sinusuri kung may bagong bersyon kapag lumampas na sa 30 araw mula sa huling pagsusuri. Ang kahilingan ay nagpapadala lang ng wika ng interface at ng operating system; kapag walang internet, walang lalabas.
- **Buksan ang huling proyekto sa pagsisimula**.
- **Mga default na folder**: ang folder ng mga proyekto at ang folder ng mga export.
- **Awtomatikong pag-save**: i-on o i-off ang recovery copy at itakda ang interval.

Ang pangalan, wika, theme at kagustuhan sa update ay nakaimbak sa Windows Registry, sa `HKEY_CURRENT_USER\Software\Meu Editor de Vídeo`.

### Tab na Performance

![Tab na Performance, na may natuklasang hardware.](imagens/en/desempenho.jpg)

- **Natuklasang hardware**: ipinapakita ang processor, memorya, graphics card, disk, at kung kayang mag-decode at mag-encode ng video ng graphics card. Ipinapahiwatig din ng programa ang mga limitasyon ng computer at rekomendasyon sa paggamit.
- **Preview**: ang **Default na kalidad ng preview** ay puwedeng **Awtomatiko**, **Kumpleto**, **1/2 ng resolusyon** o **1/4 ng resolusyon**. Sa opsyong Awtomatiko, pumipili ang programa ayon sa computer at proyekto, at binabawasan ang resolusyon habang nagpe-play kung hindi kakayanin ng computer. Tinutukoy ng **Memorya para sa preview frames** kung gaano karaming espasyo ang gagamitin para mag-imbak ng mga handa nang frame.
- **Proxies**: **Gamitin ang proxy sa preview kapag mayroon** at **Awtomatikong gumawa ng proxy para sa mga video na higit sa 1080p**.
- **Acceleration**: **Gamitin ang graphics card para mag-decode at mag-encode ng video** at **I-render ang export queue sa background**.
- **Artificial intelligence**: ang **AI device** ay puwedeng **GPU (DirectML), na may fallback sa CPU** o **CPU lang**. Sa opsyong GPU, kung pumalya ang graphics card o driver, awtomatikong ilo-load ang model sa processor. Binubuksan ng button na **Pamahalaan ang mga model…** ang window ng mga AI model.

### Tab na Cache

Itinatago ng cache ang mga thumbnail, waveform, proxy at AI mask para hindi na kailangang kalkulahin ulit. Sa tab na ito makikita mo kung gaano karaming espasyo ang ginagamit ng bawat bahagi, itakda ang **Limit ng cache** sa GB (default na 4 GB), at puwede mong gamitin ang **Ilapat ang limit ngayon** o **I-clear ang cache**.

Kapag nalampasan ang limit, binubura ang mga item na pinakamatagal nang hindi nagagamit. Hindi kailanman binubura ng paglilinis ng cache ang mga proyekto at orihinal na media.

### Tab na Mga shortcut

Ipinapakita ng tab na ito ang lahat ng aksyon ng programa, nakapangkat ayon sa kategorya. Para baguhin ang isang shortcut:

1. I-click ang field ng shortcut.
2. Pindutin ang bagong kombinasyon ng keys.
3. I-click ang **I-save**.

Kung nagamit na ng ibang aksyon ang kombinasyon, magbababala ang programa at hindi ka papayagang mag-save. Gamitin ang **Default** sa isang aksyon para bumalik sa orihinal na shortcut, o ang **I-restore ang lahat ng default** para i-undo ang lahat ng pagbabago. Palaging ipinapakita ng mga menu ang shortcut na ginagamit.

## Mga keyboard shortcut

Ito ang mga default na shortcut. Puwede mo itong baguhin sa **Mga tool › Mga setting… › Mga shortcut**, maliban sa mga shortcut ng screen recording, na nakapirmi.

| Aksyon | Shortcut |
|---|---|
| Bagong proyekto | Ctrl+N |
| Buksan ang proyekto | Ctrl+O |
| I-save | Ctrl+S |
| I-save bilang | Ctrl+Shift+S |
| I-import ang media | Ctrl+I |
| I-export | Ctrl+E |
| I-undo | Ctrl+Z |
| I-redo | Ctrl+Y o Ctrl+Shift+Z |
| Mga setting | Ctrl+, |
| User manual | F1 |
| Virtual assistant | Shift+F1 |
| I-play / i-pause | Space |
| Full screen | F11 (Esc o F11 para lumabas) |
| Nakaraang frame | ← |
| Susunod na frame | → |
| Bumalik ng 1 segundo | Shift+← |
| Abante ng 1 segundo | Shift+→ |
| Pumunta sa simula | Home |
| Pumunta sa dulo | End |
| Nakaraang cut | ↑ |
| Susunod na cut | ↓ |
| Hatiin ang klip sa playhead | S o Ctrl+K |
| Burahin | Delete o Backspace |
| Burahin at isara ang puwang | Shift+Delete |
| Kopyahin | Ctrl+C |
| I-cut | Ctrl+X |
| I-paste | Ctrl+V |
| I-duplicate | Ctrl+D |
| Piliin lahat | Ctrl+A |
| I-group | Ctrl+G |
| I-ungroup | Ctrl+Shift+G |
| Magdagdag ng marker | M |
| Zoom ng screen recording (i-on at i-off) | Ctrl+Alt (isang pindot) |
| I-on/i-off ang snapping | N |
| Mag-zoom in sa timeline | Ctrl++ (plus key) |
| Mag-zoom out sa timeline | Ctrl+- (minus key) |
| Ayusin sa window | Shift+Z |
| Multicam: camera 1 hanggang 4 | Alt+1 hanggang Alt+4 |
| Ihinto ang screen recording | F10 |
| Isara ang recording window (kapag walang recording na tumatakbo) | Esc |

## Privacy

Ginawa ang Meu Editor de Vídeo para gumana sa iyong computer:

- Ang iyong mga video, larawan, audio, teksto, at proyekto ay pinoproseso lamang sa iyong computer.
- Ang mga feature ng artificial intelligence ay tumatakbo rin sa iyong computer. Walang content na ipinapadala sa internet, maliban kung i-on mo ang AI sa cloud (tingnan sa ibaba).
- Hindi nangongolekta ng usage data ang programa at hindi ito nagpapadala ng telemetry.
- Hindi awtomatikong nag-a-update ang programa: tinitingnan lamang nito kung may bagong bersyon, at ikaw ang nagpapasya kung ii-install ito.

Mayroong apat na eksepsiyon. Sa **Tulong › Suriin ang mga update** (at bawat 30 araw, kung naka-on ang opsyon), kinokonsulta ng programa ang site nito at ipinapadala lamang ang wika ng interface at ang operating system. Kapag nag-click ka ng **I-install** sa tool na **I-download ang mga modelo ng AI**, dinadownload ng programa ang mga file ng modelo ng AI mula sa mga opisyal na site ng kanilang mga author, na ang mga address ay huggingface.co at github.com. Dinadownload lamang ang mga modelong pinili mo, at walang datos ng iyong proyekto ang ipinapadala. Pagkatapos maka-install, gumagana ang mga modelo nang walang internet. Maaari ka ring mag-install ng mga package ng modelo na na-download na, gamit ang **I-install ang pack…**, nang hindi gumagamit ng internet. Kapag binuksan mo ang **Mag-install ng bagong wika** sa **Mga setting**, binabasa ng programa sa site nito ang listahan ng mga wika at dinadownload ang package ng wikang pipiliin mo; walang datos mo o ng iyong proyekto ang ipinapadala.

Ang ikaapat na eksepsiyon ay ang **AI sa cloud** ng **Sentro ng AI**, na opsyonal at naka-off. Pagkatapos mo lang itong i-on, ilagay ang API key ng isang provider at kumpirmahin ang window ng pahintulot, saka lang ipapadala ng programa sa napiling provider ang eksaktong ipinakita ng window na iyon (mga file, frame o teksto), direkta sa address ng provider, sa pamamagitan ng secure na koneksyon. Walang gitnang server ang programa, at hindi nito itinatago ang key sa labas ng credential vault ng sistema. Ang paggamit at pag-iingat ng data ng provider ay sumusunod sa mga tuntunin at patakaran sa privacy nito, at siya ang naniningil. Maaari mong i-off ang AI sa cloud anumang oras.

Para makita ang mga lisensya at ang mga component ng third-party na ginamit, buksan ang **Tulong › Tungkol sa Meu Editor de Vídeo**. Ang buong teksto ng mga lisensya ay nasa **Tulong › Mga lisensya ng third-party**.

## Paglutas ng mga problema

### Ang feature ng AI ay "Hindi available"

Hindi pa na-i-install ang model ng feature. Pumunta sa **Mga tool › Mga Lokal na Modelo ng AI**, i-click ang **I-download ang mga modelo…**, piliin ang mga modelo, at i-click ang **I-install**. Ini-install muna ng tool ang mga dependency, kung mayroon. Para sa feature na Alisin ang background, walang kailangang i-install.

### Hindi nagpapadala ang AI sa cloud o pumalya ang gawain

Sa **Sentro ng Remote at Cloud AI**, tingnan kung naka-on ang cloud at ang provider, kung na-save ang API key (**Mga provider**, **I-save ang key**) at kung hindi pa naaabot ang limitasyon sa gastos (**Mga Setting ng AI**). Sa **Mga gawain**, ipinapakita ng gawaing pumalya ang dahilang iniulat ng provider at isang hint para sa pinakakaraniwang kaso, gaya ng nakabinbing singil o tinanggihang key. Kapag walang internet, walang sinisingil at patuloy na gumagana ang editor. Kung naputol ang koneksyon sa gitna ng pagpapadala, mananatiling hindi tiyak ang gawain at hindi kusang ipinapadala ulit: tingnan ang estado bago subukan ulit.

### Naputol ang pag-install ng model

Buksan muli ang **I-download ang mga modelo…** at i-click ang **I-install**. Magpapatuloy ang download mula sa kung saan ito huminto. Kung hindi kumpleto o nabago ang na-download na file, itatapon ito at dinadownload muli.

### Nagta-tikwas o mabagal ang preview

- Sa itaas ng monitor, sa **Resolution ng preview**, piliin ang **1/2** o **1/4**.
- I-on ang paggamit ng proxy sa pamamagitan ng paggawa ng proxy ng malalaking video gamit ang **Gumawa ng editing proxy (540p)**.
- Isara ang ibang mabibigat na programa habang nag-e-edit.
- Sa **Mga setting › Performance**, tiyaking naka-on ang acceleration gamit ang video card.

Palaging gumagamit ng orihinal na resolution ang export, kaya maaaring mabagal ang isang video sa preview at maayos pa rin itong ma-export.

### May lumalabas na media na nawawala

Inilipat, pinalitan ng pangalan, o binura ang file. Gamitin ang **Proyekto › Hanapin ang nawawalang media…** para ituro ang bagong path. Para maiwasan ito, gamitin ang **I-package ang media sa proyekto** bago ilipat ang proyekto.

### "Hindi suportadong format ng file"

Hindi binabasa ng programa ang format na ito. I-convert ang file sa karaniwang format, gaya ng MP4 (video) o MP3 at WAV (audio), gamit ang ibang conversion program, at i-import ulit.

### Nabigo ang export

- Basahin ang mensahe sa render queue. Ipinapakita nito ang dahilan.
- Kung lumabas ang mensahe ng codec na hindi tugma sa format, pumili ng ibang codec o ibang format.
- Kung ang error ay may kinalaman sa video card, piliin ang encoder na **Software (pinakakatugma)** at i-export ulit.
- Kung hindi bumubukas ang file sa ibang device, gamitin ang template na **Desktop at laptop** o ang format na MP4 na may H.264.

### Nawala ang mga pagbabago pagkatapos ng pag-crash

Kapag binuksan ang programa, sagutin ng **Oo** ang tanong na "I-recover ang proyekto". Kung hindi ito lumabas, hanapin ang backup ng proyekto, na nasa folder ng mga backup ng aplikasyon, sa loob ng `%LOCALAPPDATA%\MeuEditorDeVideo\backups`.

### Hindi bumubukas ang programa o may lumalabas na error

Ang mga log ng pagpapatakbo (logs) ay nasa folder na `%LOCALAPPDATA%\MeuEditorDeVideo\logs`. Para buksan ito, gamitin ang **Tulong › Buksan ang folder ng logs** (o pindutin ang Windows + R, idikit ang path na ito, at pindutin ang Enter). Kapag humihingi ng tulong, ipadala ang pinakabagong log file kasama ang teksto mula sa **Tulong › Impormasyon ng sistema…**. Hindi naglalaman ng nilalaman ng iyong mga video ang mga log. Sa Linux, ang folder ay `~/.local/share/MeuEditorDeVideo/logs`.

### Sa Linux, hindi gumagana ang screen recording

Sa Linux na may Wayland (ang default sa Ubuntu at Debian na may GNOME), hindi pinapayagan ng sistema ang ibang programa na kumuha ng screen: hindi available ang screen recording (may babala), at gumagana lamang ang F10 kapag nasa unahan ang programa. Patuloy na gumagana ang camera at mikropono. Para mag-record ng screen, mag-log out sa session at, sa login screen, piliin ang session na **Xorg** (halimbawa, "Ubuntu sa Xorg").

### Mga tanong tungkol sa naka-install na bersyon

Buksan ang **Tulong › Tungkol sa Meu Editor de Vídeo** para makita ang bersyon ng programa, ang lisensya, ang impormasyon tungkol sa privacy, at ang listahan ng mga component at modelo ng AI na ginamit. Sa parehong window, binubuksan ng **Bisitahin ang aming website** ang site ng Meu Editor de Vídeo sa iyong wika, at binubuksan ng **GitHub** ang source code. Para makipag-ugnayan sa suporta, gamitin ang **Tulong › Technical support**.

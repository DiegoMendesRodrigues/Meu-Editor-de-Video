# Kullanım kılavuzu — Meu Editor de Vídeos

Bu kılavuz Meu Editor de Vídeos'nun nasıl kurulacağını, kullanılacağını ve yapılandırılacağını açıklar. Daha önce hiç video düzenlememiş olanlar için yazılmıştır. Menü ve düğme adları ekranda gördüğünüz adlarla aynıdır.

Kalın yazılan metinler menü, düğme ve seçenek adlarıdır. › simgesi menünün düzeylerini ayırır: **Dosya › Dışa aktar…** ifadesi Dosya menüsünü açıp Dışa aktar seçeneğini seçmek anlamına gelir.

## 1.5.0 ve 1.4.1 sürümlerinin yenilikleri

**Sürüm 1.5.0 (7 Aralık 2026): uzak ve bulut YZ'ler.** En büyük yenilik, düzenleyiciyi harici yapay zekâ sağlayıcılarına (OpenAI, Anthropic, fal.ai, Runware, ElevenLabs, WaveSpeedAI, Magnific, HeyGen ve Kie.ai) bağlayan **Uzak ve Bulut Yapay Zeka Merkezi**'dir. Kendi API anahtarınızla görüntü, video ve ses üretebilir, metin yazdırabilirsiniz. Kapalı gelir ve her gönderimde izniniz olmadan bilgisayarınızdan hiçbir şey çıkmaz. Ayrıntılar için **Yapay zekâ** bölümündeki **Uzak ve Bulut Yapay Zeka Merkezi** başlığına bakın.

- **Genel bakış, Sağlayıcılar ve Model kataloğu:** her sağlayıcının anahtarını kaydedin, bakiyeyi görün ve modelleri sağlayıcıya, içerik türüne ve modelin ne yaptığına göre filtreleyin.
- **Fiyat karşılaştırıcısı ve Maliyet simülatörü:** bir şey göndermeden önce maliyeti tahmin edin.
- **Her gönderimde onay, maliyet sınırları ve Tüketim geçmişi:** neyin gönderileceğini görür, ne kadar harcayacağınızı denetler ve tüketimi döneme ve sağlayıcıya göre izlersiniz.
- **Görevler ve Test görüntüleyicisi:** üretimi izleyin, sağlayıcı izin verdiğinde iptal edin ve sonuçla ne yapacağınıza karar vermeden önce onu görün ve dinleyin.
- **Sonuç kütüphanesi:** tamamlanan her sonuç, küçük resim, filtreler ve projeye ekleme düğmeleriyle birlikte yalnızca bir kez Library klasörüne indirilir.
- **Düzenleyicide uzak YZ:** düzenleyici kütüphanesinin **YZ** sekmesi, seçili klibi ve medyalarınızı kullanarak uzak YZ'lere istek gönderir; sonucu kendiliğinden projenin kütüphanesine ve zaman çizelgesine koyar.
- **Yerel Yapay Zeka Modelleri:** **Araçlar › Yerel Yapay Zeka Modelleri** menüsü, bilgisayarınızda çalışan ve internet olmadan çalışmaya devam eden modelleri yönetir.

**Sürüm 1.4.1 (4 Aralık 2026).**

- YZ modellerinin indirilmesi, bir ağ hatasından sonra kendiliğinden yeniden dener ve dosya yayından kalktığında ne yapılacağını açıklar.
- Konuşma penceresi (altyazılar ve ses) artık arayüz diliyle gelir ve Fransızca ile Almanca'yı içerir.
- **Filtreler**, **Efektler** ve **Renk** galerileri gerçek video karelerinden yapılmış küçük resimler gösterir; **YZ** sekmesi ise **Arka planı kaldır** sonucunu gösterir.
- Siteden altı dil daha kurulabilir (İtalyanca, Endonezce, Türkçe, Tagalogca, Felemenkçe ve Danca); kılavuz da aynı dildedir.
- Program Windows 11 ve Linux'ta çalışır (Debian 12 veya daha yeni, Ubuntu 22.04 veya daha yeni); Debian ve Ubuntu, Fedora ve Arch Linux için paketler sunulur.
- Düzenleyiciyi kapatırken oluşan hata giderildi; metinler ve çeviriler altı dilde gözden geçirildi.

## İlk adımlar

Meu Editor de Vídeos 64 bit Windows 11 ve 64 bit Linux (Debian 12 veya daha yeni, Ubuntu 22.04 veya daha yeni) üzerinde çalışır. Windows'ta iki kurulum dosyasından birini kullanın:

- **MeuEditorDeVideo-…-Setup.exe**: tam kurulum programı. Çoğu kişi için önerilir.
- **MeuEditorDeVideo-…-x64.msi**: Windows Installer paketi; Windows'un standart yöntemiyle kurmayı tercih edenler için.

Dosyayı çalıştırın, ekrandaki adımları izleyin ve sonunda programı Başlat menüsünden açın. Ayrıca başka bir şey kurmanız gerekmez.

> Windows "Windows bilgisayarınızı korudu" uyarısını gösterirse "Ek bilgi" ve ardından "Yine de çalıştır" seçeneğine tıklayın. Bu uyarı, dijital imza sertifikası olmayan programlarda görünür.

Linux'ta **meu-editor-de-video_…_amd64.deb** paketini `sudo apt install ./meu-editor-de-video_…_amd64.deb` komutuyla kurun; apt, gerekli kitaplıkları birlikte kurar. Ardından programı uygulama menüsünden veya `meu-editor-de-video` komutuyla açın. Metinlerin seslendirilmesi için ayrıca `espeak-ng` paketini kurun.

### Bilgisayar gereksinimleri

Bunlar ürün şartnamesinde öngörülen gereksinimlerdir:

- **Asgari:** 64 bit Windows 11, Intel Core i5 veya AMD Ryzen 5 işlemci, 16 GB RAM, Direct3D uyumlu ekran kartı ve en az 512 GB SSD.
- **Önerilen:** 64 bit Windows 11, Intel Core i7 veya AMD Ryzen 7 işlemci, 32 GB veya daha fazla RAM, 8 GB veya daha fazla video belleğine sahip NVIDIA RTX ya da AMD Radeon ekran kartı ve 1 TB veya daha büyük NVMe SSD.

Programın çalışması için ayrı bir ekran kartı zorunlu değildir; ancak önizleme, dışa aktarma ve yapay zekâ özelliklerini çok daha hızlı hale getirir.

Linux'ta aynı bellek ve depolama gereksinimleri geçerlidir; yapay zekâ özellikleri işlemci üzerinde çalışır.

### Programı açtığınızda

![İlk açılışta gösterilen Meu Editor de Vídeos'a hoş geldiniz penceresi.](imagens/en/boas-vindas.jpg)

İlk açılışta (ya da programın tercihlerinden herhangi biri eksik veya boşsa) **Meu Editor de Vídeos'a hoş geldiniz** penceresi açılır. **Ad Soyad**, **Sistem dili**, **Tema** (Açık, Koyu veya İşletim sistemini takip et) ve **Yeni güncellemeleri aylık denetle** (Evet veya Hayır) alanlarını doldurup **Tercihleri kaydet** düğmesine tıklayın. Tüm alanlar zorunludur ve pencere ancak kaydedildikten sonra kapanır. Başka bir dil seçerseniz program o dilde yeniden başlar. Tercihleri daha sonra **Araçlar › Ayarlar… › Genel** yolundan değiştirebilirsiniz.

Program, boş ve yeni bir **Başlıksız** projeyle doğrudan düzenleme ekranında açılır. Düzgün kapatılmamış bir projenin kopyası varsa program bunu kurtarmak isteyip istemediğinizi sorar (bkz. Kaydetme, otomatik kaydetme ve kurtarma bölümü).

**Dosya** menüsünde, ayırıcı çizgilerle ayrılmış olarak son açılan beş proje görünür. Açmak için birine tıklayın. Dosya taşınmış veya silinmişse program bunu bildirir ve projeyi listeden çıkarır.

### Proje oluşturma

![Şablon, ad, klasör ve video ayarlarını gösteren Yeni proje penceresi.](imagens/en/criar.jpg)

1. **Dosya › Yeni proje…** seçeneğini seçin.
2. "Proje adı" alanına bir ad yazın.
3. "Proje klasörü" alanında projenin kaydedileceği klasörü seçin (isterseniz **Göz at…** düğmesini kullanın).
4. Bir "Proje şablonu" seçin. Şablonlar çözünürlük, en-boy oranı ve kare hızını önceden ayarlar. Yatay video için (Full HD, 4K ve sinema), dikey ve kare şablonlar ile YouTube, Instagram, TikTok, WhatsApp ve Facebook gibi platformlar için şablonlar vardır.
5. İsterseniz çözünürlüğü, en-boy oranını, kare hızını (FPS) ve renk profilini elle ayarlayın.
6. "Medya depolama" bölümünde bir seçenek seçin:
   - **Medyaları bağla (dosyalar olduğu yerde kalır)**: Proje yalnızca dosyaların yolunu saklar. En hafif seçenektir, ancak dosyaların aynı yerde kalması gerekir.
   - **Medyaları projeye paketle (bağımsız .med)**: Medya dosyaları projenin içine kopyalanır. Projeyi başka bir bilgisayara taşımak istiyorsanız bunu kullanın.
7. **Proje oluştur** düğmesine tıklayın.

### Mevcut bir projeyi açma

![Dosya menüsü; Aç… seçeneği ve son projelerin listesi.](imagens/en/abrir-existente.jpg)

Üç yol vardır:

- **Dosya › Aç…** seçeneğini seçin ve .med dosyasını belirleyin.
- **Dosya** menüsündeki son projelerden birine tıklayın.
- Dosya Gezgini'nde .med dosyasına çift tıklayın. Program projeyi otomatik olarak açar.

## Düzenleme ekranı

Bir projeyi oluşturduktan veya açtıktan sonra düzenleme ekranı görünür. Ekran alanlara bölünmüştür:

![Düzenleme penceresi: medya kitaplığı, monitör, Özellikler paneli ve zaman çizelgesi.](imagens/en/edicao.jpg)

- **Üst çubuk** (pencerenin üstünde): solda **Dosya**, **Düzenle**, **Görüntüle**, **Proje**, **Araçlar** ve **Yardım** menüleri ile **Kaydet**, **Geri al** ve **Yinele** düğmeleri; ortada projenin adı; sağda **Tema**, **İşleme kuyruğu**, **Dışa aktar** ve pencereyi simge durumuna küçültme, büyütme ve kapatma düğmeleri bulunur. Pencereyi taşımak için çubuğu sürükleyin; büyütmek veya eski boyutuna döndürmek için çubuğa çift tıklayın.
- **Medya Kitaplığı** (solda): üstte Medya Kitaplığı, Videolar, Görüntüler, Sesler, Grafik Öğeler, Metinler, Geçişler, Efektler, Renk ve YZ sekmeleri bulunur. Bir sekmenin üzerine fareyi getirirseniz tam adını görürsünüz. İçe aktarılan medyalar küçük resim ve süreyle birlikte ızgarada görünür.
- **Önizleme** (ortada, üstte): videonun sonucunu gösterir. Üstte önizleme çözünürlüğü, **Proxy** düğmesi ve **Monitörü büyüt** düğmesi bulunur; bu düğme önizlemeyi kitaplık ve zaman çizelgesinin üzerine yayar (Özellikler paneli görünür kalır; geri dönmek için tekrar tıklayın). Altta konum çubuğu (herhangi bir noktaya gitmek için sürükleyin), oynat, duraklat ve kare kare ilerleme düğmeleri, ses ayarı, kare yakalama (geçerli kareyi proje çözünürlüğünde PNG veya JPEG olarak kaydeder; ayrıca **Dosya › Geçerli kareyi dışa aktar…** ile de yapılabilir) ve tam ekran düğmesi bulunur.
- **Özellikler** (sağda): seçili öğenin bilgilerini ve ayarlarını gösterir. **Proje** (çözünürlük, kare hızı, süre, medya ve klip sayısı, dosya), **Medya**, **Video**, **Metin**, **Kompozisyon**, **YZ**, **Ses**, **Efektler**, **Renk** ve **Geçmiş** sekmelerine ayrılmıştır. Sağ alt köşedeki **Kullanım kılavuzu** ve **Sanal asistan** kısayolları yardımı tek tıkla açar.
- **Zaman çizelgesi** (altta): videonuzu oluşturduğunuz yer. Her yatay satır bir izdir. Hemen üstünde bir araç çubuğu bulunur.

> Proje adı **● kaydedilmedi** işaretiyle göründüğünde, henüz kaydedilmemiş değişiklikler vardır. **Dosya › Kaydet** ya da Ctrl+S kullanın.

### Özellikler panelini daraltma ve açma

![Daraltılmış Özellikler paneli: yalnızca sekme simgeleri şeridi, sağda.](imagens/en/painel-recolhido.jpg)

Sağdaki Özellikler paneli daraltılmış kalabilir: yerinde yalnızca sekme simgelerinden oluşan dar bir şerit ve altta **Kullanım kılavuzu** ve **Sanal asistan** kısayolları görünür. Program böyle açılır. Daraltmak için açık panelin sağ üstündeki **»** düğmesine, yeniden açmak için şeridin üstündeki **«** düğmesine tıklayın; ya da bir sekmenin simgesine tıklayarak paneli doğrudan o sekmede açın.

### Menüler

![Düzenleyicinin menü çubuğunda açık Araçlar menüsü.](imagens/en/menus.jpg)

- **Dosya**: **Yeni proje**, **Şablondan yeni…**, Aç, medyayı içe aktar, görüntü dizisini içe aktar, Kaydet, Farklı kaydet, Yedek oluştur, Dışa aktar, İşleme kuyruğu, geçerli kareyi dışa aktar (PNG veya JPEG) ve son beş proje.
- **Düzenle**: geri al ve yinele; tümünü seç; böl; **kesimleri birleştir** (bir bölmeyi geri alır: kesim noktasındaki cetvele tıklayın; yalnızca iki taraf farklı ayar olmadan aynı medyanın devamıysa kullanılabilir); kes, kopyala, imlece yapıştır ve çoğalt; sil, sil ve boşluğu kapat (yalnızca klibin parçasında) ve **sil ve birleştir** (boşluğu tüm parçalarda kapatır ve senkronizasyonu korur; kilitli parçalar taşınmaz ve başka bir parçadaki bir klip kaldırılan bölümün bir kısmını kaplıyorsa işlem reddedilir).
- **Görüntüle**:
  - **Düzen modu**: **Varsayılan**; **Zaman çizelgesi** (zaman çizelgesi tüm genişliği kaplar); **Video** (monitör sağ yarıyı, tüm yüksekliği kaplayacak şekilde yerleşir).
  - **Oynatma kalitesi**: Otomatik, Tam, 1/2 veya 1/4.
  - **Video yakınlaştırma düzeyi**: Sığdır (monitöre sığar) veya %10 ile %400 arası; monitör boyutunun üzerinde kaydırma çubukları görünür.
  - **Oynat/Duraklat**, **Durdur** (oynatmanın başladığı noktaya döner) ve **Döngü oynatma aralığı** (zaman çizelgesindeki seçimi tekrarlar; seçim yoksa tüm projeyi).
  - **Cetvel**: görüntünün üstünde ve solunda piksel cinsinden video cetvelleri.
- **Proje**: medyaları projeye paketle, **otomatik yeniden çerçeveleme**, **şablon olarak kaydet**, **ayarlama katmanı**, **birleşik klip**, **bölünmüş ekran**, **çoklu kamera** ve eksik medyayı bul (bkz. [Ayarlama katmanları, birleşik klipler, bölünmüş ekran ve çoklu kamera](#camadas-de-ajuste-clipes-compostos-tela-dividida-e-multicamera)).
  - **Şablon olarak kaydet…** kaydedilmiş projenin bir kopyasını şablonlarınıza ekler. **Dosya › Şablondan yeni…** bir şablon seçer (sizin şablonunuz ya da bir paketten gelen), yeni projenin nereye kaydedileceğini sorar ve kopyayı açar; şablon olduğu gibi kalır.
  - **Otomatik yeniden çerçeveleme…** proje biçimini değiştirir (Reels, TikTok ve Shorts için 9:16; 1:1; 4:5; 16:9) ve her video ile resim klibini yeni kareyi kaplayacak şekilde yeniden konumlandırır. **Takip et** seçeneğinde **Yüz**, **Tüm vücut** veya **Kare ortası** seçin. Kişiyi takip etmek için program arka plan kaldırma modelini kullanır ve konum anahtar kareleri oluşturur; bunları sonra Video sekmesinde ayarlayabilirsiniz. Metinler olduğu gibi kalır. İlerleme **YZ** sekmesinde görünür ve her şey tek bir Ctrl+Z ile geri alınır.
- **Araçlar**: ses miksajı, altyazı düzenleyici, altyazıları içe ve dışa aktarma, **metinden konuşmaya**, **medyayı analiz et**, **ekranı, web kamerayı ve mikrofonu kaydet**, **içerik paketleri**, YZ modelleri ve ayarlar.
  - **Ekranı, web kamerayı ve mikrofonu kaydet…** masaüstünü, ekranın bir köşesindeki web kamerayı ve bir mikrofonun sesini aynı anda tek bir MP4 dosyasına kaydeder. Birden fazla monitör varsa **Kaydedilecek ekran** kısmından hangi ekranın (ya da tümünün) kaydedileceğini seçin. Ardından **Ne kaydedilecek** kısmında **Tüm ekran** ya da **Yalnızca bir pencere** seçin; ikinci durumda **Kaydedilecek pencere** kısmından seçilen ekrandaki açık pencerelerden birini seçin (simge durumuna küçültülmüş pencereler görünmez; kayıt sırasında pencereyi açık ve görünür tutun). Web kamera, kaydedilen ekranın genişliğinin onda birini kaplar. **Kaydet** tıklandığında program simge durumuna küçülür ve kayıt başlamadan önce ekranın ortasında 5, 4, 3, 2, 1 geri sayımı görünür. Durdurmak için **F10** tuşuna basın (ön plandaki herhangi bir programla çalışır); program yeniden görünür. Kayıt **Kayıtlar** klasörüne gider (projenin yanında ya da Videolar › Meu Editor de Vídeos içinde), medya kitaplığına (Kayıtlar kategorisi) eklenir ve seçenek işaretliyse imlecin olduğu yerde zaman çizelgesine de girer. Ekran seçilmezse yalnızca web kamera kaydedilir. Wayland ile Linux'ta ekran kaydedilemez ve F10 yalnızca program ön plandayken çalışır.
  - **İçerik paketleri…** çıkartma, başlık ve proje şablonu paketlerini (.medpack dosyaları) kurar, dışa aktarır ve kaldırır. Paket, `figurinhas` (PNG, GIF, WebP, JPEG veya SVG), `titulos` (.medtitle) ve `modelos` (.med) klasörlerini içeren bir ZIP dosyasıdır; isteğe bağlı olarak adını içeren bir `pacote.json` dosyası da bulunabilir (örneğin `{"nome": "Festa Junina"}`). Kendiniz kaydettiğiniz öğeler **Öğelerim** paketinde durur; paylaşmak için **Dışa aktar…** kullanın.
  - **Metinden konuşmaya…** metni, bilgisayarda kurulu sesleri kullanarak internet olmadan seslendirmeye dönüştürür. Metni yazın, **Ses** ve **Hız** seçeneklerini belirleyin ve **Üret ve ekle** tıklayın: ses medya kitaplığına (Seslendirme kategorisi) gider ve imlecin konumuna, ilk boş ses parçasına ya da **Seslendirme** adlı yeni bir parçaya eklenir. Portekizce gibi daha fazla ses için bunları **Windows Ayarları › Saat ve dil › Konuşma** bölümünden kurun. Linux'ta seslendirme espeak-ng kullanır (`espeak-ng` paketini kurun).
  - **Medyayı analiz et** medya kitaplığındaki tüm medyalara etiket verir: tür, yön (yatay, dikey, kare), çözünürlük (HD, Full HD, 4K), süre (kısa, uzun) ve ses. Modeller kuruluysa ayrıca **konuşma** ya da **konuşma yok**, **sahne** sayısı ve **kişi** ya da **kişi yok** etiketleri de eklenir. Etiketler medyanın üzerine fare getirildiğinde görünür ve kitaplıktaki **Ara…** kutusu da bu etiketlerde arama yapar.
- **Yardım**: **Kullanım kılavuzu** (F1), **Sanal asistan** (Shift+F1), **Klavye kısayolları…**, **Sistem bilgileri…**, **Günlükler klasörünü aç**, **Üçüncü taraf lisansları**, **Meu Editor de Vídeos hakkında**, **Teknik destek** (destek sayfasını, programın dilinde tarayıcıda açar), **Güncellemeleri denetle** (yayımlanan sürümün kurulu sürümle aynı olup olmadığını internetten kontrol eder; sonuca göre "Son sürümü kullanıyorsunuz!" mesajını ya da **Yeni sürüm mevcut** penceresini gösterir; pencerede sürüm, diller, desteklenen sistemler, yazar ve Microsoft Store ile AplicativosIA.Online sitesindeki indirme bağlantıları bulunur; **Bu pencereyi kapat** tıklandığında denetleme tarihi kaydedilir). **Meu Editor de Vídeos hakkında** penceresinde LinkedIn simgesi yazarın profilini tarayıcıda açar. Orada ayrıca **Web sitemizi ziyaret edin** (arayüz diline uygun program sitesi) ve **Meu Editor de Vídeos GitHub deposunu ziyaret edin** (kaynak kodu) bağlantıları bulunur.

**Kullanım kılavuzu**, bu kılavuzu programın içinde, internet olmadan açar. Soldaki liste her konuya götürür ve Ctrl+F ile bir kelime aranabilir. Pencere, düzenleme yaparken açık bırakılabilir.

**Klavye kısayolları…** kullanımdaki kısayolları gösterir; değiştirdiklerinizi de içerir. **Sistem bilgileri…** sürümü, Windows'u, işlemciyi, belleği, ekran kartını, YZ modellerini ve programın klasörlerini gösterir; **Kopyala** düğmesi her şeyi panoya kopyalar, yardım isterken işe yarar.

## Medya içe aktarma

İçe aktarma, kullanacağınız dosyaları (videolar, fotoğraflar, müzikler ve kayıtlar gibi) projeye almaktır. Özgün dosyalar değiştirilmez.

### Kabul edilen biçimler

![Dosya çözünürlüğünü ve kare hızını gösteren medya kitaplığı.](imagens/en/formatos.jpg)

- **Video**: MP4, M4V, MOV, MKV, WebM, AVI, WMV, FLV, MPG ve MPEG, M2TS, MTS, TS, 3GP, OGV, MXF ve VOB.
- **Ses**: MP3, WAV, AAC, M4A, FLAC, OGG, OGA, Opus, WMA, AIFF, AIF, AC3 ve AMR.
- **Resim**: JPG ve JPEG, PNG, BMP, TIF ve TIFF, WebP, TGA, JFIF ve SVG.
- **Hareketli GIF**: GIF.
- **Görüntü dizisi**: foto_0001.png, foto_0002.png gibi numaralandırılmış bir fotoğraf serisi ve benzeri.

Diğer biçimdeki dosyalar "Desteklenmeyen dosya biçimi." mesajıyla reddedilir.

### İçe aktarma

![Medya kitaplığı ve Medyayı İçe Aktar düğmesinin bulunduğu düzenleyici.](imagens/en/importar.jpg)

1. Medya kitaplığı panelindeki **Medyayı İçe Aktar** düğmesine tıklayın ya da **Dosya › Medyayı içe aktar…** menüsünü kullanın (kısayol Ctrl+I).
2. Bir ya da birden fazla dosya seçip onaylayın.
3. İlerlemeyi takip edin. "İçe aktarılıyor 3 / 10" mesajı kaç dosyanın okunduğunu gösterir.

Dosyaları veya klasörleri Dosya Gezgini'nden sürükleyip medya kitaplığının üzerine de bırakabilirsiniz. Dosya doğru alanın üzerindeyken "İçe aktarmak için bırakın" yazısı görünür.

Bir görüntü dizisi için **Dosya › Görüntü dizisini içe aktar…** kullanın. Program numaralandırmayı otomatik olarak tanır.

İçe aktarılan her medyaya bir küçük resim verilir. Bir medya seçildiğinde, özellikler bölümündeki **Medya** sekmesi süre, çözünürlük, kare hızı ve dosyanın diğer bilgilerini gösterir.

### Kitaplığı düzenleme

![Medya kitaplığındaki bir medyanın bağlam menüsü.](imagens/en/organizar.jpg)

- Bir medyayı adına, kategorisine ya da **Araçlar › Medyayı analiz et** ile oluşturulan etiketlere göre (örneğin "konuşma", "kişi" ya da "dikey") bulmak için **Ara…** kutusunu kullanın.
- Bir medyaya sağ tıklayıp **Yeniden adlandır…**, **Kategori ayarla…**, **Kategoriyi kaldır**, **Zaman çizelgesine ekle** ya da **Projeden kaldır** seçeneklerinden birini seçin.
- Bir medyayı projeden kaldırmak, bilgisayardaki dosyayı silmez.

### Eksik medya

![Konumu bul… ve Klasörde ara… düğmelerini içeren eksik medya uyarısı.](imagens/en/ausente.jpg)

Bir dosya taşınmış, yeniden adlandırılmış ya da silinmişse proje açılırken "Projedeki bazı medyalar bulunamadı" uyarısı gösterilir. Uyarı ayrıca durum çubuğunda, etkilenen medya sayısıyla birlikte "Eksik medyalar" olarak görünür. Çözmek için:

1. Dosyayı göstermek için **Konumu bul…** tıklayın ya da programın sizin seçtiğiniz klasörlerde ve alt klasörlerde aramasını sağlamak için **Klasörde ara…** tıklayın.
2. Şimdi bulmak istemezseniz **Medyasız devam et** tıklayın. Bölümler eksik olarak işaretlenir ve daha sonra bulunabilir.

Bu pencereyi istediğiniz zaman **Proje › Eksik medyayı bul…** menüsünden açabilirsiniz. İnternetten indirilmiş bir projede program, ağdaki başka bir bilgisayarda bulunan medyaları ya da LUT'ları aramaz; çünkü o bilgisayarı sorgulamak bile ona Windows erişim bilgilerinizi gönderir: bu medyalar eksik görünür ve LUT'lar devre dışı kalır. Projenin kaynağına güveniyorsanız medyaları bu pencereden bulun ve LUT'ları **Özellikler** panelinden etkinleştirin.

Projeyi başka bir bilgisayara taşırken bu sorunu önlemek için **Proje › Medyaları projeye paketle…** kullanın. Bu, medyaları proje dosyasının içine kopyalar.

### Proxy'ler (düzenleme için hafif sürümler)

Proxy, büyük bir videonun 540p çözünürlükteki hafif bir kopyasıdır; yalnızca önizlemenin daha akıcı olması için kullanılır. Dışa aktarma her zaman özgün dosyayı kullanır.

- Proxy oluşturmak için kitaplıktaki videoya sağ tıklayın ve **Düzenleme proxy'si üret (540p)** seçeneğini seçin.
- Bir proxy'yi silmek için **Proxy'yi sil** seçin.
- Monitörde **Önizlemede proxy kullan** seçeneği proxy kullanımını açar ya da kapatır.
- **Araçlar › Ayarlar…** bölümünde, 1080p'den büyük videolar için proxy'lerin otomatik üretilmesini isteyebilirsiniz.

## Zaman çizelgesinde düzenleme

Zaman çizelgesi, videonun soldan sağa doğru birleştirildiği yerdir. **İmleç** (dikey bir çizgi), önizlemede görülen anı gösterir. Parçalara yerleştirilen medyalara **klip** denir.

### Zaman çizelgesine medya yerleştirme

![Zaman çizelgesi parçalarına yerleştirilmiş video, ses ve metin klipleri.](imagens/en/colocar.jpg)

- Kitaplıktan bir medyayı bir parçaya sürükleyin.
- Ya da kitaplıkta medyayı seçin ve araç çubuğundaki **Zaman çizelgesine ekle** düğmesine tıklayın. Görüntüler ve sesler imlecin konumuna eklenir: görüntü serbest bir görüntü parçasına, yoksa boş bir video parçasına gider; ses ise o aralıktaki serbest bir ses parçasına gider. Hiçbiri uygun değilse program yeni bir parça oluşturur.

### Taşıma, kırpma ve bölme

![Bölme, Hız… ve Sil ve boşluğu kapat seçenekleriyle bir klibin bağlam menüsü.](imagens/en/mover.jpg)

- **Taşıma**: klibi parçada başka bir yere ya da aynı türdeki başka bir parçaya sürükleyin.
- **Başı veya sonu kırpma**: klibin kenarını sürükleyerek kullanılan aralığı kısaltın veya uzatın.
- **Böl**: imleci istediğiniz noktaya getirin ve araç çubuğundaki **Böl** düğmesine tıklayın veya S tuşuna basın. Klip o noktada iki parçaya ayrılır.
- **Kesimleri birleştir** (Düzenle menüsü): bölünmüş bir klibin iki parçasını yeniden birleştirir. İmleci kesim noktasının üzerine getirin; yalnızca iki parça aynı medyanın devamıysa ve farklı ayarları yoksa çalışır.
- **Sil**: klibi seçin ve Delete tuşuna basın. Ayrıca **Seçimi sil** düğmesini de kullanabilirsiniz.
- **Sil ve boşluğu kapat**: klibi siler ve sonraki klipleri boşluğu doldurmak için kaydırır. Shift+Delete kullanın.
- **Kırp ve yakınlaştır**: bir video veya görüntü klibi seçin ve zaman çizelgesi araç düğmelerindeki kırpma düğmesine tıklayın. Açılan pencerede, videoda kalması gereken alanı belirlemek için kare üzerinde sürükleyin: alanı taşımak için içinde sürükleyin, boyutunu değiştirmek için köşe ve kenar tutamaçlarını kullanın, başka bir alan çizmek için dışında sürükleyin. Zaman çubuğu, referans kare seçmek için klip boyunca ilerler. **En boy oranı** kısmında **Boş**, proje oranı, özgün oran veya sabit bir oran (16:9, 9:16, 1:1, 4:3, 3:4, 4:5) seçin; sabit oranda yalnızca köşeler boyutu değiştirir. **Boyut**, alanın video pikselleriyle boyutunu gösterir. **Uygula** tıklandığında işaretli alan ortalanarak kareyi kaplayacak şekilde büyütülür; oranı projenin oranından farklıysa kenarlarda şeritler kalır. Klibin döndürme ile konum ve ölçek anahtar kareleri kaldırılır; proje boyutu değişmez. **Sıfırla** tüm kareye geri döner. Ctrl+Z geri alır.
- **Basit metin ekle**: zaman çizelgesi araç düğmelerindeki **T** düğmesi, imlecin konumuna basit bir metin ekler ve yazıp biçimlendirebilmeniz için Özellikler'deki **Metin** sekmesini açar.
- **Çizim araçları**: şekil düğmesi **Dikdörtgen**, **Ok**, **Elips**, **Üçgen**, **Çizgi** ve **Çokgen** içeren bir menü açar. Seçilen şekil, boş bir grafik parçasında imlecin konumuna 5 saniyelik olarak eklenir ve boyut, renk ile kenarlık ayarları için Özellikler'deki **Video** sekmesi açılır.
- **Kopyala, kes, yapıştır ve çoğalt**: Ctrl+C, Ctrl+X, Ctrl+V ve Ctrl+D kullanın. Yapıştırılan klip imlecin konumuna gider.

### Mıknatıs ve basamaklı düzenleme

![Hizalama mıknatısı açık durumdayken zaman çizelgesi araç çubuğu.](imagens/en/ima.jpg)

- **Hizalama mıknatısı** (tuş N): açıkken klip diğer kliplerin kenarlarına ve imlece "yapışır"; bu da parçaları boşluk bırakmadan birleştirmeyi kolaylaştırır. Düğme araç çubuğundadır.
- **Basamaklı düzenleme (ripple)**: açıkken bir klibi taşımak veya kırpmak, sonraki klipleri iter ve boşluk bırakmaz.

### Parçalar

![Parça ekle düğmesi açık, parça türleriyle birlikte.](imagens/en/trilhas.jpg)

Parçalar, zaman çizelgesindeki yatay çizgilerdir. Parça eklemek için **Parça ekle** düğmesine tıklayın ve türü seçin (siz ya da program tarafından oluşturulan her yeni parça en üste, diğer tüm parçaların üstüne eklenir):

- **Video parçası**
- **Ses parçası**
- **Görüntü parçası**
- **Metin parçası**
- **Altyazı parçası**
- **Efekt parçası**

Her parçanın solundaki başlığında üç düğme bulunur:

- **Gizle**: parçayı önizlemede gizler.
- **Sessiz**: ses parçasını sessize alır.
- **Kilitle**: parçada değişiklik yapılmasını engeller; hazır olan şeyleri karıştırmamak için.

Parça adına sağ tıklayarak **Parçayı yeniden adlandır…** veya **Parçayı kaldır** seçeneklerine ulaşın. Parçaların sırasını değiştirmek için parça adını yukarı ya da aşağı sürükleyin (ya da aynı menüdeki **Parçayı yukarı taşı** ve **Parçayı aşağı taşı** seçeneklerini kullanın). Üstteki parça önde görünür.

### Gruplama ve bağlama

- **Grupla** (Ctrl+G): birkaç klibi birlikte hareket edecek şekilde birleştirir. Ayırmak için **Grubu çöz** (Ctrl+Shift+G) kullanın.
- **Ses ve videoyu bağla**: bir videonun sesi videoyu takip eder. Ayırmak için **Ses ve videonun bağlantısını kaldır** kullanın.

### Klip hızı

Klibe sağ tıklayın ve daha hızlı ya da daha yavaş yapmak için **Hız…** seçeneğini seçin. Özellikler'deki **Video** sekmesinde hız listesi 0,25× (ağır çekim) ile 8× (hızlandırılmış) arasında değişir.

### Klipleri etkinleştirme ve devre dışı bırakma

![Zaman çizelgesinde solmuş ve ⊘ simgesi taşıyan devre dışı bırakılmış klip.](imagens/en/ativar.jpg)

Klibe sağ tıklayın ve **Klibi etkinleştir/devre dışı bırak** seçeneğini seçin. Devre dışı bırakılan klip zaman çizelgesinde kalır (solmuş ve ⊘ simgeli), ancak oynatmada ve dışa aktarmada görünmez ve ses çıkarmaz.

### Ayarlama katmanları, birleşik klipler, bölünmüş ekran ve çoklu kamera

![Proje menüsü: ayarlama katmanı, birleşik klip, bölünmüş ekran ve çoklu kamera seçenekleriyle.](imagens/en/camadas.jpg)

- **Ayarlama katmanı** (**Proje › Ayarlama katmanı ekle**): imlecin konumunda bir efekt parçasına 5 saniyelik bir klip ekler. Bu klibe uygulanan efektler ve renk düzeltmesi, klibin süresi boyunca **altındaki tüm parçalar** için geçerlidir. Katmanı seçin ve **Efektler** ile **Renk** sekmelerinden efekt ekleyin. Katmanın opaklığı efektin yoğunluğunu ayarlar, maskeler ise alanı sınırlar. Katmanı herhangi bir klip gibi uzatabilir veya taşıyabilirsiniz.
- **Birleşik klip** (**Proje › Birleşik klip oluştur…** veya bağlam menüsü): seçili klipleri (bağlı sesleriyle birlikte) tek bir klipte birleştirir; bu klip tek bir öğe gibi taşınır, kesilir ve efekt alır. Özgün parçalar ve konumlar klibin içinde saklanır. **Bileşik klibi geri al** klipleri, yeni parçalarda ve yalnızca birleşik klibin gösterdiği aralıkla zaman çizelgesine geri koyar. Birleşik klibin sesi yalnızca normal hızda çalar.
- **Bölünmüş ekran** (**Proje › Bölünmüş ekran**): her biri farklı bir parçada olan 2 ila 4 video veya görüntü klibi seçin ve bir şablon belirleyin: **2 yan yana**, **2 üst üste**, **3 sütun**, **3 şerit**, **1 büyük ve 2 küçük** veya **4 ızgara**. Her klip (parça sırasına göre, yukarıdan aşağıya) karenin kendi bölümünü kaplayacak şekilde büyütülür ve fazlalığı kırpılır. Konumu ve kırpmayı sonradan Video sekmesinde ayarlayın.
- **Çoklu kamera** (**Proje › Çoklu kamera**): her kamerayı senkronize edilmiş olarak bir video parçasına yerleştirin (örneğin **Sese göre senkronize et** ile). Oynatma sırasında veya durmuşken, **imlecten itibaren** o kamerayı göstermek için **Kamera 1** ile **Kamera 4** arasından seçim yapın (zaman çizelgesi odaktayken Alt+1 ila Alt+4): program tüm kameraları imlecin olduğu yerde keser ve diğerlerini devre dışı bırakır. Kamera 1, imlecin altında klibi bulunan en üstteki video parçasıdır. Ses değişmez.

### Klip rengi

Klipleri görsel olarak ayırt etmek için bir veya birkaç klip seçin, sağ tıklayıp **Klip rengi** seçeneğini belirleyin. Renk projeye kaydedilir ve Ctrl+Z ile geri alınabilir. Varsayılan renge (video, görüntü, ses veya metin) dönmek için **Otomatik (türe göre)** seçeneğini seçin.

Klip renkleri içeren projeler 1.3 biçimini kullanır. Programın önceki sürümleri bu projeleri bir uyarıyla açar ve renkleri yok sayar.

### İşaretçiler

İşaretçiler, zaman cetvelinde önemli noktaları, örneğin bir konuşmanın başlangıcını not etmek için kullanılan hatırlatıcılardır.

- İmleci konumlandırın ve **İşaret ekle** düğmesine tıklayın veya M tuşuna basın.
- İşaretçiye sağ tıklayarak **İşaretçiyi yeniden adlandır…** veya **İşaretçiyi kaldır** seçeneklerine ulaşın.

### Zaman çizelgesini yakınlaştırma

Araç çubuğundaki yakınlaştırma düğmelerini ya da kısayolları kullanın:

- Yakınlaştır: Ctrl + artı tuşu (veya sayısal tuş takımındaki +)
- Uzaklaştır: Ctrl + eksi tuşu (veya sayısal tuş takımındaki -)
- Pencereye sığdır: Shift+Z

### Geri alma ve yineleme

- **Geri al** (Ctrl+Z) ve **Yinele** (Ctrl+Y veya Ctrl+Shift+Z) son işlemleri geri alır ve yeniden uygular.
- Özellikler'deki **Geçmiş** sekmesi yapılan işlemlerin listesini gösterir. Projeyi o noktaya döndürmek için birine tıklayın.

### Video içinde gezinme

- Boşluk: oynatır veya duraklatır.
- Sol ve sağ oklar: bir kare geri ya da ileri gider.
- Shift ile oklar: bir saniye geri ya da ileri gider.
- Yukarı ve aşağı oklar: önceki kesime ya da sonraki kesime gider.
- Home ve End: başa ya da sona gider.

## Görsel efektler, metin ve geçişler

Efekt uygulamak için zaman çizelgesinde klibi seçin ve özellikler sekmelerini kullanın. Ayrıca **Efektler**, **Renk** ve **Geçişler** gibi kitaplık bölümlerini de kullanabilirsiniz: bir öğeye çift tıklayarak imleçteki konuma ya da seçili klibe uygulayın, veya **Seçili klibe uygula** düğmesini kullanın. Efektler ve geçişler resimler, çıkartmalar ve metinler için de geçerlidir; **Renk** sekmesi ise resimlerin ve çıkartmaların renklerini ayarlar. Bir klip eklediğinizde özellikler paneli kendiliğinden doğru sekmede açılır: metinler için **Metin**, videolar, resimler ve çıkartmalar için **Video**, sesler için **Ses**.

![Geçişler kitaplığı, monitör ve zaman çizelgesinin yanında.](imagens/en/transicoes.jpg)

**Efektler** bölümü kitaplıkta hazır video efektlerini küçük resimlerle gösterir ve kategorilere göre ayırır (küçük resimlerin üstündeki listeden kategori seçin): **Eğilimler**, **Açılışlar**, **Kapanışlar**, **Aşk**, **Parti**, **Kenarlık**, **Vurgu**, **Bozulma**, **Dijital arıza**, **Titreme**, **Grunge**, **Büyüteç**, **Işık**, **Retro**, **Titrek**, **Slaytlar**, **Bölünmüş ekran**, **Zamanlayıcı**, **Görüntüleyici** ve **Yardımcı araçlar** (bulanıklaştırma, keskinleştirme, vinyet, chroma key ve diğer temel efektler). Her küçük resim efekti gerçek bir video karesine uygulanmış halde gösterir; **Titrek** gibi hareket efektlerinde küçük resim, hareketi belirtmek için komşu anları üst üste bindirir. Efektler klibin süresine göre canlandırılır: **Açılışlar** videoyu klibin başında ortaya çıkarır, **Kapanışlar** videoyu sonunda gizler ve **Zamanlayıcı** klibin süresini takip eder. Uygulandıktan sonra efekt, özelliklerin **Efektler** sekmesinde görünür; orada stili, yoğunluğu, hızı, rengi ve diğer ayarları seçersiniz.

**Filtreler** bölümü (**Efektler**in yanında) klibin rengini, havasını ve stilini tek seferde değiştiren hazır görünümler sunar; her parametreyi tek tek ayarlamanız gerekmez. Küçük resimlerin üstündeki listeden kategori seçin: **Temel**, **Öne çıkanlar**, **Tek renkli**, **Yaşam tarzı**, **Sinematik**, **Retro**, **İlkbahar**, **İç mekânlar**, **Gece** ve **Yaratıcı**. Her küçük resim filtreyi bir plajdaki gerçek bir video karesine uygulanmış halde gösterir. Klibi seçin ve filtreye çift tıklayın (ya da **Seçili klibe uygula** düğmesini kullanın). Filtre, yaygın efektlerden oluşur (renk ayarları, eğriler, renk tekerlekleri, vinyet, tanecik, yumuşak parlaklık); bunlar özelliklerin **Efektler** sekmesinde görünür ve orada her birini ayarlayabilir ya da kaldırabilirsiniz.

### Video sekmesi

![Klibin özelliklerindeki Video sekmesi; dönüşüm ve 3B ayarlarıyla.](imagens/en/aba-video.jpg)

Bu sekme klibin hareket ve zaman ayarlarını bir araya getirir:

- **Dönüşüm**: X ve Y konumu, ölçek, döndürme ve opaklık. Her değerin yanındaki ◇ düğmesi bir anahtar kare oluşturur. Bunu doğrudan monitörde de yapabilirsiniz: klip zaman çizelgesinde seçiliyken, taşımak için videonun içinde sürükleyin, döndürmek için kutunun üstündeki yuvarlak tutamacı sürükleyin (Shift ile 15'er derece) ve resimlerde, çıkartmalarda, videolarda ve şekillerde boyutunu değiştirmek için bir köşesini sürükleyin. Metinler yalnızca taşınabilir ve döndürülebilir.
- **Anahtar kareler**: bir anahtar kare belirli bir andaki değeri saklar. Anahtar kareler olduğunda program değeri aralarında kademeli olarak değiştirir. Aralarında gezinmek için **Önceki anahtar kare** ve **Sonraki anahtar kare** düğmelerini, eğriyi seçmek için **İnterpolasyon** ayarını kullanın: Yumuşak (giriş ve çıkış), Doğrusal, Hızlanıyor, Yavaşlatılıyor veya Koru (sıçrama).
- **3B (perspektif)**: X ekseninde dönüş, Y ekseninde dönüş ve derinlik; klibe derinlik hissi vermek için. **3B kart çevirme** düğmesi klibi bir kart gibi döndürür. Bu, tam bir 3B modeli değildir.
- **Hazır animasyonlar**: sola kaymak, yakınlaşarak belirmek, Ken Burns (yavaş yakınlaştırma), nabız, döndürme, sallanma, zıplama ve belirip kaybolma gibi uygulanmaya hazır hareket efektleri.
- **Kırpma**: videonun kenarlarını soldan, üstten, sağdan ve alttan keser. Denetimler yalnızca kenarları gizler; proje boyutu aynı kalır. Videonun gerçekten kırpılmış boyutta olması için **Kırpmayı videoya uygula** düğmesine tıklayın: proje, orijinal videonun piksellerinde kırpılan alanın boyutunu alır (soldan %25 kesilmiş bir 1920×1080 kayıt 1440×1080 olur), kırpılan alan kareyi doldurur ve dışa aktarma bu boyutlarda yapılır. Metinler ve diğer klipler de buna uyar. Klip döndürülmüş olmamalı ve konum ya da ölçek anahtar karelerine sahip olmamalıdır. Ctrl+Z geri alır.
- **Miks**: Çarp, Ekran, Üst üste bindir, Yumuşak ışık, Ekle, Karart, Açma ve Fark gibi diğer katmanlarla karışım modu.
- **Solma**: **Kademeli giriş** ve **Kademeli çıkış**, 0 ile 10 saniye arasında; klibin yumuşakça belirmesini ve kaybolmasını sağlar.
- **Hız**: hazır hızlar veya başka bir hız. 1×'in altında **Yumuşatılmış ağır çekim** seçeneği, sıçramaları azaltmak için komşu kareleri karıştırır. **Ters oynat** klibi sonundan başına doğru gösterir; bağlı ses de ters çevrilir (klibin bağlam menüsünde de bulunur; klip zaman çizelgesinde ◀ simgesi alır). Dondurulmuş kareler için geçerli değildir. Uzun videolarda ters oynatmanın akıcı olması için proxy kullanın.
  - **Optik akış ile ağır çekim** (interpolasyon): 1×'in altında, hareketi izleyerek ara kareler oluşturur; basit karıştırmadan daha akıcı görünür. Model gerektirmez, ancak oynatmayı ve dışa aktarmayı yavaşlatır.
  - **Eğri**: hız eğrisi (speed ramping). Klibin içinde hızlanıp yavaşlaması için **Montaj**, **Kahraman**, **Mermi**, **Zıplama**, **Hızlandır** veya **Yavaşlat** seçin; klibin süresini ya da kullanılan video bölümünü değiştirmez. **Sabit (eğri yok)** normal hıza döndürür. Eğri uygulanmışken klibin sesi kapanır. Klibi kırpmak ya da bölmek de sabit hıza döndürür.
  - **Hareket bulanıklığı**: konum, ölçek ya da döndürme anahtar karelerle canlandırıldığında hareket izi. %100'de iz, tam bir karelik aralığı kaplar.
- **Kareyi dondur**, **Bölümü tekrarla**, **Kareyi doldur**, **90° döndür** ve yatay ile dikey **Aynala**.
- **Giriş geçişi**: bu klip ile aynı izde ondan önce gelen klip arasında bir geçiş uygular. Bunun için iki klibin birbirine bitişik olması gerekir. Geçişi ve **Geçiş süresini** seçersiniz. Önünde bitişik bir klip yoksa (tek başına bir resim, çıkartma veya metin), geçiş bir giriş geçişidir: klibin başında başlar ve onu alttaki izlerin üzerinde ortaya çıkarır.

- **Kamera izleme**: **Kafa** veya **Gövde** seçin; sanal bir kamera kişinin bu bölümünü takip eder. Ayarlayın:
  - **Otomatik kesme (yakınlaştırma)**: görüntüyü hedefe yaklaştırır.
  - **Hareketi takip et**: kameranın hedefi ne kadar takip ettiği (%0'da merkezde kalır).
  - **Sallama**: hedefin etrafında kamera titremesi.
  - **Bulanık arka plan**: kişi dışında kalan her şeyi bulanıklaştırır.

  Kamera izleme, **YZ** sekmesindeki kişi kesme modelinin aynısını kullanır (henüz yoksa **YZ modelleri** bölümünden kurun). Model yoksa ya da karede kişi yoksa kamera merkezde kalır ve arka plan bulanıklaştırılmaz. Efekt, **Efektler** sekmesindeki uygulanan efektler listesinde de görünür.
- **Retuş**: kişinin yüzünü kare kare retuşlar. Klibe eklemek için **Güzellik**, **Makyaj** veya **Yüzleri bulanıklaştır** düğmesine tıklayın; ayarlar hemen altında görünür.
  - **Yüzleri bulanıklaştır**: her karede yüzü bulur ve **Bulanıklaştırma**, **Pikselleştir** ya da **Siyah şerit** ile gizler. **Yoğunluk** ve **Alan boyutu** değerlerini ayarlayın. Kare başına bir yüzle çalışır.
  - **Güzellik**: **Cilt · yumuşatma** ve **Cilt · aydınlatma**, **Mimik çizgileri** ve **Göz altı torbaları** (bu bölgeleri yumuşatır) ile biçim ayarları: **Yüz · incelt**, **Göz · büyüt**, **Burun · incelt**, **Ağız · boyut** ve **Kaşlar · kaldır** (negatif değerler tersini yapar).
  - **Makyaj**: hazır bir **Görünüm** seçin (Doğal, Glamour, Gece veya Pembemsi) ya da **Yok**, ve her ögeyi ayarlayın: **Kirpikler**, **Göz farı**, **Göz kalemi**, **Kaşlar**, **Ruj**, **Allık**, **Anahat**, **Vurgular**, **Göz rengi** ve **Çiller**. Göz farı, kaşlar, ruj, allık ve iris kendi rengine sahiptir. Değeri %0'ın üstünde olan bir öge kendi değerini ve rengini kullanır; %0 ise görünümün tanımladığı değer geçerlidir.

Retuş **Face Mesh V2** modelini kullanır; bu model yüzdeki 478 noktayı bulur. **Araçlar › YZ modelleri › Modelleri indir…** menüsünden kurun (yaklaşık 5 MB). Kişi kesme modeli kuruluysa, kafanın karedeki yerini bulmaya yardımcı olur. Face Mesh modeli yoksa ya da görünür bir yüz yoksa kare olduğu gibi kalır. Retuş, yüz önden ve görüntünün önemli bir bölümünü kaplıyorsa en iyi sonucu verir.

Kullanılabilir geçişler: Düz kesme, Çözündürme, Karartıp aydınlatma (solma), Yakınlaştırma, Kaydırma (sola, sağa, yukarı ve aşağı), İtme (sola ve sağa), Perde (sola, sağa, yukarı ve aşağı), Daire, Elmas, Saat ve Panjurlar.

### Efektler

![Kitaplıkta kategoriye göre video efektleri ve Özellikler bölümündeki Efektler sekmesi.](imagens/en/efeitos.jpg)

**Efektler** sekmesinde iki bölüm vardır. Üstte, her efektin bir küçük resminden oluşan bir ızgara bulunur; bu küçük resimler sonucu gerçek bir video karesi üzerinde gösterir. Efekti klipe eklemek için bunlardan birine tıklayın. Altta, efektlerin işlendiği sırayla **Uygulanan efektler** listesi yer alır. Listedeki her efektin ayarları için kaydırıcıları vardır; ayrıca **Yukarı taşı**, **Aşağı taşı** ve **Efekti kaldır** düğmeleri bulunur. Adının solundaki ok, ayarları gösterir veya gizler. Varsayılan değere dönmek için bir kaydırıcıya çift tıklayın. Renk ayarlarında, kaydırıcının altındaki renkli şerit değerin etkisini gösterir (örneğin, sıcaklıkta mavi ile turuncu arası).

Kullanılabilir görsel efektler:

- **Bulanıklaştırma**, **Keskinlik**, **Vinyet**, **Siyah beyaz**, **Sepya**, **Negatif**, **Pikselleştir**, **Tanecikli**, **Posterleştir** ve **Yumuşak parıltı**.
- **Chroma key**: yeşil, mavi veya seçtiğiniz başka bir renkteki arka planı kaldırır. Tolerans, geçiş yumuşaklığı, kenarların yumuşatılması, renk yansımasının kaldırılması ve arka planı şeffaf bırakma ya da düz renkle doldurma seçeneklerine sahiptir.
- **Kenarları iyileştir**: şeffaflığın kenarını daraltır veya genişletir, kenar renklerini yumuşatır ve temizler. Chroma key'den veya bir maskeden sonra kullanın.
- **360° yeniden çerçevele**: 360° bir videoyu (eşdikdörtgen, genişliği yüksekliğinin iki katı olan) normal bir görünüme dönüştürür. **Yön**, **Eğim**, **Dönüş** ve **Görüş alanı** ayarlarını yapın ve **Görünüm oranı** seçin (16:9, 9:16, 1:1, 4:3 veya 4:5). Sanal kameranın videoda hareket etmesi için bu değerlere anahtar kareler ekleyin.
- **Lens düzeltme**: geniş açılı lenslerin ve aksiyon kameralarının (negatif değerler) ya da teleobjektiflerin (pozitif değerler) düz çizgilerde yarattığı eğriliği düzeltir. **Kenarları gizlemek için yakınlaştır** görüntüyü büyüterek boş köşeleri ortadan kaldırır.
- **Video gürültü azaltma**: az ışıkta yapılan kayıtların tanecikliliğini yumuşatır. **Ayrıntıları koru** daha fazla dokuyu korur.
- **Ses görselleştirici**: bir müziğin sesiyle hareket eden çubuklar (normal veya aynalı) ya da bir dalga. Eklerken kitaplıktan müziği seçin; müziğin zaman çizelgesinde olması gerekir. Çubuk sayısını, yüksekliğini, rengini ve opaklığını ayarlayın. Bir video veya resim klibinde kullanın (örneğin, bir arka plan).

**Efektler** ve **Renk** sekmelerinde **Monitörde öncesi/sonrası karşılaştır** seçeneği, karşılaştırma yapabilmeniz için monitördeki bir çizginin solunda efektsiz ve renk düzeltmesiz videoyu gösterir. Bölmeyi değiştirmek için çizginin tutamacını sağa veya sola sürükleyin.

Klibe zaten uygulanmış seçeneklerin kartlarında kenarlık vurgulanır. Uygulanmış bir karta çift tıklamak seçeneği kaldırır: efekti kaldırır veya bir renk ön ayarında, o ön ayarın oluşturduğu ayarları kaldırır (siz bunları değiştirmediyseniz).

### Renk

![Seçili klibin ayarlarıyla Renk paneli.](imagens/en/cor.jpg)

**Renk** sekmesi **Ön ayarlar** ile başlar: Siyah beyaz, Noir, Sinema, Canlı, Sıcak, Soğuk, Soluk, Retro ve Açık ve ferah. Stili klibe uygulamak için bir küçük resme tıklayın; küçük resim, stilin gerçek bir video karesine uygulanmış halini gösterir. Ön ayar, uygulanan düzeltmeler listesine sıradan ayarlar olarak eklenir; bunları değiştirebilir veya kaldırabilirsiniz. **Geri al** (Ctrl+Z) hepsini bir seferde geri getirir.

Aşağıda, **Renk araçları** bölümünde (ve kitaplıktaki **Renk** bölümünde) renk düzeltme araçları bulunur:

- **Renk ayarları**: pozlama, parlaklık, kontrast, doygunluk, sıcaklık, renk tonu (yeşil veya macenta), ton, gölgeler ve vurgular.
- **Beyaz dengesi**: nötr gri olması gereken rengi belirtin; program baskın rengi düzeltir.
- **Eğriler**: tüm videonun ve kanal başına (kırmızı, yeşil ve mavi) ton eğrileri.
- **Renk çarkları**: gölgeler, orta tonlar ve vurgular için ayrı ayrı ayar.
- **3D LUT (.cube)**: videoya stil vermek için sık kullanılan, .cube biçimindeki bir renk tablosunu uygular. Yoğunluğu kaydırıcıyla seçin.
- **HSL**: her renk aralığının (kırmızı, turuncu, sarı, yeşil, camgöbeği, mavi, mor ve macenta) tonunu, doygunluğunu ve parlaklığını diğerlerine dokunmadan ayarlar; örneğin yalnızca gökyüzünün mavisini. Griler, siyah ve beyaz değişmez.
- **HDR**: görünüm HDR, gölge ve vurguları geri kazandırır ve ayrıntıları güçlendirir. Yoğunluk, gölgeler, vurgular, ayrıntılar ve canlılık ayarlarına sahiptir.
- **Renk eşleştir**: bir klibin rengini ve kontrastını başka bir klibinkine eşitler. Klibi seçin ve **YZ** sekmesinde **Rengi önceki kliple eşleştir** seçeneğini kullanın: program her klipten üç kareyi karşılaştırır ve kanal başına kazanç ve kaydırma ile efekti oluşturur. Ara bir değer için **Yoğunluğu** ayarlayın.

### Maskeler, izleme ve sabitleme

![Kompozisyon sekmesi; maskeler, hareket izleme ve sabitleme.](imagens/en/mascaras.jpg)

Bu özellikler **Kompozisyon** sekmesinde bulunur. Videolar, resimler, metinler ve grafik öğeler için çalışırlar.

- **Maskeler**: **+ Dikdörtgen**, **+ Elips** veya **+ Serbest** ile bir şekil oluşturun (serbest çizimde noktalar, monitörde Ctrl+tıklama ile). Maske, klipte görünen kısmı kırpar. Maskeleri toplayabilir, çıkarabilir veya kesiştirebilir, **Maskeyi ters çevir** ile tersine çevirebilir ve konturu yumuşatabilirsiniz.
- **Renk maskesi (yalnızca efektler)**: işaretlendiğinde maske klibi kırpmaz; renk düzeltmesini ve efektleri yalnızca kendi alanıyla sınırlar (örneğin, yalnızca yüzü aydınlatmak ya da yalnızca bir tabelayı bulanıklaştırmak). Maskenin yumuşatılmış kenarı geçişi sağlar.
- **Şekil anahtarı**: **◇ Şekil anahtarı** düğmesiyle maske zaman içinde şekil değiştirir.
- **Hareket izleme**: monitörde bir nesneyi işaretleyin, **İzle** düğmesine tıklayın ve program o nesneyi takip eder. Ardından başka bir klip, **Takip et** seçeneğiyle hareketi takip edebilir. Kapatmak için **Bırak** kullanın.
- **Sabitleme**: **Analiz et ve sabitle** kameranın hareketini ölçer ve titremeleri telafi eder. Görüntünün **Yumuşaklık** ve **Büyütme** değerlerini ayarlayın. Geri almak için **Sabitlemeyi kaldır** kullanın.

### Grafik öğeler ve şekiller

![Kitaplıktaki Grafik Öğeler bölümü, şekiller ve çıkartmalarla.](imagens/en/graficos.jpg)

Kitaplıktaki **Grafik Öğeler** bölümünde bir şekle çift tıklayarak onu imleç konumuna ekleyin. Kullanılabilir şekiller: Dikdörtgen, Yuvarlatılmış dikdörtgen, Daire, Çizgi, Ok, Yıldız, Altıgen, Konuşma balonu ve Kalp. Dolguyu ve kontur rengini **Kompozisyon** sekmesinde ayarlayabilirsiniz.

Ayrıca **SVG içe aktar…** düğmesiyle bir vektör grafik içe aktarabilirsiniz.

**Çıkartmalar** bölümünde, kurulu paketlerin çıkartmaları görünür. Program, **Temel** paketiyle birlikte gelir; bu pakette 96 çıkartma vardır: yaygın kullanımlı olanlar (oklar, vurgu dairesi, doğru ve yanlış, konuşma balonları, kalp, yıldız, emojiler, **Abone ol** ve **Beğen** düğmeleri, **Yeni** ve **İndirim** gibi rozetler ve diğerleri), geometrik şekiller (daire, kare, dikdörtgen, üçgen, eşkenar dörtgen, beşgen ve altıgen), üst kısmı kare, yuvarlak, altıgen, eşkenar dörtgen, yıldız, kalp veya üçgen olan harita iğneleri ve kentteki ilgi noktalarının iğneleri (havalimanı, otobüs durakları, tren ve metro, hastane, polis, itfaiye, okul, müze, park, restoran, otel ve diğerleri). Bu paket kaldırılamaz, ancak dışa aktarılabilir. Birine tıklayarak 3 saniye boyunca, boyutu %40 olacak şekilde (Video sekmesinde ayarlanabilir), serbest bir görüntü parçasında (ya da **Çıkartmalar** adlı yeni bir parçada) imleç konumuna ekleyin. Görüntü ayrıca kitaplığa, **Çıkartmalar** kategorisine de eklenir.

### Metinler ve altyazılar

![Kitaplıktaki Metinler bölümü ve seçili başlığın Metin sekmesi.](imagens/en/textos.jpg)

### Metin ekleme

Kitaplıktaki **Metinler** bölümünde, bir şablona çift tıklayarak onu imleç konumuna ekleyin:

- **Düz metin**: yumuşak gölgeli kalın metin.
- **Başlık**: ortada büyük başlık, yakınlaşarak giriş yapar.
- **Alt şerit (lower third)**: sol alt köşede ad ve unvan; kutu ve vurgu çubuğuyla.
- **Kayan jenerik**: klip süresince ekranda yukarı doğru kayan jenerik listesi.
- **Altyazı**: altyazı parçasında, karenin altında koyu kutuyla altyazı.

Düzenlemek için metni zaman çizelgesinde seçin. Özellikler bölümündeki **Metin** sekmesinde şunlar bulunur:

- **İçerik**: metnin kendisi. Satır sonu için Enter tuşuna basın.
- **Yazı tipi**: Windows yazı tipleri ya da **+ Yazı tipi** ile programa eklenen yazı tipleri (.ttf veya .otf dosyaları).
- **Kalın**, **İtalik** ve **Altı çizili**.
- **Renkler**: metnin, konturun, arka plan kutusunun ve gölgenin renkleri. Rengi tanımlamak için #RRGGBB ya da #AARRGGBB biçimini kullanın.
- **Hizalama** ve **Dayanak noktası**.
- **Giriş animasyonu** ve **Çıkış animasyonu**: örneğin solma, kayma veya yakınlaştırma.

Metnin konumu, ölçeği, dönüşü ve opaklığı **Video** sekmesindedir.

Hazır bir metni (stil, animasyonlar ve süre dahil) yeniden kullanmak için metni seçin ve Metinler bölümünde (ya da klibin bağlam menüsünde) **Seçili metni başlık olarak kaydet…** seçeneğini kullanın. Metin **Kaydedilmiş başlıklar** altında görünür; onu seçip **Kayıtlı başlık ekle** düğmesine tıklayarak imleç konumuna ekleyin. Kurulu paketlerdeki başlıklar aynı listede görünür.

### Altyazılar

Altyazılar, zamanlamalı metinlerdir ve altyazı parçasında düzenlenir. Bunlarla çalışmak için:

- **Araçlar › Altyazıları içe aktar (SRT/VTT)…**: hazır bir altyazı dosyasını getirir.
- **Araçlar › Altyazıları dışa aktar (SRT/VTT)…**: projenin altyazılarını SRT veya VTT dosyası olarak kaydeder.
- **Araçlar › Altyazı düzenleyici**: tüm altyazıları görmek ve düzenlemek için bir pencere açar. Metni ve zamanlamaları ekleyebilir, kaldırabilir ve düzenleyebilir, belirli bir altyazıya gidebilir ve hepsini saniye cinsinden tek seferde kaydırabilirsiniz.
- **Altyazı üret**: konuşmadan otomatik altyazı oluşturur. Yapay zekâ bölümüne bakın.

Videoyu dışa aktarırken, altyazı dosyasını videonun yanına kaydetmek ya da altyazıları videonun üzerine işlemek (gömülü altyazılar) arasında seçim yapabilirsiniz.

## Ses

### Ses miksajı

Miksajı **Araçlar › Ses miksajı** yolundan ya da araç çubuğundaki düğmeyle açın. Her ses parçası için bir sütun gösterir ve şunları içerir:

- **Ses düzeyi** (fader) ve **kaydırma** (sol ve sağ). Varsayılana dönmek için fader'a ya da kaydırmaya çift tıklayın.
- **M** (sessiz): parçayı sessize alır.
- **S** (solo): yalnızca solo yapılmış parçaların çalmasını sağlar.
- Oynatma sırasında hareket eden seviye ölçerler.

### Klip Ses sekmesi

![Dalga formu, ses düzeyi ve normalleştirme ile Klip Ses sekmesi.](imagens/en/aba-audio.jpg)

Bir ses klibi veya sesli bir video seçin ve **Ses** sekmesini kullanın:

- **Ses dalga formu**: sekmenin üst kısmında klibin sesi görünür, zaman çizelgesi imleci kırmızıdır. Sesin başka bir anına geçmek için üzerine tıklayın veya sürükleyin; zaman çizelgesi imleci ve monitör takip eder.
- **Ses düzeyi**: %100, özgün ses düzeyidir. ◇ düğmesiyle bir ses düzeyi anahtar karesi oluşturabilirsiniz. Böylece örneğin bir konuşma sırasında müziği kısabilirsiniz.
- **Kademeli giriş** ve **Kademeli çıkış**: sesin yumuşakça başlaması ve bitmesi için 0 ila 10 saniyelik geçişler.
- **Ses yüksekliğini normalleştir**: ses düzeyini bir **Loudness hedefi**ne ayarlar (varsayılan EBU R128 standardı), güvenli bir tepe değerini aşmadan. Uygulamadan önce **Loudness hedefi** seçin.
- **Sessizlikleri kaldır**: klipteki sessiz bölümleri keser. **Eşik** değerini ayarlayın; bu değerin altındaki ses sessizlik sayılır. Ayrıca sessizliğin **En kısa süre** değerini belirleyin.
- **Vuruşlar**: bir müzik seçiliyken **Vuruşları işaretle**, her vuruşa bir işaret ekler. **Videoları vuruşlarda kes** ise bu müzikle birlikte çalan video ve görüntü kliplerini her vuruşta böler (ritme uygun montajlar için). **Hassasiyet** değerini ayarlayın: daha yüksek değer daha fazla vuruş bulur.
- **Konuşma sırasında kıs**: bir müzik seçiliyken bu düğmeye tıklayın; program, diğer izlerde konuşma olan bölümlerde (anlatım, röportaj) müziğin sesini kısar. **Azaltma** (varsayılan −12 dB) ve **Geçiş** (iniş ve çıkış süresi) değerlerini seçin. Sonuç, düzenleyebileceğiniz ses düzeyi anahtar kareleridir; **Azaltmayı kaldır** bu animasyonu siler. Konuşma algılama modeli yüklüyse algılama daha isabetli olur; yüklü değilse program ses düzeyini kullanır.
- **Sese göre senkronize et**: aynı anı iki kamerayla veya bir ses kaydediciyle kaydettiyseniz, iki klibi seçin ve **Senkronize et** düğmesine tıklayın. Program iki sesi hizalar. En üstteki izdeki klip yerinde kalır, diğeri taşınır.
- **Hızdayken tonu koru**: klip hızlandırıldığında veya yavaşlatıldığında ses doğal tonunu korur.

### Ses efektleri

![Ses sekmesindeki ses efektleri, konuşma kısma ve senkronizasyonun altında.](imagens/en/efeitos-audio.jpg)

Aynı sekmede, **Ses efekti ekle** altında efektler bulunur:

- **Ekolayzer**: bas, orta ve tiz, bas kesimi ile birlikte.
- **Kompresör**: güçlü bölümleri zayıf olanlara yaklaştırır; eşik, oran, atak, bırakma ve telafi kazancı ile.
- **Gürültü azaltma**: vızıltı ve fan veya klima gibi sürekli gürültüleri azaltır. Yoğunluk ve hassasiyet ayarları vardır.
- **Yankı**: gecikmeli ses tekrarları.
- **Yankılanma**: bir odanın sesini simüle eder.
- **Telefon / radyo**: eski bir telefon veya radyo sesi.
- **Bozulma**: sesin doygunlaştırılması.
- **Sesi değiştir**: hazır sesler (**Düşük**, **Tiz**, **Sincap**, **Canavar** ve **Robot**) veya **Özel** altında yarım ton cinsinden **Ton** ve **Robot** yoğunluğu. Hız değişmez.

Efektler, **Uygulanan ses efektleri** listesinde göründükleri sırayla uygulanır.

## Yapay zekâ

![Kitaplıktaki YZ bölümü ve özelliklerdeki Yapay zekâ sekmesi.](imagens/en/ia.jpg)

Bu bölümde anlatılan yapay zekâ özellikleri yalnızca bilgisayarınızda çalışır. Hiçbir video, ses, görüntü veya metin internete gönderilmez. Bulut YZ ayrı, isteğe bağlı ve varsayılan olarak kapalı bir özelliktir: bu bölümde ileride **YZ Merkezi (Bulut YZ)** bölümüne bakın.

Özellikler, zaman çizelgesinde bir klip seçtiğinizde **Özellikler** bölmesindeki **YZ** sekmesinde bulunur. Kitaplıktaki **YZ** bölümü özellikleri özetler ve model yöneticisini açan **YZ modellerini yönet…** düğmesini içerir.

### Gerekli modeller

Her özellik bir yapay zekâ modeli kullanır. **Arka planı kaldır** modeli programla birlikte gelir. Diğerleri, **Yapay zeka modellerini indir** aracıyla bir kez yüklenmelidir. Bir özelliğin modeli yüklü değilse düğme devre dışı kalır ve "Kullanılamıyor — modeli Araçlar › YZ modelleri bölümünden yükleyin." mesajı görünür.

![Yapay zeka modellerini indir penceresi, isteğe bağlı modellerle.](imagens/en/modelos-ia.jpg)

| Özellik | Model | Yüklenmesi gerekir | İşlendiği yer |
|---|---|---|---|
| Arka planı kaldır | MODNet | Hayır, programla birlikte gelir | CPU veya GPU |
| Arka plan maskelerini hesapla | MODNet | Hayır, programla birlikte gelir | CPU veya GPU |
| Kişiyi izle | MODNet | Hayır, programla birlikte gelir | CPU veya GPU |
| Altyazı üret | Whisper large-v3 turbo | Evet, yaklaşık 550 MB | Yalnızca CPU |
| Sesi yalıt | GTCRN | Evet, yaklaşık 0,5 MB | Yalnızca CPU |
| Gürültüyü YZ ile azalt | GTCRN | Evet, yaklaşık 0,5 MB | Yalnızca CPU |
| Konuşma olmayan bölümleri kaldır | Silero VAD 5 | Evet, yaklaşık 2,3 MB | Yalnızca CPU |
| Sahneleri algıla | TransNetV2 | Evet, yaklaşık 31 MB | CPU veya GPU |
| Görüntüyü iyileştir | Swin2SR hafif 2× | Evet, yaklaşık 8 MB | CPU veya GPU |
| Retuş (güzellik ve makyaj) ve yüzleri bulanıklaştır | Face Mesh V2 | Evet, yaklaşık 5 MB | Yalnızca CPU |
| Sanal asistan (doğal dilde yanıtlar) | Phi-4-mini-instruct | Evet, yaklaşık 3,2 GB | CPU veya GPU |

Sahne algılama, TransNetV2 modeli olmadan da çalışır; videonun görüntülerini karşılaştırarak. Bu durumda isabet daha düşüktür.

Konuşma tanıma (altyazılar), konuşma olan bölümleri bulmak için Silero VAD kullanır. Whisper yüklendiğinde Silero VAD da otomatik olarak birlikte yüklenir.

> Tablodaki modeller disk alanı kaplar ve kullanıldıklarında bellek de tüketir. Örneğin Whisper için yaklaşık 1,5 GB boş bellek gerekir.

### Arka planı kaldır

![YZ sekmesi, en üstte Arka planı kaldır.](imagens/en/remover-fundo.jpg)

Kişiyi arka plandan ayırır ve arka planı saydam yapar ya da başka bir şeyle değiştirir. **YZ** sekmesinde **Arka planı YZ ile kaldır** ile kullanın. Düğmenin üstündeki görüntü sonucu gösterir: kesilmiş kişi, saydamlığı belirten damalı zemin üzerinde.

- **Yeni arka plan**: **Saydam**, **Düz renk**, **Bulanıklaştırma** veya **Kitaplıktan görüntü veya video** seçin. Son seçenekte dosyayı **Arka plan medyası** altından seçin.
- **Koru**: kişiyi (ön plan) ya da arka planı koruyun; kişiyi kaldırmak için.
- **Ayarlar**: maske eşiği, kenarın daraltılması veya genişletilmesi, kenar yumuşatma ve kareler arası yumuşatma, **Efektler** sekmesinde, **Uygulanan efektler** altında bulunur. Kareler arası yumuşatma, kenarın bir kareden diğerine titremesini azaltır.

Model çoğunlukla portreler için eğitilmiştir. İnsana benzeyen nesnelerin bulunduğu sahnelerde arka planın bazı kısımlarını koruyabilir.

Önce tüm klibi işlemek için **Arka plan maskelerini hesapla** seçeneğini kullanın. Böylece oynatma ve dışa aktarma daha hızlı olur. Sonuç önbellekte saklanır.

Bir kişinin izini oluşturmak için **Kişiyi YZ ile izle** kullanın. Ardından **Kompozisyon** sekmesinde metinleri veya grafik öğeleri ona bağlayabilirsiniz.

### Altyazı üret

Kliptaki konuşmadan otomatik olarak altyazı oluşturur.

1. Klibi seçin ve **YZ** sekmesine gidin.
2. **Konuşma dili** altında Portekizce, İngilizce, İspanyolca, Fransızca, Almanca veya otomatik dili seçin. Liste, arayüzde seçili dille açılır.
3. **YZ ile altyazı üret** düğmesine tıklayın.
4. Altyazılar altyazı izinde görünür. Bunları **Altyazı düzenleyici** içinde gözden geçirin.

Tanıma işlemci üzerinde çalışır ve 10 dakikalık bir video için yaklaşık 4 dakika sürer. İlerlemeyi sekmedeki ilerleme çubuğundan takip edin.

### Sesi yalıt ve gürültüyü azalt

- **Sesi YZ ile yalıt**: sesi ortamdan ayırır. Program iki yeni iz oluşturur: biri ses, diğeri ortam için.
- **Gürültüyü YZ ile azalt**: seçilen **Gürültü azaltma yoğunluğu** ile arka plan gürültüsünü azaltır. Hışırtı veya uğultu içeren kayıtlar için kullanışlıdır.

Bu işlemler klibin sesiyle, zaman çizelgesinde çaldığı haliyle yapılır. **Orijinal sesi sessize al** işaretlenirse yeni sesle birlikte eski sesi duymazsınız.

### Konuşma olmayan bölümleri kaldır

Konuşma olmayan bölümleri bulur ve klipten kaldırır. Kesilecek en kısa duraklamayı belirlemek için **Asgari duraklama** değerini kullanın, ardından **Konuşma olmayan bölümleri YZ ile kaldır** düğmesine tıklayın. Bu özellik Silero VAD modelinin yüklü olmasını gerektirir; yüklü değilse düğme kullanılamaz. YZ olmadan sessizlikleri kesmek için **Ses** sekmesindeki **Sessizlikleri kaldır** seçeneğini kullanın.

### Sahneleri algıla

Videodaki sahne değişimlerini arar ve her biri için bir işaret oluşturur.

1. Klibi seçin ve **YZ** sekmesine gidin.
2. Sahneler için **Hassasiyet** değerini ayarlayın. Değer ne kadar yüksekse o kadar çok sahne bulunur.
3. Klibin her sahnede kesilmesini istiyorsanız **Klibi her sahnede böl** kutusunu işaretleyin.
4. **Sahneleri algıla** düğmesine tıklayın.

### Görüntüyü iyileştir

Bir fotoğrafı detayları yeniden oluşturarak 2× büyütür. Görüntüyü seçin, **YZ** sekmesine gidin ve **Görüntüyü YZ ile iyileştir** düğmesine tıklayın. Klip yeni görüntüyü kullanmaya başlar. Orijinale dönmek için **Geri al** seçeneğini kullanın.

### Sanal asistan

Bu kılavuza dayanarak programla ve video düzenlemeyle ilgili soruları, programın dilinde ve internet olmadan yanıtlar. **Yardım › Sanal asistan** (Shift+F1) menüsünden açın: panel düzenleyicinin sağında görünür. Sorunuzu yazın ve Enter tuşuna basın (satır sonu için Shift+Enter). Konuşma yoksa panel birkaç örnek soru önerir.

![Sanal asistan bir soruyu yanıtlıyor; kılavuzdaki bölüm belirtilmiş.](imagens/en/assistente.jpg)

- **Phi-4-mini** dil modeli yüklüyse asistan, yalnızca bulduğu kılavuz parçalarını kullanarak kısa bir yanıt yazar ve **Kılavuzdaki kaynak** bilgisini gösterir: bölümü kılavuzda açmak için buna tıklayın. Durdur düğmesi yanıtı keser.
- Model yüklü değilse asistan, konuyla ilgili kılavuz bölümlerini, her birinden bir parça ve **Kılavuzda aç** düğmesiyle gösterir. Panelin üstündeki uyarı, modeli düzenleyiciden ayrılmadan yükler (yaklaşık 3,2 GB; yalnızca bir kez resmi kaynaklardan indirilir). **Şimdi değil** uyarıyı gizler.
- Model, **YZ aygıtı** **GPU (DirectML)** olduğunda (**Ayarlar › Performans** altında) ekran kartını, aksi halde işlemciyi kullanır. İlk soru, model yüklendiği için birkaç saniye daha uzun sürer; paneli kapattığınızda model bellekten çıkar.
- **Yeni sohbet** konuşmayı siler. Yanıtlar hata içerebilir: belirtilen bölümde kontrol edin.

### YZ Merkezi (Bulut YZ)

**YZ Merkezi**, bilgisayarınızda çalışan YZ ile bulut YZ'sini tek bir yerde toplar. **Araçlar › YZ Merkezi** menüsünden açın. Bulut YZ isteğe bağlıdır ve kapalı gelir: siz açana kadar bilgisayarınızdan hiçbir şey çıkmaz; düzenleyici ve yukarıda anlatılan tüm YZ özellikleri, internet olmadan bile normal çalışır.

![Uzak ve Bulut Yapay Zeka Merkezi'ne genel bakış: sağlayıcı, ayın harcaması ve hızlı eylemler.](imagens/en/central-visao-geral.jpg)

Merkez'in üstte sekmeler halinde dokuz bölümü vardır: **Genel bakış**, **Kütüphane**, **Sağlayıcılar**, **Model kataloğu**, **Karşılaştırıcı**, **Maliyet simülatörü**, **Tüketim geçmişi**, **Görevler** ve **YZ ayarları**. **Düzenleyiciye dön** düğmesi düzenleme penceresine geri götürür. Sonraki alt bölümler her parçayı açıklar; eksiksiz bir örneğin adım adım anlatımı için **Örnek: uzak YZ ile video ve görüntü** başlığına bakın.

- **Bulut nedir.** OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, Magnific, HeyGen, Kie.ai ve ElevenLabs gibi sağlayıcılar görüntü, video ve ses üreten ya da metin yazan modeller sunar. Bunları kullanmak için **sağlayıcının kendisinin** API hesabı gerekir ve ücretlendirme ayrıdır: ChatGPT Plus veya Claude Pro gibi tüketici uygulaması abonelikleri API erişimi sağlamaz.
- **Genel bakış.** Bulutun açık mı kapalı mı olduğunu (**Bulutu aç veya kapat**), kaç sağlayıcının bağlı ve kaç erişimin hazır olduğunu, ayın harcamasını sınıra göre ve **Hızlı eylemler**'i gösterir: **Video oluştur**, **Görüntü oluştur**, **Senaryo oluştur** ve **Seslendirme (TTS)**. Üstteki bilgi kutusu **✕** ile kapanır ve bir daha görünmez. Hiçbir API anahtarı girilmediği sürece hızlı eylemler, **Karşılaştırıcı** ve **Maliyet simülatörü** devre dışı kalır ("Etkinleştirilmiş sağlayıcı yok" ipucu bunu açıklar).
- **Kapatma.** Her şeyi engellemek için genel anahtarı kapatın ya da bir sağlayıcıyı devre dışı bırakın. Yerel geçmişi silmek, sağlayıcının sakladıklarını silmez: sağlayıcının politikasına bakın.

### Sağlayıcılar, katalog, karşılaştırıcı ve simülatör

![Sağlayıcılar bölümü: API anahtarı, bakiye ve her sağlayıcının durumu.](imagens/en/central-provedores.jpg)

**Sağlayıcılar** bölümünde sağlayıcıyı seçin, API anahtarını **API anahtarını yapıştırın** alanına yapıştırın ve **Anahtarı sakla** düğmesine tıklayın: program anahtarı sağlayıcıda sınar ve bulutu ile o sağlayıcıyı açar (dilediğiniz zaman kapatabilirsiniz). Anahtar, sistemin kimlik bilgisi kasasında saklanır (Windows'ta Credential Manager, Linux'ta Secret Service); hiçbir zaman yapılandırma ya da proje dosyasında tutulmaz. Sistemde kasa yoksa bulut YZ kullanılamaz; programın geri kalanı değişmez. **Anahtarı kaldır** anahtarı kasadan siler. Her sağlayıcıda **Kullanıma hazır** metni görünür; sağlayıcı bildiriyorsa hesabın gerçek bakiyesi (sağlayıcıya göre dolar, kredi veya karakter olarak) ya da maliyet sınırlarınıza hâlâ sığan tutar gösterilir.

![Model kataloğu: filtreler, model listesi ve seçilen modelin formu.](imagens/en/central-catalogo.jpg)

**Model kataloğu** her modeli bir kez gösterir; modeli sunan sağlayıcıları, her birinin fiyatlarını ve her erişimin yeteneklerini içerir. **Filtreler**'i (**Sağlayıcı**, **İçerik türü** ve **Modelin ne yaptığı**), **Model, kaynak veya açıklama ara…** aramasını, **Göster** filtresini (tümü, etkin olanlar veya etkin olmayanlar) ve **Sırala** seçeneğini kullanın; **Filtreleri temizle** başa döndürür. Her model **Etkin** mi **Etkin değil** mi olduğunu gösterir. Henüz gerçek bir anahtarla doğrulanmamış bir erişim, doğrulama bekliyor olarak görünür; sağlayıcıda anahtar olur olmaz kullanılabilir, ancak gönderim başarısız olabilir ve program bunu siz onay vermeden önce bildirir. Bir model seçtiğinizde yandaki form onun alanlarını gösterir (istem, en boy oranı, süre, referans dosyaları…); **?** düğmesi her alanı ve programın gönderimden önce denetlediği sınırları açıklar.

![Fiyat karşılaştırıcısı: aynı modelin sağlayıcıları arasındaki en düşük fiyat.](imagens/en/central-comparador.jpg)

**Fiyat karşılaştırıcısı**, aynı modeli sunan sağlayıcıları yan yana koyar ve **En düşük fiyat**'ı vurgular. **Maliyet simülatörü** göndermeden önce bir işlemi tahmin eder: modeli, **Miktar**'ı (video saniyesi, görüntü, karakter…) ve **× çalıştırma** sayısını seçin; tahmini maliyeti ve ayın harcamasını görün. Bu ekranlarda hiçbir şey gönderilmez. Değerler tahmindir; ücretlendirmeyi sağlayıcı yapar ve değişebilir.

![Maliyet simülatörü: bir video üretiminin tahmini.](imagens/en/central-simulador.jpg)

### İstek gönderme ve onay

**Model kataloğu**'ndan modeli seçin, formu doldurun ve gönder düğmesine tıklayın. **Her gönderimde onay:** herhangi bir şey göndermeden önce program; sağlayıcıyı ve hedef adresini, modeli, gönderilecek dosyaları ve metni, amacı, tahmini maliyeti ve verilerin saklanması hakkında bilinenleri gösteren bir pencere açar. Yalnızca **Gönder** gönderimi onaylar ve onay yalnızca o gönderim için geçerlidir: dosya, model ya da amaç değişirse program yeniden sorar. Otomatik gönderim yoktur; yerel YZ'nin buluta sessizce değiştirilmesi de yoktur.

![Onay penceresi: sağlayıcı, model, gönderilen metin ve tahmini maliyet.](imagens/en/central-consentimento.jpg)

- **Girdi dosyaları.** Bazı modeller referans olarak görüntü, video veya ses dosyalarını kabul eder. Modelin formunda **Dosya seç…** sistemin dosya seçicisini açar, **Kitaplıktan** ise açık projenin medyalarını listeler. Program uzantıyı, türü ve içeriği denetler (adı değiştirilmiş bir dosya reddedilir) ve onay penceresinde her dosyanın yalnızca adını, türünü ve boyutunu gösterir; klasörü asla göstermez. Bazı sağlayıcılar gönderilen dosyayı silinene kadar hesabınızda tutar: program görev bittiğinde dosyayı siler ve o sırada bağlantı yoksa daha sonra yeniden dener. Dosya orada kaldığı sürece sağlayıcıdaki hesabınızın alanını kullanır.
- **Bütçe.** **YZ ayarları** bölümünde işlem, gün ve ay başına maliyet sınırlarını belirleyin. Program, sınırı aşacak gönderimi engeller; varsayılan olarak fiyatı bilinmeyen gönderimi de engeller (**Fiyat bilinmediğinde gönderimi engelle**). **Tüketim geçmişi** tahmin edilen ve sağlayıcının bildirdiği tutarları gösterir.

![YZ ayarları: bulutun genel anahtarı ve maliyet sınırları.](imagens/en/central-configuracoes.jpg)

### Görevler, Kütüphane ve Tüketim geçmişi

Video ve görüntü üretimi genellikle dakikalar sürer. **Görevler** bölümünde her isteğin durumunu (çalışıyor, tamamlandı, başarısız) izler ve sağlayıcı izin veriyorsa iptal edersiniz. Sağlayıcı iptal sunmuyorsa program yalnızca takibin durdurulduğunu, sağlayıcının işi yine tamamlayıp ücretlendirebileceğini bildirir. Gönderim sırasında bağlantı koparsa görev belirsiz olarak kalır ve **kendiliğinden yeniden gönderilmez**; böylece iki kez ödemezsiniz: yeniden denemeden önce durumu kontrol edin. Sağlayıcılar sonuçları kısa süre saklar; görev bitince dosyayı hemen alın. Sekme son 48 saatin görevlerini gösterir; daha önce bitenler görev geçmişinden çıkar (kaydedilen tüketim ve Kütüphane dosyaları kalır). **Yenile** sağlayıcılara danışır, **Tamamlananları temizle** ve **Başarısızları temizle** bitmiş ya da başarısız görevleri geçmişten kaldırır (onayla), **Seçimi sil** (Delete) seçilen görevleri siler.

![Bulut görevleri: tamamlanmış bir video ve bir görüntü, çalışan bir görev ve başarısız bir görev.](imagens/en/central-tarefas.jpg)

- **Sonuç.** Tamamlanan her görev, maliyetin altında üretilen dosyanın türünü ve adını gösterir. **Görev satırına ekle** dosyayı indirir, türünü ve boyutunu denetler ve listenin yanındaki **Test görüntüleyicisi**'ne koyar: yalnızca sayfaya ait geçici bir projenin monitörü ve görev satırı (düzenleyicinin zaman çizelgesiyle aynı); açık projeye dokunmaz ve sayfadan çıkınca kaybolur. Karar vermeden önce YZ'nin ürettiğini görmek ve dinlemek için kullanın. **Zaman çizelgesine ekle** dosyayı projenin kütüphanesine **YZ (bulut)** kategorisinde aktarır (proje nereden geldiğini saklar, ama istek metnini saklamaz) ve imlecin olduğu yere, boş ve kilitsiz bir parçaya (ya da yeni bir parçaya) koyar; **Geri al** bunu geri alır. **İptal** ve **Sil** yan yanadır ve aynı boyuttadır.
- **Kütüphane.** Bir görev tamamlandığında uygulama sonucu kendiliğinden, yalnızca bir kez, yapılandırılmış proje klasörünün içindeki **Library** klasörüne indirir (klasörün adı her dilde hep budur); her sağlayıcı için bir alt klasör kullanılır ve yoksa uygulama oluşturur. Dosyanın adı "tarih saat model tür sağlayıcıdan gelen ad" biçimindedir; tarihte eğik çizgi ya da iki nokta yoktur. Kütüphane tüm projelerde ortaktır. **Kütüphane** bölümü (Genel bakış'ın hemen ardından) sonuçları solda küçük resimle, tarih, sağlayıcı ve **Tür** filtreleriyle listeler (her seçenek kaç sonuç olduğunu gösterir); her satırda **Sil** (dosyayı bilgisayardan siler), **Kütüphane satırına ekle** (Kütüphane görüntüleyicisinde gösterir; bunun Görevler bölümünden ayrı, kendi satırı vardır ve projeye dokunmaz) ve **Zaman çizelgesine ekle** (açık projeye aktarır ve dizinin sonuna koyar) bulunur.

![YZ sonuçlarının kütüphanesi: küçük resimler, filtreler ve her sonucun düğmeleri.](imagens/en/central-biblioteca.jpg)

**Tüketim geçmişi** her işlemi tarih ve saat, model, sağlayıcı, tür ve dosya ile, ayrıca kaynağıyla birlikte tutarı (tahmini ya da sağlayıcının bildirdiği) listeler. Dönemi **Başlangıç** ve **Bitiş** ile (geçerli ay seçili gelir) ve sağlayıcıyı seçin; **Dönem toplamı** ve her sağlayıcının tüketimi listenin üstünde görünür.

![Tüketim geçmişi: filtreler, dönem toplamı ve işlem listesi.](imagens/en/central-historico.jpg)

### Düzenleyicide uzak YZ

Düzenleyici kütüphanesinin **YZ** bölümü (sol panel), düzenlemeden çıkmadan uzak YZ'lere istek gönderir. Etkin sağlayıcıların modelleri arasından birini seçin; girdi olarak zaman çizelgesinde seçili klibi (dosyanın tamamı) ya da Kütüphane sekmesindeki medyaları kullanın, isteği yazın ve gönderin. Gönderim onayınızı ister ve Merkez'de de görünür (Görevler, Tüketim geçmişi ve Kütüphane). Görev bittiğinde sonuç indirilir, kendiliğinden projenin kütüphanesine girer ve zaman çizelgesine konur; düzenleyici bunu bildirir. **Monitörde incele** sonucu monitörde gösterir, **Zaman çizelgesine ekle** onu projeye taşır. **Geri al** eklemeyi geri alır.

![Düzenleyici kütüphanesinin YZ bölümü: seçilmiş bir video modeli ve istek.](imagens/en/ia-remota-editor.jpg)

### Örnek: uzak YZ ile video ve görüntü

Bu örnek, farklı sağlayıcılardan iki model kullanır. Başlamadan önce bulutu açın ve her sağlayıcının API anahtarını **Sağlayıcılar, katalog, karşılaştırıcı ve simülatör** başlığında anlatıldığı gibi saklayın.

1. **Sahilde yürüyen iki kişinin 4 saniyelik videosu (Seedance 2.0 Mini).** **Model kataloğu**'nda **Seedance 2.0 Mini**'yi ve anahtarı olan bir sağlayıcıyı seçin (örneğin **Karşılaştırıcı**'daki en düşük fiyatlı olanı). İsteği yazın (örneğin "gün batarken sahilde birlikte yürüyen iki kişi, yumuşak dalgalar, geniş plan"), çözünürlük olarak 720p'yi, süre olarak 4 saniyeyi seçin ve isterseniz üretilen sesi kapatın. Maliyet tahminini denetleyin (720p'de 4 saniye için yaklaşık 0,33 ABD doları) ve göndermek için tıklayın.
2. **Ormanda bir ergenin görüntüsü (Nano Banana 2).** **Nano Banana 2**'yi seçin, isteği yazın (örneğin "yeşil bir ormanda bir ergenin gerçekçi portresi, ağaçların arasından yumuşak ışık") ve gönderin.
3. Onay penceresinde sağlayıcıyı, metni ve maliyeti denetleyin ve **Gönder**'e tıklayın. **Görevler**'de izleyin: video genellikle bir iki dakika, görüntü ise saniyeler sürer.
4. Görevler bittiğinde sonuç **Kütüphane**'ye indirilir. Karar vermeden önce görmek ve dinlemek için **Görev satırına ekle**'yi, projeye taşımak için **Zaman çizelgesine ekle**'yi kullanın.

![Seedance 2.0 Mini ile üretilen örnek videodan bir kare: sahilde yürüyen iki kişi.](imagens/en/ia-exemplo-video.jpg)

![Nano Banana 2 ile üretilen örnek görüntü: ormanda bir ergen.](imagens/en/ia-exemplo-imagem.jpg)

### Bir işlemi iptal et

Bir YZ özelliği çalışırken bir ilerleme çubuğu görünür. Durdurmak için **YZ işlemeyi iptal et** düğmesine tıklayın.

## Videoyu dışa aktar

Dışa aktarmak, videonun son dosyasını oluşturmaktır. Pencerenin sağ üst köşesindeki **Dışa aktar** düğmesine tıklayın ya da **Dosya › Dışa aktar…** (kısayol Ctrl+E) seçeneğini kullanın.

### Dışa aktarma şablonları

Dışa aktar penceresinin solundaki listeden bir şablon seçin. Her şablon, bir platform için uygun yapılandırmayla birlikte gelir:

![Videoyu dışa aktar penceresi, dışa aktarma şablonları ve parametrelerle.](imagens/en/exportacao.jpg)

- YouTube
- YouTube Shorts
- Instagram Feed
- Instagram Reels
- TikTok
- WhatsApp Status
- WhatsApp paylaşımı
- Facebook Feed
- Facebook Reels
- Sunumlar
- Bilgisayarlar ve dizüstü bilgisayarlar
- Özel dışa aktarma

Parametreleri ayarlayın ve isterseniz yapılandırmanızı kaydetmek için **Yeni olarak kaydet…** düğmesine tıklayın. Kendi şablonlarınız "Şablonum" etiketiyle görünür ve düzenlenebilir, çoğaltılabilir veya silinebilir. Varsayılan şablonlar silinemez; ancak bir şablonun özgün yapılandırmasına dönmek için **Varsayılana dön** ya da tüm şablonlar için **Tümünü geri yükle** seçeneğini kullanabilirsiniz.

### Parametreler

- **Dosya biçimi**: MP4, MOV (QuickTime), MKV, WebM, AVI, MPEG-2 (.mpg) ve animasyonlu GIF. Her biçim her codec'i kabul etmez. Kombinasyon mümkün değilse pencere uyarır.
- **Kodlayıcı**: **Otomatik (kullanılabilirse ekran kartı)**, **Ekran kartı** veya **Yazılım (en uyumlu)**. Yazılım modu, her cihazda açılması gereken dosyalar için en güvenli seçenektir.
- **Video codec'i**: H.264 (AVC), H.265 (HEVC), AV1, VP9, Apple ProRes, FFV1, QuickTime Animation, Motion JPEG, MPEG-2 veya GIF. Çoğu durum için H.264 seçin.
- **Profil**: Codec'in Varsayılan, High, Main veya Baseline profili. Emin değilseniz Varsayılan'da bırakın.
- **Hız kontrolü**: **Değişken bit hızı (VBR)**, **Sabit bit hızı (CBR)** veya **Sabit kalite**. Sabit kalitede 18 ile 23 arasındaki değerleri kullanın; küçük sayılar daha iyi kaliteyi gösterir.
- **Video bit hızı (kbps)**: değer ne kadar yüksekse kalite ve dosya boyutu da o kadar büyür. İnternet için şablonun önerdiği değeri kullanın.
- **Çözünürlük**: **Proje çözünürlüğünü kullan** kutusunu işaretleyin ya da genişlik ve yüksekliği piksel olarak girin.
- **Kare hızı**: **Projeden**, ya da standart hızlardan biri (23,976, 24, 25, 29,97, 30, 50, 59,94 ve 60 FPS).
- **Ses codec'i**, **Örnekleme hızı** (44,1 kHz, 48 kHz veya 96 kHz), **Kanallar** (Mono, Stereo veya 5.1) ve **Ses bit hızı (kbps)**.
- **Saydamlığı dışa aktar (alfa kanalı)**: arka planı saydam tutar. ProRes 4444, QuickTime Animation, FFV1, VP9 veya GIF ile kullanın.

### Aralık ve dosya bölme

- **Aralık**: projenin tamamını dışa aktarmak için **Tüm dizi**, yalnızca bir bölümü dışa aktarmak için **Özel aralık** seçin. **Başlangıç** ve **Son** değerlerini belirleyin ya da **İmlecin olduğu yerde başlat** seçeneğini kullanın.
- **Dosyalara böl**: dışa aktarmayı saniye cinsinden belirli bir süreye kadar parçalara ya da MB cinsinden bir boyut sınırına göre böler. Boyut sınırı olan platformlar için kullanışlıdır.

### Dışa aktarmada altyazılar

**Altyazılar** bölümünde, videonun yanına bir altyazı dosyası kaydetmek için **Yok**, **SubRip (.srt)** veya **WebVTT (.vtt)** seçin. Altyazıların görüntünün içine kaydedilmesi için **Altyazıları videoya çiz (gömülü altyazılar)** kutusunu işaretleyin.

### Hedef ve başlatma

1. **Hedef klasör** ve **Dosya adı** seçeneklerini belirleyin.
2. Video oluşturulurken düzenlemeye devam etmek istiyorsanız **Arka planda işle** kutusunu işaretleyin.
3. Başlatmak için **Dışa aktar** düğmesine tıklayın.

### İşleme kuyruğu

Her dışa aktarma işleme kuyruğuna girer. Kuyruğu **İşleme kuyruğu** düğmesiyle ya da **Dosya › İşleme kuyruğu…** menüsünden açın. Her öğe için kuyrukta durum, ilerleme, hız ve kalan süre gösterilir:

- **Kuyrukta**: sırasını bekliyor.
- **İşleniyor**: devam ediyor.
- **Tamamlandı**: hazır. **Dışa aktarılan dosyayı aç** ya da **Klasörde göster** seçeneğini kullanın.
- **Kesildi**: **Devam et** ile sürdürülebilir. Devam ettirildiğinde program, daha önce oluşturulmuş blokları kullanır.
- **Başarısız**: ileti nedenini açıklar.
- **İptal edildi**: kullanıcı tarafından durduruldu.

Bir öğeyi durdurmak için **Dışa aktarmayı iptal et**, listeden çıkarmak için **Sıradan kaldır**, hazır öğeleri boşaltmak için **Tamamlananları temizle** seçeneğini kullanın.

## Kaydetme, otomatik kaydetme ve kurtarma

![Ayarlar penceresinin Genel sekmesi, otomatik kaydetme seçeneğiyle.](imagens/en/salvar.jpg)

### Projeyi kaydetme

- **Dosya › Kaydet** (Ctrl+S): değişiklikleri proje dosyasına yazar.
- **Dosya › Farklı kaydet…** (Ctrl+Shift+S): projenin bir kopyasını farklı bir adla ya da farklı bir klasöre yazar. Proje, pencere başlığında görünen dosya adını alır.
- **Dosya › Yedek oluştur**: o anki hâliyle projenin bir yedek kopyasını oluşturur. Program, her proje için uygulamanın yedek klasöründe en fazla 10 kopya saklar.

Proje dosyasının uzantısı .med'dir. Özgün medya dosyaları program tarafından değiştirilmez.

### Otomatik kaydetme

Varsayılan olarak program her 5 dakikada bir kurtarma kopyası kaydeder. Bu seçeneği kapatabilir ya da aralığı **Araçlar › Ayarlar…** menüsünde, **Genel** sekmesinden değiştirebilirsiniz.

Kurtarma kopyası proje dosyasının yerini almaz. Yalnızca program, elektrik kesintisi veya donma gibi beklenmedik bir kapanmanın ardından açıldığında sunulur.

### Projeyi kurtarma

Program kaydetmeden kapatıldıysa, yeniden açtığınızda "Projeyi kurtar" sorusu görünür:

- **Evet**: projeyi son değişikliklerle açar.
- **Hayır**: boş bir proje açar; kopya saklanmaya devam eder ve bir sonraki açılışta yeniden sunulur.

> Otomatik kaydetme açık olsa bile Ctrl+S ile sık sık elle kaydetmeniz önerilir.

## Ayarlar ve performans

![Ayarlar penceresi, Önbellek sekmesinde.](imagens/en/configuracoes.jpg)

Ayarları **Araçlar › Ayarlar…** menüsünden açın (kısayol Ctrl+,). Ayarlar dört sekmeye ayrılmıştır. **Kaydet** düğmesine tıklayana kadar hiçbir şey kaydedilmez.

### Genel sekme

- **Kullanıcı › Tam ad**: adınız.
- **Sistem dili › Dil**: Almanca, İspanyolca, Fransızca, İngilizce, Português (Brasil) veya Português (Portugal). İlk çalıştırmada program, bunlardan biri ise Windows dilini, değilse İngilizceyi kullanır. Kaydettiğinizde program yeni dilde yeniden başlar: önce kaydedilmemiş değişiklikler sorulur, proje kaydedilmişse ardından yeniden açılır. Kılavuz da seçilen dilde açılır. Başka bir dil eklemek için **Yeni bir dil yükle** düğmesine tıklayın: program sitede yayımlanan dilleri gösterir, seçilen paketi indirir ve doğrular, ardından aynı dildeki kılavuzuyla birlikte hemen kullanmaya başlar.
- **Tema**: **Koyu**, **Açık** veya **Windows ile aynı**. Ayrıca üst çubuktaki **Tema** düğmesiyle de geçiş yapabilirsiniz.
- **Güncelleme denetle › Aylık denetle**: **Evet** (varsayılan) veya **Hayır**. Son denetleme tarihi yanında görünür. **Evet** seçiliyse, son denetlemeden bu yana 30 günden fazla geçmişse program açıldığında yeni sürüm olup olmadığını kendiliğinden denetler. Sorgu yalnızca arayüz dilini ve işletim sistemini gönderir; internet yoksa hiçbir şey görünmez.
- **Başlangıçta son projeyi aç**.
- **Varsayılan klasörler**: proje klasörü ve dışa aktarma klasörü.
- **Otomatik kaydetme**: kurtarma kopyasını açmak ya da kapatmak ve aralığı belirlemek.

Ad, dil, tema ve güncelleme tercihi Windows Kayıt Defteri'nde, `HKEY_CURRENT_USER\Software\Meu Editor de Vídeos` altında tutulur.

### Performans sekmesi

![Performans sekmesi, algılanan donanımla.](imagens/en/desempenho.jpg)

- **Algılanan donanım**: işlemciyi, belleği, ekran kartlarını, diskleri ve ekran kartının video çözme ve kodlamayı yapıp yapamadığını gösterir. Program ayrıca bilgisayarın sınırlamalarını ve kullanım önerisini belirtir.
- **Önizleme**: **Varsayılan önizleme kalitesi** şu seçeneklerden biri olabilir: **Otomatik**, **Tam**, **Çözünürlüğün 1/2'si** veya **Çözünürlüğün 1/4'ü**. Otomatik seçildiğinde program bilgisayara ve projeye göre karar verir; bilgisayar yetişemezse oynatma sırasında çözünürlüğü düşürür. **Önizleme kareleri için bellek**, hazır kareleri saklamak için ne kadar alan kullanılacağını belirler.
- **Proxy'ler**: **Varsa önizlemede proxy kullan** ve **1080p üzerindeki videolar için proxy'leri otomatik üret**.
- **İvmelenme**: **Video kod çözme ve kodlama için ekran kartını kullan** ve **Dışa aktarma sırasını arka planda işle**.
- **Yapay zekâ**: **YZ aygıtı** şu seçeneklerden biri olabilir: **GPU (DirectML), CPU'ya geri dönüşle** veya **Yalnızca CPU**. GPU seçeneğinde ekran kartı ya da sürücü başarısız olursa model otomatik olarak işlemciye yüklenir. **Modelleri yönet…** düğmesi YZ modelleri penceresini açar.

### Önbellek sekmesi

Önbellek; küçük resimleri, dalga biçimlerini, proxy'leri ve YZ maskelerini saklar; böylece bunların yeniden hesaplanması gerekmez. Bu sekmede her alanın ne kadar yer kullandığını görür, **Önbellek sınırı**'nı GB cinsinden (varsayılan 4 GB) belirler ve **Sınırı şimdi uygula** ya da **Önbelleği temizle** seçeneklerini kullanabilirsiniz.

Sınır aşıldığında en uzun süredir kullanılmayan öğeler silinir. Projeler ve özgün medyalar önbellek temizliğiyle asla silinmez.

### Kısayollar sekmesi

Bu sekmede programın tüm eylemleri kategorilere göre gruplanmış olarak gösterilir. Bir kısayolu değiştirmek için:

1. Kısayol alanına tıklayın.
2. Yeni tuş kombinasyonuna basın.
3. **Kaydet** düğmesine tıklayın.

Kombinasyon başka bir eylemde zaten kullanılıyorsa program uyarır ve kaydetmeye izin vermez. Bir eylemin özgün kısayoluna dönmek için o eylemde **Varsayılan**'ı, tüm değişiklikleri geri almak için **Tüm varsayılanları geri yükle**'yi kullanın. Menüler her zaman kullanımdaki kısayolu gösterir.

## Klavye kısayolları

Bunlar varsayılan kısayollardır. Ekran kaydına ait olanlar sabit olmak üzere, bunları **Araçlar › Ayarlar… › Kısayollar** menüsünden değiştirebilirsiniz.

| Eylem | Kısayol |
|---|---|
| Yeni proje | Ctrl+N |
| Projeyi aç | Ctrl+O |
| Kaydet | Ctrl+S |
| Farklı kaydet | Ctrl+Shift+S |
| Medyayı içe aktar | Ctrl+I |
| Dışa aktar | Ctrl+E |
| Geri al | Ctrl+Z |
| Yinele | Ctrl+Y veya Ctrl+Shift+Z |
| Ayarlar | Ctrl+, |
| Kullanım kılavuzu | F1 |
| Sanal asistan | Shift+F1 |
| Oynat / duraklat | Boşluk |
| Tam ekran | F11 (Çıkmak için Esc veya F11) |
| Önceki kare | ← |
| Sonraki kare | → |
| 1 saniye geri | Shift+← |
| 1 saniye ileri | Shift+→ |
| Başa git | Home |
| Sona git | End |
| Önceki kesme | ↑ |
| Sonraki kesim | ↓ |
| İmleçteki yerde klibi böl | S veya Ctrl+K |
| Sil | Delete veya Backspace |
| Sil ve boşluğu kapat | Shift+Delete |
| Kopyala | Ctrl+C |
| Kırp | Ctrl+X |
| Yapıştır | Ctrl+V |
| Çoğalt | Ctrl+D |
| Tümünü seç | Ctrl+A |
| Grupla | Ctrl+G |
| Grubu çöz | Ctrl+Shift+G |
| İşaret ekle | M |
| Mıknatısı aç/kapat | N |
| Zaman çizelgesini yakınlaştır | Ctrl++ (artı tuşu) |
| Zaman çizelgesini uzaklaştır | Ctrl+- (eksi tuşu) |
| Pencereye sığdır | Shift+Z |
| Çoklu kamera: kamera 1 ila 4 | Alt+1 ila Alt+4 |
| Ekran kaydını durdur | F10 |
| Kayıt penceresini kapat (kayıt sürmüyorken) | Esc |

## Gizlilik

Meu Editor de Vídeos, bilgisayarınızda çalışacak şekilde tasarlanmıştır:

- Videolarınız, fotoğraflarınız, sesleriniz, metinleriniz ve projeleriniz yalnızca bilgisayarınızda işlenir.
- Yapay zekâ (YZ) özellikleri de bilgisayarınızda çalışır. Bulut YZ'yi açmadığınız sürece hiçbir içerik internete gönderilmez (aşağıya bakın).
- Program kullanım verisi toplamaz ve telemetri göndermez.
- Program kendi kendini güncellemez: yalnızca yeni sürüm olup olmadığını denetler, yüklemeyi siz kararlaştırırsınız.

Dört istisna vardır. **Yardım › Güncellemeleri denetle** (ve açıksa her 30 günde bir) seçeneğinde program, sitesini yalnızca arayüz dilini ve işletim sistemini göndererek sorgular. **YZ modellerini indir** aracında **Yükle**'ye tıkladığınızda program, YZ modellerinin dosyalarını yazarlarının resmî sitelerinden, yani huggingface.co ve github.com adreslerinden indirir. Yalnızca seçtiğiniz modeller indirilir ve projenizin hiçbir verisi gönderilmez. Kurulduktan sonra modeller internet olmadan çalışır. Ayrıca **Paketi yükle…** ile daha önce indirilmiş model paketlerini internet kullanmadan kurabilirsiniz. **Ayarlar** bölümünde **Yeni bir dil yükle** seçeneğini açtığınızda program, dil listesini sitesinden okur ve seçtiğiniz dilin paketini indirir; sizin ya da projenizin hiçbir verisi gönderilmez.

Dördüncü istisna, **YZ Merkezi**'ndeki **Bulut YZ**'dir; isteğe bağlıdır ve kapalı gelir. Siz onu açıp bir sağlayıcının API anahtarını kaydettikten ve gönderim penceresini onayladıktan sonra, program sağlayıcıya yalnızca bu pencerede gösterilenleri (dosyalar, kareler ya da metin) doğrudan sağlayıcının adresine, güvenli bağlantıyla gönderir. Program ara sunucu kullanmaz ve anahtarı sistemin kimlik bilgisi kasası dışında tutmaz. Verileri sağlayıcının nasıl sakladığı ve kullandığı (saklama, kullanım) onun koşullarına ve gizlilik politikasına bağlıdır; ücretlendirmeyi de o yapar. Bulut YZ'yi istediğiniz zaman kapatabilirsiniz.

Kullanılan lisansları ve üçüncü taraf bileşenleri görmek için **Yardım › Meu Editor de Vídeos hakkında** menüsünü açın. Lisansların tam metni **Yardım › Üçüncü taraf lisansları** bölümünde bulunur.

## Sorun giderme

### YZ özelliği "Kullanılamıyor" görünüyor

Özelliğin modeli henüz yüklenmedi. **Araçlar › YZ modelleri…** menüsüne gidin, **Modelleri indir…**'e tıklayın, modelleri seçin ve **Yükle**'ye tıklayın. Araç varsa önce bağımlılıkları yükler. **Arka planı kaldır** özelliği için kurulum gerekmez.

### Bulut YZ göndermiyor veya görev başarısız oldu

**Uzak ve Bulut Yapay Zeka Merkezi**'nde bulutun ve sağlayıcının açık olduğunu, API anahtarının saklandığını (**Sağlayıcılar**, **Anahtarı sakla**) ve maliyet sınırına ulaşılmadığını (**YZ ayarları**) denetleyin. **Görevler**'de başarısız görev, sağlayıcının bildirdiği nedeni ve bekleyen ödeme ya da reddedilen anahtar gibi en sık durumlar için bir ipucu gösterir. İnternet yoksa hiçbir ücret alınmaz ve düzenleyici çalışmaya devam eder. Bağlantı gönderim sırasında koptuysa görev belirsiz olarak kalır ve kendiliğinden yeniden gönderilmez: yeniden denemeden önce durumu denetleyin.

### Model kurulumu kesildi

**Modelleri indir…** penceresini yeniden açın ve **Yükle**'ye tıklayın. İndirme kaldığı yerden devam eder. İndirilen dosya eksikse veya değiştirilmişse atılır ve yeniden indirilir.

### Önizleme takılıyor veya yavaş

- Monitörün üst kısmında, **Önizleme çözünürlüğü** alanından **1/2** veya **1/4** seçin.
- Proxy kullanımını etkinleştirin: büyük videoların proxy'lerini **Düzenleme proxy'si üret (540p)** seçeneğiyle oluşturun.
- Düzenleme yaparken diğer ağır programları kapatın.
- **Ayarlar › Performans** bölümünde ekran kartı hızlandırmasının açık olduğunu kontrol edin.

Dışa aktarma her zaman özgün çözünürlükte yapılır; bu yüzden bir video önizlemede takılabilir ama yine de doğru şekilde dışa aktarılabilir.

### Bir medya "eksik" olarak görünüyor

Dosya taşınmış, yeniden adlandırılmış veya silinmiş olabilir. Yeni yolu belirtmek için **Proje › Eksik medyayı bul…** seçeneğini kullanın. Bunu önlemek için projeyi taşımadan önce **Medyaları projeye paketle** seçeneğini kullanın.

### "Desteklenmeyen dosya biçimi"

Program bu biçimi okuyamaz. Dosyayı MP4 (video) ya da MP3 ve WAV (ses) gibi yaygın bir biçime, başka bir dönüştürme programıyla çevirin ve yeniden içe aktarın.

### Dışa aktarma başarısız oldu

- İşleme kuyruğundaki mesajı okuyun. Hatanın nedenini orada görürsünüz.
- Codec'in biçimle uyumsuz olduğunu bildiren bir mesaj çıkarsa başka bir codec ya da başka bir biçim seçin.
- Hata ekran kartıyla ilgiliyse **Yazılım (en uyumlu)** kodlayıcısını seçin ve yeniden dışa aktarın.
- Dosya başka cihazlarda açılmıyorsa **Masaüstü ve dizüstü bilgisayarlar** şablonunu ya da H.264 kodlamalı MP4 biçimini kullanın.

### Bir kilitlenmeden sonra değişiklikleri kaybettim

Programı açtığınızda "Projeyi kurtar" sorusuna **Evet** yanıtını verin. Soru çıkmazsa, uygulamanın yedekler klasöründe bulunan proje yedeğini arayın; bu klasör `%LOCALAPPDATA%\MeuEditorDeVideo\backups` içindedir.

### Program açılmıyor veya hatalar gösteriyor

İşleyiş kayıtları (günlükler) `%LOCALAPPDATA%\MeuEditorDeVideo\logs` klasöründe tutulur. Klasörü açmak için **Yardım › Günlükler klasörünü aç** menüsünü kullanın (ya da Windows + R tuşlarına basıp bu yolu yapıştırın ve Enter'a basın). Yardım isterken en son günlük dosyasını, **Yardım › Sistem bilgileri…** metniyle birlikte gönderin. Günlükler videolarınızın içeriğini içermez. Linux'ta klasör `~/.local/share/MeuEditorDeVideo/logs` konumudur.

### Linux'ta ekran kaydı çalışmıyor

Wayland ile çalışan Linux'ta (Ubuntu ve GNOME ile Debian'da varsayılan) sistem, diğer programların ekranı yakalamasına izin vermez: ekran kaydı kullanılamaz (bir uyarıyla birlikte) ve F10 yalnızca program ön plandayken çalışır. Kamera ve mikrofon çalışmaya devam eder. Ekranı kaydetmek için oturumu kapatın ve giriş ekranında **Xorg** oturumunu seçin (örneğin, "Xorg üzerinde Ubuntu").

### Kurulu sürümle ilgili sorular

Programın sürümünü, lisansını, gizlilik bilgilerini ve kullanılan bileşenler ile YZ modellerinin listesini görmek için **Yardım › Meu Editor de Vídeos hakkında** penceresini açın. Aynı pencerede **Web sitemizi ziyaret edin** sizin dilinizdeki Meu Editor de Vídeos sitesini açar, **GitHub** ise kaynak kodunu açar. Destek ile iletişim kurmak için **Yardım › Teknik destek** seçeneğini kullanın.

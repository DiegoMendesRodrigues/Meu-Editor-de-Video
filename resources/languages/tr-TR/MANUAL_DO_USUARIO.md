# Kullanım kılavuzu — Meu Editor de Vídeo

Bu kılavuz Meu Editor de Vídeo'nun nasıl kurulacağını, kullanılacağını ve yapılandırılacağını açıklar. Daha önce hiç video düzenlememiş olanlar için yazılmıştır. Menü ve düğme adları ekranda gördüğünüz adlarla aynıdır.

Kalın yazılan metinler menü, düğme ve seçenek adlarıdır. › simgesi bir menünün düzeylerini ayırır: **Dosya › Dışa aktar…** ifadesi, Dosya menüsünü açıp Dışa aktar'ı seçmek demektir.

## 1.6.0, 1.5.0 ve 1.4.1 sürümlerinin yenilikleri

**Sürüm 1.6.0 (16 Aralık 2026): renk, ses, büyütme ve maskeler için yerel YZ.** Yerel YZ bilgisayarınızda çalışır ve internete hiçbir şey göndermez; yalnızca isteğe bağlı YZ Merkezi harici sağlayıcıları kullanır.

- **YZ ile renk:** **Yerel YZ › Renk** sekmesinde **Rengi otomatik düzelt**, tek tıkla renk paletleri ve **Rengi eşleştir**; görüntü iyileştirme artık Real-ESRGAN ve APISR modellerini de kabul eder.
- **Videoyu büyüt (4×):** klibin bölümünü, bilgisayarınız için (ekran kartı veya işlemci) seçilen modelle büyütür ve tahmini süreyi gösterir.
- **Ses:** gerçek zamanlı **Sesi iyileştir** ve **Sesi güzelleştir**, klibin sesine göre kalibre edilmiş hazır senaryolar, YZ ile gürültü azaltma ve ses ile müziğin ayrılması. Özgün ses zaman çizelgesinde, sessize alınmış bir parçada kalır.
- **Akıllı maskeler:** **Akıllı fırça** birkaç tıklamayla nesnenin maskesini çizer; **Nesneyi izle** maskenin videoda nesneyi izlemesini sağlar (ve sahne kesiminde kendiliğinden durur); **Nesneyi kullan** renk, bulanıklaştırma veya siyah-beyaz efektini yalnızca nesneye ya da yalnızca arka plana uygular.
- **Nesneyi kaldır, nesnenin rengi ve kendi katmanı:** bir maskeyle, **Nesneyi kaldır** (MI-GAN) boşluğu arka planla doldurur, **Nesnenin rengini düzelt** yalnızca nesnenin rengini düzeltir ve **Kendi katmanında nesne** onu üstteki bir parçaya taşır. İzleme **Sonraki planda devam et** seçeneğini ve daha isabetli süre tahminini kazandı.
- **Daha fazla görsel efekt:** sekiz ailede on bir yeni efekt (Renk ve görüntü, Sinematik, Aydınlatma, Bozulma ve glitch, Parçacıklar ve ortam, Hareket ve kamera, Kompozisyon ve Görsel dönüşüm); kitaplık galerilerinde 59 hazır ön ayar: **Duotone**, **Rengi izole et**, **Tilt-shift**, **Yumuşak odak**, **Sinema**, **Aydınlatma**, **Dijital sinyal**, **Ortam**, **Kamera**, **Kompozisyon** ve **Sanatsal stil**. Rastgelelikli efektlerin bir **Seed** ayarı vardır; böylece sonuç monitörde ve dışa aktarmada aynı olur.
- **Yüz aksesuarları:** **Video › Retuş** bölümündeki yeni **Yüz aksesuarları** efekti, gözlük, şapka, taç, kulaklar, bıyık, sakal, palyaço burnu ve maskeyi yüze sabitler (program için çizilmiş 15 adet 2B model). Aksesuar, videoda yüzü kare kare izler.
- **Ekran kaydında yakınlaştırma:** kayıt sırasında **Ctrl+Alt** tuşlarına bir kez dokunmak ekranı %25 büyütür, imleç boyutunu ikiye katlar ve görüntünün fareyi izlemesini sağlar; bir dokunuş daha normale döndürür. Kayıt penceresi, başlamadan önce kısayol tuşlarını gösterir (Windows'ta).
- **Üç yeni uzak YZ sağlayıcısı:** **Alibaba** (Wan 3.0, Wan 2.7 ve Wan 2.6; bir bölge yöneticisiyle), **BytePlus** (Seedance 2.5, 2.0 ve 1.0) ve **Vidu** (Vidu Q3 Pro, Q3 Turbo ve Q3 Pro Fast). **Uzak ve Bulut Yapay Zeka Merkezi**'ne bakın.
- **Daha hızlı ve daha güvenli nesne kaldırma:** MI-GAN modeli (yaklaşık 27 MB) arka planı ekran kartında, kare başına yaklaşık 0,04 sn'de doldurur ve program, maske izleme klibin bitiminden önce sona erdiğinde uyarır. **Sanal asistan** da YZ Merkezi'nin içinde açılır.
- **Sanal asistan** artık YZ'ler hakkında da yanıt verir: YZ Merkezi'ndeki sağlayıcılar, modeller, fiyatlar ve karşılaştırmalar ile yerel YZ'ler.
- Mavi bir çizgi Özellikler sekmelerinin bölümlerini ayırır ve uzun süren görevler panelin üstünde bir ilerleme uyarısı gösterir.
- **BytePlus ve Vidu ile görüntü ve ses:** iki sağlayıcı artık YZ Merkezi üzerinden videonun yanı sıra görüntü ve ses de üretiyor.
- **Daha düzenli YZ Merkezi:** kullanmadığınız modelleri listelerden gizleyin, sağlayıcı iptali reddettiğinde görevi izlemeye devam edin ve ücretlendirme birimlerini simülatörde ve karşılaştırmada açık yazılmış olarak görün.
- **Düzenleyici nerede kaldığınızı hatırlar:** YZ Merkezi'nden döndüğünüzde Özellikler paneli, düzen, yakınlaştırma ve YZ formlarındaki metinler olduğu gibi kalır.

**Sürüm 1.5.0 (7 Aralık 2026): uzak ve bulut YZ'ler.** En büyük yenilik, düzenleyiciyi harici yapay zekâ sağlayıcılarına (OpenAI, Anthropic, fal.ai, Runware, ElevenLabs, WaveSpeedAI, Magnific, HeyGen ve Kie.ai) bağlayan **Uzak ve Bulut Yapay Zeka Merkezi**'dir; kendi API anahtarınızla görüntü, video ve ses üretmenizi ve metin yazmanızı sağlar. Kapalı gelir ve her gönderim için sizin iznizi almadan bilgisayarınızdan hiçbir şey çıkmaz. Ayrıntılar için **Yapay zekâ** bölümündeki **Uzak ve Bulut Yapay Zeka Merkezi**'ne bakın.

![Model kataloğu: filtreler, model listesi ve seçilen modelin formu.](imagens/en/central-catalogo.jpg)

- **Genel bakış, Sağlayıcılar ve Model kataloğu:** her sağlayıcının anahtarını kaydedin, bakiyeyi görün ve modelleri sağlayıcıya, içerik türüne ve modelin ne yaptığına göre filtreleyin.
- **Fiyat karşılaştırıcısı ve Maliyet simülatörü:** bir şey göndermeden önce maliyeti tahmin edin.
- **Her gönderimde onay, maliyet sınırları ve Tüketim geçmişi:** neyin gönderileceğini görür, ne kadar harcayacağınızı denetler ve tüketimi döneme ve sağlayıcıya göre izlersiniz.
- **Görevler ve Test görüntüleyicisi:** üretimi izleyin, sağlayıcı izin verdiğinde iptal edin ve sonuçla ne yapacağınıza karar vermeden önce onu görün ve dinleyin.
- **Sonuç kütüphanesi:** tamamlanan her sonuç, küçük resim, filtreler ve projeye ekleme düğmeleriyle birlikte yalnızca bir kez Library klasörüne indirilir.
- **Düzenleyicide uzak YZ:** Özellikler panelinin **Uzak YZ** sekmesi, seçili klibi ve medyalarınızı kullanarak uzak YZ'lere istek gönderir ve sonucu kendiliğinden projenin kitaplığına ve zaman çizelgesine yerleştirir.
- **Yerel Yapay Zeka Modelleri:** **Araçlar › Yerel Yapay Zeka Modelleri** menüsü, bilgisayarınızda çalışan modelleri yönetir; bu modeller internet olmadan da çalışmaya devam eder.

**Sürüm 1.4.1 (4 Aralık 2026).**

- YZ modellerinin indirilmesi, bir ağ hatasından sonra kendiliğinden yeniden dener ve dosya yayından kalktığında ne yapılacağını açıklar.
- Konuşma penceresi (altyazılar ve ses) artık arayüz diliyle gelir ve Fransızca ile Almanca'yı içerir.
- **Filtreler**, **Efektler** ve **Renk** galerileri gerçek video karelerinden yapılmış küçük resimler gösterir; **Yerel YZ** sekmesi ise **Arka planı kaldır** sonucunu gösterir.
- Siteden altı dil daha kurulabilir (İtalyanca, Endonezce, Türkçe, Tagalogca, Felemenkçe ve Danca); kılavuz da aynı dildedir.
- Program Windows 11 ve Linux'ta çalışır (Debian 12 veya daha yeni, Ubuntu 22.04 veya daha yeni); Debian ve Ubuntu, Fedora ve Arch Linux için paketler sunulur.
- Düzenleyiciyi kapatırken oluşan hata giderildi; metinler ve çeviriler altı dilde gözden geçirildi.

## İlk adımlar

Meu Editor de Vídeo 64 bit Windows 11 ve 64 bit Linux (Debian 12 veya daha yeni, Ubuntu 22.04 veya daha yeni) üzerinde çalışır. Windows'ta iki kurulum dosyasından birini kullanın:

- **MeuEditorDeVideo-…-Setup.exe**: tam kurulum programı. Çoğu kişi için önerilir.
- **MeuEditorDeVideo-…-x64.msi**: Windows Installer paketi; Windows'un standart yöntemiyle kurmayı tercih edenler için.

Dosyayı çalıştırın, ekrandaki adımları izleyin ve sonunda programı Başlat menüsünden açın. Ayrıca başka bir şey kurmanız gerekmez.

> Windows "Windows bilgisayarınızı korudu" uyarısını gösterirse "Ek bilgi" ve ardından "Yine de çalıştır" seçeneğine tıklayın. Bu uyarı, dijital imza sertifikası olmayan programlarda görünür.

**Linux**'ta **meu-editor-de-video_…_amd64.deb** paketini `sudo apt install ./meu-editor-de-video_…_amd64.deb` komutuyla kurun; apt gerekli kitaplıkları da birlikte kurar. Ardından programı uygulama menüsünden ya da `meu-editor-de-video` komutuyla açın. Metin seslendirmesi için `espeak-ng` paketini de kurun.

### Bilgisayar gereksinimleri

Bunlar ürün şartnamesinde öngörülen gereksinimlerdir:

- **Asgari:** 64 bit Windows 11, Intel Core i5 veya AMD Ryzen 5 işlemci, 16 GB RAM, Direct3D uyumlu ekran kartı ve en az 512 GB SSD.
- **Önerilen:** 64 bit Windows 11, Intel Core i7 veya AMD Ryzen 7 işlemci, 32 GB veya daha fazla RAM, 8 GB veya daha fazla video belleğine sahip NVIDIA RTX ya da AMD Radeon ekran kartı ve 1 TB veya daha büyük NVMe SSD.

Programın çalışması için ayrı bir ekran kartı zorunlu değildir; ancak önizleme, dışa aktarma ve yapay zekâ özelliklerini çok daha hızlı hale getirir.

Linux'ta aynı bellek ve depolama gereksinimleri geçerlidir; yapay zekâ özellikleri işlemci üzerinde çalışır.

### Programı açtığınızda

![İlk açılışta gösterilen Meu Editor de Vídeo'a hoş geldiniz penceresi.](imagens/en/boas-vindas.jpg)

İlk açılışta (ya da programın tercihlerinden herhangi biri eksik veya boşsa) **Meu Editor de Vídeo'a hoş geldiniz** penceresi açılır. **Ad Soyad**, **Sistem dili**, **Tema** (Açık, Koyu veya İşletim sistemini takip et) ve **Yeni güncellemeleri aylık denetle** (Evet veya Hayır) alanlarını doldurup **Tercihleri kaydet** düğmesine tıklayın. Tüm alanlar zorunludur ve pencere ancak kaydedildikten sonra kapanır. Başka bir dil seçerseniz program o dilde yeniden başlar. Tercihleri daha sonra **Araçlar › Ayarlar… › Genel** yolundan değiştirebilirsiniz.

Program doğrudan düzenleme ekranında, "Başlıksız" adlı yeni ve boş bir projeyle açılır. Düzgün kapatılmamış bir projenin kopyası varsa program onu kurtarmak isteyip istemediğinizi sorar (Kaydetme, otomatik kaydetme ve kurtarma bölümüne bakın).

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
- **Medya Kitaplığı** (solda): üstte Medya Kitaplığı, Videolar, Görüntüler, Sesler, Grafik Öğeler, Metinler, Geçişler, Efektler ve Renk sekmeleri bulunur. Tam adı görmek için fareyi bir sekmenin üzerine getirin. İçe aktarılan medyalar küçük resim ve süreyle birlikte ızgarada görünür.
- **Önizleme** (ortada, üstte): videonun sonucunu gösterir. Üstte önizleme çözünürlüğü, Proxy düğmesi ve önizlemenin kitaplığı ve zaman çizelgesini kaplamasını sağlayan **Monitörü büyüt** düğmesi bulunur (Özellikler paneli görünür kalır; geri yüklemek için yeniden tıklayın); altta konum çubuğu (herhangi bir noktaya gitmek için sürükleyin), oynat, duraklat ve kare kare ilerle düğmeleri, ses düzeyi, kare yakalama (geçerli kareyi proje çözünürlüğünde PNG veya JPEG olarak kaydeder; **Dosya › Geçerli kareyi dışa aktar…** ile de yapılır) ve tam ekran yer alır.
- **Özellikler** (sağda): seçili öğenin bilgilerini ve ayarlarını gösterir. Sekmelere ayrılmıştır: **Proje** (çözünürlük, kare hızı, süre, medya ve klip sayısı, dosya), **Medya**, **Video**, **Metin**, **Kompozisyon**, **Yerel YZ**, **Uzak YZ**, **Ses**, **Efektler**, **Renk** ve **Geçmiş**. Sağ alt köşedeki **Kullanım kılavuzu** ve **Sanal asistan** kısayolları yardımı tek tıkla açar.
- **Zaman çizelgesi** (altta): videonuzu oluşturduğunuz yer. Her yatay satır bir izdir. Hemen üstünde bir araç çubuğu bulunur.

> Proje adı "● kaydedilmedi" işaretiyle göründüğünde, henüz kaydedilmemiş değişiklikler vardır. **Dosya › Kaydet** veya Ctrl+S kullanın.

### Özellikler panelini daraltma ve açma

![Daraltılmış Özellikler paneli: sağda yalnızca sekme simgelerinin şeridi.](imagens/en/painel-recolhido.jpg)

Sağdaki Özellikler paneli daraltılmış kalabilir: yerinde yalnızca sekmelerin simgelerinden (Proje, Medya, Video, Metin, Kompozisyon, Yerel YZ, Uzak YZ, Ses, Efektler, Renk, Geçmiş) oluşan dar bir şerit görünür ve altında **Kullanım kılavuzu** ile **Sanal asistan** kısayolları bulunur. Program böyle açılır; panel daraltıldığında önizleme ve zaman çizelgesi daha fazla yer kazanır.

- **Daraltma:** panel açıkken, sağ üst köşesindeki **»** düğmesine tıklayın. (**Video** yerleşim modunda panel daralmaz.)
- **Yeniden açma:** şeridin üstündeki **«** düğmesine tıklayın; panel eski genişliğiyle geri gelir.
- **Doğrudan bir sekmede açma:** istediğiniz sekmenin simgesine (örneğin **Renk**) tıklayın; panel doğrudan o sekmede açılır. **Kullanım kılavuzu** ve **Sanal asistan** yardımı paneli genişletmeden açar.

### Menüler

![Düzenleyicinin menü çubuğunda açık Araçlar menüsü.](imagens/en/menus.jpg)

- **Dosya**: yeni proje, **şablondan yeni**, aç, medya içe aktar, görüntü dizisi içe aktar, kaydet, farklı kaydet, yedek kopya oluştur, dışa aktar, işleme kuyruğu, geçerli kareyi dışa aktar (PNG veya JPEG) ve son beş proje.
- **Düzenle**: geri al ve yinele; tümünü seç; böl; **kesimleri birleştir** (bir bölmeyi geri alır: kesim noktasındaki cetvele tıklayın; yalnızca iki taraf farklı ayar olmadan aynı medyanın devamıysa kullanılabilir); kes, kopyala, imlece yapıştır ve çoğalt; sil, sil ve boşluğu kapat (yalnızca klibin parçasında) ve **sil ve birleştir** (boşluğu tüm parçalarda kapatır ve senkronizasyonu korur; kilitli parçalar taşınmaz ve başka bir parçadaki bir klip kaldırılan bölümün bir kısmını kaplıyorsa işlem reddedilir).
- **Görüntüle**:
  - **Düzen modu**: **Varsayılan**; **Zaman çizelgesi** (zaman çizelgesi tüm genişliği kaplar); **Video** (monitör sağ yarıyı, tüm yüksekliği kaplayacak şekilde yerleşir).
  - **Oynatma kalitesi**: Otomatik, Tam, 1/2 veya 1/4.
  - **Video yakınlaştırma düzeyi**: Sığdır (monitöre sığar) veya %10 ile %400 arası; monitör boyutunun üzerinde kaydırma çubukları görünür.
  - **Oynat/Duraklat**, **Durdur** (oynatmanın başladığı noktaya döner) ve **Döngü oynatma aralığı** (zaman çizelgesindeki seçimi tekrarlar; seçim yoksa tüm projeyi).
  - **Cetvel**: görüntünün üstünde ve solunda piksel cinsinden video cetvelleri.
- **Proje**: medyaları projeye paketle, **otomatik yeniden çerçeveleme**, **şablon olarak kaydet**, **ayarlama katmanı**, **birleşik klip**, **bölünmüş ekran**, **çoklu kamera** ve eksik medyayı bul (bkz. [Ayarlama katmanları, birleşik klipler, bölünmüş ekran ve çoklu kamera](#camadas-de-ajuste-clipes-compostos-tela-dividida-e-multicamera)).
  - **Şablon olarak kaydet…** kaydedilmiş projenin bir kopyasını şablonlarınıza ekler. **Dosya › Şablondan yeni…** bir şablon seçer (sizin şablonunuz ya da bir paketten gelen), yeni projenin nereye kaydedileceğini sorar ve kopyayı açar; şablon olduğu gibi kalır.
  - **Otomatik yeniden çerçeveleme…** projenin biçimini değiştirir (Reels, TikTok ve Shorts için 9:16; 1:1; 4:5; 16:9) ve her video ve görüntü klibini yeni kareyi kaplayacak şekilde yeniden konumlandırır. **Takip et** bölümünde **Yüz**, **Tüm vücut** veya **Karenin merkezi** seçin. Kişiyi izlemek için program arka plan kaldırma modelini kullanır ve konum anahtar kareleri oluşturur; bunları sonra Video sekmesinde ayarlayabilirsiniz. Metinler olduğu gibi kalır. İlerleme **Yerel YZ** sekmesinde görünür ve her şey tek bir Ctrl+Z ile geri alınır.
- **Araçlar**: ses miksajı, altyazı düzenleyici, altyazıları içe ve dışa aktarma, **metinden konuşmaya**, **medyayı analiz et**, **ekranı, web kamerayı ve mikrofonu kaydet**, **içerik paketleri**, YZ modelleri ve ayarlar.
  - **Ekranı, web kamerayı ve mikrofonu kaydet…** masaüstünü, ekranın bir köşesinde bir web kamerayı ve bir mikrofonun sesini aynı anda, tek bir MP4 dosyasına kaydeder. Birden fazla monitörde, **Kaydedilecek ekran** bölümünden hangi ekranın (ya da hepsinin) kaydedileceğini seçin. Ardından **Ne kaydedilecek** bölümünde **Tüm ekran** veya **Yalnızca bir pencere** seçin; ikinci durumda, **Kaydedilecek pencere** bölümünden seçilen ekrandaki açık pencerelerden birini seçin (simge durumuna küçültülmüş pencereler görünmez; kayıt sırasında pencereyi açık ve görünür tutun). Web kamerası, kaydedilen ekran genişliğinin onda birini kaplar. **Kaydet**'e tıkladığınızda program simge durumuna küçülür ve kayıt başlamadan önce ekranın ortasında 5, 4, 3, 2, 1 geri sayımı görünür. Durdurmak için **F10** tuşuna basın (herhangi bir program ön plandayken çalışır); program yeniden görünür. Kayıt **Kayıtlar** klasörüne (projenin yanına ya da Videolar › Meu Editor de Vídeo içine) gider, kitaplığa (Kayıtlar kategorisi) girer ve seçenek işaretliyse imleçteki konumdan zaman çizelgesine yerleşir. Ekran olmadan yalnızca web kamerası kaydedilir. Wayland'li Linux'ta ekran kaydedilemez ve F10 yalnızca program ön plandayken çalışır. **Kayıt sırasında yakınlaştırma (Windows):** kayıt sürerken **Ctrl+Alt** tuşlarına bir kez dokunun (iki tuş birlikte, başka tuş olmadan); ekran %25 büyür: imleç iki kat büyür, büyütülmüş görüntünün ortasında kalır ve görüntü fareyi izler. Bir dokunuş daha normale döndürür. Yakınlaştırma kaydedilen dosyaya işlenir. Tuşlar kayıttan önce pencerede görünür ve **Ayarlar › Kısayollar** bölümünden değiştirilebilir.
  - **İçerik paketleri…** çıkartma, başlık ve proje şablonu paketlerini (.medpack dosyaları) kurar, dışa aktarır ve kaldırır. Paket, `figurinhas` (PNG, GIF, WebP, JPEG veya SVG), `titulos` (.medtitle) ve `modelos` (.med) klasörlerini içeren bir ZIP dosyasıdır; isteğe bağlı olarak adını içeren bir `pacote.json` dosyası da bulunabilir (örneğin `{"nome": "Festa Junina"}`). Kendiniz kaydettiğiniz öğeler **Öğelerim** paketinde durur; paylaşmak için **Dışa aktar…** kullanın.
  - **Metinden konuşmaya…** metni, bilgisayarda kurulu seslerle, internet olmadan seslendirmeye dönüştürür. Metni yazın, **Ses** ve **Hız**'ı seçin ve **Üret ve ekle**'ye tıklayın: ses kitaplığa (Seslendirme kategorisi) girer ve imlecin konumuna, ilk boş ses parçasına ya da Seslendirme adlı yeni bir parçaya yerleşir. Daha fazla ses (örneğin Portekizce olanlar) için bunları **Windows Ayarları › Saat ve dil › Konuşma** bölümünden kurun. Linux'ta seslendirme espeak-ng kullanır (`espeak-ng` paketini kurun).
  - **Medyayı analiz et** medya kitaplığındaki tüm medyalara etiket verir: tür, yön (yatay, dikey, kare), çözünürlük (HD, Full HD, 4K), süre (kısa, uzun) ve ses. Modeller kuruluysa ayrıca **konuşma** ya da **konuşma yok**, **sahne** sayısı ve **kişi** ya da **kişi yok** etiketleri de eklenir. Etiketler medyanın üzerine fare getirildiğinde görünür ve kitaplıktaki **Ara…** kutusu da bu etiketlerde arama yapar.
- **Yardım**: **Kullanım kılavuzu** (F1), **Sanal asistan** (Shift+F1), **Klavye kısayolları…**, **Sistem bilgileri…**, **Günlükler klasörünü aç**, **Üçüncü taraf lisansları**, **Meu Editor de Vídeo hakkında**, **Teknik destek** (hizmet sayfasını tarayıcıda, programın dilinde açar), **Güncellemeleri denetle** (yayınlanan sürümün kurulu sürümle aynı olup olmadığını internetten sorgular ve aynı ya da farklı olmasına göre "En son sürümü kullanıyorsunuz!" iletisini ya da sürümü, dilleri, desteklenen sistemleri, yazarı ve Microsoft Store ile AplicativosIA.Online sitesinden indirme bağlantılarını içeren **Yeni sürüm mevcut** penceresini gösterir; **Bu pencereyi kapat**'a tıklandığında denetim tarihi saklanır). **Meu Editor de Vídeo hakkında** içinde LinkedIn simgesi yazarın profilini tarayıcıda açar. Orada ayrıca **Web sitemizi ziyaret edin** (programın sitesi, arayüz dilinde) ve **Meu Editor de Vídeo GitHub sayfasını ziyaret edin** (kaynak kodu) bağlantıları bulunur.

**Kullanım kılavuzu**, bu kılavuzu programın içinde, internet olmadan açar. Soldaki liste her konuya götürür ve Ctrl+F ile bir kelime aranabilir. Pencere, düzenleme yaparken açık bırakılabilir.

**Klavye kısayolları…** kullanımdaki kısayolları gösterir, değiştirdikleriniz dahil. **Sistem bilgileri…** sürümü, Windows'u, işlemciyi, belleği, ekran kartını, YZ modellerini ve programın klasörlerini gösterir; **Kopyala** düğmesi her şeyi panoya alır ve yardım isterken işe yarar.

## Medya içe aktarma

İçe aktarma, kullanacağınız dosyaları (videolar, fotoğraflar, müzikler ve kayıtlar gibi) projeye almaktır. Özgün dosyalar değiştirilmez.

### Kabul edilen biçimler

![Dosya çözünürlüğünü ve kare hızını gösteren medya kitaplığı.](imagens/en/formatos.jpg)

- **Video**: MP4, M4V, MOV, MKV, WebM, AVI, WMV, FLV, MPG ve MPEG, M2TS, MTS, TS, 3GP, OGV, MXF ve VOB.
- **Ses**: MP3, WAV, AAC, M4A, FLAC, OGG, OGA, Opus, WMA, AIFF, AIF, AC3 ve AMR.
- **Görüntü**: JPG ve JPEG, PNG, BMP, TIF ve TIFF, WebP, TGA, JFIF ve SVG.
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

Bu pencereyi istediğiniz zaman **Proje › Eksik medyayı bul…** ile açabilirsiniz. İnternetten indirilmiş bir projede program, ağdaki başka bir bilgisayarda bulunan medyaları ve LUT'ları aramaz; çünkü o bilgisayara sorgu yapmak bile ona Windows erişim bilgilerinizi göndermiş olur: bu medyalar eksik görünür ve LUT'lar devre dışı kalır. Projenin kaynağına güveniyorsanız, medyaları bu pencerede bulun ve LUT'ları **Özellikler** panelinde etkinleştirin.

Projeyi başka bir bilgisayara taşırken bu sorunu önlemek için **Proje › Medyaları projeye paketle…** kullanın. Bu, medyaları proje dosyasının içine kopyalar.

### Proxy'ler (düzenleme için hafif sürümler)

Proxy, büyük bir videonun 540p çözünürlükteki hafif bir kopyasıdır; yalnızca önizlemenin daha akıcı olması için kullanılır. Dışa aktarma her zaman özgün dosyayı kullanır.

- Proxy oluşturmak için kitaplıktaki videoya sağ tıklayın ve **Düzenleme proxy'si üret (540p)** seçeneğini seçin.
- Bir proxy'yi silmek için **Proxy'yi sil** seçin.
- Monitörde **Önizlemede proxy kullan** seçeneği proxy kullanımını açar ya da kapatır.
- **Araçlar › Ayarlar…** bölümünde, 1080p'den büyük videolar için proxy'lerin otomatik üretilmesini isteyebilirsiniz.

## Zaman çizelgesinde düzenleme

Zaman çizelgesi, videonun soldan sağa doğru birleştirildiği yerdir. **İmleç** (dikey bir çizgi), önizlemede o anda görülen anı gösterir. Parçalara yerleştirilen medya parçalarına klip denir.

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
- **Basamaklı düzenleme (ripple)**: açıkken, bir klibi taşımak veya kırpmak sonraki klipleri iterek boşluk bırakmaz. **Manyetik zaman çizelgesi** (ripple düğmesinin yanındaki düğme) daha da ileri gider: her düzenlemeden sonra video ve görüntü parçalarındaki klipler birbirine oturur, boşluk ve çakışma kalmaz, başlangıç sırasına göre dizilir; parçanın ilk klibi bulunduğu yerde kalır, bir videoya bağlı ses kayma miktarını izler (başka bir klibe çarpmıyorsa) ve ses, metin, altyazı, efekt parçaları ile kilitli parçalar değişmez. Açtığınızda zaman çizelgesinde zaten bulunan her şey bir seferde oturtulur ve **Geri al** önceki duruma döndürür.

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
- **Birleşik klip** (**Proje › Birleşik klip oluştur…** veya bağlam menüsü): seçili klipleri (bağlı seslerle birlikte) tek bir klipte birleştirir; bu klip tek bir klip gibi taşınır, kesilir ve efekt alır. Özgün parçalar ve konumlar klibin içinde saklanır. **Bileşik klibi geri al**, klipleri yeni parçalarda, yalnızca birleşik klibin gösterdiği bölümle zaman çizelgesine geri verir. Birleşik klibin sesi, sıradan bir klipte olduğu gibi, birleşik klibin kendi hızını, hız eğrisini (Time Warp) ve tersine oynatmasını izler.
- **Bölünmüş ekran** (**Proje › Bölünmüş ekran**): her biri farklı bir parçada olan 2 ila 4 video veya görüntü klibi seçin ve bir şablon seçin: **2 yan yana**, **2 üst üste**, **3 sütun**, **3 şerit**, **1 büyük ve 2 küçük** veya **4 ızgarada**. Her klip (parça sırasına göre, yukarıdan aşağıya) karenin kendi bölümünü kaplayacak şekilde büyütülür ve fazlalık kırpılır. Ardından konumu ve kırpmayı Video sekmesinde ayarlayın.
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

![Klibin Özellikler panelinde Video sekmesi: dönüşüm ve 3B.](imagens/en/aba-video.jpg)

Bu sekme klibin hareket ve zaman ayarlarını bir araya getirir:

- **Dönüşüm**: X ve Y konumu, ölçek, döndürme ve opaklık. Her değerin yanındaki ◇ düğmesi bir anahtar kare oluşturur. Bunu doğrudan monitörde de yapabilirsiniz: klip zaman çizelgesinde seçiliyken, taşımak için videonun içinde sürükleyin, döndürmek için kutunun üstündeki yuvarlak tutamacı sürükleyin (Shift ile 15'er derece) ve resimlerde, çıkartmalarda, videolarda ve şekillerde boyutunu değiştirmek için bir köşesini sürükleyin. Metinler yalnızca taşınabilir ve döndürülebilir.
- **Anahtar kareler**: bir anahtar kare belirli bir andaki değeri saklar. Anahtar kareler olduğunda program değeri aralarında kademeli olarak değiştirir. Aralarında gezinmek için **Önceki anahtar kare** ve **Sonraki anahtar kare** düğmelerini, eğriyi seçmek için **İnterpolasyon** ayarını kullanın: Yumuşak (giriş ve çıkış), Doğrusal, Hızlanıyor, Yavaşlatılıyor veya Koru (sıçrama).
- **3D (perspektif)**: kliplere derinlik hissi vermek için X dönüşü, Y dönüşü ve derinlik. **3B kart çevirme** düğmesi klibi bir kart gibi döndürür. Tam bir 3B model değildir.
- **Hazır animasyonlar**: sola kaymak, yakınlaşarak belirmek, Ken Burns (yavaş yakınlaştırma), nabız, döndürme, sallanma, zıplama ve belirip kaybolma gibi uygulanmaya hazır hareket efektleri.
- **Kırpma**: videonun kenarlarını soldan, üstten, sağdan ve alttan keser. Denetimler yalnızca kenarları gizler; proje boyutu aynı kalır. Videonun gerçekten kırpılmış boyutta olması için **Kırpmayı videoya uygula** düğmesine tıklayın: proje, orijinal videonun piksellerinde kırpılan alanın boyutunu alır (soldan %25 kesilmiş bir 1920×1080 kayıt 1440×1080 olur), kırpılan alan kareyi doldurur ve dışa aktarma bu boyutlarda yapılır. Metinler ve diğer klipler de buna uyar. Klip döndürülmüş olmamalı ve konum ya da ölçek anahtar karelerine sahip olmamalıdır. Ctrl+Z geri alır.
- **Miks**: diğer katmanlarla karıştırma modu (Çarp, Ekran, Bindir, Yumuşak ışık, Ekle, Koyulaştır, Açıklaştır ve Fark gibi). Hemen altında **Track Matte**, metin dolguları, logo açılışları, luma geçişleri ve katmanlı efektler için başka bir parçayı klibin mat kaynağı (maske) olarak kullanır: **İz seç** bölümünde maske olarak hizmet eden parçayı (video, görüntü, metin veya altyazı) ve **Birleştirme yöntemi** bölümünde modu seçin: **Alpha Matte** (parçanın kapladığı yerde, şeffaflığa göre görünür) veya **Luma Matte** (parçanın açık olduğu yerde görünür; koyu kısım kaybolur); **Ters çevir** klibi parçanın kaplamadığı yerde gösterir. Bir klip parçayı maske olarak kullanırken parça tek başına görünmez ve kaynak parçada o anda klip yoksa maske boş olur.
- **Solma**: **Kademeli giriş** ve **Kademeli çıkış**, 0 ile 10 saniye arasında; klibin yumuşakça belirmesini ve kaybolmasını sağlar.
- **Hız**: hazır hızlar veya başka bir hız. 1×'in altında **Yumuşatılmış ağır çekim** seçeneği, sıçramaları azaltmak için komşu kareleri karıştırır. **Ters oynat** klibi sondan başa doğru gösterir; bağlı ses de tersine çevrilir (klibin bağlam menüsünde de bulunur; klip zaman çizelgesinde ◀ simgesini alır). Dondurulmuş karelerde geçerli değildir. Ters oynatırken program önceki bölümü bloklar halinde çözer ve video başına en fazla 192 MB bellek kullanır; uzun videolarda oynatmanın daha akıcı olması için proxy kullanın.
  - **Enterpolasyonla ağır çekim (optik akış)**: 1×'in altında, hareketi izleyerek ara kareleri oluşturur; bu, basit karıştırmadan daha akıcıdır. Model gerektirmez, ancak oynatmayı ve dışa aktarmayı yavaşlatır.
  - **Eğri**: hız eğrisi (speed ramping). Klibin içinde hızlanıp yavaşlaması için **Montaj**, **Kahraman**, **Mermi**, **Zıplama**, **Hızlandır** veya **Yavaşlat** seçin; klibin süresi ve videonun kullanılan bölümü değişmez. **Sabit (eğri yok)** normale döner. Yumuşakça hızlanıp yavaşlayan bir ağır çekim (Time Warp) için **Ortada yavaş**, **Sonda hızlanır** veya **Nabız** seçin ya da herhangi bir eğride **Time Warp: eğriyi yumuşat** kutusunu işaretleyin; aşağıdaki grafik eğrinin bir düzenleyicisidir: yatay eksen klibin zamanı, dikey eksen hızdır (0,1× ile 10× arası, 1×'te kesik çizgiyle). Bir noktanın anını ve hızını değiştirmek için onu sürükleyin; boş bir yere çift tıklayarak nokta oluşturun, bir noktaya çift tıklayarak (veya seçip Delete kullanarak) kaldırın; her zaman en az iki nokta kalır. Klavyeyle, Tab bir noktadan diğerine geçer ve ok tuşları seçili noktayı taşır (Shift ile daha büyük adımlarla). Grafiğin altındaki metin seçili noktayı sayılarla gösterir ve tek bir sürükleme tek bir Geri al sayılır. Klibin zaman çizelgesindeki süresi değişmez. Eğriyle klibin sesi hızı izler (hızlandığında incelir, yavaşladığında kalınlaşır; perdeyi koruma seçeneği eğriyle geçerli değildir). Klibi bölerken veya kırparken her parça eğrinin doğru bölümünü korur ve her anda görünen değişmez; **Kesimleri birleştir** aynı eğrinin parçalarını yeniden birleştirir.
  - **Hareket bulanıklığı**: konum, ölçek ya da döndürme anahtar karelerle canlandırıldığında hareket izi. %100'de iz, tam bir karelik aralığı kaplar.
- **Kareyi dondur**, **Bölümü tekrarla**, **Kareyi doldur**, **90° döndür** ve yatay ile dikey **Aynala**.
- **Giriş geçişi**: bu klip ile aynı izde ondan önce gelen klip arasında bir geçiş uygular. Bunun için iki klibin birbirine bitişik olması gerekir. Geçişi ve **Geçiş süresini** seçersiniz. Önünde bitişik bir klip yoksa (tek başına bir resim, çıkartma veya metin), geçiş bir giriş geçişidir: klibin başında başlar ve onu alttaki izlerin üzerinde ortaya çıkarır.

- **Kamera izleme**: **Kafa** veya **Gövde** seçin; sanal bir kamera kişinin bu bölümünü takip eder. Ayarlayın:
  - **Otomatik kesme (yakınlaştırma)**: görüntüyü hedefe yaklaştırır.
  - **Hareketi takip et**: kameranın hedefi ne kadar takip ettiği (%0'da merkezde kalır).
  - **Sallama**: hedefin etrafında kamera titremesi.
  - **Bulanık arka plan**: kişi dışında kalan her şeyi bulanıklaştırır.

  İzleme, **Yerel YZ** sekmesindeki kişi kesme modelini kullanır (henüz yoksa **YZ modelleri** bölümünden kurun). Model yoksa ya da karede kişi yoksa kamera ortada kalır ve arka plan bulanıklaştırılmaz. Efekt ayrıca **Efektler** sekmesinin uygulanan efektler listesinde de görünür.
- **Retuş**: kişinin yüzünü kare kare retuşlar. Klibe eklemek için **Güzellik**, **Makyaj** veya **Yüzleri bulanıklaştır** düğmesine tıklayın; ayarlar hemen altında görünür.
  - **Yüzleri bulanıklaştır**: her karede yüzü bulur ve **Bulanıklaştırma**, **Pikselleştir** ya da **Siyah şerit** ile gizler. **Yoğunluk** ve **Alan boyutu** değerlerini ayarlayın. Kare başına bir yüzle çalışır.
  - **Güzellik**: **Cilt · yumuşatma** ve **Cilt · aydınlatma**, **İfade satırları** ve **Göz altı torbaları** (bu bölgeleri yumuşatır) ve biçim ayarları: **Yüz · inceltme**, **Gözler · büyüt**, **Burun · inceltme**, **Ağız · boyut** ve **Kaşlar · kaldır** (negatif değerler tersini yapar).
  - **Makyaj**: hazır bir **Görünüm** seçin (Doğal, Glamour, Gece veya Pembemsi) ya da **Yok**, ve her ögeyi ayarlayın: **Kirpikler**, **Göz farı**, **Göz kalemi**, **Kaşlar**, **Ruj**, **Allık**, **Anahat**, **Vurgular**, **Göz rengi** ve **Çiller**. Göz farı, kaşlar, ruj, allık ve iris kendi rengine sahiptir. Değeri %0'ın üstünde olan bir öge kendi değerini ve rengini kullanır; %0 ise görünümün tanımladığı değer geçerlidir.
  - **Yüz aksesuarları**: galeriden bir aksesuar seçin ve **Ölçek**, **Yatay kaydır**, **Dikey kaydır**, **Döndür** ve **Opaklık** ayarlarını yapın. **Baş eğimini takip et** açıkken aksesuar yüzle birlikte döner. Efekt 2B'dir (düzlemde konum, boyut ve dönüş) ve karedeki en büyük yüzü kullanır; yüz yoksa hiçbir şey görünmez.

  Retuş, yüzdeki 478 noktayı bulan **Face Mesh V2** modelini kullanır. Modeli **Araçlar › Yerel Yapay Zeka Modelleri › Modelleri indir…** menüsünden kurun (yaklaşık 5 MB). Kişi kesme modeli kuruluysa, kafayı karede bulmaya yardımcı olur. Face Mesh modeli yoksa ya da yüz görünmüyorsa kare olduğu gibi kalır. Retuş, yüz karşıdan görünürken ve görüntünün büyük bir bölümünü kaplarken en iyi sonucu verir.

Kullanılabilir geçişler: Düz kesme, Çözündürme, Karartıp aydınlatma (solma), Yakınlaştırma, Kaydırma (sola, sağa, yukarı ve aşağı), İtme (sola ve sağa), Perde (sola, sağa, yukarı ve aşağı), Daire, Elmas, Saat ve Panjurlar.

### Efektler

![Kitaplıkta kategoriye göre video efektleri ve Özellikler bölümündeki Efektler sekmesi.](imagens/en/efeitos.jpg)

**Efektler** sekmesinde iki bölüm vardır. Üstte, her efektin bir küçük resminden oluşan bir ızgara bulunur; bu küçük resimler sonucu gerçek bir video karesi üzerinde gösterir. Efekti klipe eklemek için bunlardan birine tıklayın. Altta, efektlerin işlendiği sırayla **Uygulanan efektler** listesi yer alır. Listedeki her efektin ayarları için kaydırıcıları vardır; ayrıca **Yukarı taşı**, **Aşağı taşı** ve **Efekti kaldır** düğmeleri bulunur. Adının solundaki ok, ayarları gösterir veya gizler. Varsayılan değere dönmek için bir kaydırıcıya çift tıklayın. Renk ayarlarında, kaydırıcının altındaki renkli şerit değerin etkisini gösterir (örneğin, sıcaklıkta mavi ile turuncu arası).

Kullanılabilir görsel efektler:

- **Bulanıklaştırma**, **Keskinlik**, **Vinyet**, **Siyah beyaz**, **Sepya**, **Negatif**, **Pikselleştir**, **Tanecikli**, **Posterleştir** ve **Yumuşak parıltı**.
- **Chroma key**: yeşil, mavi veya seçtiğiniz başka bir renkteki arka planı kaldırır. Tolerans, geçiş yumuşaklığı, kenarların yumuşatılması, renk yansımasının kaldırılması ve arka planı şeffaf bırakma ya da düz renkle doldurma seçeneklerine sahiptir.
- **Kenarları iyileştir**: şeffaflığın kenarını daraltır veya genişletir, kenar renklerini yumuşatır ve temizler. Chroma key'den veya bir maskeden sonra kullanın.
- **360° yeniden çerçevele**: 360° bir videoyu (eş dikdörtgensel, genişliği yüksekliğinin iki katı) sıradan bir görünüme dönüştürür. **Yön**, **Eğim**, **Dönüş** ve **Görüş alanı** ayarlarını yapın ve **Görünümün en boy oranı**'nı seçin (16:9, 9:16, 1:1, 4:3 veya 4:5). Sanal kameranın videoda gezinmesi için bu değerlerde anahtar kareler oluşturun.
- **Lens düzeltme**: geniş açılı lenslerin ve aksiyon kameralarının (negatif değerler) ya da telefoto lenslerin (pozitif) neden olduğu düz çizgilerdeki eğriliği düzeltir. **Kenarları gizlemek için yakınlaştırma** boş köşeleri atmak için görüntüyü büyütür.
- **Video gürültü azaltma**: az ışıkta yapılan kayıtların tanecikliliğini yumuşatır. **Ayrıntıları koru** daha fazla dokuyu korur.
- **Hazır efekt aileleri:** kitaplık galerilerinde yeni efektler sekiz ailede yer alır: **Renk ve görüntü**, **Sinematik**, **Aydınlatma**, **Bozulma ve glitch**, **Parçacıklar ve ortam**, **Hareket ve kamera**, **Kompozisyon** ve **Görsel dönüşüm**. Her ailenin ön ayarları vardır; birini uyguladığınızda ayarlar **Uygulanan efektler** listesinde görünür ve değiştirilebilir.
- **Renk ve görüntü:** **Duotone** (iki renk: biri gölgelerde, diğeri vurgularda), **Rengi izole et** (yalnızca bir renk renkli kalır), **Tilt-shift** (keskin bir şerit ve geri kalan bulanık; bir minyatür gibi) ve **Yumuşak odak**.
- **Stilli efektler** (her birinin bir stil seçicisi ve ayarları vardır): **Sinema** (film greni, film yanığı, anamorfik, bokeh, renk sapması), **Aydınlatma** (ışınlar, ışık taraması, flaş, nabız), **Dijital sinyal** (gürültü, parazit, tüplü ekran, veri bozulması), **Ortam** (toz, sis, duman, kıvılcımlar, korlar, glitter, yapraklar), **Kamera** (hareket ve yakınlaştırma bulanıklığı, dolly zoom, el kamerası, izler, hız çizgileri), **Kompozisyon** (yuvarlatılmış köşeler, sudaki yansıma, çift çerçeve) ve **Sanatsal stil** (çizgi film, eskiz, çizgi roman, neon kontur, siluet, termal kamera, hologram, röntgen, suluboya, yağlıboya).
- Rastgelelikli efektlerin (gren, kıvılcımlar, gürültü ve diğerleri) **Seed (rastgeleliği değiştirir)** ayarı vardır: aynı seed ile sonuç monitörde ve dışa aktarmada aynıdır, başka bir seed rastgeleliği değiştirir. Bu efektler klibin zamanına göre kendiliğinden canlanır.
- **Ses görselleştirici**: bir müziğin sesiyle hareket eden çubuklar (normal veya aynalı) ya da bir dalga. Eklerken kitaplıktan müziği seçin; müziğin zaman çizelgesinde olması gerekir. Çubuk sayısını, yüksekliğini, rengini ve opaklığını ayarlayın. Bir video veya resim klibinde kullanın (örneğin, bir arka plan).

**Efektler** ve **Renk** sekmelerinde **Monitörde öncesi/sonrası karşılaştır** seçeneği, karşılaştırma yapabilmeniz için monitördeki bir çizginin solunda efektsiz ve renk düzeltmesiz videoyu gösterir. Bölmeyi değiştirmek için çizginin tutamacını sağa veya sola sürükleyin.

**Efekt ayarını canlandırma:** her görsel efekt kaydırıcısının yanında bir ◇ (anahtar kare) düğmesi bulunur. İmleci istediğiniz ana getirip ona tıklayın: ayar canlandırılır hale gelir ve anahtar kare olan yerde düğme ◆ olur. Bundan sonra, kontrolü başka bir anda hareket ettirmek orada bir anahtar kare oluşturur veya günceller ve program değeri aralarında kademeli olarak değiştirir (ilk anahtar karenin öncesinde ve sonuncunun sonrasında en yakın anahtar karenin değeri geçerlidir). Ayar canlandırıldığında ◀ ve ▶ düğmeleri (önceki veya sonraki anahtar kareye git) ile ✕ (ayarın tüm animasyonunu kaldır, geçerli andaki değeri koru) de görünür. ◆'ye tıklamak o andaki anahtar kareyi kaldırır. Anahtar kareler zaman çizelgesinde klibin tabanında eşkenar dörtgenler olarak görünür ve klibi taşıdığınızda onu izler. Klibi böldüğünüzde her parça doğru animasyonu alır; başlangıcı kırptığınızda animasyon içeriği izler; hızı değiştirmek anahtar karelerin zamanlarını değiştirmez. Yalnızca görsel efekt kaydırıcıları canlandırılabilir (stil seçiciler, renkler, eğriler ve ses efektleri canlandırılamaz). Efekt animasyonlu olarak kaydedilmiş bir dosya programın önceki bir sürümünde açılırsa yalnızca bu animasyon kaybolur.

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
- **Gece görüşü**: geceleri çekilmiş videoları iyileştirir. **Karanlık** modunda gölgeleri açar ve vurguları patlatmadan ayrıntıları kurtarır; **Aydınlık** modunda gürültüyü azaltır ve çok parlak tabelaları ve direkleri kontrol eder. Sahne türü, yoğunluk, gürültü azaltma ve vurguları koruma ayarları vardır.
- **Rengi otomatik düzelt** ve **Renk paletleri**: **Yerel YZ** sekmesinin **Renk** bölümünde, **Rengi otomatik düzelt** düğmesi klibin birkaç karesini analiz eder ve pozlama, kontrast, renk baskınlığı ve doygunluğu önceden ayarlanmış bir **Renk ayarları** efekti ekler (YZ modeli olmadan, yalnızca bu bilgisayarda); renk zaten dengeliyse hiçbir şey değişmez. Altta, **Renk paletleri** (Siyah beyaz, Sinema, Sıcak, Soğuk ve diğerleri) tek tıkla bir stil uygular. Değerler **Renk** sekmesinde düzenlenebilir kalır ve **Geri al** (Ctrl+Z) her şeyi geri döndürür.
- **Rengi eşleştir**: bir klibin rengini ve kontrastını başka bir klibinkine eşitler. Klibi seçin ve **Yerel YZ** sekmesinde **Rengi önceki kliple eşleştir**'i kullanın: program her klipten üç kareyi karşılaştırır ve kanal başına kazanç ve ofsetle efekti oluşturur. Bir orta yol için **Yoğunluk**'u ayarlayın.


![Yerel YZ sekmesi, Renk bölümü: Rengi otomatik düzelt, tek tıkla renk paletleri ve Rengi önceki kliple eşleştir.](imagens/en/ia-local-cor.jpg)

### Maskeler, izleme ve sabitleme

![Kompozisyon sekmesi; maskeler, hareket izleme ve sabitleme.](imagens/en/mascaras.jpg)

Bu özellikler **Kompozisyon** sekmesinde bulunur. Videolar, resimler, metinler ve grafik öğeler için çalışırlar.

- **Maskeler**: **+ Dikdörtgen**, **+ Elips** veya **+ Serbest** (noktalar; monitörde Ctrl+tıklama ile) ile bir şekil oluşturun. Maske, klibin görünen kısmını keser. Maskeleri toplayabilir, çıkarabilir veya kesişimini alabilir, maskeyi ters çevirebilir ve konturu yumuşatabilirsiniz.
- **Akıllı fırça**: **+ Akıllı fırça** ile, monitörde herhangi bir nesnenin (bir kişi, bir şapka, bir araba) üzerinden fırçayla geçin; YZ maskesini anında çizer. Dahil etmek için tıklayın veya sürükleyin; dışarıda kalanı çıkarmak için **Alt+tıklama** veya sağ tuş kullanın. **Enter** (veya monitörün üstündeki çubukta **Kabul et**) maskeyi oluşturur, **Esc** iptal eder ve **Backspace** son noktayı geri alır. Oluşturulan maske sıradan bir serbest maskedir: noktaları, yumuşatmayı, ters çevirmeyi ve şekil anahtarını diğerlerinde olduğu gibi ayarlayın. Kullanılan kare imlecin bulunduğu karedir ve imleci hareket ettirmek fırçayı iptal eder. Akıllı seçim modeli (SAM 2, yaklaşık 190 MB) henüz kurulu değilse, bölüm kendisi **Akıllı seçim modelini yükle** düğmesini gösterir. Her şey bu bilgisayarda çalışır.
- **Videoda nesneyi izle**: bir serbest maske seçiliyken, **Videoda nesneyi izle** bölümünde **Yön**'ü (imleçten sona, başa kadar veya tüm klip) ve **Mod**'u (Hızlı, Dengeli veya Hassas) seçin ve **Nesneyi izle**'ye tıklayın. Maske nesneyi izler ve anahtar şekiller kazanır. Düzeltmek için bir karede şekli ayarlayın ve oradan yeniden izleyin. Ekran kartıyla işlenen kare başına yaklaşık 0,2 sn sürer; işlemcide yaklaşık 2 sn. İzleme, başlamadan önce tahmini süreyi gösterir ve bir sahne kesiminde kendiliğinden durur (maske oradan sonra değiştirilmez). Nesne bir sahne kesiminde kaybolursa izleme orada durur; **Sonraki planda devam et** imleci sonraki planın ilk karesine götürür ve akıllı fırçayı, nesnenin bulunduğu yerde bir noktayla açar; böylece nesneyi yeniden işaretleyip oradan izleyebilirsiniz. Tahmini süre, son izlemede ölçülen süreye uyarlanır ve modelin yüklenmesi sayılmaz.
- **Nesneyi kullan**: bir maske seçiliyken **Renk yalnızca nesnede**, **Arka planı bulanıklaştır**, **Siyah-beyaz arka plan** ve **Nesneyi ayır** düğmeleri maskeyi (Ters çevir ve Renk maskesi seçenekleri) bir efektle tek bir düzenlemede birleştirir ve izlenen maske video boyunca geçerli kalır. Klibin efektleri yalnızca maskenin içinde (veya yalnızca dışında) geçerli olur. Üç düğme daha: **Nesnenin rengini düzelt** yalnızca nesnenin piksellerini analiz eder (hareketli maskeyi izleyerek) ve renk düzeltmesini tek tıkla ona uygular; **Kendi katmanında nesne**, nesneyi klibin üstündeki yeni bir parçaya kopyalar; böylece arka plana dokunmadan onu taşıyabilir, döndürebilir, büyütebilir veya ona efekt uygulayabilirsiniz; **Nesneyi kaldır** ise maske alanını, klibin tüm karelerinde, arkasında büyük olasılıkla bulunan arka planla doldurur (orada görünen düğmeyle kurulan MI-GAN modeli; ekran kartında çalışır, kare başına yaklaşık 0,04 sn (işlemcide yaklaşık 0,5 sn) ve tahmini süre başlamadan önce görünür; maske izleme klibin bitiminden önce sona ererse program uyarır. Daha yavaş ve yalnızca işlemcide çalışan LaMa modeli, zaten kuruluysa kabul edilmeye devam eder). Yeni video, maske olmadan klibinkinin yerini alır ve **Geri al** özgün hale döner.
- **Renk maskesi (yalnızca efektler)**: işaretlendiğinde maske klibi kırpmaz; renk düzeltmesini ve efektleri yalnızca kendi alanıyla sınırlar (örneğin, yalnızca yüzü aydınlatmak ya da yalnızca bir tabelayı bulanıklaştırmak). Maskenin yumuşatılmış kenarı geçişi sağlar.
- **Şekil anahtarı**: **◇ Şekil anahtarı** düğmesiyle maske zaman içinde şekil değiştirir.
- **Hareket izleme**: monitörde bir nesneyi işaretleyin, **İzle**'ye tıklayın; program o nesneyi izler. Başka bir klip de **Takip et** seçeneğiyle bu hareketi izleyebilir. Kapatmak için **Bırak**'ı kullanın.
- **Yüze sabitle**: bir metin, görüntü, şekil veya çıkartma seçiliyken (bir kişinin bulunduğu videonun üstündeki bir parçada), videoyu, **yüz noktasını** (gözlerin merkezi, sol veya sağ göz, burun, ağız, alın, çene veya yanaklar; sol ve sağ ekranda gördüğünüz gibidir) seçin ve **Sabitle**'ye tıklayın. Program yüzü, bilgisayarınızda bir kez ölçer ve öğe noktayı izlemeye başlar. İsterseniz **X kayması** ve **Y kayması**'nı, **Yumuşatma**'yı ayarlayın ve **Yüzün ölçeğini izle** ile **Başın eğimini izle**'yi işaretleyin. Durum satırı **Yüz bulundu** veya **Bu karede yüz yok** gösterir: yüz yoksa öğe son konumda 0,5 sn kalır, sonra kaybolur ve yüz geri geldiğinde yeniden görünür. Karedeki yalnızca ana yüz izlenir. **Analizi yenile** yeniden ölçer, **Bırak** kapatır ve **Analizi temizle** videonun ölçümünü de siler. Bu, yüz noktaları modelini kullanır (**Video › Retuş** ile aynı); model yoksa **Yüz noktaları modelini yükle** düğmesi sekmenin kendisinde görünür. Buluta hiçbir şey gönderilmez.
- **Sabitleme**: **Analiz et ve sabitle** kameranın hareketini ölçer ve titremeleri telafi eder. Görüntünün **Yumuşaklık** ve **Büyütme** değerlerini ayarlayın. Geri almak için **Sabitlemeyi kaldır** kullanın.


![Monitörde akıllı fırça: nesnenin konturu anında görünür; Noktayı geri al, Kabul et ve İptal çubuğu videonun dışındadır.](imagens/en/mascaras-pincel.jpg)

![Kompozisyon sekmesi: Nesneyi kullan (Renk yalnızca nesnede, Arka planı bulanıklaştır, Siyah-beyaz arka plan, Nesneyi ayır) ve Videoda nesneyi izle; yön, mod ve tahmini süreyle.](imagens/en/mascaras-acompanhar.jpg)

![Kompozisyon sekmesi, Maskeler bölümü: **+ Akıllı fırça**, **+ Dikdörtgen**, **+ Elips** ve **+ Serbest**, listedeki maske ve düzenleme, şekil anahtarı oluşturma ve kaldırma düğmeleri.](imagens/en/mascaras-formas.jpg)

![Kompozisyon sekmesi: birleştirme, takip, ters çevirme, renk maskesi (yalnızca efektler), yumuşak kontur, kenarı yumuşatma, daraltma/genişletme ve opaklık.](imagens/en/mascaras-ajustes.jpg)

![Kompozisyon sekmesi: Hareket izleme, Hareketi takip et ve Sabitleme.](imagens/en/rastreamento.jpg)

### Grafik öğeler ve şekiller

![Kitaplıktaki Grafik Öğeler bölümü, şekiller ve çıkartmalarla.](imagens/en/graficos.jpg)

Kitaplıktaki **Grafik Öğeler** bölümünde bir şekle çift tıklayarak onu imleç konumuna ekleyin. Kullanılabilir şekiller: Dikdörtgen, Yuvarlatılmış dikdörtgen, Daire, Çizgi, Ok, Yıldız, Altıgen, Konuşma balonu ve Kalp. Dolguyu ve kontur rengini **Kompozisyon** sekmesinde ayarlayabilirsiniz.

Ayrıca **SVG içe aktar…** düğmesiyle bir vektör grafik içe aktarabilirsiniz.

**Çıkartmalar** bölümünde programın kendi 14 çizimi bulunur (yıldız, kalp, alev, şimşek, küçük taç, kalpli gözlük, dudaklar, konuşma ve düşünce balonları, ok, ünlem, parıltı, bulut ve gözyaşı). Bir çıkartmaya tıklayarak onu imlece 4 saniyeliğine ekleyin (kitaplığa da, Çıkartmalar kategorisine girer) ve **Yüze veya izlemeye sabitle…** ile **Kompozisyon** sekmesini o seçili olarak açıp onu yüzün bir noktasına ya da bir izlemeye sabitleyin.

**Çıkartmalar** bölümünde kurulu paketlerin çıkartmaları görünür. Program, **Temel** paketiyle birlikte gelir; 96 çıkartma içerir: yaygın kullanım (oklar, vurgu dairesi, doğru ve yanlış, konuşma balonları, kalp, yıldız, emojiler, Abone ol ve Beğen düğmeleri, Yeni ve Fırsat gibi mühürler ve diğerleri), geometrik şekiller (daire, kare, dikdörtgen, üçgen, eşkenar dörtgen, beşgen ve altıgen), üstü kare, yuvarlak, altıgen, eşkenar dörtgen, yıldız, kalp veya üçgen biçimli harita iğneleri ve şehrin ilgi noktası iğneleri (havalimanı, otobüs, tren ve metro durakları, hastane, polis, itfaiye, okul, müze, park, restoran, otel ve diğerleri). Kaldırılamaz, ancak dışa aktarılabilir. Birine tıklayarak onu imlece 3 saniyeliğine, %40 boyutunda (Video sekmesinde ayarlayın), boş bir görüntü parçasına (ya da Çıkartmalar adlı yeni bir parçaya) ekleyin. Görüntü ayrıca kitaplığa, Çıkartmalar kategorisine de girer.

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

- **Araçlar › Altyazıları içe aktar (SRT/VTT)…**: hazır bir altyazı dosyasını (SRT, VTT veya ASS/SSA) getirir. İçe aktarılan altyazılar ve YZ'nin ürettikleri, yönetebileceğiniz, biçimlendirebileceğiniz, hizalayabileceğiniz ve ayrı olarak dışa aktarabileceğiniz kendi altyazı parçasına girer.
- **Araçlar › Altyazıları dışa aktar (SRT/VTT)…**: projenin altyazılarını SRT, VTT veya ASS dosyası olarak kaydeder; videoyu dışa aktarırken yandaki altyazı dosyası SubStation Alpha (.ass) da olabilir.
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
- **Ses yüksekliğini normalleştir**: ses düzeyini bir loudness hedefine (EBU R128 standardı), güvenli bir tepeyi aşmadan ayarlar. Uygulamadan önce **Loudness hedefi**'ni seçin.
- **Sessizlikleri kaldır**: klipteki sessiz bölümleri keser. **Eşik** değerini ayarlayın; bu değerin altındaki ses sessizlik sayılır. Ayrıca sessizliğin **En kısa süre** değerini belirleyin.
- **Vuruşlar**: bir müzik seçiliyken **Vuruşları işaretle**, her vuruşa bir işaret ekler. **Videoları vuruşlarda kes** ise bu müzikle birlikte çalan video ve görüntü kliplerini her vuruşta böler (ritme uygun montajlar için). **Hassasiyet** değerini ayarlayın: daha yüksek değer daha fazla vuruş bulur.
- **Konuşma sırasında kıs**: müzik seçiliyken **Konuşma sırasında kıs**'a tıklayın; program, diğer parçalarda (seslendirme, röportaj) konuşma olan bölümlerde müziğin ses düzeyini düşürür. **Azaltma**'yı (varsayılan −12 dB) ve **Geçiş**'i (inişin ve çıkışın süresi) seçin. Sonuç, ayarlayabileceğiniz ses düzeyi anahtar kareleridir; **Azaltmayı kaldır** bu animasyonu siler. Konuşma algılama modeli kuruluysa algılama daha isabetlidir; yoksa program sesin düzeyini kullanır.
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

![Özelliklerin Yerel YZ sekmesi: Arka plan ve kişiler, Sahneler ve Renk.](imagens/en/ia.jpg)

Bu bölümde anlatılan yapay zekâ özellikleri yalnızca bilgisayarınızda çalışır. Hiçbir video, ses, görüntü veya metin internete gönderilmez. Bulut YZ ayrı, isteğe bağlı ve varsayılan olarak kapalı bir özelliktir: sonraki konu olan **YZ Merkezi (Bulut YZ)** bölümüne bakın.

Özellikler, zaman çizelgesinde bir klip seçtiğinizde Özelliklerin **Yerel YZ** sekmesinde bulunur. Yerel modeller **Araçlar › Yerel Yapay Zeka Modelleri** menüsünden yönetilir. **Uzak YZ** sekmesi (Özellikler paneli, sağda) uzak YZ'ye aittir: etkin sağlayıcıların (anahtarı olanların) bir modelini seçin, zaman çizelgesinde seçili klibi (dosyanın tamamı) ve Kitaplık sekmesindeki medyaları girdi olarak kullanın ve gönderin. Gönderim sizin onayınızı ister ve ayrıca Uzak ve Bulut Yapay Zeka Merkezi'nde de görünür (Görevler, Tüketim geçmişi, Kütüphane). Sonuç, düzenleyicinin monitörü içinde **Monitörde incele** ile gözden geçirilir ve **Zaman çizelgesine ekle** onu projeye taşır.

### Gerekli modeller

Her özellik bir YZ modeli kullanır. **Arka planı kaldır** modeli programla birlikte gelir. Diğerlerinin **Yapay zeka modellerini indir** aracıyla, bir kez kurulması gerekir. Bir özelliğin modeli kurulu değilse düğme devre dışı olur ve "Kullanılamıyor — modeli Araçlar › YZ modelleri bölümünden yükleyin." iletisi görünür.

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
| Videoyu büyüt 4× (hızlı) | Real-ESRGAN genel | Evet, yaklaşık 2 MB | CPU veya GPU |
| Videoyu büyüt 4× (tam) | Real-ESRGAN RRDBNet | Evet, yaklaşık 64 MB | CPU veya GPU (ayrı ekran kartı) |
| Videoyu büyüt 4× (anime) | APISR | Evet, yaklaşık 6 MB | CPU veya GPU |
| Retuş (güzellik ve makyaj) ve yüzleri bulanıklaştır | Face Mesh V2 | Evet, yaklaşık 5 MB | Yalnızca CPU |
| Akıllı fırça ve nesneyi izle | SAM 2.1 Tiny | Evet, yaklaşık 181 MB | CPU veya GPU |
| Nesneyi kaldır | MI-GAN (LaMa) | Evet, yaklaşık 27 MB (LaMa: 198 MB) | CPU veya GPU |
| Sanal asistan (doğal dilde yanıtlar) | Phi-4-mini-instruct | Evet, yaklaşık 3,2 GB | CPU veya GPU |

Sahne algılama, TransNetV2 modeli olmadan da çalışır; videonun görüntülerini karşılaştırarak. Bu durumda isabet daha düşüktür.

Konuşma tanıma (altyazılar), konuşma olan bölümleri bulmak için Silero VAD kullanır. Whisper yüklendiğinde Silero VAD da otomatik olarak birlikte yüklenir.

> Tablodaki modeller disk alanı kaplar ve kullanıldıklarında bellek de tüketir. Örneğin Whisper için yaklaşık 1,5 GB boş bellek gerekir.

### Arka planı kaldır

![Yapay zekâ sekmesi, en üstte Arka planı kaldır.](imagens/en/remover-fundo.jpg)

Kişiyi arka plandan ayırır ve arka planı şeffaf bırakır ya da başka bir şeyle değiştirir. **Yerel YZ** sekmesinde, **Arka planı YZ ile kaldır** ile kullanın. Düğmenin üstündeki görüntü sonucu gösterir: kesilmiş kişi, şeffaflığı belirten dama deseninin üzerinde.

- **Yeni arka plan**: **Saydam**, **Düz renk**, **Bulanıklaştırma** veya **Kitaplıktan görüntü veya video** seçin. Son seçenekte dosyayı **Arka plan medyası** altından seçin.
- **Koru**: kişiyi (ön plan) ya da arka planı koruyun; kişiyi kaldırmak için.
- **Ayarlar**: maske eşiği, kenarın daraltılması veya genişletilmesi, kenar yumuşatma ve kareler arası yumuşatma, **Efektler** sekmesinde, **Uygulanan efektler** altında bulunur. Kareler arası yumuşatma, kenarın bir kareden diğerine titremesini azaltır.

Model çoğunlukla portreler için eğitilmiştir. İnsana benzeyen nesnelerin bulunduğu sahnelerde arka planın bazı kısımlarını koruyabilir.

Önce tüm klibi işlemek için **Maskeleri arka planda hesapla**'yı kullanın. Böylece oynatma ve dışa aktarma daha hızlı olur. Sonuç önbellekte saklanır.

Kişinin izini oluşturmak için **Kişiyi YZ ile izle**'yi kullanın. Ardından **Kompozisyon** sekmesinde metinleri veya grafik öğeleri ona bağlayabilirsiniz.

### Altyazı üret

![Yerel YZ sekmesi, Otomatik altyazılar bölümü: konuşma dili ve Altyazı üret düğmesi.](imagens/en/ia-local-legendas.jpg)

Kliptaki konuşmadan otomatik olarak altyazı oluşturur.

1. Klibi seçin ve **Yerel YZ** sekmesine gidin.
2. **Konuşma dili** altında Portekizce, İngilizce, İspanyolca, Fransızca, Almanca veya otomatik dili seçin. Liste, arayüzde seçili dille açılır.
3. **YZ ile altyazı üret**'e tıklayın.
4. Altyazılar altyazı izinde görünür. Bunları **Altyazı düzenleyici** içinde gözden geçirin.

Tanıma işlemci üzerinde çalışır ve 10 dakikalık bir video için yaklaşık 4 dakika sürer. İlerlemeyi sekmedeki ilerleme çubuğundan takip edin.

### Sesi yalıt ve gürültüyü azalt

![Yerel YZ sekmesi, Ses bölümü: özgün sesi sessize alma, sesi yalıtma ve gürültü azaltma, yoğunlukla.](imagens/en/ia-local-isolar-voz.jpg)

- **Sesi YZ ile yalıt**: sesi ortamdan ayırır. Program iki yeni parça oluşturur: biri ses, diğeri ortam için.
- **Gürültüyü YZ ile azalt**: seçilen **Gürültü azaltma yoğunluğu** ile arka plan gürültüsünü azaltır. Cızırtılı veya uğultulu kayıtlar için yararlıdır.
- **Sesi iyileştir**: ses klibinin yığınına, önceden kalibre edilmiş gürültü azaltma, ekolayzır (bas kesme ve belirginlik) ve kompresör ekler. **Netlik** ve **Zenginlik** (0 ila 100) kontrolleri efektleri anında, oynatma sırasında ayarlar. Hiçbir ses dosyası yeniden yazılmaz ve efektler **Efektler** sekmesinde düzenlenebilir kalır; **İyileştirmeyi kaldır** hepsini bir seferde kaldırır.
- **Hazır senaryolar**: **Açık havada vlog** (rüzgâr ve trafik için daha fazla gürültü azaltma ve bas kesme), **Grup röportajı** (daha dengeli sesler, yankısız), **Kapalı alanda seslendirme** (dolgun ve sıcak ses, kısa yankıyla) ve **Arka plan müzikli ses**. Her senaryo yalnızca **Netlik**, **Zenginlik** ve **Güzelleştirme** değerlerini seçer; sonra istediğiniz gibi ayarlarsınız. **Arka plan müzikli ses**'te program ayrıca ses klibinde konuşmayı arar (konuşma algılama modeli) ve başka bir ses parçasında birlikte çalan müziği, **Konuşma sırasında kıs**'ta olduğu gibi, konuşma olan bölümlerde kısar. Müzik yoksa ya da model yoksa yalnızca ses ayarlanır ve program uyarır.
- **Senaryolarda kalibrasyon ve YZ**: **Klibin sesine göre kalibre et** açıkken program özgün sesi ölçer (arka plan gürültüsü, rüzgâr ve trafik gibi bas uğultu, sesin tonu, ses düzeyi değişimi ve odanın yankısı) ve **Netlik**, **Zenginlik** ve **Güzelleştirme** değerlerini sabit değerler yerine bu ölçümlere göre ayarlar; net konuşma yoksa senaryonun değerlerini kullanır. **Önce YZ ile gürültüyü azalt** ile ses, yeni bir parçada, bir kez YZ gürültü azaltmadan (GTCRN) geçer (Özgün sesi sessize al kutusu işaretliyse özgün sessize alınır) ve gerçek zamanlı efektler, sıradan gürültü azaltma olmadan yeni sese uygulanır. **Arka plan müzikli ses**'te, müzik aynı kanalda karışıksa, program aynı modelle sesi ve ortamı ayırır, sesi işler ve ortamı konuşma olan bölümlerde kısar. Bu, ses iyileştirme modelini gerektirir; **Geri al** (Ctrl+Z) her adımı geri döndürür.
- **Sesi güzelleştir**: sese sıcaklık, parlaklık ve kısa bir yankı verir; bu da gerçek zamanlıdır ve **Güzelleştirme** (0 ila 100) kontrolü ile **Güzelleştirmeyi kaldır** düğmesiyle yönetilir. YZ gürültü azaltma (GTCRN), bölümü işleyen ve bir kez uygulanan bir adım olmaya devam eder; iyileştirme ve güzelleştirme gerçek zamanlı efektlerdir.

Bu işlemler klibin sesiyle, zaman çizelgesinde çaldığı haliyle yapılır. **Orijinal sesi sessize al** işaretlenirse yeni sesle birlikte eski sesi duymazsınız.


![Yerel YZ sekmesi: Ses, Sesi iyileştir (hazır senaryolar, netlik ve zenginlik) ve Sesi güzelleştir.](imagens/en/ia-local-voz.jpg)

### Konuşma olmayan bölümleri kaldır

Konuşma olmayan bölümleri bulur ve klipten kaldırır. Kesilecek en kısa duraklama süresini belirlemek için **Asgari duraklama**'yı kullanın, ardından **Konuşma olmayan bölümleri YZ ile kaldır**'a tıklayın. Bu özellik Silero VAD modelinin kurulu olmasını gerektirir; yoksa düğme kullanılamaz. YZ olmadan sessizlikleri kesmek için **Ses** sekmesini (**Sessizlikleri kaldır**) kullanın.

### Sahneleri algıla

Videodaki sahne değişimlerini arar ve her biri için bir işaret oluşturur.

1. Klibi seçin ve **Yerel YZ** sekmesine gidin.
2. Sahneler için **Hassasiyet** değerini ayarlayın. Değer ne kadar yüksekse o kadar çok sahne bulunur.
3. Klibin her sahnede kesilmesini istiyorsanız **Klibi her sahnede böl** kutusunu işaretleyin.
4. **Sahneleri algıla** düğmesine tıklayın.

### Görüntüyü iyileştir

Bir fotoğrafı ayrıntıları yeniden oluşturarak 2× büyütür. Görüntüyü seçin, **Yerel YZ** sekmesine gidin ve **Görüntüyü YZ ile iyileştir**'e tıklayın. Model henüz kurulu değilse **İyileştirme modelini yükle** düğmesi sekmenin kendisinde görünür. Klip yeni görüntüyü kullanmaya başlar. Özgün görüntüye dönmek için **Geri al**'ı kullanın. Swin2SR modeli yoksa özellik, zaten kurulu video büyütme modellerinden birini (Real-ESRGAN veya APISR) kullanır: 2 megapikseli aşmayan fotoğraflar 4× büyük, daha büyükler 2× büyük çıkar.

Video klibinin bölümünü ayrıntıları yeniden oluşturarak 4× büyütür ve klibin kullanmaya başladığı, özgün sesli yeni bir video üretir; özgün videoya dönmek için **Geri al**'ı kullanın. Klibi seçin, **Yerel YZ** sekmesinde **Videoyu büyüt (4×)** bölümüne gidin, modeli seçin ve **Videoyu büyüt**'e tıklayın. Uygulama bilgisayarınızı (ekran kartı, bellek) değerlendirir ve tahmini bir süreyle birlikte en uygun modeli önerir: **Real-ESRGAN hızlı** sıradan videolar ve ayrı ekran kartı olmayan bilgisayarlar içindir; **Real-ESRGAN tam** gerçek videolarda en iyi aslına uygunluğu verir ancak ayrı bir ekran kartı ister; **APISR** anime ve çizimler içindir. **4K ile sınırla** seçeneği, 4× bunu aşacaksa sonucu 3840 × 2160'a düşürür. İş bu bilgisayarda, kare kare çalışır ve iptal edilebilir.


![Yerel YZ sekmesi: Videoyu büyüt (4×), bilgisayar için model önerisi, tahmini süre ve modeli yükleme düğmesiyle.](imagens/en/ia-local-ampliar.jpg)

### YZ işlemeyi iptal et

Bir YZ özelliği çalışırken bir ilerleme çubuğu görünür. Durdurmak için **YZ işlemeyi iptal et**'e tıklayın.

### Sanal asistan

Programla ve video düzenlemeyle ilgili sorulara, bu kılavuza dayanarak, programın dilinde ve internet olmadan yanıt verir. **Yardım › Sanal asistan** (Shift+F1) ile açın: panel düzenleyicinin sağında görünür. Soruyu yazın ve Enter'a basın (Shift+Enter satırı böler); sohbet yokken panel birkaç soru önerir. Asistan YZ Merkezi'nin içinde de **Sanal asistan** düğmesiyle açılır.

![Sanal asistan bir soruyu yanıtlıyor; kılavuzdaki bölüm belirtilmiş.](imagens/en/assistente.jpg)

- Kılavuzun yanı sıra asistan **düzenleyicinin YZ'lerini** de bilir: **YZ Merkezi**'nin sağlayıcılarını, modellerini, her birinin ne yaptığını, fiyatlarını ve parametrelerini, ve **yerel YZ'leri** (her modelin neyi mümkün kıldığı, boyutu, lisansı ve kullanımı). Örneğin sorun: "hangi model metinden video üretir ve her sağlayıcıda ne kadar tutar?", "hangi yerel YZ sesin gürültüsünü azaltır?" veya "yerel YZ mi, bulut YZ mi: hangisini seçmeli?". Değerler kullanımdaki katalogdan, doğrulama tarihiyle birlikte gelir; asistan, kataloğun getirmediği bir fiyatı uydurmaz.
- **Phi-4-mini** dil modeli yüklüyse asistan, yalnızca bulduğu kılavuz parçalarını kullanarak kısa bir yanıt yazar ve **Kılavuzdaki kaynak** bilgisini gösterir: bölümü kılavuzda açmak için buna tıklayın. Durdur düğmesi yanıtı keser.
- Model yüklü değilse asistan, konuyla ilgili kılavuz bölümlerini, her birinden bir parça ve **Kılavuzda aç** düğmesiyle gösterir. Panelin üstündeki uyarı, modeli düzenleyiciden ayrılmadan yükler (yaklaşık 3,2 GB; yalnızca bir kez resmi kaynaklardan indirilir). **Şimdi değil** uyarıyı gizler.
- Model, **YZ aygıtı** **GPU (DirectML)** olduğunda (**Ayarlar › Performans** altında) ekran kartını, aksi halde işlemciyi kullanır. İlk soru, model yüklendiği için birkaç saniye daha uzun sürer; paneli kapattığınızda model bellekten çıkar.
- **Yeni sohbet** konuşmayı siler. Yanıtlar hata içerebilir: belirtilen bölümde kontrol edin.

## YZ Merkezi (Bulut YZ)

**Uzak ve Bulut Yapay Zeka Merkezi**, bilgisayarınızda çalışan YZ ile bulut YZ'yi tek bir yerde toplar. **Araçlar › Uzak ve Bulut Yapay Zeka Merkezi** ile açın. Bulut YZ **isteğe bağlıdır ve kapalı gelir**: siz açmadığınız sürece bilgisayarınızdan hiçbir şey çıkmaz; düzenleyici ve yukarıda anlatılan tüm YZ özellikleri, internet olmadan bile normal çalışır. Merkez'in sekme şeridinin sağ köşesindeki **Sanal asistan** düğmesi, asistanı içeriğin üstünde, sağdaki bir panelde açar; kılavuza ve YZ kataloğuna dayanarak yanıt verir.

![Uzak ve Bulut Yapay Zeka Merkezi'ne genel bakış: sağlayıcı, ayın harcaması ve hızlı eylemler.](imagens/en/central-visao-geral.jpg)

Merkez, üstte sekmeler halinde dokuz bölümden oluşur: **Genel bakış**, **Kütüphane**, **Sağlayıcılar**, **Model kataloğu**, **Karşılaştırıcı**, **Maliyet simülatörü**, **Tüketim geçmişi**, **Görevler** ve **YZ ayarları**. **Düzenleyiciye dön** düğmesi düzenleme penceresine döndürür. Sonraki alt bölümler her bölümü açıklar; tam bir örneğin adım adım anlatımı için **Örnek: uzak YZ ile video ve görüntü** bölümüne bakın.

- **Bulut nedir.** OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, Magnific, HeyGen, Kie.ai ve ElevenLabs gibi sağlayıcılar görüntü, video ve ses üreten ya da metin yazan modeller sunar. Bunları kullanmak için **sağlayıcının kendisinin** API hesabı gerekir ve ücretlendirme ayrıdır: ChatGPT Plus veya Claude Pro gibi tüketici uygulaması abonelikleri API erişimi sağlamaz.
- **Genel bakış.** Bulutun açık mı kapalı mı olduğunu (**Bulutu aç veya kapat**), kaç sağlayıcının bağlı ve kaç erişimin hazır olduğunu, ayın harcamasını sınıra göre ve **Hızlı eylemler**'i gösterir: **Video oluştur**, **Görüntü oluştur**, **Senaryo oluştur** ve **Seslendirme (TTS)**. Üstteki bilgi kutusu **✕** ile kapanır ve bir daha görünmez. Hiçbir API anahtarı girilmediği sürece hızlı eylemler, **Karşılaştırıcı** ve **Maliyet simülatörü** devre dışı kalır ("Etkinleştirilmiş sağlayıcı yok" ipucu bunu açıklar).
- **Kapatma.** Her şeyi engellemek için genel anahtarı kapatın ya da bir sağlayıcıyı devre dışı bırakın. Yerel geçmişi silmek, sağlayıcının sakladıklarını silmez: sağlayıcının politikasına bakın.

### Sağlayıcılar, katalog, karşılaştırıcı ve simülatör

![Sağlayıcılar bölümü: API anahtarı, bakiye ve her sağlayıcının durumu.](imagens/en/central-provedores.jpg)

**Sağlayıcılar** bölümünde sağlayıcıyı seçin, API anahtarını **API anahtarını yapıştırın** alanına yapıştırın ve **Anahtarı sakla** düğmesine tıklayın: program anahtarı sağlayıcıda sınar ve bulutu ile o sağlayıcıyı açar (dilediğiniz zaman kapatabilirsiniz). Anahtar, sistemin kimlik bilgisi kasasında saklanır (Windows'ta Credential Manager, Linux'ta Secret Service); hiçbir zaman yapılandırma ya da proje dosyasında tutulmaz. Sistemde kasa yoksa bulut YZ kullanılamaz; programın geri kalanı değişmez. **Anahtarı kaldır** anahtarı kasadan siler. Her sağlayıcıda **Kullanıma hazır** metni görünür; sağlayıcı bildiriyorsa hesabın gerçek bakiyesi (sağlayıcıya göre dolar, kredi veya karakter olarak) ya da maliyet sınırlarınıza hâlâ sığan tutar gösterilir.

Üç sağlayıcı eklendi: **Alibaba** (Model Studio; Wan 3.0, Wan 2.7 ve Wan 2.6 modelleriyle), **BytePlus** (ModelArk; Seedance 2.5, 2.0 ve 1.0 ile) ve **Vidu** (Vidu Q3 Pro, Q3 Turbo ve Q3 Pro Fast). **Alibaba** kaynakları bölgeye göre ayırır; API anahtarı, etkinleştirilen model ve adres aynı bölgeden olmalıdır. Bu yüzden **Sağlayıcılar** bölümündeki Alibaba kartında bir bölge yöneticisi bulunur: **Bölge**'yi seçin (Singapur, Pekin, Virginia, Tokyo, Frankfurt veya Hong Kong), **Workspace ID** ve **API anahtarı**'nı girin ve **Sakla ve doğrula**'ya tıklayın. Program bölgenin doğru adresini kendisi oluşturur (adres yazmazsınız), bölgede kullanılabilen modelleri gösterir, bağlantıyı doğrular ve anahtarı yalnızca sistemin kasasında, bölge başına bir tane olacak şekilde saklar. Birden fazla bölge yapılandırılabilir; bir istek gönderirken hangisine gideceğini seçin. **Bölge**, **Workspace ID** ve **API anahtarı** yanındaki **?** düğmeleri her tanımlayıcıyı ve sağlayıcının konsolunda nerede bulunacağını açıklar. Vidu ve BytePlus fiyatları, resmî tablolardan dönüştürülmüş tahminlerdir ve gerçek bir anahtarla denetlenene kadar doğrulama bekliyor olarak görünür. Alibaba için ipucu: **Workspace ID**, konsolun Workspace Management bölümünde gösterdiği **API Host**'un ilk parçasıdır (`meu-workspace.ap-southeast-1.maas.aliyuncs.com` adresinde `meu-workspace`'tir); isterseniz API Host'un tamamını alana yapıştırın. Başka bir kimlik bilgisi olan **AccessKey ID**'yi (`LTAI` ile başlar) kullanmayın. **BytePlus** artık ayrıca **görüntü** (Seedream 5.5, 5.0 Pro, 5.0 Flash, 5.0 Lite, 4.5 ve 4.0) ve **ses** (Seed-Audio 1.5: metinden ses, ses veya görüntü referansı ve parça ayırma; ayırmada tüm parçalar projenin kitaplığına girer) üretir. **Vidu** artık Q4 Preview, Q3, Q2, Q1 ve 2.0 videosunu (referans görüntülerle olanlar dahil), **görüntüleri** (Q2 ve Q1) ve **sesi** (Audio 1.0, metinden ses ve zamanlı ses efektleri) sunar. Sağlayıcının iptal edemediği bir görevi **İptal** ettiğinizde, uygulama izlemeye devam eder ve tamamlanınca sonucu indirir (görev için ücret alınabilir); **İptal**'e ikinci kez tıklamak beklemeyi bırakır. **Vidu nasıl kullanılır:** Vidu API'si ayrı bir üründür ve platformun sitesinde (platform.vidu.com) paketler halinde satın alınan **kredilerle** ücretlendirilir; sıradan Vidu sitesinin veya uygulamasının aboneliği API kredisi vermez. Hesabı oluşturun, konsoldan **API anahtarını** üretin, kredi satın alın ve anahtarı **Sağlayıcılar** bölümündeki Vidu kartına yapıştırın. Her üretim hesabın kredisinden harcar ve uygulama göndermeden önce tahmini gösterir. Uygulamadaki fiyatlar doğrulama bekleyen tahminlerdir (resmî tabloda 1 kredi 0,005 ABD dolarına eşittir; paketler kredi başına daha ucuza gelebilir). Hesapta kredi yoksa üretim yapılmaz.

![Model kataloğu: filtreler, model listesi ve seçilen modelin formu.](imagens/en/central-catalogo.jpg)

**Model kataloğu** her modeli bir kez gösterir; modeli sunan sağlayıcıları, her birinin fiyatlarını ve her erişimin yeteneklerini içerir. **Filtreler**'i (**Sağlayıcı**, **İçerik türü** ve **Modelin ne yaptığı**), **Model, kaynak veya açıklama ara…** aramasını, **Göster** filtresini (tümü, etkin olanlar veya etkin olmayanlar) ve **Sırala** seçeneğini kullanın; **Filtreleri temizle** başa döndürür. Her model **Etkin** mi **Etkin değil** mi olduğunu gösterir. Henüz gerçek bir anahtarla doğrulanmamış bir erişim, doğrulama bekliyor olarak görünür; sağlayıcıda anahtar olur olmaz kullanılabilir, ancak gönderim başarısız olabilir ve program bunu siz onay vermeden önce bildirir. Bir model seçtiğinizde yandaki form onun alanlarını gösterir (istem, en boy oranı, süre, referans dosyaları…); **?** düğmesi her alanı ve programın gönderimden önce denetlediği sınırları açıklar. Bir modeli katalogdan silmeden kullanım listelerinden (düzenleyicideki **Uzak yapay zekâ** ve **Bu görüntüyü canlandır**) çıkarmak için modeli açın ve **Bu modeli listelerden gizle** düğmesine tıklayın. Modeli yeniden görmek için **Göster** filtresinde **Gizli** seçeneğini seçin ve **Bu modeli listelerde göster** düğmesine tıklayın.

![Fiyat karşılaştırıcısı: aynı modelin sağlayıcıları arasındaki en düşük fiyat.](imagens/en/central-comparador.jpg)

**Fiyat karşılaştırıcısı**, aynı modeli sunan sağlayıcıları yan yana koyar ve **En düşük fiyat**'ı vurgular. **Maliyet simülatörü** göndermeden önce bir işlemi tahmin eder: modeli, **Miktar**'ı (video saniyesi, görüntü, karakter…) ve **× çalıştırma** sayısını seçin; tahmini maliyeti ve ayın harcamasını görün. Bu ekranlarda hiçbir şey gönderilmez. Değerler tahmindir; ücretlendirmeyi sağlayıcı yapar ve değişebilir.

![Maliyet simülatörü: bir video üretiminin tahmini.](imagens/en/central-simulador.jpg)

### İstek gönderme ve onay

**Model kataloğu**'ndan modeli seçin, formu doldurun ve gönder'e tıklayın. **Her gönderimde onay:** herhangi bir şey göndermeden önce program, sağlayıcıyı ve hedef adresi, modeli, gönderilecek dosyaları ve metni, amacı, tahmini maliyeti ve verilerin saklanmasıyla ilgili bilinenleri gösteren bir pencere açar. Yalnızca **Gönder** yetkilendirir ve yetki yalnızca o gönderim için geçerlidir: dosya, model veya amaç değişirse program yeniden sorar. Hiçbir zaman otomatik gönderim ya da yerel YZ'nin sessizce buluta değiştirilmesi olmaz.

![Onay penceresi: sağlayıcı, model, gönderilen metin ve tahmini maliyet.](imagens/en/central-consentimento.jpg)

- **Girdi dosyaları.** Bazı modeller referans olarak görüntü, video veya ses dosyalarını kabul eder. Modelin formunda **Dosya seç…** sistemin dosya seçicisini açar, **Kitaplıktan** ise açık projenin medyalarını listeler. Program uzantıyı, türü ve içeriği denetler (adı değiştirilmiş bir dosya reddedilir) ve onay penceresinde her dosyanın yalnızca adını, türünü ve boyutunu gösterir; klasörü asla göstermez. Bazı sağlayıcılar gönderilen dosyayı silinene kadar hesabınızda tutar: program görev bittiğinde dosyayı siler ve o sırada bağlantı yoksa daha sonra yeniden dener. Dosya orada kaldığı sürece sağlayıcıdaki hesabınızın alanını kullanır.
- **Bütçe.** **YZ ayarları** bölümünde işlem, gün ve ay başına maliyet sınırları belirleyin. Program, sınırı aşacak gönderimi engeller ve varsayılan olarak fiyatı bilinmeyeni de engeller (**Fiyat bilinmediğinde gönderimi engelle**). **Tüketim geçmişi**, tahmin edileni ve sağlayıcının bildirdiğini gösterir.

![YZ ayarları: genel bulut anahtarı ve maliyet sınırlarıyla.](imagens/en/central-configuracoes.jpg)

### Görevler, Kütüphane ve Tüketim geçmişi

Video ve görüntü üretimi genellikle dakikalar sürer. **Görevler** bölümünde her isteğin durumunu (çalışıyor, tamamlandı, başarısız) izler ve sağlayıcı izin veriyorsa iptal edersiniz. Sağlayıcı iptal sunmuyorsa program yalnızca takibin durdurulduğunu, sağlayıcının işi yine tamamlayıp ücretlendirebileceğini bildirir. Gönderim sırasında bağlantı koparsa görev belirsiz olarak kalır ve **kendiliğinden yeniden gönderilmez**; böylece iki kez ödemezsiniz: yeniden denemeden önce durumu kontrol edin. Sağlayıcılar sonuçları kısa süre saklar; görev bitince dosyayı hemen alın. Sekme son 48 saatin görevlerini gösterir; daha önce bitenler görev geçmişinden çıkar (kaydedilen tüketim ve Kütüphane dosyaları kalır). **Yenile** sağlayıcılara danışır, **Tamamlananları temizle** ve **Başarısızları temizle** bitmiş ya da başarısız görevleri geçmişten kaldırır (onayla), **Seçimi sil** (Delete) seçilen görevleri siler.

![Bulut görevleri: tamamlanmış bir video ve bir görüntü, çalışan bir görev ve başarısız bir görev.](imagens/en/central-tarefas.jpg)

- **Sonuç.** Tamamlanan her görev, maliyetin altında, üretilen dosyanın türünü ve adını gösterir. **Görev satırına ekle** dosyayı indirir, türünü ve boyutunu denetler ve listenin yanındaki **Test görüntüleyicisi**'ne yerleştirir: yalnızca sayfaya ait, açık projeye dokunmayan ve sayfadan çıkınca kaybolan geçici bir projenin monitörü ve görev satırı (düzenleyicideki aynı zaman çizelgesi). YZ'nin ürettiğini karar vermeden önce görmek ve dinlemek için kullanın. **Zaman çizelgesine ekle**, dosyayı projenin kitaplığına, **YZ (bulut)** kategorisine aktarır (proje nereden geldiğini saklar, ancak isteğin metnini saklamaz) ve onu imlece, boş ve kilitsiz bir parçaya (ya da yeni bir parçaya) yerleştirir; **Geri al** geri döndürür. **İptal** ve **Sil** yan yana, aynı boyutta durur.
- **Kütüphane.** Bir görev tamamlandığında uygulama sonucu kendiliğinden, yalnızca bir kez, yapılandırılmış proje klasörünün içindeki **Library** klasörüne indirir (klasörün adı her dilde hep budur); her sağlayıcı için bir alt klasör kullanılır ve yoksa uygulama oluşturur. Dosyanın adı "tarih saat model tür sağlayıcıdan gelen ad" biçimindedir; tarihte eğik çizgi ya da iki nokta yoktur. Kütüphane tüm projelerde ortaktır. **Kütüphane** bölümü (Genel bakış'ın hemen ardından) sonuçları solda küçük resimle, tarih, sağlayıcı ve **Tür** filtreleriyle listeler (her seçenek kaç sonuç olduğunu gösterir); her satırda **Sil** (dosyayı bilgisayardan siler), **Kütüphane satırına ekle** (Kütüphane görüntüleyicisinde gösterir; bunun Görevler bölümünden ayrı, kendi satırı vardır ve projeye dokunmaz) ve **Zaman çizelgesine ekle** (açık projeye aktarır ve dizinin sonuna koyar) bulunur.

![YZ sonuçlarının kütüphanesi: küçük resimler, filtreler ve her sonucun düğmeleri.](imagens/en/central-biblioteca.jpg)

**Tüketim geçmişi** her işlemi tarih ve saat, model, sağlayıcı, tür ve dosya ile, ayrıca kaynağıyla birlikte tutarı (tahmini ya da sağlayıcının bildirdiği) listeler. Dönemi **Başlangıç** ve **Bitiş** ile (geçerli ay seçili gelir) ve sağlayıcıyı seçin; **Dönem toplamı** ve her sağlayıcının tüketimi listenin üstünde görünür.

![Tüketim geçmişi: filtreler, dönem toplamı ve işlem listesi.](imagens/en/central-historico.jpg)

### Düzenleyicide uzak YZ

Özellikler panelinin (sağda) **Uzak YZ** sekmesi, düzenlemeden çıkmadan uzak YZ'lere istek gönderir. Etkin sağlayıcıların modellerinden birini seçin, girdi olarak zaman çizelgesinde seçili klibi (dosyanın tamamı) ya da Kitaplık sekmesindeki medyaları kullanın, isteği yazın ve gönderin. Gönderim sizin onayınızı ister ve ayrıca Merkez'de de (Görevler, Tüketim geçmişi ve Kütüphane) görünür. Görev tamamlandığında sonuç indirilir, kendiliğinden projenin kitaplığına girer ve zaman çizelgesine yerleştirilir; düzenleyici bunu bildirir; **Monitörde incele** sonucu monitörde gösterir ve **Zaman çizelgesine ekle** onu projeye taşır. **Geri al** eklemeyi geri alır.

**Bu görüntüyü canlandır.** **Uzak YZ** sekmesinin en üstünde, **Bu görüntüyü canlandır** kartı zaman çizelgesindeki bir **görüntü** klibini kısa bir videoya dönüştürür. Klibi seçin, **Yapay zekâ modeli**'ni seçin (yalnızca görüntü canlandıran ve sağlayıcısının anahtarı olan modeller görünür; Alibaba gibi bölgeye göre çalışan sağlayıcılarda ayrıca **Bölge**'yi seçin), isterseniz görüntünün nasıl hareket etmesi gerektiğini yazın ve **Süre** ile **Çözünürlük**'ü modelin sınırları içinde ayarlayın. Ekran tahmini maliyeti gösterir (katalog fiyatı getirmiyorsa **Fiyat doğrulanmadı**) ve görüntünün nereye gönderileceğini bildirir.

- Gönderim yalnızca, sağlayıcıyı, modeli, hedefi, tahmini maliyeti, süreyi ve çözünürlüğü gösteren ve görüntünün buluta gönderileceğini bildiren iletişim kutusunda onayladıktan sonra yapılır. Onay olmadan bilgisayardan hiçbir şey çıkmaz. Bulut kapalıyken ya da anahtar yokken düğme devre dışı kalır ve ekran nedenini söyleyip **Sağlayıcılar**'a götürür.
- Uygulamayı kapatsanız bile görev sürer: yeniden açtığınızda **Animasyonlar** bölümünde yeniden görünür; orada **Şimdi denetle**, **Videoyu içe aktar** veya **At** yapılabilir. Projede anahtar ya da imzalı adres saklanmaz.
- Üretilen video, kitaplığa **yeni bir medya** olarak (kaynağı kayıtlı olarak) ve seçenek işaretliyse zaman çizelgesinde özgün klibin hemen ardından girer. Özgün görüntü değiştirilmez. **İptal et veya beklemeyi bırak**, sağlayıcı izin verdiğinde sağlayıcıda iptal eder; izin vermediğinde yalnızca izlemeyi bırakır ve sağlayıcı yine de tamamlayıp ücret alabilir.
- Buradan yalnızca görüntüler canlandırılabilir. Bir videonun karesini canlandırmak için kareyi görüntü olarak dışa aktarın ve içe aktarın.

![Özelliklerin Uzak YZ sekmesi: seçilmiş bir video modeli ve istek.](imagens/en/ia-remota-editor.jpg)

### Örnek: uzak YZ ile video ve görüntü

Bu örnek, farklı sağlayıcılardan iki model kullanır. Başlamadan önce bulutu açın ve her sağlayıcının API anahtarını **Sağlayıcılar, katalog, karşılaştırıcı ve simülatör** başlığında anlatıldığı gibi saklayın.

1. **Sahilde yürüyen iki kişinin 4 saniyelik videosu (Seedance 2.0 Mini).** **Model kataloğu**'nda **Seedance 2.0 Mini**'yi ve anahtarı olan bir sağlayıcıyı seçin (örneğin **Karşılaştırıcı**'daki en düşük fiyatlı olanı). İsteği yazın (örneğin "gün batarken sahilde birlikte yürüyen iki kişi, yumuşak dalgalar, geniş plan"), çözünürlük olarak 720p'yi, süre olarak 4 saniyeyi seçin ve isterseniz üretilen sesi kapatın. Maliyet tahminini denetleyin (720p'de 4 saniye için yaklaşık 0,33 ABD doları) ve göndermek için tıklayın.
2. **Ormanda bir ergenin görüntüsü (Nano Banana 2).** **Nano Banana 2**'yi seçin, isteği yazın (örneğin "yeşil bir ormanda bir ergenin gerçekçi portresi, ağaçların arasından yumuşak ışık") ve gönderin.
3. Onay penceresinde sağlayıcıyı, metni ve maliyeti denetleyin ve **Gönder**'e tıklayın. **Görevler**'de izleyin: video genellikle bir iki dakika, görüntü ise saniyeler sürer.
4. Görevler bittiğinde sonuç **Kütüphane**'ye indirilir. Karar vermeden önce görmek ve dinlemek için **Görev satırına ekle**'yi, projeye taşımak için **Zaman çizelgesine ekle**'yi kullanın.

![Seedance 2.0 Mini ile üretilen örnek videodan bir kare: sahilde yürüyen iki kişi.](imagens/en/ia-exemplo-video.jpg)

![Nano Banana 2 ile üretilen örnek görüntü: ormanda bir ergen.](imagens/en/ia-exemplo-imagem.jpg)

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

Ad, dil, tema ve güncelleme tercihi Windows Kayıt Defteri'nde, `HKEY_CURRENT_USER\Software\Meu Editor de Vídeo` altında tutulur.

### Performans sekmesi

![Performans sekmesi, algılanan donanımla.](imagens/en/desempenho.jpg)

- **Algılanan donanım**: işlemciyi, belleği, ekran kartlarını, diskleri ve ekran kartının video çözme ve kodlamayı yapıp yapamadığını gösterir. Program ayrıca bilgisayarın sınırlamalarını ve kullanım önerisini belirtir.
- **Önizleme**: **Varsayılan önizleme kalitesi** şu seçeneklerden biri olabilir: **Otomatik**, **Tam**, **Çözünürlüğün 1/2'si** veya **Çözünürlüğün 1/4'ü**. Otomatik seçildiğinde program bilgisayara ve projeye göre karar verir; bilgisayar yetişemezse oynatma sırasında çözünürlüğü düşürür. **Önizleme kareleri için bellek**, hazır kareleri saklamak için ne kadar alan kullanılacağını belirler.
- **Proxy'ler**: **Varsa önizlemede proxy kullan** ve **1080p üzerindeki videolar için proxy'leri otomatik üret**.
- **İvmelenme**: **Video kod çözme ve kodlama için ekran kartını kullan** ve **Dışa aktarma sırasını arka planda işle**.
- **Yapay zekâ**: **YZ aygıtı** şu seçeneklerden biri olabilir: **GPU (DirectML), CPU'ya geri dönüşle** veya **Yalnızca CPU**. GPU seçeneğinde, ekran kartı ya da sürücü başarısız olursa model kendiliğinden işlemciye yüklenir. **Modelleri yönet…** düğmesi YZ modelleri penceresini açar.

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
| Ekran kaydı yakınlaştırması (aç/kapat) | Ctrl+Alt (bir dokunuş) |
| Mıknatısı aç/kapat | N |
| Zaman çizelgesini yakınlaştır | Ctrl++ (artı tuşu) |
| Zaman çizelgesini uzaklaştır | Ctrl+- (eksi tuşu) |
| Pencereye sığdır | Shift+Z |
| Çoklu kamera: kamera 1 ila 4 | Alt+1 ila Alt+4 |
| Ekran kaydını durdur | F10 |
| Kayıt penceresini kapat (kayıt sürmüyorken) | Esc |

## Gizlilik

Meu Editor de Vídeo, bilgisayarınızda çalışacak şekilde tasarlanmıştır:

- Videolarınız, fotoğraflarınız, sesleriniz, metinleriniz ve projeleriniz yalnızca bilgisayarınızda işlenir.
- Yapay zekâ özellikleri de bilgisayarınızda çalışır. Bulut YZ'yi açmadığınız sürece internete hiçbir içerik gönderilmez (aşağıya bakın).
- Program kullanım verisi toplamaz ve telemetri göndermez.
- Program kendi kendini güncellemez: yalnızca yeni sürüm olup olmadığını denetler, yüklemeyi siz kararlaştırırsınız.

Dört istisna vardır. **Yardım › Güncellemeleri denetle** bölümünde (ve seçenek açıksa 30 günde bir) program, yalnızca arayüz dilini ve işletim sistemini göndererek kendi sitesini sorgular. **Yapay zeka modellerini indir** aracında **Yükle**'ye tıkladığınızda program, YZ modellerinin dosyalarını yazarlarının resmî sitelerinden, yani huggingface.co ve github.com adreslerinden indirir. Yalnızca seçilen modeller indirilir ve projenizden hiçbir veri gönderilmez. Kurulduktan sonra modeller internet olmadan çalışır. Ayrıca zaten indirilmiş model paketlerini, internet kullanmadan, **Paketi yükle…** ile kurabilirsiniz. **Ayarlar** bölümünde **Yeni bir dil yükle**'yi açtığınızda program, dillerin listesini kendi sitesinden okur ve seçtiğiniz dilin paketini indirir; sizden ya da projenizden hiçbir veri gönderilmez.

Dördüncü istisna, **YZ Merkezi**'nin isteğe bağlı ve kapalı gelen **bulut YZ**'sidir. Siz onu açıp, bir sağlayıcının API anahtarını kaydedip ve onay penceresini onayladıktan sonra, program seçilen sağlayıcıya, bu pencerenin gösterdiği şeyin tam olarak ne olduğunu (dosyalar, kareler veya metin), doğrudan sağlayıcının adresine, güvenli bağlantıyla gönderir. Program aracı sunucu kullanmaz ve anahtarı sistemin kimlik bilgisi kasasının dışında saklamaz. Sağlayıcının verilerle yaptığı (saklama, kullanım) onun şartlarına ve gizlilik politikasına tabidir ve ücreti o tahsil eder. Bulut YZ'yi istediğiniz zaman kapatabilirsiniz.

Kullanılan üçüncü taraf lisanslarını ve bileşenlerini görmek için **Yardım › Meu Editor de Vídeo hakkında**'yı açın. Lisansların tam metni **Yardım › Üçüncü taraf lisansları** bölümündedir.

## Sorun giderme

### YZ özelliği "Kullanılamıyor" görünüyor

Özelliğin modeli henüz kurulmadı. **Araçlar › Yerel Yapay Zeka Modelleri** bölümüne gidin, **Modelleri indir…**'e tıklayın, modelleri seçin ve **Yükle**'ye tıklayın. Araç, varsa önce bağımlılıkları kurar. Arka planı kaldır özelliği için hiçbir kurulum gerekmez.

### Bulut YZ göndermiyor veya görev başarısız oldu

**Uzak ve Bulut Yapay Zeka Merkezi**'nde bulutun ve sağlayıcının açık olup olmadığını, API anahtarının saklanıp saklanmadığını (**Sağlayıcılar**, **Anahtarı sakla**) ve maliyet sınırına ulaşılıp ulaşılmadığını (**YZ ayarları**) denetleyin. **Görevler** bölümünde, başarısız görev sağlayıcının bildirdiği nedeni ve bekleyen ödeme veya reddedilen anahtar gibi en yaygın durumlar için bir ipucu gösterir. İnternet yoksa hiçbir ücret alınmaz ve düzenleyici çalışmaya devam eder. Bağlantı gönderimin ortasında koptuysa görev belirsiz olarak kalır ve kendiliğinden yeniden gönderilmez: yeniden denemeden önce durumunu denetleyin.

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

Programın sürümünü, lisansını, gizlilik bilgilerini ve kullanılan bileşenler ile YZ modellerinin listesini görmek için **Yardım › Meu Editor de Vídeo hakkında**'yı açın. Aynı pencerede **Web sitemizi ziyaret edin** Meu Editor de Vídeo'nun sitesini sizin dilinizde açar ve **GitHub** kaynak kodunu açar. Destekle iletişim kurmak için **Yardım › Teknik destek**'i kullanın.

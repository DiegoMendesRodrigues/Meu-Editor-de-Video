# Panduan pengguna — Meu Editor de Vídeo

Panduan ini menjelaskan cara memasang, menggunakan, dan mengonfigurasi Meu Editor de Vídeo. Panduan ini ditulis untuk orang yang belum pernah menyunting video. Nama menu dan tombol sama dengan yang tampil di layar.

Teks yang **dicetak tebal** adalah nama menu, tombol, dan opsi. Simbol › memisahkan tingkat menu: **Berkas › Ekspor…** berarti buka menu Berkas lalu pilih Ekspor.

## Yang baru di versi 1.6.0, 1.5.0, dan 1.4.1

**Versi 1.6.0 (16 Desember 2026): AI lokal untuk warna, suara, pembesaran, dan masker.** AI lokal berjalan di komputer Anda dan tidak mengirim apa pun ke internet; hanya Pusat AI yang opsional yang memakai penyedia eksternal.

- **Warna dengan AI:** **Koreksi warna otomatis**, palet warna sekali klik, dan **Cocokkan warna** di tab **AI Lokal › Warna**; peningkatan gambar kini juga menerima model Real-ESRGAN dan APISR.
- **Perbesar video (4×):** memperbesar bagian klip dengan model yang dipilih untuk komputer Anda (kartu grafis atau prosesor), dengan perkiraan waktu.
- **Suara:** **Tingkatkan suara** dan **Sempurnakan suara** secara waktu nyata, skenario siap pakai yang dikalibrasi dari audio klip, pengurangan derau dengan AI, dan pemisahan suara dan musik. Audio asli tetap di garis waktu, pada trek yang dibisukan.
- **Masker cerdas:** **Kuas pintar** menggambar masker objek dengan beberapa klik; **Ikuti objek** membuat masker mengikuti objek di video (dan berhenti sendiri pada pergantian adegan); **Gunakan objek** menerapkan warna, keburaman, atau hitam putih hanya pada objek atau hanya pada latar belakang.
- **Hapus objek, warna objek, dan lapisan sendiri:** dengan masker, **Hapus objek** (MI-GAN) mengisi ruang dengan latar belakang, **Koreksi warna objek** mengoreksi hanya warnanya, dan **Objek di lapisan sendiri** membawanya ke trek di atas. Pelacakan mendapat **Lanjutkan di adegan berikutnya** dan perkiraan waktu yang lebih akurat.
- **Lebih banyak efek visual:** sebelas efek baru dalam delapan keluarga (Warna dan gambar, Sinematik, Pencahayaan, Distorsi dan glitch, Partikel dan suasana, Gerakan dan kamera, Komposisi dan Transformasi visual), dengan 59 preset siap pakai di galeri pustaka: **Duotone**, **Isolasi warna**, **Tilt-shift**, **Fokus lembut**, **Sinema**, **Pencahayaan**, **Sinyal digital**, **Suasana**, **Kamera**, **Komposisi**, dan **Gaya artistik**. Efek dengan pengacakan memiliki **Seed**, agar hasilnya sama di monitor dan di ekspor.
- **Aksesori wajah:** di **Video › Retusai**, efek baru **Aksesori wajah** menempelkan kacamata, topi, mahkota, telinga, kumis, janggut, hidung badut, dan masker ke wajah (15 model 2D, digambar untuk program). Aksesori mengikuti wajah di video, bingkai demi bingkai.
- **Zoom pada perekaman layar:** selama perekaman, satu ketukan **Ctrl+Alt** memperbesar layar 25 %, menggandakan ukuran kursor, dan membuat gambar mengikuti mouse; ketukan lagi mengembalikannya ke normal. Jendela perekaman menampilkan tombol pintasan sebelum mulai (di Windows).
- **Tiga penyedia AI jarak jauh baru:** **Alibaba** (Wan 3.0, Wan 2.7, dan Wan 2.6, dengan pengelola wilayah), **BytePlus** (Seedance 2.5, 2.0, dan 1.0) dan **Vidu** (Vidu Q3 Pro, Q3 Turbo, dan Q3 Pro Fast). Lihat **Pusat AI Jarak Jauh dan Cloud**.
- **Hapus objek lebih cepat dan lebih aman:** model MI-GAN (sekitar 27 MB) mengisi latar belakang di kartu grafis, dalam sekitar 0,04 dtk per bingkai, dan program memberi tahu saat pelacakan masker berakhir sebelum klip selesai. **Asisten virtual** juga terbuka di dalam Pusat AI.
- **Asisten virtual** kini juga menjawab tentang AI: penyedia, model, harga, dan perbandingan Pusat AI serta AI lokal.
- Garis biru memisahkan bagian-bagian tab Properti, dan tugas yang lama menampilkan pemberitahuan kemajuan di bagian atas panel.
- **Gambar dan audio dengan BytePlus dan Vidu:** selain video, kedua penyedia kini juga membuat gambar dan audio melalui Pusat AI.
- **Pusat AI yang lebih rapi:** sembunyikan dari daftar model yang tidak Anda gunakan, tetap pantau tugas saat penyedia menolak pembatalan, dan lihat satuan tagihan yang ditulis lengkap di simulator dan pembanding.
- **Editor mengingat posisi Anda:** panel Properti, tata letak, zoom, dan teks formulir AI tetap seperti semula saat Anda kembali dari Pusat AI.

**Versi 1.5.0 (7 Desember 2026): AI jarak jauh dan di cloud.** Fitur utamanya adalah **Pusat AI Jarak Jauh dan Cloud**, yang menghubungkan editor ke penyedia kecerdasan buatan eksternal (OpenAI, Anthropic, fal.ai, Runware, ElevenLabs, WaveSpeedAI, Magnific, HeyGen, dan Kie.ai) untuk membuat gambar, video, dan suara serta menulis teks, dengan kunci API Anda sendiri. Fitur ini nonaktif secara default, dan tidak ada yang keluar dari komputer Anda tanpa izin Anda pada setiap pengiriman. Lihat detailnya di **Pusat AI Jarak Jauh dan Cloud**, di bagian **Kecerdasan buatan**.

![Katalog model, dengan filter, daftar model, dan formulir model yang dipilih.](imagens/en/central-catalogo.jpg)

- **Ringkasan, Penyedia, dan Katalog model:** daftarkan kunci setiap penyedia, lihat saldo, dan saring model berdasarkan penyedia, jenis konten, dan apa yang dilakukan model.
- **Pembanding harga dan Simulator biaya:** perkirakan biayanya sebelum mengirim apa pun.
- **Persetujuan pada setiap pengiriman, batas biaya, dan Riwayat konsumsi:** Anda melihat apa yang akan dikirim, mengendalikan pengeluaran, dan memantau konsumsi per periode dan per penyedia.
- **Tugas dan Penampil uji:** pantau pembuatan, batalkan jika penyedia mengizinkan, dan lihat serta dengarkan hasilnya sebelum memutuskan apa yang akan dilakukan dengannya.
- **Pustaka hasil:** setiap hasil yang selesai diunduh sekali saja ke folder Library, dengan gambar mini, filter, dan tombol untuk menyisipkan ke proyek.
- **AI jarak jauh di editor:** tab **AI Jarak Jauh** di panel Properti mengirim permintaan ke AI jarak jauh menggunakan klip yang dipilih dan media Anda, lalu menempatkan hasilnya sendiri di pustaka proyek dan di garis waktu.
- **Model AI Lokal:** menu **Alat › Model AI Lokal** mengelola model yang berjalan di komputer Anda, yang tetap berfungsi tanpa internet.

**Versi 1.4.1 (4 Desember 2026).**

- Pengunduhan model AI mencoba lagi sendiri setelah kegagalan jaringan dan menjelaskan apa yang harus dilakukan ketika berkas sudah tidak tersedia.
- Jendela suara (teks dan suara) kini menggunakan bahasa antarmuka dan mencakup bahasa Prancis dan Jerman.
- Galeri **Filter**, **Efek**, dan **Warna** menampilkan gambar mini yang dibuat dari bingkai video asli, dan tab **AI Lokal** menampilkan hasil **Hapus latar**.
- Enam bahasa lagi dapat diinstal dari situs (Italia, Indonesia, Turki, Tagalog, Belanda, dan Denmark), dengan manual dalam bahasa yang sama.
- Program berjalan di Windows 11 dan Linux (Debian 12 atau lebih baru, Ubuntu 22.04 atau lebih baru), dengan paket untuk Debian dan Ubuntu, Fedora, dan Arch Linux.
- Kesalahan saat menutup editor diperbaiki, dan teks serta terjemahan ditinjau ulang di keenam bahasa.

## Langkah pertama

Meu Editor de Vídeo berjalan di Windows 11 64-bit dan di Linux 64-bit (Debian 12 atau yang lebih baru, Ubuntu 22.04 atau yang lebih baru). Di Windows, gunakan salah satu dari dua berkas pemasang berikut:

- **MeuEditorDeVideo-…-Setup.exe**: pemasang lengkap. Direkomendasikan untuk sebagian besar orang.
- **MeuEditorDeVideo-…-x64.msi**: paket Windows Installer, untuk Anda yang lebih suka memasang melalui cara standar Windows.

Jalankan berkasnya, ikuti layarnya, dan di akhir buka program dari menu Mulai. Tidak perlu memasang apa pun lagi secara terpisah.

> Jika Windows menampilkan peringatan "Windows melindungi PC Anda", klik "Info selengkapnya" lalu "Tetap jalankan". Peringatan ini muncul pada program yang tidak memiliki sertifikat tanda tangan digital.

Di **Linux**, pasang paket **meu-editor-de-video_…_amd64.deb** dengan perintah `sudo apt install ./meu-editor-de-video_…_amd64.deb`; apt akan ikut memasang pustaka yang diperlukan. Setelah itu, buka program dari menu aplikasi atau dengan perintah `meu-editor-de-video`. Untuk narasi teks, pasang juga paket `espeak-ng`.

### Persyaratan komputer

Berikut adalah persyaratan yang tercantum dalam spesifikasi produk:

- **Minimum:** Windows 11 64-bit, prosesor Intel Core i5 atau AMD Ryzen 5, RAM 16 GB, kartu grafis yang kompatibel dengan Direct3D, dan SSD minimal 512 GB.
- **Direkomendasikan:** Windows 11 64-bit, prosesor Intel Core i7 atau AMD Ryzen 7, RAM 32 GB atau lebih, kartu grafis NVIDIA RTX atau AMD Radeon dengan memori video 8 GB atau lebih, dan SSD NVMe 1 TB atau lebih.

Kartu grafis khusus tidak wajib agar program dapat berjalan, tetapi membuat pratinjau, ekspor, dan fitur kecerdasan artifisial jauh lebih cepat.

Di Linux, memori dan penyimpanan yang diperlukan sama, dan fitur kecerdasan artifisial berjalan di prosesor.

### Saat membuka program

![Jendela Selamat datang di Meu Editor de Vídeos, ditampilkan pertama kali.](imagens/en/boas-vindas.jpg)

Pertama kali dibuka (atau jika ada preferensi yang belum diisi atau kosong di preferensi program), muncul jendela **Selamat datang di Meu Editor de Vídeos**. Isi **Nama lengkap**, **Bahasa sistem**, **Tema** (Terang, Gelap, atau Ikuti sistem operasi), dan **Periksa pembaruan baru setiap bulan** (Ya atau Tidak), lalu klik **Simpan preferensi**. Semua kolom wajib diisi dan jendela hanya tertutup setelah disimpan. Jika Anda memilih bahasa lain, program akan dimulai ulang dengan bahasa tersebut. Setelah itu, preferensi dapat diubah di **Alat › Pengaturan… › Umum**.

Program langsung membuka layar pengeditan, dengan proyek baru dan kosong bernama "Tanpa judul". Jika ada salinan proyek yang tidak ditutup dengan benar, program akan menanyakan apakah Anda ingin memulihkannya (lihat bagian Menyimpan, penyimpanan otomatis, dan pemulihan).

Lima proyek terakhir yang dibuka tampil di menu **Berkas**, dipisahkan oleh garis pemisah. Klik salah satunya untuk membuka. Jika berkas tersebut sudah dipindahkan atau dihapus, program akan memberi tahu Anda dan menghapusnya dari daftar.

### Membuat proyek

![Jendela Proyek baru, dengan templat, nama, folder, dan pengaturan video.](imagens/en/criar.jpg)

1. Pilih **Berkas › Proyek baru…**.
2. Tulis nama di "Nama proyek".
3. Pilih folder tempat proyek akan disimpan di "Folder proyek" (gunakan **Telusuri…** jika perlu).
4. Pilih "Templat proyek". Templat sudah memuat resolusi, rasio aspek, dan laju bingkai yang sesuai. Tersedia templat untuk video horizontal (Full HD, 4K, dan sinematik), vertikal, dan persegi, serta templat untuk platform seperti YouTube, Instagram, TikTok, WhatsApp, dan Facebook.
5. Jika mau, sesuaikan resolusi, rasio aspek, laju bingkai (FPS), dan profil warna secara manual.
6. Di "Penyimpanan media", pilih salah satu opsi:
   - **Tautkan media (berkas tetap di lokasinya)**: proyek hanya menyimpan lokasi berkas. Ini paling ringan, tetapi berkas harus tetap berada di lokasi yang sama.
   - **Kemas media ke dalam proyek (.med mandiri)**: media disalin ke dalam proyek. Gunakan opsi ini jika Anda ingin membawa proyek ke komputer lain.
7. Klik **Buat proyek**.

### Membuka proyek yang ada

![Menu Berkas, dengan Buka… dan daftar proyek terbaru.](imagens/en/abrir-existente.jpg)

Ada tiga cara:

- Pilih **Berkas › Buka…** lalu pilih berkas .med.
- Klik salah satu proyek terbaru di menu **Berkas**.
- Klik dua kali berkas .med di File Explorer. Program akan membuka proyek secara otomatis.

## Layar pengeditan

Setelah membuat atau membuka proyek, layar pengeditan akan muncul. Layar ini terbagi menjadi beberapa area:

![Jendela pengeditan: pustaka, monitor, panel Properti, dan garis waktu.](imagens/en/edicao.jpg)

- **Bilah atas** (di bagian atas jendela): di sebelah kiri, menu **Berkas**, **Sunting**, **Tampilan**, **Proyek**, **Alat**, dan **Bantuan**, serta tombol **Simpan**, **Batalkan**, dan **Ulangi**; di tengah, nama proyek; di sebelah kanan, **Tema**, **Antrean render**, **Ekspor**, dan tombol untuk meminimalkan, memaksimalkan, dan menutup jendela. Seret bilah untuk memindahkan jendela dan klik dua kali untuk memaksimalkan atau memulihkannya.
- **Pustaka media** (di sebelah kiri): di bagian atas terdapat tab Pustaka Media, Video, Gambar, Audio, Elemen Grafis, Teks, Transisi, Efek, dan Warna. Arahkan kursor ke sebuah tab untuk melihat nama lengkapnya. Media yang diimpor tampil dalam bentuk kisi, dengan miniatur dan durasi.
- **Pratinjau** (di tengah, bagian atas): menampilkan hasil video. Di bagian atas terdapat resolusi pratinjau, tombol Proxy, dan tombol **Maksimalkan monitor**, yang membuat pratinjau menutupi pustaka dan garis waktu (panel Properti tetap terlihat; klik lagi untuk memulihkan); di bagian bawah, bilah posisi (seret untuk pergi ke titik mana pun), tombol putar, jeda, dan maju bingkai demi bingkai, volume, tangkapan bingkai (menyimpan bingkai saat ini dalam PNG atau JPEG, dengan resolusi proyek; juga tersedia di **Berkas › Ekspor bingkai saat ini…**), dan layar penuh.
- **Properti** (di sebelah kanan): menampilkan informasi dan pengaturan dari item yang dipilih. Dibagi menjadi tab: **Proyek** (resolusi, laju bingkai, durasi, jumlah media dan klip, berkas), **Media**, **Video**, **Teks**, **Komposisi**, **AI Lokal**, **AI Jarak Jauh**, **Audio**, **Efek**, **Warna**, dan **Riwayat**. Di pojok kanan bawah, pintasan **Manual pengguna** dan **Asisten virtual** membuka bantuan dengan satu klik.
- **Garis waktu** (di bagian bawah): tempat Anda menyusun video. Setiap garis horizontal adalah sebuah trek. Ada bilah alat tepat di atasnya.

> Saat nama proyek tampil dengan tanda "● belum disimpan", ada perubahan yang belum tersimpan. Gunakan **Berkas › Simpan** atau Ctrl+S.

### Ciutkan dan buka panel Properti

![Panel Properti diciutkan: hanya strip ikon tab, di sebelah kanan.](imagens/en/painel-recolhido.jpg)

Panel Properti di sebelah kanan dapat diciutkan: sebagai gantinya muncul strip sempit yang hanya berisi ikon tab (Proyek, Media, Video, Teks, Komposisi, AI Lokal, AI Jarak Jauh, Audio, Efek, Warna, Riwayat) dan, di bawah, pintasan **Manual pengguna** dan **Asisten virtual**. Program dimulai dengan cara ini, dan dengan panel diciutkan, pratinjau dan garis waktu mendapat lebih banyak ruang.

- **Ciutkan:** dengan panel terbuka, klik tombol **»** di pojok kanan atas panel. (Pada mode tata letak **Video**, panel tidak dapat diciutkan.)
- **Buka lagi:** klik tombol **«** di atas strip; panel kembali dengan lebar sebelumnya.
- **Buka langsung pada sebuah tab:** klik ikon tab yang diinginkan (misalnya **Warna**) dan panel terbuka langsung pada tab itu. **Manual pengguna** dan **Asisten virtual** membuka bantuan tanpa memperluas panel.

### Menu

![Menu Alat terbuka di bilah menu editor.](imagens/en/menus.jpg)

- **Berkas**: proyek baru, **baru dari templat**, buka, impor media, impor urutan gambar, simpan, simpan sebagai, buat salinan cadangan, ekspor, antrean render, ekspor bingkai saat ini (PNG atau JPEG) dan lima proyek terbaru.
- **Sunting**: urungkan dan ulangi; pilih semua; pisah; **gabungkan potongan** (membatalkan pemisahan: klik di penggaris pada titik potongan; hanya tersedia saat kedua sisi merupakan kelanjutan dari media yang sama, tanpa penyesuaian yang berbeda); potong, salin, tempel di kursor dan duplikat; hapus, hapus dan tutup celah (hanya di trek klip) dan **hapus dan gabungkan** (menutup celah di semua trek, menjaga sinkronisasi; trek terkunci tidak bergerak dan operasi ditolak jika klip dari trek lain menempati bagian dari rentang yang dihapus).
- **Tampilan**:
  - **Mode tata letak**: **Standar**; **Garis waktu** (garis waktu memenuhi seluruh lebar); **Video** (monitor menempati separuh kanan, seluruh tinggi).
  - **Kualitas pemutaran**: Otomatis, Penuh, 1/2 atau 1/4.
  - **Tingkat zoom video**: Sesuaikan (muat di monitor) atau 10% sampai 400%; di atas ukuran monitor muncul bilah gulir.
  - **Putar/Jeda**, **Berhenti** (kembali ke titik tempat pemutaran dimulai) dan **Rentang pemutaran berulang** (mengulang pilihan garis waktu atau, tanpa pilihan, seluruh proyek).
  - **Penggaris**: penggaris dalam piksel video di atas dan di sisi kiri gambar.
- **Proyek**: kemas media ke dalam proyek, **bingkai ulang otomatis**, **simpan sebagai templat**, **lapisan penyesuaian**, **klip gabungan**, **layar terbagi**, **multikamera** dan cari media yang hilang (lihat [Lapisan penyesuaian, klip gabungan, layar terbagi dan multikamera](#camadas-de-ajuste-clipes-compostos-tela-dividida-e-multicâmera)).
  - **Simpan sebagai templat…** menyimpan salinan proyek yang tersimpan ke templat Anda. **Berkas › Baru dari templat…** memilih templat (milik Anda atau dari paket), menanyakan lokasi penyimpanan proyek baru dan membuka salinannya; templat tetap utuh.
  - **Bingkai ulang otomatis…** mengubah format proyek (9:16 untuk Reels, TikTok dan Shorts; 1:1; 4:5; 16:9) dan memposisikan ulang setiap klip video dan gambar agar menutupi bingkai baru. Pada **Lacak**, pilih **Wajah**, **Seluruh tubuh** atau **Tengah bingkai**. Untuk melacak orang, program menggunakan model penghapusan latar belakang dan membuat keyframe posisi, yang dapat Anda sesuaikan nanti di tab Video. Teks tetap seperti semula. Kemajuannya muncul di tab **AI Lokal**, dan semuanya dibatalkan dengan satu Ctrl+Z.
- **Alat**: mixer audio, editor subtitel, impor dan ekspor subtitel, **teks ke ucapan**, **analisis media**, **rekam layar, webcam dan mikrofon**, **paket konten**, model AI dan pengaturan.
  - **Rekam layar, webcam dan mikrofon…** merekam desktop, webcam di sudut layar dan suara dari mikrofon, sekaligus, ke dalam berkas MP4. Dengan lebih dari satu monitor, pilih di **Layar yang direkam** layar mana yang akan direkam (atau semua). Lalu, di **Yang direkam**, pilih **Seluruh layar** atau **Hanya satu jendela**; dalam kasus ini, pilih di **Jendela yang direkam** salah satu jendela yang terbuka di layar yang dipilih (jendela yang diminimalkan tidak muncul; biarkan tetap terbuka dan terlihat selama perekaman). Webcam menempati sepersepuluh lebar layar yang direkam. Saat Anda mengklik **Rekam**, program diminimalkan dan hitungan 5, 4, 3, 2, 1 muncul di tengah layar sebelum perekaman dimulai. Untuk berhenti, tekan **F10** (berfungsi dengan program apa pun yang berada di latar depan); program kembali tampil. Rekaman disimpan ke folder **Rekaman** (di samping proyek atau di Video › Meu Editor de Vídeo), masuk ke pustaka (kategori Rekaman) dan, jika opsinya dicentang, ke garis waktu di kursor. Tanpa layar, hanya webcam yang direkam. Di Linux dengan Wayland, layar tidak dapat direkam dan F10 hanya berfungsi saat program berada di latar depan. **Zoom selama perekaman (Windows):** saat perekaman berlangsung, ketuk **Ctrl+Alt** sekali (kedua tombol bersamaan, tanpa tombol lain) untuk memperbesar layar 25 %: kursor menjadi dua kali lebih besar, berada di tengah gambar yang diperbesar, dan gambar mengikuti mouse. Ketukan baru mengembalikannya ke normal. Zoom masuk ke berkas yang direkam. Tombol-tombolnya muncul di jendela sebelum merekam dan dapat diubah di **Pengaturan › Pintasan**.
  - **Paket konten…** memasang, mengekspor dan menghapus paket stiker, judul dan templat proyek (berkas .medpack). Paket adalah ZIP dengan folder `figurinhas` (PNG, GIF, WebP, JPEG atau SVG), `titulos` (.medtitle) dan `modelos` (.med) dan, secara opsional, `pacote.json` dengan nama (misalnya `{"nome": "Festa Junina"}`). Item yang Anda simpan sendiri masuk ke paket **Item saya**; gunakan **Ekspor…** untuk membagikannya.
  - **Teks ke ucapan…** mengubah teks menjadi narasi dengan suara yang terpasang di komputer, tanpa internet. Ketik teksnya, pilih **Suara** dan **Kecepatan**, lalu klik **Buat dan sisipkan**: audionya masuk ke pustaka (kategori Narasi) dan dimasukkan di posisi kursor, pada trek audio bebas pertama atau pada trek baru bernama Narasi. Untuk mendapatkan lebih banyak suara, seperti yang berbahasa Portugis, pasang di **Pengaturan Windows › Waktu dan bahasa › Ucapan**. Di Linux, narasi menggunakan espeak-ng (pasang paket `espeak-ng`).
  - **Analisis media** memberi label pada semua media di pustaka: tipe, orientasi (horizontal, vertikal, persegi), resolusi (HD, Full HD, 4K), durasi (pendek, panjang) dan suara. Dengan model yang terpasang, juga **ada ucapan** atau **tanpa ucapan**, jumlah **adegan** dan **orang** atau **tanpa orang**. Label muncul saat kursor diarahkan ke media dan kotak **Cari…** di pustaka juga mencari di dalamnya.
- **Bantuan**: **Manual pengguna** (F1), **Asisten virtual** (Shift+F1), **Pintasan keyboard…**, **Informasi sistem…**, **Buka folder log**, **Lisensi pihak ketiga**, **Tentang Meu Editor de Vídeo**, **Dukungan Teknis** (membuka halaman layanan di browser, dalam bahasa program), **Periksa pembaruan** (memeriksa melalui internet apakah versi yang dipublikasikan sama dengan yang terpasang dan, sesuai sama atau berbeda, menampilkan "Anda sudah menggunakan versi terbaru!" atau jendela **Versi baru tersedia**, dengan versi, bahasa, sistem yang didukung, penulis dan tautan untuk mengunduh di Microsoft Store dan situs AplicativosIA.Online; saat mengklik **Tutup jendela ini**, tanggal pemeriksaan disimpan). Di **Tentang Meu Editor de Vídeo**, ikon LinkedIn membuka profil penulis di browser. Di sana juga ada tautan **Kunjungi situs kami** (situs program, dalam bahasa antarmuka) dan **Kunjungi GitHub Meu Editor de Vídeo** (kode sumber).

**Manual pengguna** membuka manual ini di dalam program, tanpa internet. Daftar di sebelah kiri membawa ke setiap topik dan Ctrl+F mencari sebuah kata. Jendela dapat tetap terbuka saat Anda mengedit.

**Pintasan keyboard…** menampilkan pintasan yang sedang digunakan, termasuk yang sudah Anda ubah. **Informasi sistem…** menampilkan versi, Windows, prosesor, memori, kartu grafis, model AI dan folder program; tombol **Salin** menyalin semuanya ke papan klip, berguna saat meminta bantuan.

## Impor media

Mengimpor berarti membawa ke proyek berkas yang akan Anda gunakan, seperti video, foto, musik dan rekaman. Berkas asli tidak diubah.

### Format yang diterima

![Pustaka media dengan resolusi dan laju bingkai setiap berkas.](imagens/en/formatos.jpg)

- **Video**: MP4, M4V, MOV, MKV, WebM, AVI, WMV, FLV, MPG dan MPEG, M2TS, MTS, TS, 3GP, OGV, MXF dan VOB.
- **Audio**: MP3, WAV, AAC, M4A, FLAC, OGG, OGA, Opus, WMA, AIFF, AIF, AC3 dan AMR.
- **Gambar**: JPG dan JPEG, PNG, BMP, TIF dan TIFF, WebP, TGA, JFIF dan SVG.
- **GIF animasi**: GIF.
- **Urutan gambar**: serangkaian foto bernomor, seperti foto_0001.png, foto_0002.png dan seterusnya.

Berkas dengan format lain ditolak, dengan pesan "Format file tidak didukung.".

### Cara mengimpor

![Editor dengan pustaka media dan tombol Impor Media.](imagens/en/importar.jpg)

1. Klik **Impor Media** di panel pustaka, atau gunakan **Berkas › Impor media…** (pintasan Ctrl+I).
2. Pilih satu atau beberapa berkas dan konfirmasi.
3. Pantau kemajuannya. Pesan "Mengimpor 3 dari 10" menunjukkan berapa banyak berkas yang sudah dibaca.

Anda juga dapat menyeret berkas atau folder dari File Explorer dan melepaskannya di atas pustaka media. Saat berkas berada di area yang tepat, muncul indikasi "Lepaskan untuk mengimpor".

Untuk urutan gambar, gunakan **Berkas › Impor urutan gambar…**. Program mengenali penomorannya secara otomatis.

Setiap media yang diimpor mendapat miniatur. Saat memilih media, tab **Media** pada properti menampilkan durasi, resolusi, laju bingkai dan data lain dari berkas.

### Mengatur pustaka

![Menu konteks sebuah media di pustaka.](imagens/en/organizar.jpg)

- Gunakan kotak **Cari…** untuk menemukan media berdasarkan nama, kategori atau label yang dibuat di **Alat › Analisis media** (misalnya "ucapan", "orang" atau "vertikal").
- Klik kanan pada media untuk **Ganti nama…**, **Atur kategori…**, **Hapus kategori**, **Tambah ke garis waktu** atau **Hapus dari proyek**.
- Menghapus media dari proyek tidak menghapus berkas dari komputer.

### Media hilang

![Peringatan media tidak ditemukan, dengan tombol Cari… dan Cari di folder….](imagens/en/ausente.jpg)

Jika berkas dipindahkan, diganti namanya atau dihapus, proyek menampilkan peringatan "Beberapa media proyek tidak ditemukan" saat dibuka. Peringatan juga muncul di bilah status sebagai "Media hilang", dengan jumlah media yang terdampak. Untuk mengatasinya:

1. Klik **Cari…** untuk menunjukkan berkasnya, atau **Cari di folder…** agar program mencari di folder dan subfolder yang Anda pilih.
2. Jika tidak ingin mencari sekarang, klik **Lanjutkan tanpa media**. Bagian-bagian tersebut ditandai sebagai hilang dan dapat dicari nanti.

Anda dapat membuka jendela ini kapan saja di **Proyek › Cari media yang hilang…**. Pada proyek yang diunduh dari internet, program tidak mencari media atau LUT yang berada di komputer lain di jaringan, karena sekadar menanyakan komputer itu sudah akan mengirimkan data akses Windows kepadanya: media tersebut muncul sebagai hilang, dan LUT dinonaktifkan. Jika Anda mempercayai sumber proyek, cari media di jendela ini dan aktifkan LUT di panel **Properti**.

Untuk menghindari masalah ini saat membawa proyek ke komputer lain, gunakan **Proyek › Kemas media ke dalam proyek…**. Itu menyalin media ke dalam berkas proyek.

### Proxy (versi ringan untuk penyuntingan)

Proxy adalah salinan ringan dari video besar, dalam 540p, yang hanya digunakan agar pratinjau lebih lancar. Ekspor selalu menggunakan berkas asli.

- Untuk membuat proxy, klik kanan pada video di pustaka dan pilih **Buat proxy penyuntingan (540p)**.
- Untuk menghapus proxy, pilih **Hapus proxy**.
- Di monitor, opsi **Gunakan proxy di pratinjau** mengaktifkan atau menonaktifkan penggunaan proxy.
- Di **Alat › Pengaturan…**, Anda dapat meminta agar proxy dibuat otomatis untuk video di atas 1080p.

## Mengedit di garis waktu

Garis waktu adalah tempat video dirakit dari kiri ke kanan. **Kursor** (garis vertikal) menunjukkan momen yang sedang dilihat di pratinjau. Potongan media yang ditempatkan di trek disebut klip.

### Menempatkan media di garis waktu

![Klip video, audio, dan teks yang ditempatkan di trek garis waktu.](imagens/en/colocar.jpg)

- Seret media dari pustaka ke sebuah trek.
- Atau pilih media di pustaka lalu klik **Tambah ke garis waktu** di bilah alat. Gambar dan audio masuk di posisi kursor: gambar masuk ke trek Gambar bebas, jika tidak ada ke trek video kosong; audio masuk ke trek audio bebas pada bagian itu. Jika tidak ada yang cocok, program membuat trek baru.

### Memindahkan, memotong, dan membagi

![Menu konteks klip, dengan Pisah, Kecepatan… dan Hapus dan tutup celah.](imagens/en/mover.jpg)

- **Pindahkan**: seret klip ke posisi lain di trek atau ke trek lain dengan jenis yang sama.
- **Potong awal atau akhir**: seret tepi klip untuk memperpendek atau memperpanjang bagian yang dipakai.
- **Pisah**: letakkan kursor di titik yang diinginkan lalu klik **Pisah** di bilah alat, atau tekan S. Klip dipotong menjadi dua bagian di titik itu.
- **Gabungkan potongan** (menu Sunting): menggabungkan kembali dua bagian klip yang dipisah. Letakkan kursor di titik potongan; hanya berfungsi jika kedua bagian merupakan kelanjutan dari media yang sama, tanpa penyesuaian yang berbeda.
- **Hapus**: pilih klip lalu tekan Delete. Anda juga bisa memakai tombol **Hapus pilihan**.
- **Hapus dan tutup celah**: menghapus klip dan menarik klip berikutnya untuk mengisi kekosongan. Gunakan Shift+Delete.
- **Potong dan perbesar**: pilih klip video atau gambar lalu klik tombol potong di bilah tombol garis waktu. Di jendela yang terbuka, seret di atas bingkai untuk menandai area yang harus tetap di video: seret di dalam area untuk memindahkannya, gunakan pegangan di sudut dan tepi untuk mengubah ukuran, atau seret di luar area untuk menggambar area lain. Bilah waktu menelusuri klip untuk memilih bingkai referensi. Di **Rasio aspek**, pilih **Bebas**, rasio proyek, rasio asli, atau rasio tetap (16:9, 9:16, 1:1, 4:3, 3:4, 4:5); dengan rasio tetap, hanya sudut yang mengubah ukuran. **Ukuran** menampilkan area dalam piksel video. Saat Anda klik **Terapkan**, area yang ditandai diperbesar untuk mengisi bingkai, di tengah; jika rasionya berbeda dari proyek, akan tersisa pita kosong. Rotasi serta keyframe posisi dan skala klip dihapus, dan ukuran proyek tidak berubah. **Atur ulang** kembali ke bingkai penuh. Ctrl+Z membatalkan.
- **Tambah teks sederhana**: tombol **T** di bilah tombol garis waktu membuat teks sederhana di posisi kursor dan langsung membuka tab **Teks** pada properti agar Anda dapat mengetik dan memformat.
- **Alat gambar**: tombol bentuk membuka menu dengan **Persegi panjang**, **Panah**, **Elips**, **Segitiga**, **Garis**, dan **Poligon**. Bentuk yang dipilih masuk di posisi kursor, berdurasi 5 detik, di trek grafik bebas, dan tab **Video** pada properti terbuka untuk mengatur ukuran, warna, dan garis tepi.
- **Salin, potong, tempel, dan duplikat**: gunakan Ctrl+C, Ctrl+X, Ctrl+V, dan Ctrl+D. Saat menempel, klip masuk ke posisi kursor.

### Magnet dan edit bergulir

![Bilah alat garis waktu, dengan magnet penempelan aktif.](imagens/en/ima.jpg)

- **Magnet penempelan** (tombol N): saat aktif, klip "menempel" ke tepi klip lain dan ke kursor, sehingga memudahkan menyambung bagian tanpa menyisakan celah. Tombolnya ada di bilah alat.
- **Edit bergulir (ripple)**: saat aktif, memindahkan atau memotong klip akan mendorong klip berikutnya, tanpa menyisakan lubang. **Garis waktu magnetis** (tombol di samping ripple) melangkah lebih jauh: setelah setiap pengeditan, klip pada trek video dan gambar saling menyambung, tanpa celah dan tanpa tumpang tindih, menurut urutan awal; klip pertama trek tetap di tempatnya, audio yang ditautkan ke video ikut bergeser (jika tidak bertabrakan dengan klip lain), dan trek audio, teks, subtitel, efek, serta trek terkunci tidak berubah. Saat diaktifkan, apa yang sudah ada di garis waktu disambungkan sekaligus, dan **Batalkan** mengembalikan ke keadaan sebelumnya.

### Trek

![Tombol Tambah trek terbuka, dengan jenis-jenis trek.](imagens/en/trilhas.jpg)

Trek adalah garis horizontal di garis waktu. Untuk menambah trek, klik tombol **Tambah trek** dan pilih jenisnya (setiap trek baru, dibuat oleh Anda atau oleh program, masuk di bagian atas, di atas semua trek lain):

- **Trek video**
- **Trek audio**
- **Trek gambar**
- **Trek teks**
- **Trek subtitel**
- **Trek efek**

Di setiap trek, pada header di kiri, ada tiga tombol:

- **Sembunyikan trek**: menyembunyikan trek di pratinjau.
- **Bisukan trek**: membisukan trek audio.
- **Kunci trek**: mencegah perubahan pada trek, agar bagian yang sudah siap tidak tersentuh.

Klik kanan pada nama trek untuk **Ganti nama trek…** atau **Hapus trek**. Untuk mengubah urutan trek, seret nama trek ke atas atau ke bawah (atau gunakan **Pindahkan trek ke atas** dan **Pindahkan trek ke bawah** di menu yang sama). Trek di atas tampil di depan.

### Mengelompokkan dan menautkan

- **Kelompokkan** (Ctrl+G): menyatukan beberapa klip agar bergerak bersama. Gunakan **Batalkan pengelompokan** (Ctrl+Shift+G) untuk memisahkan.
- **Tautkan audio dan video**: membuat audio dari sebuah video mengikuti videonya. Gunakan **Lepaskan tautan audio dan video** untuk memisahkan.

### Kecepatan klip

Klik kanan pada klip dan pilih **Kecepatan…** untuk membuatnya lebih cepat atau lebih lambat. Di tab **Video** pada properti, daftar kecepatan berkisar dari 0,25× (gerak lambat) hingga 8× (dipercepat).

### Mengaktifkan dan menonaktifkan klip

![Klip dinonaktifkan di garis waktu, pudar dan dengan simbol ⊘.](imagens/en/ativar.jpg)

Klik kanan pada klip dan pilih **Aktifkan/nonaktifkan klip**. Klip yang dinonaktifkan tetap ada di garis waktu (pudar dan dengan simbol ⊘), tetapi tidak tampil atau terdengar saat pemutaran dan ekspor.

### Lapisan penyesuaian, klip gabungan, layar terbagi, dan multikamera

![Menu Proyek, dengan lapisan penyesuaian, klip gabungan, layar terbagi dan multikamera.](imagens/en/camadas.jpg)

- **Lapisan penyesuaian** (**Proyek › Tambah lapisan penyesuaian**): membuat, di kursor, sebuah klip berdurasi 5 detik di trek efek. Efek dan koreksi warna yang ditambahkan padanya berlaku untuk **semua trek di bawahnya**, selama durasi klip. Pilih lapisan lalu tambahkan efek di tab **Efek** dan **Warna**. Opasitas lapisan mengatur kekuatan efek dan masker membatasi area. Regangkan atau pindahkan lapisan seperti klip lainnya.
- **Klip gabungan** (**Proyek › Buat klip gabungan…** atau menu konteks): menyatukan klip yang dipilih (bersama audio yang ditautkan) menjadi satu klip, yang dipindahkan, dipotong, dan diberi efek sebagai satu kesatuan. Trek dan posisi asli disimpan di dalamnya. **Batalkan klip gabungan** mengembalikan klip ke garis waktu, di trek baru, hanya dengan bagian yang ditampilkan klip gabungan tersebut. Suara klip gabungan mengikuti kecepatan, kurva kecepatan (Time Warp), dan pembalikan klip gabungan itu sendiri, seperti pada klip biasa.
- **Layar terbagi** (**Proyek › Layar terbagi**): pilih 2 sampai 4 klip video atau gambar, masing-masing di trek yang berbeda, lalu pilih sebuah templat: **2 berdampingan**, **2 bertumpuk**, **3 kolom**, **3 baris**, **1 besar dan 2 kecil**, atau **4 dalam kisi**. Setiap klip (sesuai urutan trek, dari atas ke bawah) diperbesar untuk menutupi bagiannya dari bingkai, dan kelebihannya dipotong. Atur posisi dan pemotongan kemudian di tab Video.
- **Multikamera** (**Proyek › Multikamera**): letakkan setiap kamera di trek video, yang disinkronkan (misalnya dengan **Sinkronkan menurut audio**). Saat memutar atau berhenti, pilih **Kamera 1** sampai **Kamera 4** (Alt+1 sampai Alt+4, dengan fokus di garis waktu) untuk menampilkan kamera itu **mulai dari kursor**: program memotong semua kamera di kursor dan menonaktifkan yang lain. Kamera 1 adalah trek video paling atas yang memiliki klip di kursor. Audio tidak berubah.

### Warna klip

Untuk mengenali klip secara visual, pilih satu atau lebih klip, klik kanan, lalu pilih **Warna klip**. Warna disimpan di proyek dan dapat dibatalkan dengan Ctrl+Z. Pilih **Otomatis (menurut jenis)** untuk kembali ke warna standar (video, gambar, audio, atau teks).

Proyek dengan warna klip menggunakan format 1.3. Versi program sebelumnya membuka proyek tersebut dengan peringatan dan mengabaikan warnanya.

### Penanda

Penanda adalah pengingat di penggaris waktu, berguna untuk mencatat titik penting, seperti awal sebuah ucapan.

- Letakkan kursor lalu klik **Tambah penanda** atau tekan M.
- Klik kanan pada penanda untuk **Ganti nama penanda…** atau **Hapus penanda**.

### Zoom garis waktu

Gunakan tombol zoom di bilah alat, atau pintasan:

- Perbesar: Ctrl + tombol plus (atau + di keypad numerik)
- Perkecil: Ctrl + tombol minus (atau - di keypad numerik)
- Sesuaikan ke jendela: Shift+Z

### Batalkan dan ulangi

- **Batalkan** (Ctrl+Z) dan **Ulangi** (Ctrl+Y atau Ctrl+Shift+Z) mundur dan maju pada tindakan terakhir.
- Tab **Riwayat**, pada properti, menampilkan daftar tindakan yang dilakukan. Klik salah satunya untuk mengembalikan proyek ke titik itu.

### Menavigasi video

- Spasi: memutar atau menjeda.
- Panah kiri dan kanan: mundur atau maju satu bingkai.
- Shift dengan panah: mundur atau maju satu detik.
- Atas dan bawah: menuju potongan sebelumnya dan potongan berikutnya.
- Home dan End: menuju awal dan akhir.

## Efek visual, teks, dan transisi

Untuk menerapkan efek, pilih klip di garis waktu dan gunakan tab properti. Anda juga dapat menggunakan bagian pustaka seperti **Efek**, **Warna**, dan **Transisi**: klik dua kali item untuk menerapkannya di kursor atau ke klip yang dipilih, atau gunakan tombol **Terapkan ke klip yang dipilih**. Efek dan transisi juga berlaku untuk gambar, stiker, dan teks, dan tab **Warna** menyesuaikan warna gambar dan stiker. Saat memasukkan klip, panel properti terbuka sendiri di tab yang tepat: **Teks** untuk teks, **Video** untuk video, gambar, dan stiker, dan **Audio** untuk audio.

![Pustaka transisi di samping monitor dan garis waktu.](imagens/en/transicoes.jpg)

Bagian **Efek** di pustaka menampilkan efek video siap pakai dalam bentuk miniatur, dipisahkan per kategori (pilih kategori di daftar di atas miniatur): **Tren**, **Pembuka**, **Penutup**, **Cinta**, **Pesta**, **Bingkai**, **Sorotan**, **Distorsi**, **Glitch**, **Kedip**, **Grunge**, **Kaca pembesar**, **Cahaya**, **Retro**, **Bergetar**, **Slide**, **Layar terbagi**, **Pengatur waktu**, **Penampil**, dan **Utilitas** (buram, ketajaman, vinyet, chroma key, dan efek dasar lainnya). Setiap miniatur menampilkan efek yang diterapkan pada bingkai video nyata; pada efek gerak, seperti **Bergetar**, miniatur menumpuk momen berdekatan untuk menunjukkan gerakan. Efek dianimasikan mengikuti waktu klip: **Pembuka** memunculkan video di awal klip, **Penutup** menyembunyikannya di akhir, dan **Pengatur waktu** mengikuti durasi klip. Setelah diterapkan, efek muncul di tab **Efek** pada properti, tempat Anda memilih gaya, intensitas, kecepatan, warna, dan penyesuaian lainnya.

Bagian **Filter** di pustaka (di samping **Efek**) menyediakan tampilan siap pakai yang sekaligus mengubah warna, suasana, dan gaya video atau gambar, tanpa menyesuaikan setiap parameter. Pilih kategori di daftar di atas miniatur: **Dasar**, **Unggulan**, **Monokromatik**, **Gaya hidup**, **Sinematik**, **Retro**, **Musim semi**, **Dalam ruangan**, **Malam**, dan **Kreatif**. Setiap miniatur menampilkan filter yang diterapkan pada bingkai video pantai nyata. Pilih klip dan klik dua kali filter (atau gunakan **Terapkan ke klip yang dipilih**). Filter dibuat dari efek umum (penyesuaian warna, kurva, roda warna, vinyet, butiran, cahaya lembut), yang muncul di tab **Efek** pada properti: di sana Anda dapat menyesuaikan atau menghapus setiap efek.

### Tab Video

![Tab Video properti klip, dengan transformasi dan 3D.](imagens/en/aba-video.jpg)

Tab ini berisi pengaturan gerakan dan waktu klip:

- **Transformasi**: posisi X dan Y, skala, rotasi, dan opasitas. Di samping setiap nilai ada tombol ◇ yang membuat keyframe. Anda juga dapat melakukannya langsung di monitor: dengan klip dipilih di garis waktu, seret klip di dalam video untuk memindahkannya, seret gagang bulat di atas kotak untuk memutarnya (dengan Shift, per 15°), dan pada gambar, stiker, video, dan bentuk, seret salah satu sudut untuk mengubah ukuran. Teks hanya dapat dipindahkan dan diputar.
- **Keyframe**: keyframe menyimpan nilai pada momen tertentu. Jika ada keyframe, program mengubah nilai secara bertahap di antara keyframe. Gunakan **Keyframe sebelumnya** dan **Keyframe berikutnya** untuk berpindah di antaranya, dan **Interpolasi** untuk memilih kurva: Lembut (masuk dan keluar), Linier, Mempercepat, Melambat, atau Pertahankan (lompatan).
- **3D (perspektif)**: putaran X, putaran Y, dan kedalaman, untuk memberi kesan kedalaman pada klip. Tombol **Balik kartu 3D** membuat klip berputar seperti kartu. Ini bukan model 3D lengkap.
- **Animasi siap pakai**: efek gerak siap diterapkan, seperti masuk dari kiri, muncul dengan zoom, Ken Burns (zoom perlahan), berdenyut, berputar, berayun, memantul, serta muncul dan menghilang.
- **Pemotongan**: memotong tepi video dari kiri, atas, kanan, dan bawah. Kontrol hanya menyembunyikan tepi; ukuran proyek tetap sama. Agar video benar-benar berukuran hasil pemotongan, klik **Terapkan pemotongan ke video**: proyek akan berukuran area yang dipotong, dalam piksel video asli (rekaman 1920×1080 tanpa 25% dari kiri menjadi 1440×1080), area yang dipotong mengisi bingkai, dan ekspor keluar dengan dimensi tersebut. Teks dan klip lain mengikuti. Klip tidak boleh diputar atau memiliki keyframe posisi atau skala. Ctrl+Z membatalkan.
- **Campuran**: mode campuran dengan lapisan lain, seperti Kalikan, Layar, Timpa, Cahaya lembut, Tambah, Gelapkan, Cerahkan, dan Selisih. Tepat di bawahnya, **Track Matte** menggunakan trek lain sebagai sumber matte (masker) klip, untuk isian teks, pengungkapan logo, transisi luma, dan efek berlapis: pilih di **Pilih trek** trek yang berfungsi sebagai masker (video, gambar, teks, atau subtitel) dan di **Susun menggunakan** modenya, **Alpha Matte** (tampil di tempat trek menutupi, menurut transparansi) atau **Luma Matte** (tampil di tempat trek terang; yang gelap menghilang); **Balik** menampilkan klip di tempat trek tidak menutupi. Selama sebuah klip menggunakan trek sebagai masker, trek itu tidak tampil sendiri, dan tanpa klip trek sumber pada momen itu, masker kosong.
- **Fade**: **Pudar masuk** dan **Pudar keluar**, 0 sampai 10 detik, agar klip muncul dan menghilang dengan halus.
- **Kecepatan**: kecepatan prasetel atau kecepatan lain. Di bawah 1×, opsi **Gerak lambat yang dihaluskan** mencampur bingkai berdekatan untuk mengurangi lompatan. **Putar mundur** menampilkan klip dari akhir ke awal, dengan audio tertaut juga dibalik (juga di menu konteks klip; klip mendapat simbol ◀ di garis waktu). Tidak berlaku untuk bingkai beku. Saat diputar mundur, program mendekode bagian sebelumnya dalam blok dan memakai hingga 192 MB memori per video; untuk video panjang, gunakan proxy agar pemutaran lebih lancar.
  - **Gerak lambat dengan interpolasi (aliran optik)**: di bawah 1×, membuat bingkai perantara yang mengikuti gerakan, sehingga lebih halus daripada sekadar campuran. Tidak memerlukan model, tetapi membuat pemutaran dan ekspor lebih lambat.
  - **Kurva**: kurva kecepatan (speed ramping). Pilih **Montase**, **Pahlawan**, **Peluru**, **Lompat**, **Percepat**, atau **Perlambat** agar klip mempercepat dan memperlambat di dalamnya, tanpa mengubah durasi atau bagian video yang digunakan. **Konstan (tanpa kurva)** kembali ke normal. Untuk gerak lambat yang mempercepat dan memperlambat dengan halus (Time Warp), pilih **Lambat di tengah**, **Mempercepat di akhir**, atau **Denyut**, atau centang **Time Warp: haluskan kurva** pada kurva mana pun; grafik di bawahnya adalah editor kurva: sumbu horizontal adalah waktu klip dan sumbu vertikal adalah kecepatan (dari 0,1× sampai 10×, dengan garis putus-putus di 1×). Seret sebuah titik untuk mengubah momen dan kecepatannya; klik dua kali di tempat kosong untuk membuat titik dan klik dua kali pada sebuah titik (atau pilih lalu gunakan Delete) untuk menghapusnya, dengan selalu menyisakan paling sedikit dua titik. Dengan keyboard, Tab berpindah dari satu titik ke titik lain dan tombol panah menggerakkan titik yang dipilih (dengan Shift, dalam langkah lebih besar). Teks di bawah grafik menampilkan titik yang dipilih dalam angka, dan satu seretan penuh dihitung sebagai satu Batalkan. Durasi klip di garis waktu tidak berubah. Dengan kurva, audio klip mengikuti kecepatan (menjadi lebih tinggi saat mempercepat dan lebih rendah saat memperlambat; opsi mempertahankan nada tidak berlaku dengan kurva). Saat klip dibagi atau dipangkas, setiap bagian tetap memiliki potongan kurva yang tepat, tanpa mengubah apa yang tampil pada tiap momen; **Gabungkan potongan** menyatukan kembali bagian dari kurva yang sama.
  - **Buram gerak**: jejak gerak ketika posisi, skala, atau rotasi dianimasikan dengan keyframe. Pada 100%, jejak mencakup interval satu bingkai penuh.
- **Bekukan bingkai**, **Ulangi potongan**, **Isi bingkai**, **Putar 90°**, dan **Cerminkan horizontal dan vertikal**.
- **Transisi masuk**: menerapkan transisi antara klip ini dan klip sebelumnya di trek yang sama. Agar bisa digunakan, kedua klip harus bersebelahan. Anda memilih transisi dan **Durasi transisi**. Jika tidak ada klip bersebelahan sebelumnya (gambar, stiker, atau teks yang berdiri sendiri), transisi menjadi transisi masuk: dimulai di awal klip dan memunculkannya di atas trek di bawahnya.

- **Pelacakan kamera**: pilih **Kepala** atau **Badan**, dan kamera virtual akan mengikuti bagian tubuh orang tersebut. Atur:
  - **Potongan otomatis (zoom)**: memperbesar gambar ke target.
  - **Ikuti gerakannya**: seberapa jauh kamera mengikuti target (pada 0%, kamera tetap di tengah).
  - **Goyang**: getaran kamera di sekitar target.
  - **Latar belakang buram**: memburamkan semua yang bukan orang tersebut.

  Pelacakan menggunakan model pemotongan orang yang sama dengan tab **AI Lokal** (pasang di **Model AI**, jika belum ada). Tanpa model atau tanpa orang di bingkai, kamera tetap di tengah dan latar belakang tidak diburamkan. Efek ini juga muncul di daftar efek yang diterapkan pada tab **Efek**.
- **Retusai**: retusan wajah orang, bingkai demi bingkai. Klik **Kecantikan**, **Rias**, atau **Buramkan wajah** untuk menambahkan efek ke klip; penyesuaiannya muncul tepat di bawahnya.
  - **Buramkan wajah**: menemukan wajah di setiap bingkai dan menyembunyikannya dengan **Buram**, **Pikselasi**, atau **Bilah hitam**. Sesuaikan **Intensitas** dan **Ukuran area**. Berfungsi dengan satu wajah per bingkai.
  - **Kecantikan**: **Kulit · haluskan** dan **Kulit · cerahkan**, **Baris ekspresi** dan **Kantung mata** (menghaluskan area ini), serta penyesuaian bentuk: **Wajah · ramping**, **Mata · perbesar**, **Hidung · ramping**, **Mulut · ukuran**, dan **Alis · naikkan** (nilai negatif melakukan kebalikannya).
  - **Rias**: pilih **Look** siap pakai (Alami, Glamor, Malam, atau Merah muda) atau **Tidak ada**, dan sesuaikan setiap item: **Bulu mata**, **Bayangan mata**, **Delineador**, **Alis**, **Lipstik**, **Blush**, **Garis tepi**, **Sorotan**, **Warna mata**, dan **Bintik-bintik**. Bayangan, alis, lipstik, blush, dan iris memiliki warna sendiri. Item dengan nilai di atas 0% menggunakan nilai dan warnanya sendiri; dengan 0%, berlaku apa yang ditetapkan look.
  - **Aksesori wajah**: pilih sebuah aksesori di galeri dan sesuaikan **Skala**, **Geser horizontal**, **Geser vertikal**, **Putar**, dan **Opasitas**. Dengan **Ikuti kemiringan kepala** aktif, aksesori ikut berputar bersama wajah. Efeknya 2D (posisi, ukuran, dan putaran pada bidang) dan memakai wajah terbesar di bingkai; tanpa wajah, tidak ada yang muncul.

  Retusan menggunakan model **Face Mesh V2**, yang menemukan 478 titik wajah. Pasang di **Alat › Model AI Lokal › Unduh model…** (sekitar 5 MB). Jika model pemotongan orang terpasang, model itu membantu menemukan kepala di bingkai. Tanpa model Face Mesh atau tanpa wajah yang terlihat, bingkai tetap seperti semula. Retusan bekerja paling baik jika wajah menghadap ke depan dan memenuhi sebagian besar gambar.

Transisi yang tersedia adalah: Potongan langsung, Larut, Gelap lalu terang (fade), Zoom, Geser (ke kiri, kanan, atas, dan bawah), Dorong (ke kiri dan kanan), Tirai (ke kiri, kanan, atas, dan bawah), Lingkaran, Belah ketupat, Jam, dan Tirai.

### Efek

![Efek video per kategori di pustaka dan tab Efek pada properti.](imagens/en/efeitos.jpg)

Tab **Efek** memiliki dua bagian. Di atas, kisi dengan satu miniatur setiap efek, yang menampilkan hasilnya pada bingkai video nyata: klik salah satunya untuk menambahkan efek ke klip. Di bawah, daftar **Efek diterapkan**, sesuai urutan pemrosesan efek. Setiap efek di daftar memiliki penggeser untuk penyesuaian, serta tombol **Pindahkan ke atas**, **Pindahkan ke bawah** dan **Hapus efek**. Panah di sebelah kiri nama menampilkan atau menyembunyikan penyesuaian. Klik ganda pada penggeser untuk kembali ke nilai default. Pada penyesuaian warna, pita berwarna di bawah kontrol menunjukkan efek dari nilainya (misalnya, biru ke oranye pada suhu).

Efek visual yang tersedia:

- **Kabur**, **Ketajaman**, **Vignette**, **Hitam dan putih**, **Sepia**, **Negatif**, **Piksel**, **Butiran**, **Posterisasi** dan **Cahaya lembut**.
- **Chroma key**: menghapus latar belakang hijau, biru, atau warna lain yang dipilih. Memiliki toleransi, kehalusan transisi, penghalusan tepi, penghapusan pantulan warna, dan pilihan untuk membuat latar belakang transparan atau berwarna solid.
- **Perhalus tepi**: memperkecil atau memperluas tepi transparansi, menghaluskan dan membersihkan warna tepi. Gunakan setelah chroma key atau masker.
- **Bingkai ulang 360°**: mengubah video 360° (equirektangular, dengan lebar dua kali tingginya) menjadi tampilan biasa. Atur **Arah**, **Kemiringan**, **Putaran** dan **Bidang pandang**, lalu pilih **Rasio tampilan** (16:9, 9:16, 1:1, 4:3 atau 4:5). Buat keyframe pada nilai-nilai ini agar kamera virtual bergerak melalui video.
- **Koreksi lensa**: memperbaiki kelengkungan garis lurus yang disebabkan lensa sudut lebar dan kamera aksi (nilai negatif) atau telefoto (nilai positif). **Zoom untuk menyembunyikan tepi** memperbesar gambar untuk menghilangkan sudut kosong.
- **Pengurangan noise video**: menghaluskan butiran rekaman dalam kondisi minim cahaya. **Pertahankan detail** menjaga lebih banyak tekstur.
- **Keluarga efek siap pakai:** di galeri pustaka, efek baru dibagi dalam delapan keluarga: **Warna dan gambar**, **Sinematik**, **Pencahayaan**, **Distorsi dan glitch**, **Partikel dan suasana**, **Gerakan dan kamera**, **Komposisi**, dan **Transformasi visual**. Setiap keluarga memiliki preset; saat menerapkan salah satunya, penyesuaiannya muncul di daftar **Efek diterapkan** dan dapat diubah.
- **Warna dan gambar:** **Duotone** (dua warna, satu di bayangan dan satu di sorotan), **Isolasi warna** (hanya satu warna yang tetap berwarna), **Tilt-shift** (satu pita tajam dan sisanya buram, seperti pada miniatur), dan **Fokus lembut**.
- **Efek dengan gaya** (masing-masing memiliki pemilih gaya dan penyesuaian): **Sinema** (butiran film, film terbakar, anamorfik, bokeh, aberasi kromatik), **Pencahayaan** (sinar, sapuan cahaya, kilatan, denyut), **Sinyal digital** (derau, interferensi, layar tabung, data rusak), **Suasana** (debu, kabut, asap, percikan, bara, glitter, daun), **Kamera** (buram gerak dan zoom, dolly zoom, kamera genggam, jejak, garis kecepatan), **Komposisi** (sudut membulat, pantulan air, bingkai ganda), dan **Gaya artistik** (kartun, sketsa, komik, kontur neon, siluet, kamera termal, hologram, sinar-X, cat air, lukisan minyak).
- Efek dengan pengacakan (butiran, percikan, derau, dan lainnya) memiliki penyesuaian **Seed (mengubah pengacakan)**: dengan seed yang sama, hasilnya sama di monitor dan di ekspor, dan seed lain mengubah pengacakan. Efek ini beranimasi sendiri mengikuti waktu klip.
- **Visualisasi audio**: batang (normal atau cermin) atau gelombang yang bergerak mengikuti suara musik. Saat menambahkan, pilih musik dari pustaka; musik harus ada di garis waktu. Atur jumlah batang, tinggi, warna, dan opasitas. Gunakan pada klip video atau gambar (misalnya, latar belakang).

Di tab **Efek** dan **Warna**, opsi **Bandingkan sebelum/sesudah di monitor** menampilkan, di sebelah kiri garis pada monitor, video tanpa efek dan tanpa koreksi warna, untuk perbandingan. Seret pegangan garis ke kanan atau kiri untuk mengubah pembagiannya.

**Menganimasikan penyesuaian efek:** di samping setiap penggeser efek visual ada tombol ◇ (keyframe). Letakkan kursor di momen yang diinginkan lalu klik: penyesuaian mulai dianimasikan dan tombol menjadi ◆ di tempat ada keyframe. Sejak itu, menggerakkan penggeser di momen lain membuat atau memperbarui keyframe di sana, dan program mengubah nilai secara bertahap di antaranya (sebelum keyframe pertama dan setelah yang terakhir berlaku nilai keyframe terdekat). Dengan penyesuaian teranimasi, muncul juga tombol ◀ dan ▶ (menuju keyframe sebelumnya atau berikutnya), dan ✕ (menghapus seluruh animasi penyesuaian, mempertahankan nilai pada momen saat ini). Mengklik ◆ menghapus keyframe di momen itu. Keyframe tampil sebagai belah ketupat di dasar klip pada garis waktu dan ikut bergerak bersama klip saat Anda memindahkannya. Saat klip dibagi, setiap bagian memiliki animasi yang tepat; saat awal dipangkas, animasi mengikuti isi; mengubah kecepatan tidak mengubah waktu keyframe. Hanya penggeser efek visual yang dapat dianimasikan (bukan pemilih gaya, warna, kurva, maupun efek audio). Berkas yang disimpan dengan animasi efek dan dibuka di versi program yang lebih lama hanya kehilangan animasi itu.

Kartu opsi yang sudah diterapkan pada klip tampil dengan tepi yang disorot. Klik ganda pada kartu yang sudah diterapkan akan membatalkan opsinya: menghapus efek atau, pada preset warna, penyesuaian yang dibuatnya (selama Anda belum mengubahnya).

### Warna

![Panel Warna dengan penyesuaian klip yang dipilih.](imagens/en/cor.jpg)

Tab **Warna** dimulai dari **Preset**: Hitam dan putih, Noir, Sinema, Cerah, Hangat, Dingin, Pudar, Retro, dan Terang dan lapang. Klik sebuah miniatur, yang menampilkan gaya tersebut pada bingkai video nyata, untuk menerapkan gaya ke klip. Preset masuk ke daftar koreksi yang diterapkan sebagai penyesuaian biasa, yang dapat Anda ubah atau hapus; **Batalkan** (Ctrl+Z) membatalkan semuanya sekaligus.

Di bawah, pada **Alat warna** (dan pada bagian **Warna** di pustaka), terdapat alat koreksi warna:

- **Penyesuaian warna**: eksposur, kecerahan, kontras, saturasi, suhu, tint (hijau atau magenta), rona, bayangan, dan sorotan.
- **Keseimbangan putih**: tunjukkan warna yang seharusnya abu-abu netral, dan program akan mengoreksi dominannya.
- **Kurva**: kurva tonal untuk seluruh video dan per kanal (merah, hijau, dan biru).
- **Roda warna**: penyesuaian terpisah untuk bayangan, nada tengah, dan sorotan.
- **LUT 3D (.cube)**: menerapkan tabel warna format .cube, yang sering dipakai untuk memberi gaya pada video. Pilih intensitasnya dengan penggeser.
- **HSL**: menyesuaikan rona, saturasi, dan luminansi setiap rentang warna (merah, oranye, kuning, hijau, sian, biru, ungu, dan magenta) tanpa mengubah yang lain, misalnya hanya biru langit. Abu-abu, hitam, dan putih tidak berubah.
- **HDR**: tampilan HDR, yang memulihkan bayangan dan sorotan serta memperkuat detail. Memiliki intensitas, bayangan, sorotan, detail, dan kecerahan warna.
- **Penglihatan malam**: memperbaiki video yang direkam pada malam hari. Pada **Gelap**, mencerahkan bayangan dan memulihkan detail tanpa membuat cahaya terlalu terang; pada **Terang**, mengurangi derau dan mengendalikan papan nama dan lampu jalan yang sangat terang. Memiliki jenis adegan, intensitas, kurangi derau, dan lindungi sorotan.
- **Koreksi warna otomatis** dan **Palet warna**: di tab **AI Lokal**, pada bagian **Warna**, tombol **Koreksi warna otomatis** menganalisis beberapa bingkai klip dan menambahkan efek **Penyesuaian warna** dengan eksposur, kontras, dominasi warna, dan saturasi yang sudah disesuaikan (tanpa model AI, hanya di komputer ini); jika warna sudah seimbang, tidak ada yang diubah. Di bawahnya, **Palet warna** (Hitam dan putih, Sinema, Hangat, Dingin, dan lainnya) menerapkan sebuah gaya dengan satu klik. Nilainya tetap dapat diedit di tab **Warna**, dan **Batalkan** (Ctrl+Z) membatalkan semuanya.
- **Cocokkan warna**: menyamakan warna dan kontras sebuah klip dengan klip lain. Pilih klip dan gunakan **Cocokkan warna dengan klip sebelumnya** di tab **AI Lokal**: program membandingkan tiga bingkai dari setiap klip dan membuat efeknya, dengan gain dan offset per kanal. Atur **Intensitas** untuk mendapatkan titik tengah.


![Tab AI Lokal, bagian Warna: Koreksi warna otomatis, palet warna sekali klik, dan Cocokkan warna dengan klip sebelumnya.](imagens/en/ia-local-cor.jpg)

### Masker, pelacakan, dan stabilisasi

![Tab Komposisi, dengan masker, pelacakan gerakan, dan stabilisasi.](imagens/en/mascaras.jpg)

Fitur ini ada di tab **Komposisi**. Fitur ini berfungsi untuk video, gambar, teks, dan elemen grafis.

- **Masker**: buat bentuk dengan **+ Persegi panjang**, **+ Elips** atau **+ Bebas** (titik, dengan Ctrl+klik di monitor). Masker memotong bagian klip yang tampil. Anda dapat menjumlahkan, mengurangi, atau mengambil irisan masker, membalik masker, dan menghaluskan kontur.
- **Kuas pintar**: di **+ Kuas pintar**, gerakkan kuas di atas objek apa pun di monitor (seseorang, topi, mobil) dan AI langsung menggambar masker objek itu. Klik atau seret untuk menyertakan; **Alt+klik** atau klik kanan mengecualikan bagian yang terlewat. **Enter** (atau **Terima**, di bilah di atas monitor) membuat masker, **Esc** membatalkan, dan **Backspace** membatalkan titik terakhir. Masker yang dibuat adalah masker bebas biasa: atur titik, penghalusan, pembalikan, dan bentuk kunci seperti pada masker lain. Bingkai yang dipakai adalah bingkai di kursor, dan memindahkan kursor membatalkan kuas. Jika model pemilihan pintar (SAM 2, sekitar 190 MB) belum terpasang, bagian itu sendiri menampilkan tombol **Pasang model pemilihan pintar**. Semuanya berjalan di komputer ini.
- **Ikuti objek di video**: dengan masker bebas dipilih, di **Ikuti objek di video** pilih **Arah** (dari kursor sampai akhir, sampai awal, atau seluruh klip) dan **Mode** (Cepat, Seimbang, atau Presisi) lalu klik **Ikuti objek**. Masker mengikuti objek dan mendapat bentuk kunci. Untuk memperbaiki, sesuaikan bentuknya pada satu bingkai dan ikuti lagi dari sana. Dengan kartu grafis memerlukan sekitar 0,2 dtk per bingkai yang diproses; dengan prosesor, sekitar 2 dtk. Pelacakan menampilkan perkiraan waktu sebelum mulai dan berhenti sendiri pada pergantian adegan (masker tidak diubah setelah itu). Jika objek menghilang pada pergantian adegan, pelacakan berhenti di sana; **Lanjutkan di adegan berikutnya** membawa kursor ke bingkai pertama adegan berikutnya dan mengaktifkan kuas pintar, dengan satu titik di tempat objek tadi berada, agar Anda menandai objek lagi dan melacak dari sana. Perkiraan waktu menyesuaikan dengan waktu yang diukur pada pelacakan terakhir, tidak termasuk pemuatan model.
- **Gunakan objek**: dengan masker dipilih, tombol **Warna hanya pada objek**, **Buramkan latar belakang**, **Latar belakang hitam-putih**, dan **Isolasi objek** menggabungkan masker (opsi Balik dan Masker warna) dengan sebuah efek dalam satu pengeditan, dan masker yang dilacak tetap berlaku sepanjang video. Efek klip kini hanya berlaku di dalam (atau hanya di luar) masker. Tiga tombol lagi: **Koreksi warna objek** menganalisis hanya piksel objek (mengikuti masker beranimasi) dan menerapkan koreksi warna padanya, dengan satu klik; **Objek di lapisan sendiri** menyalin objek ke trek baru di atas klip, untuk memindahkan, memutar, memperbesar, atau menerapkan efek padanya tanpa menyentuh latar belakang; dan **Hapus objek** mengisi area masker, di semua bingkai klip, dengan latar belakang yang kemungkinan ada di belakangnya (model MI-GAN, dipasang lewat tombol yang muncul di tempat itu juga; berjalan di kartu grafis, sekitar 0,04 dtk per bingkai (di prosesor, sekitar 0,5 dtk), dan perkiraan waktu muncul sebelum mulai; jika pelacakan masker berakhir sebelum klip selesai, program memberi tahu. Model LaMa, yang lebih lambat dan hanya di prosesor, tetap diterima jika sudah terpasang). Video baru menggantikan video klip, tanpa masker, dan **Batalkan** mengembalikan yang asli.
- **Masker warna (hanya efek)**: jika dicentang, masker tidak memotong klip; masker membatasi koreksi warna dan efek hanya pada areanya (misalnya, mencerahkan hanya wajah atau mengaburkan hanya sebuah papan). Tepi masker yang dihaluskan membuat transisinya.
- **Bentuk kunci**: dengan tombol **◇ Bentuk kunci**, masker berubah bentuk seiring waktu.
- **Pelacakan gerakan**: tandai sebuah objek di monitor, klik **Lacak**, dan program akan mengikuti objek tersebut. Klip lain kemudian dapat mengikuti gerakannya dengan opsi **Ikuti**. Gunakan **Lepaskan** untuk mematikannya.
- **Tambatkan ke wajah**: dengan teks, gambar, bentuk, atau stiker dipilih (di trek di atas video yang berisi orang), pilih videonya, **titik wajah** (tengah mata, mata kiri atau kanan, hidung, mulut, dahi, dagu, atau pipi; kiri dan kanan seperti yang Anda lihat di layar) dan klik **Tambatkan**. Program mengukur wajah sekali, di komputer Anda, dan elemen itu mulai mengikuti titik tersebut. Atur **Offset X** dan **Y**, **Penghalusan**, dan centang **Ikuti skala wajah** serta **Ikuti kemiringan kepala** jika mau. Baris status menampilkan **Wajah ditemukan** atau **Tidak ada wajah pada frame ini**: tanpa wajah, elemen tetap 0,5 dtk di posisi terakhir lalu menghilang, dan muncul lagi saat wajah kembali. Hanya wajah utama di bingkai yang diikuti. **Ulangi analisis** mengukur lagi, **Lepaskan** mematikan, dan **Hapus analisis** juga menghapus ukuran dari video. Ini menggunakan model titik wajah (yang sama dengan **Video › Retusai**); tanpanya, tombol **Pasang model titik wajah** muncul di tab itu sendiri. Tidak ada yang dikirim ke cloud.
- **Stabilisasi**: **Analisis dan stabilkan** mengukur gerakan kamera dan mengompensasi getaran. Atur **Kehalusan** dan **Perbesaran** gambar. Gunakan **Hapus stabilisasi** untuk membatalkan.


![Kuas pintar di monitor: kontur objek muncul seketika, dengan bilah Batalkan titik, Terima, dan Batal di luar video.](imagens/en/mascaras-pincel.jpg)

![Tab Komposisi: Gunakan objek (Warna hanya pada objek, Buramkan latar belakang, Latar belakang hitam-putih, Isolasi objek) dan Ikuti objek di video, dengan arah, mode, dan perkiraan waktu.](imagens/en/mascaras-acompanhar.jpg)

![Tab Komposisi, bagian Masker: **+ Kuas pintar**, **+ Persegi panjang**, **+ Elips**, dan **+ Bebas**, masker di daftar, dan tombol untuk mengedit, membuat bentuk kunci, dan menghapus.](imagens/en/mascaras-formas.jpg)

![Tab Komposisi: kombinasi, ikuti, balik, masker warna (hanya efek), kontur lembut, haluskan tepi, kecilkan/perbesar, dan opasitas.](imagens/en/mascaras-ajustes.jpg)

![Tab Komposisi: Pelacakan gerakan, Ikuti gerakan, dan Stabilisasi.](imagens/en/rastreamento.jpg)

### Elemen grafis dan bentuk

![Bagian Elemen Grafis di pustaka, dengan bentuk dan stiker.](imagens/en/graficos.jpg)

Di bagian **Elemen Grafis** pada pustaka, klik ganda sebuah bentuk untuk menyisipkannya di kursor. Bentuk yang tersedia: Persegi panjang, Persegi panjang membulat, Lingkaran, Garis, Panah, Bintang, Heksagon, Balon ucapan, dan Hati. Anda dapat mengatur isian dan warna kontur di tab **Komposisi**.

Anda juga dapat mengimpor grafik vektor dengan tombol **Impor SVG…**.

Di **Stiker** ada 14 gambar milik program (bintang, hati, api, petir, mahkota kecil, kacamata hati, bibir, balon ucapan dan balon pikiran, panah, tanda seru, kilau, awan, dan air mata). Klik sebuah stiker untuk menyisipkannya di kursor selama 4 detik (stiker juga masuk ke pustaka, pada kategori Stiker) dan gunakan **Tambatkan ke wajah atau pelacakan…** untuk membuka tab **Komposisi** dengan stiker itu dipilih dan menambatkannya ke titik wajah atau ke pelacakan.

Di **Stiker** (paket) muncul stiker dari paket yang terpasang. Program sudah menyertakan paket **Dasar**, dengan 96 stiker: penggunaan umum (panah, lingkaran sorot, benar dan salah, balon ucapan, hati, bintang, emoji, tombol Berlangganan dan Suka, lencana seperti Baru dan Penawaran, dan lainnya), bentuk geometris (lingkaran, persegi, persegi panjang, segitiga, belah ketupat, segi lima, dan heksagon), penanda peta dengan puncak persegi, bulat, heksagonal, belah ketupat, bintang, hati, atau segitiga, serta penanda titik minat kota (bandara, halte bus, kereta dan MRT, rumah sakit, polisi, pemadam kebakaran, sekolah, museum, taman, restoran, hotel, dan lainnya). Paket ini tidak dapat dihapus, tetapi dapat diekspor. Klik salah satunya untuk menyisipkannya di kursor selama 3 detik, dengan 40% ukuran (atur di tab Video), pada trek gambar bebas (atau pada trek baru bernama Stiker). Gambar juga masuk ke pustaka, pada kategori Stiker.

### Teks dan subtitel

![Bagian Teks di pustaka dan tab Teks dari judul yang dipilih.](imagens/en/textos.jpg)

### Menyisipkan teks

Di bagian **Teks** pada pustaka, klik ganda sebuah templat untuk menyisipkannya di kursor:

- **Teks biasa**: teks tebal dengan bayangan lembut.
- **Judul**: judul besar di tengah, dengan animasi zoom masuk.
- **Lower third**: nama dan jabatan di pojok kiri bawah, dengan kotak dan bilah sorot.
- **Kredit bergulir**: daftar kredit yang naik melintasi layar selama klip.
- **Subtitel**: subtitel pada trek subtitel, dengan kotak gelap di bagian bawah bingkai.

Pilih teks di garis waktu untuk mengeditnya. Tab **Teks** pada properti memiliki:

- **Konten**: teksnya. Tekan Enter untuk membuat baris baru.
- **Font**: font Windows atau font yang ditambahkan ke program dengan **+ Font** (file .ttf atau .otf).
- **Tebal**, **Miring** dan **Garis bawah**.
- **Warna** teks, kontur, kotak latar, dan bayangan. Gunakan format #RRGGBB atau #AARRGGBB untuk menentukan warna.
- **Perataan** dan **Titik jangkar**.
- **Animasi masuk** dan **Animasi keluar**: misalnya, memudar, meluncur, atau zoom.

Posisi, skala, rotasi, dan opasitas teks ada di tab **Video**.

Untuk memakai ulang teks siap pakai (gaya, animasi, dan durasi), pilih teks lalu gunakan **Simpan teks yang dipilih sebagai judul…** di bagian Teks (atau di menu konteks klip). Teks akan muncul di **Judul tersimpan**; pilih, lalu klik **Sisipkan judul tersimpan** untuk meletakkannya di kursor. Judul dari paket yang terpasang muncul di daftar yang sama.

### Subtitel

Subtitel adalah teks dengan waktu tampil, yang diatur pada trek subtitel. Untuk bekerja dengannya:

- **Alat › Impor subtitel (SRT/VTT)…**: membawa file subtitel yang sudah jadi (SRT, VTT, atau ASS/SSA). Subtitel yang diimpor dan yang dibuat oleh AI masuk ke trek subtitel tersendiri, yang Anda kelola, beri gaya, ratakan, dan ekspor secara terpisah.
- **Alat › Ekspor subtitel (SRT/VTT)…**: menyimpan subtitel proyek sebagai file SRT, VTT, atau ASS; pada ekspor video, file subtitel di sampingnya juga dapat berupa SubStation Alpha (.ass).
- **Alat › Editor subtitel**: membuka jendela untuk melihat dan mengedit semua subtitel. Anda dapat menambah, menghapus, dan mengedit teks serta waktunya, pergi ke subtitel tertentu, dan menggeser semuanya sekaligus, dalam detik.
- **Buat subtitel**: membuat subtitel secara otomatis dari ucapan. Lihat bagian Kecerdasan buatan.

Saat mengekspor video, Anda dapat memilih antara menyimpan file subtitel di samping video atau menggambar subtitel langsung di video (subtitel terbakar).

## Audio

### Mixer audio

Buka mixer di **Alat › Mixer audio** atau dengan tombol pada bilah alat. Mixer menampilkan satu kolom untuk setiap trek audio, dengan:

- **Volume** (fader) dan **panorama** (kiri dan kanan). Klik ganda pada fader atau panorama untuk kembali ke default.
- **M** (bisu): membisukan trek.
- **S** (solo): hanya membiarkan trek yang di-solo yang diputar.
- Meteran level, yang bergerak selama pemutaran.

### Tab Audio klip

![Tab Audio klip, dengan bentuk gelombang, volume, dan normalisasi.](imagens/en/aba-audio.jpg)

Pilih klip audio, atau video yang memiliki suara, lalu gunakan tab **Audio**:

- **Bentuk gelombang**: di bagian atas tab tampil audio klip, dengan kursor garis waktu berwarna merah. Klik atau seret di atasnya untuk pindah ke bagian lain dari audio; kursor garis waktu dan monitor ikut mengikuti.
- **Volume**: 100% adalah volume asli. Dengan tombol ◇, Anda membuat keyframe volume. Dengan begitu, musik dapat dikecilkan saat ada narasi, misalnya.
- **Pudar masuk** dan **Pudar keluar**: fade 0 sampai 10 detik, agar suara mulai dan berakhir dengan halus.
- **Normalisasi loudness**: menyesuaikan volume ke target loudness (standar EBU R128), tanpa melewati puncak yang aman. Pilih **Target loudness** sebelum menerapkan.
- **Hapus kesunyian**: memotong bagian senyap dari klip. Sesuaikan **Ambang**, di bawahnya suara dianggap sebagai kesunyian, dan **Durasi minimum** kesunyian.
- **Ketukan**: dengan musik dipilih, **Tandai ketukan** membuat penanda di setiap ketukan dan **Potong video pada ketukan** membagi klip video dan gambar yang diputar bersama musik itu di setiap ketukan (untuk montase yang mengikuti irama). Sesuaikan **Sensitivitas**: semakin tinggi, semakin banyak ketukan yang ditemukan.
- **Redam di bawah ucapan**: dengan musik dipilih, klik **Redam di bawah ucapan** dan program akan menurunkan volume musik pada bagian yang ada ucapan di trek lain (narasi, wawancara). Pilih **Pengurangan** (default −12 dB) dan **Transisi** (durasi turun dan naik). Hasilnya berupa keyframe volume, yang dapat Anda sesuaikan; **Hapus peredaman** menghapus animasi ini. Jika model deteksi ucapan sudah terpasang, deteksinya lebih akurat; tanpanya, program menggunakan tingkat suara.
- **Sinkronkan menurut audio**: jika Anda merekam momen yang sama dengan dua kamera atau perekam suara, pilih kedua klip dan klik **Sinkronkan**. Program akan menyelaraskan kedua suara. Klip di trek paling atas tetap diam, dan yang lain dipindahkan.
- **Pertahankan nada pada kecepatan**: saat klip dipercepat atau diperlambat, suara tetap memiliki nada yang alami.

### Efek audio

![Efek audio di tab Audio, di bawah peredaman dan sinkronisasi.](imagens/en/efeitos-audio.jpg)

Di tab yang sama, pada **Tambah efek audio**, tersedia efek-efek berikut:

- **Ekualiser**: bass, mid, dan treble, dengan pemotongan bass.
- **Kompresor**: mendekatkan bagian yang keras dengan yang lemah, dengan ambang, rasio, attack, release, dan gain kompensasi.
- **Pengurangan derau**: mengurangi desis dan derau konstan, seperti kipas angin atau AC. Memiliki intensitas dan sensitivitas.
- **Gema**: pengulangan suara dengan jeda.
- **Reverb**: mensimulasikan suara di dalam sebuah ruangan.
- **Telepon / radio**: suara telepon atau radio lama.
- **Distorsi**: saturasi suara.
- **Ubah suara**: suara siap pakai (**Rendah**, **Tinggi**, **Bajing**, **Monster** dan **Robot**) atau, pada **Kustom**, **Nada** dalam semiton dan intensitas **Robot**. Kecepatan tidak berubah.

Efek diterapkan sesuai urutan yang ditampilkan di daftar **Efek audio diterapkan**.

## Kecerdasan buatan

![Tab AI Lokal pada properti, dengan Latar belakang dan orang, Adegan, dan Warna.](imagens/en/ia.jpg)

Fitur kecerdasan buatan yang dijelaskan di bagian ini berjalan sepenuhnya di komputer Anda. Tidak ada video, audio, gambar, atau teks yang dikirim ke internet. AI di cloud adalah fitur terpisah, opsional, dan nonaktif secara default: lihat **Pusat AI (AI di cloud)**, topik berikutnya.

Fitur-fitur ini berada di tab **AI Lokal** pada properti, saat Anda memilih klip di garis waktu. Model lokal dikelola di **Alat › Model AI Lokal**. Tab **AI Jarak Jauh** (panel Properti, di sebelah kanan) adalah untuk AI jarak jauh: pilih model dari penyedia yang diaktifkan (yang sudah memiliki kunci), gunakan klip yang dipilih di garis waktu (seluruh berkas) dan media di tab Pustaka sebagai masukan, lalu kirim. Pengiriman meminta persetujuan Anda dan juga muncul di Pusat AI Jarak Jauh dan Cloud (Tugas, Riwayat konsumsi, Pustaka). Hasilnya ditinjau di dalam monitor editor, dengan **Tinjau di monitor**, dan **Sisipkan ke lini masa** membawanya ke proyek.

### Model yang diperlukan

Setiap fitur menggunakan model AI. Model **Hapus latar** sudah termasuk di aplikasi. Model lainnya perlu dipasang, sekali saja, melalui alat **Unduh model AI**. Saat model sebuah fitur belum terpasang, tombolnya nonaktif dan muncul pesan "Tidak tersedia — pasang model di Alat › Model AI.".

![Jendela Unduh model AI dengan model opsional.](imagens/en/modelos-ia.jpg)

| Fitur | Model | Perlu dipasang | Diproses di |
|---|---|---|---|
| Hapus latar | MODNet | Tidak, sudah termasuk di aplikasi | CPU atau GPU |
| Hitung masker di latar belakang | MODNet | Tidak, sudah termasuk di aplikasi | CPU atau GPU |
| Lacak orang | MODNet | Tidak, sudah termasuk di aplikasi | CPU atau GPU |
| Buat subtitel | Whisper large-v3 turbo | Ya, sekitar 550 MB | Hanya CPU |
| Isolasi suara | GTCRN | Ya, sekitar 0,5 MB | Hanya CPU |
| Kurangi derau dengan AI | GTCRN | Ya, sekitar 0,5 MB | Hanya CPU |
| Hapus potongan tanpa ucapan | Silero VAD 5 | Ya, sekitar 2,3 MB | Hanya CPU |
| Deteksi adegan | TransNetV2 | Ya, sekitar 31 MB | CPU atau GPU |
| Tingkatkan gambar | Swin2SR ringan 2× | Ya, sekitar 8 MB | CPU atau GPU |
| Perbesar video 4× (cepat) | Real-ESRGAN umum | Ya, sekitar 2 MB | CPU atau GPU |
| Perbesar video 4× (lengkap) | Real-ESRGAN RRDBNet | Ya, sekitar 64 MB | CPU atau GPU (kartu grafis khusus) |
| Perbesar video 4× (anime) | APISR | Ya, sekitar 6 MB | CPU atau GPU |
| Retusai (kecantikan dan riasan) dan buramkan wajah | Face Mesh V2 | Ya, sekitar 5 MB | Hanya CPU |
| Kuas pintar dan ikuti objek | SAM 2.1 Tiny | Ya, sekitar 181 MB | CPU atau GPU |
| Hapus objek | MI-GAN (LaMa) | Ya, sekitar 27 MB (LaMa: 198 MB) | CPU atau GPU |
| Asisten virtual (jawaban dalam bahasa alami) | Phi-4-mini-instruct | Ya, sekitar 3,2 GB | CPU atau GPU |

Deteksi adegan tetap berfungsi tanpa model TransNetV2, dengan membandingkan gambar dari video. Dalam kasus ini, akurasinya lebih rendah.

Pengenalan ucapan (subtitel) menggunakan Silero VAD untuk menemukan bagian yang berisi ucapan. Saat memasang Whisper, Silero VAD ikut dipasang secara otomatis.

> Model dalam tabel memakan ruang di disk dan juga memori saat digunakan. Whisper, misalnya, membutuhkan sekitar 1,5 GB memori bebas.

### Hapus latar

![Tab Kecerdasan buatan, dengan Hapus latar di bagian atas.](imagens/en/remover-fundo.jpg)

Memisahkan orang dari latar belakang dan membuat latar belakang menjadi transparan, atau menggantinya dengan yang lain. Gunakan di tab **AI Lokal**, dengan **Hapus latar dengan AI**. Gambar di atas tombol menunjukkan hasilnya: orang yang sudah dipotong, di atas pola papan catur yang menandakan transparansi.

- **Latar belakang baru**: pilih **Transparan**, **Warna solid**, **Buram** atau **Gambar atau video dari pustaka**. Pada opsi terakhir, pilih berkas di **Media latar belakang**.
- **Pertahankan**: biarkan orang (latar depan) atau latar belakang, untuk menghapus orang tersebut.
- **Penyesuaian**: ambang masker, penyusutan atau perluasan tepi, penghalusan tepi, dan penghalusan antarbingkai ada di tab **Efek**, pada **Efek diterapkan**. Penghalusan antarbingkai mengurangi getaran tepi dari satu bingkai ke bingkai berikutnya.

Model ini dilatih terutama untuk potret. Pada adegan dengan objek yang mirip orang, model dapat mempertahankan sebagian latar belakang.

Gunakan **Hitung masker di latar belakang** untuk memproses seluruh klip terlebih dahulu. Dengan begitu, pemutaran dan ekspor menjadi lebih cepat. Hasilnya disimpan di cache.

Gunakan **Lacak orang dengan AI** untuk membuat pelacakan orang. Setelah itu, di tab **Komposisi**, Anda dapat mengaitkan teks atau elemen grafis ke orang tersebut.

### Buat subtitel

![Tab AI Lokal, bagian Subtitel otomatis: bahasa ucapan dan tombol Buat subtitel.](imagens/en/ia-local-legendas.jpg)

Membuat subtitel secara otomatis dari ucapan di klip.

1. Pilih klip dan buka tab **AI Lokal**.
2. Di **Bahasa ucapan**, pilih Portugis, Inggris, Spanyol, Prancis, Jerman, atau bahasa otomatis. Daftar sudah berisi bahasa antarmuka yang dipilih.
3. Klik **Buat subtitel dengan AI**.
4. Subtitel muncul di trek subtitel. Tinjau di **Editor subtitel**.

Pengenalan berjalan di prosesor dan memakan waktu sekitar 4 menit untuk video 10 menit. Pantau kemajuannya di bilah progres tab.

### Isolasi suara dan kurangi derau

![Tab AI Lokal, bagian Suara: membisukan audio asli, mengisolasi suara dan mengurangi derau, dengan intensitasnya.](imagens/en/ia-local-isolar-voz.jpg)

- **Isolasi suara dengan AI**: memisahkan suara dari lingkungan. Program membuat dua trek baru, satu berisi suara dan satu berisi lingkungan.
- **Kurangi derau dengan AI**: mengurangi derau latar belakang, dengan **Kekuatan reduksi noise** yang dipilih. Berguna untuk rekaman dengan desis atau dengung.
- **Tingkatkan suara**: menambahkan ke tumpukan klip audio pengurangan derau, ekualiser (pemotongan bass dan kehadiran) dan kompresor, yang sudah dikalibrasi. Kontrol **Kejernihan** dan **Kekayaan** (0 sampai 100) menyesuaikan efek seketika, selama pemutaran. Tidak ada berkas audio yang ditulis ulang, dan efeknya tetap dapat diedit di tab **Efek**; **Hapus peningkatan** menghapus semuanya sekaligus.
- **Skenario siap pakai**: **Vlog luar ruangan** (lebih banyak pengurangan derau dan pemotongan bass, untuk angin dan lalu lintas), **Wawancara grup** (suara lebih merata, tanpa reverb), **Pengisi suara dalam ruangan** (suara penuh dan hangat, dengan reverb pendek) dan **Suara dengan musik latar**. Setiap skenario hanya memilih nilai **Kejernihan**, **Kekayaan**, dan **Penyempurnaan**; setelah itu Anda menyesuaikannya sesuka hati. Pada **Suara dengan musik latar**, program juga mencari ucapan di klip suara (model deteksi ucapan) dan menurunkan musik yang diputar bersamanya, di trek audio lain, pada bagian yang ada ucapan, seperti pada **Redam di bawah ucapan**. Tanpa musik atau tanpa model, hanya suara yang disesuaikan dan program memberi tahu.
- **Kalibrasi dan AI pada skenario**: dengan **Kalibrasi dari audio klip** aktif, program mengukur suara asli (derau latar, gemuruh bass seperti angin dan lalu lintas, nada suara, variasi volume, dan gaung ruangan) dan menyesuaikan **Kejernihan**, **Kekayaan**, dan **Penyempurnaan** dengan ukuran itu, bukan memakai nilai tetap; tanpa ucapan yang jelas, program memakai nilai skenario. Dengan **Kurangi derau dengan AI terlebih dahulu**, audio melewati sekali pengurangan derau dengan AI (GTCRN), pada trek baru (yang asli dibisukan jika kotak Bisukan audio asli dicentang), dan efek waktu nyata diterapkan ke audio baru, tanpa pengurangan derau biasa. Pada **Suara dengan musik latar**, jika musik tercampur dalam jalur yang sama, program memisahkan suara dan lingkungan dengan model yang sama, mengolah suara, dan menurunkan lingkungan pada bagian yang ada ucapan. Ini memerlukan model peningkatan suara; **Batalkan** (Ctrl+Z) membatalkan setiap langkah.
- **Sempurnakan suara**: memberi kehangatan, kecerahan, dan reverb pendek pada suara, juga secara waktu nyata, dengan kontrol **Penyempurnaan** (0 sampai 100) dan tombol **Hapus penyempurnaan**. Pengurangan derau dengan AI (GTCRN) tetap merupakan langkah yang memproses bagian klip dan diterapkan sekali; peningkatan dan penyempurnaan adalah efek waktu nyata.

Operasi ini dilakukan dengan audio klip, sesuai dengan bunyinya di garis waktu. Penanda **Bisukan audio asli** mencegah suara lama terdengar bersamaan dengan yang baru.


![Tab AI Lokal: Suara, Tingkatkan suara (skenario siap pakai, kejernihan dan kekayaan) dan Sempurnakan suara.](imagens/en/ia-local-voz.jpg)

### Hapus potongan tanpa ucapan

Menemukan bagian tanpa ucapan dan menghapusnya dari klip. Gunakan **Jeda minimum** untuk menentukan durasi jeda minimum yang akan dipotong, lalu klik **Hapus potongan tanpa ucapan dengan AI**. Fitur ini memerlukan model Silero VAD yang sudah terpasang; tanpanya, tombol menjadi tidak tersedia. Untuk memotong keheningan tanpa AI, gunakan tab **Audio** (**Hapus kesunyian**).

### Deteksi adegan

Mencari perubahan adegan di video dan membuat penanda di setiap perubahan.

1. Pilih klip dan buka tab **AI Lokal**.
2. Sesuaikan **Sensitivitas** adegan. Semakin tinggi, semakin banyak adegan yang ditemukan.
3. Centang **Pisahkan klip di setiap adegan**, jika ingin klip dipotong di setiap adegan.
4. Klik **Deteksi adegan**.

### Tingkatkan gambar

Memperbesar foto 2× dengan merekonstruksi detailnya. Pilih gambar, buka tab **AI Lokal**, dan klik **Tingkatkan gambar dengan AI**. Jika model belum terpasang, tombol **Pasang model peningkatan** muncul di tab itu sendiri. Klip mulai menggunakan gambar baru. Untuk kembali ke gambar asli, gunakan **Batalkan**. Tanpa model Swin2SR, fitur ini memakai salah satu model pembesaran video yang sudah terpasang (Real-ESRGAN atau APISR): foto hingga 2 megapiksel menjadi 4× lebih besar dan yang lebih besar menjadi 2×.

Memperbesar bagian klip video 4× dengan merekonstruksi detailnya, dan menghasilkan video baru (dengan audio asli) yang mulai dipakai oleh klip; untuk kembali ke yang asli, gunakan **Batalkan**. Pilih klip, buka tab **AI Lokal**, bagian **Perbesar video (4×)**, pilih model, lalu klik **Perbesar video**. Aplikasi menilai komputer Anda (kartu grafis, memori) dan menunjukkan model yang paling sesuai, dengan perkiraan waktu: **Real-ESRGAN cepat** cocok untuk video biasa dan komputer tanpa kartu khusus; **Real-ESRGAN lengkap** memberi kesetiaan terbaik pada video nyata, tetapi memerlukan kartu grafis khusus; **APISR** untuk anime dan kartun. Opsi **Batasi hingga 4K** mengurangi hasil menjadi 3840 × 2160 jika 4× akan melampauinya. Pekerjaan berjalan di komputer ini, bingkai demi bingkai, dan dapat dibatalkan.


![Tab AI Lokal: Perbesar video (4×), dengan rekomendasi model untuk komputer, perkiraan waktu, dan tombol untuk memasang model.](imagens/en/ia-local-ampliar.jpg)

### Membatalkan pemrosesan

Saat fitur AI sedang berjalan, muncul bilah progres. Klik **Batalkan pemrosesan AI** untuk menghentikan.

### Asisten virtual

Menjawab pertanyaan tentang program dan pengeditan video berdasarkan manual ini, dalam bahasa program dan tanpa internet. Buka di **Bantuan › Asisten virtual** (Shift+F1): panel muncul di sebelah kanan editor. Ketik pertanyaan dan tekan Enter (Shift+Enter membuat baris baru); jika belum ada percakapan, panel menyarankan beberapa pertanyaan. Asisten juga terbuka di dalam Pusat AI, dengan tombol **Asisten virtual**.

![Asisten virtual menjawab pertanyaan, dengan bagian manual yang ditunjukkan.](imagens/en/assistente.jpg)

- Selain manual, asisten mengenal **AI editor**: penyedia, model, fungsi masing-masing, harga, dan parameter **Pusat AI**, serta **AI lokal** (apa yang diaktifkan setiap model, ukuran, lisensi, dan penggunaan). Tanyakan, misalnya, "model mana yang membuat video dari teks dan berapa harganya di setiap penyedia?", "AI lokal mana yang mengurangi derau suara?" atau "AI lokal atau AI di cloud: mana yang dipilih?". Nilainya berasal dari katalog yang digunakan, dengan tanggal pemeriksaan; asisten tidak mengarang harga yang tidak ada di katalog.
- Dengan model bahasa **Phi-4-mini** terpasang, asisten menulis jawaban singkat hanya menggunakan bagian manual yang ditemukannya dan menampilkan **Sumber di manual**: klik untuk membuka manual di bagian tersebut. Tombol berhenti menghentikan jawaban.
- Tanpa model, asisten menampilkan bagian manual yang membahas topiknya, dengan cuplikan dari masing-masing dan tombol **Buka di manual**. Peringatan di bagian atas panel memasang model (sekitar 3,2 GB, diunduh sekali saja dari sumber resmi) tanpa keluar dari editor; **Jangan sekarang** menyembunyikan peringatan.
- Model menggunakan kartu grafis jika **Perangkat AI** diatur ke **GPU (DirectML)** (di **Pengaturan › Performa**) atau prosesor. Pertanyaan pertama membutuhkan beberapa detik tambahan, karena model perlu dimuat; saat panel ditutup, model dikeluarkan dari memori.
- **Percakapan baru** menghapus percakapan. Jawaban dapat berisi kesalahan: periksa di bagian yang ditunjukkan.

## Pusat AI (AI di cloud)

**Pusat AI Jarak Jauh dan Cloud** mengumpulkan, di satu tempat, AI yang berjalan di komputer Anda dan AI di cloud. Buka di **Alat › Pusat AI Jarak Jauh dan Cloud**. AI di cloud bersifat **opsional dan dimatikan**: selama Anda tidak menyalakannya, tidak ada yang keluar dari komputer Anda, dan editor serta semua fitur AI yang dijelaskan di atas tetap berfungsi normal, bahkan tanpa internet. Tombol **Asisten virtual**, di sudut kanan strip tab Pusat, membuka asisten di panel sebelah kanan, di atas konten; asisten menjawab berdasarkan manual dan katalog AI.

![Ringkasan Pusat AI Jarak Jauh dan Cloud, dengan penyedia, pengeluaran bulan ini, dan tindakan cepat.](imagens/en/central-visao-geral.jpg)

Pusat ini memiliki sembilan bagian, dalam tab di bagian atas: **Ringkasan**, **Pustaka**, **Penyedia**, **Katalog model**, **Pembanding**, **Simulator biaya**, **Riwayat konsumsi**, **Tugas**, dan **Pengaturan AI**. Tombol **Kembali ke editor** kembali ke jendela pengeditan. Subbagian berikutnya menjelaskan setiap bagian; untuk langkah demi langkah sebuah contoh lengkap, lihat **Contoh: video dan gambar dengan AI jarak jauh**.

- **Apa itu cloud.** Penyedia seperti OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, Magnific, HeyGen, Kie.ai, dan ElevenLabs menawarkan model yang menghasilkan gambar, video, dan suara, atau menulis teks. Untuk menggunakannya, Anda memerlukan akun API **milik penyedia itu sendiri**, dengan tagihan terpisah: langganan aplikasi konsumen (seperti ChatGPT Plus atau Claude Pro) tidak memberikan akses ke API.
- **Ringkasan.** Menampilkan apakah cloud aktif atau nonaktif (**Aktifkan atau nonaktifkan cloud**), berapa banyak penyedia yang terhubung dan berapa banyak akses yang siap, pengeluaran bulan ini dibandingkan batasnya, dan **Tindakan cepat**: **Buat video**, **Buat gambar**, **Buat naskah**, dan **Narasi (TTS)**. Kotak informasi di bagian atas ditutup dengan **✕** dan tidak muncul lagi. Selama belum ada kunci API yang dimasukkan, tindakan cepat, **Pembanding**, dan **Simulator biaya** dinonaktifkan (petunjuk "Tidak ada penyedia yang diaktifkan" menjelaskannya).
- **Mematikan.** Matikan kunci umum untuk memblokir semuanya, atau nonaktifkan satu penyedia. Menghapus riwayat lokal tidak menghapus apa yang disimpan penyedia: periksa kebijakannya.

### Penyedia, katalog, pembanding, dan simulator

![Bagian Penyedia, dengan kunci API, saldo, dan status setiap penyedia.](imagens/en/central-provedores.jpg)

Di **Penyedia**, pilih penyedia, tempel kunci API di **Tempel kunci API**, dan klik **Simpan kunci**: program menguji kunci pada penyedia dan mengaktifkan cloud serta penyedia itu (Anda dapat menonaktifkannya kapan saja). Kunci disimpan di brankas kredensial sistem (Credential Manager di Windows, Secret Service di Linux), tidak pernah di berkas konfigurasi atau berkas proyek. Jika sistem tidak memiliki brankas, AI di cloud tidak tersedia; bagian lain program tidak berubah. **Hapus kunci** menghapus kunci dari brankas. Setiap penyedia menampilkan teks **Siap digunakan** dengan saldo akun yang sebenarnya jika penyedia menginformasikannya (dalam dolar, kredit, atau karakter, tergantung penyedia) atau nilai yang masih muat dalam batas biaya Anda.

Tiga penyedia ditambahkan: **Alibaba** (Model Studio, dengan model Wan 3.0, Wan 2.7, dan Wan 2.6), **BytePlus** (ModelArk, dengan Seedance 2.5, 2.0, dan 1.0) dan **Vidu** (Vidu Q3 Pro, Q3 Turbo, dan Q3 Pro Fast). **Alibaba** memisahkan sumber daya per wilayah, dan kunci API, model yang diaktifkan, dan alamatnya harus berasal dari wilayah yang sama. Karena itu kartu Alibaba, di **Penyedia**, memiliki pengelola wilayah: pilih **Wilayah** (Singapura, Beijing, Virginia, Tokyo, Frankfurt, atau Hong Kong), isi **Workspace ID** dan **Kunci API**, lalu klik **Simpan dan validasi**. Program menyusun sendiri alamat yang benar untuk wilayah itu (Anda tidak mengetik alamat), menampilkan model yang tersedia di sana, memvalidasi koneksi, dan menyimpan kunci hanya di brankas sistem, satu per wilayah. Anda dapat mengonfigurasi lebih dari satu wilayah; saat mengirim permintaan, pilih ke wilayah mana permintaan itu dikirim. Tombol **?** di samping **Wilayah**, **Workspace ID**, dan **Kunci API** menjelaskan setiap pengenal dan di mana menemukannya di konsol penyedia. Harga Vidu dan BytePlus adalah perkiraan yang dikonversi dari tabel resmi dan muncul sebagai menunggu validasi sampai diperiksa dengan kunci asli. Tips tentang Alibaba: **Workspace ID** adalah bagian pertama dari **API Host** yang ditampilkan konsol di Workspace Management (pada alamat `meu-workspace.ap-southeast-1.maas.aliyuncs.com`, itu adalah `meu-workspace`); jika mau, tempel seluruh API Host di kolom. Jangan gunakan **AccessKey ID** (diawali `LTAI`), yang merupakan kredensial lain. **BytePlus** kini juga menghasilkan **gambar** (Seedream 5.5, 5.0 Pro, 5.0 Flash, 5.0 Lite, 4.5, dan 4.0) dan **audio** (Seed-Audio 1.5: teks ke audio, audio atau gambar referensi, dan pemisahan trek; pada pemisahan, semua trek masuk ke pustaka proyek). **Vidu** kini menawarkan video Q4 Preview, Q3, Q2, Q1, dan 2.0 (termasuk dengan gambar referensi), **gambar** (Q2 dan Q1), dan **audio** (Audio 1.0, teks ke audio dan efek suara dengan waktu). Saat **Membatalkan** tugas yang tidak dapat dibatalkan oleh penyedia, aplikasi tetap memantau dan mengunduh hasilnya saat selesai (tugas dapat ditagih); klik **Batal** yang kedua berhenti menunggu. **Cara menggunakan Vidu:** API Vidu adalah produk terpisah, ditagih dengan **kredit** yang dibeli dalam paket di situs platform (platform.vidu.com); langganan situs atau aplikasi Vidu biasa tidak memberikan kredit API. Buat akun, buat **kunci API** di konsol, beli kredit, dan tempel kunci di kartu Vidu, di **Penyedia**. Setiap pembuatan menghabiskan kredit akun, dan aplikasi menampilkan perkiraan sebelum mengirim. Harga di aplikasi adalah perkiraan yang menunggu validasi (1 kredit setara dengan US$ 0,005 pada tabel resmi; paket dapat lebih murah per kredit). Tanpa kredit di akun, pembuatan tidak dilakukan.

![Katalog model, dengan filter, daftar model, dan formulir model yang dipilih.](imagens/en/central-catalogo.jpg)

**Katalog model** menampilkan setiap model satu kali, dengan penyedia yang menawarkannya, harga masing-masing, dan kemampuan setiap akses. Gunakan **Filter** (**Penyedia**, **Jenis konten**, dan **Apa yang dilakukan model**), pencarian **Cari model, kemampuan, atau deskripsi…**, filter **Tampilkan** (semua, diaktifkan, atau tidak diaktifkan), dan **Urutkan berdasarkan**; **Hapus filter** kembali ke awal. Setiap model menampilkan apakah **Diaktifkan** atau **Tidak diaktifkan**. Akses yang belum divalidasi dengan kunci asli muncul sebagai menunggu validasi; akses itu dapat dipakai segera setelah penyedia memiliki kunci, tetapi pengiriman bisa gagal, dan program memberi tahu hal itu sebelum Anda memberi persetujuan. Saat Anda memilih model, formulir di sebelahnya menampilkan kolomnya (prompt, rasio aspek, durasi, berkas referensi…), dengan tombol **?** yang menjelaskan setiap kolom dan batas yang diperiksa program sebelum pengiriman. Untuk mengeluarkan sebuah model dari daftar yang dipakai (**AI jarak jauh** di editor dan **Animasikan gambar ini**) tanpa menghapusnya dari katalog, buka model itu lalu klik **Sembunyikan model ini dari daftar**. Untuk melihatnya lagi, pilih **Tersembunyi** pada filter **Tampilkan** lalu klik **Tampilkan model ini di daftar**.

![Pembanding harga, dengan harga terendah di antara penyedia untuk model yang sama.](imagens/en/central-comparador.jpg)

**Pembanding harga** menampilkan berdampingan penyedia yang menawarkan model yang sama dan menyorot **Harga terendah**. **Simulator biaya** memperkirakan sebuah operasi sebelum Anda mengirim: pilih model, **Jumlah** (detik video, gambar, karakter…) dan jumlah **× eksekusi**, lalu lihat perkiraan biaya, bersama pengeluaran bulan ini. Tidak ada yang dikirim di layar ini. Nilainya adalah perkiraan; penagihan berasal dari penyedia dan dapat berbeda.

![Simulator biaya, dengan perkiraan pembuatan video.](imagens/en/central-simulador.jpg)

### Mengirim permintaan dan persetujuan

Pilih model di **Katalog model**, isi formulir, dan klik kirim. **Persetujuan pada setiap pengiriman:** sebelum mengirim apa pun, program menampilkan jendela dengan penyedia dan alamat tujuan, model, berkas dan teks yang akan dikirim, tujuan, perkiraan biaya, dan apa yang diketahui tentang retensi data. Hanya **Kirim** yang memberi izin, dan izin itu hanya berlaku untuk pengiriman tersebut: jika berkas, model, atau tujuan berubah, program bertanya lagi. Tidak pernah ada pengiriman otomatis atau penggantian diam-diam AI lokal dengan cloud.

![Jendela persetujuan, dengan penyedia, model, teks yang dikirim, dan perkiraan biaya.](imagens/en/central-consentimento.jpg)

- **Berkas masukan.** Beberapa model menerima gambar, video, atau audio referensi. Di formulir model, **Pilih berkas…** membuka pemilih berkas sistem dan **Dari pustaka** menampilkan daftar media proyek yang sedang dibuka. Program memeriksa ekstensi, jenis, dan isi berkas (berkas yang namanya diubah akan ditolak) dan hanya menampilkan nama, jenis, dan ukuran setiap berkas di jendela persetujuan, tidak pernah foldernya. Beberapa penyedia menyimpan berkas yang dikirim di akun Anda sampai berkas itu dihapus: program menghapusnya saat tugas selesai dan, jika saat itu tidak ada koneksi, mencoba lagi nanti. Selama masih ada di sana, berkas itu memakai ruang akun Anda di penyedia.
- **Anggaran.** Di **Pengaturan AI**, tentukan batas biaya per operasi, per hari, dan per bulan. Program memblokir pengiriman yang melampaui batas dan, secara default, juga pengiriman dengan harga yang tidak diketahui (**Blokir pengiriman saat harga tidak diketahui**). **Riwayat konsumsi** menampilkan apa yang diperkirakan dan apa yang dilaporkan penyedia.

![Pengaturan AI, dengan kunci umum cloud dan batas biaya.](imagens/en/central-configuracoes.jpg)

### Tugas, Pustaka, dan Riwayat konsumsi

Pembuatan video dan gambar biasanya memakan waktu beberapa menit. Di **Tugas** Anda memantau status setiap permintaan (sedang berjalan, selesai, gagal) dan, jika penyedia mengizinkan, membatalkannya. Jika penyedia tidak menyediakan pembatalan, program memberi tahu bahwa hanya pemantauan yang dihentikan dan bahwa penyedia masih dapat menyelesaikan dan menagih. Jika koneksi terputus di tengah pengiriman, tugas menjadi tidak pasti dan **tidak dikirim ulang sendiri**, agar Anda tidak membayar dua kali: periksa statusnya sebelum mencoba lagi. Penyedia menyimpan hasil hanya sebentar; ambil berkasnya segera setelah tugas selesai. Tab ini menampilkan tugas dalam 48 jam terakhir; tugas yang selesai lebih lama keluar dari riwayat tugas (konsumsi yang tercatat dan berkas Pustaka tetap ada). **Segarkan** menanyakan status ke penyedia, **Hapus yang selesai** dan **Bersihkan yang gagal** menghapus dari riwayat tugas yang selesai atau gagal (dengan konfirmasi), dan **Hapus pilihan** (Delete) menghapus tugas yang dipilih.

![Tugas di cloud, dengan satu video dan satu gambar selesai, satu tugas berjalan, dan satu gagal.](imagens/en/central-tarefas.jpg)

- **Hasil.** Setiap tugas yang selesai menampilkan, di bawah biaya, jenis dan nama berkas yang dihasilkan. **Sisipkan ke garis tugas** mengunduh berkas, memeriksa jenis dan ukurannya, lalu menaruhnya di **Penampil uji**, di samping daftar: sebuah monitor dan garis tugas (garis waktu yang sama dengan editor) dari proyek sementara, hanya untuk halaman itu, yang tidak mengubah proyek yang terbuka dan hilang saat Anda keluar dari halaman. Gunakan untuk melihat dan mendengar apa yang dihasilkan AI sebelum memutuskan. **Sisipkan ke lini masa** mengimpor berkas ke pustaka proyek, di kategori **AI (cloud)** (proyek menyimpan dari mana asalnya, tetapi bukan teks permintaannya), dan menaruhnya di kursor, pada trek yang kosong dan tidak terkunci (atau pada trek baru); **Batalkan** membatalkannya. **Batal** dan **Hapus** berdampingan, dengan ukuran yang sama.
- **Pustaka.** Saat tugas selesai, aplikasi mengunduh hasilnya sendiri, hanya sekali, ke folder **Library**, di dalam folder proyek yang dikonfigurasi (nama folder selalu ini, dalam bahasa apa pun), dalam satu subfolder per penyedia, yang dibuat aplikasi jika belum ada. Berkas diberi nama "tanggal jam model jenis nama yang diterima dari penyedia", dengan tanggal tanpa garis miring atau titik dua. Pustaka dibagikan oleh semua proyek. Bagian **Pustaka** (tepat setelah Ringkasan) mencantumkan hasil dengan gambar mini di sebelah kiri, filter tanggal, penyedia, dan **Jenis** (setiap opsi menampilkan jumlah hasil yang ada), dan setiap baris memiliki **Hapus** (menghapus berkas dari komputer), **Sisipkan ke garis pustaka** (menampilkan di penampil Pustaka, yang memiliki garisnya sendiri, terpisah dari bagian Tugas, tanpa menyentuh proyek), dan **Sisipkan ke lini masa** (mengimpor ke proyek yang terbuka dan menaruhnya di akhir sekuens).

![Pustaka hasil AI, dengan gambar mini, filter, dan tombol setiap hasil.](imagens/en/central-biblioteca.jpg)

**Riwayat konsumsi** mencantumkan setiap operasi dengan tanggal dan jam, model, penyedia, jenis, dan berkas, serta nilai dengan asalnya (perkiraan atau dilaporkan oleh penyedia). Pilih periode di **Dari** dan **Sampai** (bulan ini sudah terpilih) dan penyedia; **Total periode** dan konsumsi setiap penyedia muncul di atas daftar.

![Riwayat konsumsi, dengan filter, total periode, dan daftar operasi.](imagens/en/central-historico.jpg)

### AI jarak jauh di editor

Tab **AI Jarak Jauh** pada panel Properti (di sebelah kanan) mengirim permintaan ke AI jarak jauh tanpa keluar dari pengeditan. Pilih model di antara model penyedia yang diaktifkan, gunakan sebagai masukan klip yang dipilih di garis waktu (seluruh berkas) atau media dari tab Pustaka, tulis permintaan, dan kirim. Pengiriman meminta persetujuan Anda dan juga muncul di Pusat (Tugas, Riwayat konsumsi, dan Pustaka). Saat tugas selesai, hasilnya diunduh, masuk sendiri ke pustaka proyek dan ditempatkan di garis waktu, dan editor memberi tahu hal itu; **Tinjau di monitor** menampilkan hasilnya di monitor, dan **Sisipkan ke lini masa** membawanya ke proyek. **Batalkan** membatalkan penyisipan.

**Animasikan gambar ini.** Di bagian atas tab **AI Jarak Jauh**, kartu **Animasikan gambar ini** mengubah klip **gambar** di garis waktu menjadi video pendek. Pilih klip, pilih **Model AI** (hanya model yang menganimasikan gambar dan yang penyedianya sudah memiliki kunci yang muncul; pada penyedia per wilayah, seperti Alibaba, pilih juga **Wilayah**), tulis, jika mau, bagaimana gambar harus bergerak, dan atur **Durasi** dan **Resolusi** dalam batas model. Layar menampilkan perkiraan biaya (atau **Harga belum dikonfirmasi**, saat katalog tidak memuat harganya) dan memberi tahu ke mana gambar akan dikirim.

- Pengiriman hanya terjadi setelah Anda mengonfirmasi di dialog, yang menampilkan penyedia, model, tujuan, perkiraan biaya, durasi, dan resolusi, dan memberi tahu bahwa gambar akan dikirim ke cloud. Tanpa konfirmasi, tidak ada yang keluar dari komputer. Dengan cloud dimatikan atau tanpa kunci, tombol dinonaktifkan dan layar menyebutkan alasannya serta membawa ke **Penyedia**.
- Tugas tetap berjalan meskipun Anda menutup aplikasi: saat dibuka kembali, tugas muncul lagi di **Animasi**, tempat Anda dapat **Periksa sekarang**, **Impor video**, atau **Buang**. Tidak ada kunci atau alamat bertanda tangan yang disimpan di proyek.
- Video yang dihasilkan masuk sebagai **media baru** di pustaka (dengan asal tercatat) dan, jika opsinya dicentang, ke garis waktu tepat setelah klip asli. Gambar asli tidak diubah. **Batalkan atau berhenti menunggu** membatalkan di penyedia jika penyedia mengizinkan; jika tidak, hanya berhenti memantau, dan penyedia masih dapat menyelesaikan dan menagih.
- Hanya gambar yang dapat dianimasikan di sini. Untuk menganimasikan bingkai video, ekspor bingkai sebagai gambar lalu impor.

![Tab AI Jarak Jauh pada properti, dengan model video yang dipilih dan permintaannya.](imagens/en/ia-remota-editor.jpg)

### Contoh: video dan gambar dengan AI jarak jauh

Contoh ini menggunakan dua model dari penyedia yang berbeda. Sebelum mulai, aktifkan cloud dan simpan kunci API setiap penyedia, seperti dijelaskan di **Penyedia, katalog, pembanding, dan simulator**.

1. **Video 4 detik dengan dua orang berjalan di pantai (Seedance 2.0 Mini).** Di **Katalog model**, pilih **Seedance 2.0 Mini** dan penyedia yang memiliki kunci (misalnya, yang berharga terendah di **Pembanding**). Tulis permintaannya (misalnya, "dua orang berjalan bersama di pantai saat senja, ombak tenang, bidikan lebar"), pilih resolusi 720p, durasi 4 detik dan, jika mau, matikan audio yang dihasilkan. Periksa perkiraan biaya (sekitar US$ 0,33 untuk 4 detik pada 720p) dan klik untuk mengirim.
2. **Gambar seorang remaja di hutan (Nano Banana 2).** Pilih **Nano Banana 2**, tulis permintaannya (misalnya, "potret realistis seorang remaja di hutan hijau, cahaya lembut di antara pepohonan") dan kirim.
3. Di jendela persetujuan, periksa penyedia, teks, dan biaya, lalu klik **Kirim**. Pantau di **Tugas**: video biasanya memakan satu atau dua menit, dan gambar beberapa detik.
4. Saat tugas selesai, hasilnya diunduh ke **Pustaka**. Gunakan **Sisipkan ke garis tugas** untuk melihat dan mendengar sebelum memutuskan, dan **Sisipkan ke lini masa** untuk membawanya ke proyek.

![Bingkai video contoh yang dibuat dengan Seedance 2.0 Mini: dua orang berjalan di pantai.](imagens/en/ia-exemplo-video.jpg)

![Gambar contoh yang dibuat dengan Nano Banana 2: seorang remaja di hutan.](imagens/en/ia-exemplo-imagem.jpg)

## Ekspor video

Mengekspor berarti membuat berkas akhir video. Klik **Ekspor** di pojok kanan atas jendela, atau gunakan **Berkas › Ekspor…** (pintasan Ctrl+E).

### Templat ekspor

Di daftar sebelah kiri jendela ekspor, pilih sebuah templat. Setiap templat sudah berisi konfigurasi yang sesuai untuk satu platform:

![Jendela Ekspor video dengan templat ekspor dan parameternya.](imagens/en/exportacao.jpg)

- YouTube
- YouTube Shorts
- Instagram Feed
- Instagram Reels
- TikTok
- WhatsApp Status
- WhatsApp compartilhamento
- Facebook Feed
- Facebook Reels
- Presentasi
- Komputer dan laptop
- Ekspor kustom

Atur parameternya dan, jika mau, klik **Simpan sebagai baru…** untuk menyimpan konfigurasi Anda. Templat buatan sendiri muncul dengan label "Templat saya" dan dapat diedit, diduplikasi, atau dihapus. Templat bawaan tidak dapat dihapus, tetapi Anda dapat memakai **Pulihkan standar** untuk mengembalikan konfigurasi asli sebuah templat, atau **Pulihkan semua**.

### Parameter

- **Format berkas**: MP4, MOV (QuickTime), MKV, WebM, AVI, MPEG-2 (.mpg), dan GIF animasi. Tidak semua format menerima semua codec. Jika kombinasinya tidak memungkinkan, jendela akan memberi peringatan.
- **Encoder**: **Otomatis (kartu grafis bila tersedia)**, **Kartu grafis**, atau **Perangkat lunak (paling kompatibel)**. Mode Perangkat lunak paling aman untuk berkas yang harus dapat dibuka di perangkat apa pun.
- **Codec video**: H.264 (AVC), H.265 (HEVC), AV1, VP9, Apple ProRes, FFV1, QuickTime Animation, Motion JPEG, MPEG-2, atau GIF. Untuk sebagian besar kasus, pilih H.264.
- **Profil**: **Standar**, **High**, **Main**, atau **Baseline** untuk codec. Biarkan Standar jika Anda tidak yakin.
- **Kontrol laju**: **Bitrate variabel (VBR)**, **Bitrate konstan (CBR)**, atau **Kualitas konstan**. Dengan kualitas konstan, gunakan nilai antara 18 dan 23; angka yang lebih kecil berarti kualitas yang lebih baik.
- **Bitrate video (kbps)**: makin besar, makin tinggi kualitas dan makin besar ukuran berkasnya. Untuk internet, gunakan nilai yang disarankan oleh templat.
- **Resolusi**: centang **Gunakan resolusi proyek** atau isi lebar dan tinggi dalam piksel.
- **Laju bingkai**: **Dari proyek**, atau salah satu laju standar (23,976, 24, 25, 29,97, 30, 50, 59,94, dan 60 FPS).
- **Codec audio**, **Laju sampel** (44,1 kHz, 48 kHz, atau 96 kHz), **Kanal** (Mono, Stereo, atau 5.1), dan **Bitrate audio (kbps)**.
- **Ekspor transparansi (kanal alfa)**: mempertahankan latar belakang transparan. Gunakan dengan ProRes 4444, QuickTime Animation, FFV1, VP9, atau GIF.

### Rentang dan pembagian berkas

- **Rentang**: pilih **Seluruh urutan** untuk mengekspor seluruh proyek, atau **Rentang kustom** untuk mengekspor hanya sebagian. Tentukan **Awal** dan **Akhir**, atau gunakan **Awal di playhead**.
- **Pisahkan menjadi file**: membagi ekspor menjadi beberapa bagian dengan durasi maksimal tertentu dalam detik, atau dengan batas ukuran dalam MB. Berguna untuk platform yang membatasi ukuran file.

### Subtitel pada ekspor

Di **Subtitel**, pilih **Tidak ada**, **SubRip (.srt)**, atau **WebVTT (.vtt)** untuk menyimpan berkas subtitel di samping video. Centang **Gambar subtitel ke dalam video (subtitel tertanam)** agar subtitel terekam pada gambar.

### Tujuan dan mulai

1. Pilih **Folder tujuan** dan **Nama berkas**.
2. Centang **Render di latar belakang** jika ingin tetap mengedit selama video dibuat.
3. Klik **Ekspor** untuk memulai.

### Antrean render

Setiap ekspor masuk ke antrean render. Buka antrean dengan tombol **Antrean render** atau lewat **Berkas › Antrean render…**. Untuk setiap item, antrean menampilkan status, progres, kecepatan, dan sisa waktu:

- **Dalam antrean**: menunggu gilirannya.
- **Merender**: sedang berjalan.
- **Selesai**: siap. Gunakan **Buka berkas yang diekspor** atau **Tampilkan di folder**.
- **Terhenti**: dapat dilanjutkan dengan **Lanjutkan**. Saat dilanjutkan, program memanfaatkan blok yang sudah dibuat.
- **Gagal**: pesan menjelaskan penyebabnya.
- **Dibatalkan**: dihentikan oleh pengguna.

Gunakan **Batalkan ekspor** untuk menghentikan satu item, **Hapus dari antrean** untuk mengeluarkannya dari daftar, dan **Hapus yang selesai** untuk mengosongkan item yang sudah siap.

## Simpan, simpan otomatis, dan pemulihan

![Tab Umum pada pengaturan, dengan simpan otomatis.](imagens/en/salvar.jpg)

### Menyimpan proyek

- **Berkas › Simpan** (Ctrl+S): menyimpan perubahan ke berkas proyek.
- **Berkas › Simpan sebagai…** (Ctrl+Shift+S): menyimpan salinan proyek dengan nama lain atau di folder lain. Proyek kemudian memakai nama berkas tersebut, yang tampil di judul jendela.
- **Berkas › Buat cadangan**: membuat cadangan proyek pada saat ini. Program menyimpan hingga 10 cadangan untuk setiap proyek, di folder cadangan aplikasi.

Berkas proyek memakai ekstensi .med. Berkas media asli tidak diubah oleh program.

### Simpan otomatis

Secara default, program menyimpan salinan pemulihan setiap 5 menit. Anda dapat mematikan opsi ini atau mengubah interval di **Alat › Pengaturan…**, pada tab **Umum**.

Salinan pemulihan tidak menggantikan berkas proyek. Salinan ini hanya ditawarkan saat program dibuka kembali setelah tertutup tiba-tiba, seperti listrik padam atau program macet.

### Memulihkan proyek

Jika program ditutup tanpa menyimpan, saat dibuka lagi akan muncul pertanyaan "Pulihkan proyek":

- **Ya**: membuka proyek dengan perubahan terakhir.
- **Tidak**: membuka proyek kosong; salinan tetap tersimpan dan akan ditawarkan lagi pada kesempatan berikutnya.

> Disarankan untuk sering menyimpan secara manual dengan Ctrl+S, meskipun simpan otomatis aktif.

## Pengaturan dan performa

![Jendela Pengaturan, pada tab Cache.](imagens/en/configuracoes.jpg)

Buka pengaturan di **Alat › Pengaturan…** (pintasan Ctrl+,). Pengaturan dibagi dalam empat tab. Tidak ada yang disimpan sebelum Anda mengklik **Simpan**.

### Tab Umum

- **Pengguna › Nama lengkap**: nama Anda.
- **Bahasa sistem › Bahasa**: Jerman, Spanyol, Prancis, Inggris, Portugis (Brasil), atau Portugis (Portugal). Pada eksekusi pertama, program memakai bahasa Windows jika termasuk salah satunya, atau bahasa Inggris. Saat menyimpan, program dimulai ulang dengan bahasa baru: sebelumnya program menanyakan perubahan yang belum disimpan dan kemudian membuka kembali proyek, jika proyek sudah tersimpan. Manual juga terbuka dalam bahasa yang dipilih. Untuk menambah bahasa lain, klik **Pasang bahasa baru**: program menampilkan bahasa yang diterbitkan di situs, mengunduh dan memeriksa paket yang dipilih, lalu langsung menggunakannya, dengan manual dalam bahasa yang sama.
- **Tema**: **Gelap**, **Terang**, atau **Sama seperti Windows**. Anda juga dapat beralih melalui tombol **Tema** di bilah atas.
- **Cari pembaruan › Periksa setiap bulan**: **Ya** (default) atau **Tidak**. Tanggal pemeriksaan terakhir tampil di sebelahnya. Dengan **Ya**, saat program dibuka, program memeriksa sendiri apakah ada versi baru jika sudah lebih dari 30 hari sejak pemeriksaan terakhir. Permintaan hanya mengirim bahasa antarmuka dan sistem operasi; tanpa internet, tidak ada yang muncul.
- **Buka proyek terakhir saat memulai**.
- **Folder standar**: folder proyek dan folder ekspor.
- **Simpan otomatis**: mengaktifkan atau menonaktifkan salinan pemulihan dan menetapkan intervalnya.

Nama, bahasa, tema, dan preferensi pembaruan disimpan di Registri Windows, di `HKEY_CURRENT_USER\Software\Meu Editor de Vídeo`.

### Tab Performa

![Tab Performa, dengan perangkat keras yang terdeteksi.](imagens/en/desempenho.jpg)

- **Perangkat keras terdeteksi**: menampilkan prosesor, memori, kartu grafis, disk, dan apakah kartu grafis dapat mendekode serta meng-encode video. Program juga menunjukkan keterbatasan komputer dan rekomendasi penggunaannya.
- **Pratinjau**: **Kualitas standar pratinjau** dapat berupa **Otomatis**, **Penuh**, **1/2 resolusi**, atau **1/4 resolusi**. Pada opsi Otomatis, program memilih sesuai komputer dan proyek, dan menurunkan resolusi selama pemutaran jika komputer tidak dapat mengimbangi. **Memori untuk bingkai pratinjau** menentukan berapa banyak ruang yang dipakai untuk menyimpan bingkai yang sudah siap.
- **Proxy**: **Gunakan proxy di pratinjau jika ada** dan **Buat proxy otomatis untuk video di atas 1080p**.
- **Akselerasi**: **Gunakan kartu grafis untuk mendekode dan meng-encode video** dan **Render antrean ekspor di latar belakang**.
- **Kecerdasan buatan**: **Perangkat AI** dapat berupa **GPU (DirectML), dengan cadangan ke CPU**, atau **Hanya CPU**. Dengan opsi GPU, jika kartu atau driver gagal, model dimuat di prosesor secara otomatis. Tombol **Kelola model…** membuka jendela model AI.

### Tab Cache

Cache menyimpan gambar mini, bentuk gelombang, proxy, dan masker AI, agar tidak perlu dihitung ulang. Di tab ini Anda melihat berapa banyak ruang yang dipakai setiap area, menentukan **Batas cache** dalam GB (default 4 GB), dan dapat memakai **Terapkan batas sekarang** atau **Bersihkan cache**.

Saat batas terlampaui, item yang paling lama tidak dipakai dihapus. Proyek dan media asli tidak pernah dihapus oleh pembersihan cache.

### Tab Pintasan

Tab ini menampilkan semua tindakan program, dikelompokkan per kategori. Untuk mengganti sebuah pintasan:

1. Klik kolom pintasan.
2. Tekan kombinasi tombol yang baru.
3. Klik **Simpan**.

Jika kombinasi sudah dipakai aksi lain, program akan memberi peringatan dan tidak menyimpannya. Gunakan **Standar** pada suatu aksi untuk kembali ke pintasan asli, atau **Pulihkan semua pengaturan bawaan** untuk membatalkan semua perubahan. Menu selalu menampilkan pintasan yang sedang dipakai.

## Pintasan keyboard

Ini adalah pintasan standar. Anda dapat mengubahnya di **Alat › Pengaturan… › Pintasan**, kecuali pintasan perekaman layar, yang bersifat tetap.

| Aksi | Pintasan |
|---|---|
| Proyek baru | Ctrl+N |
| Buka proyek | Ctrl+O |
| Simpan | Ctrl+S |
| Simpan sebagai | Ctrl+Shift+S |
| Impor media | Ctrl+I |
| Ekspor | Ctrl+E |
| Batalkan | Ctrl+Z |
| Ulangi | Ctrl+Y atau Ctrl+Shift+Z |
| Pengaturan | Ctrl+, |
| Manual pengguna | F1 |
| Asisten virtual | Shift+F1 |
| Putar / jeda | Spasi |
| Layar penuh | F11 (Esc atau F11 untuk keluar) |
| Bingkai sebelumnya | ← |
| Bingkai berikutnya | → |
| Mundur 1 detik | Shift+← |
| Maju 1 detik | Shift+→ |
| Ke awal | Home |
| Ke akhir | End |
| Potongan sebelumnya | ↑ |
| Potongan berikutnya | ↓ |
| Pisahkan klip di kursor | S atau Ctrl+K |
| Hapus | Delete atau Backspace |
| Hapus dan tutup celah | Shift+Delete |
| Salin | Ctrl+C |
| Potong | Ctrl+X |
| Tempel | Ctrl+V |
| Duplikat | Ctrl+D |
| Pilih semua | Ctrl+A |
| Kelompokkan | Ctrl+G |
| Batalkan pengelompokan | Ctrl+Shift+G |
| Tambah penanda | M |
| Zoom perekaman layar (aktif dan nonaktif) | Ctrl+Alt (satu ketukan) |
| Aktifkan/nonaktifkan magnet | N |
| Perbesar garis waktu | Ctrl++ (tombol plus) |
| Perkecil garis waktu | Ctrl+- (tombol minus) |
| Sesuaikan ke jendela | Shift+Z |
| Multikamera: kamera 1 sampai 4 | Alt+1 sampai Alt+4 |
| Hentikan perekaman layar | F10 |
| Tutup jendela perekaman (tanpa perekaman berjalan) | Esc |

## Privasi

Meu Editor de Vídeo dibuat untuk berjalan di komputer Anda:

- Video, foto, audio, teks, dan proyek Anda hanya diproses di komputer Anda.
- Fitur kecerdasan buatan (AI) juga berjalan di komputer Anda. Tidak ada konten yang dikirim ke internet, kecuali jika Anda menyalakan AI di cloud (lihat di bawah).
- Program ini tidak mengumpulkan data penggunaan dan tidak mengirim telemetri.
- Program ini tidak memperbarui dirinya sendiri: ia hanya memeriksa apakah ada versi baru, dan Anda yang memutuskan apakah akan memasangnya.

Ada empat pengecualian. Di **Bantuan › Periksa pembaruan** (dan setiap 30 hari, jika opsinya diaktifkan), program menghubungi situsnya dengan hanya mengirimkan bahasa antarmuka dan sistem operasi. Saat Anda mengklik **Pasang** pada alat **Unduh model AI**, program mengunduh berkas model AI dari situs resmi penciptanya, yaitu alamat huggingface.co dan github.com. Hanya model yang Anda pilih yang diunduh, dan tidak ada data proyek Anda yang dikirim. Setelah terpasang, model berfungsi tanpa internet. Anda juga dapat memasang paket model yang sudah diunduh, dengan **Pasang paket…**, tanpa menggunakan internet. Saat Anda membuka **Pasang bahasa baru** di **Pengaturan**, program membaca daftar bahasa dari situsnya dan mengunduh paket bahasa yang Anda pilih; tidak ada data Anda atau data proyek Anda yang dikirim.

Pengecualian keempat adalah **AI di cloud** di **Pusat AI**, yang bersifat opsional dan dimatikan. Hanya setelah Anda menyalakannya, menyimpan kunci API penyedia, dan mengonfirmasi jendela persetujuan, program mengirim ke penyedia yang dipilih tepat apa yang ditampilkan jendela itu (berkas, bingkai, atau teks), langsung ke alamat penyedia, melalui koneksi aman. Program tidak memakai server perantara dan tidak menyimpan kunci di luar brankas kredensial sistem. Apa yang dilakukan penyedia dengan data (retensi, penggunaan) mengikuti persyaratan dan kebijakan privasinya, dan penagihan dilakukan olehnya. Anda dapat mematikan AI di cloud kapan saja.

Untuk melihat lisensi dan komponen pihak ketiga yang digunakan, buka **Bantuan › Tentang Meu Editor de Vídeo**. Teks lengkap lisensi ada di **Bantuan › Lisensi pihak ketiga**.

## Pemecahan masalah

### Fitur AI berstatus "Tidak tersedia"

Model untuk fitur ini belum dipasang. Buka **Alat › Model AI Lokal**, klik **Unduh model…**, pilih model, lalu klik **Pasang**. Alat ini memasang dependensi terlebih dahulu, jika ada. Untuk fitur Hapus latar, tidak perlu pemasangan apa pun.

### AI di cloud tidak mengirim atau tugas gagal

Periksa, di **Pusat AI Jarak Jauh dan Cloud**, apakah cloud dan penyedia aktif, apakah kunci API sudah disimpan (**Penyedia**, **Simpan kunci**), dan apakah batas biaya belum tercapai (**Pengaturan AI**). Di **Tugas**, tugas yang gagal menampilkan alasan yang diberikan penyedia dan petunjuk untuk kasus paling umum, seperti tagihan tertunda atau kunci ditolak. Tanpa internet, tidak ada yang ditagih dan editor tetap berfungsi. Jika koneksi terputus di tengah pengiriman, tugas menjadi tidak pasti dan tidak dikirim ulang sendiri: periksa statusnya sebelum mencoba lagi.

### Pemasangan model terhenti

Buka **Unduh model…** lagi dan klik **Pasang**. Unduhan dilanjutkan dari titik terhenti. Jika berkas yang diunduh tidak lengkap atau berubah, berkas tersebut dibuang dan diunduh ulang.

### Pratinjau macet atau lambat

- Di bagian atas monitor, pada **Resolusi pratinjau**, pilih **1/2** atau **1/4**.
- Aktifkan penggunaan proxy dengan membuat proxy dari video besar menggunakan **Buat proxy penyuntingan (540p)**.
- Tutup program berat lainnya saat menyunting.
- Di **Pengaturan › Performa**, pastikan akselerasi kartu grafis aktif.

Ekspor selalu menggunakan resolusi asli, sehingga sebuah video dapat macet di pratinjau namun tetap diekspor dengan benar.

### Media ditampilkan sebagai hilang

Berkas dipindahkan, diganti namanya, atau dihapus. Gunakan **Proyek › Cari media yang hilang…** untuk menunjukkan jalur yang baru. Untuk mencegah hal ini, gunakan **Kemas media ke dalam proyek** sebelum memindahkan proyek.

### "Format file tidak didukung"

Program tidak dapat membaca format ini. Ubah berkas ke format umum, seperti MP4 (video) atau MP3 dan WAV (audio), dengan program konversi lain, lalu impor kembali.

### Ekspor gagal

- Baca pesan di antrean render. Pesan tersebut menunjukkan penyebabnya.
- Jika muncul pesan codec tidak kompatibel dengan format, pilih codec atau format lain.
- Jika kesalahan berkaitan dengan kartu grafis, pilih encoder **Perangkat lunak (paling kompatibel)** dan ekspor ulang.
- Jika berkas tidak dapat dibuka di perangkat lain, gunakan templat **Komputer dan laptop** atau format MP4 dengan H.264.

### Perubahan hilang setelah program macet

Saat membuka program, jawab **Ya** pada pertanyaan "Pulihkan proyek". Jika pertanyaan itu tidak muncul, cari salinan cadangan proyek di folder cadangan aplikasi, yang ada di dalam `%LOCALAPPDATA%\MeuEditorDeVideo\backups`.

### Program tidak dapat dibuka atau menampilkan kesalahan

Catatan aktivitas program (log) disimpan di folder `%LOCALAPPDATA%\MeuEditorDeVideo\logs`. Untuk membukanya, gunakan **Bantuan › Buka folder log** (atau tekan Windows + R, tempel jalur ini, lalu tekan Enter). Saat meminta bantuan, kirimkan berkas log terbaru beserta isi dari **Bantuan › Informasi sistem…**. Log tidak berisi konten video Anda. Di Linux, folder tersebut adalah `~/.local/share/MeuEditorDeVideo/logs`.

### Di Linux, perekaman layar tidak berfungsi

Di Linux dengan Wayland (default di Ubuntu dan Debian dengan GNOME), sistem tidak mengizinkan program lain merekam layar: perekaman layar tidak tersedia (dengan peringatan) dan F10 hanya berfungsi saat program berada di latar depan. Kamera dan mikrofon tetap berfungsi. Untuk merekam layar, keluar dari sesi dan, di layar masuk, pilih sesi **Xorg** (misalnya, "Ubuntu di Xorg").

### Pertanyaan tentang versi yang terpasang

Buka **Bantuan › Tentang Meu Editor de Vídeo** untuk melihat versi program, lisensi, informasi privasi, serta daftar komponen dan model AI yang digunakan. Di jendela yang sama, **Kunjungi situs kami** membuka situs Meu Editor de Vídeo dalam bahasa Anda, dan **GitHub** membuka kode sumbernya. Untuk menghubungi dukungan, gunakan **Bantuan › Dukungan Teknis**.

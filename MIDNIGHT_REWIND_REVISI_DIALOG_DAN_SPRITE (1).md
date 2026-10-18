# MIDNIGHT REWIND — Dokumen Final Revisi Dialog, Speaker, dan Sprite

**Tujuan:** Dokumen ini adalah spesifikasi langsung untuk AI coding agent yang memiliki akses ke proyek Unity *Midnight Rewind*. Baca sampai selesai, periksa implementasi yang ada, lalu revisi seluruh array dialog, nama speaker, pemilihan portrait karakter, dan pemunculan sprite jam sesuai naskah di bawah.

> **Aturan narasi paling penting:** Prolog TIDAK BOLEH membocorkan fungsi jam antik, time loop, keberadaan kloningan, atau rencana lengkap Kurotsuki. Ketua hanya menugaskan Yumo dan menyerahkan jam antik tanpa menjelaskan kegunaannya. Kemampuan mengulang waktu berasal dari JAM ANTIK, bukan dari Kurotsuki. Rahasia jam hanya boleh disadari Yumo setelah kegagalan tengah malam dan kebangkitan kembali di pukul 22.00.

## 1. Instruksi implementasi untuk AI agent

1. Baca dokumen ini sepenuhnya, lalu periksa script C#, enum speaker, array dialog, trigger, UI dialog, scene, prefab, dan reference sprite yang benar-benar ada dalam proyek.
2. Implementasikan isi dokumen ini secara langsung. Jangan hanya menulis rencana, membuat file naskah tambahan yang tidak tersambung, atau meminta pengguna menyalin kode secara manual.
3. Pertahankan arsitektur dan nama skenario yang ada sejauh kompatibel. Nama yang dicatat dari proyek/sumber meliputi `PrologManager.cs`, `Dialogue.cs`, `TimeLoopDialogue.cs`, `_dudukDialogLines`, `_toiletDialogLines`, `_setelahDudukDialogLines`, `_setelahToiletDialogLines`, `_enemyKloning1DialogLines`, `_enemyKloning2DialogLines`, `_enemyKloningMatiDialogLines`, `_enemyRealDialogLines` atau `_enemyRealDialogueLines`, `_enemyRealBattleDialogLines`, `_timeLoopDialogLines`, `_dialogResetTimeLines`, dan `_dialogSpawnUlangLines`. Temukan nama aktual di proyek sebelum mengubahnya; jangan menciptakan array duplikat bila padanannya sudah tersedia.
4. Array dialog bebas bertambah panjang. **Satu baris tabel = satu elemen dialog / satu bubble.** Jangan menggabungkan beberapa giliran dalam satu string.
5. Pertahankan dialog tiap bubble sekitar 1–3 baris pada text box. Pecah kalimat jika terlalu panjang.
5a. **Monolog batin Yumo harus ditulis di dalam tanda kurung `(...)`** agar jelas tidak diucapkan keras-keras. Tetap gunakan speaker dan portrait Yumo yang sesuai; jangan membuat speaker `Narrator` baru.
6. Pertahankan gameplay yang sudah ada: masuk dari main menu, prolog, pilihan kursi/toilet, eksplorasi, dua kloningan, tubuh asli di gerbong depan, timer 22.00–00.00, failure/time loop, reset, dan jalur menang. Jangan mengubah mekanik yang tidak diminta.
7. Pertahankan trigger dan timing yang sudah benar. Dialog hanya muncul sekali pada peristiwa yang sesuai, tidak memblokir kontrol pemain setelah selesai, dan tidak terpicu ulang secara tak sengaja.
8. Jalur kloningan berisi **dua kloningan total**: satu merasuki/menyamar sebagai penumpang, satu di atap kereta. Tidak boleh menambahkan kloningan di lokasi lain.
9. Event `EnemyKloningMati` pada sumber dipanggil saat salah satu kloningan mati. Pastikan dialog pengungkapan tidak berulang tanpa sengaja ketika kloningan kedua mati. Jangan merombak syarat pertarungan atau akses gerbong jika tidak perlu untuk menyambungkan dialog.
10. Jalur win hanya terpanggil ketika **tubuh asli Kurotsuki** mati sebelum 00.00. Mengalahkan kloningan tidak boleh memicu win.
11. Jangan menggambarkan atau menuliskan bahwa Kurotsuki yang membuat time loop. Kurotsuki menguasai/menelan kereta saat tengah malam. Jam antiklah yang mengembalikan Yumo ke 22.00.
12. Pertahankan nilai numerik enum yang sudah ada. Jangan menggeser ID atau mengganti enum hanya untuk mempermudah implementasi. Jika enum khusus kemenangan belum ada, gunakan pola array/handler yang kompatibel dengan sistem dialog saat ini.
13. Cari sprite yang telah disetujui di project Assets. Gunakan asset sebenarnya dan perbaiki Inspector reference yang hilang. Jangan membuat file path fiktif, jangan membuat ulang portrait tanpa alasan, dan jangan mengganti desain karakter.
14. Setelah implementasi, lakukan pemeriksaan compile/build yang tersedia dan audit jalur prolog, dua pilihan awal, kedua kloningan, tubuh asli, time loop/reset, dan win.

---

## 2. Canon cerita (acuan utama)

### Yumo
Anggota baru korps pemburu iblis. Ia ditugaskan menyelidiki dan membunuh iblis yang mengancam penumpang kereta malam. Ia membawa katana dan menerima jam tangan antik dari Ketua sebelum berangkat. Pada awal cerita, Yumo maupun pemain belum mengetahui fungsi jam itu.

### Ketua
Atasan korps pemburu iblis. Tenang, berwibawa, dan tidak mengungkapkan fungsi jam antik. Ia hanya memberikan misi serta meminta Yumo memakai jam tersebut selama bertugas.

### Kurotsuki
Iblis berpenampilan kondektur humanoid: wajah pucat, rambut hitam panjang, mata merah, topi kondektur hitam berornamen merah, dan seragam gelap berlapis. Ia menguasai kereta, menanam sihir tidur di area kursi penumpang, menciptakan dua kloningan, dan berusaha menyatukan dirinya dengan seluruh kereta.

### Dua kloningan dan tubuh asli
- **Kloningan penumpang:** merasuki/menyamar sebagai salah satu penumpang di gerbong penumpang.
- **Kloningan atap:** berada di atas kereta.
- **Tubuh asli Kurotsuki:** berada di gerbong depan, area masinis serta mesin/bahan bakar.
- Mengalahkan kloningan tidak berarti Kurotsuki asli mati dan tidak boleh mengakhiri permainan.
- Jangan membocorkan keberadaan kloningan sebelum Yumo mengalami pertemuan yang mengungkapkannya.

### Waktu dan jam antik
- Gameplay dimulai pada pukul **22.00** di Gerbong 2 Depan.
- Pada **00.00**, jika tubuh asli belum dikalahkan, Kurotsuki menyelesaikan penyatuan dengan kereta dan menelan kereta/penumpangnya ke dalam kegelapan.
- Jam antik milik Yumo kemudian memutar waktu kembali ke pukul **22.00**. Yumo mengingat apa yang terjadi sebelumnya.
- Mekanik time loop bersumber dari jam antik. Jangan pernah memberi kesan bahwa kemampuan itu merupakan kekuatan Kurotsuki.
- Jika tubuh asli dikalahkan sebelum 00.00, jalur kemenangan terjadi dan time loop tidak dijalankan.

### Pilihan awal
- **Duduk di kursi:** Yumo terkena sihir tidur yang ditanam di sekitar kursi dan kehilangan waktu. Saat bangun, seluruh penumpang tertidur dan aura iblis terasa kuat.
- **Bersembunyi di toilet:** Yumo tidak terkena sihir yang menyebar di sekitar kursi. Setelah menunggu, ia keluar dan menyadari bahwa dugaannya tepat.
- Kedua jalur bergabung kembali ke eksplorasi dan pencarian Kurotsuki.

---

## 3. Speaker enum dan sprite yang harus digunakan

**Jangan mengubah ID enum numerik yang sudah ada.** Data dari dokumen proyek mengindikasikan pemetaan berikut; periksa enum aktual di kode sebelum melakukan perubahan. ID 5 tidak dijelaskan sumber, jadi biarkan seperti adanya.

| Speaker enum / ID | Nama yang tampil di UI | Sprite/portrait | Penggunaan |
|---|---|---|---|
| `YumoDefault` (0) | `Yumo` | Portrait Yumo netral, mata terbuka | Monolog, pengamatan, berpikir, kesadaran setelah time loop |
| `YumoMarah` (1) | `Yumo` | Portrait Yumo marah/bertekad, mata terbuka dan rahang tegang | Menantang Kurotsuki, marah, tekad bertarung |
| `YumoPanik` (2) | `Yumo` | Portrait Yumo panik, mata terbuka/terbelalak | Terkejut, waktu habis, kereta ditelan, pertama kali sadar time loop |
| `YumoSenang` (3) | `Yumo` | Portrait Yumo senang/lega | Berhasil menghindari sihir dan momen lega setelah ancaman berakhir |
| `Kurotsuki` (4) | `Kurotsuki` | Portrait Kurotsuki: wajah pucat, mata merah, senyum sinis, topi kondektur | Semua dialog Kurotsuki, termasuk dialog melalui kloningan |
| `JamTanganAntikJam10` (6) | `Yumo` | Gambar jam antik dengan jarum 22.00/10.00 | Beat visual saat menunjukkan pukul 22.00 |
| `JamTanganAntikJam12` (7) | `Yumo` | Gambar jam antik dengan jarum 00.00/12.00 | Beat visual saat menunjukkan tengah malam dan sebelum rewind |
| `Yumo` (khusus prolog) | `Yumo` | Portrait Yumo netral | Laporan misi sebelum gameplay |
| `Ketua` (khusus prolog) | `Ketua` | Siluet/portrait Ketua yang telah disetujui | Menugaskan misi dan menyerahkan jam |

### Aturan penempatan sprite

- `JamTanganAntikJam10` dan `JamTanganAntikJam12` adalah beat visual yang menampilkan gambar jam. Jam bukan speaker yang benar-benar berbicara; nama di UI tetap `Yumo` sebagaimana registry proyek.
- Selama percakapan Yumo dengan Ketua, jam hanya diberikan sebagai benda yang harus dipakai selama misi; jangan jelaskan fungsi atau menyebutnya sakti. Setelah percakapan prolog selesai, monolog Yumo boleh mempertanyakan mengapa Ketua memberinya jam dan mengapa angka 10 terlihat berbeda. Ini hanya misteri visual, bukan pengungkapan fungsi time loop.
- Jangan menampilkan sprite jam 12 sebelum waktunya mencapai 00.00.
- Untuk dialog dalam hati, gunakan speaker/portrait Yumo yang sesuai. Jangan menambahkan speaker `Narrator` baru.
- Gunakan portrait/asset aktual di proyek. Nama asset dalam spesifikasi ini adalah deskripsi visual, bukan path file yang boleh diasumsikan.

---

## 4. Naskah revisi — seluruh skenario

Setiap baris di bawah ini merupakan satu elemen array. Kolom `Sprite/visual` adalah instruksi pemetaan untuk agent, bukan teks yang dibaca di layar.

### Skenario 1 — Prolog: penugasan misi

**Komponen:** `PrologManager.cs`, fase `PrologKarakter`.  
**Trigger:** otomatis sesudah pemain memilih `PLAY`.  
**Sprite:** bergantian antara Yumo netral dan Ketua.  
**Batas spoiler:** adegan ini hanya menyampaikan misi dan persiapan keberangkatan. Jangan menyebut Kurotsuki, kloningan, sihir tidur, tengah malam sebagai batas kehancuran, atau kemampuan jam.

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `Yumo` | Yumo | Yumo netral | Ketua, saya sudah datang untuk menerima penugasan. |
| 2 | `Ketua` | Ketua | Ketua | Bagus. Ada sebuah kereta malam yang membutuhkan penyelidikan dari korps kita. |
| 3 | `Yumo` | Yumo | Yumo netral | Apa yang harus saya lakukan di sana, Ketua? |
| 4 | `Ketua` | Ketua | Ketua | Naiklah ke kereta itu, selidiki gangguan yang terjadi, lalu hentikan sumber ancamannya. |
| 5 | `Yumo` | Yumo | Yumo netral | Dimengerti. Saya akan menyelesaikan tugas ini. |
| 6 | `Ketua` | Ketua | Ketua | Sebelum berangkat, bawa jam tangan antik ini. Pakailah selama menjalankan misi. |
| 7 | `Yumo` | Yumo | Yumo netral; jam boleh terlihat di tangan, tanpa close-up misterius | Jam tangan antik? Baik, Ketua. Saya akan memakainya. |
| 8 | `Ketua` | Ketua | Ketua | Berangkatlah. Tetap waspada dan jangan bertindak gegabah. |
| 9 | `Yumo` | Yumo | Yumo netral | Saya mengerti. Saya berangkat sekarang. |

**Penting:** Ketua tidak boleh menjelaskan alasan memberi jam, dan Yumo tidak boleh menebak fungsi jam. Tidak ada petunjuk eksplisit tentang time loop di sini.

### Skenario 2 — Monolog setelah prolog: jam antik yang aneh

**Komponen:** `PrologManager.cs`, fase monolog `DialogJam` yang sudah ada.  
**Trigger:** setelah percakapan Yumo dan Ketua selesai, sebelum transisi ke gameplay.  
**Tujuan naratif:** Yumo mempertanyakan alasan Ketua memberikan jam dan menyadari angka 10 tampak berbeda. Ini hanya rasa penasaran; ia belum mengetahui fungsi jam, dan dialog sama sekali tidak boleh menyebut time loop atau kekuatan supernatural.
**Sprite:** tampilkan portrait Yumo untuk monolog. Saat baris tentang angka 10 muncul, tampilkan `JamTanganAntikJam10` sebagai visual/close-up jam, tetapi nama pembicara di UI tetap `Yumo`.

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `YumoDefault` | Yumo | Portrait Yumo netral | Kenapa Ketua memberiku jam tangan antik ini? Beliau bahkan tidak menjelaskan apa pun tentangnya. |
| 2 | `YumoDefault` | Yumo | Portrait Yumo netral; monolog dalam hati | (Dan kenapa angka 10 di antara angka-angka lainnya terlihat berbeda sendiri?) |
| 3 | `JamTanganAntikJam10` | Yumo | Close-up jam antik menunjukkan angka 10 berwarna emas dan jarum pukul 22.00; jam tidak berbicara | ... |
| 4 | `YumoDefault` | Yumo | Portrait Yumo netral | Apa pun alasannya, aku tak akan menemukan jawabannya hanya dengan menatap jam ini. Fokus dulu pada misi. |
| 5 | `YumoDefault` | Yumo | Portrait Yumo netral | Saatnya berangkat. Semoga semuanya berjalan lancar. |

**Catatan implementasi:** bila `JamTanganAntikJam10` saat ini merupakan enum visual yang membuat baris dialog sendiri, pertahankan pola project tersebut. Jangan menampilkan simbol “...” sebagai dialog suara jam jika sistem memungkinkan beat visual tanpa teks; baris ke-3 pada tabel ini berarti *visual beat* jam, bukan jam berbicara. Jika struktur array mengharuskan setiap elemen berisi teks, gunakan teks kosong/whitespace sesuai pola valid project dan tampilkan visual jam tanpa bubble.

**Transisi:** fade ke gameplay. Yumo mulai di Gerbong 2 Depan pada pukul 22.00. Jangan munculkan time-loop, jam bergetar, atau gambar jam 12 di prolog.

### Skenario 3 — Interaksi kursi: pilihan duduk

**Komponen:** `Dialogue.cs`, array `_dudukDialogLines` / skenario `Duduk`.  
**Trigger:** pemain menekan `E` di area kursi.  
**Sprite:** `YumoDefault`.

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `YumoDefault` | Yumo | Yumo netral | Aku duduk sebentar saja. Dari sini aku bisa mengamati keadaan gerbong. |
| 2 | `YumoDefault` | Yumo | Yumo netral | Kalau ada sesuatu yang mencurigakan, aku pasti akan menyadarinya. |

**Setelahnya:** jalankan transisi sihir tidur dan perpindahan waktu sesuai implementasi proyek. Yumo tertidur tanpa menyadari penyebabnya. Kemudian panggil Skenario 5.

### Skenario 4 — Interaksi toilet: strategi setelah time loop pertama

**Komponen:** `Dialogue.cs`, array `_toiletDialogLines` / skenario `Toilet`.  
**Trigger utama:** pemain menekan `E` di area toilet setelah Yumo setidaknya sekali mengalami time loop dan kembali ke pukul 22.00.  
**Prasyarat naratif:** Yumo mengingat percobaan sebelumnya: ia duduk di kursi, terkena sihir tidur, kehilangan waktu, dan akhirnya gagal sebelum tengah malam. Karena itu, kali ini ia sengaja menghindari kursi dan menunggu di toilet sampai sihir tidur selesai dilancarkan.  
**Sprite:** `YumoDefault`; baris dalam hati tetap memakai portrait Yumo dan teks diberi tanda kurung.

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `YumoDefault` | Yumo | Portrait Yumo netral, serius | (Di percobaan sebelumnya, aku duduk di salah satu kursi... lalu sihir itu membuatku tertidur tanpa kusadari.) |
| 2 | `YumoDefault` | Yumo | Portrait Yumo netral; monolog dalam hati | (Aku tak akan mengulangi kesalahan itu. Kalau aku duduk lagi, aku bisa kehilangan waktu yang berharga.) |
| 3 | `YumoDefault` | Yumo | Portrait Yumo netral, berpikir | (Sihirnya tampaknya ditanam di sekitar tempat duduk. Toilet ini seharusnya berada di luar jangkauannya.) |
| 4 | `YumoDefault` | Yumo | Portrait Yumo netral | Aku akan bersembunyi di sini sampai sihir tidur itu selesai dilancarkan. Setelah itu, barulah aku keluar dan bergerak. |

**Aturan kontinuitas penting:** baris di atas khusus untuk jalur setelah setidaknya satu time loop. Jika proyek masih memungkinkan pemain berinteraksi dengan toilet pada percobaan pertama sebelum pernah mengalami time loop, jangan tampilkan ingatan palsu. Buat varian awal yang singkat/netral untuk kondisi `timeLoopCount == 0`, dan tampilkan naskah utama di tabel ini saat `timeLoopCount >= 1`. Gunakan variabel penghitung loop/state yang sudah ada bila tersedia; jangan menambah sistem besar hanya untuk kondisi ini.

**Setelahnya:** jalankan transisi waktu dan sihir tidur yang sudah ada. Yumo tetap sadar di dalam toilet dan keluar setelah sihir selesai dilancarkan. Kemudian panggil Skenario 6, dengan dialog setelah toilet menyesuaikan fakta bahwa ia sengaja menjalankan strategi dari percobaan sebelumnya.

### Skenario 5 — Setelah duduk: Yumo terbangun dari sihir tidur

**Komponen:** `Dialogue.cs`, `_setelahDudukDialogLines` / `SetelahDuduk`.  
**Trigger:** otomatis setelah transisi duduk selesai dan Yumo terbangun.  
**Sprite:** Yumo panik, lalu marah/bertekad.

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `YumoPanik` | Yumo | Ekspresi panik | Hah?! Aku tertidur?! Kapan aku tertidur?! |
| 2 | `YumoPanik` | Yumo | Ekspresi panik | Semua penumpang juga tidak sadarkan diri... apa yang terjadi di sini? |
| 3 | `YumoPanik` | Yumo | Ekspresi panik | Tunggu... sudah selarut ini?! Aku kehilangan banyak waktu! |
| 4 | `YumoDefault` | Yumo | Ekspresi netral serius | Kursi-kursi ini... apa ada sesuatu yang memengaruhi orang yang duduk di sini? |
| 5 | `YumoMarah` | Yumo | Ekspresi marah/tekad | Ini bukan kebetulan. Ada iblis di kereta ini dan dia sudah mulai bergerak. |
| 6 | `YumoMarah` | Yumo | Ekspresi marah/tekad | Aku harus menemukannya sebelum terlambat. Tidak ada waktu untuk disia-siakan lagi! |

**Catatan:** jangan menyebut time loop pada cabang ini. Yumo hanya tahu ia kehilangan waktu akibat tertidur dan harus segera bertindak.

### Skenario 6 — Setelah toilet: Yumo berhasil menghindari sihir tidur

**Komponen:** `Dialogue.cs`, `_setelahToiletDialogLines` / `SetelahToilet`.  
**Trigger:** otomatis saat Yumo keluar dari toilet dan melihat penumpang tertidur.  
**Sprite:** netral, senang/lega, lalu tekad.

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `YumoDefault` | Yumo | Ekspresi netral | Sudah cukup lama. Aku harus melihat keadaan gerbong sekarang. |
| 2 | `YumoSenang` | Yumo | Ekspresi lega | Seperti dugaanku... semua orang yang duduk di kursi tertidur, tetapi aku baik-baik saja. |
| 3 | `YumoDefault` | Yumo | Ekspresi netral serius | Berarti pengaruhnya memang berkaitan dengan area tempat duduk. |
| 4 | `YumoMarah` | Yumo | Ekspresi bertekad | Siapa pun pelakunya, aku harus menemukannya sebelum semua penumpang menjadi korban. |

**Catatan:** Yumo berhasil menghindari sihir; jangan menyatakan ia sudah mengetahui lokasi tubuh asli atau rahasia kloningan.

### Skenario 7 — Konfrontasi kloningan penumpang

**Komponen:** `Dialogue.cs`, `_enemyKloning1DialogLines` / `EnemyKloning1`.  
**Trigger:** pemain menekan `E` pada penumpang yang mencurigakan dan memiliki aura gelap.  
**Sprite:** Yumo netral mengindra aura, Yumo marah saat menantang, Kurotsuki untuk suara iblis. Di tahap ini Yumo baru menemukan wujud yang merasuki/menyamar sebagai penumpang.

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `YumoDefault` | Yumo | Ekspresi mengamati; monolog batin | (Aura ini... bukan milik manusia biasa. Ada sesuatu di dalam tubuh orang itu.) |
| 2 | `YumoMarah` | Yumo | Ekspresi marah | Hei! Aku tahu kau mendengarku. Keluar dari tubuh orang itu! |
| 3 | `Kurotsuki` | Kurotsuki | Senyum sinis | Hm. Indramu lumayan tajam, pemburu muda. |
| 4 | `YumoMarah` | Yumo | Ekspresi marah | Lepaskan dia! Jangan jadikan penumpang tak bersalah sebagai tempat persembunyianmu! |
| 5 | `Kurotsuki` | Kurotsuki | Senyum sinis | Kau datang untuk menyelamatkan mereka? Kalau begitu, cobalah bertahan hidup lebih dulu. |
| 6 | `YumoMarah` | Yumo | Ekspresi bertekad | Aku akan menghentikanmu sekarang! |
| 7 | `Kurotsuki` | Kurotsuki | Senyum sinis | Mari kita lihat berapa lama tekadmu bertahan. |

**Transisi:** mulai battle kloningan penumpang menggunakan sistem yang tersedia. Dialog ini adalah pengungkapan pertama tentang wujud yang bukan penumpang biasa; jangan memunculkan informasi ini sebelumnya.

### Skenario 8 — Konfrontasi kloningan di atap kereta

**Komponen:** `Dialogue.cs`, `_enemyKloning2DialogLines` / `EnemyKloning2`.  
**Trigger:** Yumo naik ke `GerbongAtas` dan mendekati musuh.  
**Sprite:** Yumo marah/panik sesuai baris, Kurotsuki untuk kloningan atap.
**Aturan urutan:** naskah ini tidak boleh mengasumsikan Yumo sudah lebih dahulu bertemu kloningan penumpang. Pemain dapat mencapai atap sebelum atau sesudah konfrontasi di gerbong, jadi dialog harus tetap masuk akal dalam kedua urutan.

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `YumoMarah` | Yumo | Ekspresi bertekad | Ketemu juga kau! Jadi ini yang bersembunyi di atas kereta! |
| 2 | `Kurotsuki` | Kurotsuki | Senyum mengejek | Hm. Kau ternyata lebih gigih daripada yang kukira, pemburu muda. |
| 3 | `YumoDefault` | Yumo | Ekspresi curiga | Apa yang sedang kau lakukan di sini? Apa hubunganmu dengan kejadian di kereta ini? |
| 4 | `Kurotsuki` | Kurotsuki | Senyum sinis | Kau mencari jawaban, tetapi waktu terus berjalan. Kau sebaiknya lebih khawatir tentang apa yang akan terjadi saat waktunya habis. |
| 5 | `YumoPanik` | Yumo | Ekspresi terkejut | Apa maksudmu? Apa yang akan terjadi pada penumpang saat tengah malam tiba? |
| 6 | `Kurotsuki` | Kurotsuki | Senyum mengancam | Kau akan melihat sendiri... jika masih sempat. |
| 7 | `YumoMarah` | Yumo | Ekspresi bertekad | Berhenti menghindar dan hadapi aku! Aku akan menghentikanmu! |

**Transisi:** mulai battle kloningan atap. Jangan menyebut bahwa auranya sama dengan sosok di gerbong, jangan mengatakan Yumo pernah melihat wujudnya sebelumnya, dan jangan membuat Kurotsuki mengaku soal kloningan secara eksplisit sebelum alur cerita mengungkap fakta itu. Tidak boleh ada klaim bahwa Kurotsuki punya kekuatan time loop.

### Skenario 9 — Salah satu kloningan dikalahkan

**Komponen:** `Dialogue.cs`, `_enemyKloningMatiDialogLines` / `EnemyKloningMati`.  
**Trigger:** satu kali pada momen yang sesuai setelah salah satu kloningan mati, sesuai perilaku trigger aktual.  
**Sprite:** Yumo marah/netral, lalu Kurotsuki sebagai suara yang tertinggal/mengejek.

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `YumoMarah` | Yumo | Ekspresi bertekad | Wujudnya sudah hancur... tapi kenapa auranya belum benar-benar hilang? |
| 2 | `YumoDefault` | Yumo | Ekspresi berpikir | Benar. Ini bukan tubuh yang kucari. Aku masih harus menemukan sumber aura yang sebenarnya. |
| 3 | `Kurotsuki` | Kurotsuki | Portrait/suara sinis | Baru sekarang kau menyadarinya? Wujud yang kau kalahkan hanyalah tiruan. |
| 4 | `YumoPanik` | Yumo | Ekspresi cemas | Jadi aku belum menghentikanmu... dan waktu terus berjalan! |
| 5 | `Kurotsuki` | Kurotsuki | Senyum mengejek | Cari aku kalau bisa. Setiap detik yang kau buang mendekatkan kereta ini pada malam terakhirnya. |
| 6 | `YumoDefault` | Yumo | Ekspresi fokus; monolog batin | (Aura terkuat itu mengarah ke gerbong depan. Aku harus memeriksanya sekarang.) |

**Transisi:** buka/aktifkan akses pencarian menuju tubuh asli sesuai arsitektur proyek. Pastikan event ini tidak memutar dialog dua kali secara tak sengaja saat kloningan kedua dikalahkan.

### Skenario 10 — Mendekati gerbong depan

**Komponen:** `Dialogue.cs`, `_enemyRealDialogLines` atau padanannya / `EnemyRealDialogue`.  
**Trigger:** trigger pendekatan pertama menuju gerbong masinis/mesin.  
**Sprite:** Yumo netral, kemudian bertekad.

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `YumoDefault` | Yumo | Ekspresi waspada; monolog batin | (Aura iblisnya makin kuat... sampai-sampai sulit bernapas di dekat gerbong ini.) |
| 2 | `YumoDefault` | Yumo | Ekspresi fokus; monolog batin | (Suara mesin masih terdengar, tetapi ada sesuatu yang terasa salah di balik pintu itu.) |
| 3 | `YumoMarah` | Yumo | Ekspresi bertekad | Apa pun yang menungguku di depan, aku harus menghentikannya sebelum tengah malam. |

**Transisi:** trigger kedua tetap bertugas memunculkan tubuh asli. Jangan langsung memulai battle jika dialog kemunculan belum selesai.

### Skenario 11 — Tubuh asli Kurotsuki muncul dan menyerang

**Komponen:** `Dialogue.cs`, `_enemyRealBattleDialogLines` / `EnemyRealBattle`.  
**Trigger:** trigger kedua di gerbong depan. Kurotsuki asli muncul dan melakukan surprise attack.  
**Sprite:** Kurotsuki asli, Yumo marah, dan Yumo panik jika barisnya memang menunjukkan keterkejutan.

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `Kurotsuki` | Kurotsuki | Senyum sinis; tubuh asli tampil di scene | Akhirnya kau sampai juga, Yumo. Aku mulai bosan menunggu. |
| 2 | `YumoMarah` | Yumo | Ekspresi marah/bertekad | Kurotsuki! Aku sudah mengikutimu sampai ke sini. Lepaskan kereta ini! |
| 3 | `Kurotsuki` | Kurotsuki | Senyum sinis | Lepaskan? Aku hanya sedang mengambil apa yang sudah berada dalam genggamanku. |
| 4 | `YumoPanik` | Yumo | Ekspresi terkejut | Aura ini... jauh lebih kuat daripada semua yang kutemui sebelumnya! |
| 5 | `Kurotsuki` | Kurotsuki | Senyum mengancam | Tengah malam semakin dekat. Setelah penyatuan ini selesai, tak ada seorang pun yang bisa melarikan diri. |
| 6 | `YumoMarah` | Yumo | Ekspresi bertekad | Aku tidak peduli seberapa kuat dirimu. Aku akan menghentikanmu di sini! |
| 7 | `Kurotsuki` | Kurotsuki | Senyum tajam | Kalau begitu, bertahanlah dari seranganku! |

**Transisi:** jalankan animasi surprise attack yang telah tersedia, kemudian mulai final battle. Jangan menambah sistem cutscene kompleks jika cukup dengan animasi/transisi yang ada.

### Skenario 12 — Time loop: pukul 00.00, kereta ditelan kegelapan

**Komponen:** `TimeLoopDialogue.cs`, `_timeLoopDialogLines`.  
**Trigger:** timer mencapai 00.00 ketika tubuh asli belum dikalahkan; hentikan kontrol dan mulai transisi gelap.  
**Sprite:** `JamTanganAntikJam12`, Yumo panik, dan Kurotsuki.  
**Aturan:** dalam skenario ini Kurotsuki menyelesaikan penguasaan kereta; ia tidak menyebabkan time loop.

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `JamTanganAntikJam12` | Yumo | Close-up jam menunjukkan 00.00/12 | Jarumnya... tepat di angka dua belas. |
| 2 | `YumoPanik` | Yumo | Ekspresi panik | Apa yang terjadi?! Kegelapan merambat ke seluruh gerbong! |
| 3 | `Kurotsuki` | Kurotsuki | Kurotsuki dengan aura menguasai kereta | Terlambat, Yumo. Tengah malam telah tiba. Kereta ini akhirnya menjadi milikku sepenuhnya! |
| 4 | `YumoPanik` | Yumo | Ekspresi panik | Tidak! Para penumpang... aku gagal menyelamatkan mereka! |
| 5 | `Kurotsuki` | Kurotsuki | Senyum kejam | Mereka akan lenyap bersama kereta ini. Dan kau tak akan mampu menghentikannya. |
| 6 | `YumoPanik` | Yumo | Ekspresi panik, mulai ditelan gelap | Aku... tak bisa bergerak... semuanya menjadi gelap...! |

**Transisi:** tutup dialog, lalu tampilkan tiga panel kegagalan selama durasi yang digunakan proyek (acuan awal sekitar 3 detik per gambar). Jangan menampilkan win panel di jalur ini. Adegan kegagalan tidak boleh menyatakan bahwa Kurotsuki menarik Yumo kembali ke masa lalu.

Urutan visual kegagalan yang telah dibuat:
1. `Midnight_Rewind_01_Train_Taken_Over_1920x1080.png`
2. `Midnight_Rewind_02_Yumo_Defeated_1920x1080.png`
3. `Midnight_Rewind_03_Time_Rewind_2200_1920x1080.png`

Cari referensi asset aktual di proyek sebelum mengubah import atau path.

### Skenario 13 — Jam antik mulai memutar waktu mundur

**Komponen:** `TimeLoopDialogue.cs`, `_dialogResetTimeLines`.  
**Trigger:** setelah urutan visual kegagalan selesai, saat transisi gelap/rewind berlangsung.  
**Sprite:** mulai dengan `JamTanganAntikJam12`, kemudian Yumo panik.

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `JamTanganAntikJam12` | Yumo | Close-up jam di pukul 12; jarum mulai bergerak balik | Tunggu... jam antik ini bergetar! Jarumnya mulai berputar mundur! |
| 2 | `YumoPanik` | Yumo | Portrait panik; cahaya biru/efek waktu jika sudah tersedia | Apa yang terjadi?! Bukankah semuanya sudah berakhir?! |
| 3 | `YumoPanik` | Yumo | Portrait panik | Suaranya... cahayanya... semuanya bergerak ke belakang! |
| 4 | `YumoPanik` | Yumo | Portrait panik, lalu fade | Jam ini... apa kau sedang membawaku kembali?! |

**Transisi:** lakukan reset waktu dan gameplay ke keadaan awal 22.00, termasuk posisi, musuh, state battle, aura, interaksi, dan state sihir sesuai implementasi. Jangan memberi kemampuan rewind kepada Kurotsuki atau memanggil time loop dari event kematian kloningan.

### Skenario 14 — Spawn ulang pada pukul 22.00: Yumo menyadari time loop

**Komponen:** `TimeLoopDialogue.cs`, `_dialogSpawnUlangLines`.  
**Trigger:** setelah reset dan fade selesai; Yumo kembali ke Gerbong 2 Depan.  
**Sprite:** `JamTanganAntikJam10`, Yumo panik, Yumo netral, kemudian bertekad.

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `JamTanganAntikJam10` | Yumo | Close-up jam menunjukkan 22.00/10 | Pukul sepuluh malam... jarumnya kembali ke posisi ini. |
| 2 | `YumoPanik` | Yumo | Ekspresi panik | Aku kembali ke gerbong kedua?! Aku baru saja melihat seluruh kereta ditelan kegelapan! |
| 3 | `YumoDefault` | Yumo | Ekspresi serius, mulai menyusun pikiran | Ingatanku masih utuh. Jadi apa yang kualami tadi benar-benar terjadi. |
| 4 | `YumoDefault` | Yumo | Ekspresi memandang jam / portrait netral | Aku mengingat jam ini saat semuanya mulai gelap... lalu jarumnya berputar mundur. |
| 5 | `YumoDefault` | Yumo | Ekspresi memahami sesuatu | Bukan Kurotsuki yang mengembalikan waktu. Jam antik ini yang membawaku kembali ke pukul sepuluh! |
| 6 | `YumoMarah` | Yumo | Ekspresi bertekad | Aku masih punya kesempatan. Kali ini aku tak akan membiarkan waktu terbuang begitu saja. |
| 7 | `YumoMarah` | Yumo | Ekspresi bertekad | Aku harus menghindari sihir tidur, menemukan tubuh asli Kurotsuki, lalu mengalahkannya sebelum tengah malam! |

**Transisi:** pulihkan kontrol pada pemain. Jangan memilih kursi atau toilet secara otomatis; pilihan harus tetap di tangan pemain. Ingatan Yumo tetap tersimpan setelah time loop, tetapi state musuh/waktu kembali sesuai aturan gameplay.

### Skenario 15 — WIN: tubuh asli Kurotsuki dikalahkan sebelum 00.00

**Komponen:** sambungkan ke sistem dialog yang ada, atau tambahkan array/handler win dengan pola proyek jika memang belum ada.  
**Trigger:** hanya sesudah HP tubuh asli Kurotsuki mencapai 0 sebelum timer 00.00 dan animasi kematiannya selesai.  
**Sprite:** Kurotsuki untuk dialog terakhir, Yumo marah/bertekad, kemudian Yumo senang/netral.  
**Jangan menjalankan time loop pada jalur win.**

| No | Speaker enum | Nama UI | Sprite/visual | Teks dialog |
|---:|---|---|---|---|
| 1 | `Kurotsuki` | Kurotsuki | Wujud asli mulai terurai / ekspresi terkejut | Tidak...! Penyatuanku dengan kereta... terputus?! |
| 2 | `YumoMarah` | Yumo | Ekspresi bertekad, katana siap | Berakhirlah, Kurotsuki! Kereta ini dan semua penumpangnya bukan milikmu! |
| 3 | `Kurotsuki` | Kurotsuki | Senyum runtuh / ekspresi terkejut jika tersedia | Mustahil... waktunya belum habis... bagaimana kau bisa menghentikanku?! |
| 4 | `YumoDefault` | Yumo | Ekspresi serius; boleh diselingi visual jam tanpa close-up berlebihan | Jarum jam belum mencapai dua belas. Aku berhasil menghentikannya tepat waktu. |
| 5 | `Kurotsuki` | Kurotsuki | Wujud terurai menjadi aura merah-hitam | Aku... tak akan lenyap begitu saja...! |
| 6 | `YumoSenang` | Yumo | Ekspresi lega/senang | Sudah selesai... akhirnya aura itu menghilang. |
| 7 | `YumoDefault` | Yumo | Ekspresi netral, mulai tenang | Para penumpang harus segera diperiksa. Yang penting mereka masih punya kesempatan untuk selamat. |
| 8 | `YumoDefault` | Yumo | Ekspresi netral | Ketua memberiku jam ini tanpa penjelasan. Setelah semua aman, aku harus mencari tahu asal-usulnya. |

**Transisi kemenangan:** setelah dialog terakhir dan animasi kematian Kurotsuki tuntas, pertahankan jeda singkat yang memang digunakan proyek. Tampilkan `Midnight_Rewind_Win_Panel_1920x1080.png`, pertahankan durasi panel win yang ada (acuan awal sekitar 3 detik), lalu fade out dan kembali ke main menu. Jangan menggandakan durasi jeda jika handler win sudah memilikinya.

---

## 5. Peta skenario dan hasil setelah dialog

| Urutan | Skenario | Trigger | Hasil |
|---:|---|---|---|
| 1 | `PrologKarakter` | Setelah Play | Penugasan misi dan penyerahan jam; tidak ada spoiler jam/kloningan |
| 2 | `DialogJam` / persiapan | Prolog selesai | Transisi ke Gerbong 2 Depan, pukul 22.00 |
| 3 | `Duduk` | Tekan E di kursi | Yumo tertidur; lanjut `SetelahDuduk` |
| 4 | `Toilet` | Tekan E di toilet | Yumo terhindar dari sihir; lanjut `SetelahToilet` |
| 5 | `SetelahDuduk` | Yumo terbangun | Lanjut eksplorasi |
| 6 | `SetelahToilet` | Yumo keluar dari toilet | Lanjut eksplorasi |
| 7 | `EnemyKloning1` | Interaksi pada penumpang mencurigakan | Battle kloningan penumpang |
| 8 | `EnemyKloning2` | Mendekati kloningan di atap | Battle kloningan atap |
| 9 | `EnemyKloningMati` | Salah satu kloningan mati, sesuai trigger | Ungkap wujud palsu; jangan memicu win |
| 10 | `EnemyRealDialogue` | Trigger pertama menuju gerbong depan | Firasat Yumo |
| 11 | `EnemyRealBattle` | Trigger kedua di gerbong depan | Konfrontasi dan serangan kejutan; final battle |
| 12 | `TimeLoop` | 00.00 sebelum tubuh asli mati | Kegelapan, dialog gagal, panel failure |
| 13 | `ResetTime` | Panel failure selesai | Jam berputar mundur; reset state ke 22.00 |
| 14 | `SpawnUlang` | Yumo kembali di Gerbong 2 | Yumo mengenali kemampuan jam, lalu kontrol kembali |
| 15 | `Win` | Tubuh asli mati sebelum 00.00 | Dialog kemenangan, win panel, kembali ke main menu |

---

## 6. Checklist sprite dan validasi teknis

- [ ] Percakapan prolog hanya menampilkan penugasan dan pemberian jam antik tanpa penjelasan fungsi jam atau spoiler kloningan; monolog setelah prolog mempertanyakan pemberian jam dan angka 10 tanpa mengungkap rahasianya.
- [ ] Dialog jam di prolog tidak menyatakan angka 10 spesial atau menyebut kemampuan supernatural.
- [ ] Tidak ada dialog yang mengatakan Kurotsuki adalah penyebab time loop. Dialog setelah reset secara jelas menyatakan jam antiklah yang membawa Yumo kembali.
- [ ] Semua skenario dan array dialog lama yang terkait telah diperbarui; tidak ada string lama yang tersisa di jalur alternatif/array duplikat.
- [ ] `YumoDefault`, `YumoMarah`, `YumoPanik`, `YumoSenang`, `Kurotsuki`, `JamTanganAntikJam10`, `JamTanganAntikJam12`, `Yumo`, dan `Ketua` dipetakan ke sprite yang benar.
- [ ] Speaker jam mempertahankan nama UI `Yumo`, bukan membuat jam terlihat berbicara.
- [ ] Sprite jam 10 hanya pada pukul 22.00; sprite jam 12 hanya ketika menunjukkan 00.00 dan rewind.
- [ ] Portrait Kurotsuki konsisten menggunakan desain kondektur humanoid pucat bermata merah yang telah disetujui.
- [ ] Hanya ada dua kloningan: penumpang dan atap. Tidak menambah lokasi kloningan lain.
- [ ] Event dialog kloningan tidak berulang tanpa sengaja ketika kloningan kedua mati.
- [ ] Mengalahkan kloningan tidak memicu win. Win hanya pada tubuh asli yang mati sebelum 00.00.
- [ ] Failure/time loop hanya terpicu saat timer mencapai 00.00 dan tubuh asli belum dikalahkan.
- [ ] Reset menata kembali waktu/posisi/state gameplay ke 22.00 namun mempertahankan ingatan Yumo untuk dialog spawn ulang.
- [ ] Cabang kursi dan toilet tetap terpisah, menyampaikan hasil yang berbeda, lalu bergabung kembali ke eksplorasi.
- [ ] Win panel hanya diputar pada jalur menang; tiga panel kegagalan hanya pada jalur time loop.
- [ ] Referensi sprite valid, tidak ada `Missing (Sprite)`, tidak ada enum numerik bergeser, dan tidak ada compile error baru.
- [ ] Uji alur minimal: prolog, duduk → terbangun, toilet → lolos sihir, kedua kloningan, tubuh asli, gagal 00.00 → rewind → spawn ulang, serta menang sebelum 00.00.

**Instruksi akhir untuk AI agent:** lakukan perubahan langsung di proyek Unity. Setelah selesai, laporkan file yang diubah, perubahan speaker/sprite yang dilakukan, dan hasil pemeriksaan compile serta uji alur. Jangan hanya memberi saran, rencana, atau kode contoh.

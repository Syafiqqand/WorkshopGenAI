# PANDUAN LENGKAP & REKAPITULASI DIALOG CERITA: TRAIN TIME LOOP HORROR

Dokumen ini berisi analisis lengkap seluruh alur cerita, trigger, karakter/speaker, serta isi dialog game saat ini. Dokumen ini dirancang khusus agar dapat langsung diberikan kepada AI (LLM) untuk menulis ulang seluruh dialog cerita game agar narasi lebih dramatis, seru, dan mudah dipahami oleh pemain.

---

## DAFTAR ISI
1. [Latar Belakang Cerita (Lore & Synopsis)](#1-latar-belakang-cerita-lore--synopsis)
2. [Daftar Karakter & Speaker Registry](#2-daftar-karakter--speaker-registry)
3. [Peta Alur Permainan (Game Flowchart)](#3-peta-alur-permainan-game-flowchart)
4. [Daftar Skenario Dialog & Trigger](#4-daftar-skenario-dialog--trigger)
   - [Skenario 1: Prolog - Laporan Misi (PrologManager)](#skenario-1-prolog---laporan-misi)
   - [Skenario 2: Prolog - Monolog Jam Antik (PrologManager)](#skenario-2-prolog---monolog-jam-antik)
   - [Skenario 3: Pilihan Duduk di Kursi (Dialogue.Duduk)](#skenario-3-pilihan-duduk-di-kursi)
   - [Skenario 4: Pilihan Sembunyi di Toilet (Dialogue.Toilet)](#skenario-4-pilihan-sembunyi-di-toilet)
   - [Skenario 5: Setelah Duduk & Penumpang Tertidur (Dialogue.SetelahDuduk)](#skenario-5-setelah-duduk--penumpang-tertidur)
   - [Skenario 6: Setelah Toilet & Lolos Sihir Tidur (Dialogue.SetelahToilet)](#skenario-6-setelah-toilet--lolos-sihir-tidur)
   - [Skenario 7: Konfrontasi Enemy Kloningan 1 (Dialogue.EnemyKloning1)](#skenario-7-konfrontasi-enemy-kloningan-1)
   - [Skenario 8: Konfrontasi Enemy Kloningan 2 di Atap (Dialogue.EnemyKloning2)](#skenario-8-konfrontasi-enemy-kloningan-2-di-atap)
   - [Skenario 9: Enemy Kloning Mati (Dialogue.EnemyKloningMati)](#skenario-9-enemy-kloning-mati)
   - [Skenario 10: Mendekati Gerbong Depan / Enemy Real (Dialogue.EnemyRealDialogue)](#skenario-10-mendekati-gerbong-depan--enemy-real)
   - [Skenario 11: Kemunculan Enemy Real & Surprise Attack (Dialogue.EnemyRealBattle)](#skenario-11-kemunculan-enemy-real--surprise-attack)
   - [Skenario 12: Time Loop - Kegelapan Jam 12 Malam (TimeLoopDialogue.Bagian1)](#skenario-12-time-loop---kegelapan-jam-12-malam)
   - [Skenario 13: Time Loop - Jarum Berputar Mundur (TimeLoopDialogue.ResetTime)](#skenario-13-time-loop---jarum-berputar-mundur)
   - [Skenario 14: Time Loop - Spawn Ulang di Jam 10 Malam (TimeLoopDialogue.SpawnUlang)](#skenario-14-time-loop---spawn-ulang-di-jam-10-malam)
5. [Instruksi Format Output untuk AI Narrative Writer](#5-instruksi-format-output-untuk-ai-narrative-writer)

---

## 1. LATAR BELAKANG CERITA (LORE & SYNOPSIS)

- **Genre**: Horror, Mystery, Time Loop, 2D Action Combat.
- **Protagonis**: **Yumo**, seorang anggota baru di korps pemburu iblis yang ditugaskan dalam misi penyelidikan di sebuah kereta malam misterius.
- **Antagonis**: **Kurotsuki**, iblis licik dan kuat yang merasuki kereta. Kurotsuki menanam sihir tidur di area kursi gerbong untuk melumpuhkan seluruh penumpang manusia, menciptakan tubuh-tubuh kloningan palsu untuk mengecoh pemburu, dan sedang dalam proses menyatukan dirinya dengan seluruh badan kereta.
- **Batas Waktu (The Midnight Doom)**:
  Pukul **10:00 PM** adalah saat Yumo tiba di kereta. Tepat pada pukul **12:00 AM (00:00 malam)**, proses penyatuan Kurotsuki dengan kereta selesai sempurna. Jika Yumo belum berhasil membunuh tubuh asli Kurotsuki sebelum tengah malam, Kurotsuki akan menelan seisi kereta ke dalam kegelapan abadi.
- **Benda Pusaka (Jam Tangan Antik)**:
  Sebelum berangkat misi, Ketua memberi Yumo sebuah jam tangan antik unik di mana angka 10 terlihat berbeda. Jam tangan ini ternyata memiliki kekuatan memutar balik waktu (Time Loop) ketika kematian atau kegelapan tengah malam tiba, mengembalikan Yumo ke jam 10:00 PM di Gerbong 2 Depan dengan ingatan yang tetap utuh.

---

## 2. DAFTAR KARAKTER & SPEAKER REGISTRY

Saat sistem dialog memutar baris percakapan, nama pembicara dan gambar wajah (avatar/sprite) akan otomatis berganti sesuai speaker yang dipilih.

| ID Speaker (Enum) | Nama Pembicara di UI | Deskripsi & Visual Sprite yang Tampil | Emosi / Penggunaan |
| :--- | :--- | :--- | :--- |
| `YumoDefault` (0) | **Yumo** | Sprite Yumo ekspresi tenang / netral | Berpikir logis, monolog santai, dialog normal |
| `YumoMarah` (1) | **Yumo** | Sprite Yumo ekspresi marah / gigi terkatup | Konfrontasi iblis, tekad bulat, saat bertarung |
| `YumoPanik` (2) | **Yumo** | Sprite Yumo ekspresi panik / mata terbelalak | Terkejut, saat jam meloncat, kereta lenyap, tersadar |
| `YumoSenang` (3) | **Yumo** | Sprite Yumo ekspresi senang / tersenyum lega | Dugaannya benar, berhasil lolos dari jebakan sihir |
| `Kurotsuki` (4) | **Kurotsuki** | Sprite Kurotsuki (wajah iblis bertanduk / menyeramkan) | Mengejek, licik, sombong, mengintimidasi Yumo |
| `JamTanganAntikJam10` (6) | **Yumo** | Sprite gambar jam tangan antik jarum pukul 10 | Narasi melihat jam tangan menunjuk jam 10 malam |
| `JamTanganAntikJam12` (7) | **Yumo** | Sprite gambar jam tangan antik jarum pukul 12 | Narasi melihat jam tangan bergetar di jam 12 malam |
| `Ketua` *(Khusus Prolog)* | **Ketua** | Sprite Ketua / atasan korps pemburu iblis | Berwibawa, misterius, memberi nasihat & jam antik |

---

## 3. PETA ALUR PERMAINAN (GAME FLOWCHART)

```mermaid
flowchart TD
    A[Main Menu - Klik Play] --> B[Prolog: Laporan Misi ke Ketua]
    B --> C[Prolog: Penyerahan & Monolog Jam Antik]
    C --> D[Transisi ke Gameplay - Jam 10:00 PM di Gerbong 2 Depan]
    
    D --> E{Pilihan Interaksi Pemain}
    E -- Interaksi Kursi --> F[Duduk di Kursi: Yumo Tertidur]
    E -- Interaksi Toilet --> G[Sembunyi di Toilet: Lolos Sihir]
    
    F --> H[Layar Gelap -> Waktu Meloncat -> Penumpang Tertidur & Aura Iblis Muncul]
    G --> I[Layar Gelap -> Waktu Maju -> Yumo Keluar dari Toilet]
    
    H --> J[Dialog SetelahDuduk: Yumo Panik Ketiduran]
    I --> K[Dialog SetelahToilet: Yumo Lega Strateginya Berhasil]
    
    J & K --> L[Eksplorasi Gerbong & Menghadapi Kloningan Iblis]
    
    L -- Gerbong Bawah --> M[Interaksi Enemy Kloningan 1 -> Battle]
    L -- Atap Gerbong --> N[Mendekati Enemy Kloningan 2 di Atap -> Battle]
    
    M & N --> O[Salah Satu Kloningan Mati -> Dialog EnemyKloningMati]
    O --> P[Aura Iblis Pekat Terbuka Menuju Gerbong Depan]
    
    P --> Q[Trigger 1: Dialog Firasat Enemy Real]
    Q --> R[Trigger 2: Enemy Real Spawn + Surprise Attack]
    R --> S[Dialog Konfrontasi Sebelum Final Battle]
    S --> T[Final Battle Melawan Tubuh Asli Kurotsuki]
    
    T -- Waktu Mencapai 00:00 AM --> U[SKENARIO TIME LOOP]
    U --> U1[Layar Gelap -> Dialog Time Loop Jam 12]
    U1 --> U2[Urutan Gambar Game Over 3 Detik Per Gambar]
    U2 --> U3[Dialog Reset Time: Jarum Jam Berputar Mundur]
    U3 --> U4[Spawn Ulang di Gerbong 2 Depan Jam 10:00 PM]
    U4 --> U5[Dialog Spawn Ulang: Sadar Mengulang Waktu]
    U5 --> D
    
    T -- Berhasil Membunuh Enemy Real --> V[Animasi Kematian Kurotsuki Tuntas]
    V --> W[Jeda 2 Detik -> Win Panel Fade In]
    W --> X[Win Panel Tampil 3 Detik -> Fade Out -> Main Menu]
```

---

## 4. DAFTAR SKENARIO DIALOG & TRIGGER

Di bawah ini adalah rincian teks dialog asli yang saat ini digunakan di game, beserta konteks trigger dan tujuannya.

---

### Skenario 1: Prolog - Laporan Misi
- **Komponen / Lokasi**: `PrologManager.cs` (Phase 1: `PrologKarakter`).
- **Trigger**: Dimainkan otomatis saat scene `Gameplay` pertama kali dimuat dari Main Menu.
- **Latar Tempat**: Markas Pemburu Iblis sebelum Yumo naik ke kereta.
- **Karakter**: Yumo dan Ketua.

| No | Speaker Asli | Teks Dialog Saat Ini |
| :-: | :--- | :--- |
| 1 | `Yumo` | Yumo, izin lapor sebelum misi |
| 2 | `Ketua` | oh ya, kamu yg anak baru itu yaa |
| 3 | `Yumo` | benar ketua |
| 4 | `Ketua` | sebelum misi aku akan memberimu jam antik ini |

---

### Skenario 2: Prolog - Monolog Jam Antik
- **Komponen / Lokasi**: `PrologManager.cs` (Phase 2: `DialogJam`).
- **Trigger**: Otomatis setelah dialog laporan misi selesai. Tampil gambar jam tangan antik di tengah layar.
- **Karakter**: Monolog Yumo dalam hati.

| No | Speaker Asli | Teks Dialog Saat Ini |
| :-: | :--- | :--- |
| 1 | `Yumo` | apa ya tujuan ketua ngasih jam ini |
| 2 | `Yumo` | dan kenapa angka 10 pada jam ini terlihat berbeda sendiri |
| 3 | `Yumo` | ah tau lah, berangkat aja |

*(Setelah dialog ini selesai, layar melakukan transisi Fade In/Out dan pemain mulai mengendalikan Yumo di Gerbong 2 Depan pada jam 10:00 PM).*

---

### Skenario 3: Pilihan Duduk di Kursi
- **Komponen / Lokasi**: `Dialogue.cs` (`_dudukDialogLines`, `ScenarioType.Duduk`).
- **Trigger**: Pemain menekan tombol **E** pada area kursi penumpang di gerbong.
- **Karakter**: Yumo monolog.

| No | Speaker Asli | Teks Dialog Saat Ini |
| :-: | :--- | :--- |
| 1 | `YumoDefault` | Duduk dulu kali ya |
| 2 | `YumoDefault` | Sambil memantau dan nungguin si iblis itu muncul |

*(Setelah ini, layar Fade In menggelap: waktu dimajukan, Yumo tertidur, seluruh penumpang tersihir tidur, lalu layar kembali terang).*

---

### Skenario 4: Pilihan Sembunyi di Toilet
- **Komponen / Lokasi**: `Dialogue.cs` (`_toiletDialogLines`, `ScenarioType.Toilet`).
- **Trigger**: Pemain menekan tombol **E** pada area toilet di gerbong.
- **Karakter**: Yumo monolog.

| No | Speaker Asli | Teks Dialog Saat Ini |
| :-: | :--- | :--- |
| 1 | `YumoDefault` | mungkin aku harus bersembunyi disini dulu untuk menghindari sihir iblis yang sudah ditanam disekitar tempat duduk kereta ini |
| 2 | `YumoDefault` | akan kutunggu didalam toilet sampai sihirnya dilancarkan |

*(Setelah ini, layar Fade In menggelap: waktu dimajukan, sihir iblis melanda kursi gerbong tetapi Yumo terlindungi di toilet, lalu layar kembali terang).*

---

### Skenario 5: Setelah Duduk & Penumpang Tertidur
- **Komponen / Lokasi**: `Dialogue.cs` (`_setelahDudukDialogLines`, `ScenarioType.SetelahDuduk`).
- **Trigger**: Muncul otomatis setelah transisi duduk selesai saat Yumo terbangun.
- **Karakter**: Yumo menyadari bahaya.

| No | Speaker Asli | Teks Dialog Saat Ini |
| :-: | :--- | :--- |
| 1 | `YumoPanik` | gawat! aku ketiduran |
| 2 | `YumoPanik` | tapi kenapa semua penumpang disini juga tidur ya? dan kenapa aku merasakan aura iblis yg sangat tajam disini |
| 3 | `YumoPanik` | HAH kok udah jam segini aja!! |
| 4 | `YumoMarah` | pasti ada yg gaberes ini, sepertinya iblis itu telah menyihir semua penumpang agar tertidur |
| 5 | `YumoMarah` | aku harus segera menemukan iblis itu |

---

### Skenario 6: Setelah Toilet & Lolos Sihir Tidur
- **Komponen / Lokasi**: `Dialogue.cs` (`_setelahToiletDialogLines`, `ScenarioType.SetelahToilet`).
- **Trigger**: Muncul otomatis setelah transisi toilet selesai saat Yumo melangkah keluar.
- **Karakter**: Yumo melihat seisi gerbong pingsan.

| No | Speaker Asli | Teks Dialog Saat Ini |
| :-: | :--- | :--- |
| 1 | `YumoDefault` | Sudah jam segini, mungkin sudah saatnya aku keluar |
| 2 | `YumoSenang` | sepertinya dugaanku benar, iblis itu menaruh sihirnya disekitar kursi dan aku berhasil lolos karena sembunyi di toilet |
| 3 | `YumoSenang` | aku harus segera menemukan tubuh asli iblis itu sebelum dia melahap semua orang yang ada disini! |

---

### Skenario 7: Konfrontasi Enemy Kloningan 1
- **Komponen / Lokasi**: `Dialogue.cs` (`_enemyKloning1DialogLines`, `ScenarioType.EnemyKloning1`).
- **Trigger**: Pemain menekan tombol **E** pada orang ber-aura gelap di dalam gerbong.
- **Karakter**: Yumo dan Kurotsuki (merasuk ke penumpang).

| No | Speaker Asli | Teks Dialog Saat Ini |
| :-: | :--- | :--- |
| 1 | `YumoDefault` | (aku merasakan aura iblis yg kuat dari orang itu, apakah dia merasukinya??...) |
| 2 | `YumoMarah` | Woi iblis sialan!! |
| 3 | `YumoMarah` | Keluar kau dari tubuh orang itu!! aku tau kau ada didalamnya! |
| 4 | `Kurotsuki` | Wah ketauan ya, lumayan juga kau bisa merasakan kehadiranku disini |
| 5 | `YumoMarah` | Aura mu terlalu busuk |
| 6 | `Kurotsuki` | Sepertinya kau harus kubunuh dulu sebelum aku melahap seisi kereta ini |

*(Setelah dialog ini, pertarungan melawan Enemy Kloningan 1 dimulai).*

---

### Skenario 8: Konfrontasi Enemy Kloningan 2 di Atap
- **Komponen / Lokasi**: `Dialogue.cs` (`_enemyKloning2DialogLines`, `ScenarioType.EnemyKloning2`).
- **Trigger**: Pemain naik ke atap gerbong (`GerbongAtas`) dan mendekati musuh di atap gerbong.
- **Karakter**: Yumo dan Kurotsuki (kloning di atap).

| No | Speaker Asli | Teks Dialog Saat Ini |
| :-: | :--- | :--- |
| 1 | `YumoMarah` | Ternyata disini kau ya! |
| 2 | `Kurotsuki` | Hebat juga kamu bisa sampe sini ya |
| 3 | `Kurotsuki` | Gimana? hebat kan rencanaku untuk menyatu dengan kereta ini lalu memakan semua orang yang ada disini... |
| 4 | `YumoPanik` | Hah menyatuu?! apa maksudmu?? |
| 5 | `Kurotsuki` | Nanti kau akan tau HAHAHA!!! |
| 6 | `YumoMarah` | Tchh sialan kau!! |

*(Setelah dialog ini, pertarungan melawan Enemy Kloningan 2 dimulai di atap kereta).*

---

### Skenario 9: Enemy Kloning Mati
- **Komponen / Lokasi**: `Dialogue.cs` (`_enemyKloningMatiDialogLines`, `ScenarioType.EnemyKloningMati`).
- **Trigger**: Saat pemain berhasil menghabisi salah satu kloningan musuh hingga HP-nya 0.
- **Karakter**: Yumo dan sisa suara Kurotsuki.

| No | Speaker Asli | Teks Dialog Saat Ini |
| :-: | :--- | :--- |
| 1 | `YumoMarah` | Kenapa rasanya masih janggal ya... padahal dia sudah kubunuh.. |
| 2 | `Kurotsuki` | Haha sadar juga kau ya, aku masih hidup.. ini hanyalah tubuh palsu, aku sudah menyatu dengan kereta ini |
| 3 | `Kurotsuki` | Kau tidak akan bisa menemukan dan membunuhku.. lalu sebentar lagi kereta ini akan aku kuasai dan kumakan semua!!! |
| 4 | `YumoPanik` | Hah!! awas saja kau, aku pasti membunuhmu!!! |
| 5 | `Kurotsuki` | Coba saja kalau kau bisa.. hahahaha... |
| 6 | `YumoMarah` | (Dia bilang sebentar akan menguasai kereta, berarti saat ini dia belum selesai mengusai semuanya... pasti tubuh aslinya masih ada disekitar sini....) |

*(Setelah ini, tubuh kloningan menghilang dan akses menuju Enemy Real di gerbong depan terbuka).*

---

### Skenario 10: Mendekati Gerbong Depan / Enemy Real
- **Komponen / Lokasi**: `Dialogue.cs` (`_enemyRealDialogLines`, `ScenarioType.EnemyRealDialogue`).
- **Trigger**: Pemain melangkah masuk ke arah gerbong depan (Trigger 1).
- **Karakter**: Monolog firasat Yumo.

| No | Speaker Asli | Teks Dialog Saat Ini |
| :-: | :--- | :--- |
| 1 | `YumoDefault` | Kenapa di gerbong depan ini auraa iblisnya makin kuat yaa..??? |
| 2 | `YumoMarah` | Pasti tubuh asli iblis itu ada di gerbong ini.. |

---

### Skenario 11: Kemunculan Enemy Real & Surprise Attack
- **Komponen / Lokasi**: `Dialogue.cs` (`_enemyRealBattleDialogLines`, `ScenarioType.EnemyRealBattle`).
- **Trigger**: Pemain mendekati posisi spawn gerbong depan (Trigger 2), Enemy Real muncul melancarkan serangan kejutan!
- **Karakter**: Kurotsuki (tubuh asli) dan Yumo.

| No | Speaker Asli | Teks Dialog Saat Ini |
| :-: | :--- | :--- |
| 1 | `Kurotsuki` | Hahaha.. kamu berhasil menghabisi kloninganku. Tapi hadapi aku yang sebenarnya! |
| 2 | `YumoMarah` | Akhirnya kamu menampakkan diri, Kurotsuki! Kita selesaikan ini sekarang! |

*(Setelah dialog ini selesai, Final Battle dimulai).*

---

### Skenario 12: Time Loop - Kegelapan Jam 12 Malam
- **Komponen / Lokasi**: `TimeLoopDialogue.cs` (`_timeLoopDialogLines`).
- **Trigger**: Waktu di game mencapai **00:00 AM** (tengah malam). Seluruh aktivitas terhenti seketika, layar gelap tertutup transisi.
- **Karakter**: Yumo dan Kurotsuki yang menguasai kereta.

| No | Speaker Asli | Teks Dialog Saat Ini |
| :-: | :--- | :--- |
| 1 | `YumoPanik` | Hah?! Keretanya... seluruh gerbong mulai lenyap tertelan kegelapan?! |
| 2 | `Kurotsuki` | Waktumu sudah habis, Yumo. Seluruh kereta ini sudah menjadi milikku! |
| 3 | `YumoPanik` | Sialan... tubuhku... ditarik kembali?! |

*(Setelah dialog ini, panel dialog ditutup dan rangkaian gambar visual Game Over diputar 3 detik per gambar).*

---

### Skenario 13: Time Loop - Jarum Berputar Mundur
- **Komponen / Lokasi**: `TimeLoopDialogue.cs` (`_dialogResetTimeLines`).
- **Trigger**: Tepat setelah pemutaran gambar Game Over selesai dan transisi Time Loop Fade In menutupi layar.
- **Karakter**: Yumo menatap jam tangan antik jarum jam 12 (`JamTanganAntikJam12`).

| No | Speaker Asli | Teks Dialog Saat Ini |
| :-: | :--- | :--- |
| 1 | `JamTanganAntikJam12` | ...Jam tangan antik ini bergetar hebat dan jarumnya mulai berputar mundur! |
| 2 | `YumoPanik` | Kenapa inii??... |

*(Pada momen ini juga, jam di game di-reset kembali ke jam 10:00 PM dan seluruh status kereta dikembalikan ke awal).*

---

### Skenario 14: Time Loop - Spawn Ulang di Jam 10 Malam
- **Komponen / Lokasi**: `TimeLoopDialogue.cs` (`_dialogSpawnUlangLines`).
- **Trigger**: Layar membuka kembali (Fade Out) dan Yumo tersadar berdiri di Gerbong 2 Depan.
- **Karakter**: Yumo melihat jarum jam tangan menunjuk jam 10 (`JamTanganAntikJam10`), lalu monolog menyadari kekuatan time loop.

| No | Speaker Asli | Teks Dialog Saat Ini |
| :-: | :--- | :--- |
| 1 | `JamTanganAntikJam10` | ...Jarum jam tangan antik kini menunjuk tepat ke pukul 10:00 malam. |
| 2 | `YumoPanik` | Hah?! Aku kembali lagi ke gerbong 2... dan waktunya benar-benar kembali ke jam 10 malam?! |
| 3 | `YumoDefault` | Apakah waktu terulang kembali?? |
| 4 | `YumoDefault` | (Waktu terakhir sebelum ini terjadi adalah jam 12 malam, apakah pada saat itu si iblis sudah berhasil menguasai kereta ini??..) |
| 5 | `YumoDefault` | Berarti aku harus mencari cara lain agar tidak terkena sihir tidur dan membunuh iblis itu sebelum jam 12 malam... |

---

## 5. INSTRUKSI FORMAT OUTPUT UNTUK AI NARRATIVE WRITER

Saat meminta AI untuk menulis ulang dialog game ini, gunakan format tabel berikut agar hasil yang dibuat dapat langsung disalin dan diterapkan ke dalam kode C# dan scene Unity:

### Contoh Format Yang Diinginkan dari AI:

```markdown
### [Nama Skenario]
| No | Speaker Enum | Nama Pembicara | Teks Dialog Baru |
| :-: | :--- | :--- | :--- |
| 1 | YumoPanik | Yumo | [Kalimat dialog baru...] |
| 2 | Kurotsuki | Kurotsuki | [Kalimat dialog baru...] |
```

### Aturan Untuk Penulisan Ulang Cerita:
1. **Panjang Kalimat**: Maksimal 2–3 baris teks per balon dialog agar tidak meluap dari kotak dialog UI game.
2. **Karakter Speaker**: Hanya gunakan salah satu dari Speaker Enum berikut:
   - `YumoDefault`, `YumoMarah`, `YumoPanik`, `YumoSenang`
   - `Kurotsuki`
   - `JamTanganAntikJam10`, `JamTanganAntikJam12`
   - *(Khusus Prolog: `Yumo` dan `Ketua`)*
3. **Penyampaian Cerita**:
   - Berikan petunjuk misteri jam tangan antik di awal.
   - Buat kontras yang jelas antara kebodohan tidur di kursi vs kecerdikan sembunyi di toilet.
   - Tunjukkan kepanikan time loop dan rasa bertekad saat Yumo tersadar kembali ke jam 10:00 PM.
   - Dialog pertarungan dan iblis harus terdengar menegangkan, intimidatif, dan penuh intensitas.

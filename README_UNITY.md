# Life as Mahasiswa — Proyek Unity (Target Google Play Store)

Proyek ini adalah port lengkap **Life as Mahasiswa** dari prototipe Web Three.js ke **Unity Engine (C#)** yang sudah diadaptasi untuk **layar sentuh Android** sekaligus tetap nyaman diuji di **PC Unity Editor** (`WASD` + Mouse).

---

## 1. Persiapan Software di PC

1. Unduh & instal **Unity Hub** dari situs resmi Unity.
2. Di Unity Hub, instal **Unity 6 LTS (`6000.0.x`)** *(lisensi Unity Personal gratis)*.
3. Saat memilih modul instalasi Unity, **wajib centang**:
   - **Android Build Support**
   - **OpenJDK** *(sub-modul di bawah Android Build Support)*
   - **Android SDK & NDK Tools** *(sub-modul di bawah Android Build Support)*

---

## 2. Membuka Proyek & Setup 1-Klik

1. Buka **Unity Hub** → klik **Add** → **Add project from disk** → pilih folder `LifeAsMahasiswaUnity`.
2. Buka proyek (gunakan versi Unity 6 LTS yang sudah terinstal jika Unity Hub menawarkan pemilihan versi).
3. Setelah Unity Editor terbuka dan selesai *compile*, buka menu atas:
   > **`Life as Mahasiswa` → `1. Setup Main Scene & Android Settings`**
4. Menu ini otomatis akan:
   - Membuat scene `Assets/_Project/Scenes/MainGame.unity` berisi objek `LifeAsMahasiswaGame`.
   - Memasukkannya ke `Build Settings`.
   - Mengonfigurasi orientasi **Landscape**, **IL2CPP**, **ARM64**, **Android App Bundle (`.aab`)**, dan **Minimum API 26 / Target API 36 (atau Automatic Highest)**.
5. Tekan tombol **Play (▶)** di Unity Editor untuk langsung mencoba game dari Layar Judul, Prolog, Pilih 6 Kos, hingga jalan-jalan di Jogja & Kampus!

---

## 3. Kontrol Saat Bermain

### Di HP Android (Layar Sentuh)
- **Gerak**: **Virtual Joystick** di kiri bawah layar, atau **Ketuk Tanah** (*Tap-to-Walk*).
- **Putar Kamera Isometrik**: **Geser (Swipe) 1 jari** di sisi kanan layar.
- **Zoom Kamera**: **Cubit (Pinch) 2 jari**.
- **Interaksi Objek / NPC / Pintu**: Dekati objek lalu tekan **Tombol Aksi Kontekstual** di kanan bawah.
- **Angkat & Pasang Kardus Perabot**: Saat membawa kardus di dalam kamar kos, gunakan tombol **`Taruh`**, **`Putar 90°`**, dan **`Batal`**.
- **Buka HP Mahasiswa & Kecepatan Waktu**: Ketuk tombol **HP** (kanan atas) atau tombol **`Pause / 1x / 2x`** di HUD atas.

### Di Unity Editor (PC)
- **Gerak**: `WASD` / Tombol Panah / Klik kiri tanah.
- **Putar & Zoom Kamera**: `Q` / `E` atau Drag Klik Kanan · Scroll Mouse untuk Zoom.
- **Interaksi**: `F` / Spasi · **Putar Perabot**: `R` · **Geser/Bungkus Perabot**: `G` · **HP**: `H` · **Pause/Speed**: `P` · **Tutup Modal/HP**: `Esc`.

---

## 4. Build ke Android (`.apk` untuk Tes HP & `.aab` untuk Play Store)

1. Untuk tes cepat langsung di HP Android kamu:
   - Klik **`Life as Mahasiswa` → `3. Build Android APK (Test HP)`** → salin file `Builds/Android/LifeAsMahasiswa.apk` ke HP dan instal.
2. Untuk rilis resmi ke Google Play Store:
   - Pastikan **Keystore** sudah dibuat dan dicadangkan (lihat panduan lengkap di [STORE_LISTING_DAN_PANDUAN_RILIS.md](file:///c:/Users/Asus/Downloads/Game/LifeAsMahasiswaUnity/PlayStore/STORE_LISTING_DAN_PANDUAN_RILIS.md)).
   - Klik **`Life as Mahasiswa` → `2. Build Android AAB (Play Store)`** → hasil ada di `Builds/Android/LifeAsMahasiswa.aab`.

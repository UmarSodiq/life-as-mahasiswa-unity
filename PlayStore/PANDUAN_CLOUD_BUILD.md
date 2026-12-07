# Panduan Cloud Build Android — *Life as Mahasiswa*

Dengan konfigurasi ini, kamu bisa meng-compile file **`.apk` (untuk tes di HP)** maupun **`.aab` (untuk Google Play Store)** sepenuhnya di **server cloud**, tanpa perlu menginstal Unity 6 Editor (~18 GB) maupun Android SDK di laptopmu.

Kedua jalur di bawah ini sama-sama **GRATIS**:
- **GitHub Actions (`game-ci/unity-builder`)**: Gratis **tanpa kartu kredit** (2.000 menit/bulan untuk repo privat, tidak terbatas untuk repo publik).
- **Unity Build Automation (`cloud.unity.com`)**: Gratis **200 menit build Windows + 100 menit Linux/bulan** (terkadang meminta verifikasi kartu untuk batas *overage*, tidak ditagih jika masih dalam kuota gratis).

---

## Jalur 1 — GitHub Actions (Gratis, Tanpa Kartu Kredit)

### Langkah 1: Siapkan File Lisensi Unity Personal (`Unity_lic.ulf`)
Untuk lisensi **Unity Personal (gratis)** di GitHub Actions, GameCI membutuhkan **ketiga** secret (`UNITY_LICENSE`, `UNITY_EMAIL`, dan `UNITY_PASSWORD`).
1. Cukup instal **Unity Hub saja (~150 MB)** — **tidak perlu** mengunduh/menginstal Unity 6 Editor (~18 GB) maupun Android SDK.
2. Buka Unity Hub, login dengan akun Unity ID kamu, lalu aktifkan **Personal License** (gratis).
3. Buka file `C:\ProgramData\Unity\Unity_lic.ulf` dengan Notepad dan salin seluruh teks isinya. *(Jika ingin tanpa Unity Hub sama sekali, gunakan Jalur 2 `cloud.unity.com` di bawah.)*

### Langkah 2: Isi Secrets di Repository GitHub
Buka repository `https://github.com/UmarSodiq/life-as-mahasiswa-unity` → **Settings → Secrets and variables → Actions → New repository secret**:

| Nama Secret | Wajib? | Isi |
| :--- | :--- | :--- |
| `UNITY_LICENSE` | **Wajib** | Seluruh isi teks file `C:\ProgramData\Unity\Unity_lic.ulf` |
| `UNITY_EMAIL` | **Wajib** | Email akun Unity ID kamu |
| `UNITY_PASSWORD` | **Wajib** | Password akun Unity ID kamu |
| `ANDROID_KEYSTORE_BASE64` | *Opsional (Wajib untuk Play Store)* | Hasil encode Base64 dari file `.keystore` rilis |
| `ANDROID_KEYSTORE_PASS` | *Opsional (Wajib untuk Play Store)* | Password keystore |
| `ANDROID_KEYALIAS_NAME` | *Opsional (Wajib untuk Play Store)* | Nama alias key (mis. `release_key`) |
| `ANDROID_KEYALIAS_PASS` | *Opsional (Wajib untuk Play Store)* | Password alias key |

> **Catatan:** Untuk tes `.apk` di HP pertama kali, kamu cukup mengisi `UNITY_LICENSE`, `UNITY_EMAIL`, dan `UNITY_PASSWORD` saja — Keystore bisa ditambahkan saat hendak build `.aab` Play Store.

### Langkah 3: Jalankan Build & Unduh APK / AAB
1. Buka tab **Actions** di repository GitHub kamu.
2. Pilih workflow **`Build Android (APK / AAB)`** di panel kiri.
3. Klik **Run workflow**:
   - Pilih **`apk`** untuk file siap instal di HP Android, atau **`aab`** untuk diunggah ke Google Play Console.
4. Tunggu sekitar **8–15 menit** sampai centang hijau selesai, lalu unduh file zip hasilnya di bagian **Artifacts** di halaman workflow tersebut.

---

## Jalur 2 — Unity Build Automation (`cloud.unity.com`) — *Gratis Kuota Bulanan & Tanpa `Unity_lic.ulf`*

Jika kamu tidak ingin mengurus file `Unity_lic.ulf` sama sekali:
1. Masuk ke [cloud.unity.com](https://cloud.unity.com) dengan akun Unity ID kamu dan buat project baru (*Life as Mahasiswa*).
2. Buka menu **DevOps → Build Automation → Connect Git Repository** dan hubungkan repository GitHub `UmarSodiq/life-as-mahasiswa-unity`.
3. Buat **Target Build: Android** dengan pengaturan:
   - **Unity Version:** `6000.0.31f1`
   - **Build App Bundle (.aab):** Centang jika untuk Play Store (atau kosongkan untuk `.apk`).
   - **Pre-Export Method Name:**
     `LifeAsMahasiswa.Editor.LifeAsMahasiswaEditorTools.PreExportSetup`
4. Klik **Build Now** dan unduh file `.apk`/`.aab` setelah selesai.

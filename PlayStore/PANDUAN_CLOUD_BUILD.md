# Panduan Cloud Build Android — *Life as Mahasiswa*

Dengan konfigurasi ini, kamu bisa meng-compile file **`.apk` (untuk tes di HP)** maupun **`.aab` (untuk Google Play Store)** sepenuhnya di **server cloud**, tanpa perlu menginstal Unity 6 maupun Android SDK di laptopmu.

---

## Jalur 1 — GitHub Actions (Gratis, Tanpa Kartu Kredit) — *Disarankan*

### Langkah 1: Buat Repository GitHub & Push Proyek
1. Login ke [github.com](https://github.com) → klik **New repository** → beri nama `life-as-mahasiswa-unity` (boleh **Private** atau **Public**, jangan centang *Add a README*).
2. Salin URL repository-nya (misal `https://github.com/<username>/life-as-mahasiswa-unity.git`), lalu jalankan push dari folder `LifeAsMahasiswaUnity` (atau berikan URL-nya ke AI untuk di-push).

### Langkah 2: Isi Secrets Akun Unity ID di GitHub
Buka repository kamu di GitHub → **Settings → Secrets and variables → Actions → New repository secret**:

| Nama Secret | Wajib? | Isi |
| :--- | :--- | :--- |
| `UNITY_EMAIL` | **Wajib** | Email akun Unity ID kamu *(daftar gratis di `id.unity.com`)* |
| `UNITY_PASSWORD` | **Wajib** | Password akun Unity ID kamu |
| `UNITY_LICENSE` | *Opsional* | Isi file `.ulf` jika punya lisensi statis *(kosongkan jika pakai email + password di atas)* |
| `ANDROID_KEYSTORE_BASE64` | *Opsional (Wajib untuk Play Store)* | Hasil encode Base64 dari file `.keystore` rilis |
| `ANDROID_KEYSTORE_PASS` | *Opsional (Wajib untuk Play Store)* | Password keystore |
| `ANDROID_KEYALIAS_NAME` | *Opsional (Wajib untuk Play Store)* | Nama alias key (mis. `release_key`) |
| `ANDROID_KEYALIAS_PASS` | *Opsional (Wajib untuk Play Store)* | Password alias key |

> **Catatan:** Untuk tes `.apk` di HP pertama kali, kamu **cukup mengisi `UNITY_EMAIL` dan `UNITY_PASSWORD`** saja — Keystore bisa ditambahkan belakangan saat hendak build `.aab` Play Store!

### Langkah 3: Jalankan Build & Unduh APK / AAB
1. Buka tab **Actions** di repository GitHub kamu.
2. Pilih workflow **`Build Android (APK / AAB)`** di panel kiri.
3. Klik **Run workflow**:
   - Pilih **`apk`** untuk file siap instal di HP Android, atau **`aab`** untuk diunggah ke Google Play Console.
4. Tunggu sekitar **8–15 menit** sampai centang hijau selesai, lalu unduh file zip hasilnya di bagian **Artifacts** di halaman workflow tersebut.

---

## Jalur 2 — Unity Build Automation (`cloud.unity.com`)

Jika kamu lebih suka dashboard resmi Unity (gratis 200 menit build Windows / 100 menit Linux per bulan):
1. Masuk ke [cloud.unity.com](https://cloud.unity.com) dan buat project baru (*Life as Mahasiswa*).
2. Buka menu **DevOps → Build Automation → Connect Git Repository** dan hubungkan repository GitHub `life-as-mahasiswa-unity`.
3. Buat **Target Build: Android** dengan pengaturan:
   - **Unity Version:** `6000.0.31f1`
   - **Build App Bundle (.aab):** Centang jika untuk Play Store (atau kosongkan untuk `.apk`).
   - **Pre-Export Method Name:**
     `LifeAsMahasiswa.Editor.LifeAsMahasiswaEditorTools.PreExportSetup`
4. Klik **Build Now** dan unduh file `.apk`/`.aab` setelah selesai.

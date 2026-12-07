# Paket Rilis Google Play Store — *Life as Mahasiswa*

Dokumen ini berisi teks *Store Listing*, panduan pengisian formulir kepatuhan Play Console, pembuatan Keystore, build `.aab`, dan prosedur **Closed Testing 12 tester × 14 hari**.

---

## 1. Materi Store Listing (Bahasa Indonesia)

- **Judul Aplikasi (maks. 30 karakter):**
  `Life as Mahasiswa` *(17 karakter)*
- **Deskripsi Singkat (maks. 80 karakter):**
  `Simulasi anak kos Jogja: pilih kos, atur kamar 3D, kuliah, & part-time!` *(72 karakter)*
- **Kategori:** Simulation / Life
- **Tag:** Life Simulation, Casual, Offline, Single Player, Indonesian

### Deskripsi Lengkap
> Merantau jauh ke Yogyakarta untuk kuliah? Rasakan serunya hidup sebagai anak kos di **Life as Mahasiswa**!
>
> Bermodal Rp 3.000.000 di awal merantau dan kiriman bulanan Rp 1.800.000, kamu harus pintar membagi uang antara bayar sewa kos, makan hemat, keperluan kuliah, hingga menata kamarmu sendiri dalam dunia 3D isometrik.
>
> **FITUR UTAMA:**
> - **6 Pilihan Kos Jogja:** Pilih Kos Kosong yang murah meriah di Jakal/Condongcatur, Semi-Isian di Seturan/Pogung, hingga Kos Eksklusif di depan kampus—lengkap dengan perhitungan jarak, jalan kaki, ojol, dan motor!
> - **Angkat & Pasang Perabotan 3D:** Beli kasur, meja belajar, kipas angin, lemari, galon, hingga rice cooker di Toko Mebel Barokah. Angkat kardusnya, putar posisi, dan tata sendiri di kamarmu!
> - **Kuliah, Organisasi & Beasiswa:** Ikuti jadwal kuliah Senin–Jumat, jawab kuis kelas, kerjakan tugas, hadapi UTS & UAS, aktif di HMJ/BEM/UKM Seni, lalu klaim Beasiswa di SIAKAD!
> - **Kuliner & Keseharian Jogja:** Nongkrong di Warmindo Burjo Mas Agung, Angkringan Lik Karto (buka malam 17:00–23:30), belanja di Warung & Fotokopi Mbak Yuni, hingga isi bensin di Pom Mini.
> - **Kerja Part-Time (Semester 3+):** Mulai Semester 3, buka lowongan Part-Time Warmindo dan Freelance Ketik di Perpustakaan untuk tambahan penghasilan!
> - **HP Mahasiswa Multifungsi:** Pesan ojol `JogjaRide`, kelola tabungan di `DompetKu`, pantau nilai di `SIAKAD`, baca `Chat WA`, dan cek tas serta peta Jogja.

---

## 2. Pengaturan Identitas & Keystore di Unity (WAJIB Sebelum Build `.aab`)

1. Buka menu **Edit → Project Settings → Player → Android**:
   - **Company Name:** Isi nama studio/kamu *(mis. `JogjaIndieStudio`)*.
   - **Package Name:** Ubah dari `com.jogjaindie.lifeasmahasiswa` ke domain milikmu sendiri *(mis. `com.<namamu>.lifeasmahasiswa`)*.
2. Buka **Publishing Settings** di halaman yang sama:
   - Klik **Keystore Manager → Keystore → Create New → Anywhere**.
   - Simpan file `lifeasmahasiswa.keystore`, buat password yang kuat, dan buat Alias baru (`release_key`).
   - **PENTING:** Cadangkan file `.keystore` dan catat password-nya di Google Drive/cloud pribadi! Jika hilang, aplikasi tidak pernah bisa di-update di Play Store.
3. Build file `.aab`:
   - Klik menu atas Unity: **`Life as Mahasiswa` → `2. Build Android AAB (Play Store)`**.
   - File `.aab` akan muncul di `LifeAsMahasiswaUnity/Builds/Android/LifeAsMahasiswa.aab`.

---

## 3. Hosting Privacy Policy & Formulir Play Console

1. Edit email kontak di [privacy-policy.html](file:///c:/Users/Asus/Downloads/Game/LifeAsMahasiswaUnity/PlayStore/privacy-policy.html) lalu unggah ke **GitHub Pages** (gratis) atau situs pribadimu.
2. Masukkan URL `privacy-policy.html` ke menu **App content → Privacy policy** di Google Play Console.
3. Pengisian **Data Safety** *(untuk build offline saat ini tanpa SDK Ads)*:
   - *Does your app collect or share any of the required user data types?* → **No** *(karena seluruh save game tersimpan lokal di perangkat)*.
4. Pengisian **Content Rating (IARC)**:
   - Kategori: **Game**.
   - Tidak ada kekerasan grafis, perjudian uang asli, atau konten dewasa → umumnya mendapat rating **3+ / Everyone**.
5. Siapkan **Aset Grafis Store**:
   - **App Icon:** `512 × 512 px` (PNG 32-bit).
   - **Feature Graphic:** `1024 × 500 px` (JPG/PNG).
   - **Screenshots:** Minimal 4 tangkapan layar *landscape* (ambil langsung dari Game View Unity atau HP Android saat main: layar pilih kos, menata kamar 3D, jalanan Warmindo/Angkringan, dan HP SIAKAD).

---

## 4. Prosedur Wajib Closed Testing (Akun Developer Pribadi Baru)

Jika akun Google Play Console kamu adalah **akun pribadi** yang dibuat setelah 13 November 2023:
1. Unggah `LifeAsMahasiswa.aab` ke jalur **Testing → Closed testing**.
2. Daftarkan minimal **12 alamat email Google** (teman/keluarga/komunitas tester) ke daftar tester dan bagikan link *opt-in*.
3. Pastikan ke-12 tester tersebut **benar-benar memasang dan membuka game** secara berkala selama minimal **14 hari berturut-turut** *(disarankan rekrut 15–18 orang sebagai cadangan jika ada yang berhenti/uninstall)*.
4. Setelah 14 hari terpenuhi, tombol **Apply for production** akan terbuka. Isi kuesioner tentang proses pengujian dan perbaikan yang kamu lakukan, lalu kirim untuk peninjauan Google.

using System.Globalization;
using UnityEngine;

namespace LifeAsMahasiswa.Data
{
    public static class DialogueCatalog
    {
        private static readonly CultureInfo IDCulture = new CultureInfo("id-ID");

        public static string FormatRp(int amount)
        {
            int abs = Mathf.Abs(amount);
            string formatted = abs.ToString("N0", IDCulture);
            return amount < 0 ? "-Rp " + formatted : "Rp " + formatted;
        }

        public static string FormatTime(float minuteOfDay)
        {
            int clamped = Mathf.Max(0, Mathf.FloorToInt(minuteOfDay));
            int h = (clamped / 60) % 24;
            int m = clamped % 60;
            return h.ToString("00") + ":" + m.ToString("00");
        }

        public static string GetHonorificCall(GameState state)
        {
            return state.honorific.ToString() + " " + state.playerName;
        }

        public static string GetBuSitiDialogue(GameState state)
        {
            string call = GetHonorificCall(state);
            KosOption kos = GameCatalog.GetKosById(state.kosId);
            if (state.day == 1)
            {
                if (kos.tier == KosTier.Kosong)
                {
                    return "Sugeng rawuh di " + kos.name + ", " + call + "! Kamarnya memang kosong ya biar sewanya murah. Nanti beli kasur/tikar dan meja di Toko Mebel Barokah depan gang, lalu angkat kardusnya masuk ke kamar!";
                }
                if (kos.tier == KosTier.Semi)
                {
                    return "Selamat datang di " + kos.name + ", " + call + ". Kasur dan lemari sudah Ibu siapkan. Kalau mau tambah meja belajar atau kipas angin, jalan saja ke Mebel Barokah dekat Warmindo.";
                }
                return "Monggo silakan masuk ke " + kos.name + ", " + call + "! Semua fasilitas sudah lengkap, kampus juga tinggal jalan kaki. Jangan lupa tanggal 30 bayar sewa lewat DompetKu ya.";
            }
            if (!state.rentPaidThisMonth && state.day >= 27)
            {
                return call + ", sudah mau akhir bulan lho. Jangan lupa bayar uang kos bulan ini (" + FormatRp(kos.rent) + ") di HP DompetKu sebelum tanggal 30 biar tidak kena denda.";
            }
            if (state.unpaidMonths > 0)
            {
                return call + ", tunggakan kos bulan kemarin segera dilunasi ya lewat DompetKu! Ibu masih kasih kelonggaran, jangan sampai nunggak 2 bulan.";
            }
            return "Pagi " + call + "! Kuliah yang rajin, makan jangan cuma mi instan terus, sama jaga listrik kamarnya ya. Kalau hujan dan malas jalan, pesan JogjaRide di HP saja.";
        }

        public static string GetMasAgungDialogue(GameState state)
        {
            string call = GetHonorificCall(state);
            if (state.semester < 3)
            {
                return "Halo " + call + ", mau pesan Indomie atau Magelangan? Oh iya, kalau mau kerja Part-Time jaga Warmindo di sini, baru kami buka buat mahasiswa Semester 3 ke atas ya! Sekarang fokus kuliah & organisasi dulu.";
            }
            return "Mantap " + call + ", sudah masuk Semester " + state.semester + "! Lowongan Part-Time Warmindo sudah buka nih. Kalau lagi senggang, boleh bantu racik pesanan (+Rp 55.000 + makan)!";
        }

        public static string GetPakSlametDialogue(GameState state)
        {
            string call = GetHonorificCall(state);
            return "Monggo " + call + ", cari perabotan kos di Mebel Barokah? Semua barang yang dibeli langsung dikirim dalam kardus ke depan pintu kosmu. Nanti tinggal angkat kardusnya, putar posisinya, dan taruh rapi di kamar!";
        }

        public static string GetLikKartoDialogue(GameState state)
        {
            string call = GetHonorificCall(state);
            return "Sore-malam gini paling pas mampir Angkringan, " + call + ". Ada nasi kucing, sate usus, sama wedang jahe anget biar stres kuliah dan tugas cepat hilang!";
        }

        public static string GetMbakYuniDialogue(GameState state)
        {
            string call = GetHonorificCall(state);
            return "Halo " + call + "! Di Warung Mbak Yuni lengkap: stok mi/beras/telur buat Rice Cooker, isi ulang galon, token listrik tanpa biaya admin, laundry kiloan, sampai diktat & print tugas kuliah!";
        }

        public static string GetRianDialogue(GameState state)
        {
            string call = GetHonorificCall(state);
            if (state.joinedOrg == OrgId.None)
            {
                return "Eh " + call + "! Udah gabung organisasi di Sekretariat sebelah belum? Lumayan banget lho buat nambah poin organisasi, dapet uang kepanitiaan Rp 50.000, sama syarat Beasiswa Aktivis!";
            }
            return "Semangat kuliahnya " + call + "! Cek SIAKAD di HP berkala ya—kalau IPK atau poin organisasimu sudah cukup, langsung klaim tawaran beasiswanya sebelum ganti semester!";
        }

        public static string GetPakHendraDialogue(GameState state)
        {
            string call = GetHonorificCall(state);
            return "Selamat datang di kampus, " + call + ". Pastikan hadir kuliah tepat waktu, lengkapi diktat/alat tulis agar nilai tugas optimal, dan jangan lewatkan UTS (Hari 14-15) serta UAS (Hari 28-29).";
        }
    }
}

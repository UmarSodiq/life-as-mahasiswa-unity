using System.Collections.Generic;

namespace LifeAsMahasiswa.Data
{
    public static class GameCatalog
    {
        public const int INITIAL_CAPITAL = 3000000;
        public const int MONTHLY_ALLOWANCE = 1800000;
        public const int MOTOR_PRICE = 650000;
        public const int LATE_RENT_FINE = 50000;

        public static readonly List<KosOption> KOS_OPTIONS = new List<KosOption>
        {
            new KosOption
            {
                id = KosId.KosMerapi,
                name = "Kos Merapi",
                tier = KosTier.Kosong,
                tierLabel = "Kos Kosong",
                area = "Jakal Atas Km 10",
                rent = 400000,
                distanceKm = 7.0f,
                walkMinutes = 50,
                walkEnergyCost = 30,
                ojolFare = 15000,
                motorMinutes = 14,
                motorFuelCost = 14,
                includedFurniture = new FurnitureId[0],
                description = "Paling murah di Jogja utara, udara sejuk dekat Merapi. Kamar kosong total, harus beli perabot sendiri & agak jauh dari kampus.",
                highlight = "Sewa termurah, butuh transport & perabot"
            },
            new KosOption
            {
                id = KosId.KosCondongcatur,
                name = "Kos Condongcatur",
                tier = KosTier.Kosong,
                tierLabel = "Kos Kosong",
                area = "Condongcatur",
                rent = 500000,
                distanceKm = 4.5f,
                walkMinutes = 35,
                walkEnergyCost = 22,
                ojolFare = 12000,
                motorMinutes = 10,
                motorFuelCost = 9,
                includedFurniture = new FurnitureId[0],
                description = "Kamar kosong di area ramai Condongcatur. Masih dekat jalan raya & kuliner, lebih hemat ongkos dibanding Jakal Atas.",
                highlight = "Kosong fleksibel, jarak menengah-jauh"
            },
            new KosOption
            {
                id = KosId.KosSeturan,
                name = "Kos Seturan Hemat",
                tier = KosTier.Semi,
                tierLabel = "Semi-Isian",
                area = "Seturan / Babarsari",
                rent = 650000,
                distanceKm = 3.5f,
                walkMinutes = 28,
                walkEnergyCost = 18,
                ojolFare = 10000,
                motorMinutes = 8,
                motorFuelCost = 7,
                includedFurniture = new FurnitureId[] { FurnitureId.Tikar, FurnitureId.Lemari },
                description = "Sudah tersedia tikar lipat dan lemari plastik. Tinggal lengkapi meja belajar, kipas angin, atau kasur busa.",
                highlight = "Sudah ada tikar & lemari dasar"
            },
            new KosOption
            {
                id = KosId.KosPogung,
                name = "Kos Pogung Asri",
                tier = KosTier.Semi,
                tierLabel = "Semi-Isian",
                area = "Pogung / Gejayan",
                rent = 800000,
                distanceKm = 2.0f,
                walkMinutes = 18,
                walkEnergyCost = 12,
                ojolFare = 8000,
                motorMinutes = 5,
                motorFuelCost = 5,
                includedFurniture = new FurnitureId[] { FurnitureId.KasurBusa, FurnitureId.Lemari },
                description = "Area favorit mahasiswa Jogja! Sudah ada kasur busa & lemari. Tinggal tambah meja, kipas angin, dan galon sesuai anggaran.",
                highlight = "Nyaman & dekat pusat mahasiswa"
            },
            new KosOption
            {
                id = KosId.KosKaranggayam,
                name = "Kos Karanggayam",
                tier = KosTier.Isian,
                tierLabel = "Isian Standar",
                area = "Karanggayam",
                rent = 1050000,
                distanceKm = 0.9f,
                walkMinutes = 9,
                walkEnergyCost = 6,
                ojolFare = 6000,
                motorMinutes = 3,
                motorFuelCost = 3,
                includedFurniture = new FurnitureId[] { FurnitureId.KasurBusa, FurnitureId.MejaLipat, FurnitureId.KipasAngin, FurnitureId.Lemari },
                description = "Kamar langsung siap pakai (kasur, meja lipat, kipas, lemari) dan cukup dekat dari kampus dengan jalan kaki santai.",
                highlight = "Siap huni, jalan kaki ke kampus ringan"
            },
            new KosOption
            {
                id = KosId.KosSendowo,
                name = "Kos Sendowo Eksklusif",
                tier = KosTier.Isian,
                tierLabel = "Full Isian",
                area = "Sendowo / Depan Kampus",
                rent = 1300000,
                distanceKm = 0.35f,
                walkMinutes = 4,
                walkEnergyCost = 2,
                ojolFare = 5000,
                motorMinutes = 2,
                motorFuelCost = 2,
                includedFurniture = new FurnitureId[] { FurnitureId.KasurBusa, FurnitureId.MejaBelajar, FurnitureId.KipasAngin, FurnitureId.Lemari, FurnitureId.Galon },
                description = "Lokasi paling strategis tepat di depan kawasan kampus. Fasilitas lengkap dari hari pertama, tapi sewa menyedot sebagian besar kiriman.",
                highlight = "Paling dekat kampus & full isian, sewa tinggi"
            }
        };

        public static KosOption GetKosById(KosId id)
        {
            for (int i = 0; i < KOS_OPTIONS.Count; i++)
            {
                if (KOS_OPTIONS[i].id == id) return KOS_OPTIONS[i];
            }
            return KOS_OPTIONS[0];
        }

        public static readonly List<FurnitureSpec> FURNITURE_LIST = new List<FurnitureSpec>
        {
            new FurnitureSpec
            {
                id = FurnitureId.Tikar,
                name = "Tikar Lipat",
                price = 85000,
                width = 1.5f,
                depth = 0.95f,
                height = 0.08f,
                category = "tidur",
                shortEffect = "Tidur +72 Energi, Mood -2",
                description = "Alternatif hemat sebelum mampu beli kasur busa. Jauh lebih layak daripada tidur di lantai keramik."
            },
            new FurnitureSpec
            {
                id = FurnitureId.KasurBusa,
                name = "Kasur Busa + Bantal",
                price = 420000,
                width = 1.85f,
                depth = 1.05f,
                height = 0.38f,
                category = "tidur",
                shortEffect = "Tidur +100 Energi, Mood +12",
                description = "Kasur empuk lengkap dengan sprei dan bantal. Bangun pagi segar siap kuliah."
            },
            new FurnitureSpec
            {
                id = FurnitureId.MejaLipat,
                name = "Meja Lipat Lesehan",
                price = 95000,
                width = 0.78f,
                depth = 0.52f,
                height = 0.36f,
                category = "belajar",
                shortEffect = "Nugas normal di kamar",
                description = "Meja kayu lipat praktis untuk nugas dan makan di kamar kos."
            },
            new FurnitureSpec
            {
                id = FurnitureId.MejaBelajar,
                name = "Meja Belajar + Kursi",
                price = 250000,
                width = 1.15f,
                depth = 0.68f,
                height = 0.82f,
                category = "belajar",
                shortEffect = "Nugas 35% lebih cepat + kualitas tinggi",
                description = "Meja belajar ergonomis dan kursi. Bikin tugas selesai cepat dengan nilai maksimal."
            },
            new FurnitureSpec
            {
                id = FurnitureId.KipasAngin,
                name = "Kipas Angin Berdiri",
                price = 195000,
                width = 0.52f,
                depth = 0.52f,
                height = 1.25f,
                category = "kenyamanan",
                shortEffect = "Anti gerah siang hari di kamar",
                description = "Wajib punya saat siang Jogja terik (11:00-16:00). Mencegah energi & mood turun akibat gerah."
            },
            new FurnitureSpec
            {
                id = FurnitureId.Lemari,
                name = "Lemari Pakaian Plastik",
                price = 180000,
                width = 0.85f,
                depth = 0.55f,
                height = 1.48f,
                category = "simpan",
                shortEffect = "+6 Mood setiap bangun pagi",
                description = "Baju dan barang kuliah tersusun rapi sehingga kamar terasa lega dan nyaman."
            },
            new FurnitureSpec
            {
                id = FurnitureId.Galon,
                name = "Dispenser + Galon Awal",
                price = 120000,
                width = 0.48f,
                depth = 0.48f,
                height = 0.98f,
                category = "dapur",
                shortEffect = "Minum gratis (+8 Energi/+6 Mood)",
                description = "Berisi 10 takaran air minum. Kalau habis bisa isi ulang murah Rp 6.000 di Warung Mbak Yuni."
            },
            new FurnitureSpec
            {
                id = FurnitureId.RiceCooker,
                name = "Rice Cooker Mini",
                price = 210000,
                width = 0.46f,
                depth = 0.46f,
                height = 0.38f,
                category = "dapur",
                shortEffect = "Masak hemat di kamar",
                description = "Bisa masak nasi telur atau mi instan rebus di kamar kos—sangat menghemat uang makan tanggal tua!"
            }
        };

        public static FurnitureSpec GetFurnitureSpec(FurnitureId id)
        {
            for (int i = 0; i < FURNITURE_LIST.Count; i++)
            {
                if (FURNITURE_LIST[i].id == id) return FURNITURE_LIST[i];
            }
            return FURNITURE_LIST[0];
        }

        public static readonly List<MenuItemDef> WARMINDO_MENU = new List<MenuItemDef>
        {
            new MenuItemDef { id = "indomie_polos", name = "Mi Instan Kuah / Goreng", price = 8000, hunger = 32, energy = 6, mood = 4, desc = "Penyelamat anak kos paling cepat." },
            new MenuItemDef { id = "indomie_telur", name = "Mi Instan Telur Kornet", price = 14000, hunger = 48, energy = 10, mood = 10, desc = "Paket komplit andalan tanggal muda maupun tua." },
            new MenuItemDef { id = "nasi_orik", name = "Nasi Orak-Arik Telur + Es Teh", price = 13000, hunger = 52, energy = 12, mood = 8, desc = "Porsi kenyang mahasiswa Jogja." },
            new MenuItemDef { id = "magelangan", name = "Magelangan Spesial", price = 17000, hunger = 68, energy = 16, mood = 14, desc = "Nasi goreng campur mi khas burjo Jogja!" },
            new MenuItemDef { id = "es_nutrisari", name = "Es Jeruk / Teh Panas", price = 4000, hunger = 8, energy = 8, mood = 7, desc = "Segar pelepas dahaga." }
        };

        public static readonly List<MenuItemDef> ANGKRINGAN_MENU = new List<MenuItemDef>
        {
            new MenuItemDef { id = "nasi_kucing", name = "2 Nasi Kucing + Tempe Bacem", price = 9000, hunger = 42, energy = 8, mood = 12, desc = "Hangat dan merakyat khas malam Jogja." },
            new MenuItemDef { id = "paket_sate", name = "Nasi Kucing + 2 Sate Usus/Telur Puyuh", price = 14000, hunger = 54, energy = 12, mood = 16, desc = "Bakar sebentar di atas arang Lik Karto." },
            new MenuItemDef { id = "wedang_jahe", name = "Wedang Jahe Susu Hangat", price = 6000, hunger = 10, energy = 14, mood = 18, desc = "Cocok saat Jogja hujan atau habis begadang nugas." },
            new MenuItemDef { id = "kopi_joss", name = "Kopi Joss Arang", price = 7000, hunger = 5, energy = 20, mood = 14, desc = "Ikonik Jogja! Melek dan semangat." }
        };

        public static readonly List<MenuItemDef> KANTIN_MENU = new List<MenuItemDef>
        {
            new MenuItemDef { id = "soto_kampus", name = "Soto Ayam Kantin", price = 12000, hunger = 50, energy = 10, mood = 8, desc = "Hangat dan cepat disantap di sela kelas." },
            new MenuItemDef { id = "nasi_rames", name = "Nasi Rames Ayam + Sayur", price = 16000, hunger = 65, energy = 14, mood = 10, desc = "Gizi lengkap biar fokus kuliah siang." },
            new MenuItemDef { id = "roti_kopi", name = "Roti Bakar + Kopi Susu", price = 11000, hunger = 30, energy = 16, mood = 10, desc = "Ganjal perut sebelum jam kelas." }
        };

        public static readonly List<WarungItemDef> WARUNG_ITEMS = new List<WarungItemDef>
        {
            new WarungItemDef { id = "w_mi", name = "Mi Instan (1 Bungkus)", price = 3500, kind = WarungItemKind.Consumable, hasConsumable = true, consumableId = ConsumableId.MiInstan, desc = "Dimasak di Rice Cooker kamar (+36 Kenyang)." },
            new WarungItemDef { id = "w_telur", name = "Telur Ayam (2 Butir)", price = 5500, kind = WarungItemKind.Consumable, hasConsumable = true, consumableId = ConsumableId.Telur, desc = "Tambahan lauk bergizi saat masak di kamar." },
            new WarungItemDef { id = "w_beras", name = "Beras 1 Kg (4 Porsi)", price = 15000, kind = WarungItemKind.Consumable, hasConsumable = true, consumableId = ConsumableId.Beras, desc = "Stok nasi untuk dimasak di Rice Cooker." },
            new WarungItemDef { id = "w_air", name = "Air Mineral 1,5L", price = 5000, kind = WarungItemKind.Consumable, hasConsumable = true, consumableId = ConsumableId.AirBotol, desc = "Langsung minum kapan saja (+8 Energi, +5 Mood)." },
            new WarungItemDef { id = "w_kopi", name = "Kopi Sachet", price = 3000, kind = WarungItemKind.Consumable, hasConsumable = true, consumableId = ConsumableId.KopiSachet, desc = "Minum cepat (+18 Energi, +5 Mood)." },
            new WarungItemDef { id = "w_vit", name = "Vitamin Mahasiswa", price = 12000, kind = WarungItemKind.Consumable, hasConsumable = true, consumableId = ConsumableId.Vitamin, desc = "Pulihkan +28 Energi & +12 Mood saat kelelahan." },
            new WarungItemDef { id = "w_diktat", name = "Diktat Kuliah Semester", price = 35000, kind = WarungItemKind.KuliahItem, hasConsumable = true, consumableId = ConsumableId.DiktatKuliah, desc = "Kebutuhan kuliah: memberi +12 poin bonus saat nugas/ujian!" },
            new WarungItemDef { id = "w_atk", name = "Paket Alat Tulis & Binder", price = 15000, kind = WarungItemKind.KuliahItem, hasConsumable = true, consumableId = ConsumableId.AlatTulis, desc = "Kebutuhan kuliah: +8% bonus pemahaman saat ikut kelas." },
            new WarungItemDef { id = "w_print", name = "Print & Jilid Tugas", price = 6000, kind = WarungItemKind.KuliahItem, hasConsumable = true, consumableId = ConsumableId.PrintTugas, desc = "Diperlukan untuk mencetak tugas sebelum dikumpulkan." },
            new WarungItemDef { id = "w_galon", name = "Isi Ulang Galon Kos", price = 6000, kind = WarungItemKind.ServiceGalon, hasConsumable = false, desc = "Mengisi ulang Dispenser Galon kamar menjadi 10 takaran penuh." },
            new WarungItemDef { id = "w_listrik", name = "Token Listrik 20rb", price = 20000, kind = WarungItemKind.ServiceElectricity, hasConsumable = false, desc = "Menambah +50% daya listrik kamar kos." },
            new WarungItemDef { id = "w_laundry", name = "Laundry Kiloan (3 Kg)", price = 12000, kind = WarungItemKind.ServiceLaundry, hasConsumable = false, desc = "Baju bersih wangi (+14 Mood, hemat waktu 20 mnt)." }
        };

        public static readonly List<OrgSpec> ORG_CATALOG = new List<OrgSpec>
        {
            new OrgSpec
            {
                id = OrgId.Hmj,
                name = "Himpunan Mahasiswa Jurusan (HMJ)",
                shortName = "HMJ",
                desc = "Fokus kegiatan akademik, seminar jurusan, dan jaringan senior.",
                perk = "+8 Poin Org / kegiatan, peluang insentif kepanitiaan Rp 50.000"
            },
            new OrgSpec
            {
                id = OrgId.Bem,
                name = "Badan Eksekutif Mahasiswa (BEM)",
                shortName = "BEM Kampus",
                desc = "Mengelola acara besar kampus, advokasi mahasiswa, dan relasi lintas fakultas.",
                perk = "+10 Poin Org / kegiatan, relasi luas & buka Beasiswa Aktivis"
            },
            new OrgSpec
            {
                id = OrgId.UkmSeni,
                name = "UKM Seni & Karawitan Jogja",
                shortName = "UKM Seni",
                desc = "Komunitas musik, teater, dan budaya Yogyakarta untuk melepas penat kuliah.",
                perk = "+8 Poin Org / kegiatan & +16 Mood ekstra saat kumpul rutin"
            }
        };

        public static OrgSpec GetOrgById(OrgId id)
        {
            for (int i = 0; i < ORG_CATALOG.Count; i++)
            {
                if (ORG_CATALOG[i].id == id) return ORG_CATALOG[i];
            }
            return null;
        }

        public static readonly List<ScholarshipSpec> SCHOLARSHIP_CATALOG = new List<ScholarshipSpec>
        {
            new ScholarshipSpec
            {
                id = ScholarshipId.UktJogja,
                name = "Beasiswa Bantuan Mahasiswa Jogja",
                amount = 250000,
                minGpa = 2.85f,
                minOrgPoints = 0,
                desc = "Tawaran bantuan biaya hidup untuk mahasiswa dengan IPK minimal 2.85."
            },
            new ScholarshipSpec
            {
                id = ScholarshipId.Aktivis,
                name = "Beasiswa Aktivis Organisasi Kampus",
                amount = 350000,
                minGpa = 3.10f,
                minOrgPoints = 25,
                desc = "Untuk mahasiswa aktif organisasi (>= 25 poin organisasi) dan IPK minimal 3.10."
            },
            new ScholarshipSpec
            {
                id = ScholarshipId.Ppa,
                name = "Beasiswa Prestasi Akademik (PPA)",
                amount = 450000,
                minGpa = 3.50f,
                minOrgPoints = 0,
                desc = "Beasiswa bergengsi untuk mahasiswa berprestasi dengan IPK minimal 3.50."
            }
        };
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace LifeAsMahasiswa.Data
{
    public class ActiveClassSession
    {
        public CourseDef course;
        public string examType; // null, "UTS", or "UAS"
    }

    public static class CourseCatalog
    {
        public static readonly string[] WEEKDAY_NAMES =
        {
            "Minggu", "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu"
        };

        public static string GetMajorLabel(MajorId major)
        {
            switch (major)
            {
                case MajorId.Informatika: return "Teknik Informatika";
                case MajorId.Manajemen: return "Manajemen Bisnis";
                case MajorId.Komunikasi: return "Ilmu Komunikasi";
                default: return "Teknik Informatika";
            }
        }

        private static readonly Dictionary<MajorId, List<CourseDef>> COURSES = new Dictionary<MajorId, List<CourseDef>>
        {
            {
                MajorId.Informatika, new List<CourseDef>
                {
                    new CourseDef { id = "if_algo", code = "IF101", name = "Algoritma & Pemrograman", sks = 3, dayOfWeek = 1, startHour = 8, endHour = 10, roomLabel = "Ruang Kelas A" },
                    new CourseDef { id = "if_web", code = "IF102", name = "Pemrograman Web", sks = 3, dayOfWeek = 2, startHour = 13, endHour = 15, roomLabel = "Lab Komputer" },
                    new CourseDef { id = "if_db", code = "IF103", name = "Basis Data", sks = 3, dayOfWeek = 3, startHour = 8, endHour = 10, roomLabel = "Ruang Kelas A" },
                    new CourseDef { id = "if_jarkom", code = "IF104", name = "Jaringan Komputer", sks = 3, dayOfWeek = 4, startHour = 13, endHour = 15, roomLabel = "Ruang Kelas B" },
                    new CourseDef { id = "if_rpl", code = "IF105", name = "Rekayasa Perangkat Lunak", sks = 3, dayOfWeek = 5, startHour = 8, endHour = 10, roomLabel = "Ruang Kelas A" }
                }
            },
            {
                MajorId.Manajemen, new List<CourseDef>
                {
                    new CourseDef { id = "mn_pengantar", code = "MN101", name = "Pengantar Manajemen", sks = 3, dayOfWeek = 1, startHour = 8, endHour = 10, roomLabel = "Ruang Kelas A" },
                    new CourseDef { id = "mn_akun", code = "MN102", name = "Akuntansi Dasar", sks = 3, dayOfWeek = 2, startHour = 13, endHour = 15, roomLabel = "Ruang Kelas B" },
                    new CourseDef { id = "mn_pasar", code = "MN103", name = "Manajemen Pemasaran", sks = 3, dayOfWeek = 3, startHour = 8, endHour = 10, roomLabel = "Ruang Kelas A" },
                    new CourseDef { id = "mn_keu", code = "MN104", name = "Manajemen Keuangan", sks = 3, dayOfWeek = 4, startHour = 13, endHour = 15, roomLabel = "Ruang Kelas B" },
                    new CourseDef { id = "mn_umkm", code = "MN105", name = "Kewirausahaan UMKM", sks = 3, dayOfWeek = 5, startHour = 8, endHour = 10, roomLabel = "Ruang Kelas A" }
                }
            },
            {
                MajorId.Komunikasi, new List<CourseDef>
                {
                    new CourseDef { id = "km_dasar", code = "KM101", name = "Pengantar Ilmu Komunikasi", sks = 3, dayOfWeek = 1, startHour = 8, endHour = 10, roomLabel = "Ruang Kelas A" },
                    new CourseDef { id = "km_jurnal", code = "KM102", name = "Jurnalistik Digital", sks = 3, dayOfWeek = 2, startHour = 13, endHour = 15, roomLabel = "Studio Kampus" },
                    new CourseDef { id = "km_pr", code = "KM103", name = "Public Relations", sks = 3, dayOfWeek = 3, startHour = 8, endHour = 10, roomLabel = "Ruang Kelas A" },
                    new CourseDef { id = "km_media", code = "KM104", name = "Produksi Konten Media", sks = 3, dayOfWeek = 4, startHour = 13, endHour = 15, roomLabel = "Ruang Kelas B" },
                    new CourseDef { id = "km_etika", code = "KM105", name = "Etika & Hukum Media", sks = 3, dayOfWeek = 5, startHour = 8, endHour = 10, roomLabel = "Ruang Kelas A" }
                }
            }
        };

        private static readonly Dictionary<MajorId, List<QuizQuestion>> QUIZZES = new Dictionary<MajorId, List<QuizQuestion>>
        {
            {
                MajorId.Informatika, new List<QuizQuestion>
                {
                    new QuizQuestion { q = "Struktur data yang bekerja dengan prinsip LIFO (Last In, First Out) adalah...", options = new[] { "Queue", "Stack", "Linked List" }, correctIndex = 1 },
                    new QuizQuestion { q = "Perintah SQL untuk mengambil data dari tabel adalah...", options = new[] { "SELECT", "UPDATE", "DELETE" }, correctIndex = 0 },
                    new QuizQuestion { q = "Kompleksitas waktu pencarian biner (Binary Search) pada array terurut adalah...", options = new[] { "O(n)", "O(log n)", "O(n^2)" }, correctIndex = 1 },
                    new QuizQuestion { q = "Protokol standar untuk mengamankan komunikasi web terenkripsi adalah...", options = new[] { "FTP", "HTTP", "HTTPS" }, correctIndex = 2 },
                    new QuizQuestion { q = "Dalam OOP, kemampuan objek memiliki banyak bentuk metode disebut...", options = new[] { "Polymorphism", "Encapsulation", "Compilation" }, correctIndex = 0 },
                    new QuizQuestion { q = "Port default protokol HTTP tanpa enkripsi adalah...", options = new[] { "22", "80", "443" }, correctIndex = 1 },
                    new QuizQuestion { q = "Normalisasi basis data bertujuan utama untuk...", options = new[] { "Memperbanyak duplikasi", "Mengurangi redundansi data", "Menghapus primary key" }, correctIndex = 1 },
                    new QuizQuestion { q = "Perintah Git untuk menggabungkan branch fitur ke branch utama adalah...", options = new[] { "git merge", "git init", "git status" }, correctIndex = 0 },
                    new QuizQuestion { q = "Layer OSI yang menangani pengalamatan IP dan routing adalah...", options = new[] { "Physical Layer", "Network Layer", "Presentation Layer" }, correctIndex = 1 },
                    new QuizQuestion { q = "Dalam manajemen proyek Agile, rapat harian singkat tim disebut...", options = new[] { "Daily Standup", "Waterfall Review", "Hard Reset" }, correctIndex = 0 }
                }
            },
            {
                MajorId.Manajemen, new List<QuizQuestion>
                {
                    new QuizQuestion { q = "Empat fungsi dasar manajemen menurut Terry (POAC) diawali oleh...", options = new[] { "Planning", "Controlling", "Selling" }, correctIndex = 0 },
                    new QuizQuestion { q = "Persamaan dasar akuntansi yang benar adalah...", options = new[] { "Aset = Liabilitas + Ekuitas", "Aset = Modal - Utang", "Laba = Kas + Utang" }, correctIndex = 0 },
                    new QuizQuestion { q = "Konsep 4P dalam pemasaran terdiri dari Product, Price, Place, dan...", options = new[] { "Profit", "Promotion", "Power" }, correctIndex = 1 },
                    new QuizQuestion { q = "Titik impas saat total pendapatan sama dengan total biaya disebut...", options = new[] { "ROI", "Break Even Point (BEP)", "Cash Burn" }, correctIndex = 1 },
                    new QuizQuestion { q = "Analisis kekuatan, kelemahan, peluang, dan ancaman disebut analisis...", options = new[] { "SWOT", "FIFO", "KPI" }, correctIndex = 0 },
                    new QuizQuestion { q = "Biaya yang jumlahnya tetap meski volume produksi berubah disebut...", options = new[] { "Variable Cost", "Fixed Cost", "Marginal Cost" }, correctIndex = 1 },
                    new QuizQuestion { q = "Laporan yang menunjukkan posisi aset, kewajiban, dan modal pada tanggal tertentu adalah...", options = new[] { "Neraca", "Catatan Harian", "Memo Internal" }, correctIndex = 0 },
                    new QuizQuestion { q = "Segmentasi pasar berdasarkan usia dan pendapatan termasuk segmentasi...", options = new[] { "Geografis", "Demografis", "Teknis" }, correctIndex = 1 },
                    new QuizQuestion { q = "Dana darurat usaha sebaiknya disimpan dalam instrumen yang...", options = new[] { "Likuid dan mudah dicairkan", "Tidak bisa ditarik 10 tahun", "Selalu dalam bentuk barang" }, correctIndex = 0 },
                    new QuizQuestion { q = "Strategi menentukan harga rendah di awal untuk merebut pangsa pasar disebut...", options = new[] { "Price Skimming", "Penetration Pricing", "Cost Markup" }, correctIndex = 1 }
                }
            },
            {
                MajorId.Komunikasi, new List<QuizQuestion>
                {
                    new QuizQuestion { q = "Model komunikasi klasik \"Who says what in which channel to whom with what effect\" dicetuskan oleh...", options = new[] { "Harold Lasswell", "Adam Smith", "Alan Turing" }, correctIndex = 0 },
                    new QuizQuestion { q = "Prinsip penulisan berita di mana info terpenting diletakkan di awal disebut...", options = new[] { "Piramida Terbalik", "Alur Mundur", "Prolog Panjang" }, correctIndex = 0 },
                    new QuizQuestion { q = "Gangguan yang menghambat penyampaian pesan antara komunikator dan komunikan disebut...", options = new[] { "Feedback", "Noise", "Channel" }, correctIndex = 1 },
                    new QuizQuestion { q = "Siaran pers resmi yang dikirim ke media massa oleh tim PR disebut...", options = new[] { "Press Release", "Storyboard", "Clickbait" }, correctIndex = 0 },
                    new QuizQuestion { q = "Komunikasi tanpa kata-kata seperti ekspresi wajah dan gestur tubuh adalah komunikasi...", options = new[] { "Verbal", "Non-verbal", "Massa" }, correctIndex = 1 },
                    new QuizQuestion { q = "Kode etik jurnalistik mewajibkan wartawan melakukan verifikasi informasi agar...", options = new[] { "Berita akurat dan berimbang", "Judul lebih sensasional", "Terbit tanpa narasumber" }, correctIndex = 0 },
                    new QuizQuestion { q = "Proses menyusun naskah visual adegan per adegan sebelum syuting video disebut...", options = new[] { "Storyboard", "Indexing", "Auditing" }, correctIndex = 0 },
                    new QuizQuestion { q = "Komunikasi yang dilakukan kepada diri sendiri sebelum mengambil keputusan disebut komunikasi...", options = new[] { "Intrapersonal", "Publik", "Organisasi" }, correctIndex = 0 },
                    new QuizQuestion { q = "Istilah untuk berita bohong yang disengaja demi menyesatkan publik adalah...", options = new[] { "Feature", "Hoaks", "Editorial" }, correctIndex = 1 },
                    new QuizQuestion { q = "Dalam krisis PR, langkah awal yang paling tepat bagi organisasi adalah...", options = new[] { "Menghilang tanpa klarifikasi", "Memberi pernyataan transparan dan cepat", "Menyalahkan audiens" }, correctIndex = 1 }
                }
            }
        };

        public static List<CourseDef> GetCourses(MajorId major)
        {
            return COURSES[major];
        }

        public static List<QuizQuestion> GetQuizBank(MajorId major)
        {
            return QUIZZES[major];
        }

        public static int GetDayOfWeekIndex(int day)
        {
            int mod = (day - 1) % 7;
            return mod == 6 ? 0 : mod + 1;
        }

        public static string GetWeekdayName(int day)
        {
            return WEEKDAY_NAMES[GetDayOfWeekIndex(day)];
        }

        public static string IsExamDay(int day)
        {
            if (day == 14 || day == 15) return "UTS";
            if (day == 28 || day == 29) return "UAS";
            return null;
        }

        public static List<CourseDef> GetTodayCourses(MajorId major, int day)
        {
            int dow = GetDayOfWeekIndex(day);
            List<CourseDef> result = new List<CourseDef>();
            if (dow == 0 || dow == 6) return result;
            List<CourseDef> all = COURSES[major];
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].dayOfWeek == dow) result.Add(all[i]);
            }
            return result;
        }

        public static ActiveClassSession GetActiveClassSession(GameState state)
        {
            string examType = IsExamDay(state.day);
            float hour = state.minuteOfDay / 60f;
            List<CourseDef> allCourses = COURSES[state.major];

            if (!string.IsNullOrEmpty(examType))
            {
                bool inMorning = hour >= 7.5f && hour <= 11.5f;
                bool inAfternoon = hour >= 12.5f && hour <= 16.5f;
                if (!inMorning && !inAfternoon) return null;

                for (int i = 0; i < allCourses.Count; i++)
                {
                    CourseDef c = allCourses[i];
                    CourseProgress prog = state.GetCourseProgress(c.id);
                    if (prog == null) continue;
                    if (examType == "UTS" && !prog.hasUtsScore)
                    {
                        return new ActiveClassSession { course = c, examType = "UTS" };
                    }
                    if (examType == "UAS" && !prog.hasUasScore)
                    {
                        return new ActiveClassSession { course = c, examType = "UAS" };
                    }
                }
                return null;
            }

            List<CourseDef> todayCourses = GetTodayCourses(state.major, state.day);
            for (int i = 0; i < todayCourses.Count; i++)
            {
                CourseDef c = todayCourses[i];
                string slotKey = state.day + "-" + c.id;
                if (state.HasAttendedSlot(slotKey)) continue;
                if (hour >= c.startHour - 0.5f && hour <= c.startHour + 0.55f)
                {
                    return new ActiveClassSession { course = c, examType = null };
                }
            }
            return null;
        }

        public static int ComputeCourseNumericScore(CourseProgress p)
        {
            int totalSessions = p.attended + p.missed;
            float attendancePct = totalSessions > 0 ? ((float)p.attended / totalSessions) * 100f : 80f;
            float quizAvg = p.quizCount > 0 ? (float)p.quizTotal / p.quizCount : 75f;
            float assignAvg = p.assignmentCount > 0 ? (float)p.assignmentScoreSum / p.assignmentCount : 75f;
            float uts = p.hasUtsScore ? p.utsScore : quizAvg;
            float uas = p.hasUasScore ? p.uasScore : uts;
            float finalScore = attendancePct * 0.15f + quizAvg * 0.2f + assignAvg * 0.2f + uts * 0.2f + uas * 0.25f;
            return Mathf.Clamp(Mathf.RoundToInt(finalScore), 0, 100);
        }

        public static void ScoreToGradePoint(int score, out string letter, out float point)
        {
            if (score >= 85) { letter = "A"; point = 4.0f; return; }
            if (score >= 80) { letter = "A-"; point = 3.7f; return; }
            if (score >= 75) { letter = "B+"; point = 3.3f; return; }
            if (score >= 70) { letter = "B"; point = 3.0f; return; }
            if (score >= 65) { letter = "B-"; point = 2.7f; return; }
            if (score >= 60) { letter = "C+"; point = 2.3f; return; }
            if (score >= 55) { letter = "C"; point = 2.0f; return; }
            if (score >= 45) { letter = "D"; point = 1.0f; return; }
            letter = "E";
            point = 0.0f;
        }

        public static float CalculateGPA(GameState state)
        {
            List<CourseDef> courses = COURSES[state.major];
            float totalPoints = 0f;
            int totalSks = 0;
            for (int i = 0; i < courses.Count; i++)
            {
                CourseDef c = courses[i];
                CourseProgress prog = state.GetCourseProgress(c.id);
                if (prog == null) continue;
                int score = ComputeCourseNumericScore(prog);
                ScoreToGradePoint(score, out _, out float pt);
                totalPoints += pt * c.sks;
                totalSks += c.sks;
            }
            if (totalSks <= 0) return 0f;
            return (float)Math.Round(totalPoints / totalSks, 2);
        }

        public static int CalculateAttendanceRate(GameState state)
        {
            int att = 0;
            int total = 0;
            for (int i = 0; i < state.courseProgress.Count; i++)
            {
                CourseProgress prog = state.courseProgress[i];
                att += prog.attended;
                total += prog.attended + prog.missed;
            }
            return total == 0 ? 100 : Mathf.RoundToInt(((float)att / total) * 100f);
        }
    }
}

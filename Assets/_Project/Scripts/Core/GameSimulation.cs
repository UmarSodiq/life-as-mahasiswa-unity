using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using LifeAsMahasiswa.Data;

namespace LifeAsMahasiswa.Core
{
    public class ActionResult
    {
        public bool ok;
        public string msg;
    }

    public static class GameSimulation
    {
        public const string SAVE_FILE_NAME = "life_as_mahasiswa_save_v1.json";

        // Interior room bounds (meters, relative to kos room origin)
        public const float ROOM_MIN_X = -2.75f;
        public const float ROOM_MAX_X = 2.75f;
        public const float ROOM_MIN_Z = -2.55f;
        public const float ROOM_MAX_Z = 2.25f;
        public const float DOOR_MIN_X = -0.88f;
        public const float DOOR_MAX_X = 0.88f;
        public const float DOOR_MIN_Z = 1.50f;

        private static int _uidCounter = 1;

        public static string NextUid(string prefix = "id")
        {
            _uidCounter += 1;
            long ms = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            return prefix + "_" + ms.ToString("x") + "_" + _uidCounter;
        }

        public static string SaveFilePath
        {
            get { return Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME); }
        }

        public static void GetDefaultSlot(FurnitureId fid, out float x, out float z, out float rotY)
        {
            switch (fid)
            {
                case FurnitureId.KasurBusa: x = -1.75f; z = -1.55f; rotY = 0f; break;
                case FurnitureId.Tikar: x = -1.75f; z = -1.55f; rotY = 0f; break;
                case FurnitureId.Lemari: x = 2.15f; z = -2.05f; rotY = 0f; break;
                case FurnitureId.MejaBelajar: x = 1.95f; z = -0.45f; rotY = -90f; break;
                case FurnitureId.MejaLipat: x = 1.95f; z = -0.45f; rotY = -90f; break;
                case FurnitureId.KipasAngin: x = -2.20f; z = 0.45f; rotY = 0f; break;
                case FurnitureId.Galon: x = 2.25f; z = 1.15f; rotY = 0f; break;
                case FurnitureId.RiceCooker: x = 1.55f; z = 1.15f; rotY = 0f; break;
                default: x = 0f; z = 0f; rotY = 0f; break;
            }
        }

        public static void GetFurnitureFootprint(FurnitureId itemId, float rotYDeg, out float halfW, out float halfD)
        {
            FurnitureSpec spec = GameCatalog.GetFurnitureSpec(itemId);
            int quarterTurns = Mathf.Abs(Mathf.RoundToInt(rotYDeg / 90f));
            bool rotated = (quarterTurns % 2) == 1;
            float w = rotated ? spec.depth : spec.width;
            float d = rotated ? spec.width : spec.depth;
            halfW = w * 0.5f;
            halfD = d * 0.5f;
        }

        public static bool IsRoomPlacementValid(
            FurnitureId itemId,
            float x,
            float z,
            float rotYDeg,
            List<PlacedFurniture> existing)
        {
            GetFurnitureFootprint(itemId, rotYDeg, out float halfW, out float halfD);
            float minX = x - halfW;
            float maxX = x + halfW;
            float minZ = z - halfD;
            float maxZ = z + halfD;

            if (minX < ROOM_MIN_X || maxX > ROOM_MAX_X || minZ < ROOM_MIN_Z || maxZ > ROOM_MAX_Z)
            {
                return false;
            }

            if (maxX > DOOR_MIN_X && minX < DOOR_MAX_X && maxZ > DOOR_MIN_Z)
            {
                return false;
            }

            const float pad = 0.04f;
            for (int i = 0; i < existing.Count; i++)
            {
                PlacedFurniture item = existing[i];
                GetFurnitureFootprint(item.itemId, item.rotY, out float fw, out float fd);
                bool overlapX = (maxX - pad) > (item.x - fw) && (minX + pad) < (item.x + fw);
                bool overlapZ = (maxZ - pad) > (item.z - fd) && (minZ + pad) < (item.z + fd);
                if (overlapX && overlapZ) return false;
            }

            return true;
        }

        public static bool HasFurniture(GameState state, FurnitureId itemId)
        {
            for (int i = 0; i < state.placedFurniture.Count; i++)
            {
                if (state.placedFurniture[i].itemId == itemId) return true;
            }
            return false;
        }

        public static WeatherType PickWeatherForDay(int seed)
        {
            float r = ((seed * 37 + 13) % 10) / 10f;
            if (r < 0.55f) return WeatherType.Cerah;
            if (r < 0.80f) return WeatherType.Mendung;
            return WeatherType.Hujan;
        }

        public static Assignment CreateAssignmentForDay(GameState state, int day)
        {
            List<CourseDef> courses = CourseCatalog.GetCourses(state.major);
            if (courses == null || courses.Count == 0) return null;
            CourseDef course = courses[(day + state.semester) % courses.Count];
            string[] templates = { "Ringkasan Materi", "Studi Kasus", "Laporan Praktikum", "Makalah Analisis" };
            string title = templates[(day + state.assignments.Count) % templates.Length] + " " + course.code;

            return new Assignment
            {
                id = NextUid("tgs"),
                courseId = course.id,
                courseName = course.name,
                title = title,
                dueDay = Mathf.Min(30, day + 3),
                progress = 0,
                qualityBonus = 0,
                completed = false,
                needsPrint = (day % 2) == 1,
                printed = false
            };
        }

        public static GameState CreateNewGameState(string playerName, Honorific honorific, MajorId major, KosId kosId)
        {
            KosOption kos = GameCatalog.GetKosById(kosId);
            string cleanName = string.IsNullOrWhiteSpace(playerName) ? "Bima" : playerName.Trim();
            int initialCash = 600000;
            int initialBank = GameCatalog.INITIAL_CAPITAL - initialCash - kos.rent;

            GameState state = new GameState
            {
                version = 1,
                playerName = cleanName,
                honorific = honorific,
                major = major,
                kosId = kosId,
                semester = 1,
                day = 1,
                minuteOfDay = 390f, // 06:30
                weather = WeatherType.Cerah,
                scene = SceneId.Neighborhood,
                cash = initialCash,
                bank = initialBank,
                energy = 95f,
                hunger = 82f,
                mood = 85f,
                electricity = 85f,
                roomLightOn = true,
                kosDoorOpen = false,
                ownsMotor = false,
                motorFuel = 100f,
                rentPaidThisMonth = true,
                unpaidMonths = 0,
                emergencyParentUsedThisSem = false,
                lateFineAppliedThisMonth = false,
                joinedOrg = OrgId.None,
                orgPoints = 0,
                sfxEnabled = true
            };

            bool hasGalon = false;
            for (int i = 0; i < kos.includedFurniture.Length; i++)
            {
                FurnitureId fid = kos.includedFurniture[i];
                if (fid == FurnitureId.Galon) hasGalon = true;
                GetDefaultSlot(fid, out float sx, out float sz, out float srot);
                state.placedFurniture.Add(new PlacedFurniture
                {
                    uid = NextUid("furn"),
                    itemId = fid,
                    x = sx,
                    z = sz,
                    rotY = srot
                });
            }
            state.galonServings = hasGalon ? 10 : 0;

            List<CourseDef> courses = CourseCatalog.GetCourses(major);
            for (int i = 0; i < courses.Count; i++)
            {
                state.courseProgress.Add(new CourseProgress
                {
                    courseId = courses[i].id,
                    attended = 0,
                    missed = 0,
                    quizTotal = 0,
                    quizCount = 0,
                    assignmentScoreSum = 0,
                    assignmentCount = 0,
                    hasUtsScore = false,
                    hasUasScore = false
                });
            }

            state.SetInventory(ConsumableId.MiInstan, 2);
            state.SetInventory(ConsumableId.AirBotol, 1);
            state.SetInventory(ConsumableId.KopiSachet, 1);

            state.transactions.Add(new Transaction
            {
                id = NextUid("tx"),
                semester = 1,
                day = 1,
                time = "06:00",
                category = TxCategory.Kiriman,
                label = "Modal Awal Merantau dari Orang Tua",
                amount = GameCatalog.INITIAL_CAPITAL,
                method = PaymentMethod.Bank
            });

            state.transactions.Add(new Transaction
            {
                id = NextUid("tx"),
                semester = 1,
                day = 1,
                time = "06:15",
                category = TxCategory.SewaKos,
                label = "Sewa Bulan 1 (" + kos.name + ")",
                amount = -kos.rent,
                method = PaymentMethod.Bank
            });

            string call = honorific + " " + cleanName;
            state.messages.Add(new ChatMessage
            {
                id = NextUid("wa"),
                sender = "Ibu & Bapak",
                role = "Orang Tua",
                semester = 1,
                day = 1,
                time = "06:10",
                text = "Hati-hati merantau di Jogja ya, " + call + ". Modal awal Rp 3.000.000 sudah ditransfer. Kiriman bulanan Rp 1.800.000 turun tiap tanggal 1. Atur uang kos & kuliah dengan baik!",
                read = false
            });

            state.messages.Add(new ChatMessage
            {
                id = NextUid("wa"),
                sender = "Bu Siti (Ibu Kos)",
                role = "Pemilik Kos",
                semester = 1,
                day = 1,
                time = "06:20",
                text = kos.tier == KosTier.Kosong
                    ? "Selamat datang di " + kos.name + "! Karena kos kosong, silakan beli kasur/tikar, meja & kipas di Mebel Barokah depan gang. Kardus kiriman nanti Ibu taruh depan pintu kamar."
                    : "Selamat datang di " + kos.name + "! Jangan lupa bayar sewa bulan depan sebelum tanggal 30 lewat DompetKu ya.",
                read = false
            });

            state.messages.Add(new ChatMessage
            {
                id = NextUid("wa"),
                sender = "Rian (Teman Sekelas)",
                role = "Mahasiswa",
                semester = 1,
                day = 1,
                time = "06:25",
                text = "Bro/Sis! Nanti jam 08:00 ada kelas perdana lho. Kalau malas jalan kaki dari kos, pesan JogjaRide di HP aja. Jangan lupa mampir Sekretariat Organisasi kampus juga!",
                read = false
            });

            Assignment firstAssign = CreateAssignmentForDay(state, 1);
            if (firstAssign != null) state.assignments.Add(firstAssign);

            return state;
        }

        public static void SaveGameState(GameState state)
        {
            if (state == null) return;
            try
            {
                string json = JsonUtility.ToJson(state, true);
                File.WriteAllText(SaveFilePath, json);
            }
            catch (Exception e)
            {
                Debug.LogWarning("Gagal menyimpan game: " + e.Message);
            }
        }

        public static GameState LoadGameState()
        {
            try
            {
                if (!File.Exists(SaveFilePath)) return null;
                string raw = File.ReadAllText(SaveFilePath);
                if (string.IsNullOrEmpty(raw)) return null;
                GameState parsed = JsonUtility.FromJson<GameState>(raw);
                if (parsed == null || parsed.version != 1 || string.IsNullOrEmpty(parsed.playerName)) return null;
                return parsed;
            }
            catch (Exception e)
            {
                Debug.LogWarning("Gagal memuat save: " + e.Message);
                return null;
            }
        }

        public static bool HasSavedGame()
        {
            return LoadGameState() != null;
        }

        public static void ClearSavedGame()
        {
            try
            {
                if (File.Exists(SaveFilePath)) File.Delete(SaveFilePath);
            }
            catch (Exception e)
            {
                Debug.LogWarning("Gagal menghapus save: " + e.Message);
            }
        }

        public static int TotalMoney(GameState state)
        {
            return state.cash + state.bank;
        }

        public static void PushWaMessage(GameState state, string sender, string role, string text)
        {
            state.messages.Insert(0, new ChatMessage
            {
                id = NextUid("wa"),
                sender = sender,
                role = role,
                semester = state.semester,
                day = state.day,
                time = DialogueCatalog.FormatTime(state.minuteOfDay),
                text = text,
                read = false
            });
        }

        public static void AddMoney(GameState state, int amount, PaymentMethod method, TxCategory category, string label)
        {
            if (method == PaymentMethod.Cash) state.cash += amount;
            else state.bank += amount;

            state.transactions.Insert(0, new Transaction
            {
                id = NextUid("tx"),
                semester = state.semester,
                day = state.day,
                time = DialogueCatalog.FormatTime(state.minuteOfDay),
                category = category,
                label = label,
                amount = amount,
                method = method
            });
        }

        public static bool SpendMoney(GameState state, int amount, TxCategory category, string label, PaymentMethod preferred = PaymentMethod.Cash)
        {
            if (amount <= 0) return true;

            if (preferred == PaymentMethod.Cash && state.cash >= amount)
            {
                state.cash -= amount;
                InsertTx(state, category, label, -amount, PaymentMethod.Cash);
                return true;
            }
            if (state.bank >= amount)
            {
                state.bank -= amount;
                InsertTx(state, category, label, -amount, PaymentMethod.Bank);
                return true;
            }
            if (state.cash >= amount)
            {
                state.cash -= amount;
                InsertTx(state, category, label, -amount, PaymentMethod.Cash);
                return true;
            }
            if (state.cash + state.bank >= amount)
            {
                int rem = amount - state.cash;
                state.cash = 0;
                state.bank -= rem;
                InsertTx(state, category, label + " (Tunai+Bank)", -amount, PaymentMethod.Bank);
                return true;
            }
            return false;
        }

        private static void InsertTx(GameState state, TxCategory category, string label, int amount, PaymentMethod method)
        {
            state.transactions.Insert(0, new Transaction
            {
                id = NextUid("tx"),
                semester = state.semester,
                day = state.day,
                time = DialogueCatalog.FormatTime(state.minuteOfDay),
                category = category,
                label = label,
                amount = amount,
                method = method
            });
        }

        public static bool TransferCashBank(GameState state, bool withdrawToCash, int amount)
        {
            if (amount <= 0) return false;
            if (withdrawToCash)
            {
                if (state.bank < amount) return false;
                state.bank -= amount;
                state.cash += amount;
            }
            else
            {
                if (state.cash < amount) return false;
                state.cash -= amount;
                state.bank += amount;
            }
            return true;
        }

        public static DeliveryBox SpawnDeliveryBox(GameState state, FurnitureId itemId)
        {
            int index = state.deliveryBoxes.Count;
            int col = index % 4;
            int row = index / 4;
            DeliveryBox box = new DeliveryBox
            {
                uid = NextUid("box"),
                itemId = itemId,
                x = -1.35f + col * 0.85f,
                z = 3.90f + row * 0.85f
            };
            state.deliveryBoxes.Add(box);
            return box;
        }

        public static ActionResult BuyFurniture(GameState state, FurnitureId itemId)
        {
            FurnitureSpec spec = GameCatalog.GetFurnitureSpec(itemId);
            bool alreadyOwned = HasFurniture(state, itemId);
            if (!alreadyOwned)
            {
                for (int i = 0; i < state.deliveryBoxes.Count; i++)
                {
                    if (state.deliveryBoxes[i].itemId == itemId)
                    {
                        alreadyOwned = true;
                        break;
                    }
                }
            }
            if (alreadyOwned)
            {
                return new ActionResult { ok = false, msg = "Kamu sudah memiliki " + spec.name + "!" };
            }

            if (!SpendMoney(state, spec.price, TxCategory.Perabotan, "Beli " + spec.name, PaymentMethod.Bank))
            {
                return new ActionResult { ok = false, msg = "Uang tidak cukup (butuh " + DialogueCatalog.FormatRp(spec.price) + ")." };
            }

            if (itemId == FurnitureId.Galon) state.galonServings = 10;
            SpawnDeliveryBox(state, itemId);
            return new ActionResult
            {
                ok = true,
                msg = spec.name + " dibeli! Kardus sudah diantar di depan teras kamar kosmu."
            };
        }

        public static ActionResult BuyMotor(GameState state)
        {
            if (state.ownsMotor) return new ActionResult { ok = false, msg = "Kamu sudah punya motor." };
            if (!SpendMoney(state, GameCatalog.MOTOR_PRICE, TxCategory.KendaraanBensin, "Beli Motor Mahasiswa Bekas", PaymentMethod.Bank))
            {
                return new ActionResult { ok = false, msg = "Saldo tidak cukup (butuh " + DialogueCatalog.FormatRp(GameCatalog.MOTOR_PRICE) + ")." };
            }
            state.ownsMotor = true;
            state.motorFuel = 100f;
            return new ActionResult { ok = true, msg = "Motor Mahasiswa sudah terparkir di depan kos (bensin penuh 100%)!" };
        }

        public static ActionResult TravelBetweenScenes(GameState state, SceneId target, TravelMode mode)
        {
            if (state.scene == target)
            {
                return new ActionResult { ok = false, msg = "Kamu sudah berada di lokasi tersebut." };
            }
            KosOption kos = GameCatalog.GetKosById(state.kosId);
            bool raining = state.weather == WeatherType.Hujan;

            if (mode == TravelMode.Walk)
            {
                int energyCost = kos.walkEnergyCost + (raining ? 6 : 0);
                if (state.energy <= energyCost + 4)
                {
                    return new ActionResult { ok = false, msg = "Energimu terlalu lemah untuk jalan kaki! Coba naik JogjaRide Ojol atau istirahat." };
                }
                state.energy = Mathf.Clamp(state.energy - energyCost, 5f, 100f);
                if (raining) state.mood = Mathf.Clamp(state.mood - 8f, 0f, 100f);
                AdvanceTime(state, kos.walkMinutes, false);
                state.scene = target;
                return new ActionResult
                {
                    ok = true,
                    msg = "Jalan kaki " + kos.walkMinutes + " menit (" + kos.distanceKm.ToString("0.##") + " km)" + (raining ? " kehujanan" : "") + "."
                };
            }

            if (mode == TravelMode.Motor)
            {
                if (!state.ownsMotor) return new ActionResult { ok = false, msg = "Kamu belum memiliki motor." };
                if (state.motorFuel < kos.motorFuelCost)
                {
                    return new ActionResult { ok = false, msg = "Bensin motor hampir habis! Isi bensin dulu di Pom Mini atau naik Ojol." };
                }
                state.motorFuel = Mathf.Clamp(state.motorFuel - kos.motorFuelCost, 0f, 100f);
                state.energy = Mathf.Clamp(state.energy - 2f, 0f, 100f);
                AdvanceTime(state, kos.motorMinutes, false);
                state.scene = target;
                return new ActionResult
                {
                    ok = true,
                    msg = "Naik motor tiba dalam " + kos.motorMinutes + " menit (Bensin -" + kos.motorFuelCost + "%)."
                };
            }

            // Ojol JogjaRide
            string dirLabel = target == SceneId.Campus ? "Kos -> Kampus" : "Kampus -> Kos";
            if (!SpendMoney(state, kos.ojolFare, TxCategory.Transportasi, "JogjaRide " + dirLabel, PaymentMethod.Bank))
            {
                return new ActionResult { ok = false, msg = "Saldo tidak cukup untuk JogjaRide (" + DialogueCatalog.FormatRp(kos.ojolFare) + ")." };
            }
            AdvanceTime(state, Mathf.Max(4, kos.motorMinutes + 2), false);
            state.mood = Mathf.Clamp(state.mood + 2f, 0f, 100f);
            state.scene = target;
            return new ActionResult
            {
                ok = true,
                msg = "JogjaRide sampai! Ongkos " + DialogueCatalog.FormatRp(kos.ojolFare) + " terpotong."
            };
        }

        public static bool AdvanceTime(GameState state, float deltaGameMinutes, bool inRoom)
        {
            if (!string.IsNullOrEmpty(state.gameOverReason) || state.pendingSemesterReport) return false;
            float prevMin = state.minuteOfDay;
            state.minuteOfDay += deltaGameMinutes;

            float hours = deltaGameMinutes / 60f;
            state.hunger = Mathf.Clamp(state.hunger - hours * 4.0f, 0f, 100f);
            float hungerPenalty = state.hunger < 15f ? 2.2f : 1.0f;
            float energyDrain = hours * 2.5f * hungerPenalty;

            float curHour = state.minuteOfDay / 60f;
            if (inRoom && curHour >= 11f && curHour <= 16f && !HasFurniture(state, FurnitureId.KipasAngin))
            {
                energyDrain += hours * 2.5f;
                state.mood = Mathf.Clamp(state.mood - hours * 2.2f, 0f, 100f);
            }

            state.energy = Mathf.Clamp(state.energy - energyDrain, 0f, 100f);

            if (state.roomLightOn && state.electricity > 0f)
            {
                float elecDrain = hours * (HasFurniture(state, FurnitureId.KipasAngin) ? 1.5f : 1.0f);
                state.electricity = Mathf.Clamp(state.electricity - elecDrain, 0f, 100f);
                if (state.electricity <= 0f) state.roomLightOn = false;
            }

            if (string.IsNullOrEmpty(CourseCatalog.IsExamDay(state.day)))
            {
                List<CourseDef> todayCourses = CourseCatalog.GetTodayCourses(state.major, state.day);
                for (int i = 0; i < todayCourses.Count; i++)
                {
                    CourseDef c = todayCourses[i];
                    string slotKey = state.day + "-" + c.id;
                    float cutoffMin = (c.startHour + 0.65f) * 60f;
                    if (prevMin < cutoffMin && state.minuteOfDay >= cutoffMin && !state.HasAttendedSlot(slotKey))
                    {
                        state.MarkAttendedSlot(slotKey);
                        CourseProgress prog = state.GetCourseProgress(c.id);
                        if (prog != null) prog.missed += 1;
                    }
                }
            }

            if (state.energy <= 0f || state.minuteOfDay >= 25f * 60f)
            {
                HandleFaint(state);
                return true;
            }
            return false;
        }

        private static void HandleFaint(GameState state)
        {
            int fee = Mathf.Min(25000, TotalMoney(state));
            if (fee > 0)
            {
                SpendMoney(state, fee, TxCategory.Lainnya, "Beli Vitamin & Obat Klinik (Kelelahan)", PaymentMethod.Cash);
            }
            state.energy = 62f;
            state.hunger = Mathf.Max(45f, state.hunger);
            state.mood = Mathf.Clamp(state.mood - 15f, 0f, 100f);
            RollToNextDay(state, 9f * 60f + 30f, "Kamu pingsan kelelahan semalam dan bangun kesiangan (09:30).");
        }

        public static string SleepToNextDay(GameState state)
        {
            bool hasBed = HasFurniture(state, FurnitureId.KasurBusa);
            bool hasMat = HasFurniture(state, FurnitureId.Tikar);
            bool hasWardrobe = HasFurniture(state, FurnitureId.Lemari);

            float energyGain = 45f;
            float moodDelta = -12f;
            string sleepDesc = "Tidur di lantai keramik terasa dingin dan pegal.";

            if (hasBed)
            {
                energyGain = 100f;
                moodDelta = 12f;
                sleepDesc = "Tidur pulas di atas kasur busa.";
            }
            else if (hasMat)
            {
                energyGain = 72f;
                moodDelta = -2f;
                sleepDesc = "Tidur di tikar lipat lumayan membantu, meski punggung sedikit pegal.";
            }

            if (hasWardrobe) moodDelta += 6f;
            if (state.electricity <= 0f)
            {
                moodDelta -= 6f;
                sleepDesc += " Kamar gelap tanpa token listrik.";
            }

            state.energy = Mathf.Clamp(state.energy + energyGain, 0f, 100f);
            state.mood = Mathf.Clamp(state.mood + moodDelta, 0f, 100f);
            state.hunger = Mathf.Clamp(state.hunger - 12f, 0f, 100f);

            RollToNextDay(state, 6f * 60f + 30f, sleepDesc);
            return sleepDesc;
        }

        private static void RollToNextDay(GameState state, float wakeMinute, string sleepNote)
        {
            state.lastNightSleepNote = sleepNote;
            state.scene = SceneId.Neighborhood;
            state.attendedClassSlotsToday.Clear();
            state.partTimeDoneToday = false;
            state.orgActivityDoneToday = false;

            for (int i = 0; i < state.assignments.Count; i++)
            {
                Assignment a = state.assignments[i];
                if (!a.completed && state.day >= a.dueDay)
                {
                    a.completed = true;
                    CourseProgress prog = state.GetCourseProgress(a.courseId);
                    if (prog != null)
                    {
                        prog.assignmentScoreSum += Mathf.RoundToInt(a.progress * 0.4f);
                        prog.assignmentCount += 1;
                    }
                }
            }

            if (state.day >= 30)
            {
                state.pendingSemesterReport = true;
                SaveGameState(state);
                return;
            }

            state.day += 1;
            state.minuteOfDay = wakeMinute;
            state.weather = PickWeatherForDay(state.day + state.semester * 7);

            if (state.day == 25 && !state.rentPaidThisMonth)
            {
                KosOption kos = GameCatalog.GetKosById(state.kosId);
                PushWaMessage(
                    state,
                    "Bu Siti (Ibu Kos)",
                    "Pemilik Kos",
                    "Pengingat " + DialogueCatalog.GetHonorificCall(state) + ": jatuh tempo sewa " + kos.name + " (" + DialogueCatalog.FormatRp(kos.rent) + ") tanggal 30 ya. Cek DompetKu."
                );
            }

            if (state.day == 14)
            {
                PushWaMessage(
                    state,
                    "SIAKAD Kampus",
                    "Akademik",
                    "Hari ini & besok (Hari 14-15) adalah jadwal UTS! Silakan masuk Ruang Kelas antara 07:30-11:30 atau 12:30-16:30."
                );
            }
            if (state.day == 28)
            {
                PushWaMessage(
                    state,
                    "SIAKAD Kampus",
                    "Akademik",
                    "Hari ini & besok (Hari 28-29) adalah jadwal UAS! Pastikan semua mata kuliah diikuti agar IPK maksimal."
                );
            }

            int activeAssignCount = 0;
            for (int i = 0; i < state.assignments.Count; i++)
            {
                if (!state.assignments[i].completed) activeAssignCount += 1;
            }
            if ((state.day % 4) == 2 && activeAssignCount < 2)
            {
                Assignment na = CreateAssignmentForDay(state, state.day);
                if (na != null) state.assignments.Add(na);
            }

            SaveGameState(state);
        }

        public static ActionResult PayMonthlyRent(GameState state)
        {
            KosOption kos = GameCatalog.GetKosById(state.kosId);
            if (state.rentPaidThisMonth && state.unpaidMonths == 0)
            {
                return new ActionResult { ok = false, msg = "Sewa kos bulan ini sudah lunas!" };
            }
            int due = kos.rent + (state.lateFineAppliedThisMonth ? GameCatalog.LATE_RENT_FINE : 0);
            if (!SpendMoney(state, due, TxCategory.SewaKos, "Bayar Sewa " + kos.name, PaymentMethod.Bank))
            {
                return new ActionResult { ok = false, msg = "Saldo tidak cukup untuk bayar sewa (" + DialogueCatalog.FormatRp(due) + ")." };
            }
            state.rentPaidThisMonth = true;
            state.unpaidMonths = 0;
            state.lateFineAppliedThisMonth = false;
            SaveGameState(state);
            return new ActionResult { ok = true, msg = "Sewa " + kos.name + " (" + DialogueCatalog.FormatRp(due) + ") berhasil dibayar!" };
        }

        public static void AdvanceToNextSemester(GameState state)
        {
            KosOption kos = GameCatalog.GetKosById(state.kosId);
            float gpa = CourseCatalog.CalculateGPA(state);
            int att = CourseCatalog.CalculateAttendanceRate(state);

            if (!state.rentPaidThisMonth)
            {
                state.unpaidMonths += 1;
                state.lateFineAppliedThisMonth = true;
                if (state.unpaidMonths >= 2)
                {
                    state.gameOverReason = "Kamu menunggak sewa " + kos.name + " selama 2 bulan berturut-turut sehingga terpaksa diminta mengosongkan kamar oleh Bu Siti.";
                    state.pendingSemesterReport = false;
                    SaveGameState(state);
                    return;
                }
            }

            if (gpa < 1.5f || att < 50)
            {
                state.gameOverReason = "Evaluasi Akademik Akhir Semester " + state.semester + ": IPK kamu (" + gpa.ToString("0.00") + ") atau presensi (" + att + "%) di bawah standar minimal kelulusan (DO).";
                state.pendingSemesterReport = false;
                SaveGameState(state);
                return;
            }

            state.semester += 1;
            state.day = 1;
            state.minuteOfDay = 390f;
            state.weather = PickWeatherForDay(state.day + state.semester * 11);
            state.pendingSemesterReport = false;
            state.rentPaidThisMonth = false;
            state.emergencyParentUsedThisSem = false;
            state.attendedClassSlotsToday.Clear();
            state.claimedScholarships.Clear();
            state.assignments.Clear();

            state.courseProgress.Clear();
            List<CourseDef> courses = CourseCatalog.GetCourses(state.major);
            for (int i = 0; i < courses.Count; i++)
            {
                state.courseProgress.Add(new CourseProgress
                {
                    courseId = courses[i].id,
                    attended = 0,
                    missed = 0,
                    quizTotal = 0,
                    quizCount = 0,
                    assignmentScoreSum = 0,
                    assignmentCount = 0,
                    hasUtsScore = false,
                    hasUasScore = false
                });
            }

            Assignment firstAssign = CreateAssignmentForDay(state, 1);
            if (firstAssign != null) state.assignments.Add(firstAssign);

            AddMoney(
                state,
                GameCatalog.MONTHLY_ALLOWANCE,
                PaymentMethod.Bank,
                TxCategory.Kiriman,
                "Kiriman Bulanan Orang Tua (Semester " + state.semester + ")"
            );

            PushWaMessage(
                state,
                "Ibu & Bapak",
                "Orang Tua",
                "Selamat naik ke Semester " + state.semester + ", " + DialogueCatalog.GetHonorificCall(state) + "! Kiriman " + DialogueCatalog.FormatRp(GameCatalog.MONTHLY_ALLOWANCE) + " sudah masuk M-Bank. Jangan lupa sisihkan buat bayar kos ya."
            );

            if (state.unpaidMonths == 1)
            {
                PushWaMessage(
                    state,
                    "Bu Siti (Ibu Kos)",
                    "Pemilik Kos",
                    "Perhatian " + DialogueCatalog.GetHonorificCall(state) + ", sewa bulan lalu masih nunggak dan kena denda " + DialogueCatalog.FormatRp(GameCatalog.LATE_RENT_FINE) + ". Segera bayar di DompetKu agar tidak diusir bulan ini."
                );
            }

            if (state.semester == 3)
            {
                PushWaMessage(
                    state,
                    "Mas Agung (Warmindo)",
                    "Burjo Jogja",
                    "Halo " + DialogueCatalog.GetHonorificCall(state) + "! Selamat sudah masuk Semester 3! Sekarang kamu sudah boleh kerja Part-Time di Warmindo (+Rp 55.000 + makan) & Freelance Ketik di Perpustakaan!"
                );
            }

            SaveGameState(state);
        }

        public static ActionResult RequestEmergencyParentHelp(GameState state)
        {
            if (state.semester >= 3)
            {
                return new ActionResult { ok = false, msg = "Sudah Semester 3+, sekarang kamu bisa cari uang sendiri lewat Part-Time!" };
            }
            if (state.emergencyParentUsedThisSem)
            {
                return new ActionResult { ok = false, msg = "Bantuan darurat orang tua hanya tersedia 1x per semester." };
            }
            if (TotalMoney(state) >= 100000)
            {
                return new ActionResult { ok = false, msg = "Uangmu masih cukup (>= Rp 100.000). Gunakan dulu dengan hemat!" };
            }
            state.emergencyParentUsedThisSem = true;
            AddMoney(state, 200000, PaymentMethod.Bank, TxCategory.Kiriman, "Kiriman Darurat Orang Tua");
            PushWaMessage(
                state,
                "Ibu & Bapak",
                "Orang Tua",
                "Ibu transfer dana darurat Rp 200.000 ya. Lebih hemat lagi pengeluarannya di Jogja."
            );
            SaveGameState(state);
            return new ActionResult { ok = true, msg = "Kiriman darurat Rp 200.000 berhasil masuk ke M-Bank!" };
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using LifeAsMahasiswa.Core;
using LifeAsMahasiswa.Data;

namespace LifeAsMahasiswa.UI
{
    public class ModalUIController
    {
        private readonly GameObject _canvasGo;
        private readonly RectTransform _safeRoot;
        private readonly RectTransform _window;
        private readonly Text _titleText;
        private readonly Text _subText;
        private readonly Button _closeBtn;
        private readonly RectTransform _bodyContent;
        private readonly ScrollRect _scrollRect;

        private readonly Func<GameState> _getState;
        private readonly ProceduralAudioManager _audio;
        private readonly Action _onChanged;
        private readonly Action<SceneId> _onTraveled;
        private readonly Action<string> _onRepackFurniture;
        private readonly Action _onRestart;
        private readonly Action<string, string> _showToast;

        // Warmindo part-time minigame state
        private bool _minigameActive;
        private float _minigameTimer;
        private int _minigameScore;
        private string _minigameOrder;
        private Text _minigameTimeText;
        private Text _minigameScoreText;
        private Text _minigameOrderText;

        public bool IsOpen { get; private set; }

        public ModalUIController(
            Func<GameState> getState,
            ProceduralAudioManager audio,
            Action onChanged,
            Action<SceneId> onTraveled,
            Action<string> onRepackFurniture,
            Action onRestart,
            Action<string, string> showToast)
        {
            _getState = getState;
            _audio = audio;
            _onChanged = onChanged;
            _onTraveled = onTraveled;
            _onRepackFurniture = onRepackFurniture;
            _onRestart = onRestart;
            _showToast = showToast;

            _canvasGo = UiFactory.CreateCanvas("ModalCanvas", 40, out _safeRoot);
            RectTransform dim = UiFactory.CreatePanel(_safeRoot, "Dim", new Color(0f, 0f, 0f, 0.60f));
            UiFactory.Stretch(dim);

            _window = UiFactory.CreatePanel(dim, "ModalCard", UiFactory.CreamBg, true);
            _window.anchorMin = new Vector2(0.10f, 0.08f);
            _window.anchorMax = new Vector2(0.90f, 0.92f);
            _window.offsetMin = Vector2.zero;
            _window.offsetMax = Vector2.zero;

            VerticalLayoutGroup vlg = _window.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(24, 24, 20, 20);
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            RectTransform hdr = UiFactory.CreateRow(_window, 12f);
            RectTransform hdrLeft = UiFactory.CreatePanel(hdr, "HdrText", Color.clear);
            hdrLeft.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup hv = hdrLeft.gameObject.AddComponent<VerticalLayoutGroup>();
            hv.spacing = 4f;
            hv.childControlWidth = true;
            hv.childControlHeight = true;
            _titleText = UiFactory.CreateText(hdrLeft, "Judul", 30, UiFactory.DarkInk, FontStyle.Bold);
            _subText = UiFactory.CreateText(hdrLeft, "", 20, UiFactory.MutedInk);

            _closeBtn = UiFactory.CreateButton(hdr, "X", UiFactory.DangerRed, Color.white, 24, () =>
            {
                _audio.PlayClick();
                Close();
            }, 52f, 64f);

            _bodyContent = UiFactory.CreateScrollView(_window, out _scrollRect, 10f, 8);
            _canvasGo.SetActive(false);
        }

        public void Close()
        {
            _minigameActive = false;
            IsOpen = false;
            _canvasGo.SetActive(false);
        }

        public void Tick(float dt)
        {
            if (!_minigameActive) return;
            _minigameTimer -= dt;
            if (_minigameTimeText != null) _minigameTimeText.text = "Sisa Waktu: " + Mathf.Max(0, Mathf.CeilToInt(_minigameTimer)) + " dtk";
            if (_minigameTimer <= 0f)
            {
                _minigameActive = false;
                GameState state = _getState();
                int pay = 55000 + Mathf.Min(25000, _minigameScore * 2500);
                GameSimulation.AddMoney(state, pay, PaymentMethod.Cash, TxCategory.PartTime, "Part-Time Warmindo (" + _minigameScore + " porsi)");
                state.energy = Mathf.Clamp(state.energy - 25f, 5f, 100f);
                state.hunger = Mathf.Clamp(state.hunger + 30f, 0f, 100f);
                state.mood = Mathf.Clamp(state.mood - 4f, 0f, 100f);
                state.partTimeDoneToday = true;
                state.partTimeCountTotal += 1;
                GameSimulation.AdvanceTime(state, 150f, false);
                _audio.PlaySuccess();
                _showToast("Shift selesai! Upah " + DialogueCatalog.FormatRp(pay) + " + makan gratis!", "success");
                _onChanged();
                Close();
            }
        }

        private void PrepareModal(string title, string subtitle, bool allowClose = true)
        {
            _minigameActive = false;
            IsOpen = true;
            _canvasGo.SetActive(true);
            _titleText.text = title;
            _subText.text = subtitle ?? "";
            _subText.gameObject.SetActive(!string.IsNullOrEmpty(subtitle));
            _closeBtn.gameObject.SetActive(allowClose);
            UiFactory.ClearChildren(_bodyContent);
            if (_scrollRect != null) _scrollRect.verticalNormalizedPosition = 1f;
        }

        public void HandleInteract(InteractableMeta meta)
        {
            if (meta == null) return;
            GameState state = _getState();
            switch (meta.kind)
            {
                case InteractKind.NpcBuSiti:
                    OpenBuSitiDialog(state);
                    break;
                case InteractKind.NpcRian:
                    OpenDialog("Rian — Teman Kuliah", DialogueCatalog.GetRianDialogue(state));
                    break;
                case InteractKind.NpcPakHendra:
                    OpenDialog("Pak Hendra — Dosen", DialogueCatalog.GetPakHendraDialogue(state));
                    break;
                case InteractKind.ShopMebel:
                    OpenMebelShop();
                    break;
                case InteractKind.ShopWarmindo:
                    OpenWarmindo();
                    break;
                case InteractKind.ShopAngkringan:
                    OpenAngkringan();
                    break;
                case InteractKind.ShopWarung:
                    OpenWarung();
                    break;
                case InteractKind.PomMini:
                    OpenPomMini();
                    break;
                case InteractKind.HalteCampus:
                case InteractKind.MotorParked:
                    OpenTravelModal(SceneId.Campus);
                    break;
                case InteractKind.CampusGateReturn:
                    OpenTravelModal(SceneId.Neighborhood);
                    break;
                case InteractKind.FloorSleep:
                    OpenSleepModal();
                    break;
                case InteractKind.PlacedFurniture:
                    OpenFurnitureAction(meta.furnitureId, meta.uid);
                    break;
                case InteractKind.CampusClass:
                    OpenClassOrExam();
                    break;
                case InteractKind.CampusLibrary:
                    OpenLibrary();
                    break;
                case InteractKind.CampusOrg:
                    OpenOrgModal();
                    break;
                case InteractKind.CampusKantin:
                    OpenKantin();
                    break;
                case InteractKind.CampusBoard:
                    OpenCampusBoard();
                    break;
            }
        }

        private void OpenDialog(string title, string text)
        {
            _audio.PlayClick();
            PrepareModal(title, "");
            RectTransform box = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 8f, 20);
            UiFactory.CreateText(box, text, 22, UiFactory.DarkInk);
            UiFactory.CreateButton(_bodyContent, "Tutup", UiFactory.SlateBtn, Color.white, 21, () =>
            {
                _audio.PlayClick();
                Close();
            }, 56f, 220f);
        }

        private void OpenBuSitiDialog(GameState state)
        {
            _audio.PlayClick();
            PrepareModal("Bu Siti — Ibu Kos", "");
            RectTransform box = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 8f, 20);
            UiFactory.CreateText(box, DialogueCatalog.GetBuSitiDialogue(state), 22, UiFactory.DarkInk);

            RectTransform row = UiFactory.CreateRow(_bodyContent, 12f);
            if (!state.rentPaidThisMonth || state.unpaidMonths > 0)
            {
                UiFactory.CreateButton(row, "Bayar Sewa Kos Sekarang", UiFactory.Terracotta, Color.white, 21, () =>
                {
                    ActionResult res = GameSimulation.PayMonthlyRent(state);
                    _showToast(res.msg, res.ok ? "success" : "error");
                    if (res.ok) _audio.PlaySuccess(); else _audio.PlayError();
                    _onChanged();
                    Close();
                }, 56f, 340f);
            }
            UiFactory.CreateButton(row, "Tutup", UiFactory.SlateBtn, Color.white, 21, () =>
            {
                _audio.PlayClick();
                Close();
            }, 56f, 180f);
        }

        private void OpenMebelShop()
        {
            GameState state = _getState();
            float hour = state.minuteOfDay / 60f;
            if (hour < 8f || hour >= 20f)
            {
                OpenDialog("Mebel Barokah Tutup", "Toko Mebel Pak Slamet buka pukul 08:00 - 20:00 WIB.");
                return;
            }
            _audio.PlayClick();
            PrepareModal("Toko Mebel Barokah — Pak Slamet", DialogueCatalog.GetPakSlametDialogue(state));

            for (int i = 0; i < GameCatalog.FURNITURE_LIST.Count; i++)
            {
                FurnitureSpec f = GameCatalog.FURNITURE_LIST[i];
                bool placed = GameSimulation.HasFurniture(state, f.id);
                bool inBox = false;
                for (int b = 0; b < state.deliveryBoxes.Count; b++)
                {
                    if (state.deliveryBoxes[b].itemId == f.id) { inBox = true; break; }
                }

                RectTransform rowCard = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 14);
                RectTransform top = UiFactory.CreateRow(rowCard, 10f);
                Text nm = UiFactory.CreateText(top, f.name, 22, UiFactory.DarkInk, FontStyle.Bold);
                nm.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
                UiFactory.CreateText(top, DialogueCatalog.FormatRp(f.price), 21, UiFactory.Terracotta, FontStyle.Bold, TextAnchor.MiddleRight);
                UiFactory.CreateText(rowCard, f.shortEffect + " · " + f.description, 18, UiFactory.MutedInk);

                if (placed)
                {
                    UiFactory.CreateText(rowCard, "Sudah Terpasang di Kamar", 18, UiFactory.GreenBtn, FontStyle.Bold);
                }
                else if (inBox)
                {
                    UiFactory.CreateText(rowCard, "Kardus Sudah Di Teras Kos", 18, UiFactory.Gold, FontStyle.Bold);
                }
                else
                {
                    FurnitureId fid = f.id;
                    UiFactory.CreateButton(rowCard, "Beli & Kirim Kardus", UiFactory.Terracotta, Color.white, 19, () =>
                    {
                        ActionResult res = GameSimulation.BuyFurniture(state, fid);
                        if (res.ok) _audio.PlayCoin(); else _audio.PlayError();
                        _showToast(res.msg, res.ok ? "success" : "error");
                        _onChanged();
                        OpenMebelShop();
                    }, 48f, 280f);
                }
            }
        }

        private void OpenWarmindo()
        {
            GameState state = _getState();
            float hour = state.minuteOfDay / 60f;
            if (hour < 7f || hour >= 22f)
            {
                OpenDialog("Warmindo Tutup", "Warmindo Mas Agung buka pukul 07:00 - 22:00 WIB.");
                return;
            }
            _audio.PlayClick();
            PrepareModal("Warmindo Burjo Mas Agung", DialogueCatalog.GetMasAgungDialogue(state));

            bool canWork = state.semester >= 3 && !state.partTimeDoneToday && state.energy >= 28f;
            string ptDesc = state.semester < 3
                ? "Terkunci: Terbuka mulai Semester 3 (sekarang Semester " + state.semester + ")."
                : (state.partTimeDoneToday ? "Kamu sudah kerja shift hari ini." : "Shift 2,5 jam · -25 Energi · Upah Rp 55.000 + Tips + Makan Gratis!");

            RectTransform ptCard = UiFactory.CreateCard(_bodyContent, new Color(0.92f, 0.98f, 0.94f), 8f, 16);
            UiFactory.CreateText(ptCard, "Part-Time Jaga Warmindo", 22, UiFactory.GreenBtn, FontStyle.Bold);
            UiFactory.CreateText(ptCard, ptDesc, 19, UiFactory.MutedInk);
            Button ptBtn = UiFactory.CreateButton(ptCard, state.semester < 3 ? "Terkunci (Sem 3+)" : "Kerja Shift", UiFactory.GreenBtn, Color.white, 20, StartWarmindoMinigame, 50f, 260f);
            ptBtn.interactable = canWork;

            for (int i = 0; i < GameCatalog.WARMINDO_MENU.Count; i++)
            {
                MenuItemDef m = GameCatalog.WARMINDO_MENU[i];
                AddMenuRow(state, m, "Warmindo: " + m.name, 20f);
            }
        }

        private void StartWarmindoMinigame()
        {
            GameState state = _getState();
            if (state.semester < 3) return;

            PrepareModal("Shift Part-Time Warmindo", "Ketuk tombol pesanan yang diminta pembeli secepat mungkin!", false);
            _minigameScore = 0;
            _minigameTimer = 18f;
            string[] orders = { "Indomie Goreng Telur", "Magelangan Pedas", "Es Nutrisari Jeruk", "Nasi Orak-Arik" };
            _minigameOrder = orders[0];
            _minigameActive = true;

            RectTransform statRow = UiFactory.CreateRow(_bodyContent, 12f);
            _minigameTimeText = UiFactory.CreateText(statRow, "Sisa Waktu: 18 dtk", 23, UiFactory.Terracotta, FontStyle.Bold);
            _minigameTimeText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            _minigameScoreText = UiFactory.CreateText(statRow, "Pesanan Selesai: 0", 23, UiFactory.GreenBtn, FontStyle.Bold, TextAnchor.MiddleRight);

            RectTransform orderBox = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 20);
            _minigameOrderText = UiFactory.CreateText(orderBox, "Pelanggan pesan: \"" + _minigameOrder + "\"", 28, UiFactory.DarkInk, FontStyle.Bold, TextAnchor.MiddleCenter);

            for (int i = 0; i < orders.Length; i++)
            {
                string pick = orders[i];
                UiFactory.CreateButton(_bodyContent, pick, UiFactory.Teal, Color.white, 22, () =>
                {
                    if (!_minigameActive) return;
                    if (pick == _minigameOrder)
                    {
                        _minigameScore++;
                        _audio.PlayCoin();
                    }
                    else
                    {
                        _audio.PlayError();
                    }
                    _minigameOrder = orders[UnityEngine.Random.Range(0, orders.Length)];
                    _minigameScoreText.text = "Pesanan Selesai: " + _minigameScore;
                    _minigameOrderText.text = "Pelanggan pesan: \"" + _minigameOrder + "\"";
                }, 62f);
            }
        }

        private void OpenAngkringan()
        {
            GameState state = _getState();
            float hour = state.minuteOfDay / 60f;
            if (hour < 17f || hour >= 23.6f)
            {
                OpenDialog("Angkringan Lik Karto", "Angkringan baru gelar lapak pukul 17:00 - 23:30 WIB saat Jogja mulai syahdu.");
                return;
            }
            _audio.PlayClick();
            PrepareModal("Angkringan Lik Karto", DialogueCatalog.GetLikKartoDialogue(state));
            for (int i = 0; i < GameCatalog.ANGKRINGAN_MENU.Count; i++)
            {
                MenuItemDef m = GameCatalog.ANGKRINGAN_MENU[i];
                AddMenuRow(state, m, "Angkringan: " + m.name, 25f);
            }
        }

        private void OpenKantin()
        {
            GameState state = _getState();
            float hour = state.minuteOfDay / 60f;
            if (hour < 7.5f || hour >= 16.5f)
            {
                OpenDialog("Kantin Kampus Tutup", "Kantin Kampus buka pukul 07:30 - 16:30 WIB.");
                return;
            }
            _audio.PlayClick();
            PrepareModal("Kantin Kampus UNJ", "Makan siang cepat di sela jadwal kuliah.");
            for (int i = 0; i < GameCatalog.KANTIN_MENU.Count; i++)
            {
                MenuItemDef m = GameCatalog.KANTIN_MENU[i];
                AddMenuRow(state, m, "Kantin: " + m.name, 15f);
            }
        }

        private void AddMenuRow(GameState state, MenuItemDef m, string txLabel, float minutesCost)
        {
            RectTransform card = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 14);
            RectTransform top = UiFactory.CreateRow(card, 10f);
            Text nm = UiFactory.CreateText(top, m.name, 21, UiFactory.DarkInk, FontStyle.Bold);
            nm.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            UiFactory.CreateText(top, DialogueCatalog.FormatRp(m.price), 21, UiFactory.Terracotta, FontStyle.Bold, TextAnchor.MiddleRight);
            UiFactory.CreateText(card, m.desc + " (+" + m.hunger + " Kenyang, +" + m.energy + " Energi, +" + m.mood + " Mood)", 18, UiFactory.MutedInk);

            UiFactory.CreateButton(card, "Beli & Santap", UiFactory.Terracotta, Color.white, 19, () =>
            {
                if (!GameSimulation.SpendMoney(state, m.price, TxCategory.Makan, txLabel, PaymentMethod.Cash))
                {
                    _audio.PlayError();
                    _showToast("Uang tidak cukup!", "error");
                    return;
                }
                state.hunger = Mathf.Clamp(state.hunger + m.hunger, 0f, 100f);
                state.energy = Mathf.Clamp(state.energy + m.energy, 0f, 100f);
                state.mood = Mathf.Clamp(state.mood + m.mood, 0f, 100f);
                GameSimulation.AdvanceTime(state, minutesCost, false);
                _audio.PlayCoin();
                _showToast("Menikmati " + m.name + "!", "success");
                _onChanged();
                Close();
            }, 46f, 220f);
        }

        private void OpenWarung()
        {
            GameState state = _getState();
            float hour = state.minuteOfDay / 60f;
            if (hour < 7f || hour >= 21.5f)
            {
                OpenDialog("Warung Mbak Yuni Tutup", "Warung & Fotokopi Mbak Yuni buka pukul 07:00 - 21:30 WIB.");
                return;
            }
            _audio.PlayClick();
            PrepareModal("Warung, Listrik & Fotokopi Mbak Yuni", DialogueCatalog.GetMbakYuniDialogue(state));

            for (int i = 0; i < GameCatalog.WARUNG_ITEMS.Count; i++)
            {
                WarungItemDef w = GameCatalog.WARUNG_ITEMS[i];
                RectTransform card = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 14);
                RectTransform top = UiFactory.CreateRow(card, 10f);
                Text nm = UiFactory.CreateText(top, w.name, 21, UiFactory.DarkInk, FontStyle.Bold);
                nm.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
                UiFactory.CreateText(top, DialogueCatalog.FormatRp(w.price), 21, UiFactory.Terracotta, FontStyle.Bold, TextAnchor.MiddleRight);
                UiFactory.CreateText(card, w.desc, 18, UiFactory.MutedInk);

                WarungItemDef captured = w;
                UiFactory.CreateButton(card, "Beli", UiFactory.Teal, Color.white, 19, () =>
                {
                    if (captured.kind == WarungItemKind.ServiceGalon && !GameSimulation.HasFurniture(state, FurnitureId.Galon))
                    {
                        _audio.PlayError();
                        _showToast("Kamu belum memasang Dispenser Galon di kamar!", "error");
                        return;
                    }
                    TxCategory cat = captured.kind == WarungItemKind.KuliahItem
                        ? TxCategory.Kuliah
                        : (captured.kind == WarungItemKind.Consumable ? TxCategory.Makan : TxCategory.ListrikKebutuhan);

                    if (!GameSimulation.SpendMoney(state, captured.price, cat, captured.name, PaymentMethod.Cash))
                    {
                        _audio.PlayError();
                        _showToast("Uang tidak cukup!", "error");
                        return;
                    }

                    if (captured.kind == WarungItemKind.ServiceElectricity)
                    {
                        state.electricity = Mathf.Min(100f, state.electricity + 50f);
                        _showToast("Token listrik terisi (+50%)!", "success");
                    }
                    else if (captured.kind == WarungItemKind.ServiceLaundry)
                    {
                        state.mood = Mathf.Clamp(state.mood + 14f, 0f, 100f);
                        GameSimulation.AdvanceTime(state, 20f, false);
                        _showToast("Baju rapi wangi! +14 Mood.", "success");
                    }
                    else if (captured.kind == WarungItemKind.ServiceGalon)
                    {
                        state.galonServings = 10;
                        _showToast("Galon terisi penuh (10 takaran)!", "success");
                    }
                    else if (captured.hasConsumable)
                    {
                        int addQty = captured.consumableId == ConsumableId.Beras ? 4 : (captured.consumableId == ConsumableId.Telur ? 2 : 1);
                        state.AddInventory(captured.consumableId, addQty);
                        _showToast(captured.name + " masuk ke Tas!", "success");
                    }

                    _audio.PlayCoin();
                    _onChanged();
                }, 46f, 180f);
            }
        }

        private void OpenPomMini()
        {
            GameState state = _getState();
            _audio.PlayClick();
            if (!state.ownsMotor)
            {
                OpenDialog("Pom Mini Pertamini", "Kamu belum memiliki Motor Mahasiswa. Beli Motor Mahasiswa bekas (Rp 650.000) lewat HP -> DompetKu.");
                return;
            }
            PrepareModal("Pom Mini Pertamini", "Sisa bensin motormu saat ini: " + Mathf.RoundToInt(state.motorFuel) + "%");

            AddFuelCard(state, "Pertalite 1 Liter (+40% Bensin)", "Cukup untuk beberapa kali PP kampus.", 10000, 40f);
            AddFuelCard(state, "Isi Penuh Tangki (100%)", "Siap tempuh kuliah sebulan penuh.", 22000, 100f);
        }

        private void AddFuelCard(GameState state, string name, string desc, int price, float addAmount)
        {
            RectTransform card = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 14);
            UiFactory.CreateText(card, name + " — " + DialogueCatalog.FormatRp(price), 21, UiFactory.DarkInk, FontStyle.Bold);
            UiFactory.CreateText(card, desc, 18, UiFactory.MutedInk);
            UiFactory.CreateButton(card, "Isi Bensin", UiFactory.Terracotta, Color.white, 19, () =>
            {
                if (!GameSimulation.SpendMoney(state, price, TxCategory.KendaraanBensin, name, PaymentMethod.Cash))
                {
                    _audio.PlayError();
                    _showToast("Uang tidak cukup!", "error");
                    return;
                }
                state.motorFuel = addAmount >= 100f ? 100f : Mathf.Min(100f, state.motorFuel + addAmount);
                _audio.PlayCoin();
                _showToast("Bensin terisi!", "success");
                _onChanged();
                OpenPomMini();
            }, 48f, 200f);
        }

        private void OpenTravelModal(SceneId target)
        {
            GameState state = _getState();
            KosOption kos = GameCatalog.GetKosById(state.kosId);
            string destTitle = target == SceneId.Campus ? "Berangkat ke Kampus UNJ" : ("Pulang ke " + kos.name);
            _audio.PlayClick();
            PrepareModal(destTitle, "Jarak " + kos.area + " <-> Kampus: " + kos.distanceKm.ToString("0.##") + " km · Cuaca: " + state.weather);

            AddTravelCard(state, target, TravelMode.Walk, "Jalan Kaki",
                "Gratis · Waktu " + kos.walkMinutes + " mnt · Energi -" + kos.walkEnergyCost + (state.weather == WeatherType.Hujan ? " (+6 hujan)" : ""), true);
            AddTravelCard(state, target, TravelMode.Ojol, "JogjaRide (Ojol)",
                "Praktis & cepat (~" + Mathf.Max(4, kos.motorMinutes + 2) + " mnt) · Tarif " + DialogueCatalog.FormatRp(kos.ojolFare), true);
            AddTravelCard(state, target, TravelMode.Motor, "Motor Sendiri",
                state.ownsMotor ? ("Cepat (" + kos.motorMinutes + " mnt) · Bensin -" + kos.motorFuelCost + "% (sisa " + Mathf.RoundToInt(state.motorFuel) + "%)") : "Belum punya motor (beli Rp 650rb di DompetKu)",
                state.ownsMotor);
        }

        private void AddTravelCard(GameState state, SceneId target, TravelMode mode, string title, string desc, bool enabled)
        {
            RectTransform card = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 14);
            UiFactory.CreateText(card, title, 21, UiFactory.DarkInk, FontStyle.Bold);
            UiFactory.CreateText(card, desc, 18, UiFactory.MutedInk);
            Button btn = UiFactory.CreateButton(card, "Berangkat", mode == TravelMode.Ojol ? UiFactory.GreenBtn : UiFactory.Teal, Color.white, 19, () =>
            {
                ActionResult res = GameSimulation.TravelBetweenScenes(state, target, mode);
                if (!res.ok)
                {
                    _audio.PlayError();
                    _showToast(res.msg, "error");
                    return;
                }
                if (mode == TravelMode.Walk) _audio.PlayClick(); else _audio.PlayMotor();
                _showToast(res.msg, "success");
                Close();
                _onTraveled(target);
            }, 48f, 220f);
            btn.interactable = enabled;
        }

        private void OpenSleepModal()
        {
            GameState state = _getState();
            bool hasBed = GameSimulation.HasFurniture(state, FurnitureId.KasurBusa);
            bool hasMat = GameSimulation.HasFurniture(state, FurnitureId.Tikar);
            string sleepInfo = hasBed ? "Kasur Busa siap (+100 Energi, +12 Mood)." : (hasMat ? "Tikar Lipat siap (+72 Energi, -2 Mood)." : "Kamar belum ada kasur/tikar! Tidur di lantai (+45 Energi, -12 Mood).");

            _audio.PlayClick();
            PrepareModal("Istirahat / Tidur Malam", sleepInfo);

            RectTransform info = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 8f, 16);
            string nextLabel = state.day == 30 ? "Evaluasi Akhir Bulan/Semester" : ((state.day + 1) + "/30");
            UiFactory.CreateText(info, "Tidur akan memajukan waktu ke 06:30 pagi hari berikutnya (Hari " + nextLabel + ").", 20, UiFactory.DarkInk);

            RectTransform row = UiFactory.CreateRow(_bodyContent, 12f);
            UiFactory.CreateButton(row, "Batal", UiFactory.SlateBtn, Color.white, 20, () => { _audio.PlayClick(); Close(); }, 54f, 180f);
            UiFactory.CreateButton(row, "Tidur Sekarang", UiFactory.Terracotta, Color.white, 20, () =>
            {
                _audio.PlaySleep();
                string note = GameSimulation.SleepToNextDay(state);
                Close();
                _onChanged();
                if (state.pendingSemesterReport) OpenSemesterReportModal();
                else _showToast("Selamat pagi! " + note, "info");
            }, 54f, 260f);
        }

        private void OpenFurnitureAction(FurnitureId fid, string uid)
        {
            GameState state = _getState();
            if (fid == FurnitureId.KasurBusa || fid == FurnitureId.Tikar) { OpenSleepModal(); return; }
            if (fid == FurnitureId.MejaLipat || fid == FurnitureId.MejaBelajar) { OpenStudyInRoomModal(fid == FurnitureId.MejaBelajar); return; }
            if (fid == FurnitureId.Galon)
            {
                _audio.PlayClick();
                if (state.galonServings <= 0)
                {
                    OpenDialog("Galon Kosong", "Air galon habis! Beli isi ulang Rp 6.000 di Warung Mbak Yuni.");
                    return;
                }
                state.galonServings -= 1;
                state.energy = Mathf.Clamp(state.energy + 8f, 0f, 100f);
                state.mood = Mathf.Clamp(state.mood + 6f, 0f, 100f);
                _audio.PlaySuccess();
                _showToast("Minum air segar dari galon (+8 Energi, +6 Mood). Sisa " + state.galonServings + "/10.", "success");
                _onChanged();
                return;
            }
            if (fid == FurnitureId.RiceCooker) { OpenRiceCookerModal(); return; }

            FurnitureSpec spec = GameCatalog.GetFurnitureSpec(fid);
            PrepareModal(spec.name, spec.shortEffect);
            RectTransform box = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 8f, 18);
            UiFactory.CreateText(box, spec.description, 20, UiFactory.DarkInk);

            RectTransform row = UiFactory.CreateRow(_bodyContent, 12f);
            UiFactory.CreateButton(row, "Geser / Bungkus Posisi", UiFactory.Teal, Color.white, 20, () =>
            {
                Close();
                _onRepackFurniture(uid);
            }, 54f, 300f);
            UiFactory.CreateButton(row, "Tutup", UiFactory.SlateBtn, Color.white, 20, () => { _audio.PlayClick(); Close(); }, 54f, 180f);
        }

        private void OpenStudyInRoomModal(bool isDesk)
        {
            GameState state = _getState();
            bool hasDiktat = state.GetInventory(ConsumableId.DiktatKuliah) > 0;
            _audio.PlayClick();
            PrepareModal((isDesk ? "Meja Belajar + Kursi" : "Meja Lipat") + " — Nugas di Kamar",
                (isDesk ? "Nyaman & cepat (+68% progres tugas)." : "Cukup nyaman (+50% progres).") + (hasDiktat ? " Diktat Kuliah aktif (+12 kualitas)!" : ""));

            int activeCount = 0;
            for (int i = 0; i < state.assignments.Count; i++)
            {
                Assignment a = state.assignments[i];
                if (a.completed) continue;
                activeCount++;

                RectTransform card = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 14);
                string prStr = a.needsPrint ? (a.printed ? " · Sudah Print" : " · Butuh Print") : "";
                UiFactory.CreateText(card, a.title + " (" + a.courseName + ")", 21, UiFactory.DarkInk, FontStyle.Bold);
                UiFactory.CreateText(card, "Progres: " + a.progress + "% · Deadline H" + a.dueDay + prStr, 18, UiFactory.MutedInk);

                Assignment captured = a;
                UiFactory.CreateButton(card, "Kerjakan (60 mnt)", UiFactory.Terracotta, Color.white, 19, () =>
                {
                    if (state.energy < 14f) { _audio.PlayError(); _showToast("Terlalu lelah, istirahat atau makan dulu!", "error"); return; }
                    int gain = isDesk ? 68 : 50;
                    captured.progress = Mathf.Min(100, captured.progress + gain);
                    if (hasDiktat) captured.qualityBonus = 12;
                    if (captured.needsPrint && !captured.printed && state.GetInventory(ConsumableId.PrintTugas) > 0)
                    {
                        state.AddInventory(ConsumableId.PrintTugas, -1);
                        captured.printed = true;
                        _showToast("Kupon Print & Jilid Tugas otomatis dipakai!", "info");
                    }
                    state.energy = Mathf.Clamp(state.energy - 12f, 0f, 100f);
                    state.mood = Mathf.Clamp(state.mood - 4f, 0f, 100f);
                    GameSimulation.AdvanceTime(state, 60f, true);

                    if (captured.progress >= 100)
                    {
                        if (captured.needsPrint && !captured.printed)
                        {
                            _showToast("Konten 100%! Beli Print & Jilid Tugas di Mbak Yuni dulu.", "warn");
                        }
                        else
                        {
                            captured.completed = true;
                            CourseProgress prog = state.GetCourseProgress(captured.courseId);
                            int score = Mathf.Min(100, (isDesk ? 84 : 76) + captured.qualityBonus);
                            if (prog != null) { prog.assignmentScoreSum += score; prog.assignmentCount += 1; }
                            _audio.PlaySuccess();
                            _showToast("Tugas \"" + captured.title + "\" selesai (Nilai " + score + ")!", "success");
                        }
                    }
                    else
                    {
                        _audio.PlayClick();
                        _showToast("Progres tugas naik menjadi " + captured.progress + "%!", "info");
                    }
                    _onChanged();
                    OpenStudyInRoomModal(isDesk);
                }, 48f, 240f);
            }

            if (activeCount == 0)
            {
                RectTransform card = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 8f, 16);
                UiFactory.CreateText(card, "Tidak ada tugas aktif! Mau belajar mandiri?", 20, UiFactory.DarkInk);
                UiFactory.CreateButton(card, "Belajar Mandiri (45 mnt, -8E, +4M)", UiFactory.Teal, Color.white, 19, () =>
                {
                    if (state.energy < 10f) { _audio.PlayError(); _showToast("Energi terlalu rendah!", "error"); return; }
                    state.energy = Mathf.Clamp(state.energy - 8f, 0f, 100f);
                    state.mood = Mathf.Clamp(state.mood + 4f, 0f, 100f);
                    GameSimulation.AdvanceTime(state, 45f, true);
                    _audio.PlaySuccess();
                    _showToast("Belajar mandiri selesai!", "success");
                    _onChanged();
                    Close();
                }, 50f, 380f);
            }
        }

        private void OpenRiceCookerModal()
        {
            GameState state = _getState();
            int beras = state.GetInventory(ConsumableId.Beras);
            int mi = state.GetInventory(ConsumableId.MiInstan);
            int telur = state.GetInventory(ConsumableId.Telur);

            _audio.PlayClick();
            PrepareModal("Rice Cooker Mini — Masak Hemat", "Stok: Beras " + beras + " porsi · Mi Instan " + mi + "x · Telur " + telur + "x");

            AddCookCard(state, "Mi Instan Rebus", "Butuh 1 Mi Instan (+36 Kenyang, +4 Energi, +4 Mood)", mi > 0, () =>
            {
                state.AddInventory(ConsumableId.MiInstan, -1);
                FinishCook(state, 36f, 4f, 4f, "Mi Instan");
            });
            AddCookCard(state, "Nasi Hangat + Telur Ceplok", "Butuh 1 Beras + 1 Telur (+58 Kenyang, +12 Energi, +8 Mood)", beras > 0 && telur > 0, () =>
            {
                state.AddInventory(ConsumableId.Beras, -1);
                state.AddInventory(ConsumableId.Telur, -1);
                FinishCook(state, 58f, 12f, 8f, "Nasi Telur");
            });
            AddCookCard(state, "Mi Instan + Telur", "Butuh 1 Mi Instan + 1 Telur (+50 Kenyang, +10 Energi, +8 Mood)", mi > 0 && telur > 0, () =>
            {
                state.AddInventory(ConsumableId.MiInstan, -1);
                state.AddInventory(ConsumableId.Telur, -1);
                FinishCook(state, 50f, 10f, 8f, "Mi Telur");
            });
        }

        private void AddCookCard(GameState state, string name, string desc, bool canCook, Action onCook)
        {
            RectTransform card = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 14);
            UiFactory.CreateText(card, name, 21, UiFactory.DarkInk, FontStyle.Bold);
            UiFactory.CreateText(card, desc, 18, UiFactory.MutedInk);
            Button btn = UiFactory.CreateButton(card, "Masak", UiFactory.Terracotta, Color.white, 19, onCook, 46f, 180f);
            btn.interactable = canCook;
        }

        private void FinishCook(GameState state, float h, float e, float m, string label)
        {
            state.hunger = Mathf.Clamp(state.hunger + h, 0f, 100f);
            state.energy = Mathf.Clamp(state.energy + e, 0f, 100f);
            state.mood = Mathf.Clamp(state.mood + m, 0f, 100f);
            GameSimulation.AdvanceTime(state, 18f, true);
            _audio.PlaySuccess();
            _showToast("Masak " + label + " selesai! Kenyang dan hemat.", "success");
            _onChanged();
            Close();
        }

        private void OpenClassOrExam()
        {
            GameState state = _getState();
            ActiveClassSession session = CourseCatalog.GetActiveClassSession(state);
            if (session == null)
            {
                List<CourseDef> today = CourseCatalog.GetTodayCourses(state.major, state.day);
                string exam = CourseCatalog.IsExamDay(state.day);
                string msg;
                if (!string.IsNullOrEmpty(exam))
                {
                    msg = "Hari ini jadwal " + exam + "! Ruang ujian buka pukul 07:30-11:30 dan 12:30-16:30.";
                }
                else if (today.Count == 0)
                {
                    msg = "Akhir pekan (Sabtu/Minggu) tidak ada jadwal kelas. Gunakan untuk nugas, organisasi, atau istirahat.";
                }
                else
                {
                    string listStr = "";
                    for (int i = 0; i < today.Count; i++)
                    {
                        if (i > 0) listStr += ", ";
                        listStr += today[i].name + " (" + today[i].startHour.ToString("00") + ":00)";
                    }
                    msg = "Belum ada kelas yang buka di jam " + DialogueCatalog.FormatTime(state.minuteOfDay) + ". Jadwal hari ini: " + listStr + ".";
                }
                OpenDialog("Ruang Kuliah Kosong", msg);
                return;
            }

            List<QuizQuestion> bank = new List<QuizQuestion>(CourseCatalog.GetQuizBank(state.major));
            for (int i = 0; i < bank.Count; i++)
            {
                int r = UnityEngine.Random.Range(i, bank.Count);
                QuizQuestion tmp = bank[i];
                bank[i] = bank[r];
                bank[r] = tmp;
            }

            int totalQ = string.IsNullOrEmpty(session.examType) ? 2 : 3;
            List<QuizQuestion> questions = bank.GetRange(0, Mathf.Min(totalQ, bank.Count));
            RenderQuizQuestion(state, session, questions, 0, 0);
        }

        private void RenderQuizQuestion(GameState state, ActiveClassSession session, List<QuizQuestion> questions, int qIdx, int correct)
        {
            QuizQuestion q = questions[qIdx];
            string modeTitle = string.IsNullOrEmpty(session.examType) ? "Kuliah Tatap Muka" : session.examType;
            _audio.PlayClick();
            PrepareModal(session.course.code + " — " + session.course.name, modeTitle + " · Soal " + (qIdx + 1) + "/" + questions.Count, false);

            RectTransform qBox = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 8f, 18);
            UiFactory.CreateText(qBox, q.q, 23, UiFactory.DarkInk, FontStyle.Bold);

            for (int i = 0; i < q.options.Length; i++)
            {
                int pick = i;
                string prefix = ((char)('A' + i)).ToString() + ". ";
                UiFactory.CreateButton(_bodyContent, prefix + q.options[i], UiFactory.Teal, Color.white, 20, () =>
                {
                    int nextCorrect = correct;
                    if (pick == q.correctIndex) { nextCorrect++; _audio.PlaySuccess(); }
                    else { _audio.PlayError(); }

                    if (qIdx + 1 < questions.Count)
                    {
                        RenderQuizQuestion(state, session, questions, qIdx + 1, nextCorrect);
                    }
                    else
                    {
                        FinishClassSession(state, session, nextCorrect, questions.Count);
                    }
                }, 58f);
            }
        }

        private void FinishClassSession(GameState state, ActiveClassSession session, int correct, int totalQ)
        {
            CourseProgress prog = state.GetCourseProgress(session.course.id);
            bool hasAtk = state.GetInventory(ConsumableId.AlatTulis) > 0;
            bool hasDiktat = state.GetInventory(ConsumableId.DiktatKuliah) > 0;
            int bonus = (hasAtk ? 8 : 0) + (hasDiktat ? 8 : 0);
            int score = Mathf.Min(100, Mathf.RoundToInt(52f + ((float)correct / totalQ) * 36f + bonus));

            if (prog != null)
            {
                prog.attended += 1;
                if (session.examType == "UTS")
                {
                    prog.hasUtsScore = true;
                    prog.utsScore = score;
                }
                else if (session.examType == "UAS")
                {
                    prog.hasUasScore = true;
                    prog.uasScore = score;
                }
                else
                {
                    prog.quizTotal += score;
                    prog.quizCount += 1;
                    state.MarkAttendedSlot(state.day + "-" + session.course.id);
                }
            }

            bool isExam = !string.IsNullOrEmpty(session.examType);
            state.energy = Mathf.Clamp(state.energy - (isExam ? 20f : 14f), 5f, 100f);
            state.mood = Mathf.Clamp(state.mood - 3f, 0f, 100f);
            GameSimulation.AdvanceTime(state, isExam ? 90f : 100f, false);
            _onChanged();
            Close();
            _showToast((session.examType ?? "Kelas") + " " + session.course.name + " selesai! Nilai " + score + " (IPK " + CourseCatalog.CalculateGPA(state).ToString("0.00") + ")", "success");
        }

        private void OpenLibrary()
        {
            GameState state = _getState();
            float hour = state.minuteOfDay / 60f;
            if (hour < 8f || hour >= 17f)
            {
                OpenDialog("Perpustakaan Tutup", "Perpustakaan Kampus buka pukul 08:00 - 17:00 WIB.");
                return;
            }
            _audio.PlayClick();
            PrepareModal("Perpustakaan Pusat Kampus", "Ruangan AC gratis untuk nugas & belajar.");

            bool canFreelance = state.semester >= 3 && !state.partTimeDoneToday && state.energy >= 24f;
            string flDesc = state.semester < 3
                ? "Terkunci: Terbuka mulai Semester 3 (sekarang Semester " + state.semester + ")."
                : (state.partTimeDoneToday ? "Sudah kerja shift/freelance hari ini." : "2 jam · -20 Energi · Upah Rp 40.000 langsung masuk M-Bank!");

            RectTransform flCard = UiFactory.CreateCard(_bodyContent, new Color(0.92f, 0.96f, 0.99f), 8f, 16);
            UiFactory.CreateText(flCard, "Freelance Ketik / Olah Data", 22, UiFactory.Teal, FontStyle.Bold);
            UiFactory.CreateText(flCard, flDesc, 19, UiFactory.MutedInk);
            Button flBtn = UiFactory.CreateButton(flCard, state.semester < 3 ? "Terkunci (Sem 3+)" : "Kerjakan", UiFactory.Teal, Color.white, 20, () =>
            {
                GameSimulation.AddMoney(state, 40000, PaymentMethod.Bank, TxCategory.PartTime, "Freelance Ketik Perpustakaan");
                state.energy = Mathf.Clamp(state.energy - 20f, 5f, 100f);
                state.mood = Mathf.Clamp(state.mood - 4f, 0f, 100f);
                state.partTimeDoneToday = true;
                state.partTimeCountTotal += 1;
                GameSimulation.AdvanceTime(state, 120f, false);
                _audio.PlaySuccess();
                _showToast("Freelance Ketik selesai! +Rp 40.000 masuk M-Bank.", "success");
                _onChanged();
                Close();
            }, 50f, 240f);
            flBtn.interactable = canFreelance;

            int activeCount = 0;
            for (int i = 0; i < state.assignments.Count; i++)
            {
                Assignment a = state.assignments[i];
                if (a.completed) continue;
                activeCount++;

                RectTransform aCard = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 14);
                UiFactory.CreateText(aCard, a.title, 21, UiFactory.DarkInk, FontStyle.Bold);
                UiFactory.CreateText(aCard, "Progres " + a.progress + "% · Deadline H" + a.dueDay, 18, UiFactory.MutedInk);
                Assignment captured = a;
                UiFactory.CreateButton(aCard, "Nugas di Perpus (55 mnt)", UiFactory.Terracotta, Color.white, 19, () =>
                {
                    if (state.energy < 12f) { _audio.PlayError(); _showToast("Energi terlalu rendah!", "error"); return; }
                    captured.progress = Mathf.Min(100, captured.progress + 60);
                    if (state.GetInventory(ConsumableId.DiktatKuliah) > 0) captured.qualityBonus = 12;
                    if (captured.needsPrint && !captured.printed && state.GetInventory(ConsumableId.PrintTugas) > 0)
                    {
                        state.AddInventory(ConsumableId.PrintTugas, -1);
                        captured.printed = true;
                    }
                    state.energy = Mathf.Clamp(state.energy - 10f, 0f, 100f);
                    GameSimulation.AdvanceTime(state, 55f, false);
                    if (captured.progress >= 100 && (!captured.needsPrint || captured.printed))
                    {
                        captured.completed = true;
                        CourseProgress prog = state.GetCourseProgress(captured.courseId);
                        int score = Mathf.Min(100, 82 + captured.qualityBonus);
                        if (prog != null) { prog.assignmentScoreSum += score; prog.assignmentCount += 1; }
                        _audio.PlaySuccess();
                        _showToast("Tugas \"" + captured.title + "\" selesai (Nilai " + score + ")!", "success");
                    }
                    else
                    {
                        _audio.PlayClick();
                        _showToast("Progres tugas " + captured.progress + "%" + (captured.progress >= 100 && captured.needsPrint && !captured.printed ? " (butuh Print di Mbak Yuni)" : ""), "info");
                    }
                    _onChanged();
                    OpenLibrary();
                }, 48f, 280f);
            }
            if (activeCount == 0)
            {
                RectTransform emptyBox = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 16);
                UiFactory.CreateText(emptyBox, "Semua tugas kuliah sudah selesai!", 20, UiFactory.DarkInk);
            }
        }

        private void OpenOrgModal()
        {
            GameState state = _getState();
            float hour = state.minuteOfDay / 60f;
            if (hour < 8f || hour >= 17.5f)
            {
                OpenDialog("Sekretariat Ormawa Tutup", "Sekretariat Organisasi buka pukul 08:00 - 17:30 WIB.");
                return;
            }
            _audio.PlayClick();

            if (state.joinedOrg == OrgId.None)
            {
                PrepareModal("Sekretariat Organisasi Mahasiswa", "Gabung organisasi untuk poin aktivis, uang kepanitiaan, & syarat Beasiswa Aktivis!");
                for (int i = 0; i < GameCatalog.ORG_CATALOG.Count; i++)
                {
                    OrgSpec o = GameCatalog.ORG_CATALOG[i];
                    RectTransform card = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 14);
                    UiFactory.CreateText(card, o.name, 21, UiFactory.DarkInk, FontStyle.Bold);
                    UiFactory.CreateText(card, o.desc + " · " + o.perk, 18, UiFactory.MutedInk);
                    OrgId oid = o.id;
                    UiFactory.CreateButton(card, "Gabung", UiFactory.Terracotta, Color.white, 19, () =>
                    {
                        state.joinedOrg = oid;
                        state.orgPoints += 5;
                        _audio.PlaySuccess();
                        _showToast("Resmi bergabung di Organisasi Kampus (+5 Poin Org)!", "success");
                        _onChanged();
                        OpenOrgModal();
                    }, 48f, 180f);
                }
                return;
            }

            OrgSpec org = GameCatalog.GetOrgById(state.joinedOrg);
            PrepareModal(org.name, "Total Poin Organisasi: " + state.orgPoints + " poin (Syarat Beasiswa Aktivis: >= 25)");

            RectTransform meetCard = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 14);
            UiFactory.CreateText(meetCard, "Ikut Rapat / Kegiatan Rutin", 21, UiFactory.DarkInk, FontStyle.Bold);
            UiFactory.CreateText(meetCard, "90 mnt · -14 Energi · +" + (org.id == OrgId.Bem ? 10 : 8) + " Poin Org · +" + (org.id == OrgId.UkmSeni ? 16 : 8) + " Mood", 18, UiFactory.MutedInk);
            Button meetBtn = UiFactory.CreateButton(meetCard, "Ikut Rapat", UiFactory.Teal, Color.white, 19, () =>
            {
                if (state.energy < 16f) { _audio.PlayError(); _showToast("Energi tidak cukup!", "error"); return; }
                state.orgPoints += org.id == OrgId.Bem ? 10 : 8;
                state.energy = Mathf.Clamp(state.energy - 14f, 0f, 100f);
                state.mood = Mathf.Clamp(state.mood + (org.id == OrgId.UkmSeni ? 16f : 8f), 0f, 100f);
                state.orgActivityDoneToday = true;
                GameSimulation.AdvanceTime(state, 90f, false);
                _audio.PlaySuccess();
                _showToast("Kegiatan " + org.shortName + " seru! Poin org sekarang " + state.orgPoints + ".", "success");
                _onChanged();
                Close();
            }, 48f, 200f);
            meetBtn.interactable = !state.orgActivityDoneToday;

            RectTransform evCard = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 14);
            UiFactory.CreateText(evCard, "Jadi Panitia Acara Kampus", 21, UiFactory.DarkInk, FontStyle.Bold);
            UiFactory.CreateText(evCard, "2 jam · -22 Energi · +12 Poin Org · Insentif Konsumsi/Transport Rp 50.000!", 18, UiFactory.MutedInk);
            Button evBtn = UiFactory.CreateButton(evCard, "Bantu Panitia", UiFactory.Terracotta, Color.white, 19, () =>
            {
                if (state.energy < 24f) { _audio.PlayError(); _showToast("Energi tidak cukup!", "error"); return; }
                state.orgPoints += 12;
                state.energy = Mathf.Clamp(state.energy - 22f, 0f, 100f);
                state.mood = Mathf.Clamp(state.mood + 6f, 0f, 100f);
                state.orgActivityDoneToday = true;
                GameSimulation.AddMoney(state, 50000, PaymentMethod.Cash, TxCategory.BeasiswaOrg, "Insentif Kepanitiaan " + org.shortName);
                GameSimulation.AdvanceTime(state, 120f, false);
                _audio.PlaySuccess();
                _showToast("Kepanitiaan sukses! Dapat insentif Rp 50.000 & +12 Poin Org!", "success");
                _onChanged();
                Close();
            }, 48f, 220f);
            evBtn.interactable = !state.orgActivityDoneToday;
        }

        private void OpenCampusBoard()
        {
            GameState state = _getState();
            List<CourseDef> courses = CourseCatalog.GetCourses(state.major);
            _audio.PlayClick();
            PrepareModal("Papan Pengumuman Kampus", "Jurusan " + CourseCatalog.GetMajorLabel(state.major) + " · Semester " + state.semester);

            RectTransform info = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 16);
            UiFactory.CreateText(info, "• Jadwal Ujian: UTS Hari 14-15 · UAS Hari 28-29.\n• Kerja Part-Time: Warmindo & Freelance Perpus dibuka mulai Semester 3.\n• Beasiswa: Klaim di HP -> SIAKAD bila IPK & poin organisasi memenuhi syarat!", 19, UiFactory.DarkInk);

            RectTransform sched = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 16);
            UiFactory.CreateText(sched, "Jadwal Kuliah Jurusan", 21, UiFactory.DarkInk, FontStyle.Bold);
            for (int i = 0; i < courses.Count; i++)
            {
                CourseDef c = courses[i];
                UiFactory.CreateText(sched, c.code + " · " + c.name + " — " + CourseCatalog.WEEKDAY_NAMES[c.dayOfWeek] + " " + c.startHour.ToString("00") + ":00", 19, UiFactory.MutedInk);
            }
        }

        public void OpenSemesterReportModal()
        {
            GameState state = _getState();
            float gpa = CourseCatalog.CalculateGPA(state);
            int att = CourseCatalog.CalculateAttendanceRate(state);
            KosOption kos = GameCatalog.GetKosById(state.kosId);
            _audio.PlayBell();

            PrepareModal("Rapor Akhir Bulan & Semester " + state.semester, DialogueCatalog.GetHonorificCall(state) + " · " + CourseCatalog.GetMajorLabel(state.major), false);

            RectTransform summary = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 8f, 18);
            UiFactory.CreateText(summary, "IPK Akhir Semester: " + gpa.ToString("0.00"), 24, UiFactory.Teal, FontStyle.Bold);
            UiFactory.CreateText(summary, "Presensi Kuliah: " + att + "%", 21, UiFactory.DarkInk);
            UiFactory.CreateText(summary, "Status Sewa " + kos.name + ": " + (state.rentPaidThisMonth ? "Lunas" : "Belum Dibayar!"), 21, state.rentPaidThisMonth ? UiFactory.GreenBtn : UiFactory.DangerRed, FontStyle.Bold);
            UiFactory.CreateText(summary, "Poin Organisasi: " + state.orgPoints, 21, UiFactory.DarkInk);

            if (!state.rentPaidThisMonth)
            {
                RectTransform warnBox = UiFactory.CreateCard(_bodyContent, new Color(0.99f, 0.90f, 0.90f), 8f, 16);
                UiFactory.CreateText(warnBox, "Sewa kos bulan ini belum dibayar! Bayar sekarang sebelum lanjut semester baru (atau kena denda Rp 50.000).", 19, UiFactory.DangerRed, FontStyle.Bold);
                UiFactory.CreateButton(warnBox, "Bayar Sewa (" + DialogueCatalog.FormatRp(kos.rent) + ")", UiFactory.Terracotta, Color.white, 19, () =>
                {
                    ActionResult res = GameSimulation.PayMonthlyRent(state);
                    _showToast(res.msg, res.ok ? "success" : "error");
                    _onChanged();
                    OpenSemesterReportModal();
                }, 48f, 280f);
            }

            if (state.semester == 2)
            {
                RectTransform sem3Box = UiFactory.CreateCard(_bodyContent, new Color(0.91f, 0.98f, 0.93f), 6f, 16);
                UiFactory.CreateText(sem3Box, "Hebat! Di Semester 3 nanti, kerja Part-Time Warmindo & Freelance Perpus resmi terbuka!", 20, UiFactory.GreenBtn, FontStyle.Bold);
            }

            UiFactory.CreateButton(_bodyContent, "Lanjut ke Semester " + (state.semester + 1) + " ->", UiFactory.Terracotta, Color.white, 22, () =>
            {
                GameSimulation.AdvanceToNextSemester(state);
                Close();
                _onChanged();
                if (!string.IsNullOrEmpty(state.gameOverReason))
                {
                    OpenGameOverModal();
                }
                else
                {
                    _showToast("Selamat datang di Semester " + state.semester + "! Kiriman Rp 1.800.000 masuk.", "success");
                }
            }, 58f, 340f);
        }

        public void OpenGameOverModal()
        {
            GameState state = _getState();
            _audio.PlayError();
            PrepareModal("Game Over — Kuliah & Kos Terhenti", "Perjalanan Terhenti", false);

            RectTransform box = UiFactory.CreateCard(_bodyContent, new Color(0.99f, 0.90f, 0.90f), 8f, 20);
            UiFactory.CreateText(box, string.IsNullOrEmpty(state.gameOverReason) ? "Gagal mempertahankan studi dan keuangan kos." : state.gameOverReason, 22, UiFactory.DangerRed, FontStyle.Bold);

            UiFactory.CreateButton(_bodyContent, "Mulai Merantau Lagi", UiFactory.Terracotta, Color.white, 22, () =>
            {
                GameSimulation.ClearSavedGame();
                Close();
                _onRestart();
            }, 58f, 280f);
        }
    }
}

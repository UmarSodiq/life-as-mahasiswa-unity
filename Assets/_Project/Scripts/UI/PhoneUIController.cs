using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using LifeAsMahasiswa.Core;
using LifeAsMahasiswa.Data;

namespace LifeAsMahasiswa.UI
{
    public enum PhoneTab
    {
        Ojol,
        Dompet,
        Siakad,
        Wa,
        Tas,
        Peta
    }

    public class PhoneUIController
    {
        private readonly GameObject _canvasGo;
        private readonly RectTransform _safeRoot;
        private readonly Text _headerText;
        private readonly Text _clockText;
        private readonly RectTransform _bodyContent;
        private readonly ScrollRect _scrollRect;
        private readonly GameObject _waBadgeGo;
        private readonly Text _waBadgeText;

        private readonly Func<GameState> _getState;
        private readonly ProceduralAudioManager _audio;
        private readonly Action _onChanged;
        private readonly Action<SceneId> _onTraveled;
        private readonly Action _onRestart;
        private readonly Action<string, string> _showToast;

        private PhoneTab _currentTab = PhoneTab.Ojol;
        public bool IsOpen { get; private set; }

        public PhoneUIController(
            Func<GameState> getState,
            ProceduralAudioManager audio,
            Action onChanged,
            Action<SceneId> onTraveled,
            Action onRestart,
            Action<string, string> showToast)
        {
            _getState = getState;
            _audio = audio;
            _onChanged = onChanged;
            _onTraveled = onTraveled;
            _onRestart = onRestart;
            _showToast = showToast;

            _canvasGo = UiFactory.CreateCanvas("PhoneCanvas", 30, out _safeRoot);
            RectTransform overlay = UiFactory.CreatePanel(_safeRoot, "Dim", new Color(0f, 0f, 0f, 0.55f));
            UiFactory.Stretch(overlay);

            RectTransform phoneFrame = UiFactory.CreatePanel(overlay, "PhoneFrame", new Color(0.11f, 0.13f, 0.16f, 1f), true);
            phoneFrame.anchorMin = new Vector2(0.5f, 0.5f);
            phoneFrame.anchorMax = new Vector2(0.5f, 0.5f);
            phoneFrame.sizeDelta = new Vector2(760f, 940f);

            RectTransform screen = UiFactory.CreatePanel(phoneFrame, "Screen", UiFactory.CreamBg, true);
            UiFactory.Stretch(screen, 14f);
            VerticalLayoutGroup svlg = screen.gameObject.AddComponent<VerticalLayoutGroup>();
            svlg.spacing = 0f;
            svlg.childControlWidth = true;
            svlg.childControlHeight = true;
            svlg.childForceExpandWidth = true;
            svlg.childForceExpandHeight = false;

            // Notch / Status
            RectTransform notch = UiFactory.CreatePanel(screen, "Notch", new Color(0.15f, 0.11f, 0.08f, 1f));
            notch.gameObject.AddComponent<LayoutElement>().minHeight = 40f;
            RectTransform notchRow = UiFactory.CreateRow(notch, 10f);
            UiFactory.Stretch(notchRow, 12f);
            _clockText = UiFactory.CreateText(notchRow, "4G · 06:30", 18, Color.white, FontStyle.Bold);
            _clockText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            UiFactory.CreateText(notchRow, "Life as Mahasiswa OS", 17, new Color(0.95f, 0.80f, 0.45f), FontStyle.Bold, TextAnchor.MiddleRight);

            // Header
            RectTransform header = UiFactory.CreatePanel(screen, "Header", UiFactory.Teal);
            header.gameObject.AddComponent<LayoutElement>().minHeight = 64f;
            RectTransform hdrRow = UiFactory.CreateRow(header, 10f);
            UiFactory.Stretch(hdrRow, 14f);
            _headerText = UiFactory.CreateText(hdrRow, "JogjaRide", 25, Color.white, FontStyle.Bold);
            _headerText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            UiFactory.CreateButton(hdrRow, "X", UiFactory.DangerRed, Color.white, 22, () =>
            {
                _audio.PlayClick();
                Close();
            }, 44f, 56f);

            // Body Scroll
            _bodyContent = UiFactory.CreateScrollView(screen, out _scrollRect, 12f, 14);

            // Bottom Nav Tabs
            RectTransform nav = UiFactory.CreatePanel(screen, "Nav", new Color(0.93f, 0.89f, 0.82f, 1f));
            nav.gameObject.AddComponent<LayoutElement>().minHeight = 76f;
            RectTransform navRow = UiFactory.CreateRow(nav, 6f);
            UiFactory.Stretch(navRow, 6f);

            AddTabButton(navRow, "Ojol", PhoneTab.Ojol);
            AddTabButton(navRow, "Dompet", PhoneTab.Dompet);
            AddTabButton(navRow, "SIAKAD", PhoneTab.Siakad);
            Button waBtn = AddTabButton(navRow, "WA", PhoneTab.Wa);
            _waBadgeGo = UiFactory.CreatePanel(waBtn.transform, "WaBadge", UiFactory.DangerRed).gameObject;
            RectTransform wbrt = _waBadgeGo.GetComponent<RectTransform>();
            wbrt.anchorMin = new Vector2(1f, 1f);
            wbrt.anchorMax = new Vector2(1f, 1f);
            wbrt.pivot = new Vector2(1f, 1f);
            wbrt.sizeDelta = new Vector2(26f, 26f);
            _waBadgeText = UiFactory.CreateText(_waBadgeGo.transform, "0", 14, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);
            UiFactory.Stretch(_waBadgeText.rectTransform);
            AddTabButton(navRow, "Kos", PhoneTab.Tas);
            AddTabButton(navRow, "Peta", PhoneTab.Peta);

            _canvasGo.SetActive(false);
        }

        private Button AddTabButton(Transform parent, string label, PhoneTab tab)
        {
            Button btn = UiFactory.CreateButton(parent, label, UiFactory.Terracotta, Color.white, 19, () =>
            {
                _audio.PlayClick();
                _currentTab = tab;
                GameState st = _getState();
                if (tab == PhoneTab.Wa && st != null)
                {
                    for (int i = 0; i < st.messages.Count; i++) st.messages[i].read = true;
                    _onChanged();
                }
                Render();
            }, 60f);
            btn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            return btn;
        }

        public void Open(PhoneTab? tab = null)
        {
            if (tab.HasValue) _currentTab = tab.Value;
            IsOpen = true;
            _canvasGo.SetActive(true);
            _audio.PlayClick();
            Render();
        }

        public void Close()
        {
            IsOpen = false;
            _canvasGo.SetActive(false);
        }

        public void Toggle()
        {
            if (IsOpen) Close();
            else Open();
        }

        public void Render()
        {
            if (!IsOpen) return;
            GameState state = _getState();
            if (state == null) return;

            _clockText.text = "4G · " + DialogueCatalog.FormatTime(state.minuteOfDay);

            int unread = 0;
            for (int i = 0; i < state.messages.Count; i++)
            {
                if (!state.messages[i].read) unread++;
            }
            _waBadgeGo.SetActive(unread > 0);
            _waBadgeText.text = unread.ToString();

            UiFactory.ClearChildren(_bodyContent);

            switch (_currentTab)
            {
                case PhoneTab.Ojol:
                    _headerText.text = "JogjaRide (Ojol)";
                    RenderOjol(state);
                    break;
                case PhoneTab.Dompet:
                    _headerText.text = "DompetKu";
                    RenderDompet(state);
                    break;
                case PhoneTab.Siakad:
                    _headerText.text = "SIAKAD Kampus";
                    RenderSiakad(state);
                    break;
                case PhoneTab.Wa:
                    _headerText.text = "Chat WA";
                    RenderWa(state);
                    break;
                case PhoneTab.Tas:
                    _headerText.text = "Tas & Barang Kos";
                    RenderTas(state);
                    break;
                case PhoneTab.Peta:
                    _headerText.text = "Peta & Pengaturan";
                    RenderPeta(state);
                    break;
            }

            if (_scrollRect != null) _scrollRect.verticalNormalizedPosition = 1f;
        }

        private void RenderOjol(GameState state)
        {
            KosOption kos = GameCatalog.GetKosById(state.kosId);
            SceneId target = state.scene == SceneId.Neighborhood ? SceneId.Campus : SceneId.Neighborhood;
            string destLabel = target == SceneId.Campus ? "Kampus UNJ Yogyakarta" : (kos.name + " (" + kos.area + ")");

            RectTransform intro = UiFactory.CreateCard(_bodyContent, new Color(0.91f, 0.98f, 0.93f), 6f, 16);
            UiFactory.CreateText(intro, "JogjaRide — Ojek Online Anak Kos", 23, UiFactory.GreenBtn, FontStyle.Bold);
            UiFactory.CreateText(intro, "Malas jalan kaki, telat kuliah, atau Jogja lagi hujan? Pesan Ojol langsung dari HP!", 19, UiFactory.MutedInk);

            RectTransform info = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 8f, 16);
            AddLedgerRow(info, "Lokasi Sekarang", state.scene == SceneId.Neighborhood ? "Area Kos" : "Kampus UNJ");
            AddLedgerRow(info, "Tujuan", destLabel);
            AddLedgerRow(info, "Jarak dari " + kos.name, kos.distanceKm.ToString("0.##") + " km");
            AddLedgerRow(info, "Tarif JogjaRide", DialogueCatalog.FormatRp(kos.ojolFare));
            AddLedgerRow(info, "Estimasi Tiba", "~" + Mathf.Max(4, kos.motorMinutes + 2) + " menit game");

            UiFactory.CreateButton(info, "Pesan JogjaRide (" + DialogueCatalog.FormatRp(kos.ojolFare) + ")", UiFactory.GreenBtn, Color.white, 21, () =>
            {
                ActionResult res = GameSimulation.TravelBetweenScenes(state, target, TravelMode.Ojol);
                if (!res.ok)
                {
                    _audio.PlayError();
                    _showToast(res.msg, "error");
                    return;
                }
                _audio.PlayMotor();
                _showToast(res.msg, "success");
                Close();
                _onTraveled(target);
            }, 58f);

            RectTransform tips = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 16);
            UiFactory.CreateText(tips, "Perbandingan Transportasi", 21, UiFactory.DarkInk, FontStyle.Bold);
            UiFactory.CreateText(tips, "• Jalan Kaki: Gratis, butuh " + kos.walkMinutes + " mnt & -" + kos.walkEnergyCost + " Energi.\n• Motor Sendiri: Beli Rp 650.000 di DompetKu, hanya -" + kos.motorFuelCost + "% bensin!", 18, UiFactory.MutedInk);
        }

        private void RenderDompet(GameState state)
        {
            KosOption kos = GameCatalog.GetKosById(state.kosId);
            int rentDue = kos.rent + (state.lateFineAppliedThisMonth ? GameCatalog.LATE_RENT_FINE : 0);

            RectTransform balCard = UiFactory.CreateCard(_bodyContent, new Color(1.0f, 0.98f, 0.94f), 8f, 16);
            AddLedgerRow(balCard, "Uang Tunai", DialogueCatalog.FormatRp(state.cash), UiFactory.GreenBtn);
            AddLedgerRow(balCard, "Saldo M-Banking", DialogueCatalog.FormatRp(state.bank), UiFactory.GreenBtn);
            AddLedgerRow(balCard, "Total Harta", DialogueCatalog.FormatRp(GameSimulation.TotalMoney(state)), UiFactory.DarkInk);

            RectTransform atmRow = UiFactory.CreateRow(balCard, 10f);
            Button tarik = UiFactory.CreateButton(atmRow, "Tarik 100rb", UiFactory.SlateBtn, Color.white, 19, () =>
            {
                if (GameSimulation.TransferCashBank(state, true, 100000)) { _audio.PlayCoin(); _onChanged(); Render(); }
                else { _audio.PlayError(); _showToast("Saldo M-Bank kurang dari Rp 100.000.", "error"); }
            }, 48f);
            tarik.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Button setor = UiFactory.CreateButton(atmRow, "Setor 100rb", UiFactory.SlateBtn, Color.white, 19, () =>
            {
                if (GameSimulation.TransferCashBank(state, false, 100000)) { _audio.PlayCoin(); _onChanged(); Render(); }
                else { _audio.PlayError(); _showToast("Uang tunai kurang dari Rp 100.000.", "error"); }
            }, 48f);
            setor.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            RectTransform billCard = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 8f, 16);
            UiFactory.CreateText(billCard, "Tagihan & Utilitas Kos", 22, UiFactory.DarkInk, FontStyle.Bold);
            bool rentClear = state.rentPaidThisMonth && state.unpaidMonths == 0;
            AddLedgerRow(billCard, "Sewa " + kos.name + " (tgl 30)", rentClear ? "LUNAS" : DialogueCatalog.FormatRp(rentDue), rentClear ? UiFactory.GreenBtn : UiFactory.DangerRed);

            if (!rentClear)
            {
                UiFactory.CreateButton(billCard, "Bayar Sewa Kos (" + DialogueCatalog.FormatRp(rentDue) + ")", UiFactory.Terracotta, Color.white, 20, () =>
                {
                    ActionResult res = GameSimulation.PayMonthlyRent(state);
                    if (res.ok) _audio.PlaySuccess(); else _audio.PlayError();
                    _showToast(res.msg, res.ok ? "success" : "error");
                    _onChanged();
                    Render();
                }, 52f);
            }

            UiFactory.CreateButton(billCard, "Beli Token Listrik 20rb (+50%)", UiFactory.Teal, Color.white, 20, () =>
            {
                if (!GameSimulation.SpendMoney(state, 20000, TxCategory.ListrikKebutuhan, "Beli Token Listrik 20rb", PaymentMethod.Bank))
                {
                    _audio.PlayError();
                    _showToast("Saldo tidak cukup!", "error");
                    return;
                }
                state.electricity = Mathf.Min(100f, state.electricity + 50f);
                _audio.PlayCoin();
                _showToast("Token listrik masuk! Daya +50%.", "success");
                _onChanged();
                Render();
            }, 52f);

            if (!state.ownsMotor)
            {
                UiFactory.CreateButton(billCard, "Beli Motor Bekas (" + DialogueCatalog.FormatRp(GameCatalog.MOTOR_PRICE) + ")", UiFactory.SlateBtn, Color.white, 20, () =>
                {
                    ActionResult res = GameSimulation.BuyMotor(state);
                    if (res.ok) _audio.PlaySuccess(); else _audio.PlayError();
                    _showToast(res.msg, res.ok ? "success" : "error");
                    _onChanged();
                    Render();
                }, 52f);
            }
            else
            {
                UiFactory.CreateText(billCard, "Motor aktif · Bensin tersisa: " + Mathf.RoundToInt(state.motorFuel) + "%", 19, UiFactory.MutedInk);
            }

            if (state.semester < 3 && GameSimulation.TotalMoney(state) < 100000 && !state.emergencyParentUsedThisSem)
            {
                UiFactory.CreateButton(billCard, "Minta Bantuan Darurat Ortu (+Rp 200.000)", UiFactory.GreenBtn, Color.white, 20, () =>
                {
                    ActionResult res = GameSimulation.RequestEmergencyParentHelp(state);
                    if (res.ok) _audio.PlayBell(); else _audio.PlayError();
                    _showToast(res.msg, res.ok ? "success" : "error");
                    _onChanged();
                    Render();
                }, 52f);
            }

            // Summary & Latest Transactions
            RectTransform txCard = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 16);
            UiFactory.CreateText(txCard, "Catatan Transaksi Terbaru", 22, UiFactory.DarkInk, FontStyle.Bold);
            int limit = Mathf.Min(15, state.transactions.Count);
            for (int i = 0; i < limit; i++)
            {
                Transaction tx = state.transactions[i];
                string amtStr = (tx.amount >= 0 ? "+" : "") + DialogueCatalog.FormatRp(tx.amount);
                AddLedgerRow(txCard, tx.label + " (H" + tx.day + " " + tx.time + ")", amtStr, tx.amount >= 0 ? UiFactory.GreenBtn : UiFactory.DangerRed);
            }
        }

        private void RenderSiakad(GameState state)
        {
            float gpa = CourseCatalog.CalculateGPA(state);
            int att = CourseCatalog.CalculateAttendanceRate(state);
            List<CourseDef> courses = CourseCatalog.GetCourses(state.major);
            OrgSpec orgInfo = state.joinedOrg == OrgId.None ? null : GameCatalog.GetOrgById(state.joinedOrg);

            RectTransform headCard = UiFactory.CreateCard(_bodyContent, UiFactory.SoftCardBg, 6f, 16);
            UiFactory.CreateText(headCard, DialogueCatalog.GetHonorificCall(state) + " · " + CourseCatalog.GetMajorLabel(state.major), 23, UiFactory.DarkInk, FontStyle.Bold);
            UiFactory.CreateText(headCard, "Semester " + state.semester + " | IPK: " + gpa.ToString("0.00") + " | Presensi: " + att + "%", 22, UiFactory.Teal, FontStyle.Bold);
            UiFactory.CreateText(headCard, state.semester >= 3 ? "Part-Time: TERBUKA (Warmindo & Perpus)" : "Part-Time: Terkunci hingga Semester 3", 19, UiFactory.MutedInk);

            RectTransform schCard = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 8f, 16);
            UiFactory.CreateText(schCard, "Organisasi & Tawaran Beasiswa", 22, UiFactory.DarkInk, FontStyle.Bold);
            UiFactory.CreateText(schCard, "Organisasi: " + (orgInfo != null ? orgInfo.name : "Belum gabung") + " · Poin Org: " + state.orgPoints, 19, UiFactory.MutedInk);

            for (int i = 0; i < GameCatalog.SCHOLARSHIP_CATALOG.Count; i++)
            {
                ScholarshipSpec sch = GameCatalog.SCHOLARSHIP_CATALOG[i];
                bool claimed = state.HasClaimedScholarship(sch.id);
                bool eligible = gpa >= sch.minGpa && state.orgPoints >= sch.minOrgPoints;

                RectTransform box = UiFactory.CreateCard(schCard, new Color(1.0f, 0.98f, 0.94f), 4f, 12);
                AddLedgerRow(box, sch.name, "+" + DialogueCatalog.FormatRp(sch.amount), UiFactory.GreenBtn);
                UiFactory.CreateText(box, sch.desc, 17, UiFactory.MutedInk);

                if (claimed)
                {
                    UiFactory.CreateText(box, "Sudah Diklaim Semester Ini", 18, UiFactory.GreenBtn, FontStyle.Bold);
                }
                else if (eligible)
                {
                    ScholarshipSpec captured = sch;
                    UiFactory.CreateButton(box, "Klaim Beasiswa", UiFactory.GreenBtn, Color.white, 19, () =>
                    {
                        if (state.HasClaimedScholarship(captured.id)) return;
                        state.claimedScholarships.Add(captured.id);
                        GameSimulation.AddMoney(state, captured.amount, PaymentMethod.Bank, TxCategory.BeasiswaOrg, "Klaim " + captured.name);
                        _audio.PlaySuccess();
                        _showToast("Selamat! " + captured.name + " cair ke M-Bank!", "success");
                        _onChanged();
                        Render();
                    }, 46f);
                }
                else
                {
                    UiFactory.CreateText(box, "Syarat: IPK >= " + sch.minGpa.ToString("0.00") + (sch.minOrgPoints > 0 ? " & Org >= " + sch.minOrgPoints : ""), 18, UiFactory.Terracotta, FontStyle.Bold);
                }
            }

            RectTransform assignCard = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 16);
            UiFactory.CreateText(assignCard, "Tugas Kuliah Aktif", 22, UiFactory.DarkInk, FontStyle.Bold);
            int activeCount = 0;
            for (int i = 0; i < state.assignments.Count; i++)
            {
                Assignment a = state.assignments[i];
                if (a.completed) continue;
                activeCount++;
                string printTxt = a.needsPrint ? (a.printed ? " · Sudah Print" : " · Perlu Print") : "";
                UiFactory.CreateText(assignCard, "• " + a.title + " (" + a.progress + "%, H" + a.dueDay + printTxt + ")", 18, UiFactory.DarkInk);
            }
            if (activeCount == 0) UiFactory.CreateText(assignCard, "Semua tugas beres!", 18, UiFactory.MutedInk);

            RectTransform courseCard = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 16);
            UiFactory.CreateText(courseCard, "Jadwal & Nilai Mata Kuliah", 22, UiFactory.DarkInk, FontStyle.Bold);
            for (int i = 0; i < courses.Count; i++)
            {
                CourseDef c = courses[i];
                CourseProgress p = state.GetCourseProgress(c.id);
                int score = p != null ? CourseCatalog.ComputeCourseNumericScore(p) : 0;
                CourseCatalog.ScoreToGradePoint(score, out string letter, out _);
                string left = c.code + " · " + c.name + " (" + CourseCatalog.WEEKDAY_NAMES[c.dayOfWeek] + " " + c.startHour.ToString("00") + ":00)";
                AddLedgerRow(courseCard, left, letter + " (" + score + ")", UiFactory.Teal);
            }
        }

        private void RenderWa(GameState state)
        {
            for (int i = 0; i < state.messages.Count; i++) state.messages[i].read = true;
            int limit = Mathf.Min(20, state.messages.Count);
            for (int i = 0; i < limit; i++)
            {
                ChatMessage m = state.messages[i];
                RectTransform bubble = UiFactory.CreateCard(_bodyContent, new Color(0.90f, 0.98f, 0.90f), 4f, 14);
                UiFactory.CreateText(bubble, m.sender + " (" + m.role + ")", 20, UiFactory.GreenBtn, FontStyle.Bold);
                UiFactory.CreateText(bubble, m.text, 19, UiFactory.DarkInk);
                UiFactory.CreateText(bubble, "Sem " + m.semester + " · H" + m.day + " · " + m.time, 16, UiFactory.MutedInk, FontStyle.Normal, TextAnchor.MiddleRight);
            }
        }

        private void RenderTas(GameState state)
        {
            KosOption kos = GameCatalog.GetKosById(state.kosId);
            RectTransform useCard = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 8f, 16);
            UiFactory.CreateText(useCard, "Barang Langsung Pakai", 22, UiFactory.DarkInk, FontStyle.Bold);

            AddUseItemRow(useCard, state, ConsumableId.AirBotol, "Air Mineral 1,5L", "Minum (+8E +5M)", 8f, 5f);
            AddUseItemRow(useCard, state, ConsumableId.KopiSachet, "Kopi Sachet", "Seduh (+18E +5M)", 18f, 5f);
            AddUseItemRow(useCard, state, ConsumableId.Vitamin, "Vitamin Mahasiswa", "Minum (+28E +12M)", 28f, 12f);

            RectTransform stockCard = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 16);
            UiFactory.CreateText(stockCard, "Kebutuhan Kuliah & Bahan Masak", 22, UiFactory.DarkInk, FontStyle.Bold);
            AddLedgerRow(stockCard, "Mi Instan (Masak di Rice Cooker)", state.GetInventory(ConsumableId.MiInstan) + "x");
            AddLedgerRow(stockCard, "Telur Ayam", state.GetInventory(ConsumableId.Telur) + "x");
            AddLedgerRow(stockCard, "Beras (Porsi Masak)", state.GetInventory(ConsumableId.Beras) + "x");
            AddLedgerRow(stockCard, "Diktat Kuliah (+12 poin tugas/ujian)", state.GetInventory(ConsumableId.DiktatKuliah) + "x");
            AddLedgerRow(stockCard, "Alat Tulis (+8% kelas)", state.GetInventory(ConsumableId.AlatTulis) + "x");
            AddLedgerRow(stockCard, "Kupon Print & Jilid Tugas", state.GetInventory(ConsumableId.PrintTugas) + "x");

            RectTransform kosCard = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 16);
            UiFactory.CreateText(kosCard, "Kelengkapan " + kos.name + " (" + kos.tierLabel + ")", 22, UiFactory.DarkInk, FontStyle.Bold);
            for (int i = 0; i < GameCatalog.FURNITURE_LIST.Count; i++)
            {
                FurnitureSpec f = GameCatalog.FURNITURE_LIST[i];
                bool placed = GameSimulation.HasFurniture(state, f.id);
                bool inBox = false;
                for (int b = 0; b < state.deliveryBoxes.Count; b++)
                {
                    if (state.deliveryBoxes[b].itemId == f.id) { inBox = true; break; }
                }
                string status = placed ? "Terpasang" : (inBox ? "Di Teras (Angkat)" : "Belum Punya");
                AddLedgerRow(kosCard, f.name, status, placed ? UiFactory.GreenBtn : UiFactory.MutedInk);
            }
            if (GameSimulation.HasFurniture(state, FurnitureId.Galon))
            {
                UiFactory.CreateText(kosCard, "Sisa air galon kamar: " + state.galonServings + "/10", 18, UiFactory.Teal, FontStyle.Bold);
            }
        }

        private void AddUseItemRow(Transform parent, GameState state, ConsumableId id, string label, string btnLabel, float eGain, float mGain)
        {
            int qty = state.GetInventory(id);
            RectTransform row = UiFactory.CreateRow(parent, 10f);
            Text txt = UiFactory.CreateText(row, label + " (" + qty + "x)", 19, UiFactory.DarkInk);
            txt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            Button btn = UiFactory.CreateButton(row, btnLabel, UiFactory.Teal, Color.white, 17, () =>
            {
                if (state.GetInventory(id) <= 0) return;
                state.AddInventory(id, -1);
                state.energy = Mathf.Clamp(state.energy + eGain, 0f, 100f);
                state.mood = Mathf.Clamp(state.mood + mGain, 0f, 100f);
                _audio.PlaySuccess();
                _showToast("Item dikonsumsi!", "success");
                _onChanged();
                Render();
            }, 44f, 220f);
            btn.interactable = qty > 0;
        }

        private void RenderPeta(GameState state)
        {
            RectTransform mapCard = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 6f, 16);
            UiFactory.CreateText(mapCard, "Direktori Lokasi Jogja", 22, UiFactory.DarkInk, FontStyle.Bold);
            AddLedgerRow(mapCard, "Kamar Kos & Teras", "24 Jam");
            AddLedgerRow(mapCard, "Toko Mebel Barokah", "08:00 - 20:00");
            AddLedgerRow(mapCard, "Warmindo Mas Agung", "07:00 - 22:00 (Part-Time Sem 3+)");
            AddLedgerRow(mapCard, "Angkringan Lik Karto", "17:00 - 23:30");
            AddLedgerRow(mapCard, "Warung, Listrik & Print Yuni", "07:00 - 21:30");
            AddLedgerRow(mapCard, "Pom Mini Pertamini", "24 Jam");
            AddLedgerRow(mapCard, "Kampus UNJ", "07:00 - 17:30");

            RectTransform sysCard = UiFactory.CreateCard(_bodyContent, UiFactory.CardBg, 10f, 16);
            UiFactory.CreateText(sysCard, "Pengaturan & Simpanan", 22, UiFactory.DarkInk, FontStyle.Bold);
            UiFactory.CreateButton(sysCard, "Simpan Progres Sekarang", UiFactory.Teal, Color.white, 20, () =>
            {
                GameSimulation.SaveGameState(state);
                _audio.PlaySuccess();
                _showToast("Game berhasil disimpan!", "success");
            }, 52f);

            UiFactory.CreateButton(sysCard, "Efek Suara: " + (state.sfxEnabled ? "NYALA" : "MATI"), UiFactory.SlateBtn, Color.white, 20, () =>
            {
                state.sfxEnabled = !state.sfxEnabled;
                _audio.SfxEnabled = state.sfxEnabled;
                GameSimulation.SaveGameState(state);
                Render();
            }, 52f);

            UiFactory.CreateButton(sysCard, "Hapus Simpanan & Mulai Baru", UiFactory.DangerRed, Color.white, 20, () =>
            {
                GameSimulation.ClearSavedGame();
                Close();
                _onRestart();
            }, 52f);
        }

        private void AddLedgerRow(Transform parent, string left, string right, Color? rightColor = null)
        {
            RectTransform row = UiFactory.CreateRow(parent, 8f);
            Text lt = UiFactory.CreateText(row, left, 18, UiFactory.DarkInk);
            lt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            UiFactory.CreateText(row, right, 18, rightColor ?? UiFactory.MutedInk, FontStyle.Bold, TextAnchor.MiddleRight);
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.UI;
using LifeAsMahasiswa.Core;
using LifeAsMahasiswa.Data;

namespace LifeAsMahasiswa.UI
{
    public class OnboardingUIController
    {
        private readonly GameObject _canvasGo;
        private readonly RectTransform _safeRoot;
        private readonly ProceduralAudioManager _audio;
        private readonly Action<GameState> _onStartGame;

        private string _playerName = "Bima";
        private Honorific _honorific = Honorific.Mas;
        private MajorId _major = MajorId.Informatika;
        private KosId _kosId = KosId.KosPogung;

        public OnboardingUIController(ProceduralAudioManager audio, Action<GameState> onStartGame)
        {
            _audio = audio;
            _onStartGame = onStartGame;

            _canvasGo = UiFactory.CreateCanvas("OnboardingCanvas", 50, out _safeRoot);
            RectTransform backdrop = UiFactory.CreatePanel(_safeRoot, "Backdrop", new Color(0.11f, 0.08f, 0.06f, 0.90f));
            UiFactory.Stretch(backdrop);
        }

        public void SetVisible(bool visible)
        {
            _canvasGo.SetActive(visible);
        }

        public void ShowTitle()
        {
            SetVisible(true);
            UiFactory.ClearChildren(_safeRoot);
            RectTransform backdrop = UiFactory.CreatePanel(_safeRoot, "Backdrop", new Color(0.11f, 0.08f, 0.06f, 0.92f));
            UiFactory.Stretch(backdrop);

            RectTransform card = UiFactory.CreateCard(backdrop, UiFactory.CreamBg, 18f, 34);
            card.anchorMin = new Vector2(0.5f, 0.5f);
            card.anchorMax = new Vector2(0.5f, 0.5f);
            card.sizeDelta = new Vector2(960f, 0f);

            UiFactory.CreateText(card, "SIMULASI KEHIDUPAN ANAK KOS YOGYAKARTA", 20, UiFactory.Terracotta, FontStyle.Bold, TextAnchor.MiddleCenter);
            UiFactory.CreateText(card, "Life as Mahasiswa", 54, UiFactory.DarkInk, FontStyle.Bold, TextAnchor.MiddleCenter);
            UiFactory.CreateText(
                card,
                "Merantau kuliah di Jogja dengan modal awal Rp 3.000.000. Pilih kos sendiri, angkat kardus & pasang perabotan 3D, hadiri kuliah, ikuti organisasi, raih beasiswa, dan rintis part-time mulai Semester 3!",
                24, UiFactory.MutedInk, FontStyle.Normal, TextAnchor.MiddleCenter);

            RectTransform btnRow = UiFactory.CreateRow(card, 16f);
            if (GameSimulation.HasSavedGame())
            {
                Button contBtn = UiFactory.CreateButton(btnRow, "Lanjutkan Kuliah (Save Ada)", UiFactory.GreenBtn, Color.white, 24, () =>
                {
                    _audio.PlayClick();
                    GameState saved = GameSimulation.LoadGameState();
                    if (saved != null) _onStartGame(saved);
                }, 68f);
                contBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            }

            Button newBtn = UiFactory.CreateButton(btnRow, "Mulai Merantau Baru", UiFactory.Terracotta, Color.white, 24, () =>
            {
                _audio.PlayClick();
                ShowPrologue(0);
            }, 68f);
            newBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        }

        private void ShowPrologue(int slide)
        {
            UiFactory.ClearChildren(_safeRoot);
            RectTransform backdrop = UiFactory.CreatePanel(_safeRoot, "Backdrop", new Color(0.11f, 0.08f, 0.06f, 0.92f));
            UiFactory.Stretch(backdrop);

            string[] titles =
            {
                "Prolog 1/3 — Tiba di Stasiun Tugu Yogyakarta",
                "Prolog 2/3 — Bebas Pilih Kos & Tata Kamar Sendiri",
                "Prolog 3/3 — Kuliah, Organisasi & Part-Time Semester 3"
            };
            string[] bodies =
            {
                "Selamat! Kamu resmi diterima kuliah di Yogyakarta. Orang tuamu membekali modal awal Rp 3.000.000 serta kiriman bulanan Rp 1.800.000 setiap tanggal 1.",
                "Kamu bisa memilih 1 dari 6 kos di Jogja (mulai Kos Kosong Rp 400rb hingga Kos Eksklusif Rp 1,3jt). Di Kos Kosong, perabotan dibeli di Mebel Barokah lalu diangkat & ditata langsung ke kamar!",
                "Atur jadwal kuliah Senin-Jumat, kuis, UTS/UAS, ikut HMJ/BEM/UKM, dan klaim beasiswa di SIAKAD. Kerja Part-Time Warmindo & Freelance baru terbuka mulai Semester 3!"
            };

            RectTransform card = UiFactory.CreateCard(backdrop, UiFactory.CreamBg, 18f, 34);
            card.anchorMin = new Vector2(0.5f, 0.5f);
            card.anchorMax = new Vector2(0.5f, 0.5f);
            card.sizeDelta = new Vector2(940f, 0f);

            UiFactory.CreateText(card, titles[slide], 32, UiFactory.Terracotta, FontStyle.Bold);
            RectTransform storyBox = UiFactory.CreateCard(card, UiFactory.CardBg, 8f, 22);
            UiFactory.CreateText(storyBox, bodies[slide], 24, UiFactory.DarkInk);

            RectTransform row = UiFactory.CreateRow(card, 14f);
            Button backBtn = UiFactory.CreateButton(row, slide == 0 ? "Kembali" : "Sebelumnya", UiFactory.SlateBtn, Color.white, 22, () =>
            {
                _audio.PlayClick();
                if (slide == 0) ShowTitle();
                else ShowPrologue(slide - 1);
            }, 62f, 220f);

            GameObject spacer = new GameObject("Spacer");
            spacer.transform.SetParent(row, false);
            spacer.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Button nextBtn = UiFactory.CreateButton(row, slide < 2 ? "Lanjut" : "Buat Karakter", UiFactory.Terracotta, Color.white, 22, () =>
            {
                _audio.PlayClick();
                if (slide < 2) ShowPrologue(slide + 1);
                else ShowCharacterSetup();
            }, 62f, 260f);
        }

        private void ShowCharacterSetup()
        {
            UiFactory.ClearChildren(_safeRoot);
            RectTransform backdrop = UiFactory.CreatePanel(_safeRoot, "Backdrop", new Color(0.11f, 0.08f, 0.06f, 0.92f));
            UiFactory.Stretch(backdrop);

            RectTransform card = UiFactory.CreateCard(backdrop, UiFactory.CreamBg, 16f, 30);
            card.anchorMin = new Vector2(0.5f, 0.5f);
            card.anchorMax = new Vector2(0.5f, 0.5f);
            card.sizeDelta = new Vector2(960f, 0f);

            UiFactory.CreateText(card, "Buat Profil Mahasiswa", 34, UiFactory.DarkInk, FontStyle.Bold);

            UiFactory.CreateText(card, "Nama Panggilan Kamu:", 22, UiFactory.MutedInk, FontStyle.Bold);
            InputField nameField = UiFactory.CreateInputField(card, "Masukkan nama...", _playerName);
            nameField.onValueChanged.AddListener((v) => _playerName = v);

            UiFactory.CreateText(card, "Panggilan di Jogja:", 22, UiFactory.MutedInk, FontStyle.Bold);
            RectTransform honRow = UiFactory.CreateRow(card, 12f);
            Button masBtn = UiFactory.CreateButton(honRow, "Mas (Laki-laki)", _honorific == Honorific.Mas ? UiFactory.Teal : UiFactory.SlateBtn, Color.white, 22, () =>
            {
                _audio.PlayClick();
                _honorific = Honorific.Mas;
                ShowCharacterSetup();
            }, 58f);
            masBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Button mbakBtn = UiFactory.CreateButton(honRow, "Mbak (Perempuan)", _honorific == Honorific.Mbak ? UiFactory.Teal : UiFactory.SlateBtn, Color.white, 22, () =>
            {
                _audio.PlayClick();
                _honorific = Honorific.Mbak;
                ShowCharacterSetup();
            }, 58f);
            mbakBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            UiFactory.CreateText(card, "Pilih Jurusan Kuliah:", 22, UiFactory.MutedInk, FontStyle.Bold);
            RectTransform majRow = UiFactory.CreateRow(card, 10f);
            MajorId[] majors = { MajorId.Informatika, MajorId.Manajemen, MajorId.Komunikasi };
            for (int i = 0; i < majors.Length; i++)
            {
                MajorId m = majors[i];
                Button mb = UiFactory.CreateButton(majRow, CourseCatalog.GetMajorLabel(m), _major == m ? UiFactory.Terracotta : UiFactory.SlateBtn, Color.white, 20, () =>
                {
                    _audio.PlayClick();
                    _major = m;
                    ShowCharacterSetup();
                }, 60f);
                mb.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            }

            RectTransform foot = UiFactory.CreateRow(card, 14f);
            UiFactory.CreateButton(foot, "Kembali", UiFactory.SlateBtn, Color.white, 22, () =>
            {
                _audio.PlayClick();
                ShowPrologue(2);
            }, 60f, 200f);

            GameObject sp = new GameObject("Sp");
            sp.transform.SetParent(foot, false);
            sp.AddComponent<LayoutElement>().flexibleWidth = 1f;

            UiFactory.CreateButton(foot, "Pilih Kos Jogja ->", UiFactory.GreenBtn, Color.white, 22, () =>
            {
                _audio.PlayClick();
                ShowKosSelection();
            }, 60f, 280f);
        }

        private void ShowKosSelection()
        {
            UiFactory.ClearChildren(_safeRoot);
            RectTransform backdrop = UiFactory.CreatePanel(_safeRoot, "Backdrop", new Color(0.11f, 0.08f, 0.06f, 0.92f));
            UiFactory.Stretch(backdrop);

            RectTransform window = UiFactory.CreatePanel(backdrop, "KosWindow", UiFactory.CreamBg, true);
            window.anchorMin = new Vector2(0.06f, 0.06f);
            window.anchorMax = new Vector2(0.94f, 0.94f);
            window.offsetMin = Vector2.zero;
            window.offsetMax = Vector2.zero;

            VerticalLayoutGroup vlg = window.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(24, 24, 20, 20);
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            UiFactory.CreateText(window, "Pilih 1 dari 6 Kos di Yogyakarta", 32, UiFactory.DarkInk, FontStyle.Bold);
            UiFactory.CreateText(window, "Modal awal Rp 3.000.000 akan dipotong sewa bulan 1 saat masuk kos. Kos murah butuh biaya transport & beli perabot sendiri!", 20, UiFactory.MutedInk);

            RectTransform content = UiFactory.CreateScrollView(window, out _, 10f, 6);

            for (int i = 0; i < GameCatalog.KOS_OPTIONS.Count; i++)
            {
                KosOption k = GameCatalog.KOS_OPTIONS[i];
                bool selected = _kosId == k.id;
                RectTransform itemCard = UiFactory.CreateCard(content, selected ? new Color(0.99f, 0.94f, 0.82f) : UiFactory.CardBg, 6f, 14);

                RectTransform topRow = UiFactory.CreateRow(itemCard, 10f);
                Text titleTxt = UiFactory.CreateText(topRow, k.name + " (" + k.tierLabel + ") — " + k.area, 23, UiFactory.DarkInk, FontStyle.Bold);
                titleTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
                UiFactory.CreateText(topRow, DialogueCatalog.FormatRp(k.rent) + " / bln", 23, UiFactory.Terracotta, FontStyle.Bold, TextAnchor.MiddleRight);

                string furnText = k.includedFurniture.Length == 0 ? "Kosong Total (Lantai & Koper)" : string.Join(", ", k.includedFurniture);
                UiFactory.CreateText(itemCard, "Isi Kamar: " + furnText + " | Jarak: " + k.distanceKm.ToString("0.##") + " km (Jalan -" + k.walkEnergyCost + "E, Ojol " + DialogueCatalog.FormatRp(k.ojolFare) + ")", 19, UiFactory.MutedInk);
                UiFactory.CreateText(itemCard, k.description, 18, UiFactory.DarkInk);

                KosId captured = k.id;
                UiFactory.CreateButton(itemCard, selected ? "DIPILIH" : "Pilih Kos Ini", selected ? UiFactory.GreenBtn : UiFactory.Teal, Color.white, 20, () =>
                {
                    _audio.PlayClick();
                    _kosId = captured;
                    ShowKosSelection();
                }, 48f, 240f);
            }

            RectTransform foot = UiFactory.CreateRow(window, 14f);
            UiFactory.CreateButton(foot, "Kembali", UiFactory.SlateBtn, Color.white, 22, () =>
            {
                _audio.PlayClick();
                ShowCharacterSetup();
            }, 58f, 200f);

            GameObject sp = new GameObject("Sp");
            sp.transform.SetParent(foot, false);
            sp.AddComponent<LayoutElement>().flexibleWidth = 1f;

            KosOption selKos = GameCatalog.GetKosById(_kosId);
            UiFactory.CreateButton(foot, "Masuk " + selKos.name + " ->", UiFactory.Terracotta, Color.white, 22, () =>
            {
                _audio.PlaySuccess();
                GameState newState = GameSimulation.CreateNewGameState(_playerName, _honorific, _major, _kosId);
                GameSimulation.SaveGameState(newState);
                _onStartGame(newState);
            }, 58f, 380f);
        }
    }
}

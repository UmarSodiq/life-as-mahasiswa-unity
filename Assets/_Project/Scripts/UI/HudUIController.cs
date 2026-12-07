using System;
using UnityEngine;
using UnityEngine.UI;
using LifeAsMahasiswa.Data;

namespace LifeAsMahasiswa.UI
{
    public class HudUIController
    {
        private readonly GameObject _canvasGo;
        private readonly RectTransform _safeRoot;

        public readonly VirtualJoystick Joystick;

        private readonly Text _topTimeText;
        private readonly Text _topMoneyText;
        private readonly StatBarHandle _energyBar;
        private readonly StatBarHandle _hungerBar;
        private readonly StatBarHandle _moodBar;
        private readonly StatBarHandle _elecBar;
        private readonly Text _speedBtnText;
        private readonly GameObject _waBadgeGo;
        private readonly Text _waBadgeText;

        private readonly GameObject _actionBtnGo;
        private readonly Text _actionTitleText;
        private readonly Text _actionSubText;

        private readonly GameObject _placementBarGo;
        private readonly Text _placementHintText;
        private readonly GameObject _repackBtnGo;

        private readonly GameObject _toastGo;
        private readonly Text _toastText;
        private readonly Image _toastBg;
        private float _toastTimer;

        public HudUIController(
            Action onTogglePhone,
            Action onCycleSpeed,
            Action onInteract,
            Action onPlaceConfirm,
            Action onPlaceRotate,
            Action onPlaceCancel,
            Action onRepack)
        {
            _canvasGo = UiFactory.CreateCanvas("HudCanvas", 10, out _safeRoot);

            // TOP BAR (Rounded floating card)
            RectTransform topBar = UiFactory.CreatePanel(_safeRoot, "TopBar", new Color(0.14f, 0.10f, 0.08f, 0.90f), true);
            topBar.anchorMin = new Vector2(0f, 1f);
            topBar.anchorMax = new Vector2(1f, 1f);
            topBar.pivot = new Vector2(0.5f, 1f);
            topBar.sizeDelta = new Vector2(-24f, 122f);
            topBar.anchoredPosition = new Vector2(0f, -10f);

            VerticalLayoutGroup topVlg = topBar.gameObject.AddComponent<VerticalLayoutGroup>();
            topVlg.padding = new RectOffset(22, 22, 12, 12);
            topVlg.spacing = 8f;
            topVlg.childControlWidth = true;
            topVlg.childControlHeight = true;
            topVlg.childForceExpandWidth = true;
            topVlg.childForceExpandHeight = false;

            RectTransform row1 = UiFactory.CreateRow(topBar, 14f);
            _topTimeText = UiFactory.CreateText(row1, "Sem 1 · Hari 1/30 (Senin) · 06:30 · Cerah", 22, Color.white, FontStyle.Bold);
            _topTimeText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _topMoneyText = UiFactory.CreateText(row1, "Tunai: Rp 600.000 | M-Bank: Rp 1.600.000", 21, new Color(0.99f, 0.85f, 0.44f), FontStyle.Bold, TextAnchor.MiddleRight);

            Button speedBtn = UiFactory.CreateButton(row1, "1x", UiFactory.SlateBtn, Color.white, 19, onCycleSpeed, 44f, 108f);
            _speedBtnText = speedBtn.GetComponentInChildren<Text>();

            Button phoneBtn = UiFactory.CreateButton(row1, "HP Mahasiswa", UiFactory.Teal, Color.white, 19, onTogglePhone, 44f, 210f);
            RectTransform badgeRt = UiFactory.CreatePanel(phoneBtn.transform, "Badge", UiFactory.DangerRed, false, true);
            _waBadgeGo = badgeRt.gameObject;
            badgeRt.anchorMin = new Vector2(1f, 1f);
            badgeRt.anchorMax = new Vector2(1f, 1f);
            badgeRt.pivot = new Vector2(1f, 1f);
            badgeRt.sizeDelta = new Vector2(30f, 30f);
            badgeRt.anchoredPosition = new Vector2(8f, 8f);
            _waBadgeText = UiFactory.CreateText(_waBadgeGo.transform, "3", 15, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);
            UiFactory.Stretch(_waBadgeText.rectTransform);

            RectTransform row2 = UiFactory.CreateRow(topBar, 16f);
            _energyBar = UiFactory.CreateStatBar(row2, "Energi", new Color(0.22f, 0.72f, 0.39f), 220f);
            _hungerBar = UiFactory.CreateStatBar(row2, "Kenyang", new Color(0.86f, 0.56f, 0.14f), 220f);
            _moodBar = UiFactory.CreateStatBar(row2, "Mood", new Color(0.18f, 0.56f, 0.80f), 220f);
            _elecBar = UiFactory.CreateStatBar(row2, "Listrik", new Color(0.58f, 0.34f, 0.76f), 220f);

            // VIRTUAL JOYSTICK (Smooth circle base & knob)
            RectTransform joyBg = UiFactory.CreatePanel(_safeRoot, "JoystickBg", new Color(0.14f, 0.11f, 0.09f, 0.45f), false, true);
            joyBg.anchorMin = new Vector2(0f, 0f);
            joyBg.anchorMax = new Vector2(0f, 0f);
            joyBg.pivot = new Vector2(0f, 0f);
            joyBg.sizeDelta = new Vector2(215f, 215f);
            joyBg.anchoredPosition = new Vector2(36f, 36f);

            RectTransform joyHandle = UiFactory.CreatePanel(joyBg, "Handle", new Color(0.96f, 0.82f, 0.48f, 0.90f), false, true);
            joyHandle.anchorMin = new Vector2(0.5f, 0.5f);
            joyHandle.anchorMax = new Vector2(0.5f, 0.5f);
            joyHandle.sizeDelta = new Vector2(88f, 88f);
            joyHandle.anchoredPosition = Vector2.zero;

            Joystick = joyBg.gameObject.AddComponent<VirtualJoystick>();
            Joystick.Background = joyBg;
            Joystick.Handle = joyHandle;
            Joystick.HandleRange = 72f;

            // CONTEXTUAL ACTION BUTTON
            Button actionBtn = UiFactory.CreateButton(_safeRoot, "", UiFactory.Terracotta, Color.white, 22, onInteract, 120f, 370f);
            _actionBtnGo = actionBtn.gameObject;
            RectTransform actRt = actionBtn.GetComponent<RectTransform>();
            actRt.anchorMin = new Vector2(1f, 0f);
            actRt.anchorMax = new Vector2(1f, 0f);
            actRt.pivot = new Vector2(1f, 0f);
            actRt.anchoredPosition = new Vector2(-34f, 36f);
            Text defaultBtnTxt = actionBtn.GetComponentInChildren<Text>();
            if (defaultBtnTxt != null) UnityEngine.Object.Destroy(defaultBtnTxt.gameObject);

            VerticalLayoutGroup actVlg = _actionBtnGo.AddComponent<VerticalLayoutGroup>();
            actVlg.padding = new RectOffset(18, 18, 12, 12);
            actVlg.spacing = 4f;
            actVlg.childAlignment = TextAnchor.MiddleCenter;
            actVlg.childControlWidth = true;
            actVlg.childControlHeight = true;
            _actionTitleText = UiFactory.CreateText(_actionBtnGo.transform, "Interaksi", 23, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);
            _actionSubText = UiFactory.CreateText(_actionBtnGo.transform, "Ketuk untuk aksi", 17, new Color(1f, 0.94f, 0.82f), FontStyle.Normal, TextAnchor.MiddleCenter);
            _actionBtnGo.SetActive(false);

            // REPACK BUTTON
            Button repackBtn = UiFactory.CreateButton(_safeRoot, "Geser / Bungkus Perabot [G]", UiFactory.SlateBtn, Color.white, 19, onRepack, 54f, 370f);
            _repackBtnGo = repackBtn.gameObject;
            RectTransform repRt = _repackBtnGo.GetComponent<RectTransform>();
            repRt.anchorMin = new Vector2(1f, 0f);
            repRt.anchorMax = new Vector2(1f, 0f);
            repRt.pivot = new Vector2(1f, 0f);
            repRt.anchoredPosition = new Vector2(-34f, 166f);
            _repackBtnGo.SetActive(false);

            // FURNITURE PLACEMENT BAR
            RectTransform placeBar = UiFactory.CreatePanel(_safeRoot, "PlacementBar", new Color(0.12f, 0.10f, 0.08f, 0.92f), true);
            _placementBarGo = placeBar.gameObject;
            placeBar.anchorMin = new Vector2(0.5f, 0f);
            placeBar.anchorMax = new Vector2(0.5f, 0f);
            placeBar.pivot = new Vector2(0.5f, 0f);
            placeBar.sizeDelta = new Vector2(700f, 130f);
            placeBar.anchoredPosition = new Vector2(0f, 26f);

            VerticalLayoutGroup pvlg = placeBar.gameObject.AddComponent<VerticalLayoutGroup>();
            pvlg.padding = new RectOffset(18, 18, 12, 12);
            pvlg.spacing = 8f;
            pvlg.childControlWidth = true;
            pvlg.childControlHeight = true;
            _placementHintText = UiFactory.CreateText(placeBar, "Masuk ke dalam kamar kos untuk meletakkan perabotan", 19, new Color(0.98f, 0.91f, 0.72f), FontStyle.Bold, TextAnchor.MiddleCenter);

            RectTransform pRow = UiFactory.CreateRow(placeBar, 12f);
            Button putBtn = UiFactory.CreateButton(pRow, "Taruh [F]", UiFactory.GreenBtn, Color.white, 21, onPlaceConfirm, 56f);
            putBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            Button rotBtn = UiFactory.CreateButton(pRow, "Putar 90° [R]", UiFactory.Teal, Color.white, 21, onPlaceRotate, 56f);
            rotBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            UiFactory.CreateButton(pRow, "Batal", UiFactory.DangerRed, Color.white, 21, onPlaceCancel, 56f, 150f);
            _placementBarGo.SetActive(false);

            // TOAST
            RectTransform toastRt = UiFactory.CreatePanel(_safeRoot, "Toast", new Color(0.14f, 0.14f, 0.14f, 0.94f), true);
            _toastGo = toastRt.gameObject;
            _toastBg = toastRt.GetComponent<Image>();
            toastRt.anchorMin = new Vector2(0.5f, 1f);
            toastRt.anchorMax = new Vector2(0.5f, 1f);
            toastRt.pivot = new Vector2(0.5f, 1f);
            toastRt.sizeDelta = new Vector2(860f, 66f);
            toastRt.anchoredPosition = new Vector2(0f, -142f);
            _toastText = UiFactory.CreateText(toastRt, "", 20, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);
            UiFactory.Stretch(_toastText.rectTransform, 14f);
            _toastGo.SetActive(false);
        }

        public void SetVisible(bool visible)
        {
            _canvasGo.SetActive(visible);
        }

        public void ShowToast(string msg, string kind = "info")
        {
            _toastText.text = msg;
            if (kind == "success") _toastBg.color = new Color(0.13f, 0.48f, 0.25f, 0.96f);
            else if (kind == "error") _toastBg.color = new Color(0.68f, 0.18f, 0.18f, 0.96f);
            else if (kind == "warn") _toastBg.color = new Color(0.70f, 0.46f, 0.08f, 0.96f);
            else _toastBg.color = new Color(0.15f, 0.22f, 0.30f, 0.96f);

            _toastGo.SetActive(true);
            _toastTimer = 3.2f;
        }

        public void TickToast(float dt)
        {
            if (!_toastGo.activeSelf) return;
            _toastTimer -= dt;
            if (_toastTimer <= 0f) _toastGo.SetActive(false);
        }

        public void Refresh(GameState state, int timeMultiplier, InteractableMeta nearest, bool carryingBox, bool insideRoom, bool placementValid)
        {
            if (state == null) return;
            string weekday = CourseCatalog.GetWeekdayName(state.day);
            string sceneName = state.scene == SceneId.Campus ? "Kampus UNJ" : "Area Kos Jogja";
            string exam = CourseCatalog.IsExamDay(state.day);
            string examStr = string.IsNullOrEmpty(exam) ? "" : " [" + exam + "]";

            _topTimeText.text = "Sem " + state.semester + " · Hari " + state.day + "/30 (" + weekday + ")" + examStr + " · " + DialogueCatalog.FormatTime(state.minuteOfDay) + " · " + state.weather + " · " + sceneName;
            _topMoneyText.text = "Tunai: " + DialogueCatalog.FormatRp(state.cash) + " | M-Bank: " + DialogueCatalog.FormatRp(state.bank);

            UiFactory.UpdateStatBar(_energyBar, state.energy);
            UiFactory.UpdateStatBar(_hungerBar, state.hunger);
            UiFactory.UpdateStatBar(_moodBar, state.mood);
            UiFactory.UpdateStatBar(_elecBar, state.electricity);

            _speedBtnText.text = timeMultiplier == 0 ? "PAUSE" : (timeMultiplier + "x");

            int unread = 0;
            for (int i = 0; i < state.messages.Count; i++)
            {
                if (!state.messages[i].read) unread++;
            }
            _waBadgeGo.SetActive(unread > 0);
            _waBadgeText.text = unread.ToString();

            if (carryingBox)
            {
                _actionBtnGo.SetActive(false);
                _repackBtnGo.SetActive(false);
                _placementBarGo.SetActive(true);
                _placementHintText.text = !insideRoom
                    ? "Bawa kardus masuk ke dalam kamar kos untuk memasang!"
                    : (placementValid ? "Posisi Hijau VALID — Ketuk Taruh atau Putar 90°" : "Posisi Merah TERHALANG — Geser menjauh dari pintu/perabot");
            }
            else
            {
                _placementBarGo.SetActive(false);
                bool hasTarget = nearest != null && nearest.kind != InteractKind.None;
                _actionBtnGo.SetActive(hasTarget);
                if (hasTarget)
                {
                    _actionTitleText.text = nearest.label;
                    _actionSubText.text = nearest.subLabel;
                }
                _repackBtnGo.SetActive(hasTarget && nearest.kind == InteractKind.PlacedFurniture);
            }
        }
    }
}

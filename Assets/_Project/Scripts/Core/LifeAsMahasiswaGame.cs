using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using LifeAsMahasiswa.Data;
using LifeAsMahasiswa.Gameplay;
using LifeAsMahasiswa.UI;
using LifeAsMahasiswa.World;

namespace LifeAsMahasiswa.Core
{
    public class LifeAsMahasiswaGame : MonoBehaviour
    {
        private GameState _state;
        private int _timeMultiplier = 1; // 0 = Pause, 1 = 1x, 2 = 2x

        private ProceduralAudioManager _audio;
        private WorldBuilder3D _world;
        private PlayerController3D _player;
        private IsometricCameraController _cameraCtrl;
        private Camera _mainCam;

        private OnboardingUIController _onboarding;
        private HudUIController _hud;
        private PhoneUIController _phone;
        private ModalUIController _modal;

        private InteractableTarget _nearestTarget;

        // Furniture Carry & Placement State
        private bool _carryingBox;
        private FurnitureId _carryingItemId;
        private string _carryingSourceUid;
        private float _placementRotY;
        private GameObject _ghostObj;
        private bool _ghostValid;
        private float _ghostX;
        private float _ghostZ;

        private float _autoSaveTimer;

        private void Awake()
        {
            Screen.orientation = ScreenOrientation.AutoRotation;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Application.targetFrameRate = 60;
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowResolution = ShadowResolution.High;
            QualitySettings.shadowCascades = 2;
            QualitySettings.shadowDistance = 58f;
            QualitySettings.antiAliasing = 4;

            EnsureEventSystem();
            _audio = gameObject.GetComponent<ProceduralAudioManager>();
            if (_audio == null) _audio = gameObject.AddComponent<ProceduralAudioManager>();

            SetupCameraAndLight();
            _world = new WorldBuilder3D(FindFirstDirectionalLight());
            _world.ApplyTitlePreviewLighting(_mainCam);
            SetupPlayer();
            SetupUI();

            _onboarding.ShowTitle();
            _hud.SetVisible(false);
        }

        private void EnsureEventSystem()
        {
            if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null) return;
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        private void SetupCameraAndLight()
        {
            _mainCam = Camera.main;
            if (_mainCam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                _mainCam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            _mainCam.clearFlags = CameraClearFlags.Skybox;
            _mainCam.allowHDR = true;
            _mainCam.nearClipPlane = 0.25f;
            _mainCam.farClipPlane = 140f;
            _cameraCtrl = _mainCam.gameObject.GetComponent<IsometricCameraController>();
            if (_cameraCtrl == null) _cameraCtrl = _mainCam.gameObject.AddComponent<IsometricCameraController>();

            if (FindFirstDirectionalLight() == null)
            {
                GameObject sunGo = new GameObject("Directional Light");
                Light sun = sunGo.AddComponent<Light>();
                sun.type = LightType.Directional;
                sun.color = MaterialFactory.Hex(0xFFF1D6);
                sun.intensity = 1.15f;
                sun.shadows = LightShadows.Soft;
                sunGo.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            }
        }

        private Light FindFirstDirectionalLight()
        {
            Light[] lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i].type == LightType.Directional) return lights[i];
            }
            return null;
        }

        private void SetupPlayer()
        {
            GameObject playerGo = new GameObject("PlayerMahasiswa");
            _player = playerGo.AddComponent<PlayerController3D>();
            _player.BuildAvatar(Honorific.Mas);
            _player.transform.position = new Vector3(0f, 0f, 3.8f);
            _cameraCtrl.SetTarget(_player.transform);
        }

        private void SetupUI()
        {
            _hud = new HudUIController(
                () => { if (_state != null && !_modal.IsOpen) _phone.Toggle(); },
                CycleSpeed,
                TriggerNearestInteraction,
                ConfirmPlaceFurniture,
                RotatePlacement,
                CancelPlacement,
                RepackNearestFurniture
            );

            _phone = new PhoneUIController(
                () => _state,
                _audio,
                OnStateChanged,
                OnSceneTraveled,
                RestartToOnboarding,
                (msg, kind) => _hud.ShowToast(msg, kind)
            );

            _modal = new ModalUIController(
                () => _state,
                _audio,
                OnStateChanged,
                OnSceneTraveled,
                RepackFurnitureByUid,
                RestartToOnboarding,
                (msg, kind) => _hud.ShowToast(msg, kind)
            );

            _onboarding = new OnboardingUIController(_audio, StartGameWithState);
        }

        private void StartGameWithState(GameState loadedState)
        {
            _state = loadedState;
            _audio.SfxEnabled = _state.sfxEnabled;
            _player.SetHonorific(_state.honorific);
            _onboarding.SetVisible(false);
            _hud.SetVisible(true);

            PlacePlayerAtSceneSpawn(_state.scene);
            CancelPlacement();
            _world.SyncState(_state, 0.016f, _player.transform.position, _carryingBox, _mainCam);

            if (!string.IsNullOrEmpty(_state.gameOverReason))
            {
                _modal.OpenGameOverModal();
            }
            else if (_state.pendingSemesterReport)
            {
                _modal.OpenSemesterReportModal();
            }
            else
            {
                _hud.ShowToast("Selamat datang, " + DialogueCatalog.GetHonorificCall(_state) + "!", "success");
            }
        }

        private void RestartToOnboarding()
        {
            _state = null;
            CancelPlacement();
            _phone.Close();
            _modal.Close();
            _hud.SetVisible(false);
            _onboarding.ShowTitle();
        }

        private void PlacePlayerAtSceneSpawn(SceneId scene)
        {
            if (scene == SceneId.Campus)
            {
                _player.transform.position = new Vector3(0f, 0f, 7.6f);
            }
            else
            {
                _player.transform.position = new Vector3(0f, 0f, 3.8f);
            }
            _player.ClearWalkTarget();
        }

        private void OnSceneTraveled(SceneId newScene)
        {
            PlacePlayerAtSceneSpawn(newScene);
            OnStateChanged();
        }

        private void OnStateChanged()
        {
            if (_state == null)
            {
                if (_player != null) _player.TickIdle(dt, false);
                if (_world != null) _world.TickNpcIdle(dt, _mainCam);
                if (_cameraCtrl != null) _cameraCtrl.HandleTouchAndMouseCamera(dt, true);
                return;
            }
            GameSimulation.SaveGameState(_state);
        }

        private void CycleSpeed()
        {
            if (_state == null)
            {
                if (_player != null) _player.TickIdle(dt, false);
                if (_world != null) _world.TickNpcIdle(dt, _mainCam);
                if (_cameraCtrl != null) _cameraCtrl.HandleTouchAndMouseCamera(dt, true);
                return;
            }
            _audio.PlayClick();
            _timeMultiplier = _timeMultiplier == 1 ? 2 : (_timeMultiplier == 2 ? 0 : 1);
            _hud.ShowToast(_timeMultiplier == 0 ? "Waktu dijeda (Pause)" : ("Kecepatan waktu: " + _timeMultiplier + "x"), "info");
        }

        private void Update()
        {
            float dt = Mathf.Min(0.05f, Time.deltaTime);
            _hud.TickToast(dt);
            _modal.Tick(dt);

            if (_state == null)
            {
                if (_player != null) _player.TickIdle(dt, false);
                if (_world != null) _world.TickNpcIdle(dt, _mainCam);
                if (_cameraCtrl != null) _cameraCtrl.HandleTouchAndMouseCamera(dt, true);
                return;
            }

            HandleGlobalHotkeys();

            bool uiBlocking = _phone.IsOpen || _modal.IsOpen;
            _cameraCtrl.HandleTouchAndMouseCamera(dt, uiBlocking);

            if (!uiBlocking)
            {
                HandleTapToWalk();
                _player.StepMovement(_hud.Joystick.Direction, _cameraCtrl.YawDeg, _world, _state, dt, _carryingBox);

                // Time progression (6 game minutes per real second at 1x)
                if (_timeMultiplier > 0 && !_state.pendingSemesterReport && string.IsNullOrEmpty(_state.gameOverReason))
                {
                    bool inRoom = _world.IsPlayerInsideKosRoom(_player.transform.position, _state);
                    bool fainted = GameSimulation.AdvanceTime(_state, dt * 6.0f * _timeMultiplier, inRoom);
                    if (fainted)
                    {
                        _audio.PlayError();
                        PlacePlayerAtSceneSpawn(SceneId.Neighborhood);
                        _hud.ShowToast(_state.lastNightSleepNote, "warn");
                        if (_state.pendingSemesterReport) _modal.OpenSemesterReportModal();
                    }
                }

                _autoSaveTimer += dt;
                if (_autoSaveTimer >= 25f)
                {
                    _autoSaveTimer = 0f;
                    GameSimulation.SaveGameState(_state);
                }
            }

            _world.SyncState(_state, dt, _player.transform.position, _carryingBox, _mainCam);

            if (_carryingBox)
            {
                UpdateGhostPlacement();
                _nearestTarget = null;
                _world.SetTargetRing(null);
            }
            else
            {
                _nearestTarget = _world.FindNearestInteractable(_player.transform.position, _state);
                _world.SetTargetRing(_nearestTarget != null ? (Vector3?)_nearestTarget.transform.position : null);
            }

            _world.SetWalkMarker(_player.HasWalkTarget ? (Vector3?)_player.WalkTarget : null);

            bool insideRoom = _world.IsPlayerInsideKosRoom(_player.transform.position, _state);
            _hud.Refresh(_state, _timeMultiplier, _nearestTarget != null ? _nearestTarget.Meta : null, _carryingBox, insideRoom, _ghostValid);
        }

        private void HandleGlobalHotkeys()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_modal.IsOpen) _modal.Close();
                else if (_phone.IsOpen) _phone.Close();
                else if (_carryingBox) CancelPlacement();
            }

            if (Input.GetKeyDown(KeyCode.H) && !_modal.IsOpen)
            {
                _phone.Toggle();
            }

            if (Input.GetKeyDown(KeyCode.P) && !_modal.IsOpen && !_phone.IsOpen)
            {
                CycleSpeed();
            }

            if (_modal.IsOpen || _phone.IsOpen) return;

            if (_carryingBox)
            {
                if (Input.GetKeyDown(KeyCode.R)) RotatePlacement();
                if (Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.Space)) ConfirmPlaceFurniture();
            }
            else
            {
                if (Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.Space)) TriggerNearestInteraction();
                if (Input.GetKeyDown(KeyCode.G)) RepackNearestFurniture();
            }
        }

        private void HandleTapToWalk()
        {
            if (_mainCam == null) return;
            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
                if (Input.touchCount > 0 && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId)) return;

                Ray ray = _mainCam.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, 120f))
                {
                    if (hit.collider != null && hit.collider.GetComponent<WalkableGround>() != null)
                    {
                        _player.SetWalkTarget(hit.point);
                    }
                }
            }
        }

        private void TriggerNearestInteraction()
        {
            if (_nearestTarget == null || _state == null) return;
            InteractableMeta meta = _nearestTarget.Meta;

            if (meta.kind == InteractKind.KosDoor)
            {
                _state.kosDoorOpen = !_state.kosDoorOpen;
                _audio.PlayDoor();
                _hud.ShowToast(_state.kosDoorOpen ? "Pintu kamar dibuka." : "Pintu kamar ditutup.", "info");
                return;
            }

            if (meta.kind == InteractKind.RoomLight)
            {
                if (!_state.roomLightOn && _state.electricity <= 0f)
                {
                    _audio.PlayError();
                    _hud.ShowToast("Token listrik habis! Beli di HP DompetKu atau Warung Mbak Yuni.", "error");
                    return;
                }
                _state.roomLightOn = !_state.roomLightOn;
                _audio.PlayClick();
                _hud.ShowToast(_state.roomLightOn ? "Lampu kamar dinyalakan." : "Lampu kamar dimatikan.", "info");
                return;
            }

            if (meta.kind == InteractKind.DeliveryBox)
            {
                StartCarryingDeliveryBox(meta.uid);
                return;
            }

            _modal.HandleInteract(meta);
        }

        private void StartCarryingDeliveryBox(string boxUid)
        {
            int idx = -1;
            for (int i = 0; i < _state.deliveryBoxes.Count; i++)
            {
                if (_state.deliveryBoxes[i].uid == boxUid) { idx = i; break; }
            }
            if (idx < 0) return;

            DeliveryBox box = _state.deliveryBoxes[idx];
            _state.deliveryBoxes.RemoveAt(idx);
            BeginCarry(box.itemId, box.uid, 0f);
            _audio.PlayClick();
            FurnitureSpec spec = GameCatalog.GetFurnitureSpec(box.itemId);
            _hud.ShowToast("Mengangkat " + spec.name + ". Masuk kamar lalu ketuk Taruh!", "info");
        }

        private void RepackNearestFurniture()
        {
            if (_nearestTarget == null || _nearestTarget.Meta.kind != InteractKind.PlacedFurniture) return;
            RepackFurnitureByUid(_nearestTarget.Meta.uid);
        }

        private void RepackFurnitureByUid(string uid)
        {
            if (_state == null || _carryingBox) return;
            int idx = -1;
            for (int i = 0; i < _state.placedFurniture.Count; i++)
            {
                if (_state.placedFurniture[i].uid == uid) { idx = i; break; }
            }
            if (idx < 0) return;

            PlacedFurniture pf = _state.placedFurniture[idx];
            _state.placedFurniture.RemoveAt(idx);
            BeginCarry(pf.itemId, pf.uid, pf.rotY);
            _audio.PlayClick();
            _hud.ShowToast("Menggeser " + GameCatalog.GetFurnitureSpec(pf.itemId).name + ".", "info");
        }

        private void BeginCarry(FurnitureId itemId, string sourceUid, float startRotY)
        {
            _carryingBox = true;
            _carryingItemId = itemId;
            _carryingSourceUid = sourceUid;
            _placementRotY = startRotY;

            if (_ghostObj != null) UnityEngine.Object.Destroy(_ghostObj);
            _ghostObj = FurnitureBuilder3D.BuildGhost(itemId);
            _ghostObj.SetActive(false);
        }

        private void RotatePlacement()
        {
            if (!_carryingBox) return;
            _placementRotY = (_placementRotY + 90f) % 360f;
            _audio.PlayClick();
        }

        private void CancelPlacement()
        {
            if (!_carryingBox)
            {
                if (_ghostObj != null) { UnityEngine.Object.Destroy(_ghostObj); _ghostObj = null; }
                return;
            }
            // Return as delivery box on porch
            if (_state != null)
            {
                GameSimulation.SpawnDeliveryBox(_state, _carryingItemId);
                GameSimulation.SaveGameState(_state);
            }
            _carryingBox = false;
            if (_ghostObj != null) { UnityEngine.Object.Destroy(_ghostObj); _ghostObj = null; }
            _audio.PlayClick();
            _hud.ShowToast("Kardus dikembalikan ke teras kos.", "info");
        }

        private void UpdateGhostPlacement()
        {
            if (_ghostObj == null || _state == null) return;
            bool inside = _world.IsPlayerInsideKosRoom(_player.transform.position, _state);
            _ghostObj.SetActive(inside);
            if (!inside)
            {
                _ghostValid = false;
                return;
            }

            Vector3 forward = _player.transform.forward;
            Vector3 raw = _player.transform.position + forward * 1.15f;
            _ghostX = Mathf.Round(raw.x * 4f) * 0.25f;
            _ghostZ = Mathf.Round(raw.z * 4f) * 0.25f;

            _ghostObj.transform.position = new Vector3(_ghostX, 0f, _ghostZ);
            _ghostObj.transform.rotation = Quaternion.Euler(0f, _placementRotY, 0f);

            _ghostValid = GameSimulation.IsRoomPlacementValid(_carryingItemId, _ghostX, _ghostZ, _placementRotY, _state.placedFurniture);
            FurnitureBuilder3D.SetGhostValid(_ghostObj, _ghostValid);
        }

        private void ConfirmPlaceFurniture()
        {
            if (!_carryingBox || _state == null) return;
            if (!_world.IsPlayerInsideKosRoom(_player.transform.position, _state))
            {
                _audio.PlayError();
                _hud.ShowToast("Masuk ke dalam kamar kos dulu untuk meletakkan perabotan!", "warn");
                return;
            }
            if (!_ghostValid)
            {
                _audio.PlayError();
                _hud.ShowToast("Posisi terhalang pintu/dinding/perabot lain!", "error");
                return;
            }

            _state.placedFurniture.Add(new PlacedFurniture
            {
                uid = string.IsNullOrEmpty(_carryingSourceUid) ? GameSimulation.NextUid("furn") : _carryingSourceUid,
                itemId = _carryingItemId,
                x = _ghostX,
                z = _ghostZ,
                rotY = _placementRotY
            });

            FurnitureSpec spec = GameCatalog.GetFurnitureSpec(_carryingItemId);
            _carryingBox = false;
            if (_ghostObj != null) { UnityEngine.Object.Destroy(_ghostObj); _ghostObj = null; }
            _audio.PlaySuccess();
            _hud.ShowToast(spec.name + " berhasil dipasang di kamar!", "success");
            GameSimulation.SaveGameState(_state);
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus && _state != null) GameSimulation.SaveGameState(_state);
        }

        private void OnApplicationQuit()
        {
            if (_state != null) GameSimulation.SaveGameState(_state);
        }
    }
}

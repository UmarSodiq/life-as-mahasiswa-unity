using UnityEngine;
using UnityEngine.EventSystems;

namespace LifeAsMahasiswa.Gameplay
{
    public class IsometricCameraController : MonoBehaviour
    {
        public float YawDeg = 45f;
        public float PitchDeg = 38f;
        public float Distance = 14.5f;
        public float MinDistance = 8.5f;
        public float MaxDistance = 22.0f;

        private Transform _target;
        private Vector3 _smoothedFocus;
        private int _orbitFingerId = -1;
        private Vector2 _lastTouchPos;

        public void SetTarget(Transform target)
        {
            _target = target;
            if (_target != null) _smoothedFocus = _target.position;
        }

        public void HandleTouchAndMouseCamera(float dt, bool uiBlocking)
        {
            // Keyboard Q/E rotation (PC Editor testing)
            if (Input.GetKey(KeyCode.Q)) YawDeg -= 75f * dt;
            if (Input.GetKey(KeyCode.E)) YawDeg += 75f * dt;

            if (!uiBlocking)
            {
                // Mouse scroll zoom & right-drag rotate (PC Editor)
                float scroll = Input.GetAxis("Mouse ScrollWheel");
                if (Mathf.Abs(scroll) > 0.001f)
                {
                    Distance = Mathf.Clamp(Distance - scroll * 5.5f, MinDistance, MaxDistance);
                }
                if (Input.GetMouseButton(1))
                {
                    YawDeg += Input.GetAxis("Mouse X") * 4.2f;
                }

                // Touch pinch-to-zoom (2 fingers)
                if (Input.touchCount == 2)
                {
                    Touch t0 = Input.GetTouch(0);
                    Touch t1 = Input.GetTouch(1);
                    Vector2 prev0 = t0.position - t0.deltaPosition;
                    Vector2 prev1 = t1.position - t1.deltaPosition;
                    float prevDist = (prev0 - prev1).magnitude;
                    float curDist = (t0.position - t1.position).magnitude;
                    float delta = curDist - prevDist;
                    Distance = Mathf.Clamp(Distance - delta * 0.025f, MinDistance, MaxDistance);
                    _orbitFingerId = -1;
                }
                else if (Input.touchCount == 1)
                {
                    Touch t = Input.GetTouch(0);
                    bool onRightSide = t.position.x > Screen.width * 0.42f;
                    bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(t.fingerId);

                    if (t.phase == TouchPhase.Began && onRightSide && !overUi)
                    {
                        _orbitFingerId = t.fingerId;
                        _lastTouchPos = t.position;
                    }
                    else if (t.fingerId == _orbitFingerId && t.phase == TouchPhase.Moved)
                    {
                        float dx = t.position.x - _lastTouchPos.x;
                        YawDeg += dx * 0.28f;
                        _lastTouchPos = t.position;
                    }
                    else if (t.fingerId == _orbitFingerId && (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled))
                    {
                        _orbitFingerId = -1;
                    }
                }
                else
                {
                    _orbitFingerId = -1;
                }
            }

            if (_target == null) return;
            _smoothedFocus = Vector3.Lerp(_smoothedFocus, _target.position + new Vector3(0f, 0.8f, 0f), Mathf.Clamp01(dt * 10f));
            Quaternion rot = Quaternion.Euler(PitchDeg, YawDeg, 0f);
            Vector3 offset = rot * (Vector3.back * Distance);
            transform.position = _smoothedFocus + offset;
            transform.LookAt(_smoothedFocus);
        }
    }
}

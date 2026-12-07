using UnityEngine;
using LifeAsMahasiswa.Data;
using LifeAsMahasiswa.World;

namespace LifeAsMahasiswa.Gameplay
{
    public class PlayerController3D : MonoBehaviour
    {
        public float MoveSpeed = 5.4f;

        private GameObject _maleModel;
        private GameObject _femaleModel;
        private Animation _maleAnim;
        private Animation _femaleAnim;
        private GameObject _heldBox;
        private float _walkPhase;

        private bool _hasWalkTarget;
        private Vector3 _walkTarget;

        public void BuildAvatar(Honorific honorific)
        {
            MaterialFactory.CreateCylinder(transform, "Shadow", new Vector3(0f, 0.015f, 0f), new Vector3(0.76f, 0.01f, 0.76f), 0x000000, 0.1f, true, 0.26f);

            _maleModel = ModelLibrary.InstantiateFitted("Characters/character-male-a", transform, new Vector3(0.95f, 1.72f, 0.95f), 0f, true);
            if (_maleModel != null)
            {
                _maleAnim = _maleModel.GetComponentInChildren<Animation>(true);
            }
            else
            {
                _maleModel = BuildFallbackBody(0x265985);
            }

            _femaleModel = ModelLibrary.InstantiateFitted("Characters/character-female-a", transform, new Vector3(0.95f, 1.68f, 0.95f), 0f, true);
            if (_femaleModel != null)
            {
                _femaleAnim = _femaleModel.GetComponentInChildren<Animation>(true);
            }
            else
            {
                _femaleModel = BuildFallbackBody(0x2B7A78);
            }

            // Held cardboard box (Kenney 3D model)
            _heldBox = new GameObject("HeldBox");
            _heldBox.transform.SetParent(transform, false);
            _heldBox.transform.localPosition = new Vector3(0f, 0.85f, 0.48f);
            GameObject boxM = ModelLibrary.InstantiateFitted("Furniture/cardboardBoxClosed", _heldBox.transform, new Vector3(0.46f, 0.38f, 0.46f), 0f, true);
            if (boxM == null)
            {
                MaterialFactory.CreateBox(_heldBox.transform, "Carton", Vector3.zero, new Vector3(0.42f, 0.34f, 0.42f), 0xC79256);
            }
            _heldBox.SetActive(false);

            SetHonorific(honorific);
        }

        private GameObject BuildFallbackBody(int shirtHex)
        {
            GameObject g = new GameObject("FallbackAvatar");
            g.transform.SetParent(transform, false);
            MaterialFactory.CreateBox(g.transform, "Torso", new Vector3(0f, 0.95f, 0f), new Vector3(0.45f, 0.65f, 0.28f), shirtHex);
            MaterialFactory.CreateBox(g.transform, "Head", new Vector3(0f, 1.48f, 0f), new Vector3(0.32f, 0.32f, 0.32f), 0xD9A37D);
            return g;
        }

        public void SetHonorific(Honorific honorific)
        {
            bool isMbak = honorific == Honorific.Mbak;
            if (_maleModel != null) _maleModel.SetActive(!isMbak);
            if (_femaleModel != null) _femaleModel.SetActive(isMbak);
        }

        public void SetWalkTarget(Vector3 pos)
        {
            _walkTarget = new Vector3(pos.x, 0f, pos.z);
            _hasWalkTarget = true;
        }

        public void ClearWalkTarget()
        {
            _hasWalkTarget = false;
        }

        public bool HasWalkTarget => _hasWalkTarget;
        public Vector3 WalkTarget => _walkTarget;

        public bool StepMovement(Vector2 joystickDir, float camYawDeg, WorldBuilder3D world, GameState state, float dt, bool carrying)
        {
            Vector2 keyboardInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            Vector2 moveInput = joystickDir.sqrMagnitude > 0.02f ? joystickDir : keyboardInput;

            Vector3 moveVec = Vector3.zero;
            if (moveInput.sqrMagnitude > 0.02f)
            {
                _hasWalkTarget = false;
                if (moveInput.sqrMagnitude > 1f) moveInput.Normalize();

                Quaternion yawRot = Quaternion.Euler(0f, camYawDeg, 0f);
                Vector3 forward = yawRot * Vector3.forward;
                Vector3 right = yawRot * Vector3.right;
                moveVec = (right * moveInput.x + forward * moveInput.y).normalized * (MoveSpeed * dt);
            }
            else if (_hasWalkTarget)
            {
                Vector3 diff = _walkTarget - transform.position;
                diff.y = 0f;
                if (diff.magnitude <= 0.18f)
                {
                    _hasWalkTarget = false;
                }
                else
                {
                    moveVec = diff.normalized * Mathf.Min(diff.magnitude, MoveSpeed * dt);
                }
            }

            bool isMoving = moveVec.sqrMagnitude > 0.00001f;
            if (isMoving)
            {
                Vector3 prevPos = transform.position;
                Vector3 nextPos = world.ResolveMovement(prevPos, prevPos + moveVec, state);
                transform.position = nextPos;

                Vector3 actualDir = nextPos - prevPos;
                actualDir.y = 0f;
                if (actualDir.sqrMagnitude > 0.00001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(actualDir.normalized, Vector3.up);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Mathf.Clamp01(dt * 14f));
                }
                else if (_hasWalkTarget)
                {
                    _hasWalkTarget = false;
                }
            }

            Animate(dt, isMoving, carrying, state != null && state.honorific == Honorific.Mbak);
            return isMoving;
        }

        private void Animate(float dt, bool isMoving, bool carrying, bool isMbak)
        {
            if (_heldBox != null) _heldBox.SetActive(carrying);

            Animation activeAnim = isMbak ? _femaleAnim : _maleAnim;
            GameObject activeModel = isMbak ? _femaleModel : _maleModel;

            if (activeAnim != null)
            {
                string clip = carrying ? "holding" : (isMoving ? "walk" : "idle");
                ModelLibrary.PlayCharacterClip(activeAnim, clip, true);
            }

            if (activeModel != null)
            {
                if (isMoving)
                {
                    _walkPhase += dt * 11f;
                    activeModel.transform.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(_walkPhase)) * 0.04f, 0f);
                }
                else
                {
                    activeModel.transform.localPosition = Vector3.Lerp(activeModel.transform.localPosition, Vector3.zero, Mathf.Clamp01(dt * 12f));
                }
            }
        }
    }
}

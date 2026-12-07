using UnityEngine;
using LifeAsMahasiswa.Data;
using LifeAsMahasiswa.World;

namespace LifeAsMahasiswa.Gameplay
{
    public class PlayerController3D : MonoBehaviour
    {
        public float MoveSpeed = 5.4f;

        private Transform _hipL;
        private Transform _hipR;
        private Transform _armL;
        private Transform _armR;
        private Renderer _torsoRenderer;
        private Renderer _armLRenderer;
        private Renderer _armRRenderer;
        private GameObject _hairMesh;
        private GameObject _hijabCap;
        private GameObject _heldBox;
        private float _walkPhase;

        private bool _hasWalkTarget;
        private Vector3 _walkTarget;

        public void BuildAvatar(Honorific honorific)
        {
            // Ground shadow
            GameObject shadow = MaterialFactory.CreateCylinder(transform, "Shadow", new Vector3(0f, 0.015f, 0f), new Vector3(0.72f, 0.01f, 0.72f), 0x000000, 0.1f, true, 0.25f);
            shadow.name = "Shadow";

            // Hips
            GameObject hipLGo = new GameObject("HipL");
            hipLGo.transform.SetParent(transform, false);
            hipLGo.transform.localPosition = new Vector3(-0.11f, 0.68f, 0f);
            MaterialFactory.CreateBox(hipLGo.transform, "LegL", new Vector3(0f, -0.33f, 0f), new Vector3(0.16f, 0.66f, 0.18f), 0x2A3342);
            MaterialFactory.CreateBox(hipLGo.transform, "ShoeL", new Vector3(0f, -0.63f, 0.03f), new Vector3(0.17f, 0.10f, 0.24f), 0x1B1B1E);
            _hipL = hipLGo.transform;

            GameObject hipRGo = new GameObject("HipR");
            hipRGo.transform.SetParent(transform, false);
            hipRGo.transform.localPosition = new Vector3(0.11f, 0.68f, 0f);
            MaterialFactory.CreateBox(hipRGo.transform, "LegR", new Vector3(0f, -0.33f, 0f), new Vector3(0.16f, 0.66f, 0.18f), 0x2A3342);
            MaterialFactory.CreateBox(hipRGo.transform, "ShoeR", new Vector3(0f, -0.63f, 0.03f), new Vector3(0.17f, 0.10f, 0.24f), 0x1B1B1E);
            _hipR = hipRGo.transform;

            // Torso & Backpack
            GameObject torso = MaterialFactory.CreateBox(transform, "Torso", new Vector3(0f, 1.0f, 0f), new Vector3(0.46f, 0.62f, 0.26f), 0x265985);
            _torsoRenderer = torso.GetComponent<Renderer>();
            MaterialFactory.CreateBox(transform, "Backpack", new Vector3(0f, 1.02f, -0.20f), new Vector3(0.36f, 0.44f, 0.16f), 0x9F3F1D);
            MaterialFactory.CreateBox(transform, "PackPocket", new Vector3(0f, 0.94f, -0.29f), new Vector3(0.26f, 0.20f, 0.05f), 0xD99B26);

            // Arms
            GameObject armLGo = new GameObject("ArmL");
            armLGo.transform.SetParent(transform, false);
            armLGo.transform.localPosition = new Vector3(-0.31f, 1.24f, 0f);
            GameObject armMeshL = MaterialFactory.CreateBox(armLGo.transform, "SleeveL", new Vector3(0f, -0.24f, 0f), new Vector3(0.13f, 0.52f, 0.15f), 0x265985);
            _armLRenderer = armMeshL.GetComponent<Renderer>();
            MaterialFactory.CreateBox(armLGo.transform, "HandL", new Vector3(0f, -0.50f, 0f), new Vector3(0.12f, 0.12f, 0.13f), 0xD9A37D);
            _armL = armLGo.transform;

            GameObject armRGo = new GameObject("ArmR");
            armRGo.transform.SetParent(transform, false);
            armRGo.transform.localPosition = new Vector3(0.31f, 1.24f, 0f);
            GameObject armMeshR = MaterialFactory.CreateBox(armRGo.transform, "SleeveR", new Vector3(0f, -0.24f, 0f), new Vector3(0.13f, 0.52f, 0.15f), 0x265985);
            _armRRenderer = armMeshR.GetComponent<Renderer>();
            MaterialFactory.CreateBox(armRGo.transform, "HandR", new Vector3(0f, -0.50f, 0f), new Vector3(0.12f, 0.12f, 0.13f), 0xD9A37D);
            _armR = armRGo.transform;

            // Head & Eyes
            MaterialFactory.CreateBox(transform, "Head", new Vector3(0f, 1.50f, 0f), new Vector3(0.33f, 0.33f, 0.33f), 0xD9A37D);
            MaterialFactory.CreateBox(transform, "EyeL", new Vector3(-0.075f, 1.52f, 0.17f), new Vector3(0.045f, 0.045f, 0.02f), 0x16110E);
            MaterialFactory.CreateBox(transform, "EyeR", new Vector3(0.075f, 1.52f, 0.17f), new Vector3(0.045f, 0.045f, 0.02f), 0x16110E);

            _hairMesh = MaterialFactory.CreateBox(transform, "Hair", new Vector3(0f, 1.68f, 0f), new Vector3(0.36f, 0.13f, 0.36f), 0x221712);
            _hijabCap = MaterialFactory.CreateBox(transform, "Hijab", new Vector3(0f, 1.51f, -0.02f), new Vector3(0.37f, 0.36f, 0.35f), 0xF4E6CF);

            // Held cardboard box
            _heldBox = new GameObject("HeldBox");
            _heldBox.transform.SetParent(transform, false);
            _heldBox.transform.localPosition = new Vector3(0f, 1.05f, 0.42f);
            MaterialFactory.CreateBox(_heldBox.transform, "Carton", Vector3.zero, new Vector3(0.42f, 0.34f, 0.42f), 0xC79256);
            MaterialFactory.CreateBox(_heldBox.transform, "Tape", new Vector3(0f, 0.175f, 0f), new Vector3(0.43f, 0.03f, 0.10f), 0xEBD4A7);
            _heldBox.SetActive(false);

            SetHonorific(honorific);
        }

        public void SetHonorific(Honorific honorific)
        {
            bool isMbak = honorific == Honorific.Mbak;
            Material shirtMat = MaterialFactory.GetLit(isMbak ? 0x2B7A78 : 0x265985);
            if (_torsoRenderer != null) _torsoRenderer.sharedMaterial = shirtMat;
            if (_armLRenderer != null) _armLRenderer.sharedMaterial = shirtMat;
            if (_armRRenderer != null) _armRRenderer.sharedMaterial = shirtMat;
            if (_hairMesh != null) _hairMesh.SetActive(!isMbak);
            if (_hijabCap != null) _hijabCap.SetActive(isMbak);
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

            Animate(dt, isMoving, carrying);
            return isMoving;
        }

        private void Animate(float dt, bool isMoving, bool carrying)
        {
            if (_heldBox != null) _heldBox.SetActive(carrying);
            if (_hipL == null || _hipR == null || _armL == null || _armR == null) return;

            if (isMoving)
            {
                _walkPhase += dt * 10.5f;
                float swingDeg = Mathf.Sin(_walkPhase) * 35f;
                _hipL.localRotation = Quaternion.Euler(swingDeg, 0f, 0f);
                _hipR.localRotation = Quaternion.Euler(-swingDeg, 0f, 0f);
                if (carrying)
                {
                    _armL.localRotation = Quaternion.Euler(-66f, 0f, 0f);
                    _armR.localRotation = Quaternion.Euler(-66f, 0f, 0f);
                }
                else
                {
                    _armL.localRotation = Quaternion.Euler(-swingDeg * 0.8f, 0f, 0f);
                    _armR.localRotation = Quaternion.Euler(swingDeg * 0.8f, 0f, 0f);
                }
            }
            else
            {
                _hipL.localRotation = Quaternion.Slerp(_hipL.localRotation, Quaternion.identity, Mathf.Clamp01(dt * 12f));
                _hipR.localRotation = Quaternion.Slerp(_hipR.localRotation, Quaternion.identity, Mathf.Clamp01(dt * 12f));
                Quaternion armTarget = carrying ? Quaternion.Euler(-66f, 0f, 0f) : Quaternion.identity;
                _armL.localRotation = Quaternion.Slerp(_armL.localRotation, armTarget, Mathf.Clamp01(dt * 12f));
                _armR.localRotation = Quaternion.Slerp(_armR.localRotation, armTarget, Mathf.Clamp01(dt * 12f));
            }
        }
    }
}

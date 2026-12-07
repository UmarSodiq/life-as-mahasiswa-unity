using System;
using UnityEngine;

namespace LifeAsMahasiswa.World
{
    /// <summary>
    /// Smooth procedural humanoid skeletal animation for Quaternius modular_men / modular_women rigs.
    /// Automatically relaxes T-pose arms into a natural idle posture and drives walk, idle breathing,
    /// and box-carrying poses in character-root space regardless of bone roll.
    /// </summary>
    public class HumanoidRigAnimator : MonoBehaviour
    {
        private Transform _charRoot;
        private Transform _hips;
        private Transform _torso;
        private Transform _head;
        private Transform _upperArmL;
        private Transform _lowerArmL;
        private Transform _upperArmR;
        private Transform _lowerArmR;
        private Transform _upperLegL;
        private Transform _lowerLegL;
        private Transform _upperLegR;
        private Transform _lowerLegR;

        private Vector3 _hipsRestPos;
        private Quaternion _hipsRestRot;
        private Quaternion _torsoRestRot;
        private Quaternion _headRestRot;
        private Quaternion _upperArmLRestRot;
        private Quaternion _lowerArmLRestRot;
        private Quaternion _upperArmRRestRot;
        private Quaternion _lowerArmRRestRot;
        private Quaternion _upperLegLRestRot;
        private Quaternion _lowerLegLRestRot;
        private Quaternion _upperLegRRestRot;
        private Quaternion _lowerLegRRestRot;

        private Vector3 _relaxAxisL = Vector3.forward;
        private float _relaxDegL;
        private Vector3 _relaxAxisR = Vector3.back;
        private float _relaxDegR;

        private bool _initialized;
        private float _walkCycle;
        private float _idleCycle;
        private float _moveBlend;

        public void Initialize(Transform characterRoot)
        {
            _charRoot = characterRoot != null ? characterRoot : transform;

            _hips = FindBone(_charRoot, "Hips");
            _torso = FindBone(_charRoot, "Torso") ?? FindBone(_charRoot, "Chest") ?? FindBone(_charRoot, "Abdomen");
            _head = FindBone(_charRoot, "Head");

            _upperArmL = FindBone(_charRoot, "UpperArm.L");
            _lowerArmL = FindBone(_charRoot, "LowerArm.L");
            _upperArmR = FindBone(_charRoot, "UpperArm.R");
            _lowerArmR = FindBone(_charRoot, "LowerArm.R");

            _upperLegL = FindBone(_charRoot, "UpperLeg.L");
            _lowerLegL = FindBone(_charRoot, "LowerLeg.L");
            _upperLegR = FindBone(_charRoot, "UpperLeg.R");
            _lowerLegR = FindBone(_charRoot, "LowerLeg.R");

            if (_hips != null)
            {
                _hipsRestPos = _hips.localPosition;
                _hipsRestRot = _hips.localRotation;
            }
            if (_torso != null) _torsoRestRot = _torso.localRotation;
            if (_head != null) _headRestRot = _head.localRotation;
            if (_upperArmL != null) _upperArmLRestRot = _upperArmL.localRotation;
            if (_lowerArmL != null) _lowerArmLRestRot = _lowerArmL.localRotation;
            if (_upperArmR != null) _upperArmRRestRot = _upperArmR.localRotation;
            if (_lowerArmR != null) _lowerArmRRestRot = _lowerArmR.localRotation;
            if (_upperLegL != null) _upperLegLRestRot = _upperLegL.localRotation;
            if (_lowerLegL != null) _lowerLegLRestRot = _lowerLegL.localRotation;
            if (_upperLegR != null) _upperLegRRestRot = _upperLegR.localRotation;
            if (_lowerLegR != null) _lowerLegRRestRot = _lowerLegR.localRotation;

            ComputeArmRelax(_upperArmL, _lowerArmL, out _relaxAxisL, out _relaxDegL);
            ComputeArmRelax(_upperArmR, _lowerArmR, out _relaxAxisR, out _relaxDegR);

            _initialized = _hips != null || _upperArmL != null || _upperLegL != null;
            if (_initialized)
            {
                ApplyPose(0f, false, false, 0f);
            }
        }

        private void ComputeArmRelax(Transform upper, Transform lower, out Vector3 axisCharSpace, out float angleDeg)
        {
            axisCharSpace = Vector3.forward;
            angleDeg = 0f;
            if (upper == null || lower == null || _charRoot == null) return;

            Vector3 dirWorld = lower.position - upper.position;
            if (dirWorld.sqrMagnitude < 0.00001f) return;

            Vector3 dirChar = _charRoot.InverseTransformDirection(dirWorld).normalized;
            float currentAngleFromDown = Vector3.Angle(dirChar, Vector3.down);
            if (currentAngleFromDown > 22f)
            {
                Vector3 cross = Vector3.Cross(dirChar, Vector3.down);
                if (cross.sqrMagnitude > 0.0001f)
                {
                    axisCharSpace = cross.normalized;
                    angleDeg = Mathf.Clamp(currentAngleFromDown - 16f, 0f, 76f);
                }
            }
        }

        public void ApplyPose(float dt, bool isMoving, bool isCarrying, float phaseOffset)
        {
            if (!_initialized || _charRoot == null) return;

            _idleCycle += dt * 2.1f;
            float targetBlend = isMoving ? 1f : 0f;
            _moveBlend = Mathf.Lerp(_moveBlend, targetBlend, Mathf.Clamp01(dt * 12f));
            if (isMoving) _walkCycle += dt * 9.8f;

            float sWalk = Mathf.Sin(_walkCycle);
            float cWalk = Mathf.Cos(_walkCycle);
            float breath = Mathf.Sin(_idleCycle + phaseOffset);

            // Hips subtle twist + bounce
            if (_hips != null)
            {
                float bounce = Mathf.Abs(sWalk) * 0.032f * _moveBlend;
                _hips.localPosition = _hipsRestPos + new Vector3(0f, bounce, 0f);
                ApplyCharRot(_hips, _hipsRestRot, Vector3.up, sWalk * 5.5f * _moveBlend);
            }

            // Torso breathing & subtle forward lean while walking
            if (_torso != null)
            {
                float lean = 4.5f * _moveBlend + breath * 1.6f;
                ApplyCharRot(_torso, _torsoRestRot, Vector3.right, lean);
            }

            // Head gentle look/nod
            if (_head != null)
            {
                float headYaw = Mathf.Sin(_idleCycle * 0.55f + phaseOffset) * 7.5f * (1f - _moveBlend * 0.7f);
                float headPitch = breath * 1.5f;
                Quaternion qYaw = CharSpaceDelta(_head, Vector3.up, headYaw);
                Quaternion qPitch = CharSpaceDelta(_head, Vector3.right, headPitch);
                _head.localRotation = qYaw * qPitch * _headRestRot;
            }

            // Legs: downward limbs swing FORWARD with NEGATIVE angle around character right (+X)
            float legSwing = sWalk * 24f * _moveBlend;
            float kneeL = Mathf.Max(0f, -cWalk) * 26f * _moveBlend;
            float kneeR = Mathf.Max(0f, cWalk) * 26f * _moveBlend;

            if (_upperLegL != null) ApplyCharRot(_upperLegL, _upperLegLRestRot, Vector3.right, -legSwing);
            if (_lowerLegL != null) ApplyCharRot(_lowerLegL, _lowerLegLRestRot, Vector3.right, kneeL);
            if (_upperLegR != null) ApplyCharRot(_upperLegR, _upperLegRRestRot, Vector3.right, legSwing);
            if (_lowerLegR != null) ApplyCharRot(_lowerLegR, _lowerLegRRestRot, Vector3.right, kneeR);

            // Arms: smoothly swing while walking or lift forward when carrying a furniture box
            if (_upperArmL != null)
            {
                Quaternion qRelax = CharSpaceDelta(_upperArmL, _relaxAxisL, _relaxDegL);
                float pitchL = isCarrying ? -46f : (legSwing * 0.65f + breath * 1.8f);
                Quaternion qSwing = CharSpaceDelta(_upperArmL, Vector3.right, pitchL);
                _upperArmL.localRotation = qSwing * qRelax * _upperArmLRestRot;
            }
            if (_lowerArmL != null)
            {
                float elbowL = isCarrying ? -32f : (-6f - Mathf.Max(0f, -sWalk) * 10f * _moveBlend);
                ApplyCharRot(_lowerArmL, _lowerArmLRestRot, Vector3.right, elbowL);
            }

            if (_upperArmR != null)
            {
                Quaternion qRelax = CharSpaceDelta(_upperArmR, _relaxAxisR, _relaxDegR);
                float pitchR = isCarrying ? -46f : (-legSwing * 0.65f - breath * 1.8f);
                Quaternion qSwing = CharSpaceDelta(_upperArmR, Vector3.right, pitchR);
                _upperArmR.localRotation = qSwing * qRelax * _upperArmRRestRot;
            }
            if (_lowerArmR != null)
            {
                float elbowR = isCarrying ? -32f : (-6f - Mathf.Max(0f, sWalk) * 10f * _moveBlend);
                ApplyCharRot(_lowerArmR, _lowerArmRRestRot, Vector3.right, elbowR);
            }
        }

        private Quaternion CharSpaceDelta(Transform bone, Vector3 charAxis, float angleDeg)
        {
            if (bone == null || bone.parent == null || Mathf.Abs(angleDeg) < 0.001f)
            {
                return Quaternion.identity;
            }
            Vector3 worldAxis = _charRoot.TransformDirection(charAxis);
            Vector3 parentLocalAxis = bone.parent.InverseTransformDirection(worldAxis);
            if (parentLocalAxis.sqrMagnitude < 0.00001f) return Quaternion.identity;
            return Quaternion.AngleAxis(angleDeg, parentLocalAxis.normalized);
        }

        private void ApplyCharRot(Transform bone, Quaternion restRot, Vector3 charAxis, float angleDeg)
        {
            bone.localRotation = CharSpaceDelta(bone, charAxis, angleDeg) * restRot;
        }

        private static Transform FindBone(Transform root, string exactName)
        {
            if (root == null) return null;
            if (string.Equals(root.name, exactName, StringComparison.OrdinalIgnoreCase)) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindBone(root.GetChild(i), exactName);
                if (found != null) return found;
            }
            return null;
        }
    }
}

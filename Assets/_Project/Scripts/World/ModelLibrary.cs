using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LifeAsMahasiswa.World
{
    public static class ModelLibrary
    {
        private static readonly Dictionary<string, GameObject> _prefabCache = new Dictionary<string, GameObject>();

        public static GameObject LoadPrefab(string resourceSubPath)
        {
            if (string.IsNullOrEmpty(resourceSubPath)) return null;
            if (_prefabCache.TryGetValue(resourceSubPath, out GameObject cached)) return cached;

            GameObject prefab = Resources.Load<GameObject>("Models/" + resourceSubPath);
            _prefabCache[resourceSubPath] = prefab;
            return prefab;
        }

        public static GameObject InstantiateFitted(
            string resourceSubPath,
            Transform parent,
            Vector3 targetSize,
            float rotYDeg = 0f,
            bool uniformScale = true)
        {
            GameObject prefab = LoadPrefab(resourceSubPath);
            if (prefab == null) return null;

            GameObject holder = new GameObject("M_" + resourceSubPath.Replace("/", "_"));
            holder.transform.SetParent(parent, false);
            holder.transform.localPosition = Vector3.zero;
            holder.transform.localRotation = Quaternion.Euler(0f, rotYDeg, 0f);

            GameObject inst = UnityEngine.Object.Instantiate(prefab, holder.transform, false);
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.identity;
            inst.transform.localScale = Vector3.one;

            Renderer[] renderers = inst.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length > 0)
            {
                Bounds b = renderers[0].bounds;
                for (int i = 0; i < renderers.Length; i++)
                {
                    Renderer r = renderers[i];
                    r.shadowCastingMode = ShadowCastingMode.On;
                    r.receiveShadows = true;
                    b.Encapsulate(r.bounds);
                }

                Vector3 sz = b.size;
                float sx = sz.x > 0.001f ? targetSize.x / sz.x : 1f;
                float sy = sz.y > 0.001f ? targetSize.y / sz.y : 1f;
                float szScale = sz.z > 0.001f ? targetSize.z / sz.z : 1f;

                if (uniformScale)
                {
                    float s = Mathf.Min(sx, Mathf.Min(sy, szScale));
                    inst.transform.localScale = new Vector3(s, s, s);
                }
                else
                {
                    inst.transform.localScale = new Vector3(sx, sy, szScale);
                }

                // Recompute bounds after scaling and anchor bottom-center to holder origin (0,0,0)
                Bounds nb = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++) nb.Encapsulate(renderers[i].bounds);

                Vector3 worldDelta = holder.transform.position - new Vector3(nb.center.x, nb.min.y, nb.center.z);
                inst.transform.position += worldDelta;
            }

            return holder;
        }

        public static void PlayCharacterClip(Animation anim, string preferredContains, bool loop = true)
        {
            if (anim == null) return;
            AnimationClip chosen = null;

            foreach (AnimationState st in anim)
            {
                if (st.clip == null) continue;
                if (st.name.IndexOf(preferredContains, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    chosen = st.clip;
                    break;
                }
            }

            if (chosen == null)
            {
                foreach (AnimationState st in anim)
                {
                    if (st.clip != null)
                    {
                        chosen = st.clip;
                        break;
                    }
                }
            }

            if (chosen != null)
            {
                chosen.wrapMode = loop ? WrapMode.Loop : WrapMode.Once;
                if (anim.clip != chosen || !anim.isPlaying)
                {
                    anim.clip = chosen;
                    anim.CrossFade(chosen.name, 0.14f);
                }
            }
        }
    }
}

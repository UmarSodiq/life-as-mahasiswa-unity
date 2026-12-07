using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LifeAsMahasiswa.World
{
    public static class ModelLibrary
    {
        private static bool _registryLoaded;
        private static readonly Dictionary<string, GameObject> _prefabCache = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);

        private static void EnsureRegistryLoaded()
        {
            if (_registryLoaded) return;
            _registryLoaded = true;

            ModelRegistry reg = Resources.Load<ModelRegistry>("ModelRegistry");
            if (reg != null && reg.entries != null)
            {
                for (int i = 0; i < reg.entries.Count; i++)
                {
                    ModelRegistryEntry e = reg.entries[i];
                    if (!string.IsNullOrEmpty(e.key) && e.prefab != null)
                    {
                        string norm = e.key.Replace('\\', '/');
                        _prefabCache[norm] = e.prefab;
                    }
                }
                Debug.Log("[ModelLibrary] Loaded ModelRegistry with " + _prefabCache.Count + " baked 3D prefabs.");
            }
            else
            {
                Debug.LogWarning("[ModelLibrary] ModelRegistry not found in Resources!");
            }
        }

        public static GameObject LoadPrefab(string resourceSubPath)
        {
            if (string.IsNullOrEmpty(resourceSubPath)) return null;
            EnsureRegistryLoaded();

            string norm = resourceSubPath.Replace('\\', '/');
            if (_prefabCache.TryGetValue(norm, out GameObject cached)) return cached;

            GameObject fallback = Resources.Load<GameObject>("Models/" + norm);
            if (fallback != null) _prefabCache[norm] = fallback;
            return fallback;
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
            holder.transform.localRotation = Quaternion.identity;
            holder.transform.localScale = Vector3.one;

            // Temporarily detach to world origin with zero rotation for exact axis-aligned bounds measurement
            Transform savedParent = holder.transform.parent;
            holder.transform.SetParent(null, false);
            holder.transform.position = Vector3.zero;
            holder.transform.rotation = Quaternion.identity;

            GameObject inst = UnityEngine.Object.Instantiate(prefab, holder.transform, false);
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.identity;
            inst.transform.localScale = Vector3.one;

            Renderer[] renderers = inst.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length > 0)
            {
                bool hasBounds = false;
                Bounds b = new Bounds(Vector3.zero, Vector3.zero);
                for (int i = 0; i < renderers.Length; i++)
                {
                    Renderer r = renderers[i];
                    r.shadowCastingMode = ShadowCastingMode.On;
                    r.receiveShadows = true;
                    if (r is SkinnedMeshRenderer smr)
                    {
                        smr.updateWhenOffscreen = true;
                    }
                    if (!hasBounds)
                    {
                        b = r.bounds;
                        hasBounds = true;
                    }
                    else
                    {
                        b.Encapsulate(r.bounds);
                    }
                }

                Vector3 sz = b.size;
                float sx = sz.x > 0.0005f ? targetSize.x / sz.x : 1f;
                float sy = sz.y > 0.0005f ? targetSize.y / sz.y : 1f;
                float szScale = sz.z > 0.0005f ? targetSize.z / sz.z : 1f;

                if (uniformScale)
                {
                    float s = Mathf.Min(sx, Mathf.Min(sy, szScale));
                    inst.transform.localScale = new Vector3(s, s, s);
                }
                else
                {
                    inst.transform.localScale = new Vector3(sx, sy, szScale);
                }

                // Recompute bounds in world space at origin and anchor bottom-center to (0,0,0)
                Bounds nb = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++) nb.Encapsulate(renderers[i].bounds);

                Vector3 delta = new Vector3(-nb.center.x, -nb.min.y, -nb.center.z);
                inst.transform.position += delta;
            }

            // Re-attach cleanly to target parent and apply desired Y rotation
            holder.transform.SetParent(savedParent, false);
            holder.transform.localPosition = Vector3.zero;
            holder.transform.localRotation = Quaternion.Euler(0f, rotYDeg, 0f);
            holder.transform.localScale = Vector3.one;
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

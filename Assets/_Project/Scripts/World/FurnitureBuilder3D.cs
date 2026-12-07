using UnityEngine;
using LifeAsMahasiswa.Data;
using LifeAsMahasiswa.Gameplay;

namespace LifeAsMahasiswa.World
{
    public class FanSpinner : MonoBehaviour
    {
        public bool Active = true;
        private void Update()
        {
            if (Active)
            {
                transform.Rotate(0f, 0f, 520f * Time.deltaTime, Space.Self);
            }
        }
    }

    public static class FurnitureBuilder3D
    {
        public static GameObject BuildFurniture(FurnitureId itemId, string uid, out FanSpinner fanSpinner)
        {
            fanSpinner = null;
            FurnitureSpec spec = GameCatalog.GetFurnitureSpec(itemId);
            GameObject root = new GameObject("Furn_" + itemId + "_" + uid);

            GameObject pad = MaterialFactory.CreateCylinder(root.transform, "Pad", new Vector3(0f, 0.005f, 0f), new Vector3(spec.width * 0.92f, 0.008f, spec.depth * 0.92f), 0x000000, 0.1f, true, 0.15f);
            pad.name = "ShadowPad";

            switch (itemId)
            {
                case FurnitureId.Tikar:
                    if (ModelLibrary.InstantiateFitted("Furniture/rug", root.transform, new Vector3(spec.width, 0.06f, spec.depth), 0f, false) == null)
                    {
                        MaterialFactory.CreateBox(root.transform, "Mat", new Vector3(0f, 0.025f, 0f), new Vector3(spec.width, 0.04f, spec.depth), 0x3B8A5A);
                    }
                    GameObject pil = ModelLibrary.InstantiateFitted("Furniture/pillow", root.transform, new Vector3(0.46f, 0.14f, 0.30f), 90f, true);
                    if (pil != null) pil.transform.localPosition = new Vector3(-spec.width * 0.32f, 0.03f, 0f);
                    break;

                case FurnitureId.KasurBusa:
                    if (ModelLibrary.InstantiateFitted("Furniture/bed-single", root.transform, new Vector3(spec.width, 0.78f, spec.depth), 90f, false) == null)
                    {
                        MaterialFactory.CreateBox(root.transform, "Mattress", new Vector3(0f, 0.2f, 0f), new Vector3(spec.width, 0.32f, spec.depth), 0xF4EFE6);
                    }
                    break;

                case FurnitureId.MejaLipat:
                    if (ModelLibrary.InstantiateFitted("Furniture/table-coffee", root.transform, new Vector3(spec.width, 0.40f, spec.depth), 0f, true) == null)
                    {
                        MaterialFactory.CreateBox(root.transform, "Top", new Vector3(0f, 0.33f, 0f), new Vector3(spec.width, 0.05f, spec.depth), 0xA8683A);
                    }
                    GameObject bk = ModelLibrary.InstantiateFitted("Furniture/books", root.transform, new Vector3(0.30f, 0.16f, 0.26f), 20f, true);
                    if (bk != null) bk.transform.localPosition = new Vector3(-0.12f, 0.37f, 0f);
                    break;

                case FurnitureId.MejaBelajar:
                    if (ModelLibrary.InstantiateFitted("Furniture/desk", root.transform, new Vector3(spec.width, 0.78f, spec.depth), 0f, true) == null)
                    {
                        MaterialFactory.CreateBox(root.transform, "Top", new Vector3(0f, 0.74f, 0f), new Vector3(spec.width, 0.06f, spec.depth), 0x8E5630);
                    }
                    GameObject ch = ModelLibrary.InstantiateFitted("Furniture/chair", root.transform, new Vector3(0.58f, 0.88f, 0.58f), 180f, true);
                    if (ch != null) ch.transform.localPosition = new Vector3(0f, 0f, 0.46f);
                    GameObject lap = ModelLibrary.InstantiateFitted("Furniture/laptop", root.transform, new Vector3(0.38f, 0.26f, 0.28f), 0f, true);
                    if (lap != null) lap.transform.localPosition = new Vector3(-0.10f, 0.75f, 0f);
                    GameObject dl = ModelLibrary.InstantiateFitted("Furniture/desk-lamp", root.transform, new Vector3(0.24f, 0.36f, 0.24f), -35f, true);
                    if (dl != null) dl.transform.localPosition = new Vector3(0.34f, 0.75f, -0.10f);
                    break;

                case FurnitureId.KipasAngin:
                    MaterialFactory.CreateCylinder(root.transform, "Base", new Vector3(0f, 0.03f, 0f), new Vector3(0.46f, 0.03f, 0.46f), 0x2F4156, 0.45f);
                    MaterialFactory.CreateCylinder(root.transform, "Pole", new Vector3(0f, 0.55f, 0f), new Vector3(0.06f, 0.50f, 0.06f), 0xC8D0D8, 0.6f);
                    MaterialFactory.CreateCylinder(root.transform, "Motor", new Vector3(0f, 1.06f, 0f), new Vector3(0.18f, 0.14f, 0.18f), 0x2B7A78, 0.4f);
                    GameObject blades = new GameObject("FanBlades");
                    blades.transform.SetParent(root.transform, false);
                    blades.transform.localPosition = new Vector3(0f, 1.06f, 0.13f);
                    for (int b = 0; b < 3; b++)
                    {
                        GameObject pivot = new GameObject("BladePivot_" + b);
                        pivot.transform.SetParent(blades.transform, false);
                        pivot.transform.localRotation = Quaternion.Euler(0f, 0f, b * 120f);
                        MaterialFactory.CreateBox(pivot.transform, "Blade", new Vector3(0f, 0.11f, 0f), new Vector3(0.08f, 0.20f, 0.015f), 0x8BE2DF, 0.5f);
                    }
                    fanSpinner = blades.AddComponent<FanSpinner>();
                    break;

                case FurnitureId.Lemari:
                    if (ModelLibrary.InstantiateFitted("Furniture/wardrobe", root.transform, new Vector3(spec.width, spec.height, spec.depth), 0f, true) == null)
                    {
                        MaterialFactory.CreateBox(root.transform, "Body", new Vector3(0f, spec.height * 0.5f, 0f), new Vector3(spec.width, spec.height, spec.depth), 0x7B563C);
                    }
                    break;

                case FurnitureId.Galon:
                    if (ModelLibrary.InstantiateFitted("Furniture/fridge-small", root.transform, new Vector3(0.48f, 0.68f, 0.48f), 0f, true) == null)
                    {
                        MaterialFactory.CreateBox(root.transform, "Stand", new Vector3(0f, 0.30f, 0f), new Vector3(0.42f, 0.58f, 0.42f), 0xF2F4F7);
                    }
                    MaterialFactory.CreateBox(root.transform, "Tap", new Vector3(0f, 0.52f, 0.24f), new Vector3(0.08f, 0.06f, 0.06f), 0x2A66C9);
                    MaterialFactory.CreateCylinder(root.transform, "Jug", new Vector3(0f, 0.86f, 0f), new Vector3(0.34f, 0.20f, 0.34f), 0x3BA6E6, 0.45f, true, 0.80f);
                    break;

                case FurnitureId.RiceCooker:
                    if (ModelLibrary.InstantiateFitted("Furniture/rice-cooker", root.transform, new Vector3(0.46f, 0.40f, 0.46f), 0f, true) == null)
                    {
                        MaterialFactory.CreateCylinder(root.transform, "Pot", new Vector3(0f, 0.15f, 0f), new Vector3(0.34f, 0.14f, 0.34f), 0xE63946, 0.45f);
                    }
                    break;
            }

            if (!string.IsNullOrEmpty(uid))
            {
                InteractableTarget target = root.AddComponent<InteractableTarget>();
                target.Meta = new InteractableMeta
                {
                    kind = InteractKind.PlacedFurniture,
                    label = spec.name,
                    subLabel = spec.shortEffect,
                    uid = uid,
                    furnitureId = itemId
                };
            }

            return root;
        }

        public static GameObject BuildDeliveryBox(DeliveryBox box)
        {
            FurnitureSpec spec = GameCatalog.GetFurnitureSpec(box.itemId);
            GameObject root = new GameObject("Box_" + box.uid);
            root.transform.localPosition = new Vector3(box.x, 0f, box.z);

            if (ModelLibrary.InstantiateFitted("Furniture/cardboard-box", root.transform, new Vector3(0.68f, 0.56f, 0.68f), 15f, true) == null)
            {
                MaterialFactory.CreateBox(root.transform, "Carton", new Vector3(0f, 0.26f, 0f), new Vector3(0.62f, 0.52f, 0.62f), 0xC79256);
            }
            MaterialFactory.CreateSignboard(root.transform, "Label", new Vector3(0f, 0.88f, 0f), 1.15f, 0.30f, spec.name, "Angkat ke Kamar", 0xFDF6E9, 0xD99B26, 0x9F3F1D);

            InteractableTarget target = root.AddComponent<InteractableTarget>();
            target.Meta = new InteractableMeta
            {
                kind = InteractKind.DeliveryBox,
                label = "Kardus: " + spec.name,
                subLabel = "Angkat Kardus ke Kamar",
                uid = box.uid,
                furnitureId = box.itemId
            };

            return root;
        }

        public static GameObject BuildGhost(FurnitureId itemId)
        {
            GameObject ghost = BuildFurniture(itemId, "", out _);
            SetGhostValid(ghost, true);
            return ghost;
        }

        public static void SetGhostValid(GameObject ghost, bool valid)
        {
            if (ghost == null) return;
            Material mat = MaterialFactory.GetTransparent(valid ? 0x39C468 : 0xE64545, 0.48f);
            Renderer[] renderers = ghost.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].sharedMaterial = mat;
            }
        }
    }
}

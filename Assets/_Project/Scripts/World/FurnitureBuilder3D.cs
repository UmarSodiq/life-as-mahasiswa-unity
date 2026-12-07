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

            // Subtle floor pad
            GameObject pad = MaterialFactory.CreateBox(root.transform, "Pad", new Vector3(0f, 0.005f, 0f), new Vector3(spec.width * 1.02f, 0.01f, spec.depth * 1.02f), 0x2A231E, 0.1f);
            Renderer pr = pad.GetComponent<Renderer>();
            if (pr != null) pr.sharedMaterial = MaterialFactory.GetTransparent(0x000000, 0.16f);

            switch (itemId)
            {
                case FurnitureId.Tikar:
                    MaterialFactory.CreateBox(root.transform, "Mat", new Vector3(0f, 0.025f, 0f), new Vector3(spec.width, 0.04f, spec.depth), 0x3B8A5A);
                    MaterialFactory.CreateBox(root.transform, "Stripe", new Vector3(0f, 0.028f, 0f), new Vector3(spec.width * 0.85f, 0.045f, 0.14f), 0xD8A848);
                    MaterialFactory.CreateBox(root.transform, "Pillow", new Vector3(-spec.width * 0.5f + 0.3f, 0.08f, 0f), new Vector3(0.45f, 0.09f, 0.28f), 0xFAF5EB);
                    break;

                case FurnitureId.KasurBusa:
                    MaterialFactory.CreateBox(root.transform, "Frame", new Vector3(0f, 0.06f, 0f), new Vector3(spec.width, 0.12f, spec.depth), 0x7C4E2D);
                    MaterialFactory.CreateBox(root.transform, "Mattress", new Vector3(0f, 0.22f, 0f), new Vector3(spec.width - 0.06f, 0.22f, spec.depth - 0.06f), 0xF4EFE6);
                    MaterialFactory.CreateBox(root.transform, "Blanket", new Vector3(spec.width * 0.2f, 0.23f, 0f), new Vector3(spec.width * 0.56f, 0.23f, spec.depth - 0.04f), 0x2B7A78);
                    MaterialFactory.CreateBox(root.transform, "Pillow", new Vector3(-spec.width * 0.5f + 0.28f, 0.36f, 0f), new Vector3(0.36f, 0.10f, 0.52f), 0xFFFFFF);
                    break;

                case FurnitureId.MejaLipat:
                    MaterialFactory.CreateBox(root.transform, "Top", new Vector3(0f, 0.33f, 0f), new Vector3(spec.width, 0.05f, spec.depth), 0xA8683A);
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sz = -1; sz <= 1; sz += 2)
                        {
                            MaterialFactory.CreateBox(
                                root.transform, "Leg",
                                new Vector3(sx * (spec.width * 0.5f - 0.08f), 0.155f, sz * (spec.depth * 0.5f - 0.07f)),
                                new Vector3(0.05f, 0.31f, 0.05f), 0x4B4B52);
                        }
                    }
                    MaterialFactory.CreateBox(root.transform, "Book", new Vector3(-0.12f, 0.37f, 0.02f), new Vector3(0.24f, 0.03f, 0.18f), 0x2F6CB0);
                    break;

                case FurnitureId.MejaBelajar:
                    MaterialFactory.CreateBox(root.transform, "Top", new Vector3(0f, 0.74f, 0f), new Vector3(spec.width, 0.06f, spec.depth), 0x8E5630);
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sz = -1; sz <= 1; sz += 2)
                        {
                            MaterialFactory.CreateBox(
                                root.transform, "Leg",
                                new Vector3(sx * (spec.width * 0.5f - 0.07f), 0.36f, sz * (spec.depth * 0.5f - 0.07f)),
                                new Vector3(0.06f, 0.72f, 0.06f), 0x5C361C);
                        }
                    }
                    MaterialFactory.CreateBox(root.transform, "LaptopBase", new Vector3(-0.1f, 0.78f, 0f), new Vector3(0.34f, 0.02f, 0.24f), 0x333740);
                    GameObject lid = MaterialFactory.CreateBox(root.transform, "LaptopLid", new Vector3(-0.1f, 0.89f, -0.11f), new Vector3(0.34f, 0.22f, 0.02f), 0x262A33);
                    lid.transform.localRotation = Quaternion.Euler(-10f, 0f, 0f);
                    MaterialFactory.CreateBox(root.transform, "ChairSeat", new Vector3(0f, 0.44f, 0.42f), new Vector3(0.42f, 0.05f, 0.4f), 0xC85A32);
                    MaterialFactory.CreateBox(root.transform, "ChairBack", new Vector3(0f, 0.65f, 0.60f), new Vector3(0.42f, 0.42f, 0.05f), 0xC85A32);
                    break;

                case FurnitureId.KipasAngin:
                    MaterialFactory.CreateCylinder(root.transform, "Base", new Vector3(0f, 0.03f, 0f), new Vector3(0.46f, 0.03f, 0.46f), 0x34495E);
                    MaterialFactory.CreateCylinder(root.transform, "Pole", new Vector3(0f, 0.55f, 0f), new Vector3(0.07f, 0.50f, 0.07f), 0xD0D5DD);
                    MaterialFactory.CreateBox(root.transform, "Motor", new Vector3(0f, 1.06f, 0f), new Vector3(0.14f, 0.16f, 0.20f), 0x2B7A78);
                    GameObject blades = new GameObject("FanBlades");
                    blades.transform.SetParent(root.transform, false);
                    blades.transform.localPosition = new Vector3(0f, 1.06f, 0.12f);
                    for (int b = 0; b < 3; b++)
                    {
                        GameObject pivot = new GameObject("BladePivot_" + b);
                        pivot.transform.SetParent(blades.transform, false);
                        pivot.transform.localRotation = Quaternion.Euler(0f, 0f, b * 120f);
                        MaterialFactory.CreateBox(pivot.transform, "Blade", new Vector3(0f, 0.10f, 0f), new Vector3(0.08f, 0.19f, 0.015f), 0x8BE2DF);
                    }
                    fanSpinner = blades.AddComponent<FanSpinner>();
                    break;

                case FurnitureId.Lemari:
                    MaterialFactory.CreateBox(root.transform, "Body", new Vector3(0f, spec.height * 0.5f, 0f), new Vector3(spec.width, spec.height, spec.depth), 0x7B563C);
                    MaterialFactory.CreateBox(root.transform, "DoorL", new Vector3(-spec.width * 0.25f, spec.height * 0.5f, spec.depth * 0.5f + 0.01f), new Vector3(spec.width * 0.5f - 0.04f, spec.height - 0.1f, 0.03f), 0x9B6E4D);
                    MaterialFactory.CreateBox(root.transform, "DoorR", new Vector3(spec.width * 0.25f, spec.height * 0.5f, spec.depth * 0.5f + 0.01f), new Vector3(spec.width * 0.5f - 0.04f, spec.height - 0.1f, 0.03f), 0x9B6E4D);
                    break;

                case FurnitureId.Galon:
                    MaterialFactory.CreateBox(root.transform, "Stand", new Vector3(0f, 0.27f, 0f), new Vector3(0.4f, 0.54f, 0.4f), 0xF2F4F7);
                    MaterialFactory.CreateBox(root.transform, "Tap", new Vector3(0f, 0.46f, 0.22f), new Vector3(0.08f, 0.06f, 0.06f), 0x2A66C9);
                    MaterialFactory.CreateCylinder(root.transform, "Jug", new Vector3(0f, 0.75f, 0f), new Vector3(0.32f, 0.21f, 0.32f), 0x3BA6E6, 0.4f, true, 0.8f);
                    break;

                case FurnitureId.RiceCooker:
                    MaterialFactory.CreateCylinder(root.transform, "Pot", new Vector3(0f, 0.13f, 0f), new Vector3(0.34f, 0.125f, 0.34f), 0xE63946, 0.45f);
                    MaterialFactory.CreateCylinder(root.transform, "Lid", new Vector3(0f, 0.28f, 0f), new Vector3(0.33f, 0.03f, 0.33f), 0xF4F4F6, 0.45f);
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

            MaterialFactory.CreateBox(root.transform, "Carton", new Vector3(0f, 0.26f, 0f), new Vector3(0.62f, 0.52f, 0.62f), 0xC79256);
            MaterialFactory.CreateBox(root.transform, "Tape", new Vector3(0f, 0.525f, 0f), new Vector3(0.63f, 0.04f, 0.14f), 0xEBD4A7);
            MaterialFactory.CreateSignboard(root.transform, "Label", new Vector3(0f, 0.82f, 0f), 1.05f, 0.28f, spec.name, "Angkat ke Kamar", 0xFDF6E9, 0xD99B26, 0x9F3F1D);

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
            Renderer[] renderers = ghost.GetComponentsInChildren<Renderer>();
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].sharedMaterial = mat;
            }
        }
    }
}

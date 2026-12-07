using System.Collections.Generic;
using UnityEngine;
using LifeAsMahasiswa.Data;
using LifeAsMahasiswa.Gameplay;

namespace LifeAsMahasiswa.World
{
    public struct AABB2D
    {
        public float minX;
        public float maxX;
        public float minZ;
        public float maxZ;
    }

    public class NpcVisualHandle
    {
        public GameObject root;
        public GameObject nameplate;
        public Animation anim;
        public float phase;
    }

    public class WorldBuilder3D
    {
        public readonly GameObject Root = new GameObject("WorldRoot");
        private readonly GameObject _neighborhoodRoot = new GameObject("NeighborhoodJogja");
        private readonly GameObject _campusRoot = new GameObject("CampusUNJ");

        private readonly List<AABB2D> _neighborhoodColliders = new List<AABB2D>();
        private readonly List<AABB2D> _campusColliders = new List<AABB2D>();
        private int _doorColliderIndex = -1;

        private readonly List<InteractableTarget> _neighborhoodInteractables = new List<InteractableTarget>();
        private readonly List<InteractableTarget> _campusInteractables = new List<InteractableTarget>();

        private readonly Transform _furnitureLayer;
        private readonly Transform _deliveryBoxLayer;
        private readonly List<FanSpinner> _fanSpinners = new List<FanSpinner>();

        private GameObject _kosDoorPivot;
        private GameObject _kosRoofGroup;
        private readonly List<GameObject> _kosCutawayWalls = new List<GameObject>();
        private GameObject _motorGroup;
        private GameObject _kosSignGroup;
        private Light _sunLight;
        private Light _roomPointLight;
        private readonly List<Light> _nightLights = new List<Light>();
        private readonly List<NpcVisualHandle> _npcs = new List<NpcVisualHandle>();
        private ParticleSystem _rainParticles;
        private Material _proceduralSkyMat;

        private readonly GameObject _targetRing;
        private readonly GameObject _walkMarker;

        private string _lastFurnitureHash = "";
        private string _lastBoxHash = "";
        private string _lastKosId = "";

        public WorldBuilder3D(Light sunLight)
        {
            _sunLight = sunLight;
            _neighborhoodRoot.transform.SetParent(Root.transform, false);
            _campusRoot.transform.SetParent(Root.transform, false);

            GameObject fLayer = new GameObject("FurnitureLayer");
            fLayer.transform.SetParent(_neighborhoodRoot.transform, false);
            _furnitureLayer = fLayer.transform;

            GameObject bLayer = new GameObject("DeliveryBoxLayer");
            bLayer.transform.SetParent(_neighborhoodRoot.transform, false);
            _deliveryBoxLayer = bLayer.transform;

            _targetRing = CreateFlatRing("TargetRing", 0.65f, 0xF4C542);
            _walkMarker = CreateFlatRing("WalkMarker", 0.34f, 0x2EC4B6);
            _targetRing.SetActive(false);
            _walkMarker.SetActive(false);

            SetupSkybox();
            BuildNeighborhood();
            BuildCampus();
            BuildRainSystem();

            _campusRoot.SetActive(false);
        }

        private void SetupSkybox()
        {
            Shader skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader != null)
            {
                _proceduralSkyMat = new Material(skyShader);
                if (_proceduralSkyMat.HasProperty("_SunSize")) _proceduralSkyMat.SetFloat("_SunSize", 0.04f);
                if (_proceduralSkyMat.HasProperty("_AtmosphereThickness")) _proceduralSkyMat.SetFloat("_AtmosphereThickness", 1.0f);
                if (_proceduralSkyMat.HasProperty("_Exposure")) _proceduralSkyMat.SetFloat("_Exposure", 1.15f);
                RenderSettings.skybox = _proceduralSkyMat;
            }
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        }

        private GameObject CreateFlatRing(string name, float radius, int hexColor)
        {
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = name;
            ring.transform.SetParent(Root.transform, false);
            ring.transform.localScale = new Vector3(radius * 2f, 0.015f, radius * 2f);
            Collider col = ring.GetComponent<Collider>();
            if (col != null) Object.Destroy(col);
            Renderer r = ring.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = MaterialFactory.GetTransparent(hexColor, 0.68f);
            return ring;
        }

        private int AddCollider(List<AABB2D> list, float cx, float cz, float w, float d)
        {
            list.Add(new AABB2D
            {
                minX = cx - w * 0.5f,
                maxX = cx + w * 0.5f,
                minZ = cz - d * 0.5f,
                maxZ = cz + d * 0.5f
            });
            return list.Count - 1;
        }

        private void RegisterInteractable(List<InteractableTarget> list, GameObject go, InteractableMeta meta)
        {
            InteractableTarget target = go.GetComponent<InteractableTarget>();
            if (target == null) target = go.AddComponent<InteractableTarget>();
            target.Meta = meta;
            list.Add(target);
        }

        private void MakeTree(Transform parent, float x, float z, float scale = 1f, bool large = true)
        {
            GameObject g = new GameObject("Tree");
            g.transform.SetParent(parent, false);
            g.transform.localPosition = new Vector3(x, 0f, z);
            string model = large ? "Props/tree-large" : "Props/tree-small";
            Vector3 target = large ? new Vector3(2.8f * scale, 4.2f * scale, 2.8f * scale) : new Vector3(2.0f * scale, 3.0f * scale, 2.0f * scale);
            if (ModelLibrary.InstantiateFitted(model, g.transform, target, (x * 37f) % 360f, true) == null)
            {
                MaterialFactory.CreateCylinder(g.transform, "Trunk", new Vector3(0f, 1.0f * scale, 0f), new Vector3(0.4f * scale, 1.0f * scale, 0.4f * scale), 0x6B4427);
                MaterialFactory.CreateBox(g.transform, "Crown1", new Vector3(0f, 2.5f * scale, 0f), new Vector3(1.8f * scale, 1.4f * scale, 1.8f * scale), 0x3B7A42);
            }
        }

        private void MakeStreetLamp(Transform parent, float x, float z)
        {
            GameObject g = new GameObject("StreetLamp");
            g.transform.SetParent(parent, false);
            g.transform.localPosition = new Vector3(x, 0f, z);
            if (ModelLibrary.InstantiateFitted("Props/light-curved", g.transform, new Vector3(1.1f, 3.9f, 1.1f), 180f, true) == null)
            {
                MaterialFactory.CreateCylinder(g.transform, "Post", new Vector3(0f, 1.9f, 0f), new Vector3(0.14f, 1.9f, 0.14f), 0x2D323B);
                MaterialFactory.CreateBox(g.transform, "Bulb", new Vector3(0f, 3.62f, 0.45f), new Vector3(0.24f, 0.24f, 0.24f), 0xFFDF8E);
            }

            GameObject ptGo = new GameObject("LampLight");
            ptGo.transform.SetParent(g.transform, false);
            ptGo.transform.localPosition = new Vector3(0f, 3.4f, 0.5f);
            Light lt = ptGo.AddComponent<Light>();
            lt.type = LightType.Point;
            lt.color = MaterialFactory.Hex(0xFFCF70);
            lt.range = 15f;
            lt.intensity = 0f;
            _nightLights.Add(lt);
        }

        private void BuildStoreBuilding(
            Transform parent,
            List<AABB2D> colliders,
            List<InteractableTarget> interactables,
            string modelPath,
            float x, float z, float w, float h, float d,
            string signImageName,
            InteractableMeta meta,
            bool addWarmindoSeating = false,
            bool addMarketProps = false)
        {
            GameObject g = new GameObject("Bldg_" + meta.kind);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = new Vector3(x, 0f, z);

            if (ModelLibrary.InstantiateFitted(modelPath, g.transform, new Vector3(w, h + 1.2f, d), 0f, false) == null)
            {
                MaterialFactory.CreateBox(g.transform, "Body", new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, d), 0xF0D6B3);
            }

            // Awning & crisp HD signboard
            ModelLibrary.InstantiateFitted("Props/detail-awning-wide", g.transform, new Vector3(w * 0.85f, 0.8f, 1.2f), 0f, true)
                ?.transform.SetLocalPositionAndRotation(new Vector3(0f, 2.35f, d * 0.5f + 0.45f), Quaternion.identity);

            MaterialFactory.CreateSignboardImage(g.transform, "Sign", new Vector3(0f, h + 0.2f, d * 0.5f + 0.14f), Mathf.Min(4.6f, w * 0.82f), 1.25f, signImageName);

            if (addMarketProps)
            {
                GameObject d1 = ModelLibrary.InstantiateFitted("Props/display-fruit", g.transform, new Vector3(1.1f, 0.9f, 0.7f), 0f, true);
                if (d1 != null) d1.transform.localPosition = new Vector3(-w * 0.28f, 0f, d * 0.5f + 0.55f);
                GameObject d2 = ModelLibrary.InstantiateFitted("Props/display-bread", g.transform, new Vector3(1.1f, 0.9f, 0.7f), 0f, true);
                if (d2 != null) d2.transform.localPosition = new Vector3(w * 0.28f, 0f, d * 0.5f + 0.55f);
            }

            if (addWarmindoSeating)
            {
                GameObject p1 = ModelLibrary.InstantiateFitted("Props/detail-parasol-a", g.transform, new Vector3(1.8f, 2.2f, 1.8f), 0f, true);
                if (p1 != null) p1.transform.localPosition = new Vector3(w * 0.34f, 0f, d * 0.5f + 1.15f);
                GameObject tbl = ModelLibrary.InstantiateFitted("Furniture/tableRound", g.transform, new Vector3(1.0f, 0.75f, 1.0f), 0f, true);
                if (tbl != null) tbl.transform.localPosition = new Vector3(w * 0.34f, 0f, d * 0.5f + 1.15f);
            }

            RegisterInteractable(interactables, g, meta);
            AddCollider(colliders, x, z, w, d + 0.35f);
        }

        private void BuildNpc(
            Transform parent,
            List<InteractableTarget> interactables,
            string modelPath,
            string npcName,
            string role,
            float x,
            float z,
            float rotYDeg,
            InteractableMeta meta)
        {
            GameObject g = new GameObject("NPC_" + npcName);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = new Vector3(x, 0f, z);
            g.transform.localRotation = Quaternion.Euler(0f, rotYDeg, 0f);

            MaterialFactory.CreateCylinder(g.transform, "Shadow", new Vector3(0f, 0.015f, 0f), new Vector3(0.68f, 0.01f, 0.68f), 0x000000, 0.1f, true, 0.25f);

            GameObject model = ModelLibrary.InstantiateFitted(modelPath, g.transform, new Vector3(0.95f, 1.70f, 0.95f), 0f, true);
            Animation anim = null;
            if (model != null)
            {
                anim = model.GetComponentInChildren<Animation>(true);
                ModelLibrary.PlayCharacterClip(anim, "idle", true);
            }
            else
            {
                MaterialFactory.CreateBox(g.transform, "Torso", new Vector3(0f, 0.95f, 0f), new Vector3(0.45f, 0.65f, 0.28f), 0x2B7A78);
                MaterialFactory.CreateBox(g.transform, "Head", new Vector3(0f, 1.48f, 0f), new Vector3(0.32f, 0.32f, 0.32f), 0xD8A47F);
            }

            GameObject plate = MaterialFactory.CreateSignboard(g.transform, "Plate", new Vector3(0f, 2.08f, 0f), 1.55f, 0.44f, npcName, role, 0x1F1712, 0xD99B26, 0xFDF6E9);

            RegisterInteractable(interactables, g, meta);
            _npcs.Add(new NpcVisualHandle { root = g, nameplate = plate, anim = anim, phase = (x * 0.7f + z * 0.3f) % 6.28f });
        }

        private GameObject MakeBottomAnchoredWall(Transform parent, string name, float w, float h, float d, float x, float z, string texturePath)
        {
            GameObject g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = new Vector3(x, 0f, z);
            MaterialFactory.CreateTexturedBox(g.transform, "Mesh", new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, d), texturePath, new Vector2(Mathf.Max(1f, w * 0.5f), 1.5f), 0xFFFFFF, 0.12f);
            return g;
        }

        private void BuildNeighborhood()
        {
            Transform root = _neighborhoodRoot.transform;
            List<AABB2D> cols = _neighborhoodColliders;
            List<InteractableTarget> ints = _neighborhoodInteractables;

            // Textured grass, Jogja sidewalk & asphalt road
            GameObject ground = MaterialFactory.CreateTexturedBox(root, "GroundGrass", new Vector3(6f, -0.05f, 5f), new Vector3(96f, 0.08f, 58f), "Textures/tex_grass", new Vector2(28f, 18f), 0xFFFFFF, 0.05f, false);
            ground.AddComponent<WalkableGround>();
            GameObject sidewalk = MaterialFactory.CreateTexturedBox(root, "Sidewalk", new Vector3(6f, 0.0f, 5.1f), new Vector3(80f, 0.03f, 5.2f), "Textures/tex_sidewalk", new Vector2(24f, 2f), 0xFFFFFF, 0.12f, false);
            sidewalk.AddComponent<WalkableGround>();
            GameObject road = MaterialFactory.CreateTexturedBox(root, "Road", new Vector3(6f, 0.002f, 10.7f), new Vector3(80f, 0.03f, 5.6f), "Textures/tex_asphalt", new Vector2(20f, 2f), 0xFFFFFF, 0.08f, false);
            road.AddComponent<WalkableGround>();

            // Trotoar belang khas Indonesia
            float[] kerbZs = { 7.78f, 13.62f };
            for (int kzIdx = 0; kzIdx < kerbZs.Length; kzIdx++)
            {
                int step = 0;
                for (float kx = -30f; kx <= 42f; kx += 1.2f)
                {
                    bool isBlack = (step % 2) == 0;
                    MaterialFactory.CreateBox(root, "Kerb", new Vector3(kx, 0.06f, kerbZs[kzIdx]), new Vector3(1.2f, 0.14f, 0.28f), isBlack ? 0x222326 : 0xF4EFE6);
                    step++;
                }
            }

            for (float dx = -28f; dx <= 40f; dx += 3.8f)
            {
                MaterialFactory.CreateBox(root, "Dash", new Vector3(dx, 0.02f, 10.7f), new Vector3(1.9f, 0.02f, 0.18f), 0xF6EED9);
            }

            for (float bx = -24f; bx <= 36f; bx += 5.2f)
            {
                GameObject pl = ModelLibrary.InstantiateFitted("Props/planter", root, new Vector3(1.4f, 0.65f, 0.7f), 0f, true);
                if (pl != null) pl.transform.localPosition = new Vector3(bx, 0f, 14.3f);
            }

            // ================= KAMAR KOS 3D (x: -3..3, z: -2.8..2.5) =================
            GameObject roomFloor = MaterialFactory.CreateTexturedBox(root, "RoomFloor", new Vector3(0f, 0.01f, -0.15f), new Vector3(6.0f, 0.03f, 5.3f), "Textures/tex_room_tile", new Vector2(4f, 4f), 0xFFFFFF, 0.25f, false);
            roomFloor.AddComponent<WalkableGround>();
            MaterialFactory.CreateTexturedBox(root, "KosPorch", new Vector3(0f, 0.008f, 4.3f), new Vector3(7.2f, 0.08f, 3.6f), "Textures/tex_wood_porch", new Vector2(3f, 2f), 0xFFFFFF, 0.18f);

            string wallTex = "Textures/tex_wall_plaster";
            MaterialFactory.CreateTexturedBox(root, "BackWall", new Vector3(0f, 1.55f, -2.8f), new Vector3(6.2f, 3.1f, 0.22f), wallTex, new Vector2(3f, 1.5f), 0xFFFFFF, 0.12f);
            AddCollider(cols, 0f, -2.8f, 6.2f, 0.35f);

            MaterialFactory.CreateTexturedBox(root, "WestWallLow", new Vector3(-3.0f, 0.5f, -0.15f), new Vector3(0.22f, 1.0f, 5.5f), wallTex, new Vector2(2f, 0.5f));
            MaterialFactory.CreateTexturedBox(root, "WestWallHigh", new Vector3(-3.0f, 2.65f, -0.15f), new Vector3(0.22f, 0.9f, 5.5f), wallTex, new Vector2(2f, 0.5f));
            MaterialFactory.CreateTexturedBox(root, "WestWallN", new Vector3(-3.0f, 1.6f, -1.95f), new Vector3(0.22f, 1.2f, 1.9f), wallTex, new Vector2(1f, 0.8f));
            MaterialFactory.CreateTexturedBox(root, "WestWallS", new Vector3(-3.0f, 1.6f, 1.65f), new Vector3(0.22f, 1.2f, 1.9f), wallTex, new Vector2(1f, 0.8f));
            GameObject winGlass = MaterialFactory.CreateBox(root, "WindowGlass", new Vector3(-3.0f, 1.6f, -0.15f), new Vector3(0.05f, 1.2f, 1.7f), 0xAADFFF);
            Renderer winR = winGlass.GetComponent<Renderer>();
            if (winR != null) winR.sharedMaterial = MaterialFactory.GetTransparent(0xAADFFF, 0.35f);
            AddCollider(cols, -3.0f, -0.15f, 0.35f, 5.5f);

            GameObject eastWall = MakeBottomAnchoredWall(root, "EastWallCutaway", 0.22f, 3.1f, 5.5f, 3.0f, -0.15f, wallTex);
            AddCollider(cols, 3.0f, -0.15f, 0.35f, 5.5f);
            GameObject frontWallL = MakeBottomAnchoredWall(root, "FrontWallLCutaway", 2.5f, 3.1f, 0.22f, -1.85f, 2.5f, wallTex);
            AddCollider(cols, -1.85f, 2.5f, 2.5f, 0.35f);
            GameObject frontWallR = MakeBottomAnchoredWall(root, "FrontWallRCutaway", 2.5f, 3.1f, 0.22f, 1.85f, 2.5f, wallTex);
            AddCollider(cols, 1.85f, 2.5f, 2.5f, 0.35f);
            _kosCutawayWalls.Add(eastWall);
            _kosCutawayWalls.Add(frontWallL);
            _kosCutawayWalls.Add(frontWallR);

            // Cozy decorative plant on kos porch
            GameObject porchPlant = ModelLibrary.InstantiateFitted("Furniture/pottedPlant", root, new Vector3(0.55f, 0.9f, 0.55f), 0f, true);
            if (porchPlant != null) porchPlant.transform.localPosition = new Vector3(-2.6f, 0.05f, 3.2f);

            // Kos Door Pivot
            _kosDoorPivot = new GameObject("KosDoorPivot");
            _kosDoorPivot.transform.SetParent(root, false);
            _kosDoorPivot.transform.localPosition = new Vector3(-0.6f, 0f, 2.5f);
            MaterialFactory.CreateTexturedBox(_kosDoorPivot.transform, "DoorLeaf", new Vector3(0.6f, 1.12f, 0f), new Vector3(1.2f, 2.25f, 0.1f), "Textures/tex_wood_porch", new Vector2(1f, 2f), 0xA86B3E);
            MaterialFactory.CreateBox(_kosDoorPivot.transform, "DoorKnob", new Vector3(1.05f, 1.05f, 0f), new Vector3(0.08f, 0.08f, 0.16f), 0xD99B26);
            RegisterInteractable(ints, _kosDoorPivot, new InteractableMeta
            {
                kind = InteractKind.KosDoor,
                label = "Pintu Kamar Kos",
                subLabel = "Buka / Tutup Pintu"
            });
            _doorColliderIndex = AddCollider(cols, 0f, 2.5f, 1.25f, 0.35f);

            // Roof & Porch group (hidden indoors)
            _kosRoofGroup = new GameObject("KosRoofGroup");
            _kosRoofGroup.transform.SetParent(root, false);
            MaterialFactory.CreateBox(_kosRoofGroup.transform, "Ceiling", new Vector3(0f, 3.15f, -0.15f), new Vector3(6.6f, 0.18f, 5.8f), 0x6E472B);
            MaterialFactory.CreateBox(_kosRoofGroup.transform, "RoofMain", new Vector3(0f, 3.65f, -0.15f), new Vector3(7.0f, 0.85f, 6.2f), 0xB94D2C);
            MaterialFactory.CreateBox(_kosRoofGroup.transform, "RoofPeak", new Vector3(0f, 4.3f, -0.15f), new Vector3(4.6f, 0.55f, 4.0f), 0x9B3F23);
            MaterialFactory.CreateBox(_kosRoofGroup.transform, "PorchRoof", new Vector3(0f, 2.85f, 4.25f), new Vector3(7.0f, 0.16f, 3.7f), 0x9B3F23);
            MaterialFactory.CreateTexturedBox(_kosRoofGroup.transform, "DoorHeader", new Vector3(0f, 2.68f, 2.5f), new Vector3(1.4f, 0.85f, 0.22f), wallTex, new Vector2(1f, 0.5f));
            MaterialFactory.CreateBox(_kosRoofGroup.transform, "Bulb", new Vector3(0f, 2.95f, -0.1f), new Vector3(0.22f, 0.22f, 0.22f), 0xFFF0B3);

            _kosSignGroup = MaterialFactory.CreateSignboard(_kosRoofGroup.transform, "KosSign", new Vector3(0f, 3.35f, 6.12f), 3.9f, 0.92f, "KOS JOGJA", "Hunian Mahasiswa", 0x2B7A78, 0xD99B26);

            MaterialFactory.CreateBox(root, "PorchPillarL", new Vector3(-3.1f, 1.4f, 5.9f), new Vector3(0.22f, 2.8f, 0.22f), 0x6E472B);
            AddCollider(cols, -3.1f, 5.9f, 0.35f, 0.35f);
            MaterialFactory.CreateBox(root, "PorchPillarR", new Vector3(3.1f, 1.4f, 5.9f), new Vector3(0.22f, 2.8f, 0.22f), 0x6E472B);
            AddCollider(cols, 3.1f, 5.9f, 0.35f, 0.35f);

            // Light switch & point light
            GameObject lightSwitch = MaterialFactory.CreateBox(root, "LightSwitch", new Vector3(-2.85f, 1.32f, 0.85f), new Vector3(0.18f, 0.26f, 0.1f), 0xFDFDFD);
            RegisterInteractable(ints, lightSwitch, new InteractableMeta
            {
                kind = InteractKind.RoomLight,
                label = "Sakelar Lampu Kamar",
                subLabel = "Nyalakan / Matikan Lampu"
            });

            GameObject roomPtGo = new GameObject("RoomPointLight");
            roomPtGo.transform.SetParent(root, false);
            roomPtGo.transform.localPosition = new Vector3(0f, 2.75f, -0.1f);
            _roomPointLight = roomPtGo.AddComponent<Light>();
            _roomPointLight.type = LightType.Point;
            _roomPointLight.color = MaterialFactory.Hex(0xFFE9B5);
            _roomPointLight.range = 10f;
            _roomPointLight.intensity = 1.6f;

            // Suitcase / Floor Sleep
            GameObject suitcaseGroup = new GameObject("SuitcaseFloorSleep");
            suitcaseGroup.transform.SetParent(root, false);
            suitcaseGroup.transform.localPosition = new Vector3(-2.35f, 0f, 1.85f);
            MaterialFactory.CreateBox(suitcaseGroup.transform, "Suitcase", new Vector3(0f, 0.225f, 0f), new Vector3(0.65f, 0.45f, 0.3f), 0x3B6088, 0.4f);
            MaterialFactory.CreateBox(suitcaseGroup.transform, "Handle", new Vector3(0f, 0.49f, 0f), new Vector3(0.24f, 0.08f, 0.06f), 0x1E242B);
            RegisterInteractable(ints, suitcaseGroup, new InteractableMeta
            {
                kind = InteractKind.FloorSleep,
                label = "Koper & Lantai Kamar",
                subLabel = "Tidur di Lantai / Cek Status Kamar"
            });

            // Parked Motor
            _motorGroup = new GameObject("MotorMahasiswa");
            _motorGroup.transform.SetParent(root, false);
            _motorGroup.transform.localPosition = new Vector3(4.1f, 0f, 4.9f);
            _motorGroup.transform.localRotation = Quaternion.Euler(0f, 15f, 0f);
            MaterialFactory.CreateBox(_motorGroup.transform, "Body", new Vector3(0f, 0.52f, 0f), new Vector3(0.55f, 0.55f, 1.55f), 0x222730, 0.45f);
            MaterialFactory.CreateBox(_motorGroup.transform, "Seat", new Vector3(0f, 0.84f, -0.1f), new Vector3(0.42f, 0.14f, 0.72f), 0x17171A);
            MaterialFactory.CreateBox(_motorGroup.transform, "Head", new Vector3(0f, 0.98f, 0.52f), new Vector3(0.42f, 0.36f, 0.36f), 0xC85A32, 0.55f);
            GameObject wheelF = MaterialFactory.CreateCylinder(_motorGroup.transform, "WheelF", new Vector3(0f, 0.28f, 0.6f), new Vector3(0.56f, 0.08f, 0.56f), 0x161618);
            wheelF.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            GameObject wheelB = MaterialFactory.CreateCylinder(_motorGroup.transform, "WheelB", new Vector3(0f, 0.28f, -0.58f), new Vector3(0.56f, 0.08f, 0.56f), 0x161618);
            wheelB.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            RegisterInteractable(ints, _motorGroup, new InteractableMeta
            {
                kind = InteractKind.MotorParked,
                label = "Motor Mahasiswa",
                subLabel = "Naik Motor ke Kampus"
            });

            // ================= STOREFRONTS (3D KENNEY BUILDINGS + SIGNS) =================
            BuildStoreBuilding(root, cols, ints, "Buildings/building-a", -9.8f, 0.4f, 6.4f, 3.6f, 4.4f, "sign_mebel",
                new InteractableMeta { kind = InteractKind.ShopMebel, label = "Toko Mebel Barokah", subLabel = "Beli Perabotan Kos" }, false, false);

            BuildStoreBuilding(root, cols, ints, "Buildings/building-b", 10.2f, 0.4f, 6.6f, 3.6f, 4.4f, "sign_warmindo",
                new InteractableMeta { kind = InteractKind.ShopWarmindo, label = "Warmindo Mas Agung", subLabel = "Makan / Part-Time" }, true, false);

            BuildStoreBuilding(root, cols, ints, "Buildings/building-c", 19.6f, 0.4f, 6.4f, 3.6f, 4.4f, "sign_warung",
                new InteractableMeta { kind = InteractKind.ShopWarung, label = "Warung & Fotokopi Mbak Yuni", subLabel = "Belanja / Listrik / Kuliah" }, false, true);

            // Background village houses & parked vehicles for rich Jogja neighborhood atmosphere
            GameObject bgH1 = ModelLibrary.InstantiateFitted("Buildings/building-type-a", root, new Vector3(5.6f, 4.4f, 4.6f), 0f, true);
            if (bgH1 != null) bgH1.transform.localPosition = new Vector3(-16.5f, 0f, -6.5f);
            GameObject bgH2 = ModelLibrary.InstantiateFitted("Buildings/building-type-b", root, new Vector3(5.6f, 4.4f, 4.6f), 0f, true);
            if (bgH2 != null) bgH2.transform.localPosition = new Vector3(4.5f, 0f, -7.2f);
            GameObject bgH3 = ModelLibrary.InstantiateFitted("Buildings/building-type-d", root, new Vector3(6.0f, 4.8f, 4.8f), 0f, true);
            if (bgH3 != null) bgH3.transform.localPosition = new Vector3(24.0f, 0f, -7.0f);

            GameObject car1 = ModelLibrary.InstantiateFitted("Props/sedan", root, new Vector3(2.2f, 1.5f, 4.2f), 90f, true);
            if (car1 != null) car1.transform.localPosition = new Vector3(-6.0f, 0f, 12.1f);
            GameObject car2 = ModelLibrary.InstantiateFitted("Props/delivery", root, new Vector3(2.3f, 2.0f, 4.4f), -90f, true);
            if (car2 != null) car2.transform.localPosition = new Vector3(16.0f, 0f, 9.2f);

            // Angkringan Lik Karto
            GameObject angGroup = new GameObject("AngkringanLikKarto");
            angGroup.transform.SetParent(root, false);
            angGroup.transform.localPosition = new Vector3(-18.2f, 0f, 4.2f);
            MaterialFactory.CreateTexturedBox(angGroup.transform, "CartBody", new Vector3(0f, 0.72f, 0f), new Vector3(2.6f, 1.0f, 1.1f), "Textures/tex_wood_porch", new Vector2(2f, 1f), 0x8F5A32);
            MaterialFactory.CreateBox(angGroup.transform, "CartRoof", new Vector3(0f, 2.25f, 0f), new Vector3(2.9f, 0.14f, 1.45f), 0x2B7A78);
            GameObject angPara = ModelLibrary.InstantiateFitted("Props/detail-parasol-b", angGroup.transform, new Vector3(1.8f, 2.2f, 1.8f), 0f, true);
            if (angPara != null) angPara.transform.localPosition = new Vector3(1.5f, 0f, 0.5f);
            GameObject angBench = ModelLibrary.InstantiateFitted("Furniture/bench", angGroup.transform, new Vector3(1.8f, 0.5f, 0.5f), 0f, true);
            if (angBench != null) angBench.transform.localPosition = new Vector3(0f, 0f, 1.0f);
            MaterialFactory.CreateSignboardImage(angGroup.transform, "Sign", new Vector3(0f, 2.65f, 0.68f), 2.5f, 0.65f, "sign_angkringan");
            GameObject angLightGo = new GameObject("AngkringanLight");
            angLightGo.transform.SetParent(angGroup.transform, false);
            angLightGo.transform.localPosition = new Vector3(0f, 2.0f, 0.3f);
            Light angLight = angLightGo.AddComponent<Light>();
            angLight.type = LightType.Point;
            angLight.color = MaterialFactory.Hex(0xFFB84D);
            angLight.range = 11f;
            angLight.intensity = 0f;
            _nightLights.Add(angLight);
            RegisterInteractable(ints, angGroup, new InteractableMeta
            {
                kind = InteractKind.ShopAngkringan,
                label = "Angkringan Lik Karto",
                subLabel = "Makan Murah (17:00-23:30)"
            });
            AddCollider(cols, -18.2f, 4.2f, 2.8f, 1.8f);

            // Pom Mini
            GameObject pomGroup = new GameObject("PomMini");
            pomGroup.transform.SetParent(root, false);
            pomGroup.transform.localPosition = new Vector3(25.8f, 0f, 3.8f);
            MaterialFactory.CreateBox(pomGroup.transform, "PomBox", new Vector3(0f, 0.95f, 0f), new Vector3(1.1f, 1.9f, 0.85f), 0x1B6CA8, 0.45f);
            MaterialFactory.CreateBox(pomGroup.transform, "PomTop", new Vector3(0f, 2.05f, 0f), new Vector3(1.2f, 0.35f, 0.95f), 0xF2B705, 0.45f);
            MaterialFactory.CreateSignboardImage(pomGroup.transform, "Sign", new Vector3(0f, 2.25f, 0.52f), 1.4f, 0.48f, "sign_pom");
            RegisterInteractable(ints, pomGroup, new InteractableMeta
            {
                kind = InteractKind.PomMini,
                label = "Pom Mini Pertamini",
                subLabel = "Isi Bensin Motor"
            });
            AddCollider(cols, 25.8f, 3.8f, 1.3f, 1.1f);

            // Halte ke Kampus
            GameObject halteGroup = new GameObject("HalteCampus");
            halteGroup.transform.SetParent(root, false);
            halteGroup.transform.localPosition = new Vector3(31.2f, 0f, 4.1f);
            MaterialFactory.CreateBox(halteGroup.transform, "Floor", new Vector3(0f, 0.07f, 0f), new Vector3(3.2f, 0.14f, 1.8f), 0x999084);
            MaterialFactory.CreateBox(halteGroup.transform, "Back", new Vector3(0f, 1.2f, -0.78f), new Vector3(3.2f, 2.4f, 0.15f), 0x2B7A78);
            MaterialFactory.CreateBox(halteGroup.transform, "Roof", new Vector3(0f, 2.48f, 0f), new Vector3(3.5f, 0.16f, 2.1f), 0xC85A32);
            GameObject hBench = ModelLibrary.InstantiateFitted("Furniture/bench", halteGroup.transform, new Vector3(1.8f, 0.55f, 0.6f), 0f, true);
            if (hBench != null) hBench.transform.localPosition = new Vector3(0f, 0.14f, -0.25f);
            MaterialFactory.CreateSignboardImage(halteGroup.transform, "Sign", new Vector3(0f, 2.95f, 0.72f), 3.1f, 0.78f, "sign_halte");
            RegisterInteractable(ints, halteGroup, new InteractableMeta
            {
                kind = InteractKind.HalteCampus,
                label = "Titik Berangkat ke Kampus",
                subLabel = "Jalan / Motor / JogjaRide"
            });
            AddCollider(cols, 31.2f, 4.1f, 3.2f, 1.6f);

            // Animated 3D NPCs Neighborhood
            BuildNpc(root, ints, "Characters/character-female-b", "Bu Siti", "Ibu Kos", 2.35f, 4.9f, -15f,
                new InteractableMeta { kind = InteractKind.NpcBuSiti, label = "Bu Siti (Ibu Kos)", subLabel = "Ngobrol / Bayar Sewa" });
            BuildNpc(root, ints, "Characters/character-male-b", "Pak Slamet", "Mebel Barokah", -9.8f, 4.1f, 0f,
                new InteractableMeta { kind = InteractKind.ShopMebel, label = "Pak Slamet (Mebel)", subLabel = "Beli Perabotan Kos" });
            BuildNpc(root, ints, "Characters/character-male-c", "Mas Agung", "Warmindo", 10.2f, 4.1f, 0f,
                new InteractableMeta { kind = InteractKind.ShopWarmindo, label = "Mas Agung (Warmindo)", subLabel = "Makan / Part-Time" });
            BuildNpc(root, ints, "Characters/character-female-c", "Mbak Yuni", "Warung & Print", 19.6f, 4.1f, 0f,
                new InteractableMeta { kind = InteractKind.ShopWarung, label = "Mbak Yuni (Warung)", subLabel = "Belanja / Listrik / Kuliah" });
            BuildNpc(root, ints, "Characters/character-male-d", "Lik Karto", "Angkringan", -20.2f, 4.5f, 20f,
                new InteractableMeta { kind = InteractKind.ShopAngkringan, label = "Lik Karto (Angkringan)", subLabel = "Makan Malam" });

            float[] lampXs = { -14f, -4f, 6f, 15f, 25f };
            for (int i = 0; i < lampXs.Length; i++) MakeStreetLamp(root, lampXs[i], 7.2f);

            float[,] treePos = { { -22f, 1.5f }, { -14.5f, 1.0f }, { -4.8f, 0.8f }, { 5.5f, 0.8f }, { 15.0f, 0.8f }, { 24.5f, 0.5f } };
            for (int i = 0; i < treePos.GetLength(0); i++) MakeTree(root, treePos[i, 0], treePos[i, 1], 1.05f, i % 2 == 0);

            AddCollider(cols, 6f, -4.5f, 72f, 1f);
            AddCollider(cols, 6f, 13.8f, 72f, 1f);
            AddCollider(cols, -24.5f, 5f, 1f, 22f);
            AddCollider(cols, 36.5f, 5f, 1f, 22f);
        }

        private void BuildCampus()
        {
            Transform root = _campusRoot.transform;
            List<AABB2D> cols = _campusColliders;
            List<InteractableTarget> ints = _campusInteractables;

            GameObject lawn = MaterialFactory.CreateTexturedBox(root, "CampusLawn", new Vector3(0f, -0.05f, 0f), new Vector3(62f, 0.08f, 48f), "Textures/tex_grass", new Vector2(18f, 14f), 0xFFFFFF, 0.05f, false);
            lawn.AddComponent<WalkableGround>();
            GameObject plaza = MaterialFactory.CreateTexturedBox(root, "CampusPlaza", new Vector3(0f, 0.0f, 0f), new Vector3(34f, 0.03f, 22f), "Textures/tex_plaza_stone", new Vector2(12f, 8f), 0xFFFFFF, 0.15f, false);
            plaza.AddComponent<WalkableGround>();

            // Gerbang Joglo
            GameObject gateGroup = new GameObject("CampusGate");
            gateGroup.transform.SetParent(root, false);
            gateGroup.transform.localPosition = new Vector3(0f, 0f, 9.6f);
            MaterialFactory.CreateBox(gateGroup.transform, "PillarL", new Vector3(-2.4f, 1.5f, 0f), new Vector3(0.45f, 3.0f, 0.45f), 0x6B3E1E);
            MaterialFactory.CreateBox(gateGroup.transform, "PillarR", new Vector3(2.4f, 1.5f, 0f), new Vector3(0.45f, 3.0f, 0.45f), 0x6B3E1E);
            MaterialFactory.CreateBox(gateGroup.transform, "Beam", new Vector3(0f, 3.05f, 0f), new Vector3(5.6f, 0.35f, 0.45f), 0xA84122);
            MaterialFactory.CreateSignboardImage(gateGroup.transform, "Sign", new Vector3(0f, 3.72f, 0.28f), 4.8f, 1.0f, "sign_gerbang_unj");
            RegisterInteractable(ints, gateGroup, new InteractableMeta
            {
                kind = InteractKind.CampusGateReturn,
                label = "Gerbang Kampus (Pulang ke Kos)",
                subLabel = "Jalan / Motor / JogjaRide"
            });

            BuildStoreBuilding(root, cols, ints, "Buildings/building-g", -8.5f, -6.0f, 7.4f, 3.8f, 5.0f, "sign_kuliah",
                new InteractableMeta { kind = InteractKind.CampusClass, label = "Ruang Kelas Kuliah", subLabel = "Masuk Kelas / Ujian" });

            BuildStoreBuilding(root, cols, ints, "Buildings/building-d", 0f, -8.2f, 5.4f, 3.3f, 4.0f, "sign_ormawa",
                new InteractableMeta { kind = InteractKind.CampusOrg, label = "Sekretariat Organisasi", subLabel = "Gabung / Kegiatan Ormawa" });

            BuildStoreBuilding(root, cols, ints, "Buildings/building-h", 8.5f, -6.0f, 7.2f, 3.8f, 5.0f, "sign_perpus",
                new InteractableMeta { kind = InteractKind.CampusLibrary, label = "Perpustakaan Kampus", subLabel = "Nugas / Belajar / Freelance" });

            BuildStoreBuilding(root, cols, ints, "Buildings/building-b", -14.8f, -1.5f, 5.4f, 3.2f, 4.0f, "sign_kantin",
                new InteractableMeta { kind = InteractKind.CampusKantin, label = "Kantin Kampus", subLabel = "Beli Makan Siang" }, true, false);

            // Papan Pengumuman
            GameObject boardGroup = new GameObject("CampusBoard");
            boardGroup.transform.SetParent(root, false);
            boardGroup.transform.localPosition = new Vector3(14.0f, 0f, -1.2f);
            boardGroup.transform.localRotation = Quaternion.Euler(0f, -14f, 0f);
            MaterialFactory.CreateBox(boardGroup.transform, "PostL", new Vector3(-1.1f, 1.1f, 0f), new Vector3(0.14f, 2.2f, 0.14f), 0x5C371F);
            MaterialFactory.CreateBox(boardGroup.transform, "PostR", new Vector3(1.1f, 1.1f, 0f), new Vector3(0.14f, 2.2f, 0.14f), 0x5C371F);
            MaterialFactory.CreateSignboardImage(boardGroup.transform, "BoardFace", new Vector3(0f, 1.6f, 0.05f), 2.7f, 1.3f, "sign_board", 0x5C371F);
            RegisterInteractable(ints, boardGroup, new InteractableMeta
            {
                kind = InteractKind.CampusBoard,
                label = "Papan Pengumuman Kampus",
                subLabel = "Info Jadwal & Beasiswa"
            });
            AddCollider(cols, 14.0f, -1.2f, 2.4f, 0.6f);

            GameObject campCar = ModelLibrary.InstantiateFitted("Props/hatchback-sports", root, new Vector3(2.1f, 1.5f, 4.0f), 90f, true);
            if (campCar != null) campCar.transform.localPosition = new Vector3(12.0f, 0f, 7.5f);

            BuildNpc(root, ints, "Characters/character-male-e", "Pak Hendra", "Dosen", -6.5f, -2.0f, 10f,
                new InteractableMeta { kind = InteractKind.NpcPakHendra, label = "Pak Hendra (Dosen)", subLabel = "Konsultasi Kuliah" });
            BuildNpc(root, ints, "Characters/character-male-f", "Rian", "Teman & Aktivis", 2.3f, -4.2f, -12f,
                new InteractableMeta { kind = InteractKind.NpcRian, label = "Rian (Teman Sekelas)", subLabel = "Tanya Organisasi & Beasiswa" });

            float[,] trees = { { -15.5f, -9.5f }, { 15.5f, -9.5f }, { -14.5f, 9.2f }, { 14.5f, 9.2f } };
            for (int i = 0; i < trees.GetLength(0); i++) MakeTree(root, trees[i, 0], trees[i, 1], 1.15f, true);

            float[,] lamps = { { -5f, 6f }, { 5f, 6f }, { -5f, -1f }, { 5f, -1f } };
            for (int i = 0; i < lamps.GetLength(0); i++) MakeStreetLamp(root, lamps[i, 0], lamps[i, 1]);

            AddCollider(cols, 0f, -13f, 38f, 1f);
            AddCollider(cols, 0f, 12.2f, 38f, 1f);
            AddCollider(cols, -18.5f, 0f, 1f, 28f);
            AddCollider(cols, 18.5f, 0f, 1f, 28f);
        }

        private void BuildRainSystem()
        {
            GameObject rainGo = new GameObject("JogjaRainParticles");
            rainGo.transform.SetParent(Root.transform, false);
            _rainParticles = rainGo.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = _rainParticles.main;
            main.loop = true;
            main.startLifetime = 0.85f;
            main.startSpeed = 16f;
            main.startSize = 0.08f;
            main.maxParticles = 450;
            main.startColor = MaterialFactory.Hex(0xBFE2FF);
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = _rainParticles.emission;
            emission.rateOverTime = 350f;

            ParticleSystem.ShapeModule shape = _rainParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(26f, 0.2f, 26f);

            rainGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            ParticleSystemRenderer psr = rainGo.GetComponent<ParticleSystemRenderer>();
            if (psr != null) psr.sharedMaterial = MaterialFactory.GetUnlit(0xBFE2FF);
            rainGo.SetActive(false);
        }

        public Vector3 ResolveMovement(Vector3 currentPos, Vector3 desiredPos, GameState state)
        {
            float r = 0.34f;
            List<AABB2D> cols = state.scene == SceneId.Campus ? _campusColliders : _neighborhoodColliders;

            Vector3 tryX = new Vector3(desiredPos.x, currentPos.y, currentPos.z);
            if (!Collides(tryX, r, cols, state)) currentPos.x = desiredPos.x;

            Vector3 tryZ = new Vector3(currentPos.x, currentPos.y, desiredPos.z);
            if (!Collides(tryZ, r, cols, state)) currentPos.z = desiredPos.z;

            return currentPos;
        }

        private bool Collides(Vector3 pos, float r, List<AABB2D> cols, GameState state)
        {
            for (int i = 0; i < cols.Count; i++)
            {
                if (state.scene == SceneId.Neighborhood && i == _doorColliderIndex && state.kosDoorOpen)
                {
                    continue;
                }
                AABB2D box = cols[i];
                if (pos.x + r > box.minX && pos.x - r < box.maxX && pos.z + r > box.minZ && pos.z - r < box.maxZ)
                {
                    return true;
                }
            }
            return false;
        }

        public bool IsPlayerInsideKosRoom(Vector3 playerPos, GameState state)
        {
            return state.scene == SceneId.Neighborhood &&
                   Mathf.Abs(playerPos.x) <= 3.15f &&
                   playerPos.z >= -2.9f &&
                   playerPos.z <= 2.75f;
        }

        public InteractableTarget FindNearestInteractable(Vector3 playerPos, GameState state, float maxDist = 2.65f)
        {
            List<InteractableTarget> list = state.scene == SceneId.Campus ? _campusInteractables : _neighborhoodInteractables;
            InteractableTarget best = null;
            float bestDist = maxDist;

            for (int i = 0; i < list.Count; i++)
            {
                InteractableTarget item = list[i];
                if (item == null || !item.gameObject.activeInHierarchy) continue;
                float d = Vector2.Distance(new Vector2(playerPos.x, playerPos.z), new Vector2(item.transform.position.x, item.transform.position.z));
                if (d < bestDist)
                {
                    bestDist = d;
                    best = item;
                }
            }
            return best;
        }

        public void SetTargetRing(Vector3? pos)
        {
            if (!pos.HasValue)
            {
                _targetRing.SetActive(false);
                return;
            }
            _targetRing.SetActive(true);
            _targetRing.transform.position = new Vector3(pos.Value.x, 0.045f, pos.Value.z);
        }

        public void SetWalkMarker(Vector3? pos)
        {
            if (!pos.HasValue)
            {
                _walkMarker.SetActive(false);
                return;
            }
            _walkMarker.SetActive(true);
            _walkMarker.transform.position = new Vector3(pos.Value.x, 0.04f, pos.Value.z);
        }

        public void SyncState(GameState state, float dt, Vector3 playerPos, bool carryingBox, Camera mainCam)
        {
            _neighborhoodRoot.SetActive(state.scene == SceneId.Neighborhood);
            _campusRoot.SetActive(state.scene == SceneId.Campus);

            bool insideOrPlacing = state.scene == SceneId.Neighborhood &&
                (IsPlayerInsideKosRoom(playerPos, state) ||
                 (carryingBox && Mathf.Abs(playerPos.x) <= 4.4f && playerPos.z <= 4.4f));

            _kosRoofGroup.SetActive(!insideOrPlacing);
            float targetWallY = insideOrPlacing ? 0.12f : 1.0f;
            for (int i = 0; i < _kosCutawayWalls.Count; i++)
            {
                Vector3 s = _kosCutawayWalls[i].transform.localScale;
                s.y = Mathf.Lerp(s.y, targetWallY, Mathf.Clamp01(dt * 14f));
                _kosCutawayWalls[i].transform.localScale = s;
            }

            string kosKey = state.kosId.ToString();
            if (_lastKosId != kosKey)
            {
                _lastKosId = kosKey;
                KosOption kos = GameCatalog.GetKosById(state.kosId);
                TextMesh[] texts = _kosSignGroup.GetComponentsInChildren<TextMesh>();
                if (texts.Length >= 2)
                {
                    texts[0].text = kos.name.ToUpperInvariant();
                    texts[1].text = kos.area + " . " + kos.tierLabel;
                }
            }

            float doorTargetY = state.kosDoorOpen ? -85f : 0f;
            Quaternion doorTarget = Quaternion.Euler(0f, doorTargetY, 0f);
            _kosDoorPivot.transform.localRotation = Quaternion.Slerp(_kosDoorPivot.transform.localRotation, doorTarget, Mathf.Clamp01(dt * 12f));

            _roomPointLight.intensity = (state.roomLightOn && state.electricity > 0f) ? 1.9f : 0.1f;
            _motorGroup.SetActive(state.ownsMotor);

            string furnHash = BuildFurnitureHash(state);
            if (furnHash != _lastFurnitureHash)
            {
                _lastFurnitureHash = furnHash;
                ClearFurnitureLayer();
                for (int i = 0; i < state.placedFurniture.Count; i++)
                {
                    PlacedFurniture pf = state.placedFurniture[i];
                    GameObject fObj = FurnitureBuilder3D.BuildFurniture(pf.itemId, pf.uid, out FanSpinner spinner);
                    fObj.transform.SetParent(_furnitureLayer, false);
                    fObj.transform.localPosition = new Vector3(pf.x, 0f, pf.z);
                    fObj.transform.localRotation = Quaternion.Euler(0f, pf.rotY, 0f);
                    if (spinner != null) _fanSpinners.Add(spinner);
                }
                RebuildNeighborhoodFurnitureInteractables();
            }

            string boxHash = BuildBoxHash(state);
            if (boxHash != _lastBoxHash)
            {
                _lastBoxHash = boxHash;
                ClearDeliveryBoxes();
                for (int i = 0; i < state.deliveryBoxes.Count; i++)
                {
                    GameObject bObj = FurnitureBuilder3D.BuildDeliveryBox(state.deliveryBoxes[i]);
                    bObj.transform.SetParent(_deliveryBoxLayer, false);
                }
                RebuildNeighborhoodFurnitureInteractables();
            }

            for (int i = 0; i < _fanSpinners.Count; i++)
            {
                if (_fanSpinners[i] != null) _fanSpinners[i].Active = state.electricity > 0f;
            }

            float tNow = Time.time * 2.0f;
            for (int i = 0; i < _npcs.Count; i++)
            {
                NpcVisualHandle npc = _npcs[i];
                if (npc.anim == null)
                {
                    Vector3 p = npc.root.transform.localPosition;
                    p.y = Mathf.Sin(tNow + npc.phase) * 0.02f;
                    npc.root.transform.localPosition = p;
                }
                if (mainCam != null && npc.nameplate != null)
                {
                    npc.nameplate.transform.rotation = Quaternion.LookRotation(mainCam.transform.forward, Vector3.up);
                }
            }

            UpdateLightingAndWeather(state, playerPos, mainCam);
        }

        private void UpdateLightingAndWeather(GameState state, Vector3 playerPos, Camera mainCam)
        {
            float h = state.minuteOfDay / 60f;
            int skyHex = 0x8CCCF2;
            int sunColorHex = 0xFFF3DB;
            int groundBounceHex = 0x5B4D3E;
            float sunInt = 1.25f;
            float sunPitch = 50f;
            float nightFactor = 0f;

            if (h < 7.5f)
            {
                skyHex = 0xF4B686;
                sunColorHex = 0xFFD9B0;
                sunInt = 0.95f;
                sunPitch = 28f;
                nightFactor = 0.2f;
            }
            else if (h < 16f)
            {
                skyHex = state.weather == WeatherType.Hujan ? 0x6F7F8C : (state.weather == WeatherType.Mendung ? 0x8FA1B0 : 0x8CCCF2);
                sunColorHex = state.weather == WeatherType.Cerah ? 0xFFF4DC : 0xDCE4ED;
                sunInt = state.weather == WeatherType.Cerah ? 1.35f : 0.85f;
                sunPitch = 56f;
                nightFactor = 0f;
            }
            else if (h < 18.5f)
            {
                skyHex = 0xE88D5D;
                sunColorHex = 0xFFAE70;
                sunInt = 0.85f;
                sunPitch = 22f;
                nightFactor = 0.55f;
            }
            else
            {
                skyHex = 0x161D33;
                sunColorHex = 0x89A4D6;
                groundBounceHex = 0x1E2233;
                sunInt = 0.35f;
                sunPitch = 35f;
                nightFactor = 1.0f;
            }

            Color skyColor = MaterialFactory.Hex(skyHex);
            if (mainCam != null) mainCam.backgroundColor = skyColor;
            RenderSettings.ambientSkyColor = skyColor;
            RenderSettings.ambientEquatorColor = Color.Lerp(skyColor, Color.white, 0.25f);
            RenderSettings.ambientGroundColor = MaterialFactory.Hex(groundBounceHex);
            RenderSettings.fog = true;
            RenderSettings.fogColor = skyColor;
            RenderSettings.fogStartDistance = 36f;
            RenderSettings.fogEndDistance = 95f;

            if (_proceduralSkyMat != null)
            {
                if (_proceduralSkyMat.HasProperty("_SkyTint")) _proceduralSkyMat.SetColor("_SkyTint", skyColor);
                if (_proceduralSkyMat.HasProperty("_GroundColor")) _proceduralSkyMat.SetColor("_GroundColor", MaterialFactory.Hex(groundBounceHex));
            }

            if (_sunLight != null)
            {
                _sunLight.intensity = sunInt;
                _sunLight.color = MaterialFactory.Hex(sunColorHex);
                _sunLight.transform.rotation = Quaternion.Euler(sunPitch, -35f + (h - 6f) * 5f, 0f);
            }

            for (int i = 0; i < _nightLights.Count; i++)
            {
                if (_nightLights[i] != null) _nightLights[i].intensity = nightFactor * 2.2f;
            }

            bool raining = state.weather == WeatherType.Hujan;
            if (_rainParticles != null)
            {
                if (_rainParticles.gameObject.activeSelf != raining) _rainParticles.gameObject.SetActive(raining);
                if (raining) _rainParticles.transform.position = new Vector3(playerPos.x, 12f, playerPos.z);
            }
        }

        private string BuildFurnitureHash(GameState state)
        {
            string s = "";
            for (int i = 0; i < state.placedFurniture.Count; i++)
            {
                PlacedFurniture p = state.placedFurniture[i];
                s += p.uid + ":" + p.x.ToString("0.00") + "," + p.z.ToString("0.00") + "," + p.rotY.ToString("0.0") + "|";
            }
            return s;
        }

        private string BuildBoxHash(GameState state)
        {
            string s = "";
            for (int i = 0; i < state.deliveryBoxes.Count; i++)
            {
                DeliveryBox b = state.deliveryBoxes[i];
                s += b.uid + ":" + b.x.ToString("0.00") + "," + b.z.ToString("0.00") + "|";
            }
            return s;
        }

        private void ClearFurnitureLayer()
        {
            _fanSpinners.Clear();
            for (int i = _furnitureLayer.childCount - 1; i >= 0; i--)
            {
                Object.Destroy(_furnitureLayer.GetChild(i).gameObject);
            }
        }

        private void ClearDeliveryBoxes()
        {
            for (int i = _deliveryBoxLayer.childCount - 1; i >= 0; i--)
            {
                Object.Destroy(_deliveryBoxLayer.GetChild(i).gameObject);
            }
        }

        private void RebuildNeighborhoodFurnitureInteractables()
        {
            for (int i = _neighborhoodInteractables.Count - 1; i >= 0; i--)
            {
                InteractableTarget item = _neighborhoodInteractables[i];
                if (item == null || item.Meta.kind == InteractKind.PlacedFurniture || item.Meta.kind == InteractKind.DeliveryBox)
                {
                    _neighborhoodInteractables.RemoveAt(i);
                }
            }

            for (int i = 0; i < _furnitureLayer.childCount; i++)
            {
                InteractableTarget t = _furnitureLayer.GetChild(i).GetComponent<InteractableTarget>();
                if (t != null) _neighborhoodInteractables.Add(t);
            }
            for (int i = 0; i < _deliveryBoxLayer.childCount; i++)
            {
                InteractableTarget t = _deliveryBoxLayer.GetChild(i).GetComponent<InteractableTarget>();
                if (t != null) _neighborhoodInteractables.Add(t);
            }
        }
    }
}

using UnityEngine;

namespace BIGICO
{
    public class BattleRoyaleWorldBuilder : MonoBehaviour
    {
        [Header("Arena Dimensions")]
        public float arenaSize = 220f;
        public int treeCount = 75;
        public int rockCount = 45;
        public int compoundCount = 14;
        public int seed = 2026;

        [Header("Visual Atmosphere")]
        public Color skyTopColor = new Color(0.24f, 0.58f, 0.95f);
        public Color skyHorizonColor = new Color(0.72f, 0.88f, 1.0f);
        public Color fogColor = new Color(0.74f, 0.87f, 0.96f);
        public float fogDensity = 0.0042f;
        public Color safeZoneColor = new Color(0.12f, 0.78f, 1.0f, 0.28f);

        private Transform worldRoot;

        private void Awake()
        {
            BuildWorld();
        }

        [ContextMenu("Build Battle Royale World")]
        public void BuildWorld()
        {
            GameObject existing = GameObject.Find("BIGICO_BattleRoyale_World");
            if (existing != null)
            {
                Destroy(existing);
            }

            GameObject rootObj = new GameObject("BIGICO_BattleRoyale_World");
            worldRoot = rootObj.transform;

            Random.InitState(seed);

            SetupLightingAndAtmosphere();
            BuildTerrainGround();
            BuildPerimeterCliffs();
            BuildCompounds();
            BuildCoverProps();
            BuildTrees();
            BuildRocks();
            BuildSafeZoneVisual();
            EnsurePlayerAndCamera();
        }

        private void SetupLightingAndAtmosphere()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogDensity = fogDensity;

            Material skyMat = new Material(Shader.Find("Skybox/Procedural"));
            if (skyMat != null)
            {
                skyMat.SetColor("_SkyTint", skyTopColor);
                skyMat.SetColor("_GroundColor", skyHorizonColor);
                skyMat.SetFloat("_SunSize", 0.04f);
                skyMat.SetFloat("_SunSizeConvergence", 5f);
                skyMat.SetFloat("_AtmosphereThickness", 1.15f);
                RenderSettings.skybox = skyMat;
            }

            Light sun = FindFirstObjectByType<Light>();
            if (sun == null)
            {
                GameObject sunObj = new GameObject("Directional_Sun_Light");
                sunObj.transform.SetParent(worldRoot);
                sun = sunObj.AddComponent<Light>();
            }
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.94f, 0.82f);
            sun.intensity = 1.35f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(46f, -34f, 0f);
        }

        private float GetGroundHeight(float x, float z)
        {
            float nx = x * 0.018f + seed * 0.13f;
            float nz = z * 0.018f + seed * 0.29f;
            float hill = (Mathf.PerlinNoise(nx, nz) - 0.45f) * 9.5f;

            float distFromCenter = new Vector2(x, z).magnitude;
            float centerFlatten = Mathf.SmoothStep(18f, 65f, distFromCenter);
            return Mathf.Max(0f, hill * centerFlatten);
        }

        private void BuildTerrainGround()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Bermuda_Grass_Ground";
            ground.transform.SetParent(worldRoot);
            float scale = arenaSize / 10f;
            ground.transform.localScale = new Vector3(scale, 1f, scale);
            ground.transform.position = Vector3.zero;

            Material grassMat = CreateLitMaterial(new Color(0.25f, 0.62f, 0.22f), 0.12f, 0.05f);
            ground.GetComponent<Renderer>().sharedMaterial = grassMat;

            // Central dirt plaza / drop zone
            GameObject plaza = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            plaza.name = "Central_Drop_Plaza";
            plaza.transform.SetParent(worldRoot);
            plaza.transform.position = new Vector3(0f, 0.03f, 0f);
            plaza.transform.localScale = new Vector3(24f, 0.04f, 24f);
            plaza.GetComponent<Renderer>().sharedMaterial = CreateLitMaterial(new Color(0.76f, 0.64f, 0.46f), 0.05f, 0.1f);
            Destroy(plaza.GetComponent<Collider>());

            // Cross roads
            CreateRoad("Road_NorthSouth", new Vector3(0f, 0.02f, 0f), new Vector3(7f, 0.03f, arenaSize * 0.88f));
            CreateRoad("Road_EastWest", new Vector3(0f, 0.02f, 0f), new Vector3(arenaSize * 0.88f, 0.03f, 7f));
        }

        private void CreateRoad(string name, Vector3 pos, Vector3 size)
        {
            GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = name;
            road.transform.SetParent(worldRoot);
            road.transform.position = pos;
            road.transform.localScale = size;
            road.GetComponent<Renderer>().sharedMaterial = CreateLitMaterial(new Color(0.32f, 0.34f, 0.38f), 0.15f, 0.1f);
            Destroy(road.GetComponent<Collider>());
        }

        private void BuildPerimeterCliffs()
        {
            float half = arenaSize * 0.5f;
            float wallThickness = 8f;
            float wallHeight = 16f;
            Material cliffMat = CreateLitMaterial(new Color(0.45f, 0.42f, 0.38f), 0.1f, 0.15f);

            CreateWall("Border_North", new Vector3(0f, wallHeight * 0.5f, half), new Vector3(arenaSize + wallThickness, wallHeight, wallThickness), cliffMat);
            CreateWall("Border_South", new Vector3(0f, wallHeight * 0.5f, -half), new Vector3(arenaSize + wallThickness, wallHeight, wallThickness), cliffMat);
            CreateWall("Border_East", new Vector3(half, wallHeight * 0.5f, 0f), new Vector3(wallThickness, wallHeight, arenaSize + wallThickness), cliffMat);
            CreateWall("Border_West", new Vector3(-half, wallHeight * 0.5f, 0f), new Vector3(wallThickness, wallHeight, arenaSize + wallThickness), cliffMat);
        }

        private void CreateWall(string name, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.SetParent(worldRoot);
            wall.transform.position = pos;
            wall.transform.localScale = scale;
            wall.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private void BuildCompounds()
        {
            Material wallMat = CreateLitMaterial(new Color(0.92f, 0.89f, 0.82f), 0.1f, 0.05f);
            Material roofMat = CreateLitMaterial(new Color(0.72f, 0.24f, 0.18f), 0.25f, 0.2f);
            Material accentMat = CreateLitMaterial(new Color(0.18f, 0.46f, 0.78f), 0.2f, 0.15f);

            for (int i = 0; i < compoundCount; i++)
            {
                float angle = (i / (float)compoundCount) * Mathf.PI * 2f + Random.Range(-0.2f, 0.2f);
                float radius = Random.Range(22f, arenaSize * 0.38f);
                float x = Mathf.Cos(angle) * radius;
                float z = Mathf.Sin(angle) * radius;
                float y = GetGroundHeight(x, z);

                GameObject house = new GameObject($"Compound_House_{i + 1}");
                house.transform.SetParent(worldRoot);
                house.transform.position = new Vector3(x, y, z);
                house.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

                float w = Random.Range(7f, 11f);
                float h = Random.Range(3.4f, 4.4f);
                float d = Random.Range(7f, 11f);

                // Left & Right walls with doorway gap on front/back
                CreateChildBox(house.transform, "Wall_Left", new Vector3(-w * 0.45f, h * 0.5f, 0f), new Vector3(0.4f, h, d), wallMat);
                CreateChildBox(house.transform, "Wall_Right", new Vector3(w * 0.45f, h * 0.5f, 0f), new Vector3(0.4f, h, d), wallMat);
                CreateChildBox(house.transform, "Wall_Back", new Vector3(0f, h * 0.5f, -d * 0.45f), new Vector3(w, h, 0.4f), wallMat);

                // Front wall split around doorway
                float doorWidth = 2.4f;
                float sidePart = (w - doorWidth) * 0.5f;
                CreateChildBox(house.transform, "Wall_Front_L", new Vector3(-(doorWidth * 0.5f + sidePart * 0.5f), h * 0.5f, d * 0.45f), new Vector3(sidePart, h, 0.4f), wallMat);
                CreateChildBox(house.transform, "Wall_Front_R", new Vector3((doorWidth * 0.5f + sidePart * 0.5f), h * 0.5f, d * 0.45f), new Vector3(sidePart, h, 0.4f), wallMat);
                CreateChildBox(house.transform, "Door_Lintel", new Vector3(0f, h - 0.35f, d * 0.45f), new Vector3(doorWidth, 0.7f, 0.4f), accentMat);

                // Roof slab
                CreateChildBox(house.transform, "Roof", new Vector3(0f, h + 0.25f, 0f), new Vector3(w + 0.8f, 0.5f, d + 0.8f), roofMat);
            }
        }

        private void BuildCoverProps()
        {
            Material crateMat = CreateLitMaterial(new Color(0.68f, 0.46f, 0.22f), 0.15f, 0.1f);
            Material containerMat = CreateLitMaterial(new Color(0.16f, 0.38f, 0.65f), 0.3f, 0.35f);

            for (int i = 0; i < 24; i++)
            {
                float x = Random.Range(-arenaSize * 0.38f, arenaSize * 0.38f);
                float z = Random.Range(-arenaSize * 0.38f, arenaSize * 0.38f);
                float y = GetGroundHeight(x, z);

                bool isContainer = i % 3 == 0;
                GameObject prop = GameObject.CreatePrimitive(PrimitiveType.Cube);
                prop.name = isContainer ? $"Cargo_Cover_{i + 1}" : $"Supply_Crate_{i + 1}";
                prop.transform.SetParent(worldRoot);
                prop.transform.position = new Vector3(x, y + (isContainer ? 1.3f : 0.7f), z);
                prop.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 180f), 0f);
                prop.transform.localScale = isContainer ? new Vector3(2.4f, 2.6f, 5.2f) : new Vector3(1.5f, 1.4f, 1.5f);
                prop.GetComponent<Renderer>().sharedMaterial = isContainer ? containerMat : crateMat;
            }
        }

        private void BuildTrees()
        {
            Material trunkMat = CreateLitMaterial(new Color(0.38f, 0.24f, 0.14f), 0.05f, 0.05f);
            Material leafMat = CreateLitMaterial(new Color(0.15f, 0.52f, 0.19f), 0.1f, 0.05f);

            for (int i = 0; i < treeCount; i++)
            {
                float x = Random.Range(-arenaSize * 0.45f, arenaSize * 0.45f);
                float z = Random.Range(-arenaSize * 0.45f, arenaSize * 0.45f);
                if (new Vector2(x, z).magnitude < 14f) continue;

                float y = GetGroundHeight(x, z);
                float scale = Random.Range(0.85f, 1.45f);

                GameObject tree = new GameObject($"Tree_{i + 1}");
                tree.transform.SetParent(worldRoot);
                tree.transform.position = new Vector3(x, y, z);

                GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Trunk";
                trunk.transform.SetParent(tree.transform);
                trunk.transform.localPosition = new Vector3(0f, 1.6f * scale, 0f);
                trunk.transform.localScale = new Vector3(0.45f * scale, 1.6f * scale, 0.45f * scale);
                trunk.GetComponent<Renderer>().sharedMaterial = trunkMat;

                GameObject crown1 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown1.name = "Crown_Lower";
                crown1.transform.SetParent(tree.transform);
                crown1.transform.localPosition = new Vector3(0f, 3.8f * scale, 0f);
                crown1.transform.localScale = new Vector3(3.1f * scale, 2.3f * scale, 3.1f * scale);
                crown1.GetComponent<Renderer>().sharedMaterial = leafMat;

                GameObject crown2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown2.name = "Crown_Top";
                crown2.transform.SetParent(tree.transform);
                crown2.transform.localPosition = new Vector3(0f, 5.1f * scale, 0f);
                crown2.transform.localScale = new Vector3(2.2f * scale, 1.8f * scale, 2.2f * scale);
                crown2.GetComponent<Renderer>().sharedMaterial = leafMat;
            }
        }

        private void BuildRocks()
        {
            Material rockMat = CreateLitMaterial(new Color(0.52f, 0.54f, 0.58f), 0.1f, 0.15f);

            for (int i = 0; i < rockCount; i++)
            {
                float x = Random.Range(-arenaSize * 0.44f, arenaSize * 0.44f);
                float z = Random.Range(-arenaSize * 0.44f, arenaSize * 0.44f);
                if (new Vector2(x, z).magnitude < 12f) continue;

                float y = GetGroundHeight(x, z);
                GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Dodecahedron);
                if (rock == null)
                {
                    rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                }
                rock.name = $"Rock_Cover_{i + 1}";
                rock.transform.SetParent(worldRoot);
                float sx = Random.Range(1.4f, 3.4f);
                float sy = Random.Range(1.0f, 2.3f);
                float sz = Random.Range(1.4f, 3.2f);
                rock.transform.position = new Vector3(x, y + sy * 0.35f, z);
                rock.transform.rotation = Quaternion.Euler(Random.Range(-10f, 10f), Random.Range(0f, 360f), Random.Range(-10f, 10f));
                rock.transform.localScale = new Vector3(sx, sy, sz);
                rock.GetComponent<Renderer>().sharedMaterial = rockMat;
            }
        }

        private void BuildSafeZoneVisual()
        {
            GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            zone.name = "SafeZone_Boundary_Ring";
            zone.transform.SetParent(worldRoot);
            float radius = arenaSize * 0.42f;
            zone.transform.position = new Vector3(0f, 18f, 0f);
            zone.transform.localScale = new Vector3(radius * 2f, 18f, radius * 2f);
            Destroy(zone.GetComponent<Collider>());

            Material zoneMat = new Material(Shader.Find("Standard"));
            zoneMat.color = safeZoneColor;
            zoneMat.SetFloat("_Mode", 3);
            zoneMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            zoneMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            zoneMat.SetInt("_ZWrite", 0);
            zoneMat.DisableKeyword("_ALPHATEST_ON");
            zoneMat.EnableKeyword("_ALPHABLEND_ON");
            zoneMat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            zoneMat.renderQueue = 3000;
            zone.GetComponent<Renderer>().sharedMaterial = zoneMat;
        }

        private void EnsurePlayerAndCamera()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                player = new GameObject("BIGICO_Survivor_Player");
                player.tag = "Player";
                player.transform.SetParent(worldRoot);
                player.transform.position = new Vector3(0f, 0.5f, -6f);

                CharacterController cc = player.AddComponent<CharacterController>();
                cc.radius = 0.42f;
                cc.height = 1.85f;
                cc.center = new Vector3(0f, 0.925f, 0f);

                player.AddComponent<FreeFirePlayerController>();
                player.AddComponent<Health>();

                // Visual character body + visor
                GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                body.name = "Body_Mesh";
                body.transform.SetParent(player.transform);
                body.transform.localPosition = new Vector3(0f, 0.925f, 0f);
                body.transform.localScale = new Vector3(0.8f, 0.925f, 0.8f);
                body.GetComponent<Renderer>().sharedMaterial = CreateLitMaterial(new Color(0.18f, 0.22f, 0.28f), 0.2f, 0.2f);
                Destroy(body.GetComponent<Collider>());

                GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                head.name = "Head_Mesh";
                head.transform.SetParent(player.transform);
                head.transform.localPosition = new Vector3(0f, 1.68f, 0f);
                head.transform.localScale = new Vector3(0.46f, 0.46f, 0.46f);
                head.GetComponent<Renderer>().sharedMaterial = CreateLitMaterial(new Color(0.95f, 0.76f, 0.62f), 0.1f, 0.05f);
                Destroy(head.GetComponent<Collider>());

                GameObject backpack = GameObject.CreatePrimitive(PrimitiveType.Cube);
                backpack.name = "Tactical_Backpack";
                backpack.transform.SetParent(player.transform);
                backpack.transform.localPosition = new Vector3(0f, 1.15f, -0.34f);
                backpack.transform.localScale = new Vector3(0.52f, 0.62f, 0.26f);
                backpack.GetComponent<Renderer>().sharedMaterial = CreateLitMaterial(new Color(0.85f, 0.42f, 0.12f), 0.25f, 0.15f);
                Destroy(backpack.GetComponent<Collider>());
            }

            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("FreeFire_Main_Camera");
                camObj.tag = "MainCamera";
                camObj.transform.SetParent(worldRoot);
                mainCam = camObj.AddComponent<Camera>();
            }

            FreeFireCamera ffCam = mainCam.GetComponent<FreeFireCamera>();
            if (ffCam == null)
            {
                ffCam = mainCam.gameObject.AddComponent<FreeFireCamera>();
            }
            ffCam.target = player.transform;
        }

        private void CreateChildBox(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent);
            box.transform.localPosition = localPos;
            box.transform.localScale = localScale;
            box.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private Material CreateLitMaterial(Color color, float smoothness, float metallic)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            mat.SetFloat("_Glossiness", smoothness);
            mat.SetFloat("_Metallic", metallic);
            return mat;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace BIGICO
{
    public class BattleRoyaleWorldBuilder : MonoBehaviour
    {
        [Header("World Dimensions")]
        public float arenaSize = 240f;
        public int compoundCount = 8;
        public int treeCount = 90;
        public int rockCount = 45;
        public int randomSeed = 2026;

        [Header("Sky, Lighting & Atmosphere")]
        public Color skyZenithColor = new Color(0.20f, 0.56f, 0.92f);
        public Color skyHorizonColor = new Color(0.72f, 0.88f, 0.98f);
        public Color fogColor = new Color(0.74f, 0.87f, 0.96f);
        public float fogDensity = 0.0022f;

        [Header("Player Spawn")]
        public Transform playerTransform;
        public bool buildOnStart = true;

        private readonly List<Vector3> compoundCenters = new List<Vector3>();
        private Transform worldRoot;

        private void Start()
        {
            if (buildOnStart)
            {
                BuildWorld();
            }
        }

        [ContextMenu("Build Battle Royale World")]
        public void BuildWorld()
        {
            ClearExistingWorld();

            Random.InitState(randomSeed);
            worldRoot = new GameObject("BIGICO_BattleRoyale_World").transform;
            worldRoot.SetParent(transform);

            SetupSkyAndLighting();
            CreateTerrainAndPaths();
            CreateCompoundsAndCover();
            CreateTreesAndRocks();
            CreateSafeZoneVisualRing();
            PlacePlayerOnGround();
        }

        private void ClearExistingWorld()
        {
            if (worldRoot != null)
            {
                Destroy(worldRoot.gameObject);
            }
            compoundCenters.Clear();
        }

        private void SetupSkyAndLighting()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogDensity = fogDensity;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = skyZenithColor;
            RenderSettings.ambientEquatorColor = skyHorizonColor;
            RenderSettings.ambientGroundColor = new Color(0.24f, 0.36f, 0.18f);

            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                mainCam.clearFlags = CameraClearFlags.SolidColor;
                mainCam.backgroundColor = skyZenithColor;
            }

            Light sun = FindFirstObjectByType<Light>();
            if (sun == null)
            {
                GameObject sunObj = new GameObject("Sunlight");
                sunObj.transform.SetParent(worldRoot);
                sun = sunObj.AddComponent<Light>();
                sun.type = LightType.Directional;
            }

            sun.color = new Color(1.0f, 0.95f, 0.84f);
            sun.intensity = 1.35f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(46f, -32f, 0f);
        }

        private float GetTerrainHeight(float x, float z)
        {
            float nx = (x + arenaSize * 0.5f) * 0.018f + randomSeed * 0.37f;
            float nz = (z + arenaSize * 0.5f) * 0.018f + randomSeed * 0.71f;

            float baseHills = Mathf.PerlinNoise(nx, nz) * 8.5f;
            float detailRidges = (Mathf.PerlinNoise(nx * 2.6f, nz * 2.6f) - 0.5f) * 2.2f;

            // Flatten center spawn plaza for clean landing and movement
            float distFromCenter = new Vector2(x, z).magnitude;
            float flatFactor = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((distFromCenter - 18f) / 35f));

            return (baseHills + detailRidges) * flatFactor;
        }

        private void CreateTerrainAndPaths()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "BattleRoyale_Ground";
            ground.transform.SetParent(worldRoot);

            float scale = arenaSize / 10f;
            ground.transform.localScale = new Vector3(scale, 1f, scale);

            MeshFilter mf = ground.GetComponent<MeshFilter>();
            Mesh mesh = Instantiate(mf.sharedMesh);
            Vector3[] vertices = mesh.vertices;

            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 worldPt = ground.transform.TransformPoint(vertices[i]);
                worldPt.y = GetTerrainHeight(worldPt.x, worldPt.z);
                vertices[i] = ground.transform.InverseTransformPoint(worldPt);
            }

            mesh.vertices = vertices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mf.sharedMesh = mesh;

            MeshCollider mc = ground.GetComponent<MeshCollider>();
            if (mc != null)
            {
                mc.sharedMesh = mesh;
            }

            Material grassMat = CreateLitMaterial(new Color(0.23f, 0.56f, 0.22f), 0.1f);
            ground.GetComponent<MeshRenderer>().sharedMaterial = grassMat;

            // Crossroad dirt/sand paths through the map
            Material roadMat = CreateLitMaterial(new Color(0.76f, 0.65f, 0.45f), 0.05f);
            CreateRoadStrip("Road_NorthSouth", new Vector3(0f, 0.05f, 0f), new Vector3(7f, 0.12f, arenaSize * 0.92f), roadMat);
            CreateRoadStrip("Road_EastWest", new Vector3(0f, 0.05f, 0f), new Vector3(arenaSize * 0.92f, 0.12f, 7f), roadMat);
        }

        private void CreateRoadStrip(string name, Vector3 center, Vector3 size, Material mat)
        {
            GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = name;
            road.transform.SetParent(worldRoot);
            float groundY = GetTerrainHeight(center.x, center.z);
            road.transform.position = new Vector3(center.x, groundY + 0.04f, center.z);
            road.transform.localScale = size;
            road.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        private void CreateCompoundsAndCover()
        {
            Material wallMat = CreateLitMaterial(new Color(0.88f, 0.85f, 0.78f), 0.12f);
            Material roofMat = CreateLitMaterial(new Color(0.66f, 0.25f, 0.20f), 0.25f);
            Material coverMat = CreateLitMaterial(new Color(0.24f, 0.42f, 0.62f), 0.35f);

            float half = arenaSize * 0.38f;

            for (int i = 0; i < compoundCount; i++)
            {
                float cx = Random.Range(-half, half);
                float cz = Random.Range(-half, half);
                if (new Vector2(cx, cz).magnitude < 20f)
                {
                    cx += 28f;
                }

                Vector3 center = new Vector3(cx, GetTerrainHeight(cx, cz), cz);
                compoundCenters.Add(center);

                CreateOpenHouse($"Compound_House_{i + 1}", center, wallMat, roofMat);

                // Tactical cover crates/barriers around compound
                for (int c = 0; c < 3; c++)
                {
                    float angle = c * 120f + Random.Range(-20f, 20f);
                    float radius = Random.Range(9f, 14f);
                    Vector3 offset = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), 0f, Mathf.Sin(angle * Mathf.Deg2Rad)) * radius;
                    Vector3 coverPos = center + offset;
                    coverPos.y = GetTerrainHeight(coverPos.x, coverPos.z) + 0.75f;

                    GameObject crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    crate.name = $"Cover_Crate_{i + 1}_{c + 1}";
                    crate.transform.SetParent(worldRoot);
                    crate.transform.position = coverPos;
                    crate.transform.localScale = new Vector3(2.4f, 1.5f, 1.4f);
                    crate.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                    crate.GetComponent<MeshRenderer>().sharedMaterial = coverMat;
                }
            }
        }

        private void CreateOpenHouse(string houseName, Vector3 basePos, Material wallMat, Material roofMat)
        {
            GameObject house = new GameObject(houseName);
            house.transform.SetParent(worldRoot);
            house.transform.position = basePos;

            float width = 9f;
            float depth = 8f;
            float wallHeight = 3.4f;
            float thickness = 0.4f;
            float doorOpening = 2.2f;

            // Floor slab
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Floor";
            floor.transform.SetParent(house.transform);
            floor.transform.localPosition = new Vector3(0f, 0.1f, 0f);
            floor.transform.localScale = new Vector3(width, 0.2f, depth);
            floor.GetComponent<MeshRenderer>().sharedMaterial = wallMat;

            // Back wall
            CreateBoxPart(house.transform, "Wall_Back", new Vector3(0f, wallHeight * 0.5f, depth * 0.5f), new Vector3(width, wallHeight, thickness), wallMat);

            // Left & Right walls
            CreateBoxPart(house.transform, "Wall_Left", new Vector3(-width * 0.5f, wallHeight * 0.5f, 0f), new Vector3(thickness, wallHeight, depth), wallMat);
            CreateBoxPart(house.transform, "Wall_Right", new Vector3(width * 0.5f, wallHeight * 0.5f, 0f), new Vector3(thickness, wallHeight, depth), wallMat);

            // Front wall split around doorway opening so player can enter
            float sideSpan = (width - doorOpening) * 0.5f;
            CreateBoxPart(house.transform, "Wall_Front_Left", new Vector3(-(doorOpening * 0.5f + sideSpan * 0.5f), wallHeight * 0.5f, -depth * 0.5f), new Vector3(sideSpan, wallHeight, thickness), wallMat);
            CreateBoxPart(house.transform, "Wall_Front_Right", new Vector3(doorOpening * 0.5f + sideSpan * 0.5f, wallHeight * 0.5f, -depth * 0.5f), new Vector3(sideSpan, wallHeight, thickness), wallMat);
            CreateBoxPart(house.transform, "Wall_Front_Lintel", new Vector3(0f, wallHeight - 0.35f, -depth * 0.5f), new Vector3(doorOpening, 0.7f, thickness), wallMat);

            // Sloped/flat roof deck
            GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "Roof";
            roof.transform.SetParent(house.transform);
            roof.transform.localPosition = new Vector3(0f, wallHeight + 0.25f, 0f);
            roof.transform.localScale = new Vector3(width + 0.8f, 0.35f, depth + 0.8f);
            roof.GetComponent<MeshRenderer>().sharedMaterial = roofMat;
        }

        private void CreateBoxPart(Transform parent, string partName, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = partName;
            part.transform.SetParent(parent);
            part.transform.localPosition = localPos;
            part.transform.localScale = localScale;
            part.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        private void CreateTreesAndRocks()
        {
            Material trunkMat = CreateLitMaterial(new Color(0.36f, 0.22f, 0.12f), 0.05f);
            Material canopyMat = CreateLitMaterial(new Color(0.14f, 0.45f, 0.16f), 0.15f);
            Material rockMat = CreateLitMaterial(new Color(0.46f, 0.48f, 0.50f), 0.1f);

            float half = arenaSize * 0.45f;

            for (int i = 0; i < treeCount; i++)
            {
                float x = Random.Range(-half, half);
                float z = Random.Range(-half, half);
                Vector3 pos = new Vector3(x, GetTerrainHeight(x, z), z);

                if (IsNearCompound(pos, 11f)) continue;

                GameObject tree = new GameObject($"Tree_{i + 1}");
                tree.transform.SetParent(worldRoot);
                tree.transform.position = pos;

                float scale = Random.Range(0.85f, 1.35f);

                GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Trunk";
                trunk.transform.SetParent(tree.transform);
                trunk.transform.localPosition = new Vector3(0f, 1.6f * scale, 0f);
                trunk.transform.localScale = new Vector3(0.42f * scale, 1.6f * scale, 0.42f * scale);
                trunk.GetComponent<MeshRenderer>().sharedMaterial = trunkMat;

                GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name = "Canopy";
                crown.transform.SetParent(tree.transform);
                crown.transform.localPosition = new Vector3(0f, 4.1f * scale, 0f);
                crown.transform.localScale = new Vector3(3.2f * scale, 2.8f * scale, 3.2f * scale);
                crown.GetComponent<MeshRenderer>().sharedMaterial = canopyMat;
            }

            for (int r = 0; r < rockCount; r++)
            {
                float x = Random.Range(-half, half);
                float z = Random.Range(-half, half);
                float y = GetTerrainHeight(x, z);

                GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                rock.name = $"Rock_{r + 1}";
                rock.transform.SetParent(worldRoot);
                float sx = Random.Range(1.4f, 3.8f);
                float sy = Random.Range(0.9f, 2.2f);
                float sz = Random.Range(1.4f, 3.6f);
                rock.transform.position = new Vector3(x, y + sy * 0.35f, z);
                rock.transform.localScale = new Vector3(sx, sy, sz);
                rock.transform.rotation = Quaternion.Euler(Random.Range(-15f, 15f), Random.Range(0f, 360f), Random.Range(-15f, 15f));
                rock.GetComponent<MeshRenderer>().sharedMaterial = rockMat;
            }
        }

        private bool IsNearCompound(Vector3 point, float minDistance)
        {
            for (int i = 0; i < compoundCenters.Count; i++)
            {
                Vector2 a = new Vector2(point.x, point.z);
                Vector2 b = new Vector2(compoundCenters[i].x, compoundCenters[i].z);
                if (Vector2.Distance(a, b) < minDistance)
                {
                    return true;
                }
            }
            return false;
        }

        private void CreateSafeZoneVisualRing()
        {
            GameObject ring = new GameObject("SafeZone_VisualRing");
            ring.transform.SetParent(worldRoot);

            LineRenderer lr = ring.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.loop = true;
            lr.positionCount = 72;
            lr.startWidth = 0.6f;
            lr.endWidth = 0.6f;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = new Color(0.25f, 0.78f, 1.0f, 0.9f);
            lr.endColor = new Color(0.25f, 0.78f, 1.0f, 0.9f);

            float radius = arenaSize * 0.42f;
            for (int i = 0; i < 72; i++)
            {
                float angle = (i / 72f) * Mathf.PI * 2f;
                float x = Mathf.Cos(angle) * radius;
                float z = Mathf.Sin(angle) * radius;
                float y = GetTerrainHeight(x, z) + 0.4f;
                lr.SetPosition(i, new Vector3(x, y, z));
            }
        }

        private void PlacePlayerOnGround()
        {
            if (playerTransform == null) return;

            float groundY = GetTerrainHeight(0f, 0f);
            CharacterController cc = playerTransform.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            playerTransform.position = new Vector3(0f, groundY + 1.2f, 0f);

            if (cc != null) cc.enabled = true;
        }

        private Material CreateLitMaterial(Color color, float smoothness)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }
            Material mat = new Material(shader);
            mat.color = color;
            if (mat.HasProperty("_Smoothness"))
            {
                mat.SetFloat("_Smoothness", smoothness);
            }
            return mat;
        }
    }
}

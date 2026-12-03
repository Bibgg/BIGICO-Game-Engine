using UnityEngine;

namespace BIGICO
{
    public class BattleRoyaleArenaMapBuilder : MonoBehaviour
    {
        [Header("Landmark Layout")]
        public float arenaRadius = 78f;
        public int pillarCount = 12;

        private Transform arenaGroup;

        private void Awake()
        {
            BuildArenaLandmarks();
        }

        [ContextMenu("Build Arena Landmarks")]
        public void BuildArenaLandmarks()
        {
            GameObject existing = GameObject.Find("BIGICO_Arena_Landmarks");
            if (existing != null)
            {
                Destroy(existing);
            }

            GameObject group = new GameObject("BIGICO_Arena_Landmarks");
            arenaGroup = group.transform;

            BuildCenterWatchTower();
            BuildPerimeterPillars();
            BuildJumpPads();
        }

        private void BuildCenterWatchTower()
        {
            Material deckMat = CreateLitMaterial(new Color(0.20f, 0.24f, 0.32f), 0.3f, 0.35f);
            Material trimMat = CreateLitMaterial(new Color(0.96f, 0.52f, 0.08f), 0.45f, 0.2f);
            Material glowMat = CreateLitMaterial(new Color(0.14f, 0.88f, 1.0f), 0.8f, 0.1f, new Color(0.14f, 0.88f, 1.0f) * 1.1f);

            GameObject tower = new GameObject("BIBGG_Center_WatchTower");
            tower.transform.SetParent(arenaGroup);
            tower.transform.position = new Vector3(0f, 0f, 11f);

            // Base platform
            CreateBox(tower.transform, "Base_Pad", new Vector3(0f, 0.3f, 0f), new Vector3(9f, 0.6f, 9f), deckMat);

            // Four corner support columns
            float offset = 3.6f;
            float height = 7.5f;
            CreateBox(tower.transform, "Col_FL", new Vector3(-offset, height * 0.5f, offset), new Vector3(0.6f, height, 0.6f), trimMat);
            CreateBox(tower.transform, "Col_FR", new Vector3(offset, height * 0.5f, offset), new Vector3(0.6f, height, 0.6f), trimMat);
            CreateBox(tower.transform, "Col_BL", new Vector3(-offset, height * 0.5f, -offset), new Vector3(0.6f, height, 0.6f), trimMat);
            CreateBox(tower.transform, "Col_BR", new Vector3(offset, height * 0.5f, -offset), new Vector3(0.6f, height, 0.6f), trimMat);

            // Upper sniper/overwatch deck + canopy roof
            CreateBox(tower.transform, "Upper_Deck", new Vector3(0f, height, 0f), new Vector3(8.4f, 0.5f, 8.4f), deckMat);
            CreateBox(tower.transform, "Canopy_Roof", new Vector3(0f, height + 3.4f, 0f), new Vector3(9.4f, 0.4f, 9.4f), trimMat);

            // Glowing beacon core on top
            GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            beacon.name = "Tower_Beacon_Core";
            beacon.transform.SetParent(tower.transform);
            beacon.transform.localPosition = new Vector3(0f, height + 4.3f, 0f);
            beacon.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
            beacon.GetComponent<Renderer>().sharedMaterial = glowMat;
            Destroy(beacon.GetComponent<Collider>());
        }

        private void BuildPerimeterPillars()
        {
            Material pillarMat = CreateLitMaterial(new Color(0.26f, 0.30f, 0.38f), 0.25f, 0.3f);
            Material capMat = CreateLitMaterial(new Color(0.96f, 0.52f, 0.08f), 0.4f, 0.2f);

            for (int i = 0; i < pillarCount; i++)
            {
                float angle = (i / (float)pillarCount) * Mathf.PI * 2f;
                float x = Mathf.Cos(angle) * arenaRadius;
                float z = Mathf.Sin(angle) * arenaRadius;

                GameObject pillar = new GameObject($"Arena_Pillar_{i + 1}");
                pillar.transform.SetParent(arenaGroup);
                pillar.transform.position = new Vector3(x, 0f, z);
                pillar.transform.LookAt(new Vector3(0f, 0f, 0f));

                CreateBox(pillar.transform, "Shaft", new Vector3(0f, 3.5f, 0f), new Vector3(1.8f, 7f, 1.8f), pillarMat);
                CreateBox(pillar.transform, "Cap", new Vector3(0f, 7.3f, 0f), new Vector3(2.3f, 0.6f, 2.3f), capMat);
            }
        }

        private void BuildJumpPads()
        {
            Material padMat = CreateLitMaterial(new Color(0.14f, 0.88f, 1.0f), 0.75f, 0.2f, new Color(0.14f, 0.88f, 1.0f) * 1.2f);
            Vector3[] positions = new Vector3[]
            {
                new Vector3(14f, 0.1f, 0f),
                new Vector3(-14f, 0.1f, 0f),
                new Vector3(0f, 0.1f, -18f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pad.name = $"Launch_Pad_{i + 1}";
                pad.transform.SetParent(arenaGroup);
                pad.transform.position = positions[i];
                pad.transform.localScale = new Vector3(3.2f, 0.12f, 3.2f);
                pad.GetComponent<Renderer>().sharedMaterial = padMat;
            }
        }

        private void CreateBox(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent);
            box.transform.localPosition = localPos;
            box.transform.localScale = localScale;
            box.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private Material CreateLitMaterial(Color color, float smoothness, float metallic, Color? emission = null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            mat.SetFloat("_Glossiness", smoothness);
            mat.SetFloat("_Metallic", metallic);
            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
            }
            return mat;
        }
    }
}

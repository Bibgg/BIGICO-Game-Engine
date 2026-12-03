using UnityEngine;

namespace BIGICO
{
    public class BibggCharacterRig : MonoBehaviour
    {
        [Header("Bibgg Distinct Identity")]
        public string characterCodename = "BIBGG-VANGUARD";
        public Color armorPrimaryColor = new Color(0.11f, 0.14f, 0.22f);
        public Color armorAccentColor = new Color(0.96f, 0.52f, 0.08f);
        public Color energyCoreColor = new Color(0.14f, 0.88f, 1.0f);
        public Color capeClothColor = new Color(0.62f, 0.12f, 0.18f);

        private Transform rigRoot;
        private Transform leftArm;
        private Transform rightArm;
        private Transform leftLeg;
        private Transform rightLeg;
        private Transform tacticalCape;
        private Transform chestCore;
        private FreeFirePlayerController controller;
        private float stridePhase;

        private void Awake()
        {
            controller = GetComponent<FreeFirePlayerController>();
            BuildDistinctCharacterMesh();
        }

        private void Update()
        {
            AnimateRig();
        }

        public void BuildDistinctCharacterMesh()
        {
            Transform existing = transform.Find("BIBGG_Character_Rig");
            if (existing != null)
            {
                Destroy(existing.gameObject);
            }

            GameObject rootObj = new GameObject("BIBGG_Character_Rig");
            rootObj.transform.SetParent(transform, false);
            rigRoot = rootObj.transform;

            Material armorMat = CreateLitMaterial(armorPrimaryColor, 0.35f, 0.45f);
            Material trimMat = CreateLitMaterial(armorAccentColor, 0.4f, 0.25f);
            Material visorMat = CreateLitMaterial(energyCoreColor, 0.85f, 0.1f, energyCoreColor * 1.4f);
            Material capeMat = CreateLitMaterial(capeClothColor, 0.15f, 0.05f);
            Material jointMat = CreateLitMaterial(new Color(0.24f, 0.26f, 0.30f), 0.2f, 0.5f);

            // Torso armored vest
            GameObject torso = CreatePart(PrimitiveType.Cube, "Torso_Vest", rigRoot, new Vector3(0f, 1.18f, 0f), new Vector3(0.68f, 0.66f, 0.38f), armorMat);

            // Shoulder pauldrons (distinct silhouette from plain military/survivor look)
            CreatePart(PrimitiveType.Cube, "Left_Pauldron", rigRoot, new Vector3(-0.46f, 1.42f, 0f), new Vector3(0.32f, 0.26f, 0.44f), trimMat);
            CreatePart(PrimitiveType.Cube, "Right_Pauldron", rigRoot, new Vector3(0.46f, 1.42f, 0f), new Vector3(0.32f, 0.26f, 0.44f), trimMat);

            // Glowing Bibgg chest energy core
            GameObject coreObj = CreatePart(PrimitiveType.Sphere, "Bibgg_Energy_Core", torso.transform, new Vector3(0f, 0.04f, 0.21f), new Vector3(0.18f, 0.18f, 0.12f), visorMat);
            chestCore = coreObj.transform;

            // Back thruster pack + short tactical scarf/cape
            CreatePart(PrimitiveType.Cube, "Thruster_Pack", rigRoot, new Vector3(0f, 1.22f, -0.28f), new Vector3(0.46f, 0.44f, 0.22f), jointMat);
            CreatePart(PrimitiveType.Cylinder, "Nozzle_Left", rigRoot, new Vector3(-0.14f, 0.98f, -0.31f), new Vector3(0.11f, 0.12f, 0.11f), trimMat);
            CreatePart(PrimitiveType.Cylinder, "Nozzle_Right", rigRoot, new Vector3(0.14f, 0.98f, -0.31f), new Vector3(0.11f, 0.12f, 0.11f), trimMat);

            GameObject capePivot = new GameObject("Tactical_Cape_Pivot");
            capePivot.transform.SetParent(rigRoot, false);
            capePivot.transform.localPosition = new Vector3(0f, 1.44f, -0.21f);
            tacticalCape = capePivot.transform;
            CreatePart(PrimitiveType.Cube, "Cape_Cloth", capePivot.transform, new Vector3(0f, -0.42f, -0.05f), new Vector3(0.56f, 0.84f, 0.05f), capeMat);

            // Head + angular tactical helmet + glowing visor
            GameObject headPivot = new GameObject("Head_Pivot");
            headPivot.transform.SetParent(rigRoot, false);
            headPivot.transform.localPosition = new Vector3(0f, 1.66f, 0f);

            CreatePart(PrimitiveType.Sphere, "Head_Base", headPivot.transform, Vector3.zero, new Vector3(0.42f, 0.44f, 0.42f), armorMat);
            CreatePart(PrimitiveType.Cube, "Helmet_Crest", headPivot.transform, new Vector3(0f, 0.24f, -0.02f), new Vector3(0.10f, 0.16f, 0.48f), trimMat);
            CreatePart(PrimitiveType.Cube, "Neon_Visor", headPivot.transform, new Vector3(0f, 0.02f, 0.18f), new Vector3(0.38f, 0.12f, 0.12f), visorMat);

            // Articulated Limbs for Walk / Jog / Sprint / Crouch motion
            leftArm = CreateLimb("Left_Arm", rigRoot, new Vector3(-0.46f, 1.32f, 0f), new Vector3(0.20f, 0.56f, 0.20f), new Vector3(0f, -0.24f, 0f), jointMat);
            rightArm = CreateLimb("Right_Arm", rigRoot, new Vector3(0.46f, 1.32f, 0f), new Vector3(0.20f, 0.56f, 0.20f), new Vector3(0f, -0.24f, 0f), jointMat);
            leftLeg = CreateLimb("Left_Leg", rigRoot, new Vector3(-0.18f, 0.84f, 0f), new Vector3(0.23f, 0.78f, 0.23f), new Vector3(0f, -0.38f, 0f), armorMat);
            rightLeg = CreateLimb("Right_Leg", rigRoot, new Vector3(0.18f, 0.84f, 0f), new Vector3(0.23f, 0.78f, 0.23f), new Vector3(0f, -0.38f, 0f), armorMat);
        }

        private Transform CreateLimb(string name, Transform parent, Vector3 pivotLocalPos, Vector3 size, Vector3 meshOffset, Material mat)
        {
            GameObject pivot = new GameObject($"{name}_Pivot");
            pivot.transform.SetParent(parent, false);
            pivot.transform.localPosition = pivotLocalPos;

            CreatePart(PrimitiveType.Cube, name, pivot.transform, meshOffset, size, mat);
            return pivot.transform;
        }

        private GameObject CreatePart(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject obj = GameObject.CreatePrimitive(type);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = localPos;
            obj.transform.localScale = localScale;
            obj.GetComponent<Renderer>().sharedMaterial = mat;
            Collider col = obj.GetComponent<Collider>();
            if (col != null)
            {
                Destroy(col);
            }
            return obj;
        }

        private void AnimateRig()
        {
            if (rigRoot == null) return;

            float speedNorm = controller != null ? controller.NormalizedSpeed : 0f;
            bool crouching = controller != null && controller.IsCrouching;
            bool sprinting = controller != null && controller.IsSprinting;

            // Smooth crouch scale on visual rig
            float targetScaleY = crouching ? 0.64f : 1.0f;
            float currentY = Mathf.Lerp(rigRoot.localScale.y, targetScaleY, Time.deltaTime * 12f);
            rigRoot.localScale = new Vector3(1f, currentY, 1f);

            // Forward lean when sprinting
            float targetPitch = sprinting ? 14f : (crouching ? 8f : 0f);
            rigRoot.localRotation = Quaternion.Lerp(rigRoot.localRotation, Quaternion.Euler(targetPitch, 0f, 0f), Time.deltaTime * 10f);

            // Limb swing & cape flutter
            float swingFreq = sprinting ? 15f : (speedNorm > 0.05f ? 9.5f : 2.2f);
            float swingAmp = speedNorm > 0.05f ? Mathf.Lerp(18f, 52f, speedNorm) : 3f;
            stridePhase += Time.deltaTime * swingFreq;

            float swing = Mathf.Sin(stridePhase) * swingAmp;
            if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(-swing * 0.75f, 0f, sprinting ? -14f : 0f);
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(swing * 0.75f, 0f, sprinting ? 14f : 0f);

            if (tacticalCape != null)
            {
                float capeFlutter = Mathf.Cos(stridePhase * 1.3f) * (sprinting ? 18f : 6f);
                float capeLift = sprinting ? 36f : (speedNorm > 0.05f ? 18f : 6f);
                tacticalCape.localRotation = Quaternion.Euler(capeLift + capeFlutter, 0f, 0f);
            }

            if (chestCore != null)
            {
                float pulse = 1f + Mathf.Sin(Time.time * (sprinting ? 10f : 4f)) * 0.12f;
                chestCore.localScale = new Vector3(0.18f * pulse, 0.18f * pulse, 0.12f);
            }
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

using UnityEngine;

namespace BIGICO
{
    public class BibggCharacterVariantSwitcher : MonoBehaviour
    {
        public enum CharacterStyle
        {
            VanguardOrange,
            ShadowPulse,
            HighlandEmerald
        }

        public CharacterStyle activeStyle = CharacterStyle.VanguardOrange;
        public BibggCharacterRig characterRig;

        private void Awake()
        {
            if (characterRig == null)
            {
                characterRig = GetComponent<BibggCharacterRig>();
                if (characterRig == null)
                {
                    characterRig = gameObject.AddComponent<BibggCharacterRig>();
                }
            }
            ApplyStyle(activeStyle);
        }

        [ContextMenu("Cycle Character Style")]
        public void CycleStyle()
        {
            int next = ((int)activeStyle + 1) % System.Enum.GetValues(typeof(CharacterStyle)).Length;
            ApplyStyle((CharacterStyle)next);
        }

        public void ApplyStyle(CharacterStyle style)
        {
            activeStyle = style;
            if (characterRig == null) return;

            switch (style)
            {
                case CharacterStyle.VanguardOrange:
                    characterRig.characterCodename = "BIBGG-VANGUARD";
                    characterRig.armorPrimaryColor = new Color(0.11f, 0.14f, 0.22f);
                    characterRig.armorAccentColor = new Color(0.96f, 0.52f, 0.08f);
                    characterRig.energyCoreColor = new Color(0.14f, 0.88f, 1.0f);
                    characterRig.capeClothColor = new Color(0.62f, 0.12f, 0.18f);
                    break;

                case CharacterStyle.ShadowPulse:
                    characterRig.characterCodename = "BIBGG-SHADOW";
                    characterRig.armorPrimaryColor = new Color(0.10f, 0.10f, 0.14f);
                    characterRig.armorAccentColor = new Color(0.68f, 0.20f, 0.96f);
                    characterRig.energyCoreColor = new Color(0.95f, 0.28f, 0.78f);
                    characterRig.capeClothColor = new Color(0.22f, 0.12f, 0.36f);
                    break;

                case CharacterStyle.HighlandEmerald:
                    characterRig.characterCodename = "BIBGG-HIGHLAND";
                    characterRig.armorPrimaryColor = new Color(0.12f, 0.22f, 0.18f);
                    characterRig.armorAccentColor = new Color(0.16f, 0.85f, 0.46f);
                    characterRig.energyCoreColor = new Color(0.98f, 0.78f, 0.16f);
                    characterRig.capeClothColor = new Color(0.10f, 0.42f, 0.28f);
                    break;
            }

            characterRig.BuildDistinctCharacterMesh();
        }
    }
}

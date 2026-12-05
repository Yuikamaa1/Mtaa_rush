using UnityEngine;

public class TrainColorRandomizer : MonoBehaviour
{
    [System.Serializable]
    public struct MultiColorScheme
    {
        public string schemeName;
        [Tooltip("Element 0 = Primary Body, Element 1 = Stripe/Accent, Element 2 = Roof/Trim, etc.")]
        public Color[] slotColors;
    }

    [Header("Multi-Color Paint Schemes")]
    public MultiColorScheme[] colorSchemes = new MultiColorScheme[]
    {
        new MultiColorScheme
        {
            schemeName = "Classic Cargo (Brown / Yellow Stripe / Dark Roof)",
            slotColors = new Color[]
            {
                new Color(0.55f, 0.35f, 0.22f), // Slot 0: Brown body
                new Color(0.95f, 0.78f, 0.15f), // Slot 1: Yellow accent stripe
                new Color(0.25f, 0.25f, 0.28f), // Slot 2: Dark grey roof/trim
                new Color(0.15f, 0.15f, 0.15f)  // Slot 3: Dark undercarriage
            }
        },
        new MultiColorScheme
        {
            schemeName = "Metro Commuter (Steel Blue / White Stripe / Silver Roof)",
            slotColors = new Color[]
            {
                new Color(0.20f, 0.45f, 0.75f), // Slot 0: Blue body
                new Color(0.95f, 0.95f, 0.95f), // Slot 1: White stripe
                new Color(0.70f, 0.72f, 0.75f), // Slot 2: Silver roof
                new Color(0.15f, 0.15f, 0.15f)  // Slot 3: Dark undercarriage
            }
        },
        new MultiColorScheme
        {
            schemeName = "Express Red (Crimson / Gold Stripe / Charcoal Roof)",
            slotColors = new Color[]
            {
                new Color(0.75f, 0.20f, 0.20f), // Slot 0: Red body
                new Color(0.95f, 0.70f, 0.15f), // Slot 1: Gold accent
                new Color(0.22f, 0.22f, 0.24f), // Slot 2: Charcoal roof
                new Color(0.15f, 0.15f, 0.15f)  // Slot 3: Dark undercarriage
            }
        }
    };

    [Tooltip("Drag wheel objects here so they stay dark/untouched")]
    public MeshRenderer[] ignoredParts;

    private MeshRenderer[] trainRenderers;
    private MaterialPropertyBlock propBlock;

    void Awake()
    {
        trainRenderers = GetComponentsInChildren<MeshRenderer>();
        propBlock = new MaterialPropertyBlock();
    }

    void Start()
    {
        ApplyRandomShade();
    }

    public void ApplyRandomShade()
    {
        if (colorSchemes.Length == 0 || trainRenderers == null) return;

        // Pick one multi-color scheme for the whole train
        MultiColorScheme chosenScheme = colorSchemes[Random.Range(0, colorSchemes.Length)];
        if (chosenScheme.slotColors == null || chosenScheme.slotColors.Length == 0) return;

        foreach (MeshRenderer renderer in trainRenderers)
        {
            if (IsIgnored(renderer)) continue;

            // Loop through every separate material slot on this mesh (Element 0, Element 1, etc.)
            int materialCount = renderer.sharedMaterials.Length;
            for (int i = 0; i < materialCount; i++)
            {
                // Match slot index to the scheme's color array (wraps around if there are extra slots)
                Color slotColor = chosenScheme.slotColors[i % chosenScheme.slotColors.Length];

                renderer.GetPropertyBlock(propBlock, i);
                propBlock.SetColor("_BaseColor", slotColor);
                propBlock.SetColor("_Color", slotColor);
                renderer.SetPropertyBlock(propBlock, i);
            }
        }
    }

    private bool IsIgnored(MeshRenderer renderer)
    {
        if (ignoredParts == null) return false;
        foreach (MeshRenderer ignored in ignoredParts)
        {
            if (ignored == renderer) return true;
        }
        return false;
    }
}
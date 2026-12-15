using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// "The garden built over many visits": the building keeper, the placement panel, the day atmosphere,
/// the evening lantern and the extra end-card button and sentence. Everything it creates lives under
/// the roots that the builder deletes on every run, so the build stays idempotent.
/// </summary>
public static partial class GardenSceneBuilder
{
    private static readonly Color ButtonOrange = new Color(0.85f, 0.52f, 0.2f);
    private static readonly Color GiftColor = new Color(0.72f, 0.36f, 0.26f);
    private static readonly Color LanternGlowColor = new Color(1f, 0.85f, 0.45f);
    private static readonly Vector3 EveningLanternPosition = new Vector3(2.85f, -2.35f, 0.4f);

    private static void BuildBuilding(Transform controllers, SeedPuzzle puzzle)
    {
        PrepareBuildingMaterials();

        var endView = Object.FindFirstObjectByType<EndPanelView>(FindObjectsInactive.Include);
        var loader = Object.FindFirstObjectByType<LevelLoader>();
        Transform ui = endView.transform;
        var hud = ui.GetComponent<ResponsiveHud>();
        var entries = new List<ResponsiveHud.Entry>(hud.entries);

        PiecePlacementView placement = BuildPlacementPanel(ui, entries);
        Renderer glow = BuildEveningLantern(out Light lanternLight);

        var keeper = controllers.gameObject.AddComponent<GardenBuildKeeper>();
        Set(keeper, "puzzle", puzzle);
        Set(keeper, "placementView", placement);
        Set(keeper, "solidMaterial", Materials["White"]);
        Set(keeper, "glassMaterial", Materials["Glass"]);
        Set(keeper, "glowMaterial", Materials["LanternGlow"]);

        HebrewLabel visitLine = Label(ui, "Visit line", 34, Cream, new Vector2(0.5f, 0f), new Vector2(0f, 22f),
            new Vector2(700f, 44f), 40);
        var atmosphere = controllers.gameObject.AddComponent<DayAtmosphere>();
        Set(atmosphere, "gameCamera", Camera.main);
        Set(atmosphere, "sun", FindDirectionalLight());
        Set(atmosphere, "keeper", keeper);
        Set(atmosphere, "sky", Object.FindFirstObjectByType<SkyBodies>(FindObjectsInactive.Include));
        Set(atmosphere, "visitLine", visitLine);
        Set(atmosphere, "lanternGlow", glow);
        Set(atmosphere, "lanternLight", lanternLight);

        Set(endView, "buildKeeper", keeper);
        var narrator = Object.FindFirstObjectByType<NarratorView>(FindObjectsInactive.Include);
        if (narrator != null) Set(narrator, "buildKeeper", keeper);

        BuildEndCardExtras(endView, loader, placement, entries);

        hud.entries = entries.ToArray();
        EditorUtility.SetDirty(hud);
    }

    private static void PrepareBuildingMaterials()
    {
        Make("LanternGlow", LanternGlowColor, 0.3f, LanternGlowColor * 2f);

        // Translucent glass for the greenhouse (URP Lit set to the transparent surface type).
        Make("Glass", new Color(0.75f, 0.92f, 1f, 0.35f), 0.8f);
        Material glass = Materials["Glass"];
        glass.SetFloat("_Surface", 1f);
        glass.SetFloat("_Blend", 0f);
        glass.SetOverrideTag("RenderType", "Transparent");
        glass.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        glass.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        glass.SetInt("_ZWrite", 0);
        glass.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        glass.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        glass.SetShaderPassEnabled("ShadowCaster", false);
        EditorUtility.SetDirty(glass);
    }

    /// <summary>The panel where the player chooses a place for the new piece. It sits above the lawn rows.</summary>
    private static PiecePlacementView BuildPlacementPanel(Transform ui, List<ResponsiveHud.Entry> entries)
    {
        Vector2 size = new Vector2(980f, 900f);
        Image card = Card(ui, "Placement panel", Center, Center, new Vector2(0f, 420f), size, Cream);
        card.raycastTarget = true;
        HebrewLabel title = Label(card.transform, "Title", 58, InkGreen, new Vector2(0.5f, 1f), new Vector2(0f, -120f),
            new Vector2(900f, 160f), 22);

        RectTransform slots = Rect(card.transform, "Slots", Center, Center, new Vector2(0f, -10f), new Vector2(900f, 520f));
        var grid = slots.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(200f, 240f);
        grid.spacing = new Vector2(20f, 20f);
        grid.childAlignment = TextAnchor.MiddleCenter;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 4;
        Button template = MakeButton(slots, "Slot template", Center, Vector2.zero, new Vector2(200f, 240f), ButtonGreen, "מקום", 44);
        var templateLabel = new SerializedObject(template.GetComponentInChildren<HebrewLabel>());
        templateLabel.FindProperty("maxCharsPerLine").intValue = 8;
        templateLabel.ApplyModifiedPropertiesWithoutUndo();
        template.gameObject.SetActive(false);

        Button later = MakeButton(card.transform, "Later button", new Vector2(0.5f, 0f), new Vector2(0f, 100f),
            new Vector2(560f, 130f), ButtonBrown, "אחר כך", 56);

        Responsive(entries, card.rectTransform, Center, Center, new Vector2(0f, 90f), size, 0.75f);
        card.gameObject.SetActive(false);

        var view = ui.gameObject.AddComponent<PiecePlacementView>();
        Set(view, "panel", card.gameObject);
        Set(view, "title", title);
        Set(view, "slotTemplate", template);
        Set(view, "laterButton", later);
        Set(view, "laterLabel", later.GetComponentInChildren<HebrewLabel>());
        return view;
    }

    /// <summary>A lantern post at the right edge of the lawn. DayAtmosphere makes it glow after enough visits.</summary>
    private static Renderer BuildEveningLantern(out Light lanternLight)
    {
        Transform garden = GameObject.Find("Garden").transform;
        Transform lantern = Group(garden, "Evening lantern", EveningLanternPosition);
        Prim(PrimitiveType.Cylinder, lantern, "Post", new Vector3(0f, 0.5f, 0f), new Vector3(0.07f, 0.5f, 0.07f), "Black");
        Prim(PrimitiveType.Cylinder, lantern, "Base", new Vector3(0f, 0.03f, 0f), new Vector3(0.24f, 0.03f, 0.24f), "Black");
        GameObject glow = Prim(PrimitiveType.Sphere, lantern, "Glow", new Vector3(0f, 1.1f, 0f), Vector3.one * 0.32f, "LanternGlow");
        Prim(PrimitiveType.Cylinder, lantern, "Cap", new Vector3(0f, 1.3f, 0f), new Vector3(0.22f, 0.025f, 0.22f), "Black");

        var lightObject = new GameObject("Lantern light");
        lightObject.transform.SetParent(lantern, false);
        lightObject.transform.localPosition = new Vector3(0f, 1.1f, -0.4f);
        lanternLight = lightObject.AddComponent<Light>();
        lanternLight.type = LightType.Point;
        lanternLight.color = LanternGlowColor;
        lanternLight.range = 3f;
        lanternLight.shadows = LightShadows.None;
        return glow.GetComponent<Renderer>();
    }

    private static Light FindDirectionalLight()
    {
        foreach (Light candidate in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (candidate.type == LightType.Directional) return candidate;
        }
        return null;
    }

    /// <summary>Adds the gift sentence and the "next visit" button, and makes the end card taller to hold them.</summary>
    private static void BuildEndCardExtras(EndPanelView endView, LevelLoader loader, PiecePlacementView placement,
        List<ResponsiveHud.Entry> entries)
    {
        var panel = new SerializedObject(endView).FindProperty("panel").objectReferenceValue as GameObject;
        var card = (RectTransform)panel.transform.Find("Card");
        Vector2 taller = new Vector2(940f, 1160f);
        card.sizeDelta = taller;
        foreach (ResponsiveHud.Entry entry in entries)
        {
            if (entry.rect != card) continue;
            entry.portrait.size = taller;
            entry.landscape.size = taller;
        }

        // Re-spread the card from the top: summary, advice, gift, then three buttons from the bottom.
        var summary = (RectTransform)card.Find("Summary");
        summary.anchoredPosition = new Vector2(0f, -150f);
        summary.sizeDelta = new Vector2(860f, 220f);
        ((RectTransform)card.Find("Advice")).anchoredPosition = new Vector2(0f, 110f);
        ((RectTransform)card.Find("Menu button")).anchoredPosition = new Vector2(0f, 110f);
        ((RectTransform)card.Find("Again button")).anchoredPosition = new Vector2(0f, 280f);

        HebrewLabel gift = Label(card, "Gift", 46, GiftColor, Center, new Vector2(0f, 250f), new Vector2(860f, 140f), 30);
        Button next = MakeButton(card, "Next button", new Vector2(0.5f, 0f), new Vector2(0f, 450f),
            new Vector2(620f, 140f), ButtonOrange, "לביקור הבא", 64);

        Set(endView, "nextButton", next);
        Set(endView, "levelLoader", loader);
        Set(endView, "gift", gift);
        Set(endView, "placement", placement);
    }
}

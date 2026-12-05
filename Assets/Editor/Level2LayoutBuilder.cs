// Editor-only helper (not part of the game): Tools > Rise of Icarus > Build Level 2 Layout
// Places the Level 2 rooftops, spike pit, aqueduct, market, arena and gate from the plan,
// plus still sprites for the Hoplites, Archers, Helion and the workbench. No gameplay scripts.
// Everything goes under one object, "Level 2 Layout". Ctrl+Z undoes the whole build in one step.
// You can delete this file once the level is built.
using UnityEditor;
using UnityEngine;

public static class Level2LayoutBuilder
{
    const string ART = "Assets/Art/Level2/";
    const string CHR = "Assets/Art/Characters/";

    // Plan coordinates: roof A's top is y 0 and its left edge is x 0.
    // The root is moved so that lines up with your existing roof (top at y -3.07) and Icarus (x -6.46).
    static readonly Vector3 ROOT_POS = new Vector3(-8.5f, -3.07f, 0f);

    [MenuItem("Tools/Rise of Icarus/Build Level 2 Layout")]
    static void Build()
    {
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Build Level 2 Layout");

        EnsureTag("Pillar");
        int ground = LayerMask.NameToLayer("Ground");
        if (ground < 0) ground = 0;

        // remove an older build so the menu can be run again
        GameObject old = GameObject.Find("Level 2 Layout");
        if (old != null) Undo.DestroyObjectImmediate(old);

        // hide the old single 200-wide roof (it would fill the gaps); it is only hidden, not deleted
        foreach (GameObject go in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
            if (go.name == "tile_ground_roof" && go.activeSelf)
            {
                Undo.RecordObject(go, "Hide old roof");
                go.SetActive(false);
            }

        // ---------------------------------------------------------------- sprites + import settings
        Vector2 C = new Vector2(0.5f, 0.5f), B = new Vector2(0.5f, 0f);
        Sprite roof = Prep(ART + "tile_ground_roof.png", C, true);
        Sprite spikes = Prep(ART + "hazard_bronze_spikes.png", C, true);
        Sprite awning = Prep(ART + "platform_market_awning.png", C, true);
        Sprite arch = Prep(ART + "prop_aqueduct_arch.png", C, false);
        Sprite gate = Prep(ART + "prop_city_gate.png", B, false);
        Sprite pots = Prep(ART + "prop_clay_pots.png", B, false);
        Sprite stall = Prep(ART + "prop_market_stall.png", B, false);
        Sprite banner = Prep(ART + "prop_sun_banner.png", B, false);
        Sprite column = Prep(ART + "wall_marble_column.png", B, false);
        Sprite hoplite = Prep(CHR + "solar_hoplite_idle_01.png", new Vector2(0.5f, 0.059f), false);
        Sprite archer = Prep(CHR + "laurel_archer_idle_01.png", new Vector2(0.5f, 0.094f), false);
        Sprite helion = Prep(CHR + "captain_helion_idle_0.png", new Vector2(0.5f, 0.063f), false);
        Sprite bench = Prep(CHR + "workbench_unlit.png", B, false);
        Prep(CHR + "workbench_lit.png", B, false);
        Prep(CHR + "wing_piece_pickup.png", C, false);

        // ---------------------------------------------------------------- root and groups
        GameObject root = new GameObject("Level 2 Layout");
        Undo.RegisterCreatedObjectUndo(root, "Build Level 2 Layout");
        root.transform.position = ROOT_POS;
        Transform tGround = Group("Ground", root.transform);
        Transform tHaz = Group("Hazards and platforms", root.transform);
        Transform tProps = Group("Props", root.transform);
        Transform tArena = Group("Arena", root.transform);
        Transform tChars = Group("Characters (no scripts yet)", root.transform);
        Transform tMarks = Group("Markers", root.transform);

        // ---------------------------------------------------------------- ground (Order 10, layer Ground)
        Tiled("Roof A", tGround, roof, new Vector2(12f, -3.2f), new Vector2(24f, 6.4f), 10, ground, false);
        Tiled("Roof B", tGround, roof, new Vector2(38.25f, -2.7f), new Vector2(15.5f, 6.4f), 10, ground, false);
        Tiled("Roof C", tGround, roof, new Vector2(56.25f, -3.2f), new Vector2(7.5f, 6.4f), 10, ground, false);
        Tiled("Pit floor", tGround, roof, new Vector2(66f, -4.8f), new Vector2(12f, 6.4f), 10, ground, false);
        Tiled("Street", tGround, roof, new Vector2(106f, -3.2f), new Vector2(68f, 6.4f), 10, ground, false);

        // ---------------------------------------------------------------- hazards and platforms
        Tiled("Spikes (trigger)", tHaz, spikes, new Vector2(66f, -1.28f), new Vector2(12f, 0.64f), 11, 0, true);
        Tiled("Awning", tHaz, awning, new Vector2(66f, 0.68f), new Vector2(2.56f, 0.64f), 10, ground, false);
        Box("Aqueduct top (collider)", tHaz, new Vector2(82.24f, 3.35f), new Vector2(20.48f, 0.3f), ground, false);
        float[] archX = { 74.56f, 79.68f, 84.8f, 89.92f };
        for (int i = 0; i < archX.Length; i++) Put("Aqueduct arch " + (i + 1), tProps, arch, new Vector2(archX[i], 1.58f), 8);

        // ---------------------------------------------------------------- props (in front of the background, behind characters)
        Put("Clay pots", tProps, pots, new Vector2(8f, 0f), 8);
        Put("Sun banner", tProps, banner, new Vector2(12f, 0f), 8);
        Put("Sun banner", tProps, banner, new Vector2(42f, 0.5f), 8);
        Put("Clay pots", tProps, pots, new Vector2(93f, 0f), 8);
        Put("Market stall", tProps, stall, new Vector2(96f, 0f), 8);
        Put("Market stall", tProps, stall, new Vector2(104f, 0f), 8);
        Put("City gate", tProps, gate, new Vector2(136f, 0f), 7);

        // ---------------------------------------------------------------- arena
        foreach (float px in new[] { 114f, 132f })
        {
            GameObject p = Put("Pillar", tArena, column, new Vector2(px, 0f), 12);
            p.layer = ground;
            p.tag = "Pillar";
            BoxCollider2D c = Undo.AddComponent<BoxCollider2D>(p);
            c.size = new Vector2(1.28f, 2.56f);
            c.offset = new Vector2(0f, 1.28f);
        }
        GameObject wallL = Box("Arena wall L (off until the fight)", tArena, new Vector2(113.2f, 5f), new Vector2(0.4f, 14f), ground, false);
        GameObject wallR = Box("Arena wall R (off until the fight)", tArena, new Vector2(132.8f, 5f), new Vector2(0.4f, 14f), ground, false);
        wallL.tag = "Pillar"; wallR.tag = "Pillar";
        wallL.SetActive(false); wallR.SetActive(false);
        Box("Edge wall L", tArena, new Vector2(-0.2f, 5f), new Vector2(0.4f, 14f), ground, false);
        Box("Edge wall R", tArena, new Vector2(140.2f, 5f), new Vector2(0.4f, 14f), ground, false);

        // ---------------------------------------------------------------- characters as still sprites (art faces left, toward Icarus)
        Put("Hoplite 1", tChars, hoplite, new Vector2(16f, 0f), 60);
        Put("Hoplite 2", tChars, hoplite, new Vector2(40f, 0.5f), 60);
        Put("Hoplite 3", tChars, hoplite, new Vector2(108f, 0f), 60);
        Put("Archer 1", tChars, archer, new Vector2(80f, 3.5f), 60);
        Put("Archer 2", tChars, archer, new Vector2(88f, 3.5f), 60);
        Put("Captain Helion", tChars, helion, new Vector2(128f, 0f), 60);
        Put("Workbench (checkpoint)", tChars, bench, new Vector2(100f, 0f), 55);

        // ---------------------------------------------------------------- empty markers for later
        Box("Arena trigger", tMarks, new Vector2(117f, 3f), new Vector2(1f, 10f), 0, true);
        Box("Level end trigger", tMarks, new Vector2(137f, 3f), new Vector2(1f, 10f), 0, true);
        Empty("Wing piece spawn", tMarks, new Vector2(123f, 1.8f));
        Empty("Player start", tMarks, new Vector2(2f, 0f));

        Selection.activeGameObject = root;
        Undo.CollapseUndoOperations(group);
        Debug.Log("Level 2 layout built: 140 units wide, from x " + ROOT_POS.x + " to x " + (ROOT_POS.x + 140f) + ".");
    }

    // ---------------------------------------------------------------- fit Icarus's collider to his body
    // Measured on icarus_idle_0.png (384 x 384): body (hair to sandals, wings left out) is
    // x 168-224 and y 193-341 in the image, so 0.56 x 1.48 units, centred 0.04 right of the frame centre.
    // With the pivot at his feet (0.5, 0.115) the object's position is the soles of his sandals.
    [MenuItem("Tools/Rise of Icarus/Fit Icarus Collider and GroundCheck")]
    static void FitIcarus()
    {
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Fit Icarus");

        foreach (string path in new[] { "Assets/Assets/icarus_idle_0.png", "Assets/icarus_idle_0.png" })
            if (AssetImporter.GetAtPath(path) is TextureImporter) Prep(path, new Vector2(0.5f, 0.115f), false);

        GameObject icarus = GameObject.Find("Icarus");
        if (icarus == null) { Debug.LogError("No object called Icarus in the scene."); return; }

        Undo.RecordObject(icarus.transform, "Fit Icarus");
        icarus.transform.localScale = Vector3.one;

        Vector2 size = new Vector2(0.56f, 1.48f);
        Vector2 offset = new Vector2(0.04f, 0.74f);       // bottom of the box = his soles
        BoxCollider2D box = icarus.GetComponent<BoxCollider2D>();
        CapsuleCollider2D cap = icarus.GetComponent<CapsuleCollider2D>();
        if (box == null && cap == null) box = Undo.AddComponent<BoxCollider2D>(icarus);
        if (box != null) { Undo.RecordObject(box, "Fit Icarus"); box.size = size; box.offset = offset; box.isTrigger = false; }
        if (cap != null) { Undo.RecordObject(cap, "Fit Icarus"); cap.size = size; cap.offset = offset; cap.direction = CapsuleDirection2D.Vertical; cap.isTrigger = false; }

        Transform gc = icarus.transform.Find("GroundCheck");
        if (gc == null)
        {
            GameObject g = new GameObject("GroundCheck");
            Undo.RegisterCreatedObjectUndo(g, "Fit Icarus");
            g.transform.SetParent(icarus.transform, false);
            gc = g.transform;
        }
        Undo.RecordObject(gc, "Fit Icarus");
        gc.localPosition = new Vector3(0.04f, 0f, 0f);    // right at the soles, under the middle of his feet
        gc.localScale = Vector3.one;
        foreach (Collider2D c in gc.GetComponents<Collider2D>()) Undo.DestroyObjectImmediate(c);

        Selection.activeGameObject = icarus;
        Undo.CollapseUndoOperations(group);
        Debug.Log("Icarus fitted: collider 0.56 x 1.48 from his feet to the top of his hair, GroundCheck at his soles.");
    }

    // ---------------------------------------------------------------- helpers
    static Sprite Prep(string path, Vector2 pivot, bool tiled)
    {
        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) { Debug.LogError("Missing sprite: " + path); return null; }
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 100f;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.maxTextureSize = 4096;
        TextureImporterSettings s = new TextureImporterSettings();
        ti.ReadTextureSettings(s);
        s.spriteAlignment = (int)SpriteAlignment.Custom;
        s.spritePivot = pivot;
        if (tiled)
        {
            s.spriteMeshType = SpriteMeshType.FullRect;
            s.wrapMode = TextureWrapMode.Repeat;
        }
        ti.SetTextureSettings(s);
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Transform Group(string name, Transform parent)
    {
        GameObject g = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(g, "Build Level 2 Layout");
        g.transform.SetParent(parent, false);
        return g.transform;
    }

    static GameObject Empty(string name, Transform parent, Vector2 pos)
    {
        GameObject g = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(g, "Build Level 2 Layout");
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        return g;
    }

    static GameObject Put(string name, Transform parent, Sprite sprite, Vector2 pos, int order)
    {
        GameObject g = Empty(name, parent, pos);
        SpriteRenderer sr = g.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        return g;
    }

    static GameObject Tiled(string name, Transform parent, Sprite sprite, Vector2 pos, Vector2 size, int order, int layer, bool trigger)
    {
        GameObject g = Put(name, parent, sprite, pos, order);
        SpriteRenderer sr = g.GetComponent<SpriteRenderer>();
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = size;
        g.layer = layer;
        BoxCollider2D c = g.AddComponent<BoxCollider2D>();
        c.size = size;
        c.offset = Vector2.zero;
        c.isTrigger = trigger;
        return g;
    }

    static GameObject Box(string name, Transform parent, Vector2 pos, Vector2 size, int layer, bool trigger)
    {
        GameObject g = Empty(name, parent, pos);
        g.layer = layer;
        BoxCollider2D c = g.AddComponent<BoxCollider2D>();
        c.size = size;
        c.isTrigger = trigger;
        return g;
    }

    static void EnsureTag(string tag)
    {
        SerializedObject tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tags = tm.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
            if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tm.ApplyModifiedProperties();
    }
}

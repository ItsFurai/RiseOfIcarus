// Editor-only helper (not part of the game): Tools > Rise of Icarus > Build Level 6 Layout
// Level 6: Palace of the Sun (about 1 min 50 s). Open a NEW scene first (File > New Scene, save it as Level6).
//   A. Hall      x 0-44   gold floor with two molten gold pools, a Hoplite, braziers
//      Alcove   up at y 5.5 above the hall's end: optional Chorister mini-boss (reached by two gold platforms)
//      Workbench checkpoint at the end of the hall, then the palace doors
//   B. Throne hall arena  x 48-80: three gold pillars for cover (Phase 1 Bow), mirrors + mirror beam (Phase 2 Lyre),
//      Apollo on his throne at the far end; the crown piece (wing piece 6) drops in the middle
//   C. Sky arena above the throne hall (Phase 3 Sun Chariot): five floating gold platforms at y 9-10.5,
//      the heat zone starts at y 15, Apollo's chariot circles above it
// Still sprites only, no gameplay scripts. Everything goes under "Level 6 Layout"; Ctrl+Z undoes the whole build.
using UnityEditor;
using UnityEngine;

public static class Level6LayoutBuilder
{
    const string ART = "Assets/Art/Level6/";
    const string CHR = "Assets/Art/Characters/";
    const float FLOOR_TRIM = 0.17f;   // the gold floor tile has 17 px of empty space above the walkable surface

    [MenuItem("Tools/Rise of Icarus/Build Level 6 Layout")]
    static void Build()
    {
        if (GameObject.Find("Level 2 Layout") != null &&
            !EditorUtility.DisplayDialog("Build Level 6 here?",
                "This scene already has the Level 2 layout. Level 6 should go in its own scene (File > New Scene). Build it here anyway?",
                "Build here", "Cancel"))
            return;

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Build Level 6 Layout");

        EnsureTag("Pillar");
        int ground = LayerMask.NameToLayer("Ground");
        if (ground < 0) ground = 0;

        GameObject old = GameObject.Find("Level 6 Layout");
        if (old != null) Undo.DestroyObjectImmediate(old);

        // ---------------------------------------------------------------- sprites + import settings
        Vector2 C = new Vector2(0.5f, 0.5f), B = new Vector2(0.5f, 0f);
        Sprite floor = Prep(ART + "l6_ground_gold_floor.png", C, true);
        Sprite pool = Prep(ART + "l6_hazard_molten_pool.png", C, true);
        Sprite beam = Prep(ART + "l6_hazard_mirror_beam.png", C, true);
        Sprite plat = Prep(ART + "l6_platform_gold.png", C, true);
        Sprite brazier = Prep(ART + "l6_prop_brazier.png", B, false);
        Sprite mirror = Prep(ART + "l6_prop_mirror.png", B, false);
        Sprite doors = Prep(ART + "l6_prop_palace_doors.png", B, false);
        Sprite sunWindow = Prep(ART + "l6_prop_sun_disc_window.png", C, false);
        Sprite pillar = Prep(ART + "l6_wall_gold_pillar.png", B, false);
        Sprite[] palaceBg = {
            Prep(ART + "l6_layer0_sky.png", C, true), Prep(ART + "l6_layer1_far.png", C, true),
            Prep(ART + "l6_layer2_mid.png", C, true), Prep(ART + "l6_layer3_near.png", C, true) };
        Sprite[] skyBg = {
            Prep(ART + "sky_arena_layer0_sky.png", C, true), Prep(ART + "sky_arena_layer1_far.png", C, true),
            Prep(ART + "sky_arena_layer2_mid.png", C, true), Prep(ART + "sky_arena_layer3_near.png", C, true) };
        // character pivots measured from each picture's lowest solid pixel, so feet sit on the object's position
        Sprite hoplite = Prep(CHR + "solar_hoplite_idle_01.png", new Vector2(0.5f, 0.059f), false);
        Sprite chorister = Prep(CHR + "chorister_idle_01.png", new Vector2(0.5f, 0.082f), false);
        Sprite apolloThrone = Prep(CHR + "apollo_throne_seated.png", new Vector2(0.5f, 0.068f), false);
        Sprite chariot = Prep(CHR + "apollo_chariot.png", C, false);
        Prep(CHR + "apollo_idle_0.png", new Vector2(0.5f, 0.047f), false);
        Sprite bench = Prep(CHR + "workbench_unlit.png", B, false);
        Prep(CHR + "workbench_lit.png", B, false);
        Prep(CHR + "wing_piece_pickup.png", C, false);

        // ---------------------------------------------------------------- root and groups
        GameObject root = new GameObject("Level 6 Layout");
        Undo.RegisterCreatedObjectUndo(root, "Build Level 6 Layout");
        Transform tBg = Group("Background (palace + sky arena)", root.transform);
        Transform tGround = Group("A+B Ground", root.transform);
        Transform tHaz = Group("Hazards", root.transform);
        Transform tProps = Group("Props", root.transform);
        Transform tArena = Group("B Throne hall arena", root.transform);
        Transform tSky = Group("C Sky arena (Phase 3)", root.transform);
        Transform tChars = Group("Characters (no scripts yet)", root.transform);
        Transform tMarks = Group("Markers", root.transform);

        // ---------------------------------------------------------------- background (palace low, sky arena above)
        for (int i = 0; i < 4; i++)
        {
            GameObject p = Put(palaceBg[i].name, tBg, palaceBg[i], new Vector2(40f, 3f), -100 + i * 10);
            Tile(p, new Vector2(120f, 10.8f));
            GameObject s = Put(skyBg[i].name, tBg, skyBg[i], new Vector2(64f, 13.6f), -99 + i * 10);
            Tile(s, new Vector2(60f, 10.8f));
        }

        // ---------------------------------------------------------------- A + B ground (top of the walkable gold at y 0)
        Floor("Hall floor 1", tGround, floor, 0f, 12f, ground);
        Floor("Hall floor 2", tGround, floor, 16f, 26f, ground);
        Floor("Hall floor 3", tGround, floor, 32f, 44f, ground);
        Floor("Throne hall floor", tGround, floor, 44f, 80f, ground);

        // ---------------------------------------------------------------- hazards: molten gold pools in the floor gaps
        Pool("Molten pool 1 (trigger)", tHaz, pool, 12f, 16f);    // 4 wide: single jump
        Pool("Molten pool 2 (trigger)", tHaz, pool, 26f, 32f);    // 6 wide: double jump
        GameObject mb = Tiled("Mirror beam (Phase 2, trigger, off)", tHaz, beam, new Vector2(64.5f, 0.8f), new Vector2(29f, 0.64f), 30, 0, true);
        mb.SetActive(false);

        // ---------------------------------------------------------------- props in the hall
        Put("Brazier", tProps, brazier, new Vector2(6f, 0f), 8);
        Put("Brazier", tProps, brazier, new Vector2(22.5f, 0f), 8);
        Put("Brazier", tProps, brazier, new Vector2(34f, 0f), 8);
        Put("Sun disc window", tProps, sunWindow, new Vector2(20f, 4.2f), 6);
        Put("Palace doors", tProps, doors, new Vector2(46f, 0f), 7);

        // ---------------------------------------------------------------- alcove for the optional Chorister
        Tiled("Gold platform (to alcove)", tGround, plat, new Vector2(35.5f, 2.2f), new Vector2(2.56f, 0.64f), 10, ground, false);
        Tiled("Gold platform (to alcove)", tGround, plat, new Vector2(38.5f, 4.0f), new Vector2(2.56f, 0.64f), 10, ground, false);
        Tiled("Alcove ledge", tGround, plat, new Vector2(42f, 5.2f), new Vector2(5.12f, 0.64f), 10, ground, false);

        // ---------------------------------------------------------------- B throne hall arena
        foreach (float px in new[] { 55f, 63f, 71f })
        {
            GameObject p = Put("Gold pillar (cover)", tArena, pillar, new Vector2(px, 0f), 12);
            p.layer = ground;
            p.tag = "Pillar";
            BoxCollider2D c = Undo.AddComponent<BoxCollider2D>(p);
            c.size = new Vector2(1.28f, 2.56f);
            c.offset = new Vector2(0f, 1.28f);
        }
        Put("Mirror (beam source)", tArena, mirror, new Vector2(50f, 0f), 9);
        Put("Mirror (beam source)", tArena, mirror, new Vector2(79f, 0f), 9);
        Tiled("Throne dais", tArena, plat, new Vector2(76.5f, 0.32f), new Vector2(5.12f, 0.64f), 10, ground, false);
        GameObject wl = Box("Arena wall L (off until the fight)", tArena, new Vector2(48f, 10f), new Vector2(0.4f, 22f), ground, false);
        GameObject wr = Box("Arena wall R", tArena, new Vector2(80.3f, 10f), new Vector2(0.4f, 22f), ground, false);
        wl.SetActive(false);

        // ---------------------------------------------------------------- C sky arena: floating platforms over the palace roof
        float[][] sky = { new[] { 52f, 9f }, new[] { 57.5f, 10.5f }, new[] { 63f, 9f }, new[] { 68.5f, 10.5f }, new[] { 74f, 9f } };
        foreach (float[] s in sky)
            Tiled("Floating platform", tSky, plat, new Vector2(s[0], s[1]), new Vector2(3.84f, 0.64f), 10, ground, false);
        Box("Heat zone starts here (y 15)", tSky, new Vector2(64f, 15f), new Vector2(32f, 0.1f), 0, true);

        // ---------------------------------------------------------------- characters as still sprites
        Put("Hoplite", tChars, hoplite, new Vector2(21f, 0f), 60);
        Put("Chorister (optional mini-boss)", tChars, chorister, new Vector2(42.5f, 5.52f), 60);
        Put("Workbench (checkpoint)", tChars, bench, new Vector2(40f, 0f), 55);
        Put("Apollo on his throne", tChars, apolloThrone, new Vector2(77f, 0.64f), 60);
        Put("Sun chariot (Phase 3)", tChars, chariot, new Vector2(64f, 17f), 60);

        // ---------------------------------------------------------------- empty markers
        Empty("Player start", tMarks, new Vector2(2f, 0f));
        Box("Arena trigger", tMarks, new Vector2(50.5f, 3f), new Vector2(1f, 10f), 0, true);
        Empty("Crown piece spawn (wing piece 6)", tMarks, new Vector2(64f, 3f));
        Empty("Roof break: Icarus wing-beats up here", tMarks, new Vector2(64f, 6.5f));
        Empty("Cut scene 3 starts (Apollo falls)", tMarks, new Vector2(64f, 12f));
        Box("Edge wall L", tMarks, new Vector2(-0.2f, 5f), new Vector2(0.4f, 14f), ground, false);

        Selection.activeGameObject = root;
        Undo.CollapseUndoOperations(group);
        Debug.Log("Level 6 layout built: hall x 0-44, throne hall x 48-80, sky platforms at y 9-10.5.");
    }

    // ---------------------------------------------------------------- level pieces
    static void Floor(string name, Transform parent, Sprite s, float x0, float x1, int layer)
    {
        // two rows of tiles; the collider's top is the walkable gold surface at y 0
        float h = 2.56f;
        GameObject g = Put(name, parent, s, new Vector2((x0 + x1) / 2f, FLOOR_TRIM - h / 2f), 10);
        Tile(g, new Vector2(x1 - x0, h));
        g.layer = layer;
        BoxCollider2D c = g.AddComponent<BoxCollider2D>();
        c.size = new Vector2(x1 - x0, h - FLOOR_TRIM);
        c.offset = new Vector2(0f, -FLOOR_TRIM / 2f);
    }

    static void Pool(string name, Transform parent, Sprite s, float x0, float x1)
    {
        Tiled(name, parent, s, new Vector2((x0 + x1) / 2f, -0.75f), new Vector2(x1 - x0, 0.96f), 11, 0, true);
        // solid bottom so Icarus doesn't fall forever before the pool's damage script exists
        Box(name.Replace("(trigger)", "") + "bottom", parent, new Vector2((x0 + x1) / 2f, -1.4f), new Vector2(x1 - x0, 0.4f),
            LayerMask.NameToLayer("Ground") < 0 ? 0 : LayerMask.NameToLayer("Ground"), false);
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
        TextureImporterSettings st = new TextureImporterSettings();
        ti.ReadTextureSettings(st);
        st.spriteAlignment = (int)SpriteAlignment.Custom;
        st.spritePivot = pivot;
        if (tiled)
        {
            st.spriteMeshType = SpriteMeshType.FullRect;
            st.wrapMode = TextureWrapMode.Repeat;
        }
        ti.SetTextureSettings(st);
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Transform Group(string name, Transform parent)
    {
        GameObject g = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(g, "Build Level 6 Layout");
        g.transform.SetParent(parent, false);
        return g.transform;
    }

    static GameObject Empty(string name, Transform parent, Vector2 pos)
    {
        GameObject g = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(g, "Build Level 6 Layout");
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

    static void Tile(GameObject g, Vector2 size)
    {
        SpriteRenderer sr = g.GetComponent<SpriteRenderer>();
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = size;
    }

    static GameObject Tiled(string name, Transform parent, Sprite sprite, Vector2 pos, Vector2 size, int order, int layer, bool trigger)
    {
        GameObject g = Put(name, parent, sprite, pos, order);
        Tile(g, size);
        g.layer = layer;
        BoxCollider2D c = g.AddComponent<BoxCollider2D>();
        c.size = size;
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

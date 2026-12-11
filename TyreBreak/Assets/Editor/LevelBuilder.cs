using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

// Builds Tyre Break levels from the level maps designed in Figma (CA1 / CA2).
// Menu: Tyre Break > Build Level 1  (builds into the open scene)
//       Tyre Break > Create and Build Level 2 / Level 3  (copies the open scene to Assets/Scenes, then builds there)
// Safe to run again: it clears the four tilemaps first.
public static class LevelBuilder
{
    const string TilePath = "Assets/Tiles/";
    const int EarthBottom = -12;   // deep enough to reach the bottom of the screen

    static Seg[] LevelForOpenScene()
    {
        string scene = EditorSceneManager.GetActiveScene().name;
        Seg[] level = scene == "Level1" ? Level1 : scene == "Level2" ? Level2 : scene == "Level3" ? Level3 : null;
        if (level == null) Debug.LogError("Open Level1, Level2 or Level3 first (open scene: " + scene + ").");
        return level;
    }

    // Rebuilds the road and earth of the open level without copying any scene.
    [MenuItem("Tyre Break/Rebuild Terrain (open level)")]
    public static void RebuildTerrain()
    {
        Seg[] level = LevelForOpenScene();
        if (level != null) Build(level, EditorSceneManager.GetActiveScene().name);
    }

    // Rain over every wet stretch of the open level.
    [MenuItem("Tyre Break/Add Rain (open level)")]
    public static void AddRain()
    {
        Seg[] level = LevelForOpenScene();
        if (level == null) return;
        GameObject old = GameObject.Find("Rain");
        if (old != null) Undo.DestroyObjectImmediate(old);
        var root = new GameObject("Rain");
        Undo.RegisterCreatedObjectUndo(root, "Rain");
        int zones = 0;
        foreach (Seg s in level)
        {
            if (s.kind != "wet") continue;
            float width = s.to - s.from + 1;
            var go = new GameObject("Rain " + s.from + "-" + s.to);
            go.transform.SetParent(root.transform, false);
            go.transform.position = new Vector3(s.from + width / 2f, 8f, 0f);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = true;
            main.playOnAwake = true;
            main.startLifetime = 1.2f;
            main.startSpeed = 0f;
            main.startSize3D = true;
            main.startSizeX = 0.05f;
            main.startSizeY = 0.35f;
            main.startSizeZ = 1f;
            main.startColor = new Color(0.75f, 0.85f, 1f, 0.7f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 2000;
            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(-1f);
            vel.y = new ParticleSystem.MinMaxCurve(-9f);
            vel.z = new ParticleSystem.MinMaxCurve(0f);
            var em = ps.emission;
            em.rateOverTime = width * 6f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(width, 0.1f, 0.1f);
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Default-ParticleSystem.mat");
            r.sortingOrder = 5;
            zones++;
        }
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Rain: " + zones + " wet zone(s). Save with Ctrl+S.");
    }

    // One stretch of road. kind: asphalt, mud, wet, gap, river. row: -2 ground, -1 raised.
    struct Seg
    {
        public int from, to, row;
        public string kind;
        public Seg(int from, int to, string kind, int row = -2) { this.from = from; this.to = to; this.kind = kind; this.row = row; }
    }

    // Level 1 · Learn: long stretches, early warnings, 2 slots (1 ramp, 1 bridge).
    static readonly Seg[] Level1 =
    {
        new Seg(-8, 21, "asphalt"),      // start, learn to drive
        new Seg(22, 41, "mud"),          // first swap, sign at 14
        new Seg(42, 61, "asphalt"),      // back to Slick (2 presses), sign at 34
        new Seg(62, 71, "asphalt", -1),  // run-up
        new Seg(72, 77, "gap"),          // slot 1: ramp
        new Seg(78, 102, "asphalt"),     // breather
        new Seg(103, 142, "mud"),        // long mud, nails at 120 to 123, sign at 95
        new Seg(143, 146, "river"),      // slot 2: bridge
        new Seg(147, 206, "wet"),        // rain, sign at 140
        new Seg(207, 246, "asphalt"),    // sign at 199
        new Seg(247, 261, "mud"),        // quick review, sign at 239
        new Seg(262, 291, "asphalt"),    // final straight, flag at 286
    };

    // Level 2 · Test: shorter stretches, 5-tile warnings, 3 slots (2 ramps, 1 bridge).
    static readonly Seg[] Level2 =
    {
        new Seg(-8, 11, "asphalt"),      // start
        new Seg(12, 36, "wet"),          // Wet early, sign at 7
        new Seg(37, 56, "mud"),          // Wet to Off-road = 2 presses, sign at 32
        new Seg(57, 62, "asphalt", -1),  // run-up: back to Slick, sign at 52
        new Seg(63, 68, "gap"),          // slot 1: ramp
        new Seg(69, 83, "asphalt"),
        new Seg(84, 87, "river"),        // slot 2: bridge
        new Seg(88, 96, "mud"),          // sign at 80
        new Seg(97, 100, "mud", -1),     // bump
        new Seg(101, 110, "mud"),
        new Seg(111, 114, "mud", -1),    // bump
        new Seg(115, 122, "mud"),
        new Seg(123, 152, "wet"),        // sign at 118
        new Seg(153, 161, "asphalt"),    // sign at 148
        new Seg(162, 167, "asphalt", -1),// run-up
        new Seg(168, 173, "gap"),        // slot 3: ramp, short warning
        new Seg(174, 203, "mud"),        // nails at 185 to 188, sign at 170
        // alternating every 10 tiles, signs 5 tiles before each change
        new Seg(204, 213, "wet"),
        new Seg(214, 223, "asphalt"),
        new Seg(224, 233, "wet"),
        new Seg(234, 243, "asphalt"),
        new Seg(244, 253, "wet"),
        new Seg(254, 291, "asphalt"),    // final straight, flag at 286
    };

    static readonly Seg[] Level3 =
    {
        new Seg(-8, 6, "asphalt"),       // start
        new Seg(7, 21, "mud"),           // first swap, 4-tile warning
        new Seg(22, 24, "gap"),          // slot A: small gap, ramp or bridge (best: bridge)
        new Seg(25, 64, "wet"),          // rain
        new Seg(65, 68, "river"),        // slot B: bridge only
        new Seg(69, 98, "mud"),          // nails at 85 to 88
        new Seg(99, 108, "asphalt"),
        new Seg(109, 118, "asphalt", -1),// run-up
        new Seg(119, 124, "gap"),        // slot C: big gap, ramp only
        // the accordion: surfaces every 8 tiles, 3-tile warnings
        new Seg(125, 132, "asphalt"),
        new Seg(133, 140, "mud"),
        new Seg(141, 148, "wet"),
        new Seg(149, 156, "asphalt"),
        new Seg(157, 164, "wet"),
        new Seg(165, 172, "mud"),
        new Seg(173, 184, "asphalt"),
        new Seg(185, 188, "river"),      // slot D: ramp or bridge (only the ramp is left)
        new Seg(189, 228, "wet"),        // rain
        new Seg(229, 239, "mud"),
        new Seg(240, 244, "mud", -1),    // bump
        new Seg(245, 254, "mud"),
        new Seg(255, 259, "mud", -1),    // bump
        new Seg(260, 266, "mud"),
        new Seg(267, 291, "asphalt"),    // final straight, flag at 286
    };

    [MenuItem("Tyre Break/Build Level 1")]
    public static void BuildLevel1() { Build(Level1, "Level 1"); }

    [MenuItem("Tyre Break/Create and Build Level 2")]
    public static void CreateAndBuildLevel2() { CreateAndBuild(Level2, "Level2", "Level 2"); }

    [MenuItem("Tyre Break/Create and Build Level 3")]
    public static void CreateAndBuildLevel3() { CreateAndBuild(Level3, "Level3", "Level 3"); }

    static void CreateAndBuild(Seg[] level, string sceneName, string label)
    {
        var current = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(current.path))
        {
            Debug.LogError("Save the open scene first, then run this again.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        string target = "Assets/Scenes/" + sceneName + ".unity";
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");

        if (File.Exists(target))
        {
            if (!EditorUtility.DisplayDialog(label, target + " already exists. Rebuild its tiles?", "Rebuild", "Cancel"))
                return;
        }
        else if (!AssetDatabase.CopyAsset(current.path, target))
        {
            Debug.LogError("Could not copy the scene to " + target);
            return;
        }

        EditorSceneManager.OpenScene(target);
        Build(level, label);
        EditorSceneManager.SaveOpenScenes();
        Debug.Log(label + " saved at " + target + ".");
    }

    // ---------- Test pieces: the correct solution for each level, placed by hand ----------
    // kind: "ramp" or "bridge". from/to: the gap's columns. top: y of the road surface the car drives on.
    struct Piece
    {
        public string kind; public int from, to; public float top;
        public Piece(string kind, int from, int to, float top) { this.kind = kind; this.from = from; this.to = to; this.top = top; }
    }

    static readonly Piece[] Level1Pieces = { new Piece("ramp", 72, 77, 0f), new Piece("bridge", 143, 146, -1f) };
    static readonly Piece[] Level2Pieces = { new Piece("ramp", 63, 68, 0f), new Piece("bridge", 84, 87, -1f), new Piece("ramp", 168, 173, 0f) };
    static readonly Piece[] Level3Pieces = { new Piece("bridge", 22, 24, -1f), new Piece("bridge", 65, 68, -1f),
                                             new Piece("ramp", 119, 124, 0f), new Piece("ramp", 185, 188, -1f) };

    [MenuItem("Tyre Break/Place Test Pieces (open level)")]
    public static void PlaceTestPieces()
    {
        string scene = EditorSceneManager.GetActiveScene().name;
        Piece[] pieces = scene == "Level1" ? Level1Pieces : scene == "Level2" ? Level2Pieces : scene == "Level3" ? Level3Pieces : null;
        if (pieces == null) { Debug.LogError("Open Level1, Level2 or Level3 first (open scene: " + scene + ")."); return; }

        Sprite rampSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Terrain/tile_ramp.png");
        Sprite bridgeSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Terrain/tile_bridge.png");

        GameObject old = GameObject.Find("Pieces");
        if (old != null) Undo.DestroyObjectImmediate(old);
        GameObject root = new GameObject("Pieces");
        Undo.RegisterCreatedObjectUndo(root, "Place test pieces");

        foreach (Piece p in pieces)
        {
            if (p.kind == "ramp") PieceFactory.MakeRamp(root.transform, p.from, p.top, rampSprite, new Vector2(12f, 9f));
            else PieceFactory.MakeBridge(root.transform, p.from, p.to, p.top, bridgeSprite);
        }
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log(pieces.Length + " test pieces placed in " + scene + ". Save with Ctrl+S.");
    }

    // ---------- Level objects: signs, valve caps, nails, finish flag, GameManager ----------
    // sign: column and the tyre it asks for ("mud" = Off-road, "slick", "wet")
    static readonly (int x, string tyre)[] Level1Signs = { (14,"mud"), (34,"slick"), (95,"mud"), (140,"wet"), (199,"slick"), (239,"mud"), (254,"slick") };
    static readonly (int x, string tyre)[] Level2Signs = { (7,"wet"), (32,"mud"), (52,"slick"), (80,"mud"), (118,"wet"), (148,"slick"), (170,"mud"),
                                                           (199,"wet"), (209,"slick"), (219,"wet"), (229,"slick"), (239,"wet"), (249,"slick") };
    static readonly (int x, string tyre)[] Level3Signs = { (3,"mud"), (20,"wet"), (63,"mud"), (96,"slick"), (130,"mud"), (138,"wet"), (146,"slick"),
                                                           (154,"wet"), (162,"mud"), (170,"slick"), (182,"wet"), (226,"mud"), (264,"slick") };
    // valve caps: column and height above the road
    static readonly (int x, float h)[] Level1Caps = { (30, 1.2f), (110, 1.2f), (180, 1.2f) };
    static readonly (int x, float h)[] Level2Caps = { (40, 1.2f), (130, 1.2f), (230, 1.2f) };
    static readonly (int x, float h)[] Level3Caps = { (45, 1.2f), (210, 1.2f), (128, 1.2f) };  // cap 3 just after the landing of slot C
    static readonly (int from, int to)[] Level1Nails = { (120, 123) };
    static readonly (int from, int to)[] Level2Nails = { (185, 188) };
    static readonly (int from, int to)[] Level3Nails = { (85, 88) };
    const int FlagX = 286;

    [MenuItem("Tyre Break/Place Level Objects (open level)")]
    public static void PlaceLevelObjects()
    {
        string scene = EditorSceneManager.GetActiveScene().name;
        Seg[] level; (int x, string tyre)[] signs; (int x, float h)[] caps; (int from, int to)[] nails;
        if (scene == "Level1") { level = Level1; signs = Level1Signs; caps = Level1Caps; nails = Level1Nails; }
        else if (scene == "Level2") { level = Level2; signs = Level2Signs; caps = Level2Caps; nails = Level2Nails; }
        else if (scene == "Level3") { level = Level3; signs = Level3Signs; caps = Level3Caps; nails = Level3Nails; }
        else { Debug.LogError("Open Level1, Level2 or Level3 first (open scene: " + scene + ")."); return; }

        foreach (string n in new[] { "LevelObjects", "GameManager" })
        {
            GameObject old = GameObject.Find(n);
            if (old != null) Undo.DestroyObjectImmediate(old);
        }
        GameObject root = new GameObject("LevelObjects");
        Undo.RegisterCreatedObjectUndo(root, "Place level objects");

        const string sp = "Assets/Sprites/Sprites/";
        Sprite signMud = AssetDatabase.LoadAssetAtPath<Sprite>(sp + "warning_sign_mud.png");
        Sprite signSlick = AssetDatabase.LoadAssetAtPath<Sprite>(sp + "warning_sign_slick.png");
        Sprite signWet = AssetDatabase.LoadAssetAtPath<Sprite>(sp + "warning_sign_wet.png");
        Sprite capArt = AssetDatabase.LoadAssetAtPath<Sprite>(sp + "valve_cap.png");
        Sprite nailsArt = AssetDatabase.LoadAssetAtPath<Sprite>(sp + "nails.png");
        Sprite flagArt = AssetDatabase.LoadAssetAtPath<Sprite>(sp + "finish_flag.png");

        foreach (var s in signs)
        {
            Sprite art = s.tyre == "mud" ? signMud : s.tyre == "wet" ? signWet : signSlick;
            MakeSprite(root.transform, "Sign " + s.x + " (" + s.tyre + ")", art, s.x + 0.5f, TopAt(level, s.x), 3);
        }
        foreach (var c in caps)
        {
            var go = MakeSprite(root.transform, "Valve cap " + c.x, capArt, c.x + 0.5f, TopAt(level, c.x) + c.h, 6);
            var col = go.AddComponent<CircleCollider2D>(); col.isTrigger = true; col.radius = 0.4f;
            go.AddComponent<ValveCap>();
        }
        foreach (var n in nails)
        {
            for (int x = n.from; x <= n.to; x += 2)
            {
                var go = MakeSprite(root.transform, "Nails " + x, nailsArt, x + 0.75f, TopAt(level, x), 6);
                var col = go.AddComponent<BoxCollider2D>(); col.isTrigger = true;
                go.AddComponent<Nails>();
            }
        }
        var flag = MakeSprite(root.transform, "Finish flag", flagArt, FlagX + 0.5f, TopAt(level, FlagX), 6);
        var fcol = flag.AddComponent<BoxCollider2D>(); fcol.isTrigger = true;
        fcol.size = new Vector2(0.5f, 8f);
        flag.AddComponent<FinishLine>();

        var gmGo = new GameObject("GameManager");
        Undo.RegisterCreatedObjectUndo(gmGo, "Place level objects");
        var gm = gmGo.AddComponent<GameManager>();
        gm.timeLimit = 120f; gm.starTimeLeft = 25f; gm.totalCaps = caps.Length;

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log(scene + ": " + signs.Length + " signs, " + caps.Length + " valve caps, nails, finish flag and GameManager placed. Save with Ctrl+S.");
    }

    // y of the road surface at column x (row -2 -> -1, row -1 -> 0)
    static float TopAt(Seg[] level, int x)
    {
        foreach (Seg s in level)
            if (x >= s.from && x <= s.to)
                return s.kind == "gap" || s.kind == "river" ? -1f : s.row + 1f;
        return -1f;
    }

    // a sprite standing on y = bottom (its pivot is the centre)
    static GameObject MakeSprite(Transform parent, string name, Sprite art, float x, float bottom, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        float h = art != null ? art.bounds.size.y : 1f;
        go.transform.position = new Vector3(x, bottom + h / 2f, 0f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = art;
        sr.sortingOrder = order;
        if (art == null) Debug.LogWarning("Sprite missing for " + name);
        return go;
    }

    // ---------- Planning phase set-up ----------
    [MenuItem("Tyre Break/Set Up Planning (open level)")]
    public static void SetUpPlanning()
    {
        string scene = EditorSceneManager.GetActiveScene().name;
        Seg[] level = scene == "Level1" ? Level1 : scene == "Level2" ? Level2 : scene == "Level3" ? Level3 : null;
        if (level == null) { Debug.LogError("Open Level1, Level2 or Level3 first (open scene: " + scene + ")."); return; }
        int ramps = scene == "Level1" ? 1 : 2;
        int bridges = scene == "Level3" ? 2 : 1;

        foreach (string n in new[] { "Pieces", "Slots", "PlanningManager", "StartRaceButton" })
        {
            GameObject old = GameObject.Find(n);
            if (old != null) Undo.DestroyObjectImmediate(old);
        }

        Sprite slotEmpty = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Planning/slot_empty.png");
        Sprite slotRamp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Planning/slot_ramp.png");
        Sprite slotBridge = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Planning/slot_bridge.png");

        // one slot over every gap and river
        GameObject slotsRoot = new GameObject("Slots");
        Undo.RegisterCreatedObjectUndo(slotsRoot, "Set up planning");
        for (int i = 0; i < level.Length; i++)
        {
            Seg s = level[i];
            if (s.kind != "gap" && s.kind != "river") continue;
            float top = s.kind == "river" ? -1f : (i > 0 && level[i - 1].row == -1 ? 0f : -1f);
            float width = s.to - s.from + 1;

            var go = new GameObject("Slot " + s.from);
            go.transform.SetParent(slotsRoot.transform, false);
            // the slot icon is as wide as the gap (at least 2 tiles) and 2 tiles tall, sitting on the road
            float iconW = Mathf.Max(width, 2f);
            go.transform.position = new Vector3(s.from + width / 2f, top + 1f, 0f);
            go.transform.localScale = new Vector3(iconW / 2f, 2f / 1.5f, 1f);  // slot_empty is 2 x 1.5 tiles
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            // generous click area: the whole gap, from y = -6 up to 4 tiles above the road (world units)
            float sy = 2f / 1.5f;
            float clickBottom = -6f, clickTop = top + 4f;
            float centreY = (clickBottom + clickTop) / 2f - (top + 1f);
            col.size = new Vector2(2f, (clickTop - clickBottom) / sy);
            col.offset = new Vector2(0f, centreY / sy);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = slotEmpty;
            sr.sortingOrder = 10;
            var slot = go.AddComponent<PieceSlot>();
            slot.gapFrom = s.from; slot.gapTo = s.to; slot.top = top;
            slot.icon = sr; slot.emptySprite = slotEmpty; slot.rampSprite = slotRamp; slot.bridgeSprite = slotBridge;
        }

        // the manager
        var mgrGo = new GameObject("PlanningManager");
        Undo.RegisterCreatedObjectUndo(mgrGo, "Set up planning");
        var mgr = mgrGo.AddComponent<PlanningManager>();
        mgr.rampsAvailable = ramps;
        mgr.bridgesAvailable = bridges;
        GameObject carGo = GameObject.Find("Car");
        mgr.car = carGo != null ? carGo.GetComponent<CarController>() : null;
        mgr.cam = Camera.main;
        mgr.rampArt = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Terrain/tile_ramp.png");
        mgr.bridgeArt = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Terrain/tile_bridge.png");
        mgr.startLocked = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/button_start_race_dark.png");
        mgr.startReady = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/button_start_race_yellow.png");
        mgr.minX = level[0].from;
        mgr.maxX = level[level.Length - 1].to;

        // the Start Race button, top right of the HUD
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas != null)
        {
            var btnGo = new GameObject("StartRaceButton", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
            Undo.RegisterCreatedObjectUndo(btnGo, "Set up planning");
            btnGo.transform.SetParent(canvas.transform, false);
            var rt = btnGo.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-40f, -40f);
            rt.sizeDelta = new Vector2(320f, 66f);
            var img = btnGo.GetComponent<UnityEngine.UI.Image>();
            img.sprite = mgr.startLocked;
            var btn = btnGo.GetComponent<UnityEngine.UI.Button>();
            UnityEditor.Events.UnityEventTools.AddPersistentListener(btn.onClick, mgr.StartRace);
            mgr.startButton = btn;
            mgr.startButtonImage = img;
        }
        else Debug.LogWarning("No Canvas found: add the Start Race button by hand.");

        if (mgr.car == null) Debug.LogError("Car not found: set PlanningManager > Car by hand.");
        EditorSceneManager.MarkSceneDirty(mgrGo.scene);
        Debug.Log("Planning set up in " + scene + ": " + slotsRoot.transform.childCount + " slots, "
                  + ramps + " ramp(s), " + bridges + " bridge(s). Save with Ctrl+S.");
    }

    static void Build(Seg[] level, string label)
    {
        Tilemap asphalt = FindTilemap("TM_Asphalt");
        Tilemap mud = FindTilemap("TM_Mud");
        Tilemap wet = FindTilemap("TM_Wet");
        Tilemap earth = FindTilemap("TM_Earth");
        if (asphalt == null || mud == null || wet == null || earth == null) return;

        TileBase tAsphalt = LoadTile("tile_asphalt_0");
        TileBase tMud = LoadTile("tile_mud_0");
        TileBase tWet = LoadTile("tile_wet_asphalt_0");
        TileBase tEarth = LoadTile("tile_earth_0");
        TileBase tWater = LoadTile("tile_water_0");
        TileBase tWaterDeep = AssetDatabase.LoadAssetAtPath<TileBase>(TilePath + "tile_water_deep_0.asset"); // optional
        if (tAsphalt == null || tMud == null || tWet == null || tEarth == null || tWater == null) return;
        if (tWaterDeep == null) tWaterDeep = tWater;

        Undo.RegisterCompleteObjectUndo(new Object[] { asphalt, mud, wet, earth }, "Build " + label);
        asphalt.ClearAllTiles();
        mud.ClearAllTiles();
        wet.ClearAllTiles();
        earth.ClearAllTiles();

        // extra road before the start, so the camera never shows the edge of the world
        for (int x = level[0].from - 25; x < level[0].from; x++)
        {
            asphalt.SetTile(new Vector3Int(x, level[0].row, 0), tAsphalt);
            for (int y = EarthBottom; y <= -3; y++) earth.SetTile(new Vector3Int(x, y, 0), tEarth);
        }
        int lastX = level[0].from;
        foreach (Seg s in level)
        {
            for (int x = s.from; x <= s.to; x++)
            {
                switch (s.kind)
                {
                    case "gap":
                        break; // left empty: a piece goes here in the planning phase
                    case "river":
                        earth.SetTile(new Vector3Int(x, -3, 0), tWater);
                        earth.SetTile(new Vector3Int(x, -4, 0), tWaterDeep);
                        for (int y = -12; y <= -5; y++) earth.SetTile(new Vector3Int(x, y, 0), tWaterDeep);
                        break;
                    default:
                        Tilemap map = s.kind == "mud" ? mud : s.kind == "wet" ? wet : asphalt;
                        TileBase tile = s.kind == "mud" ? tMud : s.kind == "wet" ? tWet : tAsphalt;
                        map.SetTile(new Vector3Int(x, s.row, 0), tile);
                        if (s.row == -1) earth.SetTile(new Vector3Int(x, -2, 0), tEarth);
                        for (int y = EarthBottom; y <= -3; y++) earth.SetTile(new Vector3Int(x, y, 0), tEarth);
                        break;
                }
            }
            if (s.to > lastX) lastX = s.to;
        }
        // extra road after the finish, so the world does not end on screen
        Seg last = level[level.Length - 1];
        for (int x = lastX + 1; x <= lastX + 25; x++)
        {
            asphalt.SetTile(new Vector3Int(x, last.row, 0), tAsphalt);
            for (int y = EarthBottom; y <= -3; y++) earth.SetTile(new Vector3Int(x, y, 0), tEarth);
        }

        BuildSlopes(level, asphalt.transform.parent);

        SetUpCollision(asphalt, true, SurfaceType.Asphalt);
        SetUpCollision(mud, true, SurfaceType.Mud);
        SetUpCollision(wet, true, SurfaceType.Wet);
        SetUpCollision(earth, false, SurfaceType.Asphalt);

        GameObject car = GameObject.Find("Car");
        if (car != null)
        {
            Undo.RecordObject(car.transform, "Place car");
            car.transform.position = new Vector3(-6f, -0.4f, 0f);
        }

        EditorSceneManager.MarkSceneDirty(asphalt.gameObject.scene);
        Debug.Log(label + " built: x " + level[0].from + " to " + lastX + ". Save the scene with Ctrl+S.");
    }

    // A raised stretch is one tile higher than the road before it: a car cannot climb a full step,
    // so each raised stretch gets a 2-tile slope in front of it.
    static void BuildSlopes(Seg[] level, Transform grid)
    {
        GameObject old = GameObject.Find("Slopes");
        if (old != null) Undo.DestroyObjectImmediate(old);
        GameObject root = new GameObject("Slopes");
        Undo.RegisterCreatedObjectUndo(root, "Build slopes");
        if (grid != null) root.transform.SetParent(grid, false);

        Sprite art = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Terrain/tile_ramp.png");
        int count = 0;
        for (int i = 1; i < level.Length; i++)
        {
            Seg s = level[i], prev = level[i - 1];
            if (s.row != -1 || prev.row != -2 || prev.kind == "gap" || prev.kind == "river") continue;

            var go = new GameObject("Slope " + s.from);
            go.transform.SetParent(root.transform, false);
            go.transform.position = new Vector3(s.from - 2f, -1f, 0f); // road top before the step is y = -1
            var col = go.AddComponent<PolygonCollider2D>();
            col.points = new[] { new Vector2(0f, 0f), new Vector2(2f, 0f), new Vector2(2f, 1f) };

            // same surface as the raised stretch, so the tyre check still works on the slope
            var surface = go.AddComponent<Surface>();
            surface.type = s.kind == "mud" ? SurfaceType.Mud : s.kind == "wet" ? SurfaceType.Wet : SurfaceType.Asphalt;

            if (art != null)
            {
                var a = new GameObject("Art");
                a.transform.SetParent(go.transform, false);
                a.transform.localPosition = new Vector3(1f, 0.5f, 0f);
                a.transform.localScale = new Vector3(2f, 1f, 1f);
                var sr = a.AddComponent<SpriteRenderer>();
                sr.sprite = art;
                sr.sortingOrder = 4;
            }
            count++;
        }
        Debug.Log(count + " slopes added in front of raised stretches.");
    }

    static Tilemap FindTilemap(string name)
    {
        GameObject go = GameObject.Find(name);
        Tilemap map = go != null ? go.GetComponent<Tilemap>() : null;
        if (map != null) return map;

        // Missing: create it under the Grid so the build can go on.
        Grid grid = Object.FindFirstObjectByType<Grid>();
        if (grid == null)
        {
            Debug.LogError("No Grid in the scene. Add one with GameObject > 2D Object > Tilemap > Rectangular.");
            return null;
        }
        go = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
        Undo.RegisterCreatedObjectUndo(go, "Create " + name);
        go.transform.SetParent(grid.transform, false);
        Debug.LogWarning("Tilemap " + name + " was missing, so it was created under " + grid.name + ".");
        return go.GetComponent<Tilemap>();
    }

    static TileBase LoadTile(string name)
    {
        TileBase tile = AssetDatabase.LoadAssetAtPath<TileBase>(TilePath + name + ".asset");
        if (tile == null) Debug.LogError("Tile not found: " + TilePath + name + ".asset");
        return tile;
    }

    static void SetUpCollision(Tilemap map, bool hasSurface, SurfaceType type)
    {
        GameObject go = map.gameObject;

        TilemapCollider2D tc = go.GetComponent<TilemapCollider2D>();
        if (tc == null) tc = Undo.AddComponent<TilemapCollider2D>(go);

        Rigidbody2D rb = go.GetComponent<Rigidbody2D>();
        if (rb == null) rb = Undo.AddComponent<Rigidbody2D>(go);
        rb.bodyType = RigidbodyType2D.Static;

        if (go.GetComponent<CompositeCollider2D>() == null)
            Undo.AddComponent<CompositeCollider2D>(go);

        tc.compositeOperation = Collider2D.CompositeOperation.Merge;

        Surface surface = go.GetComponent<Surface>();
        if (hasSurface)
        {
            if (surface == null) surface = Undo.AddComponent<Surface>(go);
            surface.type = type;
        }
    }
}

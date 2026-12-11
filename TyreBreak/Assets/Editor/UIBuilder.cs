using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Builds the game's screens from the exported UI sprites.
// Tyre Break > Set Up Level UI (open level)   timer, caps, win, game over, pause
// Tyre Break > Create Main Menu Scene          main menu + how to play
// Tyre Break > Add Scenes to Build             MainMenu, Level1, Level2, Level3
public static class UIBuilder
{
    const string UI = "Assets/Sprites/UI/";
    static readonly Color Panel = new Color(0.169f, 0.184f, 0.227f, 0.95f);   // #2B2F3A
    static readonly Color Ink = new Color(0.118f, 0.122f, 0.141f, 1f);        // #1E1F24
    static readonly Color White = new Color(0.957f, 0.973f, 0.98f, 1f);       // #F4F8FA
    static readonly Color Yellow = new Color(0.91f, 0.773f, 0.278f, 1f);      // #E8C547
    static readonly Color Red = new Color(0.851f, 0.278f, 0.247f, 1f);        // #D9473F

    // ---------------- level UI ----------------
    [MenuItem("Tyre Break/Set Up Level UI (open level)")]
    public static void SetUpLevelUI()
    {
        string scene = EditorSceneManager.GetActiveScene().name;
        string next = scene == "Level1" ? "Level2" : scene == "Level2" ? "Level3" : "";
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null) { Debug.LogError("No Canvas in the scene."); return; }

        foreach (string n in new[] { "UIManager", "Timer", "CapsCounter", "WinPanel", "LosePanel", "PausePanel" })
        {
            GameObject old = GameObject.Find(n);
            if (old != null) Undo.DestroyObjectImmediate(old);
        }
        // panels are inactive at run time, so look for them among the canvas children too
        foreach (Transform t in canvas.transform)
            if (t.name == "PlanningHint") { Undo.DestroyObjectImmediate(t.gameObject); break; }
        foreach (Transform t in canvas.transform)
            if (t.name == "WinPanel" || t.name == "LosePanel" || t.name == "PausePanel") Undo.DestroyObjectImmediate(t.gameObject);

        var mgrGo = new GameObject("UIManager");
        Undo.RegisterCreatedObjectUndo(mgrGo, "Level UI");
        var ui = mgrGo.AddComponent<UIManager>();
        ui.nextScene = next;
        Transform c = canvas.transform;

        // HUD: timer top left, caps top centre
        ui.timerText = MakeText(c, "Timer", "2:00", 44, White, new Vector2(0, 1), new Vector2(140, -60), new Vector2(240, 70));
        ui.capsText = MakeText(c, "CapsCounter", "CAPS 0/3", 36, White, new Vector2(0.5f, 1), new Vector2(380, -60), new Vector2(320, 70));

        // planning instructions, bottom centre, linked to the PlanningManager
        var hintBox = MakeRect(c, "PlanningHint", new Vector2(0.5f, 0), new Vector2(0, 110), new Vector2(1500, 150));
        var hintBg = hintBox.gameObject.AddComponent<Image>();
        hintBg.color = Panel; hintBg.raycastTarget = false;
        var hint = MakeText(hintBox, "Text", "PLAN YOUR TRACK", 32, White, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1440, 140));
        var planning = Object.FindFirstObjectByType<PlanningManager>();
        if (planning != null) { Undo.RecordObject(planning, "Hint"); planning.hintText = hint; }
        else Debug.LogWarning("No PlanningManager: run Set Up Planning first, then this again.");

        // win
        var win = MakePanel(c, "WinPanel", new Vector2(960, 680));
        MakeText(win, "Title", "FINISH!", 80, Yellow, new Vector2(0.5f, 1), new Vector2(0, -90), new Vector2(900, 110));
        ui.starOn = Load("Assets/Sprites/Sprites/star_on.png");
        ui.starOff = Load("Assets/Sprites/Sprites/star_off.png");
        ui.stars = new Image[3];
        for (int i = 0; i < 3; i++)
            ui.stars[i] = MakeImage(win, "Star " + (i + 1), ui.starOff, new Vector2(0.5f, 1), new Vector2(-140 + i * 140, -230), new Vector2(110, 110));
        ui.winStats = MakeText(win, "Stats", "", 36, White, new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(800, 170));
        MakeButton(win, "Retry", UI + "button_retry_dark.png", new Vector2(-300, -250), ui.Retry);
        ui.nextLevelButton = MakeButton(win, "NextLevel", UI + "button_next_level.png", new Vector2(0, -250), ui.NextLevel);
        MakeButton(win, "Menu", UI + "button_menu.png", new Vector2(300, -250), ui.Menu);
        ui.winPanel = win.gameObject;

        // game over
        var lose = MakePanel(c, "LosePanel", new Vector2(960, 600));
        ui.loseTitle = MakeText(lose, "Title", "GRIP LOST!", 80, Red, new Vector2(0.5f, 1), new Vector2(0, -100), new Vector2(900, 110));
        ui.loseReason = MakeText(lose, "Reason", "", 34, White, new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(860, 160));
        MakeButton(lose, "Retry", UI + "button_retry_yellow.png", new Vector2(-180, -200), ui.Retry);
        MakeButton(lose, "Menu", UI + "button_menu.png", new Vector2(180, -200), ui.Menu);
        ui.losePanel = lose.gameObject;

        // pause
        var pause = MakePanel(c, "PausePanel", new Vector2(640, 560));
        MakeText(pause, "Title", "PAUSED", 72, Yellow, new Vector2(0.5f, 1), new Vector2(0, -90), new Vector2(600, 100));
        MakeButton(pause, "Resume", UI + "button_resume.png", new Vector2(0, 30), ui.Resume);
        MakeButton(pause, "Restart", UI + "button_restart_level.png", new Vector2(0, -70), ui.Retry);
        MakeButton(pause, "MainMenu", UI + "button_main_menu.png", new Vector2(0, -170), ui.Menu);
        ui.pausePanel = pause.gameObject;

        // panels start hidden (the UIManager hides them too)
        win.gameObject.SetActive(false); lose.gameObject.SetActive(false); pause.gameObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(mgrGo.scene);
        Debug.Log("Level UI set up in " + scene + (next != "" ? " (next: " + next + ")" : " (last level)") + ". Save with Ctrl+S.");
    }

    // ---------------- main menu ----------------
    [MenuItem("Tyre Break/Create Main Menu Scene")]
    public static void CreateMainMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var sceneAsset = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        camGo.AddComponent<AudioListener>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.557f, 0.82f, 0.941f); // #8ED1F0
        camGo.transform.position = new Vector3(0, 0, -10);

        var es = new GameObject("EventSystem");
        es.AddComponent<UnityEngine.EventSystems.EventSystem>();
        es.AddComponent<InputSystemUIInputModule>();

        var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        Transform c = canvasGo.transform;

        var menu = canvasGo.AddComponent<MainMenu>();

        // title
        var titleBox = MakePanel(c, "TitleBox", new Vector2(1100, 200));
        ((RectTransform)titleBox).anchoredPosition = new Vector2(0, 300);
        titleBox.GetComponent<Image>().color = Panel;
        MakeText(titleBox, "Title", "TYRE BREAK", 110, Yellow, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1050, 180));

        MakeButton(c, "Play", UI + "button_play_primary.png", new Vector2(0, 40), menu.Play);
        MakeButton(c, "HowToPlay", UI + "button_how_to_play.png", new Vector2(0, -60), menu.ShowHowToPlay);
        MakeButton(c, "Quit", UI + "button_quit.png", new Vector2(0, -160), menu.Quit);

        // the car on the road at the bottom
        var road = MakeImage(c, "Road", null, new Vector2(0.5f, 0), new Vector2(0, 90), new Vector2(1920, 180));
        road.color = new Color(0.29f, 0.306f, 0.341f); // #4A4E57
        MakeImage(c, "Car", Load("Assets/Sprites/Sprites/car_slick.png"), new Vector2(0, 0), new Vector2(260, 245), new Vector2(256, 128));

        // how to play
        var how = MakePanel(c, "HowToPlayPanel", new Vector2(1500, 860));
        MakeText(how, "Title", "HOW TO PLAY", 72, Yellow, new Vector2(0.5f, 1), new Vector2(0, -80), new Vector2(1400, 100));
        MakeText(how, "Body",
            "1. PLAN: before each race, click every slot to place a ramp or a bridge.\n" +
            "    Big gaps need the ramp. Rivers need the bridge (it spans 4 tiles at most).\n\n" +
            "2. SWAP: the car drives itself. Press SPACE or click to change tyre:\n" +
            "    Slick > Off-road > Wet > Slick.\n\n" +
            "3. SURVIVE: match the tyre to the surface. Signs show what comes next.\n" +
            "    Slick = asphalt and the ramp, Off-road = mud and nails, Wet = wet road.\n\n" +
            "Wrong tyre for too long and the grip runs out. ESC pauses.\n" +
            "STARS: 1 for finishing, 1 for all valve caps, 1 for beating the time goal\n" +
            "    (shown before each race).",
            32, White, new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(1380, 560));
        MakeButton(how, "Back", UI + "button_back.png", new Vector2(-260, -350), menu.HideHowToPlay);
        MakeButton(how, "Play", UI + "button_play_primary.png", new Vector2(260, -350), menu.Play);
        menu.howToPlayPanel = how.gameObject;
        how.gameObject.SetActive(false);

        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        EditorSceneManager.SaveScene(sceneAsset, "Assets/Scenes/MainMenu.unity");
        AddScenesToBuild();
        Debug.Log("Main menu created at Assets/Scenes/MainMenu.unity.");
    }

    // ---------------- background ----------------
    // Looks in Assets/Sprites/Background for bg_clouds, bg_city, bg_hills_far, bg_hills_near and bg_trees (any can be missing).
    [MenuItem("Tyre Break/Add Background (open level)")]
    public static void AddBackground()
    {
        GameObject old = GameObject.Find("Background");
        if (old != null) Undo.DestroyObjectImmediate(old);
        var root = new GameObject("Background");
        Undo.RegisterCreatedObjectUndo(root, "Background");

        Camera cam = Camera.main;
        if (cam != null)
        {
            Undo.RecordObject(cam, "Sky");
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.557f, 0.82f, 0.941f); // sky #8ED1F0
        }

        // name, parallax factor (1 = stays with the camera), bottom edge (world y), sorting order
        var layers = new (string file, float factor, float bottom, int order)[]
        {
            ("bg_clouds",     0.9f,  3.0f, -40),
            ("bg_city",       0.65f, -1.5f, -25),
            ("bg_hills_far",  0.75f, -1.5f, -30),
            ("bg_hills_near", 0.55f, -1.5f, -20),
            ("bg_trees",      0.35f, -1.2f, -10),
        };
        int added = 0;
        foreach (var l in layers)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Background/" + l.file + ".png");
            if (sprite == null) { Debug.LogWarning("Not found, skipped: Assets/Sprites/Background/" + l.file + ".png"); continue; }
            var go = new GameObject(l.file);
            go.transform.SetParent(root.transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = l.order;
            var p = go.AddComponent<ParallaxLayer>();
            p.factor = l.factor;
            p.baseY = l.bottom + sprite.bounds.size.y / 2f;
            p.cam = cam != null ? cam.transform : null;
            go.transform.position = new Vector3(0f, p.baseY, 0f);
            added++;
        }
        // solid green strip behind the trees, so no sky shows between hills at road level
        const string fillPath = "Assets/Sprites/Background/hills_base.asset";
        Sprite fillSprite = AssetDatabase.LoadAssetAtPath<Sprite>(fillPath);
        if (fillSprite == null)
        {
            var tex = new Texture2D(4, 4);
            var px = new Color32[16];
            for (int i = 0; i < 16; i++) px[i] = new Color32(76, 138, 94, 255);
            tex.SetPixels32(px);
            tex.filterMode = FilterMode.Point;
            tex.Apply();
            tex.name = "hills_base_tex";
            AssetDatabase.CreateAsset(tex, fillPath);
            fillSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            fillSprite.name = "hills_base";
            AssetDatabase.AddObjectToAsset(fillSprite, fillPath);
            AssetDatabase.SaveAssets();
        }
        var fill = new GameObject("hills_base");
        fill.transform.SetParent(root.transform, false);
        var fsr = fill.AddComponent<SpriteRenderer>();
        fsr.sprite = fillSprite;
        fsr.drawMode = SpriteDrawMode.Simple;
        fsr.sortingOrder = -15;
        fill.transform.localScale = new Vector3(400f, 3.1f, 1f);
        fill.transform.position = new Vector3(140f, -3f + 1.55f, 0f);
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Background: " + added + " layer(s) added. Save with Ctrl+S.");
    }

    // ---------------- speed ----------------
    // Car speed and time star for the open level. Change the numbers here and run the menu again.
    const float RightSpeed = 4f, WrongSpeed = 2f;
    // time star: finish with at least this many seconds left (one value per level)
    static float StarTimeFor(string scene) => scene == "Level1" ? 50f : scene == "Level2" ? 50f : 53f;

    [MenuItem("Tyre Break/Apply Speed Settings (open level)")]
    public static void ApplySpeed()
    {
        var car = Object.FindFirstObjectByType<CarController>();
        var gm = Object.FindFirstObjectByType<GameManager>();
        if (car == null || gm == null) { Debug.LogError("Open a level first (needs the Car and the GameManager)."); return; }
        Undo.RecordObject(car, "Speed");
        Undo.RecordObject(gm, "Speed");
        car.rightTyreSpeed = RightSpeed;
        car.wrongTyreSpeed = WrongSpeed;
        float StarTimeLeft = StarTimeFor(car.gameObject.scene.name);
        gm.starTimeLeft = StarTimeLeft;
        EditorUtility.SetDirty(car);
        EditorUtility.SetDirty(gm);
        EditorSceneManager.MarkSceneDirty(car.gameObject.scene);
        Debug.Log("Speed " + RightSpeed + " (wrong tyre " + WrongSpeed + "), time star with " + StarTimeLeft + " s left. Save with Ctrl+S.");
    }

    // ---------------- confetti ----------------
    [MenuItem("Tyre Break/Add Confetti (open level)")]
    public static void AddConfetti()
    {
        Camera cam = Camera.main;
        if (cam == null) { Debug.LogError("No main camera in the open scene."); return; }
        GameObject old = GameObject.Find("Confetti");
        if (old != null) Undo.DestroyObjectImmediate(old);
        var go = new GameObject("Confetti");
        Undo.RegisterCreatedObjectUndo(go, "Confetti");
        go.transform.SetParent(cam.transform, false);
        go.transform.localPosition = new Vector3(0f, 6f, 10f);   // above the top of the screen

        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.duration = 3f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(3f, 5f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 4f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.3f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.gravityModifier = 0.3f;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.useUnscaledTime = true;
        main.maxParticles = 600;
        var colours = new Gradient();
        colours.SetKeys(
            new[] { new GradientColorKey(new Color(0.91f, 0.76f, 0.25f), 0f), new GradientColorKey(new Color(0.9f, 0.3f, 0.3f), 0.33f),
                    new GradientColorKey(new Color(0.3f, 0.6f, 0.95f), 0.66f), new GradientColorKey(new Color(0.4f, 0.8f, 0.4f), 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        main.startColor = new ParticleSystem.MinMaxGradient(colours) { mode = ParticleSystemGradientMode.RandomColor };

        var em = ps.emission;
        em.rateOverTime = 0f;
        em.SetBursts(new[] { new ParticleSystem.Burst(0f, 250), new ParticleSystem.Burst(0.6f, 150) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(20f, 0.5f, 0.1f);
        shape.rotation = new Vector3(90f, 0f, 0f);   // emit downwards

        var rot = ps.rotationOverLifetime;
        rot.enabled = true;
        rot.z = new ParticleSystem.MinMaxCurve(-4f, 4f);

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Default-ParticleSystem.mat");
        r.sortingOrder = 50;

        go.AddComponent<Confetti>();
        EditorSceneManager.MarkSceneDirty(go.scene);
        Debug.Log("Confetti added. Save with Ctrl+S.");
    }

    // ---------------- menu animation ----------------
    // Open the MainMenu scene first. Safe to run again.
    [MenuItem("Tyre Break/Add Menu Animation (open scene)")]
    public static void AddMenuAnimation()
    {
        var canvas = Object.FindFirstObjectByType<MainMenu>();
        if (canvas == null) { Debug.LogError("Open the MainMenu scene first."); return; }
        Transform c = canvas.transform;
        foreach (string n in new[] { "MenuBackground", "RoadLines" })
        {
            Transform old = c.Find(n);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
        }

        // background layers: (file, speed in px/s, bottom y in px)
        var bg = new GameObject("MenuBackground", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(bg, "Menu animation");
        var bgRt = (RectTransform)bg.transform;
        bgRt.SetParent(c, false);
        bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero; bgRt.offsetMax = Vector2.zero;
        bg.transform.SetAsFirstSibling();

        var layers = new (string file, float speed, float bottom)[]
        {
            ("bg_clouds", 15f, 700f), ("bg_hills_far", 40f, 180f), ("bg_city", 60f, 180f),
            ("hills_base", 0f, 180f), ("bg_hills_near", 90f, 180f), ("bg_trees", 150f, 180f),
        };
        foreach (var l in layers)
        {
            if (l.file == "hills_base")
            {
                var fill = MakeImage(bg.transform, "hills_base", null, new Vector2(0.5f, 0), new Vector2(0, l.bottom + 50), new Vector2(1920, 100));
                fill.color = new Color32(76, 138, 94, 255);
                continue;
            }
            Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Background/" + l.file + ".png");
            if (sp == null) { Debug.LogWarning("Not found: " + l.file); continue; }
            float w = sp.rect.width, h = sp.rect.height;
            int copies = Mathf.CeilToInt(1920f / w) + 1;
            var strip = new GameObject(l.file, typeof(RectTransform));
            var srt = (RectTransform)strip.transform;
            srt.SetParent(bg.transform, false);
            srt.anchorMin = srt.anchorMax = new Vector2(0, 0);
            srt.pivot = new Vector2(0, 0);
            srt.sizeDelta = new Vector2(w * copies, h);
            srt.anchoredPosition = new Vector2(0, l.bottom);
            for (int i = 0; i < copies; i++)
            {
                var img = MakeImage(strip.transform, l.file + " " + i, sp, new Vector2(0, 0), Vector2.zero, new Vector2(w, h));
                var irt = img.rectTransform;
                irt.pivot = new Vector2(0, 0);
                irt.anchoredPosition = new Vector2(i * w, 0);
                img.raycastTarget = false;
            }
            var sc = strip.AddComponent<UIScroller>();
            sc.speed = l.speed;
            sc.width = w;
        }

        // white dashes on the road, moving fast
        Transform road = c.Find("Road");
        var lines = new GameObject("RoadLines", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(lines, "Menu animation");
        var lrt = (RectTransform)lines.transform;
        lrt.SetParent(c, false);
        lrt.anchorMin = lrt.anchorMax = new Vector2(0, 0);
        lrt.pivot = new Vector2(0, 0);
        lrt.sizeDelta = new Vector2(1920 + 160, 12);
        lrt.anchoredPosition = new Vector2(0, 150);
        for (int i = 0; i < 14; i++)
        {
            var d = MakeImage(lines.transform, "Dash " + i, null, new Vector2(0, 0.5f), new Vector2(i * 160 + 40, 0), new Vector2(80, 10));
            d.color = new Color(0.92f, 0.92f, 0.92f);
            d.raycastTarget = false;
        }
        var ls = lines.AddComponent<UIScroller>();
        ls.speed = 400f;
        ls.width = 160f;
        if (road != null) lines.transform.SetSiblingIndex(road.GetSiblingIndex() + 1);

        // car: bounce and tyre swaps
        Transform car = c.Find("Car");
        if (car != null)
        {
            car.SetAsLastSibling();
            var mc = car.GetComponent<MenuCar>();
            if (mc == null) mc = Undo.AddComponent<MenuCar>(car.gameObject);
            mc.tyres = new[] { Load("Assets/Sprites/Sprites/car_slick.png"), Load("Assets/Sprites/Sprites/car_offroad.png"), Load("Assets/Sprites/Sprites/car_wet.png") };
        }
        // keep the how-to-play panel on top of everything
        Transform how = c.Find("HowToPlayPanel");
        if (how != null) how.SetAsLastSibling();

        // title and Play button pulse
        Transform title = c.Find("TitleBox");
        if (title != null && title.GetComponent<UIPulse>() == null) { var p = Undo.AddComponent<UIPulse>(title.gameObject); p.amount = 0.04f; p.speed = 2f; }
        Transform play = c.Find("Play");
        if (play != null && play.GetComponent<UIPulse>() == null) { var p = Undo.AddComponent<UIPulse>(play.gameObject); p.amount = 0.06f; p.speed = 4f; }

        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Debug.Log("Menu animation added. Save with Ctrl+S.");
    }

    // ---------------- music ----------------
    // Uses Assets/Audio/Music/<scene name> (e.g. Level2.mp3) if it exists, otherwise the first file there.
    [MenuItem("Tyre Break/Add Music (open scene)")]
    public static void AddMusic()
    {
        string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Audio/Music" });
        if (guids.Length == 0) { Debug.LogError("Put the music file in Assets/Audio/Music first."); return; }
        string scene = EditorSceneManager.GetActiveScene().name;
        string path = AssetDatabase.GUIDToAssetPath(guids[0]);
        foreach (string g in guids)
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            if (Path.GetFileNameWithoutExtension(p) == scene) path = p;
        }
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        GameObject old = GameObject.Find("Music");
        if (old != null) Undo.DestroyObjectImmediate(old);
        var go = new GameObject("Music");
        Undo.RegisterCreatedObjectUndo(go, "Music");
        var source = go.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.playOnAwake = false;
        go.AddComponent<MusicPlayer>();
        // the camera needs an AudioListener, or nothing is heard
        if (Object.FindFirstObjectByType<AudioListener>() == null && Camera.main != null)
            Undo.AddComponent<AudioListener>(Camera.main.gameObject);
        EditorSceneManager.MarkSceneDirty(go.scene);
        Debug.Log("Music: " + clip.name + " added. Save with Ctrl+S.");
    }

    // ---------------- build list ----------------
    [MenuItem("Tyre Break/Add Scenes to Build")]
    public static void AddScenesToBuild()
    {
        string[] paths = { "Assets/Scenes/MainMenu.unity", "Assets/Scenes/Level1.unity", "Assets/Scenes/Level2.unity", "Assets/Scenes/Level3.unity" };
        var list = new System.Collections.Generic.List<EditorBuildSettingsScene>();
        foreach (string p in paths)
        {
            if (System.IO.File.Exists(p)) list.Add(new EditorBuildSettingsScene(p, true));
            else Debug.LogWarning("Scene not found, not added: " + p);
        }
        EditorBuildSettings.scenes = list.ToArray();
        Debug.Log(list.Count + " scenes in the build, MainMenu first.");
    }

    // ---------------- helpers ----------------
    static Sprite Load(string path)
    {
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (s == null) Debug.LogWarning("Sprite not found: " + path);
        return s;
    }

    static Font UIFont() => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    static RectTransform MakeRect(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(go, "UI");
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    static Transform MakePanel(Transform parent, string name, Vector2 size)
    {
        var rt = MakeRect(parent, name, new Vector2(0.5f, 0.5f), Vector2.zero, size);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = Panel;
        var outline = rt.gameObject.AddComponent<Outline>();
        outline.effectColor = Ink;
        outline.effectDistance = new Vector2(8, -8);
        return rt;
    }

    static Text MakeText(Transform parent, string name, string text, int size, Color color, Vector2 anchor, Vector2 pos, Vector2 box)
    {
        var rt = MakeRect(parent, name, anchor, pos, box);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = UIFont();
        t.text = text;
        t.fontSize = size;
        t.fontStyle = FontStyle.Bold;
        t.color = color;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    static Image MakeImage(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var rt = MakeRect(parent, name, anchor, pos, size);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = sprite != null;
        img.raycastTarget = false;
        return img;
    }

    static GameObject MakeButton(Transform parent, string name, string spritePath, Vector2 pos, UnityAction action)
    {
        Sprite s = Load(spritePath);
        Vector2 size = s != null ? new Vector2(s.rect.width, s.rect.height) : new Vector2(320, 66);
        var rt = MakeRect(parent, name, new Vector2(0.5f, 0.5f), pos, size);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = s;
        var btn = rt.gameObject.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(btn.onClick, action);
        return rt.gameObject;
    }
}

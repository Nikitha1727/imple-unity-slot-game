using System.IO;
using SimpleSlots;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Editor-only setup. The saved scene contains normal, editable GameObjects.
[InitializeOnLoad]
public static class SlotProjectSetup
{
    private const string ScenePath = "Assets/Scenes/SlotGame.unity";
    private const string ArtPath = "Assets/Art/Provided/";
    private static Font font;
    private static readonly Color Ink = new Color(0.07f, 0.08f, 0.17f);

    static SlotProjectSetup()
    {
        if (!Application.isBatchMode) EditorApplication.delayCall += EnsureProject;
    }

    public static void EnsureProject()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += EnsureProject;
            return;
        }
        if (!File.Exists(ScenePath)) CreateScene();
    }

    [MenuItem("Slot Game/Open Game Scene")]
    public static void OpenScene()
    {
        EnsureProject();
        EditorSceneManager.OpenScene(ScenePath);
    }

    // Deliberately explicit: rebuilding is only necessary to restore the default layout.
    [MenuItem("Slot Game/Recreate Default Scene")]
    public static void RecreateScene()
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) CreateScene();
    }

    private static void CreateScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Prefabs");
        foreach (string path in Directory.GetFiles(ArtPath, "*.png"))
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer == null) continue;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Main Camera", typeof(Camera));
        camera.tag = "MainCamera";
        camera.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        camera.GetComponent<Camera>().backgroundColor = Ink;
        camera.transform.position = new Vector3(0, 0, -10);
        var canvasObject = new GameObject("Game Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        Transform canvas = canvasObject.transform;
        var background = Picture("Background", canvas, Vector2.zero, new Vector2(1280, 720), "bg_gradient");
        background.preserveAspect = false;
        var bgRect = background.rectTransform;
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        Label("Title", canvas, "SLOT MACHINE", new Vector2(0, 310), new Vector2(800, 60), 34);
        Picture("Machine Cabinet", canvas, new Vector2(-200, 10), new Vector2(652.8f, 499.2f), "slot-machine1");
        Label("Rule", canvas, "Match the three centre symbols.", new Vector2(320, 220), new Vector2(420, 45), 22);
        Panel("Payout Panel", canvas, new Vector2(320, 15), new Vector2(370, 330), new Color(0.06f, 0.07f, 0.17f, 0.94f));
        var payouts = Label("Payout Table", canvas, "", new Vector2(320, 25), new Vector2(350, 260), 22);
        var credits = Label("Credits", canvas, "CREDITS  1000", new Vector2(320, -175), new Vector2(370, 45), 26);
        var bet = Label("Bet", canvas, "BET  10", new Vector2(-415, -285), new Vector2(180, 50), 24);
        var result = Label("Result", canvas, "Match all three symbols to win.", new Vector2(0, -230), new Vector2(1150, 50), 24);
        var spin = MakeButton("Spin Button", canvas, "SPIN", new Vector2(-195, -285), new Vector2(205, 58), new Color(0.93f, 0.64f, 0.14f));
        var reset = MakeButton("Reset Button", canvas, "RESET CREDITS", new Vector2(320, -285), new Vector2(250, 58), new Color(0.34f, 0.4f, 0.63f));
        Label("Footer", canvas, "Practice credits only  |  Fixed bet: 10  |  Payout includes the total award", new Vector2(0, -335), new Vector2(1200, 30), 16);

        Reel[] reels = new Reel[3];
        for (int i = 0; i < reels.Length; i++)
        {
            if (i > 0)
            {
                var existingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Reel.prefab");
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(existingPrefab, canvas);
                instance.name = "Reel " + (i + 1);
                instance.GetComponent<RectTransform>().anchoredPosition = new Vector2(-300 + i * 104, -20.4f);
                reels[i] = instance.GetComponent<Reel>();
                continue;
            }
            GameObject window = Rect("Reel " + (i + 1), canvas,
                new Vector2(-300 + i * 104, -20.4f), new Vector2(88, 140));
            window.AddComponent<RectMask2D>();
            var strip = Rect("Moving Symbols", window.transform, Vector2.zero, new Vector2(88, 282)).GetComponent<RectTransform>();
            Image[] images = new Image[3];
            for (int j = 0; j < 3; j++)
            {
                images[j] = Picture("Symbol " + j, strip, new Vector2(0, (1 - j) * 94), new Vector2(76, 76), "slot-symbol" + (j + 1));
            }
            var reel = window.AddComponent<Reel>();
            var data = new SerializedObject(reel);
            data.FindProperty("strip").objectReferenceValue = strip;
            SetArray(data, "symbolImages", images);
            data.ApplyModifiedPropertiesWithoutUndo();
            if (i == 0)
            {
                GameObject prefab = PrefabUtility.SaveAsPrefabAsset(window, "Assets/Prefabs/Reel.prefab");
                Object.DestroyImmediate(window);
                window = (GameObject)PrefabUtility.InstantiatePrefab(prefab, canvas);
                window.name = "Reel 1";
                reel = window.GetComponent<Reel>();
            }
            reels[i] = reel;
        }
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        var controller = new GameObject("Slot Game Controller").AddComponent<SlotGame>();
        var settings = new SerializedObject(controller);
        SetArray(settings, "reels", reels);
        string[] names = { "Sevens", "Cherries", "Bells", "Bars" };
        int[] multipliers = { 20, 5, 10, 15 };
        var symbols = settings.FindProperty("symbols");
        symbols.arraySize = 4;
        for (int i = 0; i < 4; i++)
        {
            var symbol = symbols.GetArrayElementAtIndex(i);
            symbol.FindPropertyRelative("displayName").stringValue = names[i];
            symbol.FindPropertyRelative("sprite").objectReferenceValue = LoadSprite("slot-symbol" + (i + 1));
            symbol.FindPropertyRelative("payoutMultiplier").intValue = multipliers[i];
        }
        Reference(settings, "creditsText", credits);
        Reference(settings, "betText", bet);
        Reference(settings, "resultText", result);
        Reference(settings, "payoutText", payouts);
        Reference(settings, "spinButton", spin);
        Reference(settings, "resetButton", reset);
        settings.ApplyModifiedPropertiesWithoutUndo();
        PlayerSettings.companyName = "SimpleSlots";
        PlayerSettings.productName = "Slot Game";
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;
        PlayerSettings.runInBackground = true;
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Selection.activeObject = controller;
        Debug.Log("Slot Game scene is ready. Press Play to try it.");
    }

    [MenuItem("Slot Game/Build WebGL")]
    public static void BuildWebGL()
    {
        EnsureProject();
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            throw new System.InvalidOperationException("Install Web Build Support through Unity Hub first.");
        // Uncompressed output works with a basic local HTTP server.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.dataCaching = false;
        Directory.CreateDirectory("Build/WebGL");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath }, locationPathName = "Build/WebGL",
            target = BuildTarget.WebGL, options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("WebGL build failed: " + report.summary.result);
        // Keep Unity's standard page responsive without changing the game layout.
        File.Copy("Assets/UI/WebGLPage.css", "Build/WebGL/TemplateData/game-page.css", true);
        const string indexPath = "Build/WebGL/index.html";
        string page = File.ReadAllText(indexPath);
        page = page.Replace("</head>", "<link rel=\"stylesheet\" href=\"TemplateData/game-page.css\">\n</head>");
        File.WriteAllText(indexPath, page);
        Debug.Log("WebGL build finished in Build/WebGL.");
    }

    private static GameObject Rect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var obj = new GameObject(name, typeof(RectTransform));
        var rect = obj.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return obj;
    }

    private static Image Picture(string name, Transform parent, Vector2 position, Vector2 size, string sprite)
    {
        var image = Rect(name, parent, position, size).AddComponent<Image>();
        image.sprite = LoadSprite(sprite);
        image.preserveAspect = true;
        image.raycastTarget = false;
        return image;
    }

    private static Sprite LoadSprite(string name) { return AssetDatabase.LoadAssetAtPath<Sprite>(ArtPath + name + ".png"); }

    private static void Panel(string name, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        var image = Rect(name, parent, position, size).AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
    }

    private static Text Label(string name, Transform parent, string text, Vector2 position, Vector2 size, int fontSize)
    {
        var label = Rect(name, parent, position, size).AddComponent<Text>();
        label.font = font;
        label.text = text;
        label.fontSize = fontSize;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.raycastTarget = false;
        return label;
    }

    private static Button MakeButton(string name, Transform parent, string caption, Vector2 position, Vector2 size, Color color)
    {
        var obj = Rect(name, parent, position, size);
        var image = obj.AddComponent<Image>();
        image.color = color;
        var button = obj.AddComponent<Button>();
        button.targetGraphic = image;
        Label("Label", obj.transform, caption, Vector2.zero, size, 23).color = Color.white;
        return button;
    }

    private static void Reference(SerializedObject obj, string property, Object value)
    { obj.FindProperty(property).objectReferenceValue = value; }

    private static void SetArray<T>(SerializedObject obj, string property, T[] values) where T : Object
    {
        var array = obj.FindProperty(property);
        array.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }
}

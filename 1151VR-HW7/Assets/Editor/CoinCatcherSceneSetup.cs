using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Builds the HW7 Coin Catcher materials, prefabs (Gold/Silver/Copper),
/// 3D player character, CoinFactory, GameDirector, and UI inside SampleScene.
/// </summary>
[InitializeOnLoad]
public static class CoinCatcherSceneSetup
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string MaterialsFolder = "Assets/Materials";
    private const string PrefabsFolder = "Assets/Prefabs";
    private const string GoldPrefabPath = PrefabsFolder + "/GoldCoin.prefab";
    private const string SilverPrefabPath = PrefabsFolder + "/SilverCoin.prefab";
    private const string CopperPrefabPath = PrefabsFolder + "/CopperCoin.prefab";
    private const string AutoSetupSessionKey = "HW7_CoinCatcher_AutoSetup_Done";

    static CoinCatcherSceneSetup()
    {
        EditorApplication.delayCall += RunAutoSetupIfNeeded;
    }

    private static void RunAutoSetupIfNeeded()
    {
        if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            return;
        }

        if (AssetDatabase.IsAssetImportWorkerProcess())
        {
            return;
        }

        if (SessionState.GetBool(AutoSetupSessionKey, false))
        {
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<GameObject>(GoldPrefabPath) != null)
        {
            SessionState.SetBool(AutoSetupSessionKey, true);
            return;
        }

        SessionState.SetBool(AutoSetupSessionKey, true);
        SetupScene();
    }

    [MenuItem("Tools/HW7/Setup Coin Catcher Scene")]
    public static void SetupScene()
    {
        EnsureFolder("Assets", "Scripts");
        EnsureFolder("Assets", "Materials");
        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets", "Scenes");

        // Coin materials
        Material goldOuter = CreateOrUpdateMaterial(
            MaterialsFolder + "/GoldCoinMat.mat",
            new Color(1.00f, 0.80f, 0.16f),
            0.55f,
            0.78f,
            new Color(0.28f, 0.20f, 0.02f)
        );
        Material goldInner = CreateOrUpdateMaterial(
            MaterialsFolder + "/GoldCoinInnerMat.mat",
            new Color(1.00f, 0.90f, 0.42f),
            0.45f,
            0.84f,
            new Color(0.22f, 0.17f, 0.03f)
        );

        Material silverOuter = CreateOrUpdateMaterial(
            MaterialsFolder + "/SilverCoinMat.mat",
            new Color(0.82f, 0.86f, 0.92f),
            0.55f,
            0.80f,
            new Color(0.14f, 0.16f, 0.20f)
        );
        Material silverInner = CreateOrUpdateMaterial(
            MaterialsFolder + "/SilverCoinInnerMat.mat",
            new Color(0.94f, 0.96f, 0.99f),
            0.42f,
            0.86f,
            new Color(0.16f, 0.18f, 0.22f)
        );

        Material copperOuter = CreateOrUpdateMaterial(
            MaterialsFolder + "/CopperCoinMat.mat",
            new Color(0.82f, 0.47f, 0.22f),
            0.50f,
            0.70f,
            new Color(0.18f, 0.08f, 0.02f)
        );
        Material copperInner = CreateOrUpdateMaterial(
            MaterialsFolder + "/CopperCoinInnerMat.mat",
            new Color(0.92f, 0.61f, 0.35f),
            0.40f,
            0.74f,
            new Color(0.16f, 0.08f, 0.02f)
        );

        // Character & stage materials
        Material playerBodyMat = CreateOrUpdateMaterial(
            MaterialsFolder + "/PlayerBodyMat.mat",
            new Color(0.18f, 0.46f, 0.86f),
            0.10f,
            0.45f,
            Color.black
        );
        Material playerHeadMat = CreateOrUpdateMaterial(
            MaterialsFolder + "/PlayerHeadMat.mat",
            new Color(0.98f, 0.82f, 0.69f),
            0.0f,
            0.32f,
            Color.black
        );
        Material playerAccentMat = CreateOrUpdateMaterial(
            MaterialsFolder + "/PlayerAccentMat.mat",
            new Color(0.10f, 0.16f, 0.28f),
            0.15f,
            0.55f,
            Color.black
        );
        Material basketMat = CreateOrUpdateMaterial(
            MaterialsFolder + "/CatchBasketMat.mat",
            new Color(0.76f, 0.50f, 0.24f),
            0.08f,
            0.40f,
            Color.black
        );
        Material groundMat = CreateOrUpdateMaterial(
            MaterialsFolder + "/GroundMat.mat",
            new Color(0.24f, 0.30f, 0.38f),
            0.05f,
            0.35f,
            Color.black
        );
        Material laneStripeMat = CreateOrUpdateMaterial(
            MaterialsFolder + "/LaneStripeMat.mat",
            new Color(0.94f, 0.96f, 0.99f),
            0.0f,
            0.30f,
            new Color(0.08f, 0.09f, 0.10f)
        );
        Material bumperMat = CreateOrUpdateMaterial(
            MaterialsFolder + "/BoundaryBumperMat.mat",
            new Color(0.95f, 0.55f, 0.18f),
            0.15f,
            0.50f,
            Color.black
        );

        // Coin prefabs (Gold: 1000, Silver: 100, Copper: 10)
        GameObject goldPrefab = CreateCoinPrefab(GoldPrefabPath, "GoldCoin", "Gold", 1000, 6.2f, 0.88f, goldOuter, goldInner);
        GameObject silverPrefab = CreateCoinPrefab(SilverPrefabPath, "SilverCoin", "Silver", 100, 5.4f, 0.96f, silverOuter, silverInner);
        GameObject copperPrefab = CreateCoinPrefab(CopperPrefabPath, "CopperCoin", "Copper", 10, 4.6f, 1.04f, copperOuter, copperInner);

        // Open SampleScene
        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        // Remove previous generated root objects if re-running setup
        RemoveRootIfExists(scene, "Environment");
        RemoveRootIfExists(scene, "Player");
        RemoveRootIfExists(scene, "CoinFactory");
        RemoveRootIfExists(scene, "GameDirector");
        RemoveRootIfExists(scene, "HUDCanvas");
        RemoveRootIfExists(scene, "EventSystem");

        ConfigureOrientationSettings();
        ConfigureCameraAndLight();
        CreateEnvironment(groundMat, laneStripeMat, bumperMat);
        PlayerController player = CreatePlayer(playerBodyMat, playerHeadMat, playerAccentMat, basketMat);
        CoinFactory factory = CreateCoinFactory(goldPrefab, silverPrefab, copperPrefab);
        GameDirector director = CreateGameDirector();

        HUDRefs hud = CreateHUD(director);
        CreateEventSystem();

        // Wire PlayerController -> GameDirector
        SerializedObject playerSo = new SerializedObject(player);
        playerSo.FindProperty("gameDirector").objectReferenceValue = director;
        playerSo.ApplyModifiedPropertiesWithoutUndo();

        // Wire GameDirector -> Scene & UI references
        SerializedObject directorSo = new SerializedObject(director);
        directorSo.FindProperty("gameDuration").floatValue = 60f;
        directorSo.FindProperty("lowTimeThreshold").floatValue = 10f;
        directorSo.FindProperty("pauseTimeScaleOnGameOver").boolValue = true;
        directorSo.FindProperty("player").objectReferenceValue = player;
        directorSo.FindProperty("coinFactory").objectReferenceValue = factory;
        directorSo.FindProperty("moneyText").objectReferenceValue = hud.MoneyText;
        directorSo.FindProperty("timerText").objectReferenceValue = hud.TimerText;
        directorSo.FindProperty("gameOverPanel").objectReferenceValue = hud.GameOverPanel;
        directorSo.FindProperty("finalMoneyText").objectReferenceValue = hud.FinalMoneyText;
        directorSo.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[CoinCatcherSceneSetup] HW7 Coin Catcher prefabs and SampleScene configured successfully (iPhone 18 Pro Landscape 2622x1206 UI).");
    }

    [MenuItem("Tools/HW7/Apply iPhone 18 Pro Landscape UI")]
    public static void ApplyIPhone18ProLandscapeUI()
    {
        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        GameDirector director = Object.FindAnyObjectByType<GameDirector>();
        if (director == null)
        {
            Debug.LogWarning("[CoinCatcherSceneSetup] GameDirector not found in SampleScene. Running full setup.");
            SetupScene();
            return;
        }

        ConfigureOrientationSettings();
        RemoveRootIfExists(scene, "HUDCanvas");
        HUDRefs hud = CreateHUD(director);

        SerializedObject directorSo = new SerializedObject(director);
        directorSo.FindProperty("moneyText").objectReferenceValue = hud.MoneyText;
        directorSo.FindProperty("timerText").objectReferenceValue = hud.TimerText;
        directorSo.FindProperty("gameOverPanel").objectReferenceValue = hud.GameOverPanel;
        directorSo.FindProperty("finalMoneyText").objectReferenceValue = hud.FinalMoneyText;
        directorSo.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();

        Debug.Log("[CoinCatcherSceneSetup] Updated HUDCanvas for iPhone 18 Pro Landscape (2622x1206) with SafeAreaFitter.");
    }

    private static void ConfigureOrientationSettings()
    {
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
    }

    private static void ConfigureCameraAndLight()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            mainCamera = camObj.AddComponent<Camera>();
            camObj.AddComponent<AudioListener>();
        }

        mainCamera.transform.position = new Vector3(0f, 3.8f, -13.5f);
        mainCamera.transform.rotation = Quaternion.Euler(2f, 0f, 0f);
        mainCamera.fieldOfView = 50f;
        mainCamera.clearFlags = CameraClearFlags.Skybox;

        Light[] lights = Object.FindObjectsByType<Light>();
        for (int i = 0; i < lights.Length; i++)
        {
            if (lights[i].type == LightType.Directional)
            {
                lights[i].transform.rotation = Quaternion.Euler(42f, -28f, 0f);
                lights[i].intensity = 2.0f;
                break;
            }
        }
    }

    private static void CreateEnvironment(Material groundMat, Material laneStripeMat, Material bumperMat)
    {
        GameObject root = new GameObject("Environment");

        CreatePrimitiveChild(
            "Ground",
            PrimitiveType.Cube,
            root.transform,
            new Vector3(0f, -0.35f, 0f),
            Quaternion.identity,
            new Vector3(15.8f, 0.7f, 2.8f),
            groundMat,
            keepCollider: false
        );

        CreatePrimitiveChild(
            "LaneStripe",
            PrimitiveType.Cube,
            root.transform,
            new Vector3(0f, 0.01f, 0f),
            Quaternion.identity,
            new Vector3(14.8f, 0.02f, 0.28f),
            laneStripeMat,
            keepCollider: false
        );

        CreatePrimitiveChild(
            "LeftBoundary",
            PrimitiveType.Cube,
            root.transform,
            new Vector3(-7.7f, 0.35f, 0f),
            Quaternion.identity,
            new Vector3(0.4f, 0.7f, 1.4f),
            bumperMat,
            keepCollider: false
        );

        CreatePrimitiveChild(
            "RightBoundary",
            PrimitiveType.Cube,
            root.transform,
            new Vector3(7.7f, 0.35f, 0f),
            Quaternion.identity,
            new Vector3(0.4f, 0.7f, 1.4f),
            bumperMat,
            keepCollider: false
        );
    }

    private static PlayerController CreatePlayer(
        Material bodyMat,
        Material headMat,
        Material accentMat,
        Material basketMat)
    {
        GameObject playerObj = new GameObject("Player");
        playerObj.tag = "Player";
        playerObj.transform.position = Vector3.zero;

        Rigidbody rb = playerObj.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        BoxCollider collider = playerObj.AddComponent<BoxCollider>();
        collider.isTrigger = false;
        collider.center = new Vector3(0f, 1.15f, 0f);
        collider.size = new Vector3(1.65f, 2.25f, 1.15f);

        GameObject visualRoot = new GameObject("Visual");
        visualRoot.transform.SetParent(playerObj.transform, false);

        // Torso
        CreatePrimitiveChild(
            "Body",
            PrimitiveType.Capsule,
            visualRoot.transform,
            new Vector3(0f, 0.85f, 0f),
            Quaternion.identity,
            new Vector3(0.82f, 0.85f, 0.68f),
            bodyMat,
            keepCollider: false
        );

        // Head
        CreatePrimitiveChild(
            "Head",
            PrimitiveType.Sphere,
            visualRoot.transform,
            new Vector3(0f, 1.88f, 0f),
            Quaternion.identity,
            new Vector3(0.68f, 0.68f, 0.68f),
            headMat,
            keepCollider: false
        );

        // Eyes facing camera (-Z)
        CreatePrimitiveChild(
            "LeftEye",
            PrimitiveType.Sphere,
            visualRoot.transform,
            new Vector3(-0.14f, 1.93f, -0.29f),
            Quaternion.identity,
            new Vector3(0.10f, 0.12f, 0.08f),
            accentMat,
            keepCollider: false
        );
        CreatePrimitiveChild(
            "RightEye",
            PrimitiveType.Sphere,
            visualRoot.transform,
            new Vector3(0.14f, 1.93f, -0.29f),
            Quaternion.identity,
            new Vector3(0.10f, 0.12f, 0.08f),
            accentMat,
            keepCollider: false
        );

        // Cap
        CreatePrimitiveChild(
            "CapCrown",
            PrimitiveType.Cylinder,
            visualRoot.transform,
            new Vector3(0f, 2.20f, 0.02f),
            Quaternion.identity,
            new Vector3(0.62f, 0.13f, 0.62f),
            accentMat,
            keepCollider: false
        );
        CreatePrimitiveChild(
            "CapBrim",
            PrimitiveType.Cube,
            visualRoot.transform,
            new Vector3(0f, 2.12f, -0.25f),
            Quaternion.Euler(8f, 0f, 0f),
            new Vector3(0.58f, 0.06f, 0.36f),
            accentMat,
            keepCollider: false
        );

        // Arms supporting the catching tray
        CreatePrimitiveChild(
            "LeftArm",
            PrimitiveType.Capsule,
            visualRoot.transform,
            new Vector3(-0.56f, 1.18f, -0.20f),
            Quaternion.Euler(48f, 0f, 24f),
            new Vector3(0.22f, 0.38f, 0.22f),
            bodyMat,
            keepCollider: false
        );
        CreatePrimitiveChild(
            "RightArm",
            PrimitiveType.Capsule,
            visualRoot.transform,
            new Vector3(0.56f, 1.18f, -0.20f),
            Quaternion.Euler(48f, 0f, -24f),
            new Vector3(0.22f, 0.38f, 0.22f),
            bodyMat,
            keepCollider: false
        );

        // Catching basket
        CreatePrimitiveChild(
            "CatchBasketBase",
            PrimitiveType.Cube,
            visualRoot.transform,
            new Vector3(0f, 1.24f, -0.34f),
            Quaternion.identity,
            new Vector3(1.60f, 0.18f, 0.72f),
            basketMat,
            keepCollider: false
        );
        CreatePrimitiveChild(
            "CatchBasketRim",
            PrimitiveType.Cube,
            visualRoot.transform,
            new Vector3(0f, 1.36f, -0.34f),
            Quaternion.identity,
            new Vector3(1.70f, 0.08f, 0.80f),
            accentMat,
            keepCollider: false
        );

        PlayerController controller = playerObj.AddComponent<PlayerController>();
        SerializedObject so = new SerializedObject(controller);
        so.FindProperty("moveSpeed").floatValue = 10f;
        so.FindProperty("moveLimitX").floatValue = 6.8f;
        so.FindProperty("tiltAngle").floatValue = 10f;
        so.FindProperty("tiltSmoothSpeed").floatValue = 12f;
        so.FindProperty("visualRoot").objectReferenceValue = visualRoot.transform;
        so.ApplyModifiedPropertiesWithoutUndo();

        return controller;
    }

    private static CoinFactory CreateCoinFactory(
        GameObject goldPrefab,
        GameObject silverPrefab,
        GameObject copperPrefab)
    {
        GameObject factoryObj = new GameObject("CoinFactory");
        factoryObj.transform.position = Vector3.zero;

        CoinFactory factory = factoryObj.AddComponent<CoinFactory>();
        SerializedObject so = new SerializedObject(factory);
        so.FindProperty("goldCoinPrefab").objectReferenceValue = goldPrefab;
        so.FindProperty("silverCoinPrefab").objectReferenceValue = silverPrefab;
        so.FindProperty("copperCoinPrefab").objectReferenceValue = copperPrefab;
        so.FindProperty("spawnInterval").floatValue = 0.9f;
        so.FindProperty("initialSpawnDelay").floatValue = 0.25f;
        so.FindProperty("fallSpeed").floatValue = 4.8f;
        so.FindProperty("speedVariance").floatValue = 0.8f;
        so.FindProperty("goldSpeedMultiplier").floatValue = 1.35f;
        so.FindProperty("silverSpeedMultiplier").floatValue = 1.15f;
        so.FindProperty("copperSpeedMultiplier").floatValue = 1.0f;
        so.FindProperty("goldSpawnRate").floatValue = 15f;
        so.FindProperty("silverSpawnRate").floatValue = 35f;
        so.FindProperty("copperSpawnRate").floatValue = 50f;
        so.FindProperty("spawnMinX").floatValue = -6.8f;
        so.FindProperty("spawnMaxX").floatValue = 6.8f;
        so.FindProperty("spawnY").floatValue = 10.2f;
        so.FindProperty("spawnZ").floatValue = 0f;
        so.FindProperty("spawnOnStart").boolValue = true;
        so.ApplyModifiedPropertiesWithoutUndo();

        return factory;
    }

    private static GameDirector CreateGameDirector()
    {
        GameObject directorObj = new GameObject("GameDirector");
        directorObj.transform.position = Vector3.zero;
        return directorObj.AddComponent<GameDirector>();
    }

    private struct HUDRefs
    {
        public Text MoneyText;
        public Text TimerText;
        public GameObject GameOverPanel;
        public Text FinalMoneyText;
    }

    private static HUDRefs CreateHUD(GameDirector director)
    {
        Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject canvasObj = new GameObject("HUDCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        // iPhone 18 Pro Landscape: 2622 x 1206 px (874 x 402 pt @3x, ~19.5:9)
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(2622f, 1206f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // Safe-area container keeps HUD clear of the Dynamic Island, rounded corners, and home indicator
        GameObject safeAreaObj = new GameObject("SafeAreaRoot");
        safeAreaObj.transform.SetParent(canvasObj.transform, false);
        RectTransform safeRect = safeAreaObj.AddComponent<RectTransform>();
        safeRect.anchorMin = Vector2.zero;
        safeRect.anchorMax = Vector2.one;
        safeRect.offsetMin = Vector2.zero;
        safeRect.offsetMax = Vector2.zero;
        SafeAreaFitter safeAreaFitter = safeAreaObj.AddComponent<SafeAreaFitter>();
        safeAreaFitter.ApplySafeArea(force: true);

        // Top-left Money card (~187 x 41 pt @3x)
        GameObject moneyPanel = CreatePanel(
            "MoneyPanel",
            safeAreaObj.transform,
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(40f, -34f),
            new Vector2(580f, 124f),
            new Color(0.06f, 0.09f, 0.16f, 0.78f)
        );
        Text moneyText = CreateText(
            "MoneyText",
            moneyPanel.transform,
            uiFont,
            "Money: $0",
            54,
            FontStyle.Bold,
            new Color(1.0f, 0.88f, 0.40f, 1f),
            TextAnchor.MiddleLeft,
            new Vector2(38f, 0f),
            new Vector2(-32f, 0f)
        );

        // Top-right Timer card (~157 x 41 pt @3x)
        GameObject timerPanel = CreatePanel(
            "TimerPanel",
            safeAreaObj.transform,
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-40f, -34f),
            new Vector2(470f, 124f),
            new Color(0.06f, 0.09f, 0.16f, 0.78f)
        );
        Text timerText = CreateText(
            "TimerText",
            timerPanel.transform,
            uiFont,
            "Timer: 60.0s",
            54,
            FontStyle.Bold,
            Color.white,
            TextAnchor.MiddleCenter,
            Vector2.zero,
            Vector2.zero
        );

        // Bottom-center controls & value hint (36 px = 12 pt @3x, above iOS legibility floor)
        GameObject hintPanel = CreatePanel(
            "ControlsHint",
            safeAreaObj.transform,
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 22f),
            new Vector2(1460f, 78f),
            new Color(0.06f, 0.09f, 0.16f, 0.62f)
        );
        CreateText(
            "HintText",
            hintPanel.transform,
            uiFont,
            "Move: A / D or Arrow Keys   |   Gold $1,000   Silver $100   Copper $10",
            36,
            FontStyle.Normal,
            new Color(0.92f, 0.95f, 0.99f, 0.95f),
            TextAnchor.MiddleCenter,
            Vector2.zero,
            Vector2.zero
        );

        // Full-bleed Game Over scrim (extends behind rounded corners & Dynamic Island)
        GameObject gameOverPanel = CreatePanel(
            "GameOverPanel",
            canvasObj.transform,
            Vector2.zero,
            Vector2.one,
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            Vector2.zero,
            new Color(0.03f, 0.05f, 0.10f, 0.58f)
        );

        // Centered Game Over card (~307 x 180 pt @3x)
        GameObject dialogCard = CreatePanel(
            "DialogCard",
            gameOverPanel.transform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(920f, 540f),
            new Color(0.05f, 0.08f, 0.15f, 0.94f)
        );

        Text titleText = CreateAnchoredText(
            "TitleText",
            dialogCard.transform,
            uiFont,
            "Time's Up!",
            92,
            FontStyle.Bold,
            Color.white,
            new Vector2(0f, 146f),
            new Vector2(820f, 124f)
        );
        AddShadow(titleText.gameObject);

        Text finalMoneyText = CreateAnchoredText(
            "FinalMoneyText",
            dialogCard.transform,
            uiFont,
            "Final Money: $0",
            62,
            FontStyle.Bold,
            new Color(1.0f, 0.88f, 0.40f, 1f),
            new Vector2(0f, 12f),
            new Vector2(820f, 96f)
        );
        AddShadow(finalMoneyText.gameObject);

        // Restart button (~153 x 46.7 pt @3x, clears 44 pt iOS minimum tap target)
        GameObject buttonObj = CreatePanel(
            "RestartButton",
            dialogCard.transform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, -138f),
            new Vector2(460f, 140f),
            new Color(0.18f, 0.56f, 0.96f, 1f)
        );
        Button restartButton = buttonObj.AddComponent<Button>();
        ColorBlock colors = restartButton.colors;
        colors.normalColor = new Color(0.18f, 0.56f, 0.96f, 1f);
        colors.highlightedColor = new Color(0.28f, 0.65f, 1.00f, 1f);
        colors.pressedColor = new Color(0.12f, 0.44f, 0.80f, 1f);
        restartButton.colors = colors;
        UnityEventTools.AddPersistentListener(restartButton.onClick, director.RestartGame);

        CreateText(
            "Label",
            buttonObj.transform,
            uiFont,
            "Play Again (R)",
            44,
            FontStyle.Bold,
            Color.white,
            TextAnchor.MiddleCenter,
            Vector2.zero,
            Vector2.zero
        );

        gameOverPanel.SetActive(false);

        return new HUDRefs
        {
            MoneyText = moneyText,
            TimerText = timerText,
            GameOverPanel = gameOverPanel,
            FinalMoneyText = finalMoneyText
        };
    }

    private static void CreateEventSystem()
    {
        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<EventSystem>();
        eventSystemObj.AddComponent<InputSystemUIInputModule>();
    }

    private static GameObject CreateCoinPrefab(
        string prefabPath,
        string objectName,
        string coinName,
        int value,
        float defaultFallSpeed,
        float diameter,
        Material outerMat,
        Material innerMat)
    {
        GameObject tempRoot = new GameObject(objectName);
        tempRoot.transform.localScale = Vector3.one * diameter;

        SphereCollider triggerCollider = tempRoot.AddComponent<SphereCollider>();
        triggerCollider.isTrigger = true;
        triggerCollider.radius = 0.55f;

        CreatePrimitiveChild(
            "Rim",
            PrimitiveType.Cylinder,
            tempRoot.transform,
            Vector3.zero,
            Quaternion.Euler(90f, 0f, 0f),
            new Vector3(1.0f, 0.11f, 1.0f),
            outerMat,
            keepCollider: false
        );

        CreatePrimitiveChild(
            "Face",
            PrimitiveType.Cylinder,
            tempRoot.transform,
            Vector3.zero,
            Quaternion.Euler(90f, 0f, 0f),
            new Vector3(0.72f, 0.135f, 0.72f),
            innerMat,
            keepCollider: false
        );

        FallingCoin coin = tempRoot.AddComponent<FallingCoin>();
        SerializedObject so = new SerializedObject(coin);
        so.FindProperty("coinName").stringValue = coinName;
        so.FindProperty("value").intValue = value;
        so.FindProperty("fallSpeed").floatValue = defaultFallSpeed;
        so.FindProperty("rotateSpeed").floatValue = 150f;
        so.FindProperty("destroyY").floatValue = -4.2f;
        so.FindProperty("randomizeXOnStart").boolValue = true;
        so.FindProperty("spawnMinX").floatValue = -6.8f;
        so.FindProperty("spawnMaxX").floatValue = 6.8f;
        so.ApplyModifiedPropertiesWithoutUndo();

        GameObject prefabAsset = PrefabUtility.SaveAsPrefabAsset(tempRoot, prefabPath);
        Object.DestroyImmediate(tempRoot);
        return prefabAsset;
    }

    private static GameObject CreatePrimitiveChild(
        string name,
        PrimitiveType type,
        Transform parent,
        Vector3 localPos,
        Quaternion localRot,
        Vector3 localScale,
        Material material,
        bool keepCollider)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = localPos;
        obj.transform.localRotation = localRot;
        obj.transform.localScale = localScale;

        if (!keepCollider)
        {
            Collider col = obj.GetComponent<Collider>();
            if (col != null)
            {
                Object.DestroyImmediate(col);
            }
        }

        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null && material != null)
        {
            renderer.sharedMaterial = material;
        }

        return obj;
    }

    private static Material CreateOrUpdateMaterial(
        string path,
        Color baseColor,
        float metallic,
        float smoothness,
        Color emissionColor)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        else if (mat.shader != shader)
        {
            mat.shader = shader;
        }

        if (mat.HasProperty("_BaseColor"))
        {
            mat.SetColor("_BaseColor", baseColor);
        }
        if (mat.HasProperty("_Color"))
        {
            mat.SetColor("_Color", baseColor);
        }
        if (mat.HasProperty("_Metallic"))
        {
            mat.SetFloat("_Metallic", metallic);
        }
        if (mat.HasProperty("_Smoothness"))
        {
            mat.SetFloat("_Smoothness", smoothness);
        }

        if (mat.HasProperty("_EmissionColor"))
        {
            if (emissionColor.maxColorComponent > 0.001f)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emissionColor);
            }
            else
            {
                mat.DisableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.black);
            }
        }

        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static GameObject CreatePanel(
        string name,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 anchoredPos,
        Vector2 sizeDelta,
        Color color)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);

        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;

        Image image = panel.AddComponent<Image>();
        image.color = color;

        return panel;
    }

    private static Text CreateText(
        string name,
        Transform parent,
        Font font,
        string content,
        int fontSize,
        FontStyle fontStyle,
        Color color,
        TextAnchor alignment,
        Vector2 offsetMin,
        Vector2 offsetMax)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);

        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;

        Text text = textObj.AddComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = fontSize;
        text.fontStyle = fontStyle;
        text.color = color;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        AddShadow(textObj);
        return text;
    }

    private static Text CreateAnchoredText(
        string name,
        Transform parent,
        Font font,
        string content,
        int fontSize,
        FontStyle fontStyle,
        Color color,
        Vector2 anchoredPos,
        Vector2 sizeDelta)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);

        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;

        Text text = textObj.AddComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = fontSize;
        text.fontStyle = fontStyle;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;

        return text;
    }

    private static void AddShadow(GameObject target)
    {
        Shadow shadow = target.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.65f);
        shadow.effectDistance = new Vector2(2f, -2f);
    }

    private static void RemoveRootIfExists(Scene scene, string rootName)
    {
        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            if (roots[i].name == rootName)
            {
                Object.DestroyImmediate(roots[i]);
            }
        }
    }

    private static void EnsureFolder(string parent, string folderName)
    {
        string fullPath = parent + "/" + folderName;
        if (!AssetDatabase.IsValidFolder(fullPath))
        {
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}

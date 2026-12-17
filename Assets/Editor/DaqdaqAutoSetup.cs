#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

// One-click & cloud-callable setup tool for DAQDAQ BATTLE in Unity 6.
// Builds Assets/Scenes/MainBattle.unity, wires all gameplay & mobile touch components,
// configures Android PlayerSettings, and registers the scene in Build Settings.
public static class DaqdaqAutoSetup
{
    public const string MainScenePath = "Assets/Scenes/MainBattle.unity";

    [MenuItem("DAQDAQ/1. Setup Complete Android Project")]
    public static void SetupCompleteProject()
    {
        ConfigureAndroidPlayerSettings();
        CreateAndSaveMainScene();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("DAQDAQ BATTLE: Complete scene, wiring, audio and Android PlayerSettings are ready.");
    }

    [MenuItem("DAQDAQ/2. Build Android APK")]
    public static void BuildAndroidApk()
    {
        if (!File.Exists(MainScenePath))
            SetupCompleteProject();

        string outputDir = "build/Android";
        Directory.CreateDirectory(outputDir);
        string apkPath = Path.Combine(outputDir, "DAQDAQ_BATTLE.apk");

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { MainScenePath },
            locationPathName = apkPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        Debug.Log("DAQDAQ BATTLE Build Result: " + report.summary.result + " -> " + apkPath);
    }

    // Callable from CLI / CI via: -executeMethod DaqdaqAutoSetup.PrepareProjectForCloudBuild
    public static void PrepareProjectForCloudBuild()
    {
        SetupCompleteProject();
    }

    public static void ConfigureAndroidPlayerSettings()
    {
        PlayerSettings.companyName = "DAQDAQ";
        PlayerSettings.productName = "DAQDAQ BATTLE";
        PlayerSettings.bundleVersion = "0.1.0";
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.daqdaq.battle");
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        Input.multiTouchEnabled = true;
    }

    public static void CreateAndSaveMainScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Lighting
        GameObject lightGo = new GameObject("Directional Light");
        Light sun = lightGo.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        sun.color = new Color(1f, 0.96f, 0.88f);
        sun.shadows = LightShadows.Soft;
        lightGo.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

        // Island Map & Arena Systems
        GameObject mapGo = new GameObject("IslandMap");
        mapGo.AddComponent<IslandMapGenerator>();
        mapGo.AddComponent<IslandEnvironmentController>();
        IslandSpawnManager spawnManager = mapGo.AddComponent<IslandSpawnManager>();
        mapGo.AddComponent<BattleZone>();

        // Player (Greybox Capsule placeholder)
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1.2f, 0f);

        // Remove default CapsuleCollider because CharacterController handles player collisions
        Collider defaultCol = player.GetComponent<Collider>();
        if (defaultCol) Object.DestroyImmediate(defaultCol);

        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.5f;
        cc.center = new Vector3(0f, 1f, 0f);

        ThirdPersonPlayer playerMove = player.AddComponent<ThirdPersonPlayer>();
        Health playerHealth = player.AddComponent<Health>();
        playerHealth.maxHealth = 100f;
        player.AddComponent<SimpleInventory>();
        player.AddComponent<FootstepAudio>();
        CharacterAppearance appearance = player.AddComponent<CharacterAppearance>();

        // Weapon placeholder attached to Player
        GameObject weaponGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        weaponGo.name = "Weapon";
        weaponGo.transform.SetParent(player.transform, false);
        weaponGo.transform.localPosition = new Vector3(0.38f, 1.25f, 0.58f);
        weaponGo.transform.localScale = new Vector3(0.14f, 0.16f, 0.72f);
        Collider weaponCol = weaponGo.GetComponent<Collider>();
        if (weaponCol) Object.DestroyImmediate(weaponCol);

        WeaponController weapon = weaponGo.AddComponent<WeaponController>();
        AudioSource shotAudio = weaponGo.AddComponent<AudioSource>();
        shotAudio.playOnAwake = false;
        weapon.shotAudio = shotAudio;

        // Main Camera
        GameObject camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        Camera cam = camGo.AddComponent<Camera>();
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 600f;
        camGo.AddComponent<AudioListener>();
        ThirdPersonCamera thirdPersonCam = camGo.AddComponent<ThirdPersonCamera>();
        thirdPersonCam.target = player.transform;
        camGo.transform.position = new Vector3(0f, 4.4f, -5.5f);
        camGo.transform.LookAt(player.transform.position + Vector3.up * 1.4f);

        playerMove.cameraTransform = camGo.transform;
        weapon.aimCamera = cam;

        // Game Managers & HUD & Mobile Touch Controls
        GameObject managersGo = new GameObject("GameManagers");
        managersGo.AddComponent<BattleAudioManager>();
        managersGo.AddComponent<DaqdaqProceduralAudio>();

        MobilePerformanceBootstrap perf = managersGo.AddComponent<MobilePerformanceBootstrap>();
        perf.preset = MobilePerformanceBootstrap.GraphicsPreset.Medium;
        perf.targetFrameRate = 60;
        perf.enableMultitouch = true;

        CombatHUD hud = managersGo.AddComponent<CombatHUD>();
        hud.playerHealth = playerHealth;
        hud.weapon = weapon;

        MobileControlsBootstrap mobile = managersGo.AddComponent<MobileControlsBootstrap>();
        mobile.player = playerMove;
        mobile.gameplayCamera = thirdPersonCam;
        mobile.weapon = weapon;
        mobile.combatHUD = hud;
        mobile.createOnlyOnMobile = true;
        mobile.forceShowInEditor = false;
        mobile.respectSafeArea = true;

        GameFlowManager flow = managersGo.AddComponent<GameFlowManager>();
        flow.player = player;
        flow.characterAppearance = appearance;
        flow.spawnManager = spawnManager;
        flow.playerMovement = playerMove;
        flow.weapon = weapon;

        // Starter Bots
        Vector3[] botPositions =
        {
            new Vector3(14f, 1.2f, 18f),
            new Vector3(-16f, 1.2f, 22f),
            new Vector3(22f, 1.2f, -14f),
            new Vector3(-18f, 1.2f, -16f)
        };
        GameObject botsRoot = new GameObject("Bots");
        for (int i = 0; i < botPositions.Length; i++)
        {
            GameObject bot = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            bot.name = "Bot_" + (i + 1);
            bot.transform.SetParent(botsRoot.transform, false);
            bot.transform.position = botPositions[i];

            Renderer r = bot.GetComponent<Renderer>();
            if (r)
            {
                Material botMat = new Material(Shader.Find("Standard"));
                botMat.color = new Color(0.82f, 0.22f, 0.18f);
                r.sharedMaterial = botMat;
            }

            Health botHealth = bot.AddComponent<Health>();
            botHealth.maxHealth = 100f;
            bot.AddComponent<BotDeath>();

            SimpleBot simpleBot = bot.AddComponent<SimpleBot>();
            simpleBot.target = player.transform;

            BotCombat combat = bot.AddComponent<BotCombat>();
            combat.target = player.transform;
        }

        // EventSystem
        GameObject eventSystemGo = new GameObject("EventSystem");
        eventSystemGo.AddComponent<EventSystem>();
        eventSystemGo.AddComponent<StandaloneInputModule>();

        EditorSceneManager.SaveScene(scene, MainScenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MainScenePath, true)
        };
    }
}
#endif

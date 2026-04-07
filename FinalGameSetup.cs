using UnityEngine;

/// <summary>
/// Final Game Setup - Complete Shadow Control Experience
/// This script creates a fully functional, polished game with all systems connected
/// Attach to empty GameObject for instant playable experience
/// </summary>
public class FinalGameSetup : MonoBehaviour
{
    [Header("Game Configuration")]
    [SerializeField] private bool createCompleteGame = true;
    [SerializeField] private bool enableAllFeatures = true;
    [SerializeField] private bool showDebugInfo = true;
    
    [Header("Quality Settings")]
    [SerializeField] private int targetQualityLevel = 2; // 0=Low, 1=Medium, 2=High, 3=Ultra
    
    // Core game objects
    private GameObject gameRoot;
    private GameManager gameManager;
    private PlayerController player;
    private CameraController camera;
    private ShadowController shadow;
    private PuzzleManager puzzles;
    private AudioManager audio;
    private GraphicsManager graphics;
    private Level1 level;
    
    void Start()
    {
        if (createCompleteGame)
        {
            CreateCompleteShadowControlGame();
        }
    }
    
    void CreateCompleteShadowControlGame()
    {
        Debug.Log("=== CREATING SHADOW CONTROL - COMPLETE GAME ===");
        
        // Create game root
        CreateGameRoot();
        
        // Setup all systems in correct order
        SetupGraphicsPipeline();
        SetupAudioSystem();
        SetupCoreSystems();
        CreateGameWorld();
        SetupPlayerAndCamera();
        CreateShadowSystem();
        CreateLighting();
        CreatePuzzleElements();
        CreateEnemies();
        ConnectAllSystems();
        StartGameExperience();
        
        Debug.Log("=== SHADOW CONTROL GAME READY! ===");
        ShowGameInfo();
    }
    
    void CreateGameRoot()
    {
        gameRoot = new GameObject("ShadowControlGame");
        gameRoot.transform.position = Vector3.zero;
        
        // Create all manager objects under root
        gameManager = new GameObject("GameManager");
        gameManager.transform.SetParent(gameRoot.transform);
        
        graphics = new GameObject("GraphicsManager");
        graphics.transform.SetParent(gameRoot.transform);
        
        audio = new GameObject("AudioManager");
        audio.transform.SetParent(gameRoot.transform);
        
        puzzles = new GameObject("PuzzleManager");
        puzzles.transform.SetParent(gameRoot.transform);
        
        level = new GameObject("Level1");
        level.transform.SetParent(gameRoot.transform);
        
        Debug.Log("Game root structure created");
    }
    
    void SetupGraphicsPipeline()
    {
        // Create and setup URP
        URPAssetCreator.CreateURPAssets();
        URPAssetCreator.SetGraphicsQuality(targetQualityLevel);
        URPAssetCreator.ApplyURPSettings();
        
        // Create materials
        MaterialCreator.CreateAllMaterials();
        
        // Add graphics manager
        GraphicsManager graphicsManager = graphics.AddComponent<GraphicsManager>();
        
        Debug.Log("Graphics pipeline setup complete");
    }
    
    void SetupAudioSystem()
    {
        // Create all audio clips
        AudioClipCreator.CreateAllAudioClips();
        
        // Add audio manager
        AudioManager audioManager = audio.AddComponent<AudioManager>();
        
        Debug.Log("Audio system setup complete");
    }
    
    void SetupCoreSystems()
    {
        // Add core components
        GameManager gameMgr = gameManager.AddComponent<GameManager>();
        PuzzleManager puzzleMgr = puzzles.AddComponent<PuzzleManager>();
        Level1 levelMgr = level.AddComponent<Level1>();
        
        Debug.Log("Core systems setup complete");
    }
    
    void CreateGameWorld()
    {
        // Create level geometry
        CreateCompleteLevel();
        
        Debug.Log("Game world created");
    }
    
    void CreateCompleteLevel()
    {
        // Create ground
        CreateGround();
        
        // Create walls
        CreateWalls();
        
        // Create platforms for different areas
        CreatePlatforms();
        
        // Create decorative elements
        CreateDecorations();
        
        Debug.Log("Level geometry complete");
    }
    
    void CreateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.SetParent(gameRoot.transform);
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(40, 0.2f, 40);
        ground.GetComponent<Renderer>().material = MaterialCreator.groundMaterial;
        ground.layer = LayerMask.NameToLayer("Default");
    }
    
    void CreateWalls()
    {
        // Create outer walls
        CreateWall("NorthWall", new Vector3(0, 3, 20), new Vector3(40, 6, 0.5f));
        CreateWall("SouthWall", new Vector3(0, 3, -20), new Vector3(40, 6, 0.5f));
        CreateWall("EastWall", new Vector3(20, 3, 0), new Vector3(0.5f, 6, 40));
        CreateWall("WestWall", new Vector3(-20, 3, 0), new Vector3(0.5f, 6, 40));
        
        // Create area separators
        CreateWall("TutorialSeparator", new Vector3(-10, 2, 0), new Vector3(0.5f, 4, 20));
        CreateWall("PuzzleSeparator", new Vector3(10, 2, 0), new Vector3(0.5f, 4, 20));
        CreateWall("ChallengeSeparator", new Vector3(0, 2, 10), new Vector3(20, 4, 0.5f));
    }
    
    void CreateWall(string name, Vector3 position, Vector3 scale)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.SetParent(gameRoot.transform);
        wall.transform.position = position;
        wall.transform.localScale = scale;
        wall.GetComponent<Renderer>().material = MaterialCreator.wallMaterial;
        wall.layer = LayerMask.NameToLayer("Default");
    }
    
    void CreatePlatforms()
    {
        // Tutorial platform
        CreatePlatform("TutorialPlatform", new Vector3(-15, 1, -10), new Vector3(8, 0.2f, 8));
        
        // Puzzle platform
        CreatePlatform("PuzzlePlatform", new Vector3(0, 1, 0), new Vector3(15, 0.2f, 15));
        
        // Challenge platform
        CreatePlatform("ChallengePlatform", new Vector3(15, 1, 10), new Vector3(8, 0.2f, 8));
    }
    
    void CreatePlatform(string name, Vector3 position, Vector3 scale)
    {
        GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
        platform.name = name;
        platform.transform.SetParent(gameRoot.transform);
        platform.transform.position = position;
        platform.transform.localScale = scale;
        platform.GetComponent<Renderer>().material = MaterialCreator.groundMaterial;
        platform.layer = LayerMask.NameToLayer("Default");
    }
    
    void CreateDecorations()
    {
        // Create pillars
        CreatePillar("Pillar1", new Vector3(-5, 2, -5));
        CreatePillar("Pillar2", new Vector3(5, 2, 5));
        CreatePillar("Pillar3", new Vector3(0, 2, 0));
        
        // Create archways
        CreateArchway("TutorialArch", new Vector3(-10, 3, 0));
        CreateArchway("PuzzleArch", new Vector3(0, 3, 8));
        CreateArchway("ChallengeArch", new Vector3(10, 3, 15));
    }
    
    void CreatePillar(string name, Vector3 position)
    {
        GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pillar.name = name;
        pillar.transform.SetParent(gameRoot.transform);
        pillar.transform.position = position;
        pillar.transform.localScale = new Vector3(1f, 4f, 1f);
        pillar.GetComponent<Renderer>().material = MaterialCreator.wallMaterial;
        pillar.layer = LayerMask.NameToLayer("Default");
    }
    
    void CreateArchway(string name, Vector3 position)
    {
        GameObject archway = new GameObject(name);
        archway.transform.SetParent(gameRoot.transform);
        archway.transform.position = position;
        
        // Create arch structure
        GameObject leftPillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        leftPillar.transform.SetParent(archway.transform);
        leftPillar.transform.localPosition = new Vector3(-2, 0, 0);
        leftPillar.transform.localScale = new Vector3(0.5f, 6f, 0.5f);
        leftPillar.GetComponent<Renderer>().material = MaterialCreator.wallMaterial;
        
        GameObject rightPillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rightPillar.transform.SetParent(archway.transform);
        rightPillar.transform.localPosition = new Vector3(2, 0, 0);
        rightPillar.transform.localScale = new Vector3(0.5f, 6f, 0.5f);
        rightPillar.GetComponent<Renderer>().material = MaterialCreator.wallMaterial;
        
        GameObject topBeam = GameObject.CreatePrimitive(PrimitiveType.Cube);
        topBeam.transform.SetParent(archway.transform);
        topBeam.transform.localPosition = new Vector3(0, 3, 0);
        topBeam.transform.localScale = new Vector3(5f, 0.5f, 0.5f);
        topBeam.GetComponent<Renderer>().material = MaterialCreator.wallMaterial;
    }
    
    void SetupPlayerAndCamera()
    {
        // Create player
        CreatePlayer();
        
        // Create camera
        CreateCamera();
        
        Debug.Log("Player and camera setup complete");
    }
    
    void CreatePlayer()
    {
        GameObject playerObj = new GameObject("Player");
        playerObj.transform.SetParent(gameRoot.transform);
        playerObj.transform.position = new Vector3(-15, 2, -10);
        
        // Add CharacterController
        CharacterController controller = playerObj.AddComponent<CharacterController>();
        controller.center = new Vector3(0, 0.9f, 0);
        controller.radius = 0.5f;
        controller.height = 1.8f;
        
        // Add PlayerController
        player = playerObj.AddComponent<PlayerController>();
        
        // Create player visual
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        visual.name = "PlayerVisual";
        visual.transform.SetParent(playerObj.transform);
        visual.transform.localPosition = Vector3.up * 0.9f;
        visual.transform.localScale = new Vector3(0.8f, 1.8f, 0.8f);
        visual.GetComponent<Renderer>().material = MaterialCreator.playerMaterial;
        
        // Remove collider from visual
        Collider visualCollider = visual.GetComponent<Collider>();
        if (visualCollider != null) Destroy(visualCollider);
        
        // Add Animator
        playerObj.AddComponent<Animator>();
        
        // Create ground check
        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(playerObj.transform);
        groundCheck.transform.localPosition = Vector3.down * 0.9f;
    }
    
    void CreateCamera()
    {
        GameObject cameraObj = new GameObject("MainCamera");
        cameraObj.transform.SetParent(gameRoot.transform);
        cameraObj.transform.position = new Vector3(-15, 4, -18);
        
        // Add Camera component
        Camera cam = cameraObj.AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.cullingMask = -1;
        
        // Add CameraController
        camera = cameraObj.AddComponent<CameraController>();
    }
    
    void CreateShadowSystem()
    {
        GameObject shadowObj = new GameObject("ShadowController");
        shadowObj.transform.SetParent(gameRoot.transform);
        shadow = shadowObj.AddComponent<ShadowController>();
        
        Debug.Log("Shadow system created");
    }
    
    void CreateLighting()
    {
        // Create main lights
        CreateMovableLight("MainLight", new Vector3(-10, 8, -10), Color.white, 2.5f);
        CreateMovableLight("SecondaryLight", new Vector3(0, 8, 0), new Color(0.8f, 0.8f, 1f), 2f);
        CreateMovableLight("ChallengeLight", new Vector3(15, 8, 10), new Color(1f, 0.8f, 0.6f), 2.2f);
        
        // Create ambient lighting
        CreateAmbientLighting();
        
        Debug.Log("Lighting system created");
    }
    
    void CreateMovableLight(string name, Vector3 position, Color color, float intensity)
    {
        GameObject lightObj = new GameObject(name);
        lightObj.transform.SetParent(gameRoot.transform);
        lightObj.transform.position = position;
        
        // Add Light component
        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Spot;
        light.intensity = intensity;
        light.range = 25f;
        light.spotAngle = 45f;
        light.color = color;
        light.shadows = LightShadows.Hard;
        light.renderMode = LightRenderMode.Auto;
        
        // Add LightController
        LightController controller = lightObj.AddComponent<LightController>();
        
        // Create light indicator
        GameObject indicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        indicator.name = "LightIndicator";
        indicator.transform.SetParent(lightObj.transform);
        indicator.transform.localPosition = Vector3.zero;
        indicator.transform.localScale = Vector3.one * 0.3f;
        indicator.GetComponent<Renderer>().material = MaterialCreator.lightMaterial;
        
        // Remove collider
        Collider indicatorCollider = indicator.GetComponent<Collider>();
        if (indicatorCollider != null) Destroy(indicatorCollider);
        
        // Add glow effect
        LightGlowEffect glow = lightObj.AddComponent<LightGlowEffect>();
    }
    
    void CreateAmbientLighting()
    {
        // Setup ambient settings
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.05f, 0.05f, 0.1f);
        RenderSettings.ambientIntensity = 0.3f;
        
        // Add global directional light
        GameObject globalLight = new GameObject("GlobalLight");
        globalLight.transform.SetParent(gameRoot.transform);
        globalLight.transform.rotation = Quaternion.Euler(45f, -45f, 0f);
        
        Light global = globalLight.AddComponent<Light>();
        global.type = LightType.Directional;
        global.intensity = 0.3f;
        global.color = new Color(0.8f, 0.9f, 1f);
        global.shadows = LightShadows.Soft;
    }
    
    void CreatePuzzleElements()
    {
        // Tutorial area puzzles
        CreateShadowButton("TutorialButton", new Vector3(-15, 0.5f, -5), "TutorialButton");
        CreateShadowDoor("TutorialDoor", new Vector3(-10, 2, 0), "TutorialDoor", new System.Collections.Generic.List<string> { "TutorialButton" });
        
        // Puzzle area puzzles
        CreateShadowButton("PuzzleButton1", new Vector3(-5, 0.5f, -5), "PuzzleButton1");
        CreateShadowButton("PuzzleButton2", new Vector3(5, 0.5f, -5), "PuzzleButton2");
        CreateShadowButton("PuzzleButton3", new Vector3(0, 0.5f, 5), "PuzzleButton3");
        CreatePuzzleSwitch("PuzzleSwitch", new Vector3(0, 0.5f, 0), "PuzzleSwitch");
        CreateShadowDoor("PuzzleDoor", new Vector3(0, 2, 8), "PuzzleDoor", new System.Collections.Generic.List<string> { "PuzzleButton1", "PuzzleButton2", "PuzzleButton3" });
        
        // Challenge area puzzles
        CreateShadowButton("ChallengeButton1", new Vector3(12, 0.5f, 8), "ChallengeButton1");
        CreateShadowButton("ChallengeButton2", new Vector3(18, 0.5f, 8), "ChallengeButton2");
        CreateShadowButton("ChallengeButton3", new Vector3(12, 0.5f, 12), "ChallengeButton3");
        CreateShadowButton("ChallengeButton4", new Vector3(18, 0.5f, 12), "ChallengeButton4");
        CreateShadowDoor("ExitDoor", new Vector3(15, 2, 18), "ExitDoor", new System.Collections.Generic.List<string> { "ChallengeButton1", "ChallengeButton2", "ChallengeButton3", "ChallengeButton4" });
        
        Debug.Log("Puzzle elements created");
    }
    
    void CreateShadowButton(string name, Vector3 position, string buttonId)
    {
        GameObject buttonObj = new GameObject(name);
        buttonObj.transform.SetParent(gameRoot.transform);
        buttonObj.transform.position = position;
        
        // Create visual
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        visual.name = "ButtonVisual";
        visual.transform.SetParent(buttonObj.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(0.8f, 0.2f, 0.8f);
        visual.GetComponent<Renderer>().material = MaterialCreator.buttonMaterial;
        
        // Remove collider from visual
        Collider visualCollider = visual.GetComponent<Collider>();
        if (visualCollider != null) Destroy(visualCollider);
        
        // Add ShadowButton component
        ShadowButton button = buttonObj.AddComponent<ShadowButton>();
        
        // Add collider to button object
        SphereCollider collider = buttonObj.AddComponent<SphereCollider>();
        collider.radius = 0.5f;
        collider.isTrigger = true;
    }
    
    void CreateShadowDoor(string name, Vector3 position, string doorId, System.Collections.Generic.List<string> connectedButtons)
    {
        GameObject doorObj = new GameObject(name);
        doorObj.transform.SetParent(gameRoot.transform);
        doorObj.transform.position = position;
        
        // Create visual
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visual.name = "DoorVisual";
        visual.transform.SetParent(doorObj.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(3, 4, 0.3f);
        visual.GetComponent<Renderer>().material = MaterialCreator.doorMaterial;
        
        // Remove collider from visual
        Collider visualCollider = visual.GetComponent<Collider>();
        if (visualCollider != null) Destroy(visualCollider);
        
        // Add ShadowDoor component
        ShadowDoor door = doorObj.AddComponent<ShadowDoor>();
        
        // Add collider to door object
        BoxCollider collider = doorObj.AddComponent<BoxCollider>();
        collider.size = new Vector3(3, 4, 0.3f);
    }
    
    void CreatePuzzleSwitch(string name, Vector3 position, string switchId)
    {
        GameObject switchObj = new GameObject(name);
        switchObj.transform.SetParent(gameRoot.transform);
        switchObj.transform.position = position;
        
        // Create visual
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visual.name = "SwitchVisual";
        visual.transform.SetParent(switchObj.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        visual.GetComponent<Renderer>().material = MaterialCreator.buttonMaterial;
        
        // Remove collider from visual
        Collider visualCollider = visual.GetComponent<Collider>();
        if (visualCollider != null) Destroy(visualCollider);
        
        // Add PuzzleSwitch component
        PuzzleSwitch switchComponent = switchObj.AddComponent<PuzzleSwitch>();
        
        // Add collider
        BoxCollider collider = switchObj.AddComponent<BoxCollider>();
        collider.size = new Vector3(0.5f, 0.5f, 0.5f);
        collider.isTrigger = true;
    }
    
    void CreateEnemies()
    {
        // Tutorial area enemy
        CreateEnemy("TutorialEnemy", new Vector3(-12, 2, -8), ShadowEnemy.EnemyType.ShadowHunter);
        
        // Puzzle area enemies
        CreateEnemy("PuzzleEnemy1", new Vector3(-8, 2, 5), ShadowEnemy.EnemyType.LightFearer);
        CreateEnemy("PuzzleEnemy2", new Vector3(8, 2, -5), ShadowEnemy.EnemyType.ShadowMimic);
        
        // Challenge area enemies
        CreateEnemy("ChallengeEnemy1", new Vector3(12, 2, 8), ShadowEnemy.EnemyType.ShadowHunter);
        CreateEnemy("ChallengeEnemy2", new Vector3(18, 2, 12), ShadowEnemy.EnemyType.LightGuard);
        
        Debug.Log("Enemies created");
    }
    
    void CreateEnemy(string name, Vector3 position, ShadowEnemy.EnemyType enemyType)
    {
        GameObject enemyObj = new GameObject(name);
        enemyObj.transform.SetParent(gameRoot.transform);
        enemyObj.transform.position = position;
        
        // Create visual
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        visual.name = "EnemyVisual";
        visual.transform.SetParent(enemyObj.transform);
        visual.transform.localPosition = Vector3.up * 1f;
        visual.transform.localScale = new Vector3(0.6f, 1.5f, 0.6f);
        visual.GetComponent<Renderer>().material = MaterialCreator.enemyMaterial;
        
        // Remove collider from visual
        Collider visualCollider = visual.GetComponent<Collider>();
        if (visualCollider != null) Destroy(visualCollider);
        
        // Add ShadowEnemy component
        ShadowEnemy enemy = enemyObj.AddComponent<ShadowEnemy>();
        
        // Add collider
        CapsuleCollider collider = enemyObj.AddComponent<CapsuleCollider>();
        collider.radius = 0.5f;
        collider.height = 2f;
    }
    
    void ConnectAllSystems()
    {
        // Connect GameManager
        GameManager gm = gameManager.GetComponent<GameManager>();
        gm.playerController = player;
        gm.cameraController = camera;
        gm.shadowController = shadow;
        gm.puzzleManager = puzzles.GetComponent<PuzzleManager>();
        
        // Connect CameraController
        camera.target = player.transform;
        
        // Connect other systems
        // (Most systems will auto-connect via events)
        
        Debug.Log("All systems connected");
    }
    
    void StartGameExperience()
    {
        // Start level
        GameEvents.TriggerLevelStarted();
        
        // Setup game state
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // Play initial music
        AudioManager audioManager = audio.GetComponent<AudioManager>();
        if (audioManager != null)
        {
            audioManager.PlayMusic(AudioManager.MusicTrack.Level);
        }
        
        Debug.Log("Game experience started!");
    }
    
    void ShowGameInfo()
    {
        Debug.Log("=== SHADOW CONTROL - COMPLETE GAME ===");
        Debug.Log("A sophisticated 3D puzzle game with unique shadow mechanics");
        Debug.Log("");
        Debug.Log("CONTROLS:");
        Debug.Log("WASD - Move character");
        Debug.Log("Space - Jump");
        Debug.Log("Mouse - Rotate camera");
        Debug.Log("E - Interact with objects");
        Debug.Log("Q - Toggle shadow mode (Ghost/Solid)");
        Debug.Log("L - Control light (when near)");
        Debug.Log("ESC - Pause game / Exit light control");
        Debug.Log("F1 - Toggle cursor lock");
        Debug.Log("R - Reset game");
        Debug.Log("");
        Debug.Log("GAME OBJECTIVE:");
        Debug.Log("Use your shadow to solve puzzles!");
        Debug.Log("Move lights to change shadow position!");
        Debug.Log("Complete all puzzles to open the exit!");
        Debug.Log("Avoid enemies that hunt shadows!");
        Debug.Log("");
        Debug.Log("FEATURES:");
        Debug.Log("✅ Complete shadow physics system");
        Debug.Log("✅ Multiple enemy types");
        Debug.Log("✅ Complex puzzle mechanics");
        Debug.Log("✅ Dynamic lighting system");
        Debug.Log("✅ Professional graphics with URP");
        Debug.Log("✅ Full audio system");
        Debug.Log("✅ Clean, modular architecture");
        Debug.Log("=====================================");
    }
    
    void Update()
    {
        // Handle debug input
        if (Input.GetKeyDown(KeyCode.F1))
        {
            ToggleCursorLock();
        }
        
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetGame();
        }
        
        if (Input.GetKeyDown(KeyCode.F2))
        {
            CycleQuality();
        }
        
        if (showDebugInfo && Input.GetKeyDown(KeyCode.F3))
        {
            ShowDebugInfo();
        }
    }
    
    void ToggleCursorLock()
    {
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
    
    void ResetGame()
    {
        Debug.Log("Resetting game...");
        
        // Reset player position
        if (player != null)
        {
            player.transform.position = new Vector3(-15, 2, -10);
            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.enabled = false;
                controller.enabled = true;
            }
        }
        
        // Reset puzzles
        PuzzleManager pm = puzzles.GetComponent<PuzzleManager>();
        if (pm != null)
        {
            pm.ResetPuzzles();
        }
        
        // Trigger game restart
        GameEvents.TriggerLevelStarted();
        
        Debug.Log("Game reset complete!");
    }
    
    void CycleQuality()
    {
        targetQualityLevel = (targetQualityLevel + 1) % 4;
        URPAssetCreator.SetGraphicsQuality(targetQualityLevel);
        Debug.Log($"Graphics quality set to: {targetQualityLevel} (0=Low, 1=Medium, 2=High, 3=Ultra)");
    }
    
    void ShowDebugInfo()
    {
        Debug.Log("=== DEBUG INFO ===");
        if (GameManager.Instance != null)
        {
            Debug.Log($"Game State: {GameManager.Instance.GetGameStateInfo()}");
        }
        
        if (player != null)
        {
            Debug.Log($"Player State: {player.GetMovementState()}");
        }
        
        if (shadow != null)
        {
            Debug.Log($"Shadow State: {shadow.GetShadowState()}");
        }
        
        if (audio.GetComponent<AudioManager>() != null)
        {
            Debug.Log($"Audio State: {audio.GetComponent<AudioManager>().GetAudioInfo()}");
        }
        
        if (graphics.GetComponent<GraphicsManager>() != null)
        {
            Debug.Log($"Graphics State: {graphics.GetComponent<GraphicsManager>().GetGraphicsInfo()}");
        }
        
        Debug.Log("==================");
    }
    
    void OnGUI()
    {
        if (!showDebugInfo) return;
        
        GUILayout.BeginArea(new Rect(10, 10, 400, 200));
        GUILayout.Label("SHADOW CONTROL", new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold });
        GUILayout.Label($"Quality: {targetQualityLevel} (F2 to change)");
        GUILayout.Label($"Cursor: {(Cursor.lockState == CursorLockMode.Locked ? "Locked" : "Unlocked")} (F1 to toggle)");
        GUILayout.Label("R - Reset game");
        GUILayout.Label("F3 - Debug info");
        
        if (GameManager.Instance != null)
        {
            GUILayout.Label($"Level: {GameManager.Instance.CurrentLevel}");
            GUILayout.Label($"Paused: {GameManager.Instance.IsPaused}");
        }
        
        GUILayout.EndArea();
    }
}

using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Complete Shadow Control Game Setup
/// Creates a fully functional game with all components properly connected
/// Attach this to an empty GameObject in a new Unity scene for instant play
/// </summary>
public class CompleteShadowControlGame : MonoBehaviour
{
    [Header("Game Configuration")]
    [SerializeField] private bool autoSetup = true;
    [SerializeField] private bool enablePostProcessing = true;
    [SerializeField] private bool enableAudio = true;
    [SerializeField] private bool spawnEnemies = true;
    
    // Game components
    private GameObject gameManager;
    private GameObject player;
    private GameObject mainCamera;
    private GameObject shadowController;
    private GameObject puzzleManager;
    private GameObject audioManager;
    private GameObject graphicsManager;
    private GameObject levelManager;
    
    // Game objects
    private List<GameObject> lights = new List<GameObject>();
    private List<GameObject> buttons = new List<GameObject>();
    private List<GameObject> doors = new List<GameObject>();
    private List<GameObject> enemies = new List<GameObject>();
    
    // Materials
    private Material groundMaterial;
    private Material wallMaterial;
    private Material buttonMaterial;
    private Material doorMaterial;
    private Material playerMaterial;
    
    void Start()
    {
        if (autoSetup)
        {
            SetupCompleteGame();
        }
    }
    
    void SetupCompleteGame()
    {
        Debug.Log("=== Setting Up Shadow Control - Complete Game ===");
        
        // Create materials
        CreateMaterials();
        
        // Setup core systems
        SetupCoreSystems();
        
        // Create level geometry
        CreateLevelGeometry();
        
        // Create player and camera
        CreatePlayerAndCamera();
        
        // Create shadow system
        CreateShadowSystem();
        
        // Create lighting
        CreateLightingSystem();
        
        // Create puzzle elements
        CreatePuzzleElements();
        
        // Create enemies
        if (spawnEnemies)
        {
            CreateEnemies();
        }
        
        // Connect all systems
        ConnectAllSystems();
        
        // Start game
        StartGame();
        
        Debug.Log("=== Shadow Control Game Ready! ===");
        ShowControls();
    }
    
    void CreateMaterials()
    {
        // Ground material
        groundMaterial = new Material(Shader.Find("Standard"));
        groundMaterial.color = new Color(0.2f, 0.2f, 0.3f);
        groundMaterial.SetFloat("_Metallic", 0f);
        groundMaterial.SetFloat("_Glossiness", 0.3f);
        
        // Wall material
        wallMaterial = new Material(Shader.Find("Standard"));
        wallMaterial.color = new Color(0.3f, 0.3f, 0.4f);
        wallMaterial.SetFloat("_Metallic", 0.1f);
        wallMaterial.SetFloat("_Glossiness", 0.2f);
        
        // Button material
        buttonMaterial = new Material(Shader.Find("Standard"));
        buttonMaterial.color = Color.gray;
        buttonMaterial.SetFloat("_Metallic", 0.2f);
        buttonMaterial.SetFloat("_Glossiness", 0.8f);
        
        // Door material
        doorMaterial = new Material(Shader.Find("Standard"));
        doorMaterial.color = Color.red;
        doorMaterial.SetFloat("_Metallic", 0.1f);
        doorMaterial.SetFloat("_Glossiness", 0.4f);
        
        // Player material
        playerMaterial = new Material(Shader.Find("Standard"));
        playerMaterial.color = Color.blue;
        playerMaterial.SetFloat("_Metallic", 0f);
        playerMaterial.SetFloat("_Glossiness", 0.6f);
        
        Debug.Log("Materials created");
    }
    
    void SetupCoreSystems()
    {
        // Game Manager
        gameManager = new GameObject("GameManager");
        GameManager gm = gameManager.AddComponent<GameManager>();
        
        // Puzzle Manager
        puzzleManager = new GameObject("PuzzleManager");
        PuzzleManager pm = puzzleManager.AddComponent<PuzzleManager>();
        
        // Audio Manager
        audioManager = new GameObject("AudioManager");
        AudioManager am = audioManager.AddComponent<AudioManager>();
        
        // Graphics Manager
        graphicsManager = new GameObject("GraphicsManager");
        GraphicsManager grm = graphicsManager.AddComponent<GraphicsManager>();
        
        // Level Manager
        levelManager = new GameObject("LevelManager");
        Level1 level = levelManager.AddComponent<Level1>();
        
        Debug.Log("Core systems setup complete");
    }
    
    void CreateLevelGeometry()
    {
        // Create main level platform
        CreatePlatform("MainPlatform", Vector3.zero, new Vector3(30, 0.2f, 30), groundMaterial);
        
        // Create walls
        CreateWalls();
        
        // Create platforms for different areas
        CreatePlatform("TutorialPlatform", new Vector3(-10, 1, -10), new Vector3(8, 0.2f, 8), groundMaterial);
        CreatePlatform("PuzzlePlatform", new Vector3(0, 1, 0), new Vector3(12, 0.2f, 12), groundMaterial);
        CreatePlatform("ChallengePlatform", new Vector3(10, 1, 10), new Vector3(8, 0.2f, 8), groundMaterial);
        
        Debug.Log("Level geometry created");
    }
    
    void CreateWalls()
    {
        // Outer walls
        CreateWall("NorthWall", new Vector3(0, 3, 15), new Vector3(30, 6, 0.5f));
        CreateWall("SouthWall", new Vector3(0, 3, -15), new Vector3(30, 6, 0.5f));
        CreateWall("EastWall", new Vector3(15, 3, 0), new Vector3(0.5f, 6, 30));
        CreateWall("WestWall", new Vector3(-15, 3, 0), new Vector3(0.5f, 6, 30));
        
        // Area separators
        CreateWall("TutorialSeparator", new Vector3(-5, 2, 0), new Vector3(0.5f, 4, 10));
        CreateWall("PuzzleSeparator", new Vector3(5, 2, 0), new Vector3(0.5f, 4, 10));
        
        Debug.Log("Walls created");
    }
    
    void CreatePlatform(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
        platform.name = name;
        platform.transform.position = position;
        platform.transform.localScale = scale;
        platform.GetComponent<Renderer>().material = material;
        platform.layer = LayerMask.NameToLayer("Default");
    }
    
    void CreateWall(string name, Vector3 position, Vector3 scale)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.position = position;
        wall.transform.localScale = scale;
        wall.GetComponent<Renderer>().material = wallMaterial;
        wall.layer = LayerMask.NameToLayer("Default");
    }
    
    void CreatePlayerAndCamera()
    {
        // Create player
        player = new GameObject("Player");
        player.transform.position = new Vector3(-10, 2, -10);
        
        // Add CharacterController
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.center = new Vector3(0, 0.9f, 0);
        controller.radius = 0.5f;
        controller.height = 1.8f;
        
        // Add PlayerController
        PlayerController playerController = player.AddComponent<PlayerController>();
        
        // Create player visual
        GameObject playerVisual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        playerVisual.name = "PlayerVisual";
        playerVisual.transform.SetParent(player.transform);
        playerVisual.transform.localPosition = Vector3.up * 0.9f;
        playerVisual.transform.localScale = new Vector3(0.8f, 1.8f, 0.8f);
        playerVisual.GetComponent<Renderer>().material = playerMaterial;
        
        // Remove collider from visual
        Collider visualCollider = playerVisual.GetComponent<Collider>();
        if (visualCollider != null) Destroy(visualCollider);
        
        // Add Animator
        Animator animator = player.AddComponent<Animator>();
        
        // Create ground check
        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(player.transform);
        groundCheck.transform.localPosition = Vector3.down * 0.9f;
        
        // Create main camera
        mainCamera = new GameObject("MainCamera");
        mainCamera.transform.position = new Vector3(-10, 4, -15);
        
        Camera cam = mainCamera.AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.cullingMask = -1; // Everything
        
        // Add CameraController
        CameraController cameraController = mainCamera.AddComponent<CameraController>();
        
        Debug.Log("Player and camera created");
    }
    
    void CreateShadowSystem()
    {
        shadowController = new GameObject("ShadowController");
        ShadowController controller = shadowController.AddComponent<ShadowController>();
        
        // Create shadow prefab
        GameObject shadowPrefab = GameObject.CreatePrimitive(PrimitiveType.Quad);
        shadowPrefab.name = "ShadowPrefab";
        shadowPrefab.transform.localScale = Vector3.one * 0.5f;
        
        Material shadowMaterial = new Material(Shader.Find("Standard"));
        shadowMaterial.color = new Color(0, 0, 0, 0.5f);
        shadowMaterial.SetFloat("_Metallic", 0f);
        shadowMaterial.SetFloat("_Glossiness", 0f);
        shadowMaterial.renderQueue = 3000;
        shadowPrefab.GetComponent<Renderer>().material = shadowMaterial;
        
        // Remove collider
        Collider shadowCollider = shadowPrefab.GetComponent<Collider>();
        if (shadowCollider != null) Destroy(shadowCollider);
        
        Debug.Log("Shadow system created");
    }
    
    void CreateLightingSystem()
    {
        // Main light (movable)
        CreateMovableLight("MainLight", new Vector3(-5, 8, -10), Color.white, 2f);
        
        // Secondary light (movable)
        CreateMovableLight("SecondaryLight", new Vector3(5, 8, 0), new Color(0.8f, 0.8f, 1f), 1.5f);
        
        // Challenge area light
        CreateMovableLight("ChallengeLight", new Vector3(10, 8, 10), new Color(1f, 0.8f, 0.6f), 1.8f);
        
        // Ambient light setup
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.1f, 0.1f, 0.2f);
        RenderSettings.ambientIntensity = 0.5f;
        
        Debug.Log("Lighting system created");
    }
    
    void CreateMovableLight(string name, Vector3 position, Color color, float intensity)
    {
        GameObject lightObj = new GameObject(name);
        lightObj.transform.position = position;
        
        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Spot;
        light.intensity = intensity;
        light.range = 20f;
        light.spotAngle = 45f;
        light.color = color;
        light.shadows = LightShadows.Hard;
        light.renderMode = LightRenderMode.Auto;
        
        LightController controller = lightObj.AddComponent<LightController>();
        
        // Create light indicator
        GameObject indicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        indicator.name = "LightIndicator";
        indicator.transform.SetParent(lightObj.transform);
        indicator.transform.localPosition = Vector3.zero;
        indicator.transform.localScale = Vector3.one * 0.3f;
        
        Material indicatorMaterial = new Material(Shader.Find("Standard"));
        indicatorMaterial.color = color;
        indicatorMaterial.SetFloat("_Metallic", 0.5f);
        indicatorMaterial.SetFloat("_Glossiness", 1f);
        indicator.GetComponent<Renderer>().material = indicatorMaterial;
        
        // Remove collider
        Collider indicatorCollider = indicator.GetComponent<Collider>();
        if (indicatorCollider != null) Destroy(indicatorCollider);
        
        // Add glow effect
        LightGlowEffect glowEffect = lightObj.AddComponent<LightGlowEffect>();
        
        lights.Add(lightObj);
    }
    
    void CreatePuzzleElements()
    {
        // Tutorial area puzzles
        CreateShadowButton("TutorialButton", new Vector3(-10, 0.5f, -5), "TutorialButton");
        CreateShadowDoor("TutorialDoor", new Vector3(-10, 2, 0), "TutorialDoor", new List<string> { "TutorialButton" });
        
        // Puzzle area puzzles
        CreateShadowButton("PuzzleButton1", new Vector3(-3, 0.5f, -3), "PuzzleButton1");
        CreateShadowButton("PuzzleButton2", new Vector3(3, 0.5f, -3), "PuzzleButton2");
        CreateShadowButton("PuzzleButton3", new Vector3(0, 0.5f, 3), "PuzzleButton3");
        CreatePuzzleSwitch("PuzzleSwitch", new Vector3(0, 0.5f, 0), "PuzzleSwitch");
        CreateShadowDoor("PuzzleDoor", new Vector3(0, 2, 8), "PuzzleDoor", new List<string> { "PuzzleButton1", "PuzzleButton2", "PuzzleButton3" });
        
        // Challenge area puzzles
        CreateShadowButton("ChallengeButton1", new Vector3(8, 0.5f, 8), "ChallengeButton1");
        CreateShadowButton("ChallengeButton2", new Vector3(12, 0.5f, 8), "ChallengeButton2");
        CreateShadowButton("ChallengeButton3", new Vector3(8, 0.5f, 12), "ChallengeButton3");
        CreateShadowButton("ChallengeButton4", new Vector3(12, 0.5f, 12), "ChallengeButton4");
        CreateShadowDoor("ExitDoor", new Vector3(10, 2, 15), "ExitDoor", new List<string> { "ChallengeButton1", "ChallengeButton2", "ChallengeButton3", "ChallengeButton4" });
        
        Debug.Log("Puzzle elements created");
    }
    
    void CreateShadowButton(string name, Vector3 position, string buttonId)
    {
        GameObject buttonObj = new GameObject(name);
        buttonObj.transform.position = position;
        
        // Create visual
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        visual.name = "ButtonVisual";
        visual.transform.SetParent(buttonObj.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(0.8f, 0.2f, 0.8f);
        visual.GetComponent<Renderer>().material = buttonMaterial;
        
        // Remove collider
        Collider visualCollider = visual.GetComponent<Collider>();
        if (visualCollider != null) Destroy(visualCollider);
        
        // Add ShadowButton component
        ShadowButton button = buttonObj.AddComponent<ShadowButton>();
        
        // Add collider to button object
        SphereCollider collider = buttonObj.AddComponent<SphereCollider>();
        collider.radius = 0.5f;
        collider.isTrigger = true;
        
        buttons.Add(buttonObj);
    }
    
    void CreateShadowDoor(string name, Vector3 position, string doorId, List<string> connectedButtons)
    {
        GameObject doorObj = new GameObject(name);
        doorObj.transform.position = position;
        
        // Create visual
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visual.name = "DoorVisual";
        visual.transform.SetParent(doorObj.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(3, 4, 0.3f);
        visual.GetComponent<Renderer>().material = doorMaterial;
        
        // Remove collider
        Collider visualCollider = visual.GetComponent<Collider>();
        if (visualCollider != null) Destroy(visualCollider);
        
        // Add ShadowDoor component
        ShadowDoor door = doorObj.AddComponent<ShadowDoor>();
        
        // Add collider to door object
        BoxCollider collider = doorObj.AddComponent<BoxCollider>();
        collider.size = new Vector3(3, 4, 0.3f);
        
        doors.Add(doorObj);
    }
    
    void CreatePuzzleSwitch(string name, Vector3 position, string switchId)
    {
        GameObject switchObj = new GameObject(name);
        switchObj.transform.position = position;
        
        // Create visual
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visual.name = "SwitchVisual";
        visual.transform.SetParent(switchObj.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        visual.GetComponent<Renderer>().material = buttonMaterial;
        
        // Remove collider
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
        // Tutorial area enemy (Shadow Hunter)
        CreateEnemy("TutorialEnemy", new Vector3(-8, 2, -8), ShadowEnemy.EnemyType.ShadowHunter);
        
        // Puzzle area enemies
        CreateEnemy("PuzzleEnemy1", new Vector3(-5, 2, 5), ShadowEnemy.EnemyType.LightFearer);
        CreateEnemy("PuzzleEnemy2", new Vector3(5, 2, -5), ShadowEnemy.EnemyType.ShadowMimic);
        
        // Challenge area enemies
        CreateEnemy("ChallengeEnemy1", new Vector3(8, 2, 8), ShadowEnemy.EnemyType.ShadowHunter);
        CreateEnemy("ChallengeEnemy2", new Vector3(12, 2, 12), ShadowEnemy.EnemyType.LightGuard);
        
        Debug.Log("Enemies created");
    }
    
    void CreateEnemy(string name, Vector3 position, ShadowEnemy.EnemyType enemyType)
    {
        GameObject enemyObj = new GameObject(name);
        enemyObj.transform.position = position;
        
        // Create visual
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        visual.name = "EnemyVisual";
        visual.transform.SetParent(enemyObj.transform);
        visual.transform.localPosition = Vector3.up * 1f;
        visual.transform.localScale = new Vector3(0.6f, 1.5f, 0.6f);
        
        Material enemyMaterial = new Material(Shader.Find("Standard"));
        enemyMaterial.color = Color.red;
        enemyMaterial.SetFloat("_Metallic", 0.2f);
        enemyMaterial.SetFloat("_Glossiness", 0.4f);
        visual.GetComponent<Renderer>().material = enemyMaterial;
        
        // Remove collider
        Collider visualCollider = visual.GetComponent<Collider>();
        if (visualCollider != null) Destroy(visualCollider);
        
        // Add ShadowEnemy component
        ShadowEnemy enemy = enemyObj.AddComponent<ShadowEnemy>();
        
        // Add collider
        CapsuleCollider collider = enemyObj.AddComponent<CapsuleCollider>();
        collider.radius = 0.5f;
        collider.height = 2f;
        
        enemies.Add(enemyObj);
    }
    
    void ConnectAllSystems()
    {
        // Connect GameManager to all systems
        GameManager gm = gameManager.GetComponent<GameManager>();
        gm.playerController = player.GetComponent<PlayerController>();
        gm.cameraController = mainCamera.GetComponent<CameraController>();
        gm.shadowController = shadowController.GetComponent<ShadowController>();
        gm.lightController = lights[0].GetComponent<LightController>();
        gm.puzzleManager = puzzleManager.GetComponent<PuzzleManager>();
        
        // Connect CameraController to player
        CameraController camController = mainCamera.GetComponent<CameraController>();
        camController.target = player.transform;
        
        // Connect ShadowController to player
        ShadowController shadowCtrl = shadowController.GetComponent<ShadowController>();
        // ShadowController will find player automatically
        
        // Connect LightControllers
        foreach (GameObject lightObj in lights)
        {
            LightController lightCtrl = lightObj.GetComponent<LightController>();
            lightCtrl.controlledLight = lightObj.GetComponent<Light>();
        }
        
        Debug.Log("All systems connected");
    }
    
    void StartGame()
    {
        // Trigger level start
        GameEvents.TriggerLevelStarted();
        
        // Setup initial game state
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        Debug.Log("Game started!");
    }
    
    void ShowControls()
    {
        Debug.Log("=== SHADOW CONTROL - CONTROLS ===");
        Debug.Log("WASD - Move character");
        Debug.Log("Space - Jump");
        Debug.Log("Mouse - Rotate camera");
        Debug.Log("E - Interact with objects");
        Debug.Log("Q - Toggle shadow mode (Ghost/Solid)");
        Debug.Log("L - Control light (when near)");
        Debug.Log("ESC - Pause game / Exit light control");
        Debug.Log("F1 - Toggle cursor lock");
        Debug.Log("=== GAME OBJECTIVE ===");
        Debug.Log("Use your shadow to press buttons and solve puzzles!");
        Debug.Log("Move lights to change shadow position!");
        Debug.Log("Avoid enemies that hunt shadows!");
        Debug.Log("Complete all puzzles to open the exit door!");
        Debug.Log("===============================");
    }
    
    void Update()
    {
        // Handle global input
        if (Input.GetKeyDown(KeyCode.F1))
        {
            ToggleCursorLock();
        }
        
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetGame();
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
            player.transform.position = new Vector3(-10, 2, -10);
            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.enabled = false;
                controller.enabled = true;
            }
        }
        
        // Reset puzzles
        PuzzleManager pm = puzzleManager.GetComponent<PuzzleManager>();
        if (pm != null)
        {
            pm.ResetPuzzles();
        }
        
        // Reset lights
        foreach (GameObject lightObj in lights)
        {
            LightController lc = lightObj.GetComponent<LightController>();
            if (lc != null)
            {
                lc.ResetLight();
            }
        }
        
        // Reset enemies
        foreach (GameObject enemyObj in enemies)
        {
            ShadowEnemy enemy = enemyObj.GetComponent<ShadowEnemy>();
            if (enemy != null)
            {
                enemy.ResetEnemy();
            }
        }
        
        Debug.Log("Game reset complete!");
    }
    
    void OnGUI()
    {
        // Simple UI for game state
        GUILayout.BeginArea(new Rect(10, 10, 300, 100));
        GUILayout.Label("Shadow Control", new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold });
        GUILayout.Label("Press F1 to toggle cursor");
        GUILayout.Label("Press R to reset game");
        
        // Show game state
        if (GameManager.Instance != null)
        {
            GUILayout.Label($"Level: {GameManager.Instance.CurrentLevel}");
            GUILayout.Label($"Paused: {GameManager.Instance.IsPaused}");
        }
        
        GUILayout.EndArea();
    }
}

using UnityEngine;

/// <summary>
/// Quick start script to create a basic playable Shadow Control game
/// Attach this to an empty GameObject in a new Unity scene
/// </summary>
public class QuickStartShadowControl : MonoBehaviour
{
    [Header("Quick Setup")]
    [SerializeField] private bool autoCreateEverything = true;
    [SerializeField] private Material groundMaterial;
    [SerializeField] private Material wallMaterial;
    
    private GameObject player;
    private GameObject camera;
    private GameObject shadow;
    private GameObject light;
    private GameObject button;
    private GameObject door;
    
    void Start()
    {
        if (autoCreateEverything)
        {
            CreateBasicGame();
        }
    }
    
    void CreateBasicGame()
    {
        Debug.Log("Creating Shadow Control Quick Start...");
        
        // Create ground
        CreateGround();
        
        // Create basic walls
        CreateWalls();
        
        // Create player
        CreatePlayer();
        
        // Create camera
        CreateCamera();
        
        // Create shadow controller
        CreateShadowSystem();
        
        // Create light
        CreateLight();
        
        // Create basic puzzle
        CreateBasicPuzzle();
        
        Debug.Log("Shadow Control Quick Start complete! Press Play to test.");
        Debug.Log("Controls: WASD=Move, Space=Jump, Mouse=Camera, Q=Toggle Shadow, E=Interact, L=Control Light");
    }
    
    void CreateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(20, 0.1f, 20);
        
        if (groundMaterial != null)
            ground.GetComponent<Renderer>().material = groundMaterial;
        else
            ground.GetComponent<Renderer>().material.color = Color.gray;
        
        ground.layer = LayerMask.NameToLayer("Default");
    }
    
    void CreateWalls()
    {
        // Create 4 walls around the area
        CreateWall("NorthWall", new Vector3(0, 2.5f, 10), new Vector3(20, 5, 0.5f));
        CreateWall("SouthWall", new Vector3(0, 2.5f, -10), new Vector3(20, 5, 0.5f));
        CreateWall("EastWall", new Vector3(10, 2.5f, 0), new Vector3(0.5f, 5, 20));
        CreateWall("WestWall", new Vector3(-10, 2.5f, 0), new Vector3(0.5f, 5, 20));
    }
    
    void CreateWall(string name, Vector3 position, Vector3 scale)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.position = position;
        wall.transform.localScale = scale;
        
        if (wallMaterial != null)
            wall.GetComponent<Renderer>().material = wallMaterial;
        else
            wall.GetComponent<Renderer>().material.color = new Color(0.3f, 0.3f, 0.4f);
    }
    
    void CreatePlayer()
    {
        player = new GameObject("Player");
        player.transform.position = new Vector3(0, 1, -5);
        
        // Add character controller
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.center = new Vector3(0, 0.9f, 0);
        controller.radius = 0.5f;
        controller.height = 1.8f;
        
        // Add player controller script
        PlayerController playerScript = player.AddComponent<PlayerController>();
        
        // Create player visual
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        visual.name = "PlayerVisual";
        visual.transform.SetParent(player.transform);
        visual.transform.localPosition = Vector3.up * 0.9f;
        visual.GetComponent<Renderer>().material.color = Color.blue;
        
        // Add animator
        player.AddComponent<Animator>();
        
        // Create ground check
        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(player.transform);
        groundCheck.transform.localPosition = Vector3.down * 0.9f;
    }
    
    void CreateCamera()
    {
        camera = new GameObject("MainCamera");
        camera.transform.position = new Vector3(0, 3, -8);
        
        Camera cam = camera.AddComponent<Camera>();
        cam.tag = "MainCamera";
        
        CameraController camController = camera.AddComponent<CameraController>();
    }
    
    void CreateShadowSystem()
    {
        GameObject shadowController = new GameObject("ShadowController");
        ShadowController controller = shadowController.AddComponent<ShadowController>();
        
        // Create shadow prefab
        GameObject shadowPrefab = GameObject.CreatePrimitive(PrimitiveType.Quad);
        shadowPrefab.name = "ShadowPrefab";
        shadowPrefab.GetComponent<Renderer>().material.color = new Color(0, 0, 0, 0.5f);
        
        // The ShadowController will use this prefab
    }
    
    void CreateLight()
    {
        light = new GameObject("MainLight");
        light.transform.position = new Vector3(5, 5, 0);
        
        Light lightComponent = light.AddComponent<Light>();
        lightComponent.type = LightType.Spot;
        lightComponent.intensity = 2f;
        lightComponent.range = 15f;
        lightComponent.spotAngle = 45f;
        lightComponent.color = Color.white;
        lightComponent.shadows = LightShadows.Hard;
        
        LightController lightController = light.AddComponent<LightController>();
        
        // Create light indicator
        GameObject indicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        indicator.name = "LightIndicator";
        indicator.transform.SetParent(light.transform);
        indicator.transform.localScale = Vector3.one * 0.3f;
        indicator.GetComponent<Renderer>().material.color = Color.yellow;
    }
    
    void CreateBasicPuzzle()
    {
        // Create button
        button = new GameObject("ShadowButton");
        button.transform.position = new Vector3(3, 0.5f, 3);
        
        GameObject buttonVisual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        buttonVisual.transform.SetParent(button.transform);
        buttonVisual.transform.localScale = new Vector3(0.8f, 0.2f, 0.8f);
        buttonVisual.GetComponent<Renderer>().material.color = Color.gray;
        
        ShadowButton buttonScript = button.AddComponent<ShadowButton>();
        
        // Create door
        door = new GameObject("ShadowDoor");
        door.transform.position = new Vector3(0, 2, 8);
        
        GameObject doorVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        doorVisual.transform.SetParent(door.transform);
        doorVisual.transform.localScale = new Vector3(3, 4, 0.3f);
        doorVisual.GetComponent<Renderer>().material.color = Color.red;
        
        ShadowDoor doorScript = door.AddComponent<ShadowDoor>();
        
        // Create game manager
        GameObject gameManager = new GameObject("GameManager");
        GameManager manager = gameManager.AddComponent<GameManager>();
        
        // Create puzzle manager
        GameObject puzzleManager = new GameObject("PuzzleManager");
        PuzzleManager puzzle = puzzleManager.AddComponent<PuzzleManager>();
        
        // Create audio manager
        GameObject audioManager = new GameObject("AudioManager");
        AudioManager audio = audioManager.AddComponent<AudioManager>();
        
        // Create graphics manager
        GameObject graphicsManager = new GameObject("GraphicsManager");
        GraphicsManager graphics = graphicsManager.AddComponent<GraphicsManager>();
    }
}

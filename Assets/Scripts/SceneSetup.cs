using UnityEngine;
using UnityEngine.UI;

public class SceneSetup : MonoBehaviour
{
    [ContextMenu("Create Coffee Cart Scene")]
    public void CreateCoffeeCartScene()
    {
        Debug.Log("Creating Coffee Cart Scene...");
        
        // Create GameManager
        GameObject gameManager = CreateGameManager();
        
        // Create Player
        GameObject player = CreatePlayer();
        
        // Create Interaction Areas
        GameObject resourceArea = CreateResourceArea();
        GameObject coffeeMachine = CreateCoffeeMachine();
        GameObject servingCounter = CreateServingCounter();
        
        // Create UI
        GameObject canvas = CreateUI();
        
        // Create Prefabs
        GameObject beanPrefab = CreateBeanPrefab();
        GameObject coffeeCupPrefab = CreateCoffeeCupPrefab();
        GameObject customerPrefab = CreateCustomerPrefab();
        GameObject coinPrefab = CreateCoinPrefab();
        
        // Create Environment
        CreateEnvironment();
        
        // Connect all references
        ConnectReferences(gameManager, player, resourceArea, coffeeMachine, servingCounter, 
                         canvas, beanPrefab, coffeeCupPrefab, customerPrefab, coinPrefab);
        
        Debug.Log("Coffee Cart Scene created successfully!");
        Debug.Log("Gameplay: Click to move, click areas to interact");
    }
    
    GameObject CreateGameManager()
    {
        GameObject gameManager = new GameObject("GameManager");
        gameManager.AddComponent<GameManager>();
        return gameManager;
    }
    
    GameObject CreatePlayer()
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0, 1, 0);
        
        // Add components
        Rigidbody rb = player.AddComponent<Rigidbody>();
        rb.freezeRotation = true;
        player.AddComponent<ClickToMovePlayer>();
        player.AddComponent<BeanStack>();
        
        // Create child objects
        GameObject stackParent = new GameObject("StackParent");
        stackParent.transform.SetParent(player.transform);
        stackParent.transform.localPosition = new Vector3(0, 1.5f, 0);
        
        GameObject handPosition = new GameObject("HandPosition");
        handPosition.transform.SetParent(player.transform);
        handPosition.transform.localPosition = new Vector3(0.5f, 1, 0);
        
        return player;
    }
    
    GameObject CreateResourceArea()
    {
        GameObject resourceArea = GameObject.CreatePrimitive(PrimitiveType.Cube);
        resourceArea.name = "ResourceArea";
        resourceArea.transform.position = new Vector3(-8, 0.5f, 0);
        resourceArea.transform.localScale = new Vector3(2, 1, 2);
        resourceArea.GetComponent<Renderer>().material.color = Color.green;
        resourceArea.AddComponent<ResourceArea>();
        
        // Create spawn point
        GameObject beanSpawnPoint = new GameObject("BeanSpawnPoint");
        beanSpawnPoint.transform.SetParent(resourceArea.transform);
        beanSpawnPoint.transform.localPosition = new Vector3(0, 1, 0);
        
        return resourceArea;
    }
    
    GameObject CreateCoffeeMachine()
    {
        GameObject coffeeMachine = GameObject.CreatePrimitive(PrimitiveType.Cube);
        coffeeMachine.name = "CoffeeMachine";
        coffeeMachine.transform.position = new Vector3(8, 0.5f, 0);
        coffeeMachine.transform.localScale = new Vector3(2, 2, 1);
        coffeeMachine.GetComponent<Renderer>().material.color = Color.gray;
        coffeeMachine.AddComponent<CoffeeMachine>();
        
        // Create spawn point
        GameObject coffeeSpawnPoint = new GameObject("CoffeeSpawnPoint");
        coffeeSpawnPoint.transform.SetParent(coffeeMachine.transform);
        coffeeSpawnPoint.transform.localPosition = new Vector3(0, 1.5f, 0);
        
        return coffeeMachine;
    }
    
    GameObject CreateServingCounter()
    {
        GameObject servingCounter = GameObject.CreatePrimitive(PrimitiveType.Cube);
        servingCounter.name = "ServingCounter";
        servingCounter.transform.position = new Vector3(0, 0.5f, 8);
        servingCounter.transform.localScale = new Vector3(3, 1, 1);
        servingCounter.GetComponent<Renderer>().material.color = Color.yellow;
        
        // Create spawn point
        GameObject customerSpawnPoint = new GameObject("CustomerSpawnPoint");
        customerSpawnPoint.transform.SetParent(servingCounter.transform);
        customerSpawnPoint.transform.localPosition = new Vector3(0, 1, 0);
        
        return servingCounter;
    }
    
    GameObject CreateUI()
    {
        GameObject canvas = new GameObject("Canvas");
        canvas.AddComponent<Canvas>();
        canvas.AddComponent<CanvasScaler>();
        canvas.AddComponent<GraphicRaycaster>();
        
        // Configure canvas
        Canvas canvasComponent = canvas.GetComponent<Canvas>();
        canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
        
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        // Create UI elements
        GameObject scoreText = CreateUIText("ScoreText", "Coins: 0", new Vector2(0, 200), 24, Color.white);
        scoreText.transform.SetParent(canvas.transform);
        
        GameObject beanCountText = CreateUIText("BeanCountText", "Beans: 0/3", new Vector2(0, 150), 20, Color.yellow);
        beanCountText.transform.SetParent(canvas.transform);
        
        // Create coin target position
        GameObject coinTargetPosition = new GameObject("CoinTargetPosition");
        coinTargetPosition.transform.SetParent(canvas.transform);
        coinTargetPosition.transform.localPosition = new Vector3(0, 0, 0);
        
        return canvas;
    }
    
    GameObject CreateUIText(string name, string text, Vector2 position, int fontSize, Color color)
    {
        GameObject textObj = new GameObject(name);
        textObj.AddComponent<Text>();
        
        Text textComponent = textObj.GetComponent<Text>();
        textComponent.text = text;
        textComponent.fontSize = fontSize;
        textComponent.color = color;
        textComponent.alignment = TextAnchor.UpperCenter;
        
        RectTransform rect = textObj.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(200, 50);
        
        return textObj;
    }
    
    GameObject CreateBeanPrefab()
    {
        GameObject beanPrefab = GameObject.CreatePrimitive(PrimitiveType.Cube);
        beanPrefab.name = "BeanPrefab";
        beanPrefab.tag = "Bean";
        beanPrefab.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        beanPrefab.GetComponent<Renderer>().material.color = new Color(0.6f, 0.3f, 0.1f);
        return beanPrefab;
    }
    
    GameObject CreateCoffeeCupPrefab()
    {
        GameObject coffeeCupPrefab = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        coffeeCupPrefab.name = "CoffeeCupPrefab";
        coffeeCupPrefab.tag = "CoffeeCup";
        coffeeCupPrefab.transform.localScale = new Vector3(0.5f, 0.3f, 0.5f);
        coffeeCupPrefab.GetComponent<Renderer>().material.color = Color.white;
        return coffeeCupPrefab;
    }
    
    GameObject CreateCustomerPrefab()
    {
        GameObject customerPrefab = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        customerPrefab.name = "CustomerPrefab";
        customerPrefab.transform.localScale = new Vector3(0.8f, 1.5f, 0.8f);
        customerPrefab.GetComponent<Renderer>().material.color = Color.red;
        customerPrefab.AddComponent<Customer>();
        return customerPrefab;
    }
    
    GameObject CreateCoinPrefab()
    {
        GameObject coinPrefab = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        coinPrefab.name = "CoinPrefab";
        coinPrefab.tag = "Coin";
        coinPrefab.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
        coinPrefab.GetComponent<Renderer>().material.color = Color.yellow;
        return coinPrefab;
    }
    
    void CreateEnvironment()
    {
        // Create Ground
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.tag = "Ground";
        ground.transform.position = new Vector3(0, 0, 0);
        ground.transform.localScale = new Vector3(20, 1, 20);
        ground.GetComponent<Renderer>().material.color = Color.green;
        
        // Create Directional Light
        GameObject light = new GameObject("Directional Light");
        light.AddComponent<Light>();
        light.transform.rotation = Quaternion.Euler(50, -30, 0);
        
        Light lightComponent = light.GetComponent<Light>();
        lightComponent.type = LightType.Directional;
        lightComponent.intensity = 1.5f;
        lightComponent.color = new Color(1f, 0.97f, 0.86f);
    }
    
    void ConnectReferences(GameObject gameManager, GameObject player, GameObject resourceArea, 
                          GameObject coffeeMachine, GameObject servingCounter, GameObject canvas,
                          GameObject beanPrefab, GameObject coffeeCupPrefab, 
                          GameObject customerPrefab, GameObject coinPrefab)
    {
        // Configure GameManager
        GameManager gameManagerComponent = gameManager.GetComponent<GameManager>();
        gameManagerComponent.scoreText = canvas.transform.Find("ScoreText").GetComponent<Text>();
        gameManagerComponent.beanCountText = canvas.transform.Find("BeanCountText").GetComponent<Text>();
        gameManagerComponent.customerPrefab = customerPrefab;
        gameManagerComponent.customerSpawnPoint = servingCounter.transform.Find("CustomerSpawnPoint");
        gameManagerComponent.coinPrefab = coinPrefab;
        gameManagerComponent.coinTargetPosition = canvas.transform.Find("CoinTargetPosition");
        
        // Configure BeanStack
        BeanStack beanStackComponent = player.GetComponent<BeanStack>();
        beanStackComponent.stackParent = player.transform.Find("StackParent");
        
        // Configure ResourceArea
        ResourceArea resourceAreaComponent = resourceArea.GetComponent<ResourceArea>();
        resourceAreaComponent.beanPrefab = beanPrefab;
        resourceAreaComponent.beanSpawnPoint = resourceArea.transform.Find("BeanSpawnPoint");
        
        // Configure CoffeeMachine
        CoffeeMachine coffeeMachineComponent = coffeeMachine.GetComponent<CoffeeMachine>();
        coffeeMachineComponent.coffeeCupPrefab = coffeeCupPrefab;
        coffeeMachineComponent.coffeeSpawnPoint = coffeeMachine.transform.Find("CoffeeSpawnPoint");
    }
}
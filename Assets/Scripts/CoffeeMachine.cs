using UnityEngine;
using System.Collections;

public class CoffeeMachine : ClickableArea
{
    [Header("Machine Settings")]
    public float processingTime = 3f;
    public GameObject coffeeCupPrefab;
    public Transform coffeeSpawnPoint;
    
    private bool isProcessing = false;
    private bool hasCoffee = false;
    private GameObject currentCoffee;
    private BeanStack playerBeanStack;
    private bool waitingForPlayer = false;
    private bool hasInteracted = false;
    
    protected override void Start()
    {
        base.Start();
        areaName = "Coffee Machine";
        gizmoColor = Color.blue;
        
        // Find player bean stack
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerBeanStack = playerObj.GetComponent<BeanStack>();
        }
    }
    
    public override void OnAreaClicked()
    {
        // If player is already in range, interact immediately
        if (isPlayerInRange)
        {
            TryInteract();
        }
        // Otherwise, move player here and wait for them to arrive
        else if (clickPlayer != null)
        {
            clickPlayer.SetTargetPosition(transform.position);
            waitingForPlayer = true;
        }
    }
    
    protected override void Update()
    {
        base.Update(); // Call base Update to check distance
        
        // Interact when player reaches the area and we're waiting for them
        if (waitingForPlayer && isPlayerInRange)
        {
            TryInteract();
            waitingForPlayer = false; // Reset flag
        }
        // Also interact automatically if player is already in range
        else if (isPlayerInRange && !waitingForPlayer && !hasInteracted)
        {
            TryInteract();
        }
        
        // Reset hasInteracted flag when player leaves the area
        if (!isPlayerInRange)
        {
            hasInteracted = false;
        }
    }
    
    void TryInteract()
    {
        if (isProcessing) 
        {
            Debug.Log("Coffee machine is still processing...");
            return;
        }
        
        // If player has beans and machine is empty, start processing
        if (playerBeanStack.HasBeans() && !hasCoffee)
        {
            Debug.Log("Starting coffee processing...");
            StartProcessing();
            hasInteracted = true; // Mark that we've interacted
        }
        // If coffee is ready, player can pick it up
        else if (hasCoffee)
        {
            Debug.Log("Giving coffee to player...");
            GiveCoffeeToPlayer();
            hasInteracted = true; // Mark that we've interacted
        }
        else
        {
            // No valid interaction possible
            if (!playerBeanStack.HasBeans() && !hasCoffee)
            {
                Debug.Log("No beans to process and no coffee ready!");
            }
        }
    }
    
    void StartProcessing()
    {
        if (playerBeanStack.RemoveBean())
        {
            isProcessing = true;
            hasCoffee = false;
            Debug.Log("Processing coffee...");
            StartCoroutine(ProcessCoffee());
        }
    }
    
    IEnumerator ProcessCoffee()
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < processingTime)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / processingTime;
            
            // Log progress every second
            if (Mathf.FloorToInt(elapsedTime) != Mathf.FloorToInt(elapsedTime - Time.deltaTime))
            {
                Debug.Log($"Processing coffee... {Mathf.FloorToInt(processingTime - elapsedTime)} seconds remaining");
            }
            
            yield return null;
        }
        
        // Spawn coffee cup
        Vector3 spawnPos = coffeeSpawnPoint != null ? coffeeSpawnPoint.position : transform.position + Vector3.up;
        currentCoffee = Instantiate(coffeeCupPrefab, spawnPos, Quaternion.identity);
        
        isProcessing = false;
        hasCoffee = true;
        Debug.Log("Coffee ready!");
    }
    
    void GiveCoffeeToPlayer()
    {
        if (currentCoffee != null)
        {
            // Find player hand position
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                Transform playerHand = playerObj.transform.Find("HandPosition");
                if (playerHand != null)
                {
                    currentCoffee.transform.SetParent(playerHand);
                    currentCoffee.transform.localPosition = Vector3.zero;
                }
            }
            
            hasCoffee = false;
            currentCoffee = null;
            Debug.Log("Coffee picked up!");
        }
    }
    
    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        
        if (isProcessing)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 2f, Vector3.one * 0.5f);
        }
        else if (hasCoffee)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 2f, Vector3.one * 0.5f);
        }
    }
}

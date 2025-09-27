using UnityEngine;
using System.Collections;

public class Customer : ClickableArea
{
    [Header("Customer Settings")]
    public int rewardAmount = 10;
    public float patienceTime = 15f; // Reduced for better demo experience
    
    private bool isWaiting = true;
    private bool hasBeenServed = false;
    private GameManager gameManager;
    private bool waitingForPlayer = false;
    private bool hasTriedServe = false;
    
    protected override void Start()
    {
        base.Start();
        areaName = "Customer";
        gizmoColor = Color.red;
        
        gameManager = FindFirstObjectByType<GameManager>();
        
        // Start patience timer
        StartCoroutine(PatienceTimer());
    }
    
    public override void OnAreaClicked()
    {
        // If player is already in range and waiting, try to serve immediately
        if (isPlayerInRange && isWaiting)
        {
            TryServeCustomer();
        }
        // Otherwise, move player here and wait for them to arrive
        else if (clickPlayer != null && isWaiting)
        {
            clickPlayer.SetTargetPosition(transform.position);
            waitingForPlayer = true;
        }
    }
    
    protected override void Update()
    {
        base.Update(); // Call base Update to check distance
        
        // Try to serve when player reaches the area and we're waiting for them
        if (waitingForPlayer && isPlayerInRange && isWaiting)
        {
            TryServeCustomer();
            waitingForPlayer = false; // Reset flag
        }
        // Also try to serve automatically if player is already in range
        else if (isPlayerInRange && !waitingForPlayer && !hasTriedServe && isWaiting)
        {
            TryServeCustomer();
        }
        
        // Reset hasTriedServe flag when player leaves the area
        if (!isPlayerInRange)
        {
            hasTriedServe = false;
        }
    }
    
    void TryServeCustomer()
    {
        hasTriedServe = true; // Mark that we've tried to serve
        
        Debug.Log("Attempting to serve customer...");
        
        // Check if player has coffee
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            Transform playerHand = playerObj.transform.Find("HandPosition");
            if (playerHand != null)
            {
                Debug.Log($"Player hand found. Child count: {playerHand.childCount}");
                if (playerHand.childCount > 0)
                {
                    // Player has coffee, serve customer
                    Debug.Log("Player has coffee, serving customer...");
                    ServeCustomer();
                }
                else
                {
                    Debug.Log("You need coffee to serve the customer!");
                }
            }
            else
            {
                Debug.Log("Player hand position not found!");
            }
        }
        else
        {
            Debug.Log("Player object not found!");
        }
    }
    
    void ServeCustomer()
    {
        if (hasBeenServed) return;
        
        hasBeenServed = true;
        isWaiting = false;
        
        // Remove coffee from player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            Transform playerHand = playerObj.transform.Find("HandPosition");
            if (playerHand != null && playerHand.childCount > 0)
            {
                Destroy(playerHand.GetChild(0).gameObject);
            }
        }
        
        // Give reward
        if (gameManager != null)
        {
            gameManager.AddCoins(rewardAmount);
            gameManager.ShowCoinFlyAnimation(transform.position);
        }
        
        Debug.Log("Customer served! Reward: " + rewardAmount + " coins");
        
        // Customer disappears and new one spawns
        StartCoroutine(CustomerLeave());
    }
    
    IEnumerator PatienceTimer()
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < patienceTime && !hasBeenServed)
        {
            elapsedTime += Time.deltaTime;
            
            // Log patience countdown every 5 seconds
            if (Mathf.FloorToInt(elapsedTime) % 5 == 0 && Mathf.FloorToInt(elapsedTime) != Mathf.FloorToInt(elapsedTime - Time.deltaTime))
            {
                int remainingTime = Mathf.FloorToInt(patienceTime - elapsedTime);
                Debug.Log($"Customer patience: {remainingTime} seconds remaining");
            }
            
            yield return null;
        }
        
        if (!hasBeenServed)
        {
            // Customer leaves without being served
            Debug.Log("Customer left without being served!");
            StartCoroutine(CustomerLeave());
        }
    }
    
    IEnumerator CustomerLeave()
    {
        // Simple fade out effect
        float fadeTime = 1f;
        float elapsedTime = 0f;
        Vector3 startScale = transform.localScale;
        
        while (elapsedTime < fadeTime)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / fadeTime;
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, progress);
            yield return null;
        }
        
        // Spawn new customer
        if (gameManager != null)
        {
            gameManager.SpawnNewCustomer();
        }
        
        // Destroy this customer
        Destroy(gameObject);
    }
    
    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        
        if (isWaiting)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 2f, Vector3.one * 0.3f);
        }
    }
}

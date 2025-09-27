using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    public Text scoreText;
    public Text beanCountText;
    
    [Header("Customer Spawning")]
    public GameObject customerPrefab;
    public Transform customerSpawnPoint;
    
    [Header("Coin Animation")]
    public GameObject coinPrefab;
    public Transform coinTargetPosition;
    
    private int totalCoins = 0;
    private BeanStack playerBeanStack;
    
    void Start()
    {
        // Find player bean stack
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerBeanStack = playerObj.GetComponent<BeanStack>();
        }
        
        UpdateUI();
        SpawnNewCustomer();
    }
    
    void Update()
    {
        UpdateUI();
    }
    
    void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Coins: " + totalCoins;
        }
        
        if (beanCountText != null && playerBeanStack != null)
        {
            beanCountText.text = "Beans: " + playerBeanStack.GetBeanCount() + "/3";
        }
    }
    
    public void AddCoins(int amount)
    {
        totalCoins += amount;
        UpdateUI();
    }
    
    public void ShowCoinFlyAnimation(Vector3 startPosition)
    {
        if (coinPrefab == null || coinTargetPosition == null) return;
        
        StartCoroutine(AnimateCoinFly(startPosition));
    }
    
    IEnumerator AnimateCoinFly(Vector3 startPosition)
    {
        GameObject coin = Instantiate(coinPrefab, startPosition, Quaternion.identity);
        Vector3 targetPosition = coinTargetPosition.position;
        
        float duration = 1f;
        float elapsedTime = 0f;
        
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / duration;
            
            // Simple arc movement
            Vector3 currentPos = Vector3.Lerp(startPosition, targetPosition, progress);
            currentPos.y += Mathf.Sin(progress * Mathf.PI) * 2f; // Arc effect
            
            coin.transform.position = currentPos;
            yield return null;
        }
        
        // Ensure final position
        coin.transform.position = targetPosition;
        
        // Destroy coin after a short delay
        Destroy(coin, 0.5f);
    }
    
    public void SpawnNewCustomer()
    {
        if (customerPrefab == null || customerSpawnPoint == null) return;
        
        Vector3 spawnPosition = customerSpawnPoint.position;
        Instantiate(customerPrefab, spawnPosition, Quaternion.identity);
    }
}

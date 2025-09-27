using UnityEngine;

public class ResourceArea : ClickableArea
{
    [Header("Bean Settings")]
    public GameObject beanPrefab;
    public Transform beanSpawnPoint;
    
    private BeanStack playerBeanStack;
    private bool waitingForPlayer = false;
    private bool hasGivenBean = false;
    
    protected override void Start()
    {
        base.Start();
        areaName = "Bean Collection";
        gizmoColor = Color.green;
        
        // Find player bean stack
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerBeanStack = playerObj.GetComponent<BeanStack>();
        }
    }
    
    public override void OnAreaClicked()
    {
        // If player is already in range, give bean immediately
        if (isPlayerInRange)
        {
            TryGiveBean();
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
        
        // Give bean when player reaches the area and we're waiting for them
        if (waitingForPlayer && isPlayerInRange)
        {
            TryGiveBean();
            waitingForPlayer = false; // Reset flag
        }
        // Also give bean automatically if player is already in range
        else if (isPlayerInRange && !waitingForPlayer && !hasGivenBean)
        {
            TryGiveBean();
        }
        
        // Reset hasGivenBean flag when player leaves the area
        if (!isPlayerInRange)
        {
            hasGivenBean = false;
        }
    }
    
    void TryGiveBean()
    {
        if (playerBeanStack == null || beanPrefab == null) return;
        
        if (playerBeanStack.CanAddBean())
        {
            playerBeanStack.AddBean(beanPrefab);
            hasGivenBean = true; // Mark that we've given a bean
            Debug.Log("Bean collected! Stack: " + playerBeanStack.GetBeanCount() + "/3");
        }
        else
        {
            Debug.Log("Bean stack is full!");
        }
    }
}

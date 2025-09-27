using UnityEngine;

public class ClickableArea : MonoBehaviour
{
    [Header("Area Settings")]
    public string areaName;
    public float interactionRange = 2f;
    public bool showGizmos = true;
    
    [Header("Visual Feedback")]
    public Color gizmoColor = Color.cyan;
    public GameObject highlightEffect;
    
    protected ClickToMovePlayer clickPlayer;
    protected bool isPlayerInRange = false;
    
    protected virtual void Start()
    {
        // Find player component
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            clickPlayer = playerObj.GetComponent<ClickToMovePlayer>();
        }
    }
    
    protected virtual void Update()
    {
        CheckPlayerDistance();
        HandleClick();
    }
    
    void CheckPlayerDistance()
    {
        if (clickPlayer == null) return;
        
        bool wasInRange = isPlayerInRange;
        
        // Use simple distance check for more reliable detection
        float distance = Vector3.Distance(transform.position, clickPlayer.transform.position);
        isPlayerInRange = distance <= interactionRange;
        
        // Debug logging for interaction detection
        if (isPlayerInRange != wasInRange)
        {
            string action = isPlayerInRange ? "entered" : "left";
            Debug.Log($"{areaName}: Player {action} interaction range. Distance: {distance:F2}, Range: {interactionRange}");
            ShowHighlight(isPlayerInRange);
        }
    }
    
    void HandleClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit))
            {
                // Only trigger if directly clicking on this area's collider
                if (hit.collider == GetComponent<Collider>())
                {
                    OnAreaClicked();
                }
            }
        }
    }
    
    public virtual void OnAreaClicked()
    {
        Debug.Log("Clicked on " + areaName);
        
        // Move player to this area if they're not already here
        if (clickPlayer != null && !isPlayerInRange)
        {
            clickPlayer.SetTargetPosition(transform.position);
        }
    }
    
    void ShowHighlight(bool show)
    {
        if (highlightEffect != null)
        {
            highlightEffect.SetActive(show);
        }
    }
    
    protected virtual void OnDrawGizmos()
    {
        if (!showGizmos) return;
        
        // Draw interaction range
        Gizmos.color = isPlayerInRange ? Color.yellow : gizmoColor;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
        
        // Draw area name indicator
        if (!string.IsNullOrEmpty(areaName))
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 2f, Vector3.one * 0.3f);
        }
    }
}

using UnityEngine;

public class ClickToMovePlayer : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    public float stoppingDistance = 0.5f;
    
    [Header("Play Area")]
    public Transform playAreaCenter;
    public float playAreaRadius = 10f;
    
    private Rigidbody rb;
    private Vector3 targetPosition;
    private bool isMoving = false;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        targetPosition = transform.position;
    }
    
    void Update()
    {
        HandleClickInput();
        MoveToTarget();
    }
    
    void HandleClickInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit))
            {
                // Check if clicked on ground or valid area
                if (hit.collider.CompareTag("Ground") || hit.collider.name == "Ground")
                {
                    SetTargetPosition(hit.point);
                }
            }
        }
    }
    
    public void SetTargetPosition(Vector3 position)
    {
        targetPosition = position;
        targetPosition.y = transform.position.y; // Keep same Y level
        isMoving = true;
    }
    
    void MoveToTarget()
    {
        if (!isMoving) return;
        
        Vector3 direction = (targetPosition - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, targetPosition);
        
        if (distance > stoppingDistance)
        {
            // Move towards target
            rb.linearVelocity = new Vector3(direction.x * moveSpeed, rb.linearVelocity.y, direction.z * moveSpeed);
            
            // Rotate to face movement direction
            if (direction.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
        else
        {
            // Stop moving
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
            isMoving = false;
        }
    }
    
    public bool IsMoving()
    {
        return isMoving;
    }
    
    void OnDrawGizmosSelected()
    {
        if (playAreaCenter != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(playAreaCenter.position, playAreaRadius);
        }
        
        // Draw target position
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(targetPosition, 0.3f);
        Gizmos.DrawLine(transform.position, targetPosition);
    }
}

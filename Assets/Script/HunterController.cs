using UnityEngine;
public class HunterController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float chaseSpeed = 3f;
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private float chaseStopRange = 10f;
    [SerializeField] private int damage = 1;
    private Rigidbody rb;
    private Vector3 homePosition;
    private bool isChasing;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        homePosition = transform.position;
    }
    void FixedUpdate()
    {
        if (player == null) return;
        float distance = Vector3.Distance(transform.position, player.position);
        // NEW: Continue chasing until the player moves beyond the larger range.
        if (isChasing)
        {
            if (distance > chaseStopRange) isChasing = false;
        }
        else if (distance <= detectionRange)
        {
            isChasing = true;
        }

        Vector3 target = isChasing ? player.position : homePosition;
        target.y = rb.position.y;
        Vector3 nextPosition = Vector3.MoveTowards(rb.position, target, chaseSpeed * Time.deltaTime);
        rb.MovePosition(nextPosition);
    }
    // NEW — hurts the player while touching them
    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerHealth>().TakeDamage(damage);
        }
    }
    void OnDrawGizmosSelected()
    {
        // Draw detection range in yellow
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        // New: Draw chase retention range in red
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseStopRange);
    }
}
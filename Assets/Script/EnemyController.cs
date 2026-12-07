using UnityEngine;
public class EnemyController : MonoBehaviour
{
    [SerializeField] private Vector3 rotationSpeed = new Vector3(100f, 200f, 35f);
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float patrolSpeed = 2f;
    private Transform currentTarget;
    void Start()
    {
        currentTarget = pointA;
        Debug.Log("EnemyController is running!");
    }
    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
        Patrol();
    }
    void Patrol()
    {
        if (pointA == null || pointB == null) return;
        transform.position = Vector3.MoveTowards(transform.position, currentTarget.position, patrolSpeed * Time.deltaTime);
        if (Vector3.Distance(transform.position, currentTarget.position) < 0.1f)
        {
            currentTarget = (currentTarget == pointA) ? pointB : pointA;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddScore();
            Destroy(gameObject);
        }
    }
}
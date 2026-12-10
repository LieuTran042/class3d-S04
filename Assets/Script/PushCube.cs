using UnityEngine;
 
public class PushCube : MonoBehaviour
{
    [SerializeField] private float pushStrength = 5f;
    private Rigidbody rb;
    private bool shouldPush = false;
 
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
 
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            shouldPush = true;
        }
    }
 
    void FixedUpdate()
    {
        if (shouldPush)
        {
            Vector3 direction = new Vector3(1f, 1f, 0f).normalized;
            rb.AddForce(direction * pushStrength, ForceMode.Impulse);
            shouldPush = false;
        }
    }
}
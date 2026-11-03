using UnityEngine;

public class BenchTarget : MonoBehaviour
{
    public float speed = 0.15f;
    public int contacts, gates;
    Rigidbody body;
    void Awake() { body = GetComponent<Rigidbody>(); }
    void FixedUpdate()
    {
        float direction = Input.GetAxisRaw("Horizontal");
        if (direction != 0) Drive(direction);
    }
    public void Drive(float direction)
    {
        var velocity = body.linearVelocity;
        velocity.x = Mathf.Clamp(direction, -1, 1) * speed;
        body.linearVelocity = velocity;
    }
    void OnCollisionEnter(Collision collision)
    {
        contacts++;
        Debug.Log("Target contact: " + collision.gameObject.name);
    }
    void OnTriggerEnter(Collider zone)
    {
        gates++;
        Debug.Log("Target crossed: " + zone.name);
    }
}

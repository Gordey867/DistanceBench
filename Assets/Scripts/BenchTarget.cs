using UnityEngine;

public class BenchTarget : MonoBehaviour
{
    public float speed = 0.35f;
    public int contacts, gates;
    public float drivenAxis { get; set; }
    Rigidbody body;
    void Awake() { body = GetComponent<Rigidbody>(); }
    void FixedUpdate()
    {
        float direction = Mathf.Clamp(Input.GetAxisRaw("Horizontal")+drivenAxis,-1,1);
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

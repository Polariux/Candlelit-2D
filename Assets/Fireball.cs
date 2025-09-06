using UnityEngine;

public class Fireball : HazardObstacle
{
    Rigidbody2D body;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = Quaternion.LookRotation(Vector3.forward, -body.linearVelocity);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Boss") && !collision.CompareTag("Hazard") && !collision.CompareTag("Goal"))
        {
            Destroy(gameObject);
        }
    }
}

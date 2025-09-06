using System.Threading;
using UnityEngine;

public class Waterdrop : HazardObstacle
{
    Animator WaterdropAnimator;
    Rigidbody2D body;
    Collider2D hitbox;
    float spawn_time = 0.3f, death_time = 0.6f;
    bool falling = false, dying = false;
    AudioHandler audioHandler;
    void Start()
    {
        audioHandler = FindAnyObjectByType<AudioHandler>();
        WaterdropAnimator = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
        hitbox = GetComponent<Collider2D>();
        body.gravityScale = 0f;
        body.linearVelocity = Vector3.zero;
        hitbox.enabled = false;
    }

    void Update()
    {
        spawn_time -= Time.deltaTime;
        if (spawn_time < 0 && !falling)
        {
            body.gravityScale = 1f;
            hitbox.enabled = true;
            falling = true;
        }
        if (dying)
        {
            death_time -= Time.deltaTime;
        }
        if (death_time < 0)
        {
            Destroy(gameObject);
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        WaterdropAnimator.SetBool("Hit", true);
        audioHandler.PlayDrop();
        body.gravityScale = 0f;
        body.linearVelocity = Vector3.zero;
        hitbox.enabled = false;
        dying = true;
    }
}

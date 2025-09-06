using UnityEngine;

public class FlameInteraction : MonoBehaviour
{
    public float damage = 1f;
    [SerializeField] GameObject player;
    float invincibilityTimer = 0f, damage_tick = 0f, taking_damage = 0f;
    Collider2D dealing_damage = null;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (taking_damage > 0f)
        {
            invincibilityTimer -= Time.deltaTime;
            if (invincibilityTimer < 0f)
            {
                player.GetComponent<PlayerMovement>().TakeDamage(taking_damage);
                invincibilityTimer = 0.1f;
            }
        }
        else
        {
            invincibilityTimer = 0f;
        }
        if (dealing_damage)
        {
            damage_tick -= Time.deltaTime;
            if (damage_tick < 0f)
            {
                dealing_damage.gameObject.GetComponent<Burnable>().TakeDamage(damage);
                damage_tick = 0.1f;
            }
        }
        else
        {
            damage_tick = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hazard"))
        {
            player.GetComponent<PlayerMovement>().TakeDamage(collision.GetComponent<HazardObstacle>().damage);
        }
        else if (collision.CompareTag("Burnable"))
        {
            dealing_damage = collision;
        }
        else if (collision.CompareTag("HazardArea"))
        {
            taking_damage = collision.GetComponent<WaterSurfaceMovement>().damage;
        }
        else if (collision.CompareTag("Boss"))
        {
            taking_damage = 5f;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Burnable"))
        {
            dealing_damage = null;
        }
        else if (collision.CompareTag("HazardArea"))
        {
            taking_damage = 0f;
        }
        else if (collision.CompareTag("Boss"))
        {
            taking_damage = 0f;
        }
    }
}

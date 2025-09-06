using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class boss : MonoBehaviour
{
    [SerializeField] goal exit;
    float attack_inverval = 5f, last_attack;
    [SerializeField] GameObject projectile;
    [SerializeField] Vector2[] fireball_speeds;
    AudioHandler audioHandler;
    bool dead = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(WaitForUnity());
        last_attack = attack_inverval;
    }

    private IEnumerator WaitForUnity()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        audioHandler = FindAnyObjectByType<AudioHandler>();
        audioHandler.PlayAmbience();
    }

    // Update is called once per frame
    void Update()
    {
        last_attack -= Time.deltaTime;
        if (last_attack < 0f && !dead)
        {
            foreach (Vector2 vector in fireball_speeds)
            {
                GameObject fireball = Instantiate(projectile, transform.position + new Vector3(0f, -1f, 0f), Quaternion.identity);
                fireball.GetComponent<Rigidbody2D>().AddForce(vector, ForceMode2D.Impulse);
            }
            audioHandler.PlayBossAttack();
            last_attack = attack_inverval;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("HazardArea"))
        {
            dead = true;
            GetComponent<Collider2D>().enabled = false;
            GetComponent<SpriteRenderer>().enabled = false;
            audioHandler.PlayBossDeath();
            audioHandler.StopPlaying();
            exit.Activate();
        }
    }
}

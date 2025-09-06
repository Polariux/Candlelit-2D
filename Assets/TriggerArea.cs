using UnityEngine;

public class TriggerArea : MonoBehaviour
{
    [SerializeField] bool exitTrigger = false;
    [SerializeField] bool oneShot = false;
    [SerializeField] TriggerObject[] Triggers;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<SpriteRenderer>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (oneShot)
            {
                GetComponent<Collider2D>().enabled = false;
            }
            foreach (TriggerObject trigger in Triggers)
            {
                trigger.Trigger();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (exitTrigger)
            {
                foreach (TriggerObject trigger in Triggers)
                {
                    trigger.Trigger();
                }
            }
        }
    }
}

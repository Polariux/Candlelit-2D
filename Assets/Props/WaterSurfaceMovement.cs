using UnityEngine;
using UnityEngine.UIElements;

public class WaterSurfaceMovement : TriggerObject
{
    public float speed;
    public float damage;
    [SerializeField] bool moving = false, incrementally = false;
    Vector3 target;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (moving)
        {
            if (incrementally)
            {
                transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime);
                //moving = false;
            }
            else
            {
                gameObject.transform.Translate(0, speed * Time.deltaTime, 0);
            }
        }
    }

    public override void Trigger()
    {
        moving = true;
        if (incrementally)
        {
            target = transform.position + new Vector3(0, speed, 0);
        }
    }
}

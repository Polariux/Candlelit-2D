using UnityEngine;
using UnityEngine.UI;

public class FakeWall : TriggerObject
{
    [SerializeField] bool toggle = true;
    SpriteRenderer sprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void Trigger()
    {
        if (toggle)
        {
            sprite.enabled = !sprite.enabled;
        }
        else
        {
            sprite.enabled = false;
        }
    }
}

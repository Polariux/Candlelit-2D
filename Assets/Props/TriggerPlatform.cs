using UnityEngine;

public class TriggerPlatform : TriggerObject
{
    [SerializeField] Sprite triggeredSprite;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public override void Trigger()
    {
        GetComponent<SpriteRenderer>().sprite = triggeredSprite;
        GetComponent<CapsuleCollider2D>().enabled = false;
    }
}

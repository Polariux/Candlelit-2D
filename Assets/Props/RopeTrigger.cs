using NUnit.Framework;
using System;
using System.Collections;
using UnityEngine;

public class RopeTrigger : Burnable
{
    [SerializeField] TriggerObject[] Triggers;
    float half_health;
    [SerializeField] Sprite damagedSprite;
    AudioHandler audioHandler;
    void Start()
    {
        half_health = health / 2;
        StartCoroutine(WaitForUnity());
    }

    private IEnumerator WaitForUnity()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        audioHandler = FindAnyObjectByType<AudioHandler>();
    }

    // Update is called once per frame
    void Update()
    {
        if (health < half_health)
        {
            GetComponent<SpriteRenderer>().sprite = damagedSprite;
        }
    }

    public override void Die()
    {
        foreach (TriggerObject trigger in Triggers)
        {
            trigger.Trigger();
        }
        audioHandler.PlayBurn();
        base.Die();
    }
}

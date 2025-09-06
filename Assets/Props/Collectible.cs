using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Collectible : Burnable
{
    [SerializeField] UIDocument doc;
    bool dying;
    float death_timer = 1;
    AudioHandler audioHandler;

    private void Start()
    {
        StartCoroutine(WaitForUnity());
    }
    
    private IEnumerator WaitForUnity()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        audioHandler = FindAnyObjectByType<AudioHandler>();
    }
    private void Update()
    {
        if (dying)
        {
            death_timer -= Time.deltaTime;
            if (death_timer < 0)
            {
                audioHandler.PlayBurn();
                base.Die();
            }
        }
    }
    public override void Die()
    {
        if (!dying)
        {
            GetComponent<Animator>().SetBool("IsBurning", true);
            doc.GetComponent<HUDnavigation>().collectibleCount += 1;
            dying = true;
        }
    }
}

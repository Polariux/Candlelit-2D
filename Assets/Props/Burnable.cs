using System.Collections;
using UnityEngine;

public class Burnable : MonoBehaviour
{
    [SerializeField] protected float health = 1;
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(float ammount)
    {
        health -= ammount;
        if (health < 0)
        {
            Die();
        }
    }
    
    public virtual void Die()
    {
        Destroy(gameObject);
    }
}

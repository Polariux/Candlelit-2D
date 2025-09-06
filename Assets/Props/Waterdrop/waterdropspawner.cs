using UnityEngine;

public class waterdropspawner : MonoBehaviour
{
    [SerializeField]
    float spawn_frequency;
    [SerializeField]
    GameObject WaterdropPrefab;
    float cooldown;
    void Start()
    {
        GetComponent<SpriteRenderer>().enabled = false;
        cooldown = spawn_frequency;
    }

    void Update()
    {
        cooldown -= Time.deltaTime;
        if (cooldown < 0)
        {
            SpawnWaterdrop();
            cooldown = spawn_frequency;
        }
    }

    void SpawnWaterdrop()
    {
        Instantiate(WaterdropPrefab, transform.position, Quaternion.identity);
    }
}

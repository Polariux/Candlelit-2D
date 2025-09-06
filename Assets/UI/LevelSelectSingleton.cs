using UnityEngine;

public class LevelSelectSingleton : MonoBehaviour
{
    public bool level_select;
    void Start()
    {
        GameObject otherObject = GameObject.FindGameObjectWithTag("LevelSelector");
        if (otherObject != this.gameObject)
        {
            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }

}

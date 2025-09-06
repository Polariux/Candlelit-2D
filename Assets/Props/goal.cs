using System.Threading;
using Unity.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class goal : MonoBehaviour
{
    [SerializeField] bool isActive = true, LevelProgression = true;
    bool transitioning = false;
    float transition_time = 1f;
    TransitionHandler transitions;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transitions = GameObject.FindGameObjectWithTag("TransitionHandler").GetComponent<TransitionHandler>();
    }

    // Update is called once per frame
    void Update()
    {
        if (transitioning)
        {
            transition_time -= Time.deltaTime;
            if (transition_time < 0f)
            {
                LoadNext();
            }
        }
    }

    public void Activate()
    {
        isActive = true;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && isActive)
        {
            transitioning = true;
            transitions.End();
        }
    }

    void LoadNext()
    {
        if (SceneManager.GetActiveScene().buildIndex + 1 >= SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            if (LevelProgression)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }
            else
            {
                SceneManager.LoadScene("MainMenu");
            }
        }
    }
}

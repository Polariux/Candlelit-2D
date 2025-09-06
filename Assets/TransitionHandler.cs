using UnityEngine;
using UnityEngine.UI;

public class TransitionHandler : MonoBehaviour
{
    float speed = 2f, timer = 0f, death_speed = 500f;
    bool ending = false;
    [SerializeField] RectTransform circle;
    Image circleImage;

    private void Start()
    {
        circleImage = GetComponent<Image>();
        circleImage.enabled = true;
        circle = GetComponent<RectTransform>();
        circle.sizeDelta = new Vector2(256f, 256f);
    }
    private void Update()
    {
        if (ending)
        {
            timer += Time.deltaTime;
            if (timer > .03f)
            {
                timer = 0f;
                circle.sizeDelta -= new Vector2(death_speed, death_speed);
            }
        }
        else if (speed < Screen.width)
        {
            timer += Time.deltaTime;
            if (timer > .03f)
            {
                timer = 0f;
                //firstspeed = firstspeed / 5f;
                speed = speed * 1.2f;
                circle.sizeDelta += new Vector2(speed, speed);
            }
        }
    }

    public void Stop()
    {
        if (circle)
        {
            ending = false;
            circle.sizeDelta = new Vector2(Screen.width * 2, Screen.width * 2);
        }
    }

    public void End()
    {
        ending = true;
    }
}

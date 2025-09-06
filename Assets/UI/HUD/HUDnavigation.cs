using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using System.Data.Common;

public class HUDnavigation : MonoBehaviour
{
    VisualElement root, pause_menu, candlerbar, candleholder, flame, options_menu;
    Label collectibles;
    public float remaining_lifetime = 1f, collectibleCount = 0f, animation_timer = 0.1f, SFX_cooldown = 0.5f, music_value, sfx_value;
    int it;
    string collectible_ammount;
    List<string> flame_animation;
    GameObject levelselectreturn;
    AudioHandler audioHandler;
    Slider music_slider, sfx_slider;

    void Start()
    {
        collectible_ammount = GameObject.FindObjectsByType<Collectible>(FindObjectsSortMode.None).Length.ToString();
        flame_animation = new List<string>();
        root = GetComponent<UIDocument>().rootVisualElement;
        music_slider = root.Q<Slider>("MusicSlider");
        sfx_slider = root.Q<Slider>("SFXSlider");
        audioHandler = GameObject.FindGameObjectWithTag("AudioHandler").GetComponent<AudioHandler>();
        music_slider.RegisterValueChangedCallback<float>(MusicChanged);
        sfx_slider.RegisterValueChangedCallback<float>(SFXChanged);
        root.Q<Button>("PauseButton").clicked += () => Pause();
        root.Q<Button>("Resume").clicked += () => Pause();
        root.Q<Button>("Options").clicked += () => Options();
        root.Q<Button>("LevelSelect").clicked += () => LevelSelectQuit();
        root.Q<Button>("Quit").clicked += () => Quit();
        root.Q<Button>("Save").clicked += () => Back();
        root.Q<Button>("Cancel").clicked += () => Cancel();
        pause_menu = root.Q<VisualElement>("PauseMain");
        options_menu = root.Q<VisualElement>("PauseOptions");
        candlerbar = root.Q<VisualElement>("CandleTimer");
        flame = root.Q<VisualElement>("Flame");
        candleholder = root.Q<VisualElement>("CandleHolder");
        collectibles = root.Q<Label>("Count");
        ResetAnimation();
    }


    void Update()
    {
        animation_timer -= Time.unscaledDeltaTime;
        SFX_cooldown -= Time.unscaledDeltaTime;
        if (remaining_lifetime < 0 )
        {
            flame.visible = false;
        }
        candlerbar.style.height = (remaining_lifetime) * 320f;
        candleholder.style.height = ((remaining_lifetime) * 320f)+127f;
        collectibles.text = collectibleCount.ToString() + " out of " + collectible_ammount;
        if (animation_timer < 0)
        {
            flame.ClearClassList();
            ++it;
            if (it > 3)
            {
                it = 0;
            }
            flame.AddToClassList(flame_animation[it]);
            animation_timer = 0.1f;
        }
    }

    public void AnimateSprint()
    {
        flame_animation.Clear();
        flame_animation.Add("sprintflame1");
        flame_animation.Add("sprintflame2");
        flame_animation.Add("sprintflame3");
        flame_animation.Add("sprintflame4");
    }

    public void AnimateCrouch()
    {
        flame_animation.Clear();
        flame_animation.Add("crouchflame1");
        flame_animation.Add("crouchflame2");
        flame_animation.Add("crouchflame3");
        flame_animation.Add("crouchflame4");
    }

    public void ResetAnimation()
    {
        flame_animation.Clear();
        flame_animation.Add("timerflame1");
        flame_animation.Add("timerflame2");
        flame_animation.Add("timerflame3");
        flame_animation.Add("timerflame4");
    }

    private void MusicChanged(ChangeEvent<float> value)
    {
        audioHandler.SetMusicVolume(value.newValue);
    }

    private void SFXChanged(ChangeEvent<float> value)
    {
        audioHandler.SetSFXVolume(value.newValue);
        if (SFX_cooldown < 0f)
        {
            audioHandler.PlayJump();
            SFX_cooldown = 0.5f;
        }
    }

    private void LevelSelectQuit()
    {
        audioHandler.PlayClick();
        levelselectreturn = GameObject.FindGameObjectWithTag("LevelSelector");
        if (levelselectreturn != null)
        {
                levelselectreturn.GetComponent<LevelSelectSingleton>().level_select = true;
        }
        pause_menu.visible = false;
        Time.timeScale = 1f;
        audioHandler.StopPlaying();
        SceneManager.LoadScene("MainMenu");
    }

    private void Quit()
    {
        audioHandler.PlayClick();
        levelselectreturn = GameObject.FindGameObjectWithTag("LevelSelector");
        if (levelselectreturn != null)
        {
            levelselectreturn.GetComponent<LevelSelectSingleton>().level_select = false;
        }
        pause_menu.visible = false;
        Time.timeScale = 1f;
        audioHandler.StopPlaying();
        SceneManager.LoadScene("MainMenu");
    }

    public void Pause() 
    {
        audioHandler.PlayClick();
        pause_menu.visible = !pause_menu.visible;
        Time.timeScale = pause_menu.visible ? 0f : 1f;
    }


    void Options()
    {
        audioHandler.PlayClick();
        music_slider.value = audioHandler.GetMusicVolume();
        sfx_slider.value = audioHandler.GetSFXVolume();
        music_value = music_slider.value;
        sfx_value = sfx_slider.value;
        pause_menu.visible = false;
        options_menu.visible = true;
    }

    void Cancel()
    {
        music_slider.value = music_value;
        sfx_slider.value = sfx_value;
        Back();
    }

    void Back()
    {
        audioHandler.PlayClick();
        options_menu.visible = false;
        pause_menu.visible = true;
    }
}

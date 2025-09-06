using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenu : MonoBehaviour
{
    VisualElement root, level_select, main_menu, options_menu, play_flame, options_flame, quit_flame, playground_flame, credits_flame;
    float timer = 0.5f, SFX_cooldown = 0.5f, music_value, sfx_value;
    bool spriteflip;
    VisualElement[] flame_list;
    String theme1 = "flame", theme2 = "flame2";
    GameObject levelselect_bool;
    AudioHandler audioHandler;
    Slider music_slider, sfx_slider;
    private void Awake()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        level_select = root.Q<VisualElement>("LevelSelect");
        options_menu = root.Q<VisualElement>("OptionsMenu");
        main_menu = root.Q<VisualElement>("MainMenu");
        play_flame = root.Q<VisualElement>("PlayFlame");
        options_flame = root.Q<VisualElement>("OptionsFlame");
        quit_flame = root.Q<VisualElement>("QuitFlame");
        playground_flame = root.Q<VisualElement>("PracticeFlame");
        credits_flame = root.Q<VisualElement>("CreditsFlame");
        music_slider = root.Q<Slider>("MusicSlider");
        sfx_slider = root.Q<Slider>("SFXSlider");
        root.Q<Button>("Play").clicked += () => Play();
        root.Q<Button>("Practice").clicked += () => SceneManager.LoadScene("Playground");
        root.Q<Button>("Options").clicked += () => Options();
        root.Q<Button>("Credits").clicked += () => SceneManager.LoadScene("Credits");
        root.Q<Button>("Quit").clicked += () => Application.Quit();
        root.Q<Button>("LevelBack").clicked += () => Back();
        root.Q<Button>("OptionsSave").clicked += () => Back();
        root.Q<Button>("OptionsCancel").clicked += () => Cancel();
        music_slider.RegisterValueChangedCallback<float>(MusicChanged);
        sfx_slider.RegisterValueChangedCallback<float>(SFXChanged);
        for (int sceneIndex = 2; sceneIndex+1 < SceneManager.sceneCountInBuildSettings; sceneIndex++)
        {
            Button button = new Button();
            string name_text = System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(sceneIndex));
            button.text = name_text;
            button.clicked += () => SceneManager.LoadScene(button.text);
            button.AddToClassList("button");
            level_select.Add(button);
        }
        audioHandler = GameObject.FindGameObjectWithTag("AudioHandler").GetComponent<AudioHandler>();
        levelselect_bool = GameObject.FindGameObjectWithTag("LevelSelector");
        if (levelselect_bool != null)
        {
            if (levelselect_bool.GetComponent<LevelSelectSingleton>().level_select)
            {
                Play();
                levelselect_bool.GetComponent<LevelSelectSingleton>().level_select = false;
            }
        }
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        SFX_cooldown -= Time.deltaTime;
        if (timer < 0)
        {
            //foreach (VisualElement flame in flame_list)
            //{
                //flame.AddToClassList(spriteflip ? theme1 : theme2);
                //flame.RemoveFromClassList(spriteflip ? theme2 : theme1);
            //}
            play_flame.AddToClassList(spriteflip ? theme1 : theme2);
            play_flame.RemoveFromClassList(spriteflip ? theme2 : theme1);
            options_flame.AddToClassList(spriteflip ? theme1 : theme2);
            options_flame.RemoveFromClassList(spriteflip ? theme2 : theme1);
            quit_flame.AddToClassList(spriteflip ? theme1 : theme2);
            quit_flame.RemoveFromClassList(spriteflip ? theme2 : theme1);
            playground_flame.AddToClassList(spriteflip ? theme1 : theme2);
            playground_flame.RemoveFromClassList(spriteflip ? theme2 : theme1);
            credits_flame.AddToClassList(spriteflip ? theme1 : theme2);
            credits_flame.RemoveFromClassList(spriteflip ? theme2 : theme1);
            spriteflip = !spriteflip;
            timer = 0.5f;
        }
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

    void Play()
    {
        audioHandler.PlayClick();
        main_menu.visible = false;
        level_select.visible = true;
    }

    void Options()
    {
        audioHandler.PlayClick();
        music_slider.value = audioHandler.GetMusicVolume();
        sfx_slider.value = audioHandler.GetSFXVolume();
        music_value = music_slider.value;
        sfx_value = sfx_slider.value;
        main_menu.visible = false;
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
        level_select.visible = false;
        options_menu.visible = false;
        main_menu.visible = true;
    }
}

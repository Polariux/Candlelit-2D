using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Audio;

public class AudioHandler : MonoBehaviour
{
    [SerializeField] AudioMixer audioMixer;
    [SerializeField] AudioSource audio_player, music, ambient_player;
    [SerializeField] AudioClip jump, land, match, boss_death, boss_attack, click, burn;
    [SerializeField] AudioClip[] drops, owwies;
    float ow_timer = 0f;
    void Start()
    {
        GameObject[] otherObjects = GameObject.FindGameObjectsWithTag("AudioHandler");
        foreach (GameObject obj in otherObjects)
        {
            if (obj.gameObject != gameObject)
            {
                AudioHandler existing_handler = obj.GetComponent<AudioHandler>();
                if (existing_handler.music.clip != music.clip)
                {
                    existing_handler.music.clip = music.clip;
                    existing_handler.music.Play();
                }
                Destroy(gameObject);
            }
        }
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        ow_timer -= Time.deltaTime;
    }

    public float GetMusicVolume() 
    {
        float vol;
        audioMixer.GetFloat("MusicVolume", out vol);
        return Mathf.Pow(10.0f, vol / 20.0f); 
    }

    public void SetMusicVolume(float value)
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20f);
    }

    public float GetSFXVolume()
    {
        float vol;
        audioMixer.GetFloat("SFXVolume", out vol);
        return Mathf.Pow(10.0f, vol / 20.0f);
    }

    public void SetSFXVolume(float value)
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(value) * 20f);
    }

    public void StopPlaying()
    {
        ambient_player.Stop();
    }

    public void PlayAmbience()
    {
        ambient_player.Play();
    }

    public void PlayJump()
    {
        PlayClip(jump);
    }

    public void PlayMatch()
    {
        PlayClip(match);
    }

    public void PlayHurt()
    {
        if (ow_timer < Time.deltaTime)
        {
            PlayClip(owwies[Random.Range(0, owwies.Length)]);
            ow_timer = 1f;
        }
    }

    public void PlayDrop()
    {
        PlayClip(drops[Random.Range(0, drops.Length)]);
    }

    public void PlayLand()
    {
        PlayClip(land);
    }

    public void PlayBossDeath()
    {
        PlayClip(boss_death);
    }

    public void PlayBossAttack()
    {
        PlayClip(boss_attack);
    }

    public void PlayClick()
    {
        PlayClip(click);
    }

    public void PlayBurn()
    {
        PlayClip(burn);
    }

    void PlayClip(AudioClip clip)
    {
        //audio_player.pitch = Random.Range(lowerpitch, upperpitch) ;
        audio_player.PlayOneShot(clip);
    }

}

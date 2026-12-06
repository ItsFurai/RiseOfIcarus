using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Same as Lab 7 (Exercise 18), plus Play() so any script can play a sound by its file name
public class AudioManager : MonoBehaviour
{
    // static because the whole game has only 1 AudioManager
    public static AudioManager Instance;

    public AudioSource musicSource;   // plays background music
    public AudioSource sfxSource;     // plays sound effects

    public AudioClip levelMusic;      // background music
    public AudioClip bossMusic;       // plays during the Helion fight
    public AudioClip apolloMusic;     // plays during the Apollo fight
    public AudioClip[] sfxClips;      // every sound effect in the game
    public AudioClip[] variousSFX;    // used by PlayRandomSFX

    void Awake()
    {
        // make sure the entire game only has one Audio Manager
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    void Start()
    {
        musicSource.clip = levelMusic;
        musicSource.Play();
    }

    public void PlayMusicSFX(AudioClip clip)
    {
        sfxSource.clip = clip;
        sfxSource.Play();
    }

    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void PlayRandomSFX(params AudioClip[] clips)
    {
        variousSFX = clips;
        int index = Random.Range(0, variousSFX.Length);
        sfxSource.PlayOneShot(variousSFX[index]);
    }

    // true = boss music, false = back to the level music
    public static void BossFight(bool fighting)
    {
        if (Instance == null) return;
        if (fighting) Instance.PlayMusic(Instance.bossMusic);
        else Instance.PlayMusic(Instance.levelMusic);
    }

    // AudioManager.Play("sfx_jump"); finds the clip with that name and plays it.
    // Does nothing if the scene has no AudioManager, so there is no error.
    public static void Play(string clipName)
    {
        if (Instance == null) return;
        foreach (AudioClip clip in Instance.sfxClips)
        {
            if (clip != null && clip.name == clipName) Instance.PlayRandomSFX(clip);
        }
    }
}

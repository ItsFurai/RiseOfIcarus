using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip levelMusic;
    public AudioClip bossMusic;
    public AudioClip apolloMusic;
    public AudioClip[] sfxClips;
    public AudioClip[] variousSFX;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Instance.levelMusic = levelMusic;
            Instance.bossMusic = bossMusic;
            if (Instance.musicSource.clip != levelMusic) Instance.PlayMusic(levelMusic);
            Destroy(gameObject);
        }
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

    public static void BossFight(bool fighting)
    {
        if (Instance == null) return;
        if (fighting) Instance.PlayMusic(Instance.bossMusic);
        else Instance.PlayMusic(Instance.levelMusic);
    }

    public static void Play(string clipName)
    {
        if (Instance == null) return;
        foreach (AudioClip clip in Instance.sfxClips)
        {
            if (clip != null && clip.name == clipName) Instance.PlayRandomSFX(clip);
        }
    }
}

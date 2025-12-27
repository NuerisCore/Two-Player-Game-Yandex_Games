using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundsController : MonoBehaviour
{
    public AudioSource[] audios;
    public static AudioSource[] audioSources;

    public AudioMixer audioMixer;
    public static SoundsController instance;

    public void SetValueOfMusic(float value)
    {
        audioMixer.SetFloat("Music", value);
    }

    public void SetValueOfSound(float value)
    {
        audioMixer.SetFloat("Sound", value);
    }

    private void Awake()
    {
        audioSources = audios;
        instance = this;
    }

    public static void PlaySound(int[] id, bool pitch = false)
    {
        if (!pitch)
        {
            audioSources[id[Random.Range(0, id.Length)]].Play();
        }
        else
        {
            int t = id[Random.Range(0, id.Length)];
            audioSources[t].pitch = 1 + Random.Range(0.05f, -0.05f);
            audioSources[t].Play();
        }
    }
}

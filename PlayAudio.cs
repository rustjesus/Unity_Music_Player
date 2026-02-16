using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayAudio : MonoBehaviour
{
    [SerializeField] private AudioSource[] clip;
    void Start()
    {
        //play on start
        for (int i = 0; i < clip.Length; i++)
        {
            clip[i].Play();
        }
    }
    public void Play(int clipNumber)
    {
        clip[clipNumber].mute = false;
    }
    public void Stop(int clipNumber)
    {
        clip[clipNumber].mute = true;
    }
    public void ChangePitch(float pitch)
    {
        for (int i = 0; i < clip.Length; i++)
        {
            clip[i].pitch = pitch;
        }
    }
 

}

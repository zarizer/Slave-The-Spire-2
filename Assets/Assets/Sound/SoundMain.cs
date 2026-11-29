using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundMain : MonoBehaviour
{
    [SerializeField]
    private GameObject SoundObject;
    public static SoundMain instance;

    void Start()
    {
        
    }

    private void Awake()
    {
        instance = this;
    }


    void Update()
    {
        
    }

    public void PlaySound(string soundName)
    {
        Play(soundName, false);
    }

    public void PlayMusic(string soundName)
    {
        Play(soundName, true);
    }

    private void Play(string soundName, bool isMusic)
    {
        SoundObject sound = Instantiate(SoundObject).GetComponent<SoundObject>();
        sound.Sound = ResoursesDict.SoundSet[soundName];
        sound.loop = isMusic;
        sound.LifeTime = sound.Sound.length;
        sound.Source.volume = isMusic
            ? ProfileManager.profile.music_level
            : ProfileManager.profile.sound_level;
        sound.Play();
    }



    public void Accept() { PlaySound("AcceptSound"); }
    public void Restrict() { PlaySound("RestrictSound"); }

}

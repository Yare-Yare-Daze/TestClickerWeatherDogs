using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public enum AudioSourceType
{
    CoinClick
}

public class AudioManager : MonoBehaviour
{
    [SerializeField] private List<AudioSource> musicSources = new List<AudioSource>();
    [SerializeField] private List<AudioSource> soundSources = new List<AudioSource>();
    
    private List<AudioSource> _audioSources = new List<AudioSource>();

    private bool _needVibration;

    private float _soundVolume;
    private float _musicVolume;

    public float SoundVolume
    {
        get => _soundVolume;
        set
        {
            _soundVolume = value;
            PlayerPrefs.SetFloat(ProjectConsts.PlayerPrefs.SOUND_VOLUME_VALUE, _soundVolume);
            foreach (var soundSource in soundSources)
            {
                soundSource.volume = _soundVolume;
            }
        }
    }

    public float MusicVolume
    {
        get => _musicVolume;
        set
        {
            _musicVolume = value;
            PlayerPrefs.SetFloat(ProjectConsts.PlayerPrefs.MUSIC_VOLUME_VALUE, _musicVolume);
            foreach (var musicSource in musicSources)
            {
                musicSource.volume = _musicVolume;
            }
        }
    }

    private void Awake()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            _audioSources.Add(transform.GetChild(i).GetComponent<AudioSource>());
        }
    }

    private void Start()
    {
        MusicVolume = PlayerPrefs.GetFloat(ProjectConsts.PlayerPrefs.MUSIC_VOLUME_VALUE, 1f);
        SoundVolume = PlayerPrefs.GetFloat(ProjectConsts.PlayerPrefs.SOUND_VOLUME_VALUE, 1f);
    }

    public void PlayJustSound(AudioSourceType audioSourceType)
    {
        var needToPlayAudio = _audioSources[(int)audioSourceType];
        if(needToPlayAudio.isPlaying) return;
        needToPlayAudio.Play();
    }
    
    public void PlayPitchedSound(AudioSourceType audioSourceType, float minPitch = 0.95f, float maxPitch = 1.05f)
    {
        var needToPlayAudio = _audioSources[(int)audioSourceType];
        needToPlayAudio.pitch = Random.Range(minPitch, maxPitch);
        needToPlayAudio.Play();
    }

    public void StopSound(AudioSourceType audioSourceType)
    {
        var needToPlayAudio = _audioSources[(int)audioSourceType];
        if(!needToPlayAudio.isPlaying) return;
        needToPlayAudio.Stop();
    }

    public void PauseSound(AudioSourceType audioSourceType)
    {
        var needToPlayAudio = _audioSources[(int)audioSourceType];
        needToPlayAudio.Pause();
    }

    public bool CheckIfSoundPlaying(AudioSourceType audioSourceType)
    {
        var needToPlayAudio = _audioSources[(int)audioSourceType];
        return needToPlayAudio.isPlaying;
    }
}

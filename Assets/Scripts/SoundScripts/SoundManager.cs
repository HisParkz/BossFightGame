using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace SmallHedge.SoundManager
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundManager : MonoBehaviour
    {
        public AudioMixerGroup sfx_Group;
        public AudioMixerGroup music_Group;
        public static SoundManager instance { get; private set; }
        [SerializeField] private SoundsSO SO;
        [SerializeField] private int amount;

        
        private AudioSource audioSource;

        [SerializeField] private List<AudioSource> audioSource_List;

        private void Awake()
        {
            if (!instance)
            {
                instance = this;
                audioSource = GetComponent<AudioSource>();
            }
            Spawn(amount);
        }

        private void Spawn(int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                AudioSource newSource = gameObject.AddComponent<AudioSource>();
                audioSource_List.Add(newSource);
            }
        }

        public AudioSource GetSource()
        {
            for(int i = 0; i < amount; i++)
            {
                if (!audioSource_List[i].isPlaying)
                {
                    return audioSource_List[i];
                }
            }
            return null;
        }

        public static void PlaySound(SoundType sound, AudioSource source = null, float volume = 1, float pitch = 1)
        {
            pitch = UnityEngine.Random.Range(0.5f, 1.5f);
            SoundList soundList = instance.SO.sounds[(int)sound];
            AudioClip[] clips = soundList.sounds;
            AudioClip randomClip = clips[UnityEngine.Random.Range(0, clips.Length)];

            // If no source is provided, use the global one
            AudioSource activeSource = source != null ? source : instance.GetSource();

            //activeSource.outputAudioMixerGroup = soundList.mixer;
            activeSource.outputAudioMixerGroup = instance.sfx_Group;
            activeSource.clip = randomClip;
            activeSource.volume = volume * soundList.volume;
            activeSource.pitch = pitch;

            // We use .Play() instead of .PlayOneShot() if we want the ability to Stop it later
            activeSource.Play();
        }

        public static void PlaySoundWithoutSoundType(AudioClip sound, AudioSource source = null, float volume = 1, float pitch = 1)
        {
            pitch = UnityEngine.Random.Range(0.5f, 1.5f);

            // If no source is provided, use the global one
            AudioSource activeSource = source != null ? source : instance.GetSource();

            //activeSource.outputAudioMixerGroup = soundList.mixer;
            activeSource.outputAudioMixerGroup = instance.sfx_Group;
            activeSource.clip = sound;
            activeSource.volume = volume;
            activeSource.pitch = pitch;

            // We use .Play() instead of .PlayOneShot() if we want the ability to Stop it later
            activeSource.Play();
        }

        /// <summary>
        /// Stops the sound on the specified source. If no source is provided, stops the global SoundManager source.
        /// </summary>
        public static void StopSound(AudioSource source = null)
        {
            if (source)
            {
                source.Stop();
            }
            else if (instance.audioSource.isPlaying)
            {
                instance.audioSource.Stop();
            }
        }
    }

    [Serializable]
    public struct SoundList
    {
        [HideInInspector] public string name;
        [Range(0, 1)] public float volume;
        public AudioMixerGroup mixer;
        public AudioClip[] sounds;
    }
}
using System;
using UnityEngine;
using UnityEngine.Audio;

namespace SmallHedge.SoundManager
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private SoundsSO SO;
        private static SoundManager instance = null;
        private AudioSource audioSource;

        private void Awake()
        {
            if (!instance)
            {
                instance = this;
                audioSource = GetComponent<AudioSource>();
            }
        }

        public static void PlaySound(SoundType sound, AudioSource source = null, float volume = 1, float pitch = 1)
        {
            SoundList soundList = instance.SO.sounds[(int)sound];
            AudioClip[] clips = soundList.sounds;
            AudioClip randomClip = clips[UnityEngine.Random.Range(0, clips.Length)];

            // If no source is provided, use the global one
            AudioSource activeSource = source != null ? source : instance.audioSource;

            activeSource.outputAudioMixerGroup = soundList.mixer;
            activeSource.clip = randomClip;
            activeSource.volume = volume * soundList.volume;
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
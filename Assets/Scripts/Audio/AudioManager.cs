using CyberStrike.Save;
using CyberStrike.Utility;
using UnityEngine;
using UnityEngine.Audio;

namespace CyberStrike.Audio
{
    /// <summary>
    /// Persistent audio manager: background music + SFX one-shots. Applies
    /// saved volume settings. Wire an <see cref="AudioMixer"/> for real
    /// ducking / groups in the Editor.
    /// </summary>
    public class AudioManager : Singleton<AudioManager>
    {
        [SerializeField] private SoundLibrary library;
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource uiSource;
        [SerializeField] private AudioMixer mixer;

        protected override void Awake()
        {
            base.Awake();
            if (musicSource == null) musicSource = gameObject.AddComponent<AudioSource>();
            if (sfxSource == null)   sfxSource = gameObject.AddComponent<AudioSource>();
            if (uiSource == null)    uiSource = gameObject.AddComponent<AudioSource>();

            musicSource.loop = true;
            musicSource.playOnAwake = false;
            sfxSource.playOnAwake = false;
            uiSource.playOnAwake = false;

            ApplyVolumeSettings();
        }

        public void ApplyVolumeSettings()
        {
            var save = SaveSystem.Current;
            SetMixerLinear("MasterVolume", save.masterVolume);
            SetMixerLinear("MusicVolume",  save.musicVolume);
            SetMixerLinear("SfxVolume",    save.sfxVolume);
        }

        private void SetMixerLinear(string param, float linear)
        {
            if (mixer == null) return;
            float db = linear <= 0.0001f ? -80f : Mathf.Log10(linear) * 20f;
            mixer.SetFloat(param, db);
        }

        public void PlayMusic(AudioClip clip, float volume = 1f)
        {
            if (clip == null) return;
            musicSource.clip = clip;
            musicSource.volume = volume;
            musicSource.Play();
        }

        public void StopMusic() => musicSource.Stop();

        public void PlayOneShot(AudioClip clip, float volume = 1f)
        {
            if (clip == null) return;
            sfxSource.PlayOneShot(clip, volume);
        }

        public void PlayUi(AudioClip clip, float volume = 1f)
        {
            if (clip == null) return;
            uiSource.PlayOneShot(clip, volume);
        }

        public void PlayId(string id)
        {
            if (library == null) return;
            var entry = library.Get(id);
            if (entry == null || entry.clip == null) return;
            float pitch = 1f + Random.Range(-entry.pitchVariance, entry.pitchVariance);
            sfxSource.pitch = pitch;
            sfxSource.PlayOneShot(entry.clip, entry.volume);
            sfxSource.pitch = 1f;
        }
    }
}

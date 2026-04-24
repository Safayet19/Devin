using CyberStrike.Audio;
using CyberStrike.Save;
using UnityEngine;
using UnityEngine.UI;

namespace CyberStrike.UI
{
    public class SettingsUI : MonoBehaviour
    {
        [SerializeField] private Slider masterVolume;
        [SerializeField] private Slider musicVolume;
        [SerializeField] private Slider sfxVolume;
        [SerializeField] private Slider aimSensitivity;
        [SerializeField] private Toggle haptics;

        private void OnEnable()
        {
            var s = SaveSystem.Current;
            if (masterVolume)    masterVolume.value = s.masterVolume;
            if (musicVolume)     musicVolume.value  = s.musicVolume;
            if (sfxVolume)       sfxVolume.value    = s.sfxVolume;
            if (aimSensitivity)  aimSensitivity.value = s.aimSensitivity;
            if (haptics)         haptics.isOn = s.hapticsEnabled;
        }

        public void OnMasterVolume(float v) { SaveSystem.Current.masterVolume = v; Apply(); }
        public void OnMusicVolume(float v)  { SaveSystem.Current.musicVolume  = v; Apply(); }
        public void OnSfxVolume(float v)    { SaveSystem.Current.sfxVolume    = v; Apply(); }
        public void OnSensitivity(float v)  { SaveSystem.Current.aimSensitivity = v; Save(); }
        public void OnHaptics(bool v)       { SaveSystem.Current.hapticsEnabled = v; Save(); }

        private void Apply()
        {
            Save();
            AudioManager.Instance?.ApplyVolumeSettings();
        }

        private void Save() => SaveSystem.Save();
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace CyberStrike.Audio
{
    /// <summary>
    /// ScriptableObject mapping sound IDs to AudioClips. Keeps AudioManager
    /// decoupled from clip references and lets designers swap sounds from
    /// a single asset.
    /// </summary>
    [CreateAssetMenu(menuName = "CyberStrike/Sound Library", fileName = "SoundLibrary")]
    public class SoundLibrary : ScriptableObject
    {
        [System.Serializable]
        public class Entry
        {
            public string id;
            public AudioClip clip;
            [Range(0f, 1f)] public float volume = 1f;
            [Range(-3f, 3f)] public float pitchVariance = 0f;
        }

        public List<Entry> entries = new List<Entry>();

        public Entry Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < entries.Count; i++)
                if (entries[i].id == id) return entries[i];
            return null;
        }
    }
}

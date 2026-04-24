using System.Collections;
using System.Collections.Generic;
using CyberStrike.Save;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Enemies
{
    /// <summary>
    /// Drives survival & campaign enemy waves. Uses a
    /// <see cref="EnemySpawner"/> to place enemies and scales their stats
    /// with each wave.
    /// </summary>
    public class WaveManager : MonoBehaviour
    {
        [System.Serializable]
        public class WaveEntry
        {
            public EnemyData data;
            public GameObject prefab;
            public int count = 5;
        }

        [System.Serializable]
        public class WaveDefinition
        {
            public List<WaveEntry> entries = new List<WaveEntry>();
            public float spawnInterval = 0.6f;
            public float delayBeforeStart = 3f;
        }

        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private List<WaveDefinition> campaignWaves = new List<WaveDefinition>();
        [SerializeField] private bool endlessSurvival = false;
        [SerializeField] private int maxConcurrent = 15;

        private readonly List<EnemyHealth> _alive = new List<EnemyHealth>();
        private int _currentWave;
        private bool _running;

        public int CurrentWave => _currentWave;
        public int AliveCount => _alive.Count;

        public void BeginCampaign()
        {
            if (_running) return;
            endlessSurvival = false;
            StartCoroutine(RunCampaign());
        }

        public void BeginSurvival()
        {
            if (_running) return;
            endlessSurvival = true;
            StartCoroutine(RunSurvival());
        }

        public void Stop()
        {
            StopAllCoroutines();
            _running = false;
        }

        private IEnumerator RunCampaign()
        {
            _running = true;
            for (int i = 0; i < campaignWaves.Count; i++)
            {
                _currentWave = i + 1;
                GameEvents.RaiseWaveStarted(_currentWave);
                yield return RunWave(campaignWaves[i]);
                while (_alive.Count > 0) yield return null;
                GameEvents.RaiseWaveCompleted(_currentWave);
            }
            _running = false;
            GameEvents.RaiseLevelCompleted();
        }

        private IEnumerator RunSurvival()
        {
            _running = true;
            _currentWave = 0;
            while (endlessSurvival)
            {
                _currentWave++;
                GameEvents.RaiseWaveStarted(_currentWave);
                var def = BuildSurvivalWave(_currentWave);
                yield return RunWave(def);
                while (_alive.Count > 0) yield return null;
                GameEvents.RaiseWaveCompleted(_currentWave);
                PlayerProgress.RecordSurvivalWave(_currentWave);
            }
            _running = false;
        }

        private WaveDefinition BuildSurvivalWave(int wave)
        {
            // Naive generator: reuse the highest-defined campaign wave and
            // scale counts up with the wave number.
            var template = campaignWaves.Count > 0
                ? campaignWaves[Mathf.Min(wave - 1, campaignWaves.Count - 1)]
                : new WaveDefinition();

            var def = new WaveDefinition
            {
                spawnInterval = Mathf.Max(0.2f, template.spawnInterval - 0.01f * wave),
                delayBeforeStart = 2f,
            };
            foreach (var e in template.entries)
            {
                def.entries.Add(new WaveEntry
                {
                    data = e.data,
                    prefab = e.prefab,
                    count = e.count + wave / 2,
                });
            }
            return def;
        }

        private IEnumerator RunWave(WaveDefinition def)
        {
            yield return new WaitForSeconds(def.delayBeforeStart);

            foreach (var entry in def.entries)
            {
                if (entry.prefab == null || entry.data == null) continue;
                for (int n = 0; n < entry.count; n++)
                {
                    while (_alive.Count >= maxConcurrent) yield return null;

                    float hMul = 1f + entry.data.healthScalePerWave * (_currentWave - 1);
                    float dMul = 1f + entry.data.damageScalePerWave * (_currentWave - 1);

                    var go = spawner != null ? spawner.Spawn(entry.prefab, entry.data, hMul, dMul) : null;
                    if (go != null)
                    {
                        var h = go.GetComponent<EnemyHealth>();
                        if (h != null)
                        {
                            _alive.Add(h);
                            h.OnDied += HandleEnemyDied;
                        }
                    }
                    yield return new WaitForSeconds(def.spawnInterval);
                }
            }
        }

        private void HandleEnemyDied(EnemyHealth h)
        {
            h.OnDied -= HandleEnemyDied;
            _alive.Remove(h);
        }
    }
}

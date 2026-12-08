using System.Collections;
using System.Collections.Generic;
using ItsCatTime.Data;
using ItsCatTime.Enemies;
using UnityEngine;

namespace ItsCatTime.Core
{
    public class WaveSpawner : MonoBehaviour
    {
        [SerializeField] WaveSet waveSet;
        [SerializeField] PathRoute path;
        [SerializeField] EnemyDefinition kidDefinition;
        [SerializeField] Transform enemyRoot;

        int _started;
        bool _active;

        public int WavesStarted => _started;
        public int TotalWaves => waveSet != null ? waveSet.waves.Length : 0;
        public bool WaveActive => _active;
        public bool HasMoreWaves => _started < TotalWaves;
        public bool CanStartWave => !_active && HasMoreWaves;

        public void Configure(WaveSet set, PathRoute route, EnemyDefinition kid, Transform root)
        {
            waveSet = set;
            path = route;
            kidDefinition = kid;
            enemyRoot = root;
        }

        public float HpMultiplier(int waveNumber) => 1f + 0.11f * (waveNumber - 1) + 0.004f * (waveNumber - 1) * (waveNumber - 1);

        public void StartNextWave()
        {
            if (!CanStartWave) return;
            _started++;
            var data = waveSet.waves[_started - 1];
            StartCoroutine(RunWave(_started, data));
            GameEvents.WaveStarted?.Invoke(_started, TotalWaves);
            foreach (var e in data.entries)
            {
                if (e.enemy != null && e.enemy.isBoss)
                {
                    GameEvents.BossIncoming?.Invoke(e.enemy);
                    break;
                }
            }
        }

        public List<(EnemyDefinition def, int count)> Preview(int waveNumber)
        {
            var list = new List<(EnemyDefinition, int)>();
            if (waveSet == null || waveNumber < 1 || waveNumber > waveSet.waves.Length) return list;
            var counts = new Dictionary<EnemyDefinition, int>();
            foreach (var e in waveSet.waves[waveNumber - 1].entries)
            {
                if (e.enemy == null) continue;
                counts.TryGetValue(e.enemy, out int c);
                counts[e.enemy] = c + e.count;
            }
            foreach (var kv in counts) list.Add((kv.Key, kv.Value));
            return list;
        }

        IEnumerator RunWave(int number, WaveData data)
        {
            _active = true;
            float hpMul = HpMultiplier(number);
            var routines = new List<Coroutine>();
            int running = 0;
            if (data.entries != null)
            {
                foreach (var entry in data.entries)
                {
                    running++;
                    routines.Add(StartCoroutine(RunEntry(entry, hpMul, () => running--)));
                }
            }

            while (running > 0) yield return null;
            while (Enemy.AllEnemies.Count > 0) yield return null;

            _active = false;
            GameManager.Instance?.OnWaveCleared(number, TotalWaves);
        }

        IEnumerator RunEntry(WaveEntry entry, float hpMul, System.Action done)
        {
            if (entry.startDelay > 0f) yield return new WaitForSeconds(entry.startDelay);
            for (int i = 0; i < entry.count; i++)
            {
                Spawn(entry.enemy, hpMul, 0f);
                if (i < entry.count - 1 && entry.interval > 0f) yield return new WaitForSeconds(entry.interval);
            }
            done();
        }

        Enemy Spawn(EnemyDefinition def, float hpMul, float progress)
        {
            if (def == null || path == null) return null;
            var go = new GameObject(def.displayName);
            go.transform.SetParent(enemyRoot != null ? enemyRoot : transform, false);
            var e = go.AddComponent<Enemy>();
            e.Initialize(def, path, hpMul, progress);
            return e;
        }

        public void SpawnKids(int count, float progress)
        {
            float hpMul = HpMultiplier(Mathf.Max(1, _started));
            for (int i = 0; i < count; i++)
                Spawn(kidDefinition, hpMul, Mathf.Max(0f, progress - i * 0.6f));
        }
    }
}
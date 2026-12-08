using ItsCatTime.Audio;
using ItsCatTime.Data;
using ItsCatTime.Enemies;
using ItsCatTime.Towers;
using ItsCatTime.Visuals;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ItsCatTime.Core
{
    public enum GameState { MainMenu, Playing, Paused, Won, Lost }

    [DefaultExecutionOrder(-500)]
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        static bool _autoStartNextLoad;

        [SerializeField] int startingLives = 20;
        [SerializeField] TowerDefinition[] roster;

        public TowerDefinition[] Roster => roster;
        public GameState State { get; private set; } = GameState.MainMenu;
        public float Speed { get; private set; } = 1f;
        public int Lives { get; private set; }
        public int StartingLives => startingLives;
        public int Kills { get; private set; }
        public int CatsPlaced { get; private set; }
        public Economy Economy { get; private set; }
        public WaveSpawner Spawner { get; private set; }

        public void SetRoster(TowerDefinition[] defs) => roster = defs;

        void Awake()
        {
            Instance = this;
            GameEvents.Clear();
            Time.timeScale = 1f;
            Lives = startingLives;
            Economy = GetComponent<Economy>();
            Spawner = GetComponent<WaveSpawner>();
            if (GetComponent<AudioDirector>() == null)
                gameObject.AddComponent<AudioDirector>();
            AudioDirector.EnsureListener();
            QualitySettings.shadowDistance = 70f;
            QualitySettings.antiAliasing = 4;
        }

        void Start()
        {
            GameEvents.LivesChanged?.Invoke(Lives);
            if (_autoStartNextLoad)
            {
                _autoStartNextLoad = false;
                BeginGame();
            }
            else
            {
                SetState(GameState.MainMenu);
            }
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void SetState(GameState s)
        {
            State = s;
            GameEvents.StateChanged?.Invoke(s);
        }

        public void BeginGame()
        {
            Time.timeScale = Speed;
            SetState(GameState.Playing);
        }

        public void SetPaused(bool paused)
        {
            if (paused && State == GameState.Playing)
            {
                Time.timeScale = 0f;
                SetState(GameState.Paused);
            }
            else if (!paused && State == GameState.Paused)
            {
                Time.timeScale = Speed;
                SetState(GameState.Playing);
            }
        }

        public void CycleSpeed()
        {
            Speed = Speed < 1.5f ? 2f : (Speed < 2.5f ? 3f : 1f);
            if (State == GameState.Playing) Time.timeScale = Speed;
            GameEvents.SpeedChanged?.Invoke(Speed);
        }

        public void RequestStartWave()
        {
            if (State != GameState.Playing || Spawner == null) return;
            Spawner.StartNextWave();
        }

        public float RewardMultiplier()
        {
            float bonus = 0f;
            foreach (var t in Tower.AllTowers)
                if (t != null && t.Definition.kind == TowerKind.Duchess)
                    bonus += 0.1f + t.Tier * 0.05f;
            return 1f + Mathf.Min(bonus, 0.75f);
        }

        public void OnEnemyKilled(Enemy enemy)
        {
            int reward = Mathf.RoundToInt(enemy.Definition.rewardPoints * RewardMultiplier());
            Kills++;
            Economy.AddPoints(reward);
            GameEvents.EnemyKilled?.Invoke(enemy, reward);
            if (enemy.Definition.spawnKidsOnDeath > 0)
                Spawner.SpawnKids(enemy.Definition.spawnKidsOnDeath, enemy.Progress);
        }

        public void OnEnemyReachedBase(Enemy enemy)
        {
            if (State == GameState.Won || State == GameState.Lost) return;
            Lives = Mathf.Max(0, Lives - enemy.Definition.baseDamage);
            GameEvents.LivesChanged?.Invoke(Lives);
            GameEvents.EnemyLeaked?.Invoke(enemy);
            CameraRig.Shake(0.25f, 0.3f);
            if (Lives <= 0) EndGame(false);
        }

        public void OnWaveCleared(int wave, int total)
        {
            if (State == GameState.Lost) return;
            int bonus = 25 + wave * 5;
            Economy.AddPoints(bonus);
            GameEvents.WaveCleared?.Invoke(wave, bonus);
            if (wave >= total) EndGame(true);
        }

        void EndGame(bool won)
        {
            SetState(won ? GameState.Won : GameState.Lost);
            Time.timeScale = won ? 1f : 0.25f;
            foreach (var t in Tower.AllTowers)
                if (t != null && won) t.Rig.Celebrate();
        }

        public Tower TryPlaceTower(BuildPad pad, TowerDefinition def)
        {
            if (pad == null || def == null || pad.Occupied) return null;
            if (!Economy.TrySpend(def.placeCost))
            {
                GameEvents.Notice?.Invoke("Not enough points");
                return null;
            }

            var go = new GameObject(def.displayName);
            var tower = go.AddComponent<Tower>();
            tower.Initialize(def, pad);
            pad.Assign(tower);
            CatsPlaced++;
            Fx.PlaceDust(pad.transform.position);
            GameEvents.TowerPlaced?.Invoke(tower);
            return tower;
        }

        public bool TryUpgradeTower(Tower tower)
        {
            if (tower == null || tower.IsMaxTier) return false;
            if (!Economy.TrySpend(tower.UpgradeCost))
            {
                GameEvents.Notice?.Invoke("Not enough points");
                return false;
            }
            tower.ApplyUpgrade();
            GameEvents.TowerUpgraded?.Invoke(tower);
            return true;
        }

        public void SellTower(Tower tower)
        {
            if (tower == null) return;
            int refund = tower.SellValue;
            Economy.AddPoints(refund);
            tower.Pad.Assign(null);
            Fx.Poof(tower.transform.position);
            GameEvents.TowerSold?.Invoke(tower, refund);
            Destroy(tower.gameObject);
        }

        public void Restart()
        {
            _autoStartNextLoad = true;
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void ReturnToMenu()
        {
            _autoStartNextLoad = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
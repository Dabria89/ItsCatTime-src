using System.Collections.Generic;
using ItsCatTime.Core;
using ItsCatTime.Data;
using ItsCatTime.Enemies;
using ItsCatTime.Towers;
using UnityEngine;

namespace ItsCatTime.Audio
{
    public enum SfxId
    {
        UiClick,
        Place,
        Upgrade,
        Sell,
        Kill,
        Leak,
        WaveStart,
        Boss,
        WaveClear,
        Notice,
        Win,
        Lose,
    }

    [DefaultExecutionOrder(-480)]
    public class AudioDirector : MonoBehaviour
    {
        public static AudioDirector Instance { get; private set; }

        const int PoolSize = 12;
        const float MusicCap = 0.18f;
        const float EffectsCap = 0.55f;
        const float MinRepeat = 0.06f;
        const string PrefMusic = "ict.music";
        const string PrefEffects = "ict.effects";

        public static float MusicLevel { get; private set; }
        public static float EffectsLevel { get; private set; }

        static readonly Dictionary<string, float> LastPlay = new Dictionary<string, float>();

        AudioSource[] _pool;
        int _poolIdx;
        AudioSource _music;
        GameState _musicState;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            MusicLevel = PlayerPrefs.GetFloat(PrefMusic, 0.28f);
            EffectsLevel = PlayerPrefs.GetFloat(PrefEffects, 0.42f);
            BuildPool();
            EnsureListener();
        }

        public static void SetMusicLevel(float value)
        {
            MusicLevel = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(PrefMusic, MusicLevel);
            if (Instance != null && Instance._music != null)
                Instance._music.volume = MusicGain;
        }

        public static void SetEffectsLevel(float value)
        {
            EffectsLevel = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(PrefEffects, EffectsLevel);
        }

        static float MusicGain => MusicLevel * MusicCap;
        static float EffectsGain => EffectsLevel * EffectsCap;

        void OnEnable()
        {
            GameEvents.StateChanged += OnState;
            GameEvents.TowerPlaced += OnPlaced;
            GameEvents.TowerUpgraded += OnUpgraded;
            GameEvents.TowerSold += OnSold;
            GameEvents.EnemyKilled += OnKill;
            GameEvents.EnemyLeaked += OnLeak;
            GameEvents.WaveStarted += OnWaveStart;
            GameEvents.WaveCleared += OnWaveClear;
            GameEvents.BossIncoming += OnBoss;
            GameEvents.Notice += OnNotice;
        }

        void OnDisable()
        {
            GameEvents.StateChanged -= OnState;
            GameEvents.TowerPlaced -= OnPlaced;
            GameEvents.TowerUpgraded -= OnUpgraded;
            GameEvents.TowerSold -= OnSold;
            GameEvents.EnemyKilled -= OnKill;
            GameEvents.EnemyLeaked -= OnLeak;
            GameEvents.WaveStarted -= OnWaveStart;
            GameEvents.WaveCleared -= OnWaveClear;
            GameEvents.BossIncoming -= OnBoss;
            GameEvents.Notice -= OnNotice;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Start()
        {
            EnsureListener();
            var gm = GameManager.Instance;
            if (gm != null) OnState(gm.State);
            else PlayMenuBgm();
        }

        void BuildPool()
        {
            _pool = new AudioSource[PoolSize];
            for (int i = 0; i < PoolSize; i++)
            {
                var child = new GameObject($"Sfx_{i}");
                child.transform.SetParent(transform, false);
                var src = child.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.spatialBlend = 1f;
                src.minDistance = 2f;
                src.maxDistance = 28f;
                src.rolloffMode = AudioRolloffMode.Linear;
                _pool[i] = src;
            }

            var musicGo = new GameObject("Music");
            musicGo.transform.SetParent(transform, false);
            _music = musicGo.AddComponent<AudioSource>();
            _music.playOnAwake = false;
            _music.loop = true;
            _music.spatialBlend = 0f;
            _music.volume = MusicGain;
        }

        public static void EnsureListener()
        {
            if (Object.FindAnyObjectByType<AudioListener>() != null) return;
            var cam = Camera.main;
            if (cam != null)
            {
                if (cam.GetComponent<AudioListener>() == null)
                    cam.gameObject.AddComponent<AudioListener>();
                return;
            }
            var go = new GameObject("AudioListener");
            go.AddComponent<AudioListener>();
        }

        public void PlayTowerAttack(TowerKind kind, Vector3 worldPos)
        {
            var clip = Load("atk_" + AttackKey(kind));
            // Camera sits ~30m above the map, so 3D rolloff mutes shots. Keep attacks 2D.
            Play2D("atk_" + kind, clip, AttackGain(kind));
        }

        public void PlayUi(SfxId id) => Play2D("sfx_" + id, Load(SfxKey(id)), 0.9f);

        static string AttackKey(TowerKind kind)
        {
            switch (kind)
            {
                case TowerKind.Whisker: return "whisker";
                case TowerKind.Yarnie: return "yarnie";
                case TowerKind.FrostMochi: return "frost";
                case TowerKind.BoomBoom: return "boom";
                case TowerKind.Sparky: return "sparky";
                case TowerKind.Nyx: return "nyx";
                case TowerKind.Duchess: return "duchess";
                default: return "whisker";
            }
        }

        static float AttackGain(TowerKind kind)
        {
            switch (kind)
            {
                case TowerKind.BoomBoom: return 0.95f;
                case TowerKind.Nyx: return 0.7f;
                case TowerKind.FrostMochi: return 0.65f;
                case TowerKind.Duchess: return 0.55f;
                default: return 0.8f;
            }
        }

        static string SfxKey(SfxId id)
        {
            switch (id)
            {
                case SfxId.UiClick: return "sfx_click";
                case SfxId.Place: return "sfx_place";
                case SfxId.Upgrade: return "sfx_upgrade";
                case SfxId.Sell: return "sfx_sell";
                case SfxId.Kill: return "sfx_kill";
                case SfxId.Leak: return "sfx_leak";
                case SfxId.WaveStart: return "sfx_wave";
                case SfxId.Boss: return "sfx_boss";
                case SfxId.WaveClear: return "sfx_clear";
                case SfxId.Notice: return "sfx_notice";
                case SfxId.Win: return "sfx_win";
                case SfxId.Lose: return "sfx_lose";
                default: return "sfx_click";
            }
        }

        static AudioClip Load(string name)
        {
            var clip = Resources.Load<AudioClip>("Audio/" + name);
            if (clip == null) Debug.LogWarning("[Audio] Missing clip Audio/" + name);
            return clip;
        }

        void Play2D(string key, AudioClip clip, float scale)
        {
            if (clip == null || !CanPlay(key)) return;
            var src = NextSource();
            src.spatialBlend = 0f;
            src.transform.position = Vector3.zero;
            src.volume = EffectsGain * scale;
            src.pitch = Random.Range(0.98f, 1.02f);
            src.clip = clip;
            src.Play();
        }

        void Play3D(string key, AudioClip clip, Vector3 pos, float scale)
        {
            if (clip == null || !CanPlay(key)) return;
            var src = NextSource();
            src.spatialBlend = 1f;
            src.transform.position = pos;
            src.volume = EffectsGain * scale;
            src.pitch = Random.Range(0.97f, 1.03f);
            src.clip = clip;
            src.Play();
        }

        bool CanPlay(string key)
        {
            float t = Time.unscaledTime;
            if (LastPlay.TryGetValue(key, out float last) && t - last < MinRepeat)
                return false;
            LastPlay[key] = t;
            return true;
        }

        AudioSource NextSource()
        {
            var src = _pool[_poolIdx];
            _poolIdx = (_poolIdx + 1) % PoolSize;
            return src;
        }

        void OnState(GameState state)
        {
            if (state == GameState.MainMenu) PlayMenuBgm();
            else if (state == GameState.Playing || state == GameState.Paused) PlayGameplayBgm();
            else if (state == GameState.Won) Play2D("win", Load(SfxKey(SfxId.Win)), 1f);
            else if (state == GameState.Lost) Play2D("lose", Load(SfxKey(SfxId.Lose)), 1f);
        }

        void PlayMenuBgm()
        {
            if (_musicState == GameState.MainMenu && _music.isPlaying) return;
            _musicState = GameState.MainMenu;
            SetMusic(Load("bgm_menu"));
        }

        void PlayGameplayBgm()
        {
            if (_musicState == GameState.Playing && _music.isPlaying) return;
            _musicState = GameState.Playing;
            SetMusic(Load("bgm_play"));
        }

        void SetMusic(AudioClip clip)
        {
            if (clip == null || (_music.clip == clip && _music.isPlaying)) return;
            _music.clip = clip;
            _music.volume = MusicGain;
            _music.Play();
        }

        void OnPlaced(Tower tower) => Play2D("place", Load(SfxKey(SfxId.Place)), 1f);
        void OnUpgraded(Tower tower) => Play2D("upgrade", Load(SfxKey(SfxId.Upgrade)), 1f);
        void OnSold(Tower tower, int refund) => Play2D("sell", Load(SfxKey(SfxId.Sell)), 0.85f);
        void OnKill(Enemy enemy, int reward) => Play2D("kill", Load(SfxKey(SfxId.Kill)), 0.55f);
        void OnLeak(Enemy enemy) => Play2D("leak", Load(SfxKey(SfxId.Leak)), 1f);
        void OnWaveStart(int wave, int total) => Play2D("wave", Load(SfxKey(SfxId.WaveStart)), 0.85f);
        void OnWaveClear(int wave, int bonus) => Play2D("waveclear", Load(SfxKey(SfxId.WaveClear)), 0.8f);
        void OnBoss(EnemyDefinition def) => Play2D("boss", Load(SfxKey(SfxId.Boss)), 1f);

        void OnNotice(string msg)
        {
            if (string.IsNullOrEmpty(msg)) return;
            Play2D("notice", Load(SfxKey(SfxId.Notice)), 0.75f);
        }

        public static void UiClick() => Instance?.PlayUi(SfxId.UiClick);
    }
}

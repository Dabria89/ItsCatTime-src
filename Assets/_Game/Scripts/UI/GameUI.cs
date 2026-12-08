using System.Collections.Generic;
using ItsCatTime.Core;
using ItsCatTime.Data;
using ItsCatTime.Enemies;
using ItsCatTime.Towers;
using UnityEngine;
using UnityEngine.UIElements;
using static ItsCatTime.UI.UiBuild;

namespace ItsCatTime.UI
{
    public class GameUI : MonoBehaviour
    {
        [SerializeField] UIDocument document;
        [SerializeField] Font font;
        [SerializeField] Font boldFont;
        [SerializeField] InputController input;
        [SerializeField] Camera worldCamera;

        VisualElement _root;
        VisualElement _fx;
        VisualElement _vignette;
        VisualElement _toast;
        Label _toastKicker;
        Label _toastTitle;
        Label _toastSub;
        VisualElement _notice;
        Label _noticeLabel;
        IVisualElementScheduledItem _toastHide;
        IVisualElementScheduledItem _noticeHide;

        HudView _hud;
        ShopView _shop;
        UpgradeView _upgrade;
        ScreensView _screens;
        bool _built;
        float _refreshTimer;

        readonly Dictionary<TowerKind, Texture2D> _catPortraits = new Dictionary<TowerKind, Texture2D>();
        readonly Dictionary<EnemyKind, Texture2D> _humanPortraits = new Dictionary<EnemyKind, Texture2D>();

        static readonly string[] BoldClasses =
        {
            "title-its", "title-cat", "title-time", "toast-title", "toast-kicker", "modal-title", "wave-value", "stat-value",
            "brand-big", "btn", "send-title", "card-name", "cost-text", "up-name", "tt-name", "result-value", "btn-title", "cast-name",
        };

        public void Bind(UIDocument doc, Font regular, Font bold, InputController controller, Camera cam)
        {
            document = doc;
            font = regular;
            boldFont = bold;
            input = controller;
            worldCamera = cam;
        }

        void Awake()
        {
            GameEvents.StateChanged += OnState;
            GameEvents.PointsChanged += OnPoints;
            GameEvents.LivesChanged += OnLives;
            GameEvents.WaveStarted += OnWaveStarted;
            GameEvents.WaveCleared += OnWaveCleared;
            GameEvents.SpeedChanged += OnSpeed;
            GameEvents.EnemyKilled += OnEnemyKilled;
            GameEvents.EnemyLeaked += OnEnemyLeaked;
            GameEvents.TowerSelected += OnTowerSelected;
            GameEvents.TowerDeselected += OnTowerDeselected;
            GameEvents.TowerUpgraded += OnTowerChanged;
            GameEvents.PlacementChanged += OnPlacement;
            GameEvents.Notice += OnNotice;
            GameEvents.BossIncoming += OnBoss;
        }

        void OnDestroy()
        {
            GameEvents.StateChanged -= OnState;
            GameEvents.PointsChanged -= OnPoints;
            GameEvents.LivesChanged -= OnLives;
            GameEvents.WaveStarted -= OnWaveStarted;
            GameEvents.WaveCleared -= OnWaveCleared;
            GameEvents.SpeedChanged -= OnSpeed;
            GameEvents.EnemyKilled -= OnEnemyKilled;
            GameEvents.EnemyLeaked -= OnEnemyLeaked;
            GameEvents.TowerSelected -= OnTowerSelected;
            GameEvents.TowerDeselected -= OnTowerDeselected;
            GameEvents.TowerUpgraded -= OnTowerChanged;
            GameEvents.PlacementChanged -= OnPlacement;
            GameEvents.Notice -= OnNotice;
            GameEvents.BossIncoming -= OnBoss;
        }

        void Start()
        {
            var gm = GameManager.Instance;
            foreach (var def in gm.Roster)
                if (def != null && !_catPortraits.ContainsKey(def.kind))
                    _catPortraits[def.kind] = PortraitStudio.RenderCat(def);
            foreach (var def in CollectEnemies(gm.Spawner))
                if (!_humanPortraits.ContainsKey(def.kind))
                    _humanPortraits[def.kind] = PortraitStudio.RenderHuman(def);

            Build(gm);
            _built = true;
            OnState(gm.State);
            OnPoints(gm.Economy.Points);
            _hud.SetPoints(gm.Economy.Points, true);
            OnLivesSilent(gm.Lives);
            RefreshWaveInfo();
        }

        static IEnumerable<EnemyDefinition> CollectEnemies(WaveSpawner spawner)
        {
            var seen = new HashSet<EnemyDefinition>();
            for (int w = 1; w <= spawner.TotalWaves; w++)
                foreach (var (def, _) in spawner.Preview(w))
                    if (seen.Add(def)) yield return def;
        }

        void Build(GameManager gm)
        {
            var docRoot = document.rootVisualElement;
            docRoot.pickingMode = PickingMode.Ignore;
            docRoot.style.flexGrow = 1f;
            _root = docRoot.Q<VisualElement>("game-root") ?? docRoot;
            _root.pickingMode = PickingMode.Ignore;
            if (font != null) _root.style.unityFontDefinition = FontDefinition.FromFont(font);

            _vignette = Img(_root, UiTextures.EdgeVignette(new Color(1f, 0.2f, 0.3f, 0.55f)), "layer", "vignette");
            _vignette.pickingMode = PickingMode.Ignore;
            _fx = El(_root, "layer");
            _fx.pickingMode = PickingMode.Ignore;

            _hud = new HudView(_root, _humanPortraits);
            _shop = new ShopView(_root, gm.Roster, _catPortraits, def => input.BeginPlacement(def));
            _upgrade = new UpgradeView(_root, gm.Roster, _catPortraits);

            _toast = El(_root, "toast");
            _toastKicker = Text(_toast, "", "toast-kicker");
            _toastTitle = Text(_toast, "", "toast-title");
            _toastSub = Text(_toast, "", "toast-sub");
            Ignore(_toast);

            _notice = El(_root, "notice");
            _noticeLabel = Text(_notice, "", "notice-label");
            Ignore(_notice);

            _screens = new ScreensView(_root, gm.Roster, _catPortraits);

            if (boldFont != null)
            {
                var bold = new StyleFontDefinition(FontDefinition.FromFont(boldFont));
                foreach (var cls in BoldClasses)
                    _root.Query(className: cls).ForEach(e => e.style.unityFontDefinition = bold);
            }
        }

        void Update()
        {
            if (!_built) return;
            _refreshTimer -= Time.unscaledDeltaTime;
            if (_refreshTimer <= 0f)
            {
                _refreshTimer = 0.25f;
                RefreshWaveInfo();
            }
        }

        void RefreshWaveInfo()
        {
            var gm = GameManager.Instance;
            if (gm == null || _hud == null) return;
            var sp = gm.Spawner;
            _hud.SetWave(sp.WavesStarted, sp.TotalWaves, sp.WaveActive);
            _hud.SetSendState(sp.CanStartWave, sp.WavesStarted + 1, Enemy.AllEnemies.Count, 0);
        }

        void RefreshPreview()
        {
            var sp = GameManager.Instance.Spawner;
            int next = sp.WavesStarted + 1;
            _hud.SetPreview(next, next <= sp.TotalWaves ? sp.Preview(next) : null);
        }

        public bool IsPointerOverUI(Vector2 screenPos)
        {
            var panel = _root?.panel;
            if (panel == null) return false;
            var p = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(screenPos.x, Screen.height - screenPos.y));
            var picked = panel.Pick(p);
            return picked != null && IsInteractive(picked);
        }

        static bool IsInteractive(VisualElement ve)
        {
            for (var e = ve; e != null; e = e.parent)
            {
                if (e.ClassListContains("away")) return false;
                if ((e.ClassListContains("screen") || e.ClassListContains("upgrade")) && !e.ClassListContains("open")) return false;
            }
            return true;
        }

        void OnState(GameState s)
        {
            if (!_built) return;
            bool inGame = s == GameState.Playing || s == GameState.Paused;
            _hud.SetVisible(inGame);
            _shop.SetVisible(s == GameState.Playing);

            if (s == GameState.MainMenu) Open(_screens.Menu);
            else Close(_screens.Menu);

            if (s == GameState.Paused) Open(_screens.Pause);
            else Close(_screens.Pause);

            if (s == GameState.Playing) RefreshPreview();

            if (s == GameState.Won || s == GameState.Lost)
            {
                _upgrade.Close();
                _hud.SetVisible(false);
                bool won = s == GameState.Won;
                ShowToast(won ? "VICTORY" : "THE CAT HOUSE FELL", won ? "Purr-fect!" : "Defeat", won ? "All waves repelled" : "Too many humans got in", won ? "good" : "boss");
                _root.schedule.Execute(() =>
                {
                    var gm = GameManager.Instance;
                    if (gm == null) return;
                    int waves = won ? gm.Spawner.TotalWaves : Mathf.Max(0, gm.Spawner.WavesStarted - 1);
                    _screens.ShowResult(won, waves, gm.Spawner.TotalWaves, gm.Kills, gm.CatsPlaced, gm.Economy.TotalEarned, gm.Lives);
                }).StartingIn(1800);
            }
        }

        void OnPoints(int points)
        {
            if (!_built) return;
            _hud.SetPoints(points);
            _shop.SetPoints(points);
            if (_upgrade.Current != null) _upgrade.Refresh();
        }

        void OnLives(int lives)
        {
            if (!_built) return;
            bool hurt = lives < GameManager.Instance.StartingLives;
            _hud.SetLives(lives, hurt);
        }

        void OnLivesSilent(int lives) => _hud.SetLives(lives, false);

        void OnSpeed(float s)
        {
            if (_built) _hud.SetSpeed(s);
        }

        void OnWaveStarted(int wave, int total)
        {
            if (!_built) return;
            ShowToast($"WAVE {wave} OF {total}", $"Wave {wave}", wave == total ? "Final wave. Hold the line!" : "Here they come!", null);
            RefreshWaveInfo();
            _root.schedule.Execute(RefreshPreview).StartingIn(50);
        }

        void OnBoss(EnemyDefinition boss)
        {
            if (!_built) return;
            _root.schedule.Execute(() => ShowToast("WARNING", "Boss Incoming", boss.displayName, "boss")).StartingIn(1900);
        }

        void OnWaveCleared(int wave, int bonus)
        {
            if (!_built) return;
            if (wave < GameManager.Instance.Spawner.TotalWaves)
                ShowToast("WAVE CLEARED", $"+{bonus}", "Wave bonus points", "good");
            RefreshWaveInfo();
            RefreshPreview();
        }

        void OnEnemyKilled(Enemy e, int reward)
        {
            if (!_built || worldCamera == null) return;
            var pos = RuntimePanelUtils.CameraTransformWorldToPanel(_root.panel, e.transform.position + Vector3.up * 2.7f, worldCamera);
            var label = Text(_fx, $"+{reward}", "float");
            label.pickingMode = PickingMode.Ignore;
            label.style.left = pos.x - 20f;
            label.style.top = pos.y - 20f;
            label.schedule.Execute(() => label.AddToClassList("go")).StartingIn(20);
            label.schedule.Execute(() => label.RemoveFromHierarchy()).StartingIn(1200);
        }

        void OnEnemyLeaked(Enemy e)
        {
            if (!_built) return;
            _vignette.AddToClassList("flash");
            _vignette.schedule.Execute(() => _vignette.RemoveFromClassList("flash")).StartingIn(90);
        }

        void OnTowerSelected(Tower t)
        {
            if (_built) _upgrade.Open(t);
        }

        void OnTowerDeselected()
        {
            if (_built) _upgrade.Close();
        }

        void OnTowerChanged(Tower t)
        {
            if (_built && _upgrade.Current == t) _upgrade.Refresh();
        }

        void OnPlacement(TowerDefinition def)
        {
            if (_built) _shop.SetSelected(def);
        }

        void OnNotice(string message)
        {
            if (!_built) return;
            _noticeLabel.text = message;
            _notice.AddToClassList("open");
            _shop.Shake(input != null ? input.Placement : null);
            _noticeHide?.Pause();
            _noticeHide = _notice.schedule.Execute(() => _notice.RemoveFromClassList("open"));
            _noticeHide.ExecuteLater(1400);
        }

        void ShowToast(string kicker, string title, string sub, string variant)
        {
            _toastKicker.text = kicker;
            _toastTitle.text = title;
            _toastSub.text = sub;
            _toastSub.style.display = string.IsNullOrEmpty(sub) ? DisplayStyle.None : DisplayStyle.Flex;
            _toast.EnableInClassList("boss", variant == "boss");
            _toast.EnableInClassList("good", variant == "good");
            _toast.RemoveFromClassList("open");
            _toast.schedule.Execute(() => _toast.AddToClassList("open")).StartingIn(30);
            _toastHide?.Pause();
            _toastHide = _toast.schedule.Execute(() => _toast.RemoveFromClassList("open"));
            _toastHide.ExecuteLater(2200);
        }
    }
}
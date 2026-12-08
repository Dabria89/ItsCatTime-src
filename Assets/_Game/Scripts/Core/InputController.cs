using ItsCatTime.Data;
using ItsCatTime.Towers;
using ItsCatTime.UI;
using ItsCatTime.Visuals;
using UnityEngine;

namespace ItsCatTime.Core
{
    public class InputController : MonoBehaviour
    {
        [SerializeField] Camera cam;
        [SerializeField] GameUI ui;

        public TowerDefinition Placement { get; private set; }
        public Tower Selected { get; private set; }

        BuildPad[] _pads;
        BuildPad _hoverPad;
        GameObject _ghost;
        RangeIndicator _ghostRange;
        Transform _ghostRoot;

        void Start()
        {
            _pads = FindObjectsByType<BuildPad>();
            _ghostRoot = new GameObject("PlacementGhost").transform;
            _ghostRange = RangeIndicator.Create(_ghostRoot);
            GameEvents.TowerSold += OnTowerSold;
            GameEvents.StateChanged += OnState;
        }

        void OnDestroy()
        {
            GameEvents.TowerSold -= OnTowerSold;
            GameEvents.StateChanged -= OnState;
        }

        void OnState(GameState s)
        {
            if (s != GameState.Playing && s != GameState.Paused)
            {
                CancelPlacement();
                Deselect();
            }
        }

        void OnTowerSold(Tower t, int refund)
        {
            if (Selected == t) Deselect();
        }

        public void BeginPlacement(TowerDefinition def)
        {
            if (def == null || GameManager.Instance.State != GameState.Playing) return;
            if (GameManager.Instance.Economy.Points < def.placeCost)
            {
                GameEvents.Notice?.Invoke("Not enough points");
                return;
            }
            Deselect();
            if (Placement == def)
            {
                CancelPlacement();
                return;
            }
            Placement = def;
            if (_ghost != null) Destroy(_ghost);
            var rig = CatModelBuilder.Build(def.kind, def.accentColor);
            _ghost = rig.gameObject;
            _ghost.transform.SetParent(_ghostRoot, false);
            _ghost.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            _ghost.transform.localScale = Vector3.one * Tower.WorldScale;
            _ghostRoot.gameObject.SetActive(false);
            GameEvents.PlacementChanged?.Invoke(def);
        }

        public void CancelPlacement()
        {
            if (Placement == null && _ghost == null) return;
            Placement = null;
            if (_ghost != null) Destroy(_ghost);
            _ghost = null;
            if (_ghostRoot != null) _ghostRoot.gameObject.SetActive(false);
            if (_pads != null) foreach (var p in _pads) p.SetState(PadState.Idle);
            GameEvents.PlacementChanged?.Invoke(null);
        }

        public void Select(Tower t)
        {
            if (Selected == t) return;
            Deselect();
            Selected = t;
            t.ShowRange(true);
            GameEvents.TowerSelected?.Invoke(t);
        }

        public void Deselect()
        {
            if (Selected == null) return;
            if (Selected != null) Selected.ShowRange(false);
            Selected = null;
            GameEvents.TowerDeselected?.Invoke();
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (Placement != null) CancelPlacement();
                else if (Selected != null) Deselect();
                else if (gm.State == GameState.Playing) gm.SetPaused(true);
                else if (gm.State == GameState.Paused) gm.SetPaused(false);
            }

            if (gm.State != GameState.Playing) return;

            for (int i = 0; i < 7 && i < gm.Roster.Length; i++)
                if (Input.GetKeyDown(KeyCode.Alpha1 + i)) BeginPlacement(gm.Roster[i]);
            if (Input.GetKeyDown(KeyCode.Space)) gm.RequestStartWave();
            if (Input.GetKeyDown(KeyCode.F)) gm.CycleSpeed();
            if (Selected != null && Input.GetKeyDown(KeyCode.U)) gm.TryUpgradeTower(Selected);
            if (Input.GetMouseButtonDown(1))
            {
                CancelPlacement();
                Deselect();
            }

            bool overUi = ui != null && ui.IsPointerOverUI(Input.mousePosition);
            _hoverPad = null;
            Tower hoverTower = null;
            if (!overUi && Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out var hit, 300f))
            {
                hoverTower = hit.collider.GetComponentInParent<Tower>();
                _hoverPad = hit.collider.GetComponent<BuildPad>();
                if (_hoverPad == null && hoverTower != null) _hoverPad = hoverTower.Pad;
            }

            UpdatePlacementVisuals();

            if (!overUi && Input.GetMouseButtonDown(0))
            {
                if (Placement != null)
                {
                    if (_hoverPad != null && !_hoverPad.Occupied)
                    {
                        var placed = gm.TryPlaceTower(_hoverPad, Placement);
                        if (placed != null)
                        {
                            bool keep = Input.GetKey(KeyCode.LeftShift) && gm.Economy.CanAfford(Placement.placeCost);
                            if (!keep) CancelPlacement();
                        }
                    }
                    else if (_hoverPad == null)
                    {
                        CancelPlacement();
                    }
                }
                else if (hoverTower != null)
                {
                    Select(hoverTower);
                }
                else
                {
                    Deselect();
                }
            }
        }

        void UpdatePlacementVisuals()
        {
            if (Placement == null)
            {
                foreach (var p in _pads) p.SetState(PadState.Idle);
                return;
            }

            foreach (var p in _pads)
            {
                if (p == _hoverPad) p.SetState(p.Occupied ? PadState.Blocked : PadState.Hover);
                else p.SetState(p.Occupied ? PadState.Idle : PadState.Available);
            }

            bool show = _hoverPad != null && !_hoverPad.Occupied;
            _ghostRoot.gameObject.SetActive(show);
            if (show)
            {
                _ghostRoot.position = _hoverPad.transform.position + Vector3.up * (0.14f + Mathf.Sin(Time.unscaledTime * 5f) * 0.05f + 0.1f);
                _ghostRange.Show(Placement.tiers[0].range, Placement.accentColor);
            }
        }
    }
}
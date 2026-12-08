using System.Collections.Generic;
using ItsCatTime.Core;
using ItsCatTime.Data;
using ItsCatTime.Towers;
using ItsCatTime.Visuals;
using UnityEngine;
using UnityEngine.UIElements;
using static ItsCatTime.UI.UiBuild;

namespace ItsCatTime.UI
{
    public class UpgradeView
    {
        public VisualElement Root { get; }
        public Tower Current { get; private set; }

        readonly Dictionary<TowerKind, Texture2D> _portraits;
        readonly VisualElement _portrait;
        readonly Label _name;
        readonly Label _role;
        readonly Label _kills;
        readonly VisualElement[] _tiers = new VisualElement[4];
        readonly VisualElement _stats;
        readonly VisualElement _special;
        readonly Label _specialTitle;
        readonly Label _specialDesc;
        readonly Button _upgrade;
        readonly Label _upgradeTitle;
        readonly Label _upgradeCost;
        readonly VisualElement _upgradeCoin;
        readonly Button _sell;
        readonly Label _sellValue;
        readonly float _maxDamage;
        readonly float _maxRange;
        readonly float _maxRate;

        public UpgradeView(VisualElement parent, TowerDefinition[] roster, Dictionary<TowerKind, Texture2D> portraits)
        {
            _portraits = portraits;
            foreach (var d in roster)
            {
                if (d == null) continue;
                foreach (var t in d.tiers)
                {
                    if (d.kind != TowerKind.Duchess) _maxDamage = Mathf.Max(_maxDamage, t.damage);
                    _maxRange = Mathf.Max(_maxRange, t.range);
                    _maxRate = Mathf.Max(_maxRate, t.fireRate);
                }
            }

            Root = El(parent, "panel", "upgrade");
            Root.style.display = DisplayStyle.None;

            var head = El(Root, "up-head");
            _portrait = El(head, "up-portrait");
            var col = El(head);
            _name = Text(col, "", "up-name");
            _role = Text(col, "", "up-role");
            _kills = Text(col, "", "up-kills");
            var close = Btn(Root, "", () => Object.FindAnyObjectByType<InputController>()?.Deselect(), "close-btn");
            Img(close, UiTextures.Close(Color.white), "close-glyph");

            var track = El(Root, "tier-track");
            string[] labels = { "LV 1", "LV 2", "LV 3", "LV 4" };
            for (int i = 0; i < 4; i++)
            {
                _tiers[i] = El(track, "tier-seg");
                Text(_tiers[i], labels[i], "tier-seg-label");
            }

            _stats = El(Root);
            _special = El(Root, "special-box");
            _specialTitle = Text(_special, "", "special-title");
            _specialDesc = Text(_special, "", "special-desc");

            var actions = El(Root, "up-actions");
            _upgrade = Btn(actions, "", OnUpgrade, "btn-upgrade");
            _upgradeTitle = Text(_upgrade, "Upgrade", "btn-title");
            var sub = El(_upgrade, "btn-sub");
            _upgradeCoin = Img(sub, UiTextures.Coin, "cost-icon");
            _upgradeCost = Text(sub, "0", "btn-sub-text");

            _sell = Btn(actions, "", OnSell, "btn-sell");
            Text(_sell, "Sell", "btn-title");
            var sellSub = El(_sell, "btn-sub");
            Img(sellSub, UiTextures.Coin, "cost-icon");
            _sellValue = Text(sellSub, "0", "btn-sub-text");

            Text(Root, "U  upgrade   ·   Esc / right-click  close", "hint");
        }

        void OnUpgrade()
        {
            if (Current == null) return;
            if (GameManager.Instance.TryUpgradeTower(Current)) Pop(Root, "bump", 160);
            Refresh();
        }

        void OnSell()
        {
            if (Current == null) return;
            GameManager.Instance.SellTower(Current);
        }

        public void Open(Tower t)
        {
            Current = t;
            Refresh();
            Open(Root);
        }

        public void Close()
        {
            Current = null;
            UiBuild.Close(Root);
        }

        static void Open(VisualElement e) => UiBuild.Open(e);

        public void Refresh()
        {
            var t = Current;
            if (t == null || t.Definition == null) return;
            var d = t.Definition;
            _portraits.TryGetValue(d.kind, out var tex);
            _portrait.style.backgroundImage = new StyleBackground(tex);
            var accent = d.accentColor;
            _portrait.style.borderTopColor = accent;
            _portrait.style.borderBottomColor = accent;
            _portrait.style.borderLeftColor = accent;
            _portrait.style.borderRightColor = accent;
            _name.text = d.displayName;
            _name.style.color = Color.Lerp(accent, Color.white, 0.3f);
            _role.text = d.role.ToUpperInvariant();
            _kills.text = t.Kills == 1 ? "1 human shooed" : $"{t.Kills} humans shooed";

            for (int i = 0; i < 4; i++)
            {
                var seg = _tiers[i];
                bool filled = i <= t.Tier;
                seg.EnableInClassList("filled", filled);
                seg.EnableInClassList("next", i == t.Tier + 1);
                seg.style.backgroundColor = filled ? CatModelBuilder.TierColor(Mathf.Max(1, i)) : new StyleColor(StyleKeyword.Null);
                if (filled && i == 0) seg.style.backgroundColor = new Color(0.75f, 0.73f, 0.85f);
            }

            var now = t.Stats;
            var next = t.IsMaxTier ? now : d.tiers[t.Tier + 1];
            _stats.Clear();
            if (d.kind != TowerKind.Duchess) StatRow("DAMAGE", now.damage, next.damage, _maxDamage, "0");
            StatRow("RANGE", now.range, next.range, _maxRange, "0.0");
            StatRow(d.kind == TowerKind.Duchess ? "PULSE RATE" : "ATTACK SPEED", now.fireRate, next.fireRate, _maxRate, "0.00");
            if (!string.IsNullOrEmpty(d.extraLabel))
            {
                var row = El(_stats, "stat-row");
                var h = El(row, "stat-row-head");
                Text(h, d.extraLabel.ToUpperInvariant(), "stat-row-label");
                string v = StatFormat.Extra(d, now.extra);
                if (!t.IsMaxTier && !Mathf.Approximately(now.extra, next.extra)) v += $"  →  {StatFormat.Extra(d, next.extra)}";
                var vl = Text(h, v, "stat-row-value");
                if (!t.IsMaxTier && !Mathf.Approximately(now.extra, next.extra)) vl.style.color = UiBuild.Hex("#3EE0A6");
                Bar(row, StatFormat.ExtraNormalized(d, now.extra), StatFormat.ExtraNormalized(d, next.extra));
            }

            _specialTitle.text = t.IsMaxTier ? $"UNLOCKED  ·  {d.specialName.ToUpperInvariant()}" : $"LV 4 UNLOCKS  ·  {d.specialName.ToUpperInvariant()}";
            _specialDesc.text = d.specialDescription;
            _special.EnableInClassList("unlocked", t.IsMaxTier);

            int points = GameManager.Instance != null ? GameManager.Instance.Economy.Points : 0;
            if (t.IsMaxTier)
            {
                _upgrade.AddToClassList("max");
                _upgrade.RemoveFromClassList("cant");
                _upgradeTitle.text = "Max Level";
                _upgradeCost.text = "Purr-fect";
                _upgradeCoin.style.display = DisplayStyle.None;
            }
            else
            {
                _upgrade.RemoveFromClassList("max");
                _upgrade.EnableInClassList("cant", points < t.UpgradeCost);
                _upgradeTitle.text = $"Upgrade to Lv {t.Tier + 2}";
                _upgradeCost.text = t.UpgradeCost.ToString();
                _upgradeCoin.style.display = DisplayStyle.Flex;
            }
            _sellValue.text = t.SellValue.ToString();
        }

        void StatRow(string label, float now, float next, float max, string fmt)
        {
            var row = El(_stats, "stat-row");
            var h = El(row, "stat-row-head");
            Text(h, label, "stat-row-label");
            bool changes = Current != null && !Current.IsMaxTier && !Mathf.Approximately(now, next);
            var value = Text(h, changes ? $"{now.ToString(fmt)}  →  {next.ToString(fmt)}" : now.ToString(fmt), "stat-row-value");
            if (changes) value.style.color = UiBuild.Hex("#3EE0A6");
            Bar(row, max > 0f ? now / max : 0f, max > 0f ? next / max : 0f);
        }

        static void Bar(VisualElement row, float now, float next)
        {
            var bar = El(row, "bar");
            var n = El(bar, "bar-next");
            n.style.width = Length.Percent(Mathf.Clamp01(next) * 100f);
            var f = El(bar, "bar-fill");
            f.style.width = Length.Percent(Mathf.Clamp01(now) * 100f);
        }
    }
}
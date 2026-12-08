using System;
using System.Collections.Generic;
using ItsCatTime.Audio;
using ItsCatTime.Data;
using UnityEngine;
using UnityEngine.UIElements;
using static ItsCatTime.UI.UiBuild;

namespace ItsCatTime.UI
{
    public class ShopView
    {
        public VisualElement Root { get; }

        readonly Dictionary<TowerDefinition, VisualElement> _cards = new Dictionary<TowerDefinition, VisualElement>();
        readonly VisualElement _tooltip;
        readonly Label _ttName;
        readonly Label _ttRole;
        readonly Label _ttDesc;
        readonly VisualElement _ttStats;
        readonly Label _ttSpecialTitle;
        readonly Label _ttSpecialDesc;
        readonly Action<TowerDefinition> _onPick;
        int _points;

        public ShopView(VisualElement parent, TowerDefinition[] roster, Dictionary<TowerKind, Texture2D> portraits, Action<TowerDefinition> onPick)
        {
            _onPick = onPick;
            Root = El(parent, "panel", "dock", "away");

            for (int i = 0; i < roster.Length; i++)
            {
                var def = roster[i];
                if (def == null) continue;
                var card = El(Root, "card");
                var glow = Img(card, UiTextures.RadialGlow, "card-glow");
                glow.style.unityBackgroundImageTintColor = def.accentColor;
                portraits.TryGetValue(def.kind, out var portrait);
                Img(card, portrait, "card-portrait");
                Text(card, (i + 1).ToString(), "card-key");
                var info = El(card, "card-info");
                Text(info, def.displayName, "card-name");
                Text(info, def.role.ToUpperInvariant(), "card-role");
                var cost = El(info, "cost");
                Img(cost, UiTextures.Coin, "cost-icon");
                Text(cost, def.placeCost.ToString(), "cost-text");
                Ignore(glow);
                foreach (var child in card.Children()) Ignore(child);

                card.RegisterCallback<ClickEvent>(_ =>
                {
                    AudioDirector.UiClick();
                    if (_points < def.placeCost) UiBuild.Shake(card);
                    _onPick?.Invoke(def);
                });
                card.RegisterCallback<PointerEnterEvent>(_ => ShowTooltip(def, card));
                card.RegisterCallback<PointerLeaveEvent>(_ => HideTooltip());
                _cards[def] = card;
            }

            _tooltip = El(parent, "panel", "tooltip");
            _tooltip.pickingMode = PickingMode.Ignore;
            var head = El(_tooltip, "row");
            _ttName = Text(head, "", "tt-name");
            _ttRole = Text(head, "", "pill");
            _ttDesc = Text(_tooltip, "", "tt-desc");
            _ttStats = El(_tooltip, "tt-stats");
            var special = El(_tooltip, "tt-special");
            _ttSpecialTitle = Text(special, "", "tt-special-title");
            _ttSpecialDesc = Text(special, "", "tt-special-desc");
            Ignore(_tooltip);
        }

        public void SetVisible(bool on)
        {
            if (on) Root.RemoveFromClassList("away");
            else
            {
                Root.AddToClassList("away");
                HideTooltip();
            }
        }

        public void SetPoints(int points)
        {
            _points = points;
            foreach (var kv in _cards)
            {
                if (points >= kv.Key.placeCost) kv.Value.RemoveFromClassList("locked");
                else kv.Value.AddToClassList("locked");
            }
        }

        public void SetSelected(TowerDefinition def)
        {
            foreach (var kv in _cards)
            {
                if (kv.Key == def) kv.Value.AddToClassList("selected");
                else kv.Value.RemoveFromClassList("selected");
            }
        }

        public void Shake(TowerDefinition def)
        {
            if (def != null && _cards.TryGetValue(def, out var card)) UiBuild.Shake(card);
        }

        void ShowTooltip(TowerDefinition def, VisualElement card)
        {
            var s = def.tiers[0];
            _ttName.text = def.displayName;
            _ttName.style.color = Color.Lerp(def.accentColor, Color.white, 0.25f);
            _ttRole.text = def.role.ToUpperInvariant();
            _ttDesc.text = def.description;
            _ttStats.Clear();
            if (def.kind != TowerKind.Duchess) MiniStat("DAMAGE", s.damage.ToString("0"));
            MiniStat("RANGE", s.range.ToString("0.0"));
            MiniStat(def.kind == TowerKind.Duchess ? "PULSE" : "SPEED", $"{s.fireRate:0.0}/s");
            if (!string.IsNullOrEmpty(def.extraLabel)) MiniStat(def.extraLabel.ToUpperInvariant(), StatFormat.Extra(def, s.extra));
            _ttSpecialTitle.text = $"TIER III  ·  {def.specialName.ToUpperInvariant()}";
            _ttSpecialDesc.text = def.specialDescription;

            var cardBox = card.worldBound;
            var parentBox = _tooltip.parent.worldBound;
            float left = cardBox.center.x - parentBox.x - 180f;
            left = Mathf.Clamp(left, 20f, parentBox.width - 380f);
            _tooltip.style.left = left;
            _tooltip.AddToClassList("open");
        }

        void MiniStat(string label, string value)
        {
            var m = El(_ttStats, "mini-stat");
            Text(m, label, "mini-label");
            Text(m, value, "mini-value");
            Ignore(m);
        }

        void HideTooltip() => _tooltip.RemoveFromClassList("open");
    }

    public static class StatFormat
    {
        public static string Extra(TowerDefinition def, float extra)
        {
            switch (def.kind)
            {
                case TowerKind.FrostMochi: return $"{Mathf.RoundToInt((1f - extra) * 100f)}%";
                case TowerKind.BoomBoom: return $"{extra:0.0}m";
                case TowerKind.Sparky: return $"{Mathf.RoundToInt(extra)}";
                case TowerKind.Duchess: return $"+{Mathf.RoundToInt(extra * 100f)}%";
                default: return extra.ToString("0.#");
            }
        }

        public static float ExtraNormalized(TowerDefinition def, float extra)
        {
            switch (def.kind)
            {
                case TowerKind.FrostMochi: return Mathf.Clamp01((1f - extra) / 0.8f);
                case TowerKind.BoomBoom: return Mathf.Clamp01(extra / 2.2f);
                case TowerKind.Sparky: return Mathf.Clamp01(extra / 7f);
                case TowerKind.Duchess: return Mathf.Clamp01(extra / 0.45f);
                default: return 0f;
            }
        }
    }
}
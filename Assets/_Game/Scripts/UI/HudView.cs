using System.Collections.Generic;
using ItsCatTime.Core;
using ItsCatTime.Data;
using UnityEngine;
using UnityEngine.UIElements;
using static ItsCatTime.UI.UiBuild;

namespace ItsCatTime.UI
{
    public class HudView
    {
        public VisualElement Root { get; }

        readonly Label _points;
        readonly Label _lives;
        readonly VisualElement _pointsStat;
        readonly VisualElement _livesStat;
        readonly Label _waveValue;
        readonly Label _waveTotal;
        readonly VisualElement _progressFill;
        readonly VisualElement _preview;
        readonly Label _previewTitle;
        readonly Button _speed;
        readonly Label _speedText;
        readonly Button _send;
        readonly Label _sendTitle;
        readonly Label _sendSub;
        readonly VisualElement _sendIcon;
        readonly Dictionary<EnemyKind, Texture2D> _faces;

        float _shownPoints;
        int _targetPoints;
        bool _busy;

        public HudView(VisualElement parent, Dictionary<EnemyKind, Texture2D> faces)
        {
            _faces = faces;
            Root = El(parent, "layer", "hud", "away");
            Root.pickingMode = PickingMode.Ignore;

            var topLeft = El(Root, "top-left");
            topLeft.pickingMode = PickingMode.Ignore;
            var brand = El(topLeft, "panel", "brand");
            Img(brand, UiTextures.CatHead(UiBuild.Hex("#FFD166"), UiBuild.Hex("#FF9F43")), "brand-mark");
            var brandText = El(brand);
            Text(brandText, "IT'S", "brand-small");
            var brandRow = El(brandText, "row");
            Text(brandRow, "CAT", "brand-big", "brand-big-accent");
            Text(brandRow, " TIME", "brand-big");

            _pointsStat = El(topLeft, "panel", "stat");
            Img(_pointsStat, UiTextures.Coin, "stat-icon");
            var pCol = El(_pointsStat);
            Text(pCol, "POINTS", "stat-label");
            _points = Text(pCol, "0", "stat-value");

            _livesStat = El(topLeft, "panel", "stat");
            Img(_livesStat, UiTextures.Heart, "stat-icon");
            var lCol = El(_livesStat);
            Text(lCol, "LIVES", "stat-label");
            _lives = Text(lCol, "20", "stat-value");

            var wave = El(Root, "panel", "wave-card");
            var head = El(wave, "wave-head");
            Text(head, "WAVE", "wave-label");
            _waveValue = Text(head, "0", "wave-value");
            _waveTotal = Text(head, "/ 20", "wave-total");
            var progress = El(wave, "progress");
            _progressFill = El(progress, "progress-fill");
            _preview = El(wave, "preview-row");
            _previewTitle = Text(_preview, "NEXT", "preview-title");

            var topRight = El(Root, "top-right");
            topRight.pickingMode = PickingMode.Ignore;
            _speed = Btn(topRight, "", () => GameManager.Instance?.CycleSpeed(), "icon-btn");
            Img(_speed, UiTextures.FastForward(Color.white), "icon-glyph");
            _speedText = Text(_speed, "1x", "icon-text");
            _speed.style.flexDirection = FlexDirection.Column;
            var pause = Btn(topRight, "", () => GameManager.Instance?.SetPaused(true), "icon-btn");
            Img(pause, UiTextures.Pause(Color.white), "icon-glyph");

            _send = Btn(Root, "", () => GameManager.Instance?.RequestStartWave(), "send-wave");
            var iconWrap = El(_send, "send-icon-wrap");
            _sendIcon = Img(iconWrap, UiTextures.Play(UiBuild.Hex("#2B1505")), "send-icon");
            var sendCol = El(_send);
            _sendTitle = Text(sendCol, "Send Wave 1", "send-title");
            _sendSub = Text(sendCol, "SPACE", "send-sub");

            Root.schedule.Execute(TickPoints).Every(16);
            Root.schedule.Execute(PulseSend).Every(1100);
        }

        public void SetVisible(bool on)
        {
            if (on) Root.RemoveFromClassList("away");
            else Root.AddToClassList("away");
        }

        public void SetPoints(int points, bool instant = false)
        {
            if (points > _targetPoints && !instant) Pop(_pointsStat, "bump");
            _targetPoints = points;
            if (instant)
            {
                _shownPoints = points;
                _points.text = points.ToString();
            }
        }

        void TickPoints()
        {
            if (Mathf.Abs(_shownPoints - _targetPoints) < 0.5f)
            {
                _shownPoints = _targetPoints;
            }
            else
            {
                _shownPoints = Mathf.Lerp(_shownPoints, _targetPoints, 0.2f);
            }
            _points.text = Mathf.RoundToInt(_shownPoints).ToString();
        }

        public void SetLives(int lives, bool hurt)
        {
            _lives.text = lives.ToString();
            if (hurt)
            {
                Pop(_livesStat, "hurt", 260);
                Pop(_livesStat, "bump", 160);
            }
        }

        public void SetSpeed(float speed) => _speedText.text = $"{speed:0}x";

        public void SetWave(int started, int total, bool active)
        {
            _waveValue.text = started.ToString();
            _waveTotal.text = $"/ {total}";
            float pct = total > 0 ? (active ? started - 0.5f : started) / total : 0f;
            _progressFill.style.width = Length.Percent(Mathf.Clamp01(pct) * 100f);
        }

        public void SetPreview(int waveNumber, List<(EnemyDefinition def, int count)> list)
        {
            _preview.Clear();
            if (list == null || list.Count == 0)
            {
                Text(_preview, "FINAL WAVE CLEARED", "preview-title");
                return;
            }
            Text(_preview, waveNumber == 1 ? "FIRST" : "NEXT", "preview-title");
            foreach (var (def, count) in list)
            {
                var chip = El(_preview, "preview-chip");
                if (def.isBoss) chip.AddToClassList("boss");
                _faces.TryGetValue(def.kind, out var face);
                Img(chip, face, "preview-face");
                Text(chip, $"x{count}", "preview-count");
                chip.tooltip = def.displayName;
            }
        }

        public void SetSendState(bool canSend, int nextWave, int remaining, int bonus)
        {
            _busy = !canSend;
            if (canSend)
            {
                _send.RemoveFromClassList("busy");
                _sendIcon.style.backgroundImage = new StyleBackground(UiTextures.Play(UiBuild.Hex("#2B1505")));
                _sendTitle.text = $"Send Wave {nextWave}";
                _sendSub.text = "PRESS SPACE";
            }
            else
            {
                _send.AddToClassList("busy");
                _sendIcon.style.backgroundImage = new StyleBackground(UiTextures.Paw(UiBuild.Hex("#FF9F43")));
                _sendTitle.text = "Wave in progress";
                _sendSub.text = remaining > 0 ? $"{remaining} HUMANS ON THE MAP" : "INCOMING...";
            }
        }

        void PulseSend()
        {
            if (_busy || Root.ClassListContains("away")) return;
            Pop(_send, "pulse", 380);
        }
    }
}
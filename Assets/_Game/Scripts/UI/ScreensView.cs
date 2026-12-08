using System;
using System.Collections.Generic;
using ItsCatTime.Audio;
using ItsCatTime.Core;
using ItsCatTime.Data;
using UnityEngine;
using UnityEngine.UIElements;
using static ItsCatTime.UI.UiBuild;

namespace ItsCatTime.UI
{
    public class ScreensView
    {
        public VisualElement Menu { get; }
        public VisualElement HowTo { get; }
        public VisualElement Pause { get; }
        public VisualElement Result { get; }

        readonly Label _resultKicker;
        readonly Label _resultTitle;
        readonly Label _resultSub;
        readonly VisualElement _resultArt;
        readonly VisualElement _resultStats;
        readonly Dictionary<TowerKind, Texture2D> _portraits;

        public ScreensView(VisualElement parent, TowerDefinition[] roster, Dictionary<TowerKind, Texture2D> portraits)
        {
            _portraits = portraits;
            var night = UiBuild.Hex("#0B0C1E");

            Menu = El(parent, "screen");
            var shade = Img(Menu, UiTextures.HorizontalFade(new Color(night.r, night.g, night.b, 0.94f), 0.25f, 0.75f), "layer", "menu-shade");
            var bottom = Img(Menu, UiTextures.VerticalFade(new Color(night.r, night.g, night.b, 0.85f), 0f, 0.4f), "layer", "menu-shade");
            Ignore(shade);
            Ignore(bottom);

            var content = El(Menu, "menu-content");
            Text(content, "IT'S", "title-its");
            var catRow = El(content, "title-cat-row");
            Text(catRow, "CAT", "title-cat");
            Img(catRow, UiTextures.CatHead(UiBuild.Hex("#FFD166"), UiBuild.Hex("#FF9F43")), "title-mark");
            Text(content, "TIME", "title-time");
            Text(content, "Seven black cats. One cozy neighborhood. Zero humans allowed past the cat house.", "tagline");
            var buttons = El(content, "menu-buttons");
            Btn(buttons, "Play", () => GameManager.Instance?.BeginGame(), "btn");
            Btn(buttons, "How to Play", () => Open(HowTo), "btn", "btn-secondary");
            Btn(buttons, "Quit", () => GameManager.Instance?.Quit(), "btn", "btn-ghost");
            VolumeBlock(content);

            var cast = El(Menu, "menu-cast");
            for (int i = 0; i < roster.Length; i++)
            {
                var def = roster[i];
                if (def == null) continue;
                var m = El(cast, "cast-member");
                m.style.transitionDelay = new List<TimeValue> { new TimeValue(0.15f + i * 0.07f), new TimeValue(0.15f + i * 0.07f) };
                portraits.TryGetValue(def.kind, out var tex);
                var p = Img(m, tex, "cast-portrait");
                SetBorder(p, def.accentColor);
                Text(m, def.displayName, "cast-name");
                Text(m, def.role.ToUpperInvariant(), "cast-role");
            }
            Text(Menu, "Mouse to place and select  ·  1-7 pick a cat  ·  Space send wave  ·  F speed  ·  Esc pause", "menu-footer");

            HowTo = El(parent, "screen", "modal-bg");
            var how = El(HowTo, "panel", "modal");
            Text(how, "FIELD MANUAL", "modal-kicker");
            Text(how, "How to Play", "modal-title");
            Step(how, UiTextures.Paw(Color.white), "Deploy cats", "Pick a cat from the dock (or press 1-7), then click a glowing stone pad. Cats never move, so choose spots near the road.");
            Step(how, UiTextures.Play(Color.white), "Send waves", "Humans march down the road from the gate at the top. Each wave gets tougher. Survive all 20 waves to win.");
            Step(how, UiTextures.Coin, "Earn points", "Every human you shoo away drops points. Clearing a wave pays a bonus. Duchess makes every kill worth more.");
            Step(how, UiTextures.Arrow(Color.white), "Upgrade", "Click a placed cat to open its card. Each cat has three upgrades, and the final one unlocks a unique special move.");
            Step(how, UiTextures.Heart, "Protect the house", "Every human that reaches the cat house costs lives. Ninjas are invisible unless Nyx or Duchess can see them.");
            var keys = El(how, "keys");
            foreach (var k in new[] { "1-7  pick cat", "Shift+Click  place many", "Space  send wave", "F  speed", "U  upgrade", "Esc  cancel / pause", "Scroll  zoom" })
                Text(keys, k, "key");
            var howButtons = El(how, "modal-buttons");
            Btn(howButtons, "Got it", () => Close(HowTo), "btn");

            Pause = El(parent, "screen", "modal-bg");
            var pause = El(Pause, "panel", "modal");
            Img(pause, portraits.TryGetValue(TowerKind.FrostMochi, out var mochi) ? mochi : null, "modal-art");
            Text(pause, "TAKING A CAT NAP", "modal-kicker");
            Text(pause, "Paused", "modal-title");
            Text(pause, "The humans are frozen in place. Take your time.", "modal-sub");
            VolumeBlock(pause);
            var pauseButtons = El(pause, "modal-buttons");
            Btn(pauseButtons, "Resume", () => GameManager.Instance?.SetPaused(false), "btn");
            Btn(pauseButtons, "Restart", () => GameManager.Instance?.Restart(), "btn", "btn-secondary");
            Btn(pauseButtons, "Main Menu", () => GameManager.Instance?.ReturnToMenu(), "btn", "btn-ghost");

            Result = El(parent, "screen", "modal-bg");
            var result = El(Result, "panel", "modal");
            _resultArt = El(result, "modal-art");
            _resultKicker = Text(result, "", "modal-kicker");
            _resultTitle = Text(result, "", "modal-title");
            _resultSub = Text(result, "", "modal-sub");
            _resultStats = El(result, "result-stats");
            var resultButtons = El(result, "modal-buttons");
            Btn(resultButtons, "Play Again", () => GameManager.Instance?.Restart(), "btn");
            Btn(resultButtons, "Main Menu", () => GameManager.Instance?.ReturnToMenu(), "btn", "btn-secondary");
        }

        static void VolumeBlock(VisualElement parent)
        {
            var block = El(parent, "vol-block");
            VolumeRow(block, "Background", AudioDirector.MusicLevel, AudioDirector.SetMusicLevel, false);
            VolumeRow(block, "Effects", AudioDirector.EffectsLevel, AudioDirector.SetEffectsLevel, true);
        }

        static void VolumeRow(VisualElement parent, string label, float start, Action<float> set, bool preview)
        {
            var row = El(parent, "vol-row");
            Text(row, label, "vol-label");
            var slider = new Slider(0f, 1f) { value = start };
            slider.AddToClassList("vol-slider");
            var value = Text(row, Percent(start), "vol-value");
            float nextPreview = 0f;
            slider.RegisterValueChangedCallback(evt =>
            {
                set(evt.newValue);
                value.text = Percent(evt.newValue);
                if (!preview || Time.unscaledTime < nextPreview) return;
                nextPreview = Time.unscaledTime + 0.12f;
                AudioDirector.UiClick();
            });
            row.Insert(1, slider);
        }

        static string Percent(float v) => Mathf.RoundToInt(v * 100f) + "%";

        static void SetBorder(VisualElement e, Color c)
        {
            e.style.borderTopColor = c;
            e.style.borderBottomColor = c;
            e.style.borderLeftColor = c;
            e.style.borderRightColor = c;
        }

        static void Step(VisualElement parent, Texture2D icon, string title, string text)
        {
            var row = El(parent, "step");
            var iconBox = El(row, "step-icon");
            Img(iconBox, icon, "step-icon-img");
            var body = El(row, "step-body");
            Text(body, title, "step-title");
            Text(body, text, "step-text");
        }

        public void ShowResult(bool won, int waves, int totalWaves, int kills, int cats, int earned, int lives)
        {
            _resultArt.style.backgroundImage = new StyleBackground(_portraits.TryGetValue(won ? TowerKind.Duchess : TowerKind.Whisker, out var t) ? t : null);
            _resultKicker.text = won ? "VICTORY" : "DEFEAT";
            _resultTitle.text = won ? "Purr-fect Defense!" : "The Humans Got In";
            _resultTitle.EnableInClassList("win", won);
            _resultTitle.EnableInClassList("lose", !won);
            _resultSub.text = won
                ? $"All {totalWaves} waves repelled with {lives} lives to spare. The neighborhood belongs to the cats."
                : $"You held the line for {waves} of {totalWaves} waves. Regroup, rethink the pads, and try again.";
            _resultStats.Clear();
            ResultStat(won ? $"{totalWaves}/{totalWaves}" : $"{waves}/{totalWaves}", "WAVES SURVIVED");
            ResultStat(kills.ToString(), "HUMANS SHOOED");
            ResultStat(cats.ToString(), "CATS DEPLOYED");
            ResultStat(earned.ToString(), "POINTS EARNED");
            Open(Result);
        }

        void ResultStat(string value, string label)
        {
            var s = El(_resultStats, "result-stat");
            Text(s, value, "result-value");
            Text(s, label, "result-label");
        }
    }
}
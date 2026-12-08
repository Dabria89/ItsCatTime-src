using System;
using ItsCatTime.Audio;
using UnityEngine;
using UnityEngine.UIElements;

namespace ItsCatTime.UI
{
    public static class UiBuild
    {
        public static VisualElement El(VisualElement parent, params string[] classes)
        {
            var e = new VisualElement();
            foreach (var c in classes) e.AddToClassList(c);
            parent?.Add(e);
            return e;
        }

        public static Label Text(VisualElement parent, string text, params string[] classes)
        {
            var l = new Label(text);
            foreach (var c in classes) l.AddToClassList(c);
            parent?.Add(l);
            return l;
        }

        public static Button Btn(VisualElement parent, string text, Action onClick, params string[] classes)
        {
            var b = new Button(() =>
            {
                AudioDirector.UiClick();
                onClick?.Invoke();
            }) { text = text };
            b.ClearClassList();
            foreach (var c in classes) b.AddToClassList(c);
            parent?.Add(b);
            return b;
        }

        public static VisualElement Img(VisualElement parent, Texture2D tex, params string[] classes)
        {
            var e = El(parent, classes);
            if (tex != null) e.style.backgroundImage = new StyleBackground(tex);
            return e;
        }

        public static void Ignore(VisualElement e)
        {
            e.pickingMode = PickingMode.Ignore;
            foreach (var c in e.Children()) Ignore(c);
        }

        public static void Open(VisualElement e)
        {
            e.style.display = DisplayStyle.Flex;
            e.schedule.Execute(() => e.AddToClassList("open")).StartingIn(20);
        }

        public static void Close(VisualElement e, long hideAfterMs = 480)
        {
            e.RemoveFromClassList("open");
            e.schedule.Execute(() =>
            {
                if (!e.ClassListContains("open")) e.style.display = DisplayStyle.None;
            }).StartingIn(hideAfterMs);
        }

        public static void Pop(VisualElement e, string cls, long ms = 160)
        {
            e.AddToClassList(cls);
            e.schedule.Execute(() => e.RemoveFromClassList(cls)).StartingIn(ms);
        }

        public static void Shake(VisualElement e)
        {
            e.AddToClassList("shake");
            e.schedule.Execute(() => e.RemoveFromClassList("shake")).StartingIn(70);
            e.schedule.Execute(() => e.AddToClassList("shake")).StartingIn(140);
            e.schedule.Execute(() => e.RemoveFromClassList("shake")).StartingIn(210);
        }

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var c);
            return c;
        }
    }
}
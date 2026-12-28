using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace StrandBerry
{
    /// <summary>Short helpers to build a screen in code. The look is in Resources/StrandBerry/Game.uss.</summary>
    public static class Ui
    {
        static readonly Dictionary<string, Texture2D> art = new Dictionary<string, Texture2D>();

        public static Texture2D Art(string name)
        {
            if (art.TryGetValue(name, out var t) && t) return t;
            t = Resources.Load<Texture2D>("StrandBerry/Art/" + name);
            if (!t) Debug.LogError("StrandBerry: picture is missing: " + name);
            return art[name] = t;
        }

        public static T Class<T>(this T e, string classes) where T : VisualElement
        {
            foreach (var c in classes.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) e.AddToClassList(c);
            return e;
        }

        public static VisualElement Box(this VisualElement parent, string classes = "")
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore }.Class(classes);
            parent.Add(e);
            return e;
        }

        public static Label Text(this VisualElement parent, string words, string classes = "")
        {
            var e = new Label(words) { pickingMode = PickingMode.Ignore, enableRichText = false }.Class("text " + classes);
            parent.Add(e);
            return e;
        }

        public static VisualElement Picture(this VisualElement parent, string name, string classes)
        {
            var e = parent.Box("picture " + classes);
            e.style.backgroundImage = new StyleBackground(Art(name));
            return e;
        }

        /// <summary>A picture at a fixed place, in the units of its parent.</summary>
        public static VisualElement PictureAt(this VisualElement parent, string name, float x, float y, float w, float h)
        {
            var e = parent.Picture(name, "at");
            e.style.left = x; e.style.top = y; e.style.width = w; e.style.height = h;
            return e;
        }

        /// <summary>An empty button. Pass words for a plain one, or add content to the result.</summary>
        public static Button Button(this VisualElement parent, string classes, Action pressed, string words = null)
        {
            var b = new Button();
            b.ClearClassList();
            b.Class("btn " + classes);
            b.clicked += pressed;
            if (words != null) b.Text(words, "label");
            parent.Add(b);
            return b;
        }

        /// <summary>Grows from small to full size, after a delay in seconds.</summary>
        public static T Pop<T>(this T e, float delay = 0) where T : VisualElement
        {
            e.AddToClassList("pop");
            e.AddToClassList("small");
            e.schedule.Execute(() => e.RemoveFromClassList("small")).ExecuteLater(30 + (long)(delay * 1000));
            return e;
        }

        /// <summary>Moves up and down slowly.</summary>
        public static T Bob<T>(this T e, float phase, float height = 3) where T : VisualElement
        {
            e.schedule.Execute(() => e.style.translate = new Translate(0, -height * (.5f + .5f * Mathf.Sin(Time.unscaledTime * 2.1f + phase)))).Every(16);
            return e;
        }
    }

    /// <summary>Opens after the finger stays down for a moment, so a passing hand cannot open it.</summary>
    public sealed class HoldButton : VisualElement
    {
        const float Seconds = .35f;
        float since = -1;

        public HoldButton(Action open)
        {
            this.Class("btn hold");
            var bar = this.Box("holdBar");
            var words = this.Text(Texts.Get("hold"), "big holdText");
            RegisterCallback<PointerDownEvent>(e => { since = Time.unscaledTime; this.CapturePointer(e.pointerId); });
            void Release() { if (since >= 0) words.text = Texts.Get("holding"); since = -1; }
            RegisterCallback<PointerUpEvent>(e => { Release(); this.ReleasePointer(e.pointerId); });
            RegisterCallback<PointerCancelEvent>(e => Release());
            schedule.Execute(() =>
            {
                float k = since < 0 ? 0 : Mathf.Clamp01((Time.unscaledTime - since) / Seconds);
                bar.style.width = Length.Percent(k * 100);
                if (k < 1) return;
                since = -1;
                open();
            }).Every(16);
        }
    }
}

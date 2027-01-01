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

        /// <summary>While this is on, every new picture is a still photo in black dots on newspaper.</summary>
        public static bool Newsprint;
        static readonly Dictionary<string, Texture2D> prints = new Dictionary<string, Texture2D>();

        /// <summary>A small grey copy of a picture with the dots of a printing press.</summary>
        static Texture2D Print(string name)
        {
            if (prints.TryGetValue(name, out var t) && t) return t;
            var from = Art(name);
            if (!from) return null;
            int h = Mathf.Min(320, from.height), w = Mathf.Max(1, from.width * h / from.height);
            var small = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
            var before = RenderTexture.active;
            Graphics.Blit(from, small);
            RenderTexture.active = small;
            t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            t.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            RenderTexture.active = before;
            RenderTexture.ReleaseTemporary(small);
            var pixels = t.GetPixels32();
            for (int k = 0; k < pixels.Length; k++)
            {
                var c = pixels[k];
                if (c.a == 0) continue;
                float x = k % w, y = k / w, light = (c.r * .35f + c.g * .5f + c.b * .15f) / 255;
                float dot = .5f + .25f * (Mathf.Cos((x + y) * .9f) + Mathf.Cos((x - y) * .9f));      // 1 in the middle of a dot, 0 between the dots.
                float ink = Mathf.Lerp(1 - light, Mathf.Clamp01((dot - light) * 3 + .5f), .45f);
                pixels[k] = new Color32((byte)Mathf.Lerp(236, 38, ink), (byte)Mathf.Lerp(227, 33, ink), (byte)Mathf.Lerp(204, 27, ink), c.a);
            }
            t.SetPixels32(pixels);
            t.Apply(false, true);
            return prints[name] = t;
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

        /// <summary>Every 3D picture keeps moving a little. lift is how far it rises, in percent of its height. The backdrop, shadows and number discs stand still, and the raft moves as one piece in Island.</summary>
        public static VisualElement Picture(this VisualElement parent, string name, string classes, float lift = 6)
        {
            bool fruit = name.StartsWith("fruit_"), still = name.StartsWith("island_") || name.StartsWith("raft_") || name == "spot" || name == "shade" || name == "jungle" || name == "rays" || name == "plank" || name == "crown" || name.StartsWith("box_") || name == "snake_bite" || name.StartsWith("bucket_") || name == "hook" || name == "fire";
            float phase = parent.childCount * .9f;
            var e = parent.Box("picture " + classes);
            // The moving part is a child, so the place, the tile colour and the pop of the outer box stay as they are.
            var art = still ? e : e.Box(fruit ? "picture stretched fill" : "picture fill");
            art.style.backgroundImage = new StyleBackground(Newsprint ? Print(name) : Art(name));
            // Fruits rock on their feet, things turn around their middle.
            if (!still) art.Sway(phase, 5, Length.Percent(lift), new TransformOrigin(Length.Percent(50), Length.Percent(fruit ? 96 : 50)));
            return e;
        }

        /// <summary>A picture at a fixed place, in the units of its parent.</summary>
        public static VisualElement PictureAt(this VisualElement parent, string name, float x, float y, float w, float h, float lift = 6)
        {
            var e = parent.Picture(name, "at", lift);
            e.style.left = x; e.style.top = y; e.style.width = w; e.style.height = h;
            return e;
        }

        /// <summary>An empty button. Pass words for a plain one, or add content to the result.</summary>
        public static Button Button(this VisualElement parent, string classes, Action pressed, string words = null)
        {
            var b = new Button();
            b.ClearClassList();
            b.Class("btn " + classes);
            b.Box("top");       // The button itself is the darker lower edge. This is its face.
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

        /// <summary>Grows and shrinks a little without end, so a warning is noticed.</summary>
        public static T Pulse<T>(this T e) where T : VisualElement
        {
            e.usageHints = UsageHints.DynamicTransform;
            e.schedule.Execute(() => e.style.scale = new Scale(Vector2.one * (1 + .025f * Mathf.Sin(Time.unscaledTime * 6)))).Every(16);
            return e;
        }

        /// <summary>Turns from side to side by angle degrees and moves up and down by height, slowly and without end.</summary>
        public static T Sway<T>(this T e, float phase, float angle, Length height, TransformOrigin origin) where T : VisualElement
        {
            if (Newsprint) return e;      // A photo does not move.
            e.usageHints = UsageHints.DynamicTransform;
            e.style.transformOrigin = origin;
            void Move()
            {
                float t = Time.unscaledTime;
                e.style.rotate = new Rotate(angle * Mathf.Sin(t * 1.5f + phase));
                e.style.translate = new Translate(0, new Length(-height.value * (.5f + .5f * Mathf.Sin(t * 2.1f + phase)), height.unit));
            }
            Move();
            e.schedule.Execute(Move).Every(16);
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
            var bar = this.Box("top").Box("holdBar");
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

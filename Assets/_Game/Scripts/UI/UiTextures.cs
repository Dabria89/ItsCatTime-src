using System;
using System.Collections.Generic;
using UnityEngine;

namespace ItsCatTime.UI
{
    public static class UiTextures
    {
        struct Layer
        {
            public Func<Vector2, float> Sdf;
            public Color Color;
            public Layer(Func<Vector2, float> sdf, Color color)
            {
                Sdf = sdf;
                Color = color;
            }
        }

        static readonly Dictionary<string, Texture2D> Cache = new Dictionary<string, Texture2D>();

        static Texture2D Draw(string key, int size, params Layer[] layers)
        {
            if (Cache.TryGetValue(key, out var cached) && cached != null) return cached;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                name = key,
            };
            var px = new Color[size * size];
            float aa = 2f / size;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2((x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f);
                    var c = new Color(0f, 0f, 0f, 0f);
                    foreach (var l in layers)
                    {
                        float d = l.Sdf(p);
                        float a = Mathf.Clamp01(0.5f - d / aa) * l.Color.a;
                        if (a <= 0f) continue;
                        float outA = a + c.a * (1f - a);
                        if (outA > 0f)
                        {
                            c.r = (l.Color.r * a + c.r * c.a * (1f - a)) / outA;
                            c.g = (l.Color.g * a + c.g * c.a * (1f - a)) / outA;
                            c.b = (l.Color.b * a + c.b * c.a * (1f - a)) / outA;
                        }
                        c.a = outA;
                    }
                    px[y * size + x] = c;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            Cache[key] = tex;
            return tex;
        }

        static float Circle(Vector2 p, Vector2 c, float r) => (p - c).magnitude - r;

        static float Ellipse(Vector2 p, Vector2 c, Vector2 r)
        {
            var q = new Vector2((p.x - c.x) / r.x, (p.y - c.y) / r.y);
            return (q.magnitude - 1f) * Mathf.Min(r.x, r.y);
        }

        static float Box(Vector2 p, Vector2 c, Vector2 half, float angleDeg = 0f, float round = 0f)
        {
            var d = p - c;
            float a = -angleDeg * Mathf.Deg2Rad;
            var q = new Vector2(d.x * Mathf.Cos(a) - d.y * Mathf.Sin(a), d.x * Mathf.Sin(a) + d.y * Mathf.Cos(a));
            var e = new Vector2(Mathf.Abs(q.x), Mathf.Abs(q.y)) - half + Vector2.one * round;
            return new Vector2(Mathf.Max(e.x, 0f), Mathf.Max(e.y, 0f)).magnitude + Mathf.Min(Mathf.Max(e.x, e.y), 0f) - round;
        }

        static float Poly(Vector2 p, params Vector2[] v)
        {
            float area = 0f;
            for (int i = 0; i < v.Length; i++)
            {
                var a = v[i];
                var b = v[(i + 1) % v.Length];
                area += a.x * b.y - b.x * a.y;
            }
            float orient = area >= 0f ? 1f : -1f;

            float d = float.MinValue;
            for (int i = 0; i < v.Length; i++)
            {
                var a = v[i];
                var b = v[(i + 1) % v.Length];
                var edge = b - a;
                var n = new Vector2(edge.y, -edge.x).normalized * orient;
                d = Mathf.Max(d, Vector2.Dot(p - a, n));
            }
            return d;
        }

        static float Union(params float[] ds)
        {
            float m = float.MaxValue;
            foreach (var d in ds) m = Mathf.Min(m, d);
            return m;
        }

        static float PawSdf(Vector2 p, float s, Vector2 o)
        {
            p = (p - o) / s;
            float d = Union(
                Ellipse(p, new Vector2(0f, -0.3f), new Vector2(0.44f, 0.36f)),
                Ellipse(p, new Vector2(-0.52f, 0.16f), new Vector2(0.16f, 0.2f)),
                Ellipse(p, new Vector2(-0.19f, 0.46f), new Vector2(0.16f, 0.21f)),
                Ellipse(p, new Vector2(0.19f, 0.46f), new Vector2(0.16f, 0.21f)),
                Ellipse(p, new Vector2(0.52f, 0.16f), new Vector2(0.16f, 0.2f)));
            return d * s;
        }

        public static Texture2D Paw(Color c) => Draw($"paw_{ColorUtility.ToHtmlStringRGBA(c)}", 128, new Layer(p => PawSdf(p, 0.95f, Vector2.zero), c));

        public static Texture2D Coin => Draw("coin", 128,
            new Layer(p => Circle(p, Vector2.zero, 0.92f), new Color(0.85f, 0.55f, 0.12f)),
            new Layer(p => Circle(p, new Vector2(0f, 0.05f), 0.86f), new Color(1f, 0.82f, 0.32f)),
            new Layer(p => Mathf.Abs(Circle(p, new Vector2(0f, 0.05f), 0.66f)) - 0.035f, new Color(0.9f, 0.62f, 0.15f)),
            new Layer(p => PawSdf(p, 0.48f, new Vector2(0f, 0.05f)), new Color(0.82f, 0.5f, 0.1f)));

        public static Texture2D Heart => Draw("heart", 128,
            new Layer(p => Union(
                Circle(p, new Vector2(-0.32f, 0.22f), 0.42f),
                Circle(p, new Vector2(0.32f, 0.22f), 0.42f),
                Poly(p, new Vector2(-0.72f, 0.08f), new Vector2(0.72f, 0.08f), new Vector2(0f, -0.82f))), new Color(1f, 0.36f, 0.48f)),
            new Layer(p => Ellipse(p, new Vector2(-0.34f, 0.34f), new Vector2(0.14f, 0.1f)), new Color(1f, 1f, 1f, 0.55f)));

        static float CatSilhouette(Vector2 p) => Union(
            Ellipse(p, new Vector2(0f, -0.15f), new Vector2(0.7f, 0.58f)),
            Poly(p, new Vector2(-0.7f, -0.05f), new Vector2(-0.58f, 0.82f), new Vector2(-0.12f, 0.36f)),
            Poly(p, new Vector2(0.7f, -0.05f), new Vector2(0.12f, 0.36f), new Vector2(0.58f, 0.82f)));

        public static Texture2D CatHead(Color eye) => CatHead(eye, new Color(0f, 0f, 0f, 0f));

        public static Texture2D CatHead(Color eye, Color outline) => Draw($"cathead_{ColorUtility.ToHtmlStringRGBA(eye)}_{ColorUtility.ToHtmlStringRGBA(outline)}", 256,
            new Layer(p => CatSilhouette(p * 1.06f) / 1.06f - 0.06f, outline),
            new Layer(p => CatSilhouette(p * 1.06f) / 1.06f, new Color(0.07f, 0.07f, 0.1f)),
            new Layer(p => Poly(p, new Vector2(-0.6f, 0.12f), new Vector2(-0.54f, 0.64f), new Vector2(-0.26f, 0.34f)), new Color(1f, 0.56f, 0.66f)),
            new Layer(p => Poly(p, new Vector2(0.6f, 0.12f), new Vector2(0.26f, 0.34f), new Vector2(0.54f, 0.64f)), new Color(1f, 0.56f, 0.66f)),
            new Layer(p => Ellipse(p, new Vector2(-0.28f, -0.08f), new Vector2(0.17f, 0.2f)), eye),
            new Layer(p => Ellipse(p, new Vector2(0.28f, -0.08f), new Vector2(0.17f, 0.2f)), eye),
            new Layer(p => Ellipse(p, new Vector2(-0.28f, -0.08f), new Vector2(0.045f, 0.15f)), new Color(0.05f, 0.05f, 0.07f)),
            new Layer(p => Ellipse(p, new Vector2(0.28f, -0.08f), new Vector2(0.045f, 0.15f)), new Color(0.05f, 0.05f, 0.07f)),
            new Layer(p => Circle(p, new Vector2(-0.33f, -0.01f), 0.04f), Color.white),
            new Layer(p => Circle(p, new Vector2(0.23f, -0.01f), 0.04f), Color.white),
            new Layer(p => Poly(p, new Vector2(-0.07f, -0.3f), new Vector2(0.07f, -0.3f), new Vector2(0f, -0.38f)), new Color(1f, 0.56f, 0.66f)));

        public static Texture2D Play(Color c) => Draw($"play_{ColorUtility.ToHtmlStringRGBA(c)}", 128,
            new Layer(p => Poly(p, new Vector2(-0.45f, -0.6f), new Vector2(-0.45f, 0.6f), new Vector2(0.6f, 0f)) - 0.06f, c));

        public static Texture2D FastForward(Color c) => Draw($"ff_{ColorUtility.ToHtmlStringRGBA(c)}", 128,
            new Layer(p => Union(
                Poly(p, new Vector2(-0.75f, -0.5f), new Vector2(-0.75f, 0.5f), new Vector2(0f, 0f)),
                Poly(p, new Vector2(-0.05f, -0.5f), new Vector2(-0.05f, 0.5f), new Vector2(0.7f, 0f))) - 0.05f, c));

        public static Texture2D Pause(Color c) => Draw($"pause_{ColorUtility.ToHtmlStringRGBA(c)}", 128,
            new Layer(p => Union(Box(p, new Vector2(-0.28f, 0f), new Vector2(0.15f, 0.55f), 0f, 0.08f), Box(p, new Vector2(0.28f, 0f), new Vector2(0.15f, 0.55f), 0f, 0.08f)), c));

        public static Texture2D Close(Color c) => Draw($"close_{ColorUtility.ToHtmlStringRGBA(c)}", 128,
            new Layer(p => Union(Box(p, Vector2.zero, new Vector2(0.6f, 0.1f), 45f, 0.1f), Box(p, Vector2.zero, new Vector2(0.6f, 0.1f), -45f, 0.1f)), c));

        public static Texture2D Arrow(Color c) => Draw($"arrow_{ColorUtility.ToHtmlStringRGBA(c)}", 128,
            new Layer(p => Union(
                Poly(p, new Vector2(-0.6f, 0.05f), new Vector2(0f, 0.7f), new Vector2(0.6f, 0.05f)),
                Box(p, new Vector2(0f, -0.3f), new Vector2(0.2f, 0.4f), 0f, 0.05f)), c));

        public static Texture2D RadialGlow
        {
            get
            {
                if (Cache.TryGetValue("radial", out var t) && t != null) return t;
                const int size = 128;
                t = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "radial" };
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float dx = (x + 0.5f) / size * 2f - 1f;
                        float dy = (y + 0.5f) / size * 2f - 1f;
                        float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                        t.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
                    }
                t.Apply();
                Cache["radial"] = t;
                return t;
            }
        }

        public static Texture2D HorizontalFade(Color c, float start, float end)
        {
            string key = $"hfade_{ColorUtility.ToHtmlStringRGBA(c)}_{start:0.00}_{end:0.00}";
            if (Cache.TryGetValue(key, out var t) && t != null) return t;
            const int w = 256;
            t = new Texture2D(w, 4, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = key };
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1);
                float a = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, end, u));
                for (int y = 0; y < 4; y++) t.SetPixel(x, y, new Color(c.r, c.g, c.b, c.a * a));
            }
            t.Apply();
            Cache[key] = t;
            return t;
        }

        public static Texture2D VerticalFade(Color c, float start, float end)
        {
            string key = $"vfade_{ColorUtility.ToHtmlStringRGBA(c)}_{start:0.00}_{end:0.00}";
            if (Cache.TryGetValue(key, out var t) && t != null) return t;
            const int h = 256;
            t = new Texture2D(4, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = key };
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)(h - 1);
                float a = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, end, v));
                for (int x = 0; x < 4; x++) t.SetPixel(x, y, new Color(c.r, c.g, c.b, c.a * a));
            }
            t.Apply();
            Cache[key] = t;
            return t;
        }

        public static Texture2D EdgeVignette(Color c)
        {
            string key = $"vignette_{ColorUtility.ToHtmlStringRGBA(c)}";
            if (Cache.TryGetValue(key, out var t) && t != null) return t;
            const int size = 128;
            t = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = key };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Abs((x + 0.5f) / size * 2f - 1f);
                    float dy = Mathf.Abs((y + 0.5f) / size * 2f - 1f);
                    float d = Mathf.Max(dx, dy);
                    float a = Mathf.SmoothStep(0.55f, 1f, d);
                    t.SetPixel(x, y, new Color(c.r, c.g, c.b, c.a * a));
                }
            t.Apply();
            Cache[key] = t;
            return t;
        }
    }
}
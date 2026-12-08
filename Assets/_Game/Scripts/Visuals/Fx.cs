using UnityEngine;

namespace ItsCatTime.Visuals
{
    public static class Fx
    {
        static Texture2D _dot;
        static Material _alpha;
        static Material _add;

        static Texture2D Dot
        {
            get
            {
                if (_dot != null) return _dot;
                const int size = 64;
                _dot = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "FxDot" };
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = (x + 0.5f) / size * 2f - 1f;
                        float dy = (y + 0.5f) / size * 2f - 1f;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        float a = Mathf.Clamp01(1f - d);
                        a = a * a * (3f - 2f * a);
                        _dot.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
                _dot.Apply();
                return _dot;
            }
        }

        static Material AlphaMat
        {
            get
            {
                if (_alpha == null)
                {
                    _alpha = new Material(VisualLibrary.ParticleAlpha) { mainTexture = Dot };
                }
                return _alpha;
            }
        }

        static Material AddMat
        {
            get
            {
                if (_add == null)
                {
                    _add = new Material(VisualLibrary.ParticleAdd) { mainTexture = Dot };
                }
                return _add;
            }
        }

        public static void Burst(Vector3 pos, Color color, int count, float speed, float size, float life,
            float gravity = 0f, bool additive = true, float radius = 0.1f, Vector3? up = null, float coneAngle = 0f)
        {
            var go = new GameObject("Fx");
            go.transform.position = pos;
            if (up.HasValue && up.Value.sqrMagnitude > 0.001f)
                go.transform.rotation = Quaternion.LookRotation(up.Value.normalized);

            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 0.3f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.55f, life);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.35f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
            main.startColor = new ParticleSystem.MinMaxGradient(color, Color.Lerp(color, Color.white, 0.35f));
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = Mathf.Max(count, 1);

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            if (coneAngle > 0f)
            {
                shape.shapeType = ParticleSystemShapeType.Cone;
                shape.angle = coneAngle;
                shape.radius = radius;
            }
            else
            {
                shape.shapeType = ParticleSystemShapeType.Sphere;
                shape.radius = radius;
            }

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.5f), new GradientAlphaKey(0f, 1f) });
            col.color = grad;

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0.15f));

            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = additive ? AddMat : AlphaMat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            ps.Play();
            Object.Destroy(go, life + 0.5f);
        }

        public static void Hit(Vector3 pos, Color color) => Burst(pos, color, 9, 3.2f, 0.2f, 0.35f);

        public static void Poof(Vector3 pos)
        {
            Burst(pos + Vector3.up * 0.5f, new Color(0.95f, 0.95f, 1f, 0.9f), 16, 2.2f, 0.7f, 0.7f, -0.15f, false, 0.35f);
            Burst(pos + Vector3.up * 0.6f, new Color(1f, 0.9f, 0.5f), 8, 3.5f, 0.18f, 0.5f);
        }

        public static void Coins(Vector3 pos) =>
            Burst(pos + Vector3.up * 1f, new Color(1f, 0.82f, 0.25f), 10, 4f, 0.22f, 0.8f, 1.6f, true, 0.1f, Vector3.up, 35f);

        public static void Explosion(Vector3 pos, float radius)
        {
            Burst(pos + Vector3.up * 0.3f, new Color(1f, 0.55f, 0.15f), 32, 6f * radius, 0.7f, 0.55f, 0f, true, 0.3f);
            Burst(pos + Vector3.up * 0.3f, new Color(1f, 0.9f, 0.4f), 14, 3f * radius, 0.45f, 0.35f);
            Burst(pos + Vector3.up * 0.4f, new Color(0.35f, 0.32f, 0.35f, 0.8f), 14, 1.8f * radius, 1.1f, 1.1f, -0.25f, false, 0.4f);
            Shockwave(pos, new Color(1f, 0.6f, 0.2f, 0.85f), radius * 2.2f, 0.35f);
        }

        public static void Frost(Vector3 pos)
        {
            Burst(pos + Vector3.up * 0.7f, new Color(0.6f, 0.92f, 1f), 14, 2.5f, 0.2f, 0.6f, 0.4f);
        }

        public static void FrostBreath(Vector3 from, Vector3 to)
        {
            var dir = to - from;
            Burst(from, new Color(0.65f, 0.95f, 1f), 26, dir.magnitude * 2.2f, 0.35f, 0.45f, 0f, true, 0.05f, dir, 12f);
        }

        public static void Heal(Vector3 pos) =>
            Burst(pos + Vector3.up * 0.4f, new Color(0.35f, 1f, 0.55f), 10, 1.5f, 0.2f, 0.9f, -0.6f, true, 0.6f);

        public static void Upgrade(Vector3 pos, Color c)
        {
            Burst(pos + Vector3.up * 0.2f, c, 34, 2.5f, 0.22f, 1.1f, -0.9f, true, 0.6f, Vector3.up, 20f);
            Shockwave(pos + Vector3.up * 0.05f, new Color(c.r, c.g, c.b, 0.9f), 2.6f, 0.5f);
        }

        public static void PlaceDust(Vector3 pos)
        {
            Burst(pos + Vector3.up * 0.1f, new Color(0.95f, 0.9f, 0.8f, 0.85f), 18, 2.4f, 0.4f, 0.55f, 0f, false, 0.45f);
            Shockwave(pos + Vector3.up * 0.04f, new Color(1f, 1f, 1f, 0.7f), 2f, 0.35f);
        }

        public static void Shockwave(Vector3 pos, Color color, float diameter, float duration)
        {
            var go = Part.Mesh(null, MeshKit.Ring(0.78f), pos, Vector3.one * 0.1f, VisualLibrary.Fade(new Color(color.r, color.g, color.b, 1f)), name: "Shockwave", shadows: false);
            go.transform.position = pos;
            var wave = go.AddComponent<ShockwaveFx>();
            wave.Init(diameter, duration, color.a);
        }

        public static void Lightning(Vector3 a, Vector3 b, Color color, float width = 0.14f)
        {
            var go = new GameObject("Lightning");
            var lr = go.AddComponent<LineRenderer>();
            int n = 9;
            lr.positionCount = n;
            var perp = Vector3.Cross((b - a).normalized, Vector3.up).normalized;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)(n - 1);
                var p = Vector3.Lerp(a, b, t);
                if (i > 0 && i < n - 1)
                    p += perp * Random.Range(-0.22f, 0.22f) + Vector3.up * Random.Range(-0.15f, 0.15f);
                lr.SetPosition(i, p);
            }
            SetupLine(lr, color, width);
            go.AddComponent<LineFader>().Init(0.2f, width);
        }

        public static void Tracer(Vector3 a, Vector3 b, Color color, float width = 0.08f)
        {
            var go = new GameObject("Tracer");
            var lr = go.AddComponent<LineRenderer>();
            lr.positionCount = 2;
            lr.SetPosition(0, a);
            lr.SetPosition(1, b);
            SetupLine(lr, color, width);
            go.AddComponent<LineFader>().Init(0.18f, width);
        }

        public static void Swipe(Vector3 center, Vector3 forward)
        {
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
            forward.Normalize();
            var right = Vector3.Cross(Vector3.up, forward);
            for (int k = -1; k <= 1; k++)
            {
                var go = new GameObject("Swipe");
                var lr = go.AddComponent<LineRenderer>();
                lr.positionCount = 6;
                for (int i = 0; i < 6; i++)
                {
                    float t = i / 5f;
                    var p = center + Vector3.up * (0.9f - t * 0.6f) + right * ((t - 0.5f) * 0.7f + k * 0.12f) + forward * (Mathf.Sin(t * Mathf.PI) * 0.15f - 0.2f);
                    lr.SetPosition(i, p);
                }
                SetupLine(lr, new Color(1f, 1f, 1f, 0.95f), 0.07f);
                go.AddComponent<LineFader>().Init(0.16f, 0.07f);
            }
            Hit(center + Vector3.up * 0.7f, new Color(1f, 0.95f, 0.85f));
        }

        static void SetupLine(LineRenderer lr, Color color, float width)
        {
            lr.sharedMaterial = AddMat;
            lr.startColor = color;
            lr.endColor = color;
            lr.startWidth = width;
            lr.endWidth = width * 0.6f;
            lr.numCapVertices = 4;
            lr.textureMode = LineTextureMode.Stretch;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
        }
    }
}

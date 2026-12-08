using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ItsCatTime.Visuals
{
    [DefaultExecutionOrder(-1000)]
    public class VisualLibrary : MonoBehaviour
    {
        public static VisualLibrary Instance { get; private set; }

        [SerializeField] Material opaqueTemplate;
        [SerializeField] Material emissiveTemplate;
        [SerializeField] Material fadeTemplate;
        [SerializeField] Material particleAlphaTemplate;
        [SerializeField] Material particleAddTemplate;

        const string GeneratedDir = "Assets/_Game/Materials/Generated";
        static readonly Dictionary<string, Material> Cache = new Dictionary<string, Material>();

        void Awake()
        {
            Instance = this;
            Cache.Clear();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void SetTemplates(Material opaque, Material emissive, Material fade, Material particleAlpha, Material particleAdd)
        {
            opaqueTemplate = opaque;
            emissiveTemplate = emissive;
            fadeTemplate = fade;
            particleAlphaTemplate = particleAlpha;
            particleAddTemplate = particleAdd;
        }

        public static Material Opaque(Color c, float smoothness = 0.25f, float metallic = 0f)
        {
            string key = $"op_{ColorUtility.ToHtmlStringRGBA(c)}_{smoothness:0.00}_{metallic:0.00}";
            return Get(key, () =>
            {
                var m = NewFrom(Instance != null ? Instance.opaqueTemplate : null, "Standard");
                m.color = c;
                m.SetFloat("_Glossiness", smoothness);
                m.SetFloat("_Metallic", metallic);
                return m;
            });
        }

        public static Material Emissive(Color c, float intensity = 1.6f)
        {
            string key = $"em_{ColorUtility.ToHtmlStringRGBA(c)}_{intensity:0.00}";
            return Get(key, () =>
            {
                var m = NewFrom(Instance != null ? Instance.emissiveTemplate : null, "Standard");
                m.color = c;
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", c * intensity);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                return m;
            });
        }

        public static Material Fade(Color c, float smoothness = 0.4f)
        {
            string key = $"fd_{ColorUtility.ToHtmlStringRGBA(c)}_{smoothness:0.00}";
            return Get(key, () =>
            {
                var m = NewFrom(Instance != null ? Instance.fadeTemplate : null, "Standard");
                ConfigureFade(m);
                m.color = c;
                m.SetFloat("_Glossiness", smoothness);
                return m;
            });
        }

        public static Material ParticleAlpha => Get("pt_alpha", () =>
            NewFrom(Instance != null ? Instance.particleAlphaTemplate : null, "Legacy Shaders/Particles/Alpha Blended"));

        public static Material ParticleAdd => Get("pt_add", () =>
            NewFrom(Instance != null ? Instance.particleAddTemplate : null, "Legacy Shaders/Particles/Additive"));

        public static void ConfigureFade(Material m)
        {
            m.SetFloat("_Mode", 2f);
            m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.DisableKeyword("_ALPHATEST_ON");
            m.EnableKeyword("_ALPHABLEND_ON");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.renderQueue = (int)RenderQueue.Transparent;
        }

        static Material NewFrom(Material template, string fallbackShader)
        {
            if (template != null) return new Material(template);
            var shader = Shader.Find(fallbackShader);
            if (shader == null) shader = Shader.Find("Standard");
            return new Material(shader);
        }

        static Material Get(string key, System.Func<Material> create)
        {
            if (Cache.TryGetValue(key, out var cached) && cached != null) return cached;

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                string path = $"{GeneratedDir}/{key}.mat";
                var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (existing != null)
                {
                    Cache[key] = existing;
                    return existing;
                }
                EnsureFolder(GeneratedDir);
                var created = create();
                created.name = key;
                AssetDatabase.CreateAsset(created, path);
                Cache[key] = created;
                return created;
            }
#endif
            var m = create();
            m.name = key;
            Cache[key] = m;
            return m;
        }

#if UNITY_EDITOR
        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parts = path.Split('/');
            string cur = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = cur + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(cur, parts[i]);
                cur = next;
            }
        }
#endif
    }
}
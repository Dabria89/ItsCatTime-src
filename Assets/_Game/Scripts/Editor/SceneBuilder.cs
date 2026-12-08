#if UNITY_EDITOR
using ItsCatTime.Core;
using ItsCatTime.Data;
using ItsCatTime.UI;
using ItsCatTime.Visuals;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace ItsCatTime.EditorTools
{
    public static class SceneBuilder
    {
        const string ScenePath = "Assets/_Game/Scenes/ItsCatTime.unity";
        const string TemplateDir = "Assets/_Game/Materials/Templates";

        [MenuItem("Tools/It's CAT Time/Build Scene")]
        public static void Build()
        {
            DefinitionSeeder.SeedAll();
            ResetGenerated();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var systems = new GameObject("Systems");
            var library = systems.AddComponent<VisualLibrary>();
            library.SetTemplates(
                Template("Opaque", "Standard", m => { }),
                Template("Emissive", "Standard", m =>
                {
                    m.EnableKeyword("_EMISSION");
                    m.SetColor("_EmissionColor", Color.white);
                    m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                }),
                Template("Fade", "Standard", VisualLibrary.ConfigureFade),
                Template("ParticleAlpha", "Legacy Shaders/Particles/Alpha Blended", m => { }),
                Template("ParticleAdd", "Legacy Shaders/Particles/Additive", m => { }));

            var world = new GameObject("World");
            EnvironmentBuilder.Build(world.transform);
            foreach (var t in world.GetComponentsInChildren<Transform>(true))
                t.gameObject.isStatic = true;

            var pathGo = new GameObject("Path");
            var route = pathGo.AddComponent<PathRoute>();
            route.SetPoints(EnvironmentBuilder.PathPoints);

            var padsRoot = new GameObject("BuildPads");
            foreach (var p in EnvironmentBuilder.PadPoints)
                EnvironmentBuilder.CreatePad(padsRoot.transform, p);

            var enemyRoot = new GameObject("Enemies");

            var gm = systems.AddComponent<GameManager>();
            systems.AddComponent<Economy>();
            systems.AddComponent<ItsCatTime.Audio.AudioDirector>();
            var spawner = systems.AddComponent<WaveSpawner>();
            var roster = DefinitionSeeder.LoadRoster();
            gm.SetRoster(roster);
            spawner.Configure(
                AssetDatabase.LoadAssetAtPath<WaveSet>("Assets/_Game/Data/Waves/MainWaveSet.asset"),
                route,
                AssetDatabase.LoadAssetAtPath<EnemyDefinition>("Assets/_Game/Data/Enemies/Kid.asset"),
                enemyRoot.transform);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 38f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 160f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.56f, 0.74f, 0.86f);
            cam.allowMSAA = true;
            camGo.AddComponent<CameraRig>();
            camGo.AddComponent<AudioListener>();
            camGo.transform.SetPositionAndRotation(new Vector3(0f, 26f, -18f), Quaternion.Euler(56f, 0f, 0f));

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.95f, 0.86f);
            sun.intensity = 1f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.75f;
            sun.shadowBias = 0.03f;
            sun.shadowNormalBias = 0.3f;
            sun.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            var rim = new GameObject("Rim Light").AddComponent<Light>();
            rim.type = LightType.Directional;
            rim.color = new Color(0.62f, 0.72f, 1f);
            rim.intensity = 0.4f;
            rim.shadows = LightShadows.None;
            rim.transform.rotation = Quaternion.Euler(30f, 150f, 0f);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.6f, 0.74f);
            RenderSettings.ambientEquatorColor = new Color(0.44f, 0.46f, 0.5f);
            RenderSettings.ambientGroundColor = new Color(0.26f, 0.24f, 0.22f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.56f, 0.74f, 0.86f);
            RenderSettings.fogStartDistance = 55f;
            RenderSettings.fogEndDistance = 110f;
            RenderSettings.skybox = null;

            var uiGo = new GameObject("UI");
            var doc = uiGo.AddComponent<UIDocument>();
            doc.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Game/UI/Main.uxml");
            doc.panelSettings = PanelSettingsAsset();
            var ui = uiGo.AddComponent<GameUI>();

            var input = systems.AddComponent<InputController>();
            var inputSo = new SerializedObject(input);
            inputSo.FindProperty("cam").objectReferenceValue = cam;
            inputSo.FindProperty("ui").objectReferenceValue = ui;
            inputSo.ApplyModifiedPropertiesWithoutUndo();

            ui.Bind(doc,
                AssetDatabase.LoadAssetAtPath<Font>("Assets/_Game/UI/Fonts/Fredoka-600.ttf"),
                AssetDatabase.LoadAssetAtPath<Font>("Assets/_Game/UI/Fonts/Fredoka-700.ttf"),
                input, cam);

            VisualLibrary.EnsureFolder("Assets/_Game/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            QualitySettings.shadowDistance = 70f;
            QualitySettings.antiAliasing = 4;
            QualitySettings.shadowResolution = ShadowResolution.VeryHigh;
            QualitySettings.shadowCascades = 2;

            AssetDatabase.SaveAssets();
            Debug.Log("[It's CAT Time] Scene built at " + ScenePath);
        }

        static void ResetGenerated()
        {
            foreach (var dir in new[] { "Assets/_Game/Materials/Generated", "Assets/_Game/Meshes/Generated" })
                if (AssetDatabase.IsValidFolder(dir)) AssetDatabase.DeleteAsset(dir);
        }

        static Material Template(string name, string shaderName, System.Action<Material> configure)
        {
            VisualLibrary.EnsureFolder(TemplateDir);
            string path = $"{TemplateDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader = Shader.Find(shaderName) ?? Shader.Find("Standard");
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = shader;
            configure(mat);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static PanelSettings PanelSettingsAsset()
        {
            const string path = "Assets/_Game/UI/PanelSettings.asset";
            var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(path);
            if (panel == null)
            {
                panel = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(panel, path);
            }
            panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>("Assets/_Game/UI/CatTheme.tss");
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1920, 1080);
            panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panel.match = 0.5f;
            panel.clearColor = false;
            EditorUtility.SetDirty(panel);
            return panel;
        }
    }
}
#endif
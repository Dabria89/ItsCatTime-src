using ItsCatTime.Data;
using ItsCatTime.Visuals;
using UnityEngine;

namespace ItsCatTime.UI
{
    public static class PortraitStudio
    {
        static readonly Vector3 Origin = new Vector3(400f, -300f, 400f);

        public static Texture2D RenderCat(TowerDefinition def, int size = 256)
        {
            var rig = CatModelBuilder.Build(def.kind, def.accentColor);
            rig.transform.rotation = Quaternion.Euler(0f, -18f, 0f);
            return Capture(rig.gameObject, new Vector3(0.15f, 1.05f, 2.75f), new Vector3(0f, 0.62f, 0f), 27f, size);
        }

        public static Texture2D RenderHuman(EnemyDefinition def, int size = 128)
        {
            var rig = HumanModelBuilder.Build(def);
            rig.transform.rotation = Quaternion.Euler(0f, -15f, 0f);
            float h = rig.HeadHeight;
            float scale = h / 1.68f;
            return Capture(rig.gameObject, new Vector3(0f, h - 0.05f * scale, 1.35f * scale), new Vector3(0f, h - 0.2f * scale, 0f), 30f, size);
        }

        static Texture2D Capture(GameObject model, Vector3 camOffset, Vector3 lookOffset, float fov, int size)
        {
            model.transform.position = Origin;

            var camGo = new GameObject("PortraitCamera");
            var cam = camGo.AddComponent<Camera>();
            cam.enabled = false;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
            cam.fieldOfView = fov;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 30f;
            cam.transform.position = Origin + camOffset;
            cam.transform.LookAt(Origin + lookOffset);

            var key = new GameObject("PortraitKey").AddComponent<Light>();
            key.type = LightType.Directional;
            key.intensity = 0.9f;
            key.color = new Color(1f, 0.96f, 0.9f);
            key.transform.rotation = Quaternion.Euler(25f, 160f, 0f);
            var rim = new GameObject("PortraitRim").AddComponent<Light>();
            rim.type = LightType.Directional;
            rim.intensity = 0.8f;
            rim.color = new Color(0.6f, 0.75f, 1f);
            rim.transform.rotation = Quaternion.Euler(20f, -30f, 0f);

            var rt = RenderTexture.GetTemporary(size, size, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB, 4);
            cam.targetTexture = rt;
            cam.Render();

            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = model.name + "_Portrait", wrapMode = TextureWrapMode.Clamp };
            tex.ReadPixels(new Rect(0, 0, size, size), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;

            cam.targetTexture = null;
            RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(camGo);
            Object.DestroyImmediate(key.gameObject);
            Object.DestroyImmediate(rim.gameObject);
            Object.DestroyImmediate(model);
            return tex;
        }
    }
}
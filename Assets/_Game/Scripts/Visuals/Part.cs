using UnityEngine;
using UnityEngine.Rendering;

namespace ItsCatTime.Visuals
{
    public static class Part
    {
        public static Transform Pivot(Transform parent, string name, Vector3 localPos, Vector3 euler = default)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(euler);
            return go.transform;
        }

        public static GameObject Prim(Transform parent, PrimitiveType type, Vector3 localPos, Vector3 scale, Material mat,
            Vector3 euler = default, string name = null, bool shadows = true)
        {
            var go = GameObject.CreatePrimitive(type);
            if (name != null) go.name = name;
            StripCollider(go);
            Place(go.transform, parent, localPos, scale, euler);
            Paint(go, mat, shadows);
            return go;
        }

        public static GameObject Mesh(Transform parent, Mesh mesh, Vector3 localPos, Vector3 scale, Material mat,
            Vector3 euler = default, string name = null, bool shadows = true)
        {
            var go = new GameObject(name ?? mesh.name);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>();
            Place(go.transform, parent, localPos, scale, euler);
            Paint(go, mat, shadows);
            return go;
        }

        static void Place(Transform t, Transform parent, Vector3 localPos, Vector3 scale, Vector3 euler)
        {
            t.SetParent(parent, false);
            t.localPosition = localPos;
            t.localRotation = Quaternion.Euler(euler);
            t.localScale = scale;
        }

        static void Paint(GameObject go, Material mat, bool shadows)
        {
            var r = go.GetComponent<Renderer>();
            if (r == null) return;
            r.sharedMaterial = mat;
            r.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            r.receiveShadows = true;
        }

        public static void StripCollider(GameObject go)
        {
            var col = go.GetComponent<Collider>();
            if (col == null) return;
            if (Application.isPlaying) Object.Destroy(col);
            else Object.DestroyImmediate(col);
        }

        public static void SafeDestroy(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Object.Destroy(o);
            else Object.DestroyImmediate(o);
        }
    }
}
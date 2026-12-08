using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ItsCatTime.Visuals
{
    public static class MeshKit
    {
        const string GeneratedDir = "Assets/_Game/Meshes/Generated";
        static readonly Dictionary<string, Mesh> Cache = new Dictionary<string, Mesh>();

        public static Mesh Cone(int segments = 16) => Get($"cone_{segments}", () => BuildCone(segments));
        public static Mesh Torus(float minorRatio = 0.25f, int segments = 24, int sides = 10) =>
            Get($"torus_{minorRatio:0.00}_{segments}_{sides}", () => BuildTorus(minorRatio, segments, sides));
        public static Mesh Ring(float innerRatio = 0.85f, int segments = 64) =>
            Get($"ring_{innerRatio:0.00}_{segments}", () => BuildRing(innerRatio, segments));
        public static Mesh Disc(int segments = 48) => Get($"disc_{segments}", () => BuildRing(0f, segments));

        static Mesh Get(string key, System.Func<Mesh> create)
        {
            if (Cache.TryGetValue(key, out var m) && m != null) return m;
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                string path = $"{GeneratedDir}/{key}.asset";
                var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (existing != null)
                {
                    Cache[key] = existing;
                    return existing;
                }
                VisualLibrary.EnsureFolder(GeneratedDir);
                var created = create();
                created.name = key;
                AssetDatabase.CreateAsset(created, path);
                Cache[key] = created;
                return created;
            }
#endif
            var mesh = create();
            mesh.name = key;
            Cache[key] = mesh;
            return mesh;
        }

        static Mesh BuildCone(int seg)
        {
            var verts = new List<Vector3>();
            var tris = new List<int>();
            for (int i = 0; i < seg; i++)
            {
                float a0 = i / (float)seg * Mathf.PI * 2f;
                float a1 = (i + 1) / (float)seg * Mathf.PI * 2f;
                var p0 = new Vector3(Mathf.Cos(a0) * 0.5f, 0f, Mathf.Sin(a0) * 0.5f);
                var p1 = new Vector3(Mathf.Cos(a1) * 0.5f, 0f, Mathf.Sin(a1) * 0.5f);
                var tip = new Vector3(0f, 1f, 0f);
                int b = verts.Count;
                verts.Add(p0); verts.Add(tip); verts.Add(p1);
                tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
                b = verts.Count;
                verts.Add(p0); verts.Add(p1); verts.Add(Vector3.zero);
                tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
            }
            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        static Mesh BuildTorus(float minorRatio, int seg, int sides)
        {
            float major = 0.5f;
            float minor = 0.5f * minorRatio;
            var verts = new Vector3[(seg + 1) * (sides + 1)];
            var normals = new Vector3[verts.Length];
            var tris = new List<int>();
            for (int i = 0; i <= seg; i++)
            {
                float u = i / (float)seg * Mathf.PI * 2f;
                var center = new Vector3(Mathf.Cos(u) * major, 0f, Mathf.Sin(u) * major);
                for (int j = 0; j <= sides; j++)
                {
                    float v = j / (float)sides * Mathf.PI * 2f;
                    var n = new Vector3(Mathf.Cos(u) * Mathf.Cos(v), Mathf.Sin(v), Mathf.Sin(u) * Mathf.Cos(v));
                    int idx = i * (sides + 1) + j;
                    verts[idx] = center + n * minor;
                    normals[idx] = n;
                }
            }
            for (int i = 0; i < seg; i++)
            {
                for (int j = 0; j < sides; j++)
                {
                    int a = i * (sides + 1) + j;
                    int b = (i + 1) * (sides + 1) + j;
                    tris.Add(a); tris.Add(a + 1); tris.Add(b);
                    tris.Add(b); tris.Add(a + 1); tris.Add(b + 1);
                }
            }
            var mesh = new Mesh { vertices = verts, normals = normals };
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static Mesh BuildRing(float inner, int seg)
        {
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            for (int i = 0; i <= seg; i++)
            {
                float a = i / (float)seg * Mathf.PI * 2f;
                var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                verts.Add(dir * 0.5f * inner);
                verts.Add(dir * 0.5f);
                uvs.Add(new Vector2(i / (float)seg, 0f));
                uvs.Add(new Vector2(i / (float)seg, 1f));
            }
            for (int i = 0; i < seg; i++)
            {
                int a = i * 2;
                tris.Add(a); tris.Add(a + 2); tris.Add(a + 1);
                tris.Add(a + 1); tris.Add(a + 2); tris.Add(a + 3);
            }
            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
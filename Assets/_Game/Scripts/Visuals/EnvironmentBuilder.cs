using System.Collections.Generic;
using ItsCatTime.Core;
using UnityEngine;

namespace ItsCatTime.Visuals
{
    public static class EnvironmentBuilder
    {
        public const float HalfWidth = 15f;
        public const float HalfLength = 10f;
        const float RoadWidth = 1.8f;

        public static readonly Vector3[] PathPoints =
        {
            new Vector3(10f, 0f, 12f),
            new Vector3(10f, 0f, 6f),
            new Vector3(-10f, 0f, 6f),
            new Vector3(-10f, 0f, 0.5f),
            new Vector3(10f, 0f, 0.5f),
            new Vector3(10f, 0f, -5f),
            new Vector3(-15.6f, 0f, -5f),
        };

        public static readonly Vector3[] PadPoints =
        {
            new Vector3(-12f, 0f, 8.6f), new Vector3(-6f, 0f, 8.6f), new Vector3(-1f, 0f, 8.6f), new Vector3(4f, 0f, 8.6f),
            new Vector3(-7.5f, 0f, 3.25f), new Vector3(-3f, 0f, 3.25f), new Vector3(1.5f, 0f, 3.25f), new Vector3(6f, 0f, 3.25f), new Vector3(12.5f, 0f, 3.25f),
            new Vector3(-12.5f, 0f, -2.25f), new Vector3(-6f, 0f, -2.25f), new Vector3(-1.5f, 0f, -2.25f), new Vector3(3f, 0f, -2.25f), new Vector3(7.5f, 0f, -2.25f),
            new Vector3(-11f, 0f, -7.7f), new Vector3(12.5f, 0f, -7.7f),
        };

        static readonly Vector3 GatePos = new Vector3(10f, 0f, 10.7f);
        static readonly Vector3 HousePos = new Vector3(-17.3f, 0f, -5f);
        static readonly float HouseYaw = 90f;

        public static void Build(Transform root)
        {
            Ground(root);
            Road(root);
            Gate(root);
            CatHouse(root);
            Lamps(root);
            Decor(root);
        }

        static void Ground(Transform root)
        {
            var g = Part.Pivot(root, "Ground", Vector3.zero);
            Part.Prim(g, PrimitiveType.Cube, new Vector3(0f, -0.35f, 0f), new Vector3(90f, 0.4f, 90f), VisualLibrary.Opaque(new Color(0.3f, 0.5f, 0.3f), 0.05f), name: "Meadow", shadows: false);

            var greens = new[]
            {
                VisualLibrary.Opaque(new Color(0.42f, 0.65f, 0.35f), 0.08f),
                VisualLibrary.Opaque(new Color(0.38f, 0.6f, 0.32f), 0.08f),
                VisualLibrary.Opaque(new Color(0.45f, 0.68f, 0.37f), 0.08f),
                VisualLibrary.Opaque(new Color(0.36f, 0.57f, 0.3f), 0.08f),
            };
            var rng = new System.Random(11);
            for (int ix = 0; ix < (int)HalfWidth; ix++)
            {
                for (int iz = 0; iz < (int)HalfLength; iz++)
                {
                    float x = -HalfWidth + 1f + ix * 2f;
                    float z = -HalfLength + 1f + iz * 2f;
                    int pick = ((ix + iz) % 2 == 0 ? 0 : 1) + (rng.NextDouble() < 0.25 ? 2 : 0);
                    Part.Prim(g, PrimitiveType.Cube, new Vector3(x, -0.1f, z), new Vector3(2f, 0.2f, 2f), greens[pick], name: "Tile", shadows: false);
                }
            }

            var edge = VisualLibrary.Opaque(new Color(0.36f, 0.27f, 0.2f), 0.1f);
            Part.Prim(g, PrimitiveType.Cube, new Vector3(0f, -0.25f, HalfLength + 0.15f), new Vector3(HalfWidth * 2f + 0.6f, 0.5f, 0.3f), edge, name: "EdgeN", shadows: false);
            Part.Prim(g, PrimitiveType.Cube, new Vector3(0f, -0.25f, -HalfLength - 0.15f), new Vector3(HalfWidth * 2f + 0.6f, 0.5f, 0.3f), edge, name: "EdgeS", shadows: false);
            Part.Prim(g, PrimitiveType.Cube, new Vector3(HalfWidth + 0.15f, -0.25f, 0f), new Vector3(0.3f, 0.5f, HalfLength * 2f), edge, name: "EdgeE", shadows: false);
            Part.Prim(g, PrimitiveType.Cube, new Vector3(-HalfWidth - 0.15f, -0.25f, 0f), new Vector3(0.3f, 0.5f, HalfLength * 2f), edge, name: "EdgeW", shadows: false);
        }

        static void Road(Transform root)
        {
            var r = Part.Pivot(root, "Road", Vector3.zero);
            var stone = VisualLibrary.Opaque(new Color(0.8f, 0.69f, 0.52f), 0.12f);
            var curb = VisualLibrary.Opaque(new Color(0.56f, 0.44f, 0.33f), 0.1f);
            var print = VisualLibrary.Opaque(new Color(0.66f, 0.55f, 0.4f), 0.1f);

            for (int i = 1; i < PathPoints.Length; i++)
            {
                var a = PathPoints[i - 1];
                var b = PathPoints[i];
                var mid = (a + b) * 0.5f;
                float len = Vector3.Distance(a, b);
                float yaw = Mathf.Atan2(b.x - a.x, b.z - a.z) * Mathf.Rad2Deg;
                Part.Prim(r, PrimitiveType.Cube, mid + Vector3.up * 0.015f, new Vector3(RoadWidth + 0.4f, 0.05f, len + RoadWidth + 0.4f), curb, new Vector3(0f, yaw, 0f), "Curb", false);
                Part.Prim(r, PrimitiveType.Cube, mid + Vector3.up * 0.04f, new Vector3(RoadWidth, 0.05f, len + RoadWidth), stone, new Vector3(0f, yaw, 0f), "Path", false);
            }

            float total = 0f;
            for (int i = 1; i < PathPoints.Length; i++) total += Vector3.Distance(PathPoints[i - 1], PathPoints[i]);
            int step = 0;
            for (float d = 2.5f; d < total - 1f; d += 1.35f, step++)
            {
                var p = Evaluate(d, out var dir);
                if (Mathf.Abs(p.z) > HalfLength - 0.5f) continue;
                var side = Vector3.Cross(Vector3.up, dir).normalized * (step % 2 == 0 ? 0.22f : -0.22f);
                PawPrint(r, p + side + Vector3.up * 0.068f, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg, print);
            }
        }

        static void PawPrint(Transform parent, Vector3 pos, float yaw, Material mat)
        {
            var p = Part.Pivot(parent, "PawPrint", pos, new Vector3(0f, yaw, 0f));
            var disc = MeshKit.Disc(16);
            Part.Mesh(p, disc, Vector3.zero, new Vector3(0.2f, 1f, 0.17f), mat, name: "Pad", shadows: false);
            Part.Mesh(p, disc, new Vector3(-0.1f, 0f, 0.13f), new Vector3(0.07f, 1f, 0.08f), mat, name: "Toe", shadows: false);
            Part.Mesh(p, disc, new Vector3(-0.035f, 0f, 0.17f), new Vector3(0.07f, 1f, 0.08f), mat, name: "Toe", shadows: false);
            Part.Mesh(p, disc, new Vector3(0.035f, 0f, 0.17f), new Vector3(0.07f, 1f, 0.08f), mat, name: "Toe", shadows: false);
            Part.Mesh(p, disc, new Vector3(0.1f, 0f, 0.13f), new Vector3(0.07f, 1f, 0.08f), mat, name: "Toe", shadows: false);
        }

        public static Vector3 Evaluate(float distance, out Vector3 dir)
        {
            for (int i = 1; i < PathPoints.Length; i++)
            {
                var a = PathPoints[i - 1];
                var b = PathPoints[i];
                float len = Vector3.Distance(a, b);
                if (distance <= len)
                {
                    dir = (b - a).normalized;
                    return Vector3.Lerp(a, b, distance / len);
                }
                distance -= len;
            }
            dir = (PathPoints[PathPoints.Length - 1] - PathPoints[PathPoints.Length - 2]).normalized;
            return PathPoints[PathPoints.Length - 1];
        }

        static void Gate(Transform root)
        {
            var g = Part.Pivot(root, "HumanGate", GatePos);
            var brick = VisualLibrary.Opaque(new Color(0.62f, 0.3f, 0.26f), 0.15f);
            var brickDark = VisualLibrary.Opaque(new Color(0.45f, 0.2f, 0.18f), 0.15f);
            var sign = VisualLibrary.Opaque(new Color(0.18f, 0.16f, 0.22f), 0.3f);
            var warn = VisualLibrary.Emissive(new Color(1f, 0.3f, 0.25f), 2f);
            for (int side = -1; side <= 1; side += 2)
            {
                Part.Prim(g, PrimitiveType.Cube, new Vector3(side * 1.5f, 1.2f, 0f), new Vector3(0.55f, 2.4f, 0.55f), brick, name: "Pillar");
                Part.Prim(g, PrimitiveType.Cube, new Vector3(side * 1.5f, 2.5f, 0f), new Vector3(0.7f, 0.2f, 0.7f), brickDark, name: "PillarCap");
                Part.Prim(g, PrimitiveType.Sphere, new Vector3(side * 1.5f, 2.75f, 0f), Vector3.one * 0.3f, warn, name: "Beacon", shadows: false).AddComponent<Pulse>().Amount = 0.2f;
            }
            Part.Prim(g, PrimitiveType.Cube, new Vector3(0f, 2.15f, 0f), new Vector3(3.6f, 0.5f, 0.45f), brickDark, name: "Beam");
            Part.Prim(g, PrimitiveType.Cube, new Vector3(0f, 2.15f, -0.24f), new Vector3(2.6f, 0.36f, 0.04f), sign, name: "Sign");
            for (int i = 0; i < 5; i++)
                Part.Prim(g, PrimitiveType.Cube, new Vector3(-1f + i * 0.5f, 2.15f, -0.27f), new Vector3(0.22f, 0.28f, 0.02f), warn, new Vector3(0f, 0f, 30f), "Stripe", false);

            var portal = Part.Mesh(g, MeshKit.Ring(0.75f), new Vector3(0f, 0.08f, -0.9f), new Vector3(2.4f, 1f, 2.4f), VisualLibrary.Emissive(new Color(1f, 0.35f, 0.3f), 1.6f), name: "SpawnRing", shadows: false);
            portal.AddComponent<Pulse>().Amount = 0.08f;

            var fence = VisualLibrary.Opaque(new Color(0.95f, 0.93f, 0.88f), 0.2f);
            float fenceZ = HalfLength - 0.25f;
            for (float x = -HalfWidth + 0.4f; x <= HalfWidth - 0.3f; x += 0.7f)
            {
                if (Mathf.Abs(x - GatePos.x) < 2.1f) continue;
                Part.Prim(root, PrimitiveType.Cube, new Vector3(x, 0.45f, fenceZ), new Vector3(0.14f, 0.9f, 0.08f), fence, name: "Picket");
            }
            float leftEnd = GatePos.x - 2f;
            float rightStart = GatePos.x + 2f;
            Part.Prim(root, PrimitiveType.Cube, new Vector3((-HalfWidth + leftEnd) * 0.5f, 0.6f, fenceZ), new Vector3(leftEnd + HalfWidth, 0.08f, 0.05f), fence, name: "RailW");
            Part.Prim(root, PrimitiveType.Cube, new Vector3((HalfWidth + rightStart) * 0.5f, 0.6f, fenceZ), new Vector3(HalfWidth - rightStart, 0.08f, 0.05f), fence, name: "RailE");
        }

        static void CatHouse(Transform root)
        {
            var h = Part.Pivot(root, "CatHouse", HousePos, new Vector3(0f, HouseYaw, 0f));
            var wall = VisualLibrary.Opaque(new Color(1f, 0.92f, 0.78f), 0.15f);
            var roof = VisualLibrary.Opaque(new Color(0.9f, 0.38f, 0.32f), 0.25f);
            var wood = VisualLibrary.Opaque(new Color(0.5f, 0.32f, 0.2f), 0.2f);
            var dark = VisualLibrary.Opaque(new Color(0.12f, 0.1f, 0.14f), 0.4f);
            var glow = VisualLibrary.Emissive(new Color(1f, 0.82f, 0.45f), 1.6f);
            var fish = VisualLibrary.Opaque(new Color(1f, 0.6f, 0.25f), 0.5f);

            Part.Prim(h, PrimitiveType.Cube, new Vector3(0f, 0.9f, 0f), new Vector3(3.4f, 1.8f, 2.2f), wall, name: "Walls");
            var roofMesh = Part.Mesh(h, MeshKit.Cone(4), new Vector3(0f, 1.8f, 0f), new Vector3(5f, 1.7f, 3.3f), roof, new Vector3(0f, 45f, 0f), "Roof");
            roofMesh.transform.localScale = new Vector3(5.2f, 1.6f, 5.2f);
            roofMesh.transform.localRotation = Quaternion.Euler(0f, 45f, 0f);
            Part.Prim(h, PrimitiveType.Cube, new Vector3(1f, 2.6f, -0.3f), new Vector3(0.4f, 0.9f, 0.4f), wood, name: "Chimney");

            var door = Part.Pivot(h, "Door", new Vector3(0f, 0f, 1.11f));
            Part.Prim(door, PrimitiveType.Cube, new Vector3(0f, 0.5f, 0f), new Vector3(0.75f, 1f, 0.04f), dark, name: "DoorFrame");
            Part.Prim(door, PrimitiveType.Cylinder, new Vector3(0f, 1f, 0f), new Vector3(0.75f, 0.02f, 0.75f), dark, new Vector3(90f, 0f, 0f), "DoorArch");
            for (int side = -1; side <= 1; side += 2)
            {
                Part.Mesh(h, MeshKit.Disc(24), new Vector3(side * 1.1f, 1.1f, 1.115f), new Vector3(0.6f, 1f, 0.6f), glow, new Vector3(-90f, 0f, 0f), "Window", false);
                Part.Mesh(h, MeshKit.Torus(0.18f), new Vector3(side * 1.1f, 1.1f, 1.12f), new Vector3(0.66f, 0.66f, 0.66f), wood, new Vector3(-90f, 0f, 0f), "WindowFrame");
            }

            var sign = Part.Pivot(h, "FishSign", new Vector3(0f, 1.55f, 1.16f));
            Part.Prim(sign, PrimitiveType.Capsule, Vector3.zero, new Vector3(0.22f, 0.32f, 0.08f), fish, new Vector3(0f, 0f, 90f), "FishBody");
            Part.Mesh(sign, MeshKit.Cone(4), new Vector3(-0.38f, 0f, 0f), new Vector3(0.24f, 0.2f, 0.05f), fish, new Vector3(0f, 0f, 90f), "FishTail");
            Part.Prim(sign, PrimitiveType.Sphere, new Vector3(0.2f, 0.04f, 0.04f), Vector3.one * 0.05f, dark, name: "FishEye");

            var bowl = VisualLibrary.Opaque(new Color(0.35f, 0.65f, 0.95f), 0.6f);
            for (int side = -1; side <= 1; side += 2)
            {
                var b = Part.Pivot(h, "Bowl", new Vector3(side * 2.3f, 0f, 1.1f));
                Part.Mesh(b, MeshKit.Torus(0.35f), new Vector3(0f, 0.08f, 0f), new Vector3(0.5f, 0.35f, 0.5f), bowl, name: "Rim");
                Part.Mesh(b, MeshKit.Disc(20), new Vector3(0f, 0.1f, 0f), new Vector3(0.38f, 1f, 0.38f), side < 0 ? VisualLibrary.Opaque(new Color(0.75f, 0.45f, 0.25f), 0.2f) : VisualLibrary.Opaque(new Color(0.6f, 0.85f, 1f), 0.9f), name: "Food", shadows: false);
            }

            var end = PathPoints[PathPoints.Length - 1];
            var homeRing = Part.Mesh(root, MeshKit.Ring(0.8f), new Vector3(end.x + 0.6f, 0.08f, end.z), new Vector3(2.4f, 1f, 2.4f), VisualLibrary.Emissive(new Color(0.45f, 0.9f, 1f), 1.4f), name: "HomeRing", shadows: false);
            homeRing.AddComponent<Pulse>().Amount = 0.06f;
        }

        static void Lamps(Transform root)
        {
            var spots = new[]
            {
                new Vector3(-11.8f, 0f, 4.5f), new Vector3(11.8f, 0f, -1.5f), new Vector3(-13.6f, 0f, -6.9f),
                new Vector3(8f, 0f, 8.4f), new Vector3(-14.4f, 0f, -3.2f),
            };
            var metal = VisualLibrary.Opaque(new Color(0.18f, 0.2f, 0.26f), 0.6f, 0.4f);
            var bulb = VisualLibrary.Emissive(new Color(1f, 0.86f, 0.55f), 2.2f);
            foreach (var s in spots)
            {
                var l = Part.Pivot(root, "Lamp", s);
                Part.Prim(l, PrimitiveType.Cylinder, new Vector3(0f, 0.05f, 0f), new Vector3(0.3f, 0.05f, 0.3f), metal, name: "Base");
                Part.Prim(l, PrimitiveType.Cylinder, new Vector3(0f, 1.1f, 0f), new Vector3(0.08f, 1.1f, 0.08f), metal, name: "Pole");
                Part.Prim(l, PrimitiveType.Sphere, new Vector3(0f, 2.3f, 0f), Vector3.one * 0.32f, bulb, name: "Bulb", shadows: false);
                Part.Mesh(l, MeshKit.Cone(10), new Vector3(0f, 2.38f, 0f), new Vector3(0.5f, 0.25f, 0.5f), metal, name: "Shade");
            }
        }

        static void Decor(Transform root)
        {
            var d = Part.Pivot(root, "Decor", Vector3.zero);
            var rng = new System.Random(7);
            var placed = new List<Vector3>();

            float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);

            for (int i = 0; i < 260 && placed.Count < 46; i++)
            {
                var p = new Vector3(R(-HalfWidth + 0.6f, HalfWidth - 0.6f), 0f, R(-HalfLength + 0.8f, HalfLength - 1f));
                if (!IsFree(p, placed, 1.25f)) continue;
                placed.Add(p);
                double roll = rng.NextDouble();
                float yaw = R(0f, 360f);
                float s = R(0.8f, 1.2f);
                if (roll < 0.22) RoundTree(d, p, yaw, s * 0.85f, rng);
                else if (roll < 0.34) PineTree(d, p, yaw, s * 0.85f);
                else if (roll < 0.58) Bush(d, p, yaw, s, rng);
                else if (roll < 0.7) Rock(d, p, yaw, s);
                else if (roll < 0.9) Flowers(d, p, rng);
                else YarnBall(d, p, yaw, rng);
            }

            for (int i = 0; i < 140; i++)
            {
                float side = rng.NextDouble() < 0.5 ? -1f : 1f;
                Vector3 p = rng.NextDouble() < 0.6
                    ? new Vector3(side * R(HalfWidth + 0.9f, HalfWidth + 6f), 0f, R(-HalfLength - 4f, HalfLength + 4f))
                    : new Vector3(R(-HalfWidth - 6f, HalfWidth + 6f), 0f, side * R(HalfLength + 1f, HalfLength + 5f));
                if (Vector3.Distance(p, GatePos + new Vector3(0f, 0f, 1.5f)) < 3.2f) continue;
                if (Vector3.Distance(p, HousePos) < 4f || DistanceToPath(p) < 2f) continue;
                float yaw = R(0f, 360f);
                float s = R(1f, 1.5f);
                double roll = rng.NextDouble();
                if (roll < 0.55) RoundTree(d, p, yaw, s, rng);
                else if (roll < 0.85) PineTree(d, p, yaw, s);
                else Bush(d, p, yaw, s, rng);
            }
        }

        static bool IsFree(Vector3 p, List<Vector3> placed, float minGap)
        {
            if (DistanceToPath(p) < RoadWidth * 0.5f + 1.1f) return false;
            foreach (var pad in PadPoints)
                if (Vector3.Distance(p, pad) < 1.5f) return false;
            if (Vector3.Distance(p, HousePos) < 3.2f) return false;
            if (Vector3.Distance(p, GatePos) < 2.6f) return false;
            foreach (var q in placed)
                if (Vector3.Distance(p, q) < minGap) return false;
            return true;
        }

        public static float DistanceToPath(Vector3 p)
        {
            float best = float.MaxValue;
            for (int i = 1; i < PathPoints.Length; i++)
            {
                var a = PathPoints[i - 1];
                var b = PathPoints[i];
                var ab = b - a;
                float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude);
                best = Mathf.Min(best, Vector3.Distance(p, a + ab * t));
            }
            return best;
        }

        static void RoundTree(Transform parent, Vector3 p, float yaw, float s, System.Random rng)
        {
            var t = Part.Pivot(parent, "Tree", p, new Vector3(0f, yaw, 0f));
            t.localScale = Vector3.one * s;
            var trunk = VisualLibrary.Opaque(new Color(0.48f, 0.32f, 0.22f), 0.1f);
            Color baseGreen = rng.NextDouble() < 0.5 ? new Color(0.3f, 0.6f, 0.32f) : new Color(0.38f, 0.66f, 0.3f);
            var leaf = VisualLibrary.Opaque(baseGreen, 0.12f);
            var leafLight = VisualLibrary.Opaque(Color.Lerp(baseGreen, new Color(0.7f, 0.9f, 0.4f), 0.3f), 0.12f);
            Part.Prim(t, PrimitiveType.Cylinder, new Vector3(0f, 0.55f, 0f), new Vector3(0.24f, 0.55f, 0.24f), trunk, name: "Trunk");
            Part.Prim(t, PrimitiveType.Sphere, new Vector3(0f, 1.55f, 0f), new Vector3(1.4f, 1.25f, 1.4f), leaf, name: "Crown");
            Part.Prim(t, PrimitiveType.Sphere, new Vector3(0.38f, 1.85f, 0.2f), new Vector3(0.85f, 0.8f, 0.85f), leafLight, name: "CrownTop");
            Part.Prim(t, PrimitiveType.Sphere, new Vector3(-0.4f, 1.35f, -0.15f), new Vector3(0.8f, 0.7f, 0.8f), leaf, name: "CrownSide");
        }

        static void PineTree(Transform parent, Vector3 p, float yaw, float s)
        {
            var t = Part.Pivot(parent, "Pine", p, new Vector3(0f, yaw, 0f));
            t.localScale = Vector3.one * s;
            var trunk = VisualLibrary.Opaque(new Color(0.42f, 0.28f, 0.2f), 0.1f);
            var needle = VisualLibrary.Opaque(new Color(0.2f, 0.48f, 0.35f), 0.15f);
            var needleLight = VisualLibrary.Opaque(new Color(0.26f, 0.56f, 0.38f), 0.15f);
            Part.Prim(t, PrimitiveType.Cylinder, new Vector3(0f, 0.3f, 0f), new Vector3(0.2f, 0.3f, 0.2f), trunk, name: "Trunk");
            Part.Mesh(t, MeshKit.Cone(9), new Vector3(0f, 0.5f, 0f), new Vector3(1.4f, 1.1f, 1.4f), needle, name: "Tier1");
            Part.Mesh(t, MeshKit.Cone(9), new Vector3(0f, 1.1f, 0f), new Vector3(1.1f, 0.95f, 1.1f), needleLight, name: "Tier2");
            Part.Mesh(t, MeshKit.Cone(9), new Vector3(0f, 1.65f, 0f), new Vector3(0.75f, 0.8f, 0.75f), needle, name: "Tier3");
        }

        static void Bush(Transform parent, Vector3 p, float yaw, float s, System.Random rng)
        {
            var b = Part.Pivot(parent, "Bush", p, new Vector3(0f, yaw, 0f));
            b.localScale = Vector3.one * s;
            var leaf = VisualLibrary.Opaque(new Color(0.28f, 0.55f, 0.3f), 0.15f);
            var leaf2 = VisualLibrary.Opaque(new Color(0.34f, 0.62f, 0.32f), 0.15f);
            Part.Prim(b, PrimitiveType.Sphere, new Vector3(0f, 0.25f, 0f), new Vector3(0.7f, 0.55f, 0.7f), leaf, name: "Lobe");
            Part.Prim(b, PrimitiveType.Sphere, new Vector3(0.32f, 0.2f, 0.1f), new Vector3(0.5f, 0.42f, 0.5f), leaf2, name: "Lobe");
            Part.Prim(b, PrimitiveType.Sphere, new Vector3(-0.28f, 0.18f, -0.08f), new Vector3(0.48f, 0.4f, 0.48f), leaf2, name: "Lobe");
            if (rng.NextDouble() < 0.5)
            {
                var berry = VisualLibrary.Opaque(new Color(0.95f, 0.3f, 0.35f), 0.6f);
                Part.Prim(b, PrimitiveType.Sphere, new Vector3(0.1f, 0.48f, 0.25f), Vector3.one * 0.08f, berry, name: "Berry", shadows: false);
                Part.Prim(b, PrimitiveType.Sphere, new Vector3(-0.2f, 0.4f, 0.28f), Vector3.one * 0.07f, berry, name: "Berry", shadows: false);
            }
        }

        static void Rock(Transform parent, Vector3 p, float yaw, float s)
        {
            var r = Part.Pivot(parent, "Rock", p, new Vector3(0f, yaw, 0f));
            r.localScale = Vector3.one * s;
            var stone = VisualLibrary.Opaque(new Color(0.62f, 0.64f, 0.68f), 0.25f);
            var stoneDark = VisualLibrary.Opaque(new Color(0.5f, 0.52f, 0.57f), 0.25f);
            Part.Prim(r, PrimitiveType.Sphere, new Vector3(0f, 0.12f, 0f), new Vector3(0.6f, 0.35f, 0.5f), stone, new Vector3(10f, 0f, 8f), "Stone");
            Part.Prim(r, PrimitiveType.Sphere, new Vector3(0.3f, 0.08f, 0.15f), new Vector3(0.32f, 0.22f, 0.3f), stoneDark, new Vector3(-6f, 30f, 0f), "Pebble");
        }

        static void Flowers(Transform parent, Vector3 p, System.Random rng)
        {
            var f = Part.Pivot(parent, "Flowers", p);
            var stem = VisualLibrary.Opaque(new Color(0.25f, 0.5f, 0.25f), 0.1f);
            var colors = new[]
            {
                new Color(1f, 0.55f, 0.7f), new Color(1f, 0.88f, 0.35f), new Color(0.98f, 0.98f, 1f), new Color(0.7f, 0.6f, 1f),
            };
            var head = VisualLibrary.Opaque(colors[rng.Next(colors.Length)], 0.3f);
            var center = VisualLibrary.Opaque(new Color(1f, 0.8f, 0.3f), 0.3f);
            for (int i = 0; i < 5; i++)
            {
                var o = new Vector3((float)rng.NextDouble() - 0.5f, 0f, (float)rng.NextDouble() - 0.5f) * 0.7f;
                float h = 0.15f + (float)rng.NextDouble() * 0.12f;
                Part.Prim(f, PrimitiveType.Cylinder, o + new Vector3(0f, h * 0.5f, 0f), new Vector3(0.02f, h * 0.5f, 0.02f), stem, name: "Stem", shadows: false);
                Part.Prim(f, PrimitiveType.Sphere, o + new Vector3(0f, h, 0f), new Vector3(0.12f, 0.05f, 0.12f), head, name: "Petals", shadows: false);
                Part.Prim(f, PrimitiveType.Sphere, o + new Vector3(0f, h + 0.02f, 0f), Vector3.one * 0.04f, center, name: "Center", shadows: false);
            }
        }

        static void YarnBall(Transform parent, Vector3 p, float yaw, System.Random rng)
        {
            var y = Part.Pivot(parent, "Yarn", p + Vector3.up * 0.16f, new Vector3(0f, yaw, 0f));
            var colors = new[] { new Color(1f, 0.45f, 0.55f), new Color(0.5f, 0.75f, 1f), new Color(1f, 0.8f, 0.3f) };
            var c = colors[rng.Next(colors.Length)];
            var ball = VisualLibrary.Opaque(c, 0.1f);
            var line = VisualLibrary.Opaque(c * 0.8f, 0.1f);
            Part.Prim(y, PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.32f, ball, name: "Ball");
            Part.Mesh(y, MeshKit.Torus(0.08f), Vector3.zero, Vector3.one * 0.33f, line, new Vector3(0f, 0f, 60f), "Wrap");
            Part.Mesh(y, MeshKit.Torus(0.08f), Vector3.zero, Vector3.one * 0.33f, line, new Vector3(60f, 0f, -30f), "Wrap");
            Part.Prim(y, PrimitiveType.Cube, new Vector3(0.3f, -0.15f, 0.1f), new Vector3(0.4f, 0.015f, 0.025f), line, new Vector3(0f, 25f, 0f), "Thread", false);
        }

        public static BuildPad CreatePad(Transform parent, Vector3 pos)
        {
            var root = new GameObject("BuildPad");
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.25f, 0f);
            col.size = new Vector3(1.4f, 0.5f, 1.4f);

            var stoneDark = VisualLibrary.Opaque(new Color(0.5f, 0.53f, 0.62f), 0.3f);
            var stone = VisualLibrary.Opaque(new Color(0.74f, 0.77f, 0.85f), 0.35f);
            var emblem = VisualLibrary.Opaque(new Color(0.6f, 0.64f, 0.74f), 0.3f);
            Part.Prim(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.05f, 0f), new Vector3(1.3f, 0.06f, 1.3f), stoneDark, name: "Base");
            var top = Part.Prim(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.12f, 0f), new Vector3(1.08f, 0.03f, 1.08f), stone, name: "Top");
            var disc = MeshKit.Disc(20);
            var e = Part.Pivot(root.transform, "Emblem", new Vector3(0f, 0.155f, -0.05f));
            Part.Mesh(e, disc, Vector3.zero, new Vector3(0.36f, 1f, 0.3f), emblem, name: "Pad", shadows: false);
            Part.Mesh(e, disc, new Vector3(-0.19f, 0f, 0.23f), new Vector3(0.12f, 1f, 0.15f), emblem, name: "Toe", shadows: false);
            Part.Mesh(e, disc, new Vector3(-0.065f, 0f, 0.31f), new Vector3(0.12f, 1f, 0.15f), emblem, name: "Toe", shadows: false);
            Part.Mesh(e, disc, new Vector3(0.065f, 0f, 0.31f), new Vector3(0.12f, 1f, 0.15f), emblem, name: "Toe", shadows: false);
            Part.Mesh(e, disc, new Vector3(0.19f, 0f, 0.23f), new Vector3(0.12f, 1f, 0.15f), emblem, name: "Toe", shadows: false);
            var glow = Part.Mesh(root.transform, MeshKit.Ring(0.7f), new Vector3(0f, 0.17f, 0f), new Vector3(1.75f, 1f, 1.75f), VisualLibrary.Fade(new Color(1f, 1f, 1f, 1f), 0f), name: "Glow", shadows: false);

            var pad = root.AddComponent<BuildPad>();
            pad.Bind(glow.GetComponent<Renderer>(), top.GetComponent<Renderer>(), e);
            return pad;
        }
    }
}
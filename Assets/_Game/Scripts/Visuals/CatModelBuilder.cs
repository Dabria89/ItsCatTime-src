using ItsCatTime.Data;
using UnityEngine;

namespace ItsCatTime.Visuals
{
    public static class CatModelBuilder
    {
        static readonly Color Fur = new Color(0.075f, 0.072f, 0.09f);
        static readonly Color FurSoft = new Color(0.14f, 0.135f, 0.165f);
        static readonly Color Pink = new Color(1f, 0.56f, 0.66f);
        static readonly Color WhiskerColor = new Color(0.88f, 0.88f, 0.92f);

        struct Look
        {
            public Color Eye;
            public Color EyeRight;
            public bool SlitPupils;
            public float BodyWidth;
            public float BodyHeight;
            public float HeadSize;
        }

        public static CatRig Build(TowerKind kind, Color accent)
        {
            var root = new GameObject($"Cat_{kind}");
            var rig = root.AddComponent<CatRig>();
            rig.Accent = accent;

            var look = LookFor(kind, accent);
            var fur = VisualLibrary.Opaque(Fur, 0.55f);
            var furSoft = VisualLibrary.Opaque(FurSoft, 0.4f);
            var pink = VisualLibrary.Opaque(Pink, 0.35f);

            var body = Part.Pivot(root.transform, "Body", Vector3.zero);
            rig.Body = body;

            float bw = look.BodyWidth;
            float bh = look.BodyHeight;
            Part.Prim(body, PrimitiveType.Sphere, new Vector3(0f, 0.36f * bh, -0.02f), new Vector3(0.6f * bw, 0.54f * bh, 0.74f), fur, name: "Torso");
            Part.Prim(body, PrimitiveType.Sphere, new Vector3(0f, 0.34f * bh, 0.2f), new Vector3(0.4f * bw, 0.42f * bh, 0.3f), furSoft, name: "Chest");

            Part.Prim(body, PrimitiveType.Sphere, new Vector3(-0.15f * bw, 0.07f, 0.26f), new Vector3(0.16f, 0.13f, 0.22f), fur, name: "PawFL");
            Part.Prim(body, PrimitiveType.Sphere, new Vector3(0.15f * bw, 0.07f, 0.26f), new Vector3(0.16f, 0.13f, 0.22f), fur, name: "PawFR");
            Part.Prim(body, PrimitiveType.Sphere, new Vector3(-0.22f * bw, 0.09f, -0.18f), new Vector3(0.22f, 0.16f, 0.28f), fur, name: "PawBL");
            Part.Prim(body, PrimitiveType.Sphere, new Vector3(0.22f * bw, 0.09f, -0.18f), new Vector3(0.22f, 0.16f, 0.28f), fur, name: "PawBR");
            Part.Prim(body, PrimitiveType.Sphere, new Vector3(-0.15f * bw, 0.03f, 0.33f), new Vector3(0.07f, 0.03f, 0.05f), pink, name: "BeanL");
            Part.Prim(body, PrimitiveType.Sphere, new Vector3(0.15f * bw, 0.03f, 0.33f), new Vector3(0.07f, 0.03f, 0.05f), pink, name: "BeanR");

            var head = Part.Pivot(body, "Head", new Vector3(0f, 0.74f * bh, 0.16f));
            rig.Head = head;
            float hs = look.HeadSize;
            Part.Prim(head, PrimitiveType.Sphere, Vector3.zero, new Vector3(0.62f, 0.54f, 0.56f) * hs, fur, name: "Skull");
            Part.Prim(head, PrimitiveType.Sphere, new Vector3(-0.2f, -0.09f, 0.07f) * hs, new Vector3(0.3f, 0.24f, 0.3f) * hs, fur, name: "CheekL");
            Part.Prim(head, PrimitiveType.Sphere, new Vector3(0.2f, -0.09f, 0.07f) * hs, new Vector3(0.3f, 0.24f, 0.3f) * hs, fur, name: "CheekR");
            Part.Prim(head, PrimitiveType.Sphere, new Vector3(0f, -0.11f, 0.22f) * hs, new Vector3(0.24f, 0.15f, 0.14f) * hs, furSoft, name: "Muzzle");
            Part.Prim(head, PrimitiveType.Sphere, new Vector3(0f, -0.055f, 0.285f) * hs, new Vector3(0.075f, 0.05f, 0.05f) * hs, pink, name: "Nose");

            rig.EarL = BuildEar(head, -1f, hs, fur, pink);
            rig.EarR = BuildEar(head, 1f, hs, fur, pink);

            rig.Eyes = new[]
            {
                BuildEye(head, -1f, hs, look.Eye, look.SlitPupils),
                BuildEye(head, 1f, hs, look.EyeRight, look.SlitPupils),
            };

            var whisker = VisualLibrary.Opaque(WhiskerColor, 0.2f);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int k = 0; k < 3; k++)
                {
                    Part.Prim(head, PrimitiveType.Cube,
                        new Vector3(side * 0.2f, -0.1f + k * 0.025f, 0.24f) * hs,
                        new Vector3(0.28f, 0.007f, 0.007f) * hs, whisker,
                        new Vector3(0f, side * -12f, side * (k - 1) * 9f), "Whisker", false);
                }
            }

            var tailRoot = Part.Pivot(body, "TailRoot", new Vector3(0f, 0.3f * bh, -0.36f));
            var tail = new Transform[6];
            Transform parent = tailRoot;
            for (int i = 0; i < tail.Length; i++)
            {
                var seg = Part.Pivot(parent, $"Tail{i}", i == 0 ? Vector3.zero : new Vector3(0f, 0.1f, 0f));
                float r = Mathf.Lerp(0.13f, 0.08f, i / (float)(tail.Length - 1));
                Part.Prim(seg, PrimitiveType.Sphere, new Vector3(0f, 0.05f, 0f), new Vector3(r, 0.14f, r), fur, name: "TailBone");
                tail[i] = seg;
                parent = seg;
            }
            rig.Tail = tail;

            rig.Muzzle = Part.Pivot(body, "Muzzle", new Vector3(0f, 0.6f, 0.45f));
            rig.TierRoot = Part.Pivot(root.transform, "Tier", Vector3.zero);

            Accessorize(kind, rig, body, head, tail[tail.Length - 1], hs, bh, accent);

            rig.Setup();
            return rig;
        }

        static Look LookFor(TowerKind kind, Color accent)
        {
            var look = new Look { Eye = accent, EyeRight = accent, SlitPupils = true, BodyWidth = 1f, BodyHeight = 1f, HeadSize = 1f };
            switch (kind)
            {
                case TowerKind.Whisker:
                    look.Eye = look.EyeRight = new Color(0.35f, 1f, 0.45f);
                    look.BodyWidth = 1.05f;
                    break;
                case TowerKind.Yarnie:
                    look.Eye = look.EyeRight = new Color(1f, 0.85f, 0.25f);
                    look.SlitPupils = false;
                    look.HeadSize = 1.06f;
                    break;
                case TowerKind.FrostMochi:
                    look.Eye = look.EyeRight = new Color(0.45f, 0.85f, 1f);
                    look.SlitPupils = false;
                    look.BodyWidth = 1.2f;
                    look.BodyHeight = 0.95f;
                    look.HeadSize = 1.08f;
                    break;
                case TowerKind.BoomBoom:
                    look.Eye = look.EyeRight = new Color(1f, 0.55f, 0.15f);
                    look.BodyWidth = 1.1f;
                    break;
                case TowerKind.Sparky:
                    look.Eye = look.EyeRight = new Color(0.78f, 0.5f, 1f);
                    look.BodyWidth = 0.95f;
                    break;
                case TowerKind.Nyx:
                    look.Eye = new Color(1f, 0.15f, 0.2f);
                    look.EyeRight = new Color(1f, 0.15f, 0.2f);
                    look.BodyWidth = 0.9f;
                    look.BodyHeight = 1.08f;
                    look.HeadSize = 0.96f;
                    break;
                case TowerKind.Duchess:
                    look.Eye = look.EyeRight = new Color(1f, 0.8f, 0.2f);
                    look.SlitPupils = false;
                    look.HeadSize = 1.04f;
                    break;
            }
            return look;
        }

        static Transform BuildEar(Transform head, float side, float hs, Material fur, Material pink)
        {
            var ear = Part.Pivot(head, side < 0 ? "EarL" : "EarR", new Vector3(side * 0.17f, 0.16f, -0.02f) * hs, new Vector3(-8f, 0f, side * -20f));
            Part.Mesh(ear, MeshKit.Cone(12), Vector3.zero, new Vector3(0.24f, 0.27f, 0.16f) * hs, fur, name: "EarOuter");
            Part.Mesh(ear, MeshKit.Cone(12), new Vector3(0f, 0.01f, 0.035f) * hs, new Vector3(0.14f, 0.19f, 0.07f) * hs, pink, name: "EarInner");
            return ear;
        }

        static Transform BuildEye(Transform head, float side, float hs, Color color, bool slit)
        {
            var eye = Part.Pivot(head, side < 0 ? "EyeL" : "EyeR", new Vector3(side * 0.13f, 0.03f, 0.235f) * hs, new Vector3(0f, side * 16f, 0f));
            Part.Prim(eye, PrimitiveType.Sphere, Vector3.zero, new Vector3(0.155f, 0.175f, 0.07f) * hs, VisualLibrary.Emissive(color, 0.55f), name: "Iris", shadows: false);
            var pupilScale = slit ? new Vector3(0.04f, 0.13f, 0.04f) : new Vector3(0.09f, 0.11f, 0.04f);
            Part.Prim(eye, PrimitiveType.Sphere, new Vector3(0f, 0f, 0.03f) * hs, pupilScale * hs, VisualLibrary.Opaque(new Color(0.02f, 0.02f, 0.03f), 0.9f), name: "Pupil", shadows: false);
            Part.Prim(eye, PrimitiveType.Sphere, new Vector3(-0.03f, 0.045f, 0.05f) * hs, new Vector3(0.04f, 0.04f, 0.02f) * hs, VisualLibrary.Emissive(Color.white, 1.4f), name: "Shine", shadows: false);
            return eye;
        }

        static void Accessorize(TowerKind kind, CatRig rig, Transform body, Transform head, Transform tailTip, float hs, float bh, Color accent)
        {
            switch (kind)
            {
                case TowerKind.Whisker: BuildWhisker(rig, body, head, hs); break;
                case TowerKind.Yarnie: BuildYarnie(body, head, hs); break;
                case TowerKind.FrostMochi: BuildFrost(body, head, hs, bh); break;
                case TowerKind.BoomBoom: BuildBoom(rig, body, head, hs); break;
                case TowerKind.Sparky: BuildSparky(body, head, tailTip, hs); break;
                case TowerKind.Nyx: BuildNyx(rig, body, head, hs); break;
                case TowerKind.Duchess: BuildDuchess(body, head, tailTip, hs); break;
            }
        }

        static void BuildWhisker(CatRig rig, Transform body, Transform head, float hs)
        {
            var red = VisualLibrary.Opaque(new Color(0.92f, 0.16f, 0.2f), 0.3f);
            var redDark = VisualLibrary.Opaque(new Color(0.65f, 0.08f, 0.12f), 0.3f);
            Part.Mesh(body, MeshKit.Torus(0.42f), new Vector3(0f, 0.58f, 0.13f), new Vector3(0.5f, 0.36f, 0.48f), red, new Vector3(-12f, 0f, 0f), "Scarf");
            Part.Prim(body, PrimitiveType.Cube, new Vector3(0.16f, 0.45f, -0.1f), new Vector3(0.11f, 0.3f, 0.04f), red, new Vector3(30f, 20f, -15f), "ScarfTail1");
            Part.Prim(body, PrimitiveType.Cube, new Vector3(0.24f, 0.38f, -0.18f), new Vector3(0.1f, 0.24f, 0.04f), redDark, new Vector3(45f, 25f, -30f), "ScarfTail2");
            var claw = VisualLibrary.Opaque(new Color(0.95f, 0.95f, 0.9f), 0.6f);
            for (int side = -1; side <= 1; side += 2)
                for (int k = -1; k <= 1; k++)
                    Part.Mesh(body, MeshKit.Cone(8), new Vector3(side * 0.15f + k * 0.04f, 0.04f, 0.36f), new Vector3(0.025f, 0.08f, 0.025f), claw, new Vector3(80f, 0f, 0f), "Claw", false);
            Part.Prim(head, PrimitiveType.Cube, new Vector3(-0.22f, 0.12f, 0.2f) * hs, new Vector3(0.12f, 0.015f, 0.02f) * hs, VisualLibrary.Opaque(new Color(0.6f, 0.6f, 0.65f), 0.2f), new Vector3(0f, 0f, 35f), "Scar", false);
            if (rig.EarR != null) rig.EarR.localRotation *= Quaternion.Euler(0f, 0f, -18f);
        }

        static void BuildYarnie(Transform body, Transform head, float hs)
        {
            var knit = VisualLibrary.Opaque(new Color(0.95f, 0.38f, 0.5f), 0.15f);
            var knitBand = VisualLibrary.Opaque(new Color(1f, 0.85f, 0.35f), 0.15f);
            var cream = VisualLibrary.Opaque(new Color(1f, 0.96f, 0.88f), 0.1f);
            Part.Prim(head, PrimitiveType.Sphere, new Vector3(0f, 0.16f, -0.03f) * hs, new Vector3(0.58f, 0.38f, 0.56f) * hs, knit, name: "Beanie");
            Part.Mesh(head, MeshKit.Torus(0.3f), new Vector3(0f, 0.08f, -0.02f) * hs, new Vector3(0.6f, 0.4f, 0.58f) * hs, knitBand, name: "BeanieBand");
            Part.Prim(head, PrimitiveType.Sphere, new Vector3(0f, 0.38f, -0.05f) * hs, Vector3.one * 0.16f * hs, cream, name: "Pompom");

            var yarnRoot = Part.Pivot(body, "YarnBall", new Vector3(0.28f, 0.16f, 0.36f));
            var yarn = VisualLibrary.Opaque(new Color(0.55f, 0.75f, 1f), 0.1f);
            var yarnLine = VisualLibrary.Opaque(new Color(0.35f, 0.55f, 0.95f), 0.1f);
            Part.Prim(yarnRoot, PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.24f, yarn, name: "Ball");
            Part.Mesh(yarnRoot, MeshKit.Torus(0.08f), Vector3.zero, Vector3.one * 0.25f, yarnLine, new Vector3(0f, 0f, 60f), "Wrap1");
            Part.Mesh(yarnRoot, MeshKit.Torus(0.08f), Vector3.zero, Vector3.one * 0.25f, yarnLine, new Vector3(60f, 0f, -30f), "Wrap2");
            Part.Mesh(yarnRoot, MeshKit.Torus(0.08f), Vector3.zero, Vector3.one * 0.25f, yarnLine, new Vector3(-50f, 40f, 0f), "Wrap3");
        }

        static void BuildFrost(Transform body, Transform head, float hs, float bh)
        {
            var cape = VisualLibrary.Opaque(new Color(0.62f, 0.85f, 1f), 0.35f);
            var fluff = VisualLibrary.Opaque(new Color(0.96f, 0.98f, 1f), 0.1f);
            var ice = VisualLibrary.Emissive(new Color(0.55f, 0.9f, 1f), 1.2f);
            Part.Prim(body, PrimitiveType.Sphere, new Vector3(0f, 0.42f * bh, -0.18f), new Vector3(0.78f, 0.62f, 0.5f), cape, name: "Cape");
            Part.Mesh(body, MeshKit.Torus(0.5f), new Vector3(0f, 0.6f * bh, 0.12f), new Vector3(0.55f, 0.4f, 0.5f), fluff, new Vector3(-10f, 0f, 0f), "FluffCollar");
            Part.Mesh(head, MeshKit.Cone(6), new Vector3(0.24f, 0.24f, 0.05f) * hs, new Vector3(0.08f, 0.16f, 0.08f) * hs, ice, new Vector3(0f, 0f, -30f), "IceClip");
            Part.Mesh(head, MeshKit.Cone(6), new Vector3(0.3f, 0.2f, 0.05f) * hs, new Vector3(0.06f, 0.11f, 0.06f) * hs, ice, new Vector3(0f, 0f, -60f), "IceClip2");

            var orbit = Part.Pivot(body, "SnowOrbit", new Vector3(0f, 0.6f, 0f));
            var orbiter = orbit.gameObject.AddComponent<Orbiter>();
            orbiter.Speed = 70f;
            for (int i = 0; i < 3; i++)
            {
                float a = i / 3f * Mathf.PI * 2f;
                var flake = Part.Pivot(orbit, "Flake", new Vector3(Mathf.Cos(a) * 0.55f, 0.1f * i, Mathf.Sin(a) * 0.55f));
                Part.Prim(flake, PrimitiveType.Cube, Vector3.zero, new Vector3(0.09f, 0.02f, 0.02f), ice, new Vector3(0f, 0f, 0f), "Arm", false);
                Part.Prim(flake, PrimitiveType.Cube, Vector3.zero, new Vector3(0.09f, 0.02f, 0.02f), ice, new Vector3(0f, 0f, 60f), "Arm", false);
                Part.Prim(flake, PrimitiveType.Cube, Vector3.zero, new Vector3(0.09f, 0.02f, 0.02f), ice, new Vector3(0f, 0f, 120f), "Arm", false);
                flake.gameObject.AddComponent<Spinner>().Axis = Vector3.forward;
            }
        }

        static void BuildBoom(CatRig rig, Transform body, Transform head, float hs)
        {
            var leather = VisualLibrary.Opaque(new Color(0.45f, 0.28f, 0.16f), 0.3f);
            var lens = VisualLibrary.Emissive(new Color(1f, 0.6f, 0.15f), 0.9f);
            var metal = VisualLibrary.Opaque(new Color(0.55f, 0.65f, 0.75f), 0.75f, 0.6f);
            var fishBlue = VisualLibrary.Opaque(new Color(0.3f, 0.55f, 0.8f), 0.6f, 0.2f);
            Part.Mesh(head, MeshKit.Torus(0.12f), new Vector3(0f, 0.15f, -0.01f) * hs, new Vector3(0.64f, 0.5f, 0.6f) * hs, leather, new Vector3(-18f, 0f, 0f), "Strap");
            for (int side = -1; side <= 1; side += 2)
            {
                Part.Mesh(head, MeshKit.Torus(0.3f), new Vector3(side * 0.11f, 0.2f, 0.2f) * hs, new Vector3(0.17f, 0.17f, 0.17f) * hs, metal, new Vector3(-70f, 0f, 0f), "GoggleRim");
                Part.Mesh(head, MeshKit.Disc(20), new Vector3(side * 0.11f, 0.2f, 0.215f) * hs, new Vector3(0.13f, 1f, 0.13f) * hs, lens, new Vector3(-70f, 0f, 0f), "GoggleLens", false);
            }
            if (rig.EarL != null)
            {
                rig.EarL.localScale = new Vector3(1f, 0.75f, 1f);
                Part.Prim(rig.EarL.gameObject.transform, PrimitiveType.Cube, new Vector3(0.03f, 0.2f, 0f) * hs, new Vector3(0.07f, 0.07f, 0.2f) * hs, VisualLibrary.Opaque(new Color(0.9f, 0.9f, 0.88f), 0.2f), new Vector3(0f, 0f, 30f), "Bandage", false);
            }

            var pack = Part.Pivot(body, "FishBomb", new Vector3(0f, 0.62f, -0.28f), new Vector3(0f, 90f, 0f));
            Part.Prim(pack, PrimitiveType.Capsule, Vector3.zero, new Vector3(0.22f, 0.28f, 0.2f), fishBlue, new Vector3(0f, 0f, 90f), "FishBody");
            Part.Mesh(pack, MeshKit.Cone(4), new Vector3(-0.32f, 0f, 0f), new Vector3(0.2f, 0.18f, 0.06f), fishBlue, new Vector3(0f, 0f, 90f), "FishTail");
            Part.Prim(pack, PrimitiveType.Sphere, new Vector3(0.18f, 0.05f, 0.09f), Vector3.one * 0.05f, VisualLibrary.Opaque(Color.white, 0.8f), name: "FishEye");
            Part.Prim(pack, PrimitiveType.Cylinder, new Vector3(0.05f, 0.16f, 0f), new Vector3(0.02f, 0.07f, 0.02f), VisualLibrary.Opaque(new Color(0.3f, 0.25f, 0.2f), 0.2f), name: "Fuse");
            var spark = Part.Prim(pack, PrimitiveType.Sphere, new Vector3(0.05f, 0.25f, 0f), Vector3.one * 0.07f, VisualLibrary.Emissive(new Color(1f, 0.75f, 0.2f), 3f), name: "Spark", shadows: false);
            spark.AddComponent<Pulse>().Amount = 0.35f;
            Part.Prim(body, PrimitiveType.Cube, new Vector3(0f, 0.5f, -0.05f), new Vector3(0.62f, 0.05f, 0.05f), leather, new Vector3(0f, 0f, 35f), "Harness");
        }

        static void BuildSparky(Transform body, Transform head, Transform tailTip, float hs)
        {
            var bolt = VisualLibrary.Emissive(new Color(1f, 0.85f, 0.25f), 2f);
            var violet = VisualLibrary.Emissive(new Color(0.7f, 0.45f, 1f), 1.6f);
            for (int i = 0; i < 4; i++)
            {
                float z = 0.1f - i * 0.1f;
                float h = 0.2f - i * 0.025f;
                Part.Mesh(head, MeshKit.Cone(6), new Vector3(0f, 0.22f, z) * hs, new Vector3(0.09f, h, 0.09f) * hs, i % 2 == 0 ? violet : bolt, new Vector3(-20f - i * 12f, 0f, 0f), "Spike", false);
            }
            var pendant = Part.Pivot(body, "Bolt", new Vector3(0f, 0.48f, 0.36f));
            Part.Prim(pendant, PrimitiveType.Cube, new Vector3(0.02f, 0.05f, 0f), new Vector3(0.05f, 0.1f, 0.02f), bolt, new Vector3(0f, 0f, -25f), "BoltTop", false);
            Part.Prim(pendant, PrimitiveType.Cube, new Vector3(-0.02f, -0.04f, 0f), new Vector3(0.05f, 0.1f, 0.02f), bolt, new Vector3(0f, 0f, -25f), "BoltBottom", false);
            Part.Mesh(body, MeshKit.Torus(0.18f), new Vector3(0f, 0.58f, 0.13f), new Vector3(0.44f, 0.3f, 0.42f), VisualLibrary.Opaque(new Color(0.2f, 0.18f, 0.3f), 0.6f, 0.4f), new Vector3(-12f, 0f, 0f), "Collar");
            var orb = Part.Prim(tailTip, PrimitiveType.Sphere, new Vector3(0f, 0.14f, 0f), Vector3.one * 0.13f, violet, name: "TailOrb", shadows: false);
            orb.AddComponent<Pulse>().Amount = 0.2f;
            Part.Prim(head, PrimitiveType.Cylinder, new Vector3(-0.15f, 0.3f, -0.05f) * hs, new Vector3(0.015f, 0.08f, 0.015f) * hs, VisualLibrary.Opaque(new Color(0.3f, 0.3f, 0.35f), 0.6f, 0.6f), new Vector3(0f, 0f, 15f), "Antenna", false);
            Part.Prim(head, PrimitiveType.Sphere, new Vector3(-0.17f, 0.39f, -0.05f) * hs, Vector3.one * 0.05f * hs, bolt, name: "AntennaTip", shadows: false);
        }

        static void BuildNyx(CatRig rig, Transform body, Transform head, float hs)
        {
            var cloak = VisualLibrary.Opaque(new Color(0.16f, 0.13f, 0.22f), 0.25f);
            var cloakDark = VisualLibrary.Opaque(new Color(0.1f, 0.08f, 0.14f), 0.25f);
            var black = VisualLibrary.Opaque(new Color(0.02f, 0.02f, 0.03f), 0.7f);
            var red = VisualLibrary.Emissive(new Color(1f, 0.15f, 0.2f), 2.2f);
            var metal = VisualLibrary.Opaque(new Color(0.3f, 0.32f, 0.36f), 0.8f, 0.7f);
            Part.Prim(head, PrimitiveType.Sphere, new Vector3(0f, 0.05f, -0.07f) * hs, new Vector3(0.7f, 0.62f, 0.62f) * hs, cloak, name: "Hood");
            Part.Prim(body, PrimitiveType.Sphere, new Vector3(0f, 0.38f, -0.1f), new Vector3(0.66f, 0.6f, 0.7f), cloakDark, name: "Cloak");
            Part.Mesh(body, MeshKit.Cone(10), new Vector3(0f, 0.06f, -0.12f), new Vector3(0.75f, 0.5f, 0.75f), cloakDark, name: "CloakHem");

            Part.Mesh(head, MeshKit.Disc(20), new Vector3(0.13f, 0.03f, 0.27f) * hs, new Vector3(0.19f, 1f, 0.2f) * hs, black, new Vector3(-90f, 16f, 0f), "Eyepatch");
            Part.Mesh(head, MeshKit.Torus(0.06f), new Vector3(0f, 0.06f, 0.02f) * hs, new Vector3(0.62f, 0.6f, 0.58f) * hs, black, new Vector3(-75f, 0f, 15f), "PatchStrap");
            if (rig.Eyes != null && rig.Eyes.Length > 1) rig.Eyes[1].gameObject.SetActive(false);

            var rifle = Part.Pivot(body, "Rifle", new Vector3(0.3f, 0.35f, 0.2f), new Vector3(0f, -4f, 0f));
            Part.Prim(rifle, PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.15f), new Vector3(0.05f, 0.4f, 0.05f), metal, new Vector3(90f, 0f, 0f), "Barrel");
            Part.Prim(rifle, PrimitiveType.Cube, new Vector3(0f, -0.03f, -0.15f), new Vector3(0.08f, 0.1f, 0.3f), cloak, name: "Stock");
            Part.Prim(rifle, PrimitiveType.Cylinder, new Vector3(0f, 0.08f, 0.02f), new Vector3(0.06f, 0.12f, 0.06f), black, new Vector3(90f, 0f, 0f), "Scope");
            Part.Mesh(rifle, MeshKit.Disc(16), new Vector3(0f, 0.08f, 0.145f), new Vector3(0.05f, 1f, 0.05f), red, new Vector3(90f, 0f, 0f), "ScopeLens", false);
        }

        static void BuildDuchess(Transform body, Transform head, Transform tailTip, float hs)
        {
            var gold = VisualLibrary.Opaque(new Color(1f, 0.78f, 0.25f), 0.85f, 0.85f);
            var ruby = VisualLibrary.Emissive(new Color(1f, 0.2f, 0.35f), 1.2f);
            var diamond = VisualLibrary.Emissive(new Color(0.7f, 0.95f, 1f), 1.6f);
            var pearl = VisualLibrary.Opaque(new Color(0.96f, 0.94f, 0.98f), 0.9f, 0.1f);
            var bow = VisualLibrary.Opaque(new Color(1f, 0.55f, 0.75f), 0.3f);

            var crown = Part.Pivot(head, "Crown", new Vector3(0.02f, 0.28f, -0.02f) * hs, new Vector3(0f, 0f, -8f));
            Part.Mesh(crown, MeshKit.Torus(0.2f), Vector3.zero, new Vector3(0.3f, 0.3f, 0.3f) * hs, gold, name: "CrownBand");
            for (int i = 0; i < 5; i++)
            {
                float a = i / 5f * Mathf.PI * 2f;
                var p = new Vector3(Mathf.Cos(a) * 0.14f, 0.02f, Mathf.Sin(a) * 0.14f) * hs;
                Part.Mesh(crown, MeshKit.Cone(6), p, new Vector3(0.06f, 0.13f, 0.06f) * hs, gold, name: "CrownTip");
                Part.Prim(crown, PrimitiveType.Sphere, p + new Vector3(0f, 0.14f, 0f) * hs, Vector3.one * 0.035f * hs, i == 0 ? ruby : pearl, name: "CrownGem", shadows: false);
            }
            Part.Prim(crown, PrimitiveType.Sphere, new Vector3(0f, 0.03f, 0.15f) * hs, Vector3.one * 0.06f * hs, ruby, name: "CrownRuby", shadows: false);

            Part.Mesh(body, MeshKit.Torus(0.22f), new Vector3(0f, 0.58f, 0.13f), new Vector3(0.46f, 0.32f, 0.44f), pearl, new Vector3(-12f, 0f, 0f), "PearlCollar");
            var gem = Part.Pivot(body, "Diamond", new Vector3(0f, 0.47f, 0.37f), new Vector3(0f, 45f, 0f));
            Part.Mesh(gem, MeshKit.Cone(4), Vector3.zero, new Vector3(0.1f, 0.08f, 0.1f), diamond, name: "DiamondTop", shadows: false);
            Part.Mesh(gem, MeshKit.Cone(4), Vector3.zero, new Vector3(0.1f, 0.12f, 0.1f), diamond, new Vector3(180f, 0f, 0f), "DiamondBottom", shadows: false);
            gem.gameObject.AddComponent<Spinner>().Speed = 60f;

            var bowRoot = Part.Pivot(tailTip, "Bow", new Vector3(0f, 0.08f, 0f));
            Part.Mesh(bowRoot, MeshKit.Cone(4), new Vector3(-0.07f, 0f, 0f), new Vector3(0.1f, 0.12f, 0.06f), bow, new Vector3(0f, 0f, 90f), "BowL");
            Part.Mesh(bowRoot, MeshKit.Cone(4), new Vector3(0.07f, 0f, 0f), new Vector3(0.1f, 0.12f, 0.06f), bow, new Vector3(0f, 0f, -90f), "BowR");
            Part.Prim(bowRoot, PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.05f, bow, name: "BowKnot");
        }

        public static void ApplyTier(CatRig rig, int tier)
        {
            if (rig == null || rig.TierRoot == null) return;
            for (int i = rig.TierRoot.childCount - 1; i >= 0; i--)
                Part.SafeDestroy(rig.TierRoot.GetChild(i).gameObject);

            rig.SetBaseScale(1f + tier * 0.06f);
            if (tier <= 0) return;

            Color c = TierColor(tier);
            var badge = VisualLibrary.Emissive(c, tier >= 3 ? 1.8f : 0.9f);
            Part.Mesh(rig.TierRoot, MeshKit.Ring(0.82f), new Vector3(0f, 0.015f, 0f), new Vector3(1.05f, 1f, 1.05f), badge, name: "TierRing", shadows: false);

            var orbit = Part.Pivot(rig.TierRoot, "TierStars", new Vector3(0f, 1.25f, 0f));
            var orbiter = orbit.gameObject.AddComponent<Orbiter>();
            orbiter.Speed = 90f;
            for (int i = 0; i < tier; i++)
            {
                float a = i / (float)tier * Mathf.PI * 2f;
                var star = Part.Pivot(orbit, "Star", new Vector3(Mathf.Cos(a) * 0.32f, 0f, Mathf.Sin(a) * 0.32f), new Vector3(0f, 0f, 45f));
                Part.Prim(star, PrimitiveType.Cube, Vector3.zero, Vector3.one * 0.08f, badge, name: "StarCore", shadows: false);
            }

            if (tier >= 3)
            {
                var aura = Part.Mesh(rig.TierRoot, MeshKit.Ring(0.93f), new Vector3(0f, 0.02f, 0f), new Vector3(1.35f, 1f, 1.35f), VisualLibrary.Emissive(c, 2.4f), name: "MaxAura", shadows: false);
                aura.AddComponent<Pulse>().Amount = 0.06f;
                aura.AddComponent<Spinner>().Speed = 40f;
            }
        }

        public static Color TierColor(int tier)
        {
            switch (tier)
            {
                case 1: return new Color(0.85f, 0.55f, 0.3f);
                case 2: return new Color(0.75f, 0.85f, 0.95f);
                case 3: return new Color(1f, 0.82f, 0.3f);
                default: return new Color(0.5f, 0.55f, 0.65f);
            }
        }
    }
}
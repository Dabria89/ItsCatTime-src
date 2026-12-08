using ItsCatTime.Data;
using UnityEngine;

namespace ItsCatTime.Visuals
{
    public static class HumanModelBuilder
    {
        struct Outfit
        {
            public Color Shirt;
            public Color Pants;
            public Color Shoes;
            public Color Hair;
            public float Scale;
            public bool Translucent;
        }

        public static HumanRig Build(EnemyDefinition def)
        {
            var root = new GameObject($"Human_{def.kind}");
            var rig = root.AddComponent<HumanRig>();
            var o = OutfitFor(def);

            Material M(Color c, float s = 0.3f) => o.Translucent ? VisualLibrary.Fade(c, s) : VisualLibrary.Opaque(c, s);

            var skin = M(def.skinColor, 0.35f);
            var shirt = M(o.Shirt);
            var pants = M(o.Pants);
            var shoes = M(o.Shoes, 0.5f);
            var hair = M(o.Hair, 0.25f);
            var eye = M(new Color(0.08f, 0.07f, 0.1f), 0.8f);

            var scaleRoot = Part.Pivot(root.transform, "Scale", Vector3.zero);
            scaleRoot.localScale = Vector3.one * o.Scale;

            var hips = Part.Pivot(scaleRoot, "Hips", new Vector3(0f, 0.55f, 0f));
            rig.Hips = hips;
            rig.LegL = BuildLeg(hips, -1f, pants, shoes);
            rig.LegR = BuildLeg(hips, 1f, pants, shoes);

            var torso = Part.Pivot(hips, "Torso", Vector3.zero);
            rig.Torso = torso;
            Part.Prim(torso, PrimitiveType.Sphere, new Vector3(0f, 0.08f, 0f), new Vector3(0.42f, 0.24f, 0.3f), pants, name: "Pelvis");
            Part.Prim(torso, PrimitiveType.Capsule, new Vector3(0f, 0.33f, 0f), new Vector3(0.46f, 0.25f, 0.32f), shirt, name: "Chest");

            rig.ArmL = BuildArm(torso, -1f, shirt, skin);
            rig.ArmR = BuildArm(torso, 1f, shirt, skin);

            var head = Part.Pivot(torso, "Head", new Vector3(0f, 0.78f, 0f));
            rig.Head = head;
            Part.Prim(head, PrimitiveType.Cylinder, new Vector3(0f, -0.16f, 0f), new Vector3(0.13f, 0.06f, 0.13f), skin, name: "Neck");
            Part.Prim(head, PrimitiveType.Sphere, Vector3.zero, new Vector3(0.42f, 0.44f, 0.4f), skin, name: "Face");
            Part.Prim(head, PrimitiveType.Sphere, new Vector3(0f, 0.1f, -0.03f), new Vector3(0.45f, 0.32f, 0.44f), hair, name: "Hair");
            Part.Prim(head, PrimitiveType.Sphere, new Vector3(-0.08f, 0.0f, 0.185f), new Vector3(0.05f, 0.07f, 0.03f), eye, name: "EyeL", shadows: false);
            Part.Prim(head, PrimitiveType.Sphere, new Vector3(0.08f, 0.0f, 0.185f), new Vector3(0.05f, 0.07f, 0.03f), eye, name: "EyeR", shadows: false);
            Part.Prim(head, PrimitiveType.Cube, new Vector3(0f, -0.1f, 0.19f), new Vector3(0.08f, 0.015f, 0.01f), eye, name: "Mouth", shadows: false);
            Part.Prim(head, PrimitiveType.Sphere, new Vector3(-0.21f, 0f, 0f), new Vector3(0.06f, 0.1f, 0.06f), skin, name: "EarL");
            Part.Prim(head, PrimitiveType.Sphere, new Vector3(0.21f, 0f, 0f), new Vector3(0.06f, 0.1f, 0.06f), skin, name: "EarR");

            Dress(def.kind, rig, torso, head, M);

            rig.HeadHeight = (0.55f + 0.78f + 0.35f) * o.Scale;
            rig.StrideSpeed = Mathf.Clamp(def.moveSpeed / 2.4f, 0.6f, 1.6f);
            rig.Setup();
            return rig;
        }

        static Outfit OutfitFor(EnemyDefinition def)
        {
            var o = new Outfit
            {
                Shirt = def.outfitColor,
                Pants = new Color(0.22f, 0.24f, 0.32f),
                Shoes = new Color(0.12f, 0.1f, 0.1f),
                Hair = new Color(0.25f, 0.16f, 0.1f),
                Scale = 1f,
            };
            switch (def.kind)
            {
                case EnemyKind.Kid:
                    o.Scale = 0.72f;
                    o.Shirt = new Color(1f, 0.82f, 0.25f);
                    o.Pants = new Color(0.25f, 0.5f, 0.9f);
                    o.Shoes = new Color(0.95f, 0.3f, 0.3f);
                    o.Hair = new Color(0.55f, 0.32f, 0.15f);
                    break;
                case EnemyKind.Mailman:
                    o.Shirt = new Color(0.32f, 0.5f, 0.85f);
                    o.Pants = new Color(0.16f, 0.22f, 0.42f);
                    o.Hair = new Color(0.2f, 0.14f, 0.1f);
                    break;
                case EnemyKind.RiotGuard:
                    o.Scale = 1.08f;
                    o.Shirt = new Color(0.18f, 0.22f, 0.3f);
                    o.Pants = new Color(0.12f, 0.14f, 0.2f);
                    o.Hair = new Color(0.1f, 0.1f, 0.12f);
                    break;
                case EnemyKind.Vet:
                    o.Shirt = new Color(0.97f, 0.97f, 0.97f);
                    o.Pants = new Color(0.3f, 0.75f, 0.6f);
                    o.Hair = new Color(0.85f, 0.65f, 0.3f);
                    break;
                case EnemyKind.Ninja:
                    o.Shirt = new Color(0.12f, 0.12f, 0.15f);
                    o.Pants = new Color(0.1f, 0.1f, 0.12f);
                    o.Shoes = new Color(0.08f, 0.08f, 0.1f);
                    o.Hair = new Color(0.1f, 0.1f, 0.12f);
                    o.Translucent = true;
                    break;
                case EnemyKind.DogCatcher:
                    o.Scale = 1.15f;
                    o.Shirt = new Color(0.95f, 0.55f, 0.2f);
                    o.Pants = new Color(0.4f, 0.3f, 0.22f);
                    o.Hair = new Color(0.3f, 0.2f, 0.15f);
                    break;
                case EnemyKind.AnimalControlChief:
                    o.Scale = 1.45f;
                    o.Shirt = new Color(0.12f, 0.12f, 0.16f);
                    o.Pants = new Color(0.1f, 0.1f, 0.13f);
                    o.Hair = new Color(0.55f, 0.55f, 0.6f);
                    break;
            }
            return o;
        }

        static Transform BuildLeg(Transform hips, float side, Material pants, Material shoes)
        {
            var leg = Part.Pivot(hips, side < 0 ? "LegL" : "LegR", new Vector3(side * 0.11f, 0f, 0f));
            Part.Prim(leg, PrimitiveType.Capsule, new Vector3(0f, -0.25f, 0f), new Vector3(0.16f, 0.25f, 0.16f), pants, name: "Thigh");
            Part.Prim(leg, PrimitiveType.Cube, new Vector3(0f, -0.5f, 0.04f), new Vector3(0.17f, 0.1f, 0.27f), shoes, name: "Shoe");
            return leg;
        }

        static Transform BuildArm(Transform torso, float side, Material shirt, Material skin)
        {
            var arm = Part.Pivot(torso, side < 0 ? "ArmL" : "ArmR", new Vector3(side * 0.29f, 0.5f, 0f));
            Part.Prim(arm, PrimitiveType.Capsule, new Vector3(0f, -0.2f, 0f), new Vector3(0.13f, 0.22f, 0.13f), shirt, name: "Sleeve");
            Part.Prim(arm, PrimitiveType.Sphere, new Vector3(0f, -0.43f, 0f), Vector3.one * 0.12f, skin, name: "Hand");
            return arm;
        }

        static void Dress(EnemyKind kind, HumanRig rig, Transform torso, Transform head, System.Func<Color, float, Material> m)
        {
            Material M(Color c, float s = 0.3f) => m(c, s);
            switch (kind)
            {
                case EnemyKind.Kid:
                {
                    var cap = M(new Color(0.9f, 0.2f, 0.25f));
                    Part.Prim(head, PrimitiveType.Sphere, new Vector3(0f, 0.13f, 0f), new Vector3(0.46f, 0.26f, 0.46f), cap, name: "Cap");
                    Part.Prim(head, PrimitiveType.Cube, new Vector3(0f, 0.12f, -0.27f), new Vector3(0.3f, 0.03f, 0.2f), cap, new Vector3(-10f, 0f, 0f), "CapBill");
                    Part.Prim(torso, PrimitiveType.Cube, new Vector3(0f, 0.36f, 0.16f), new Vector3(0.36f, 0.06f, 0.02f), M(new Color(0.95f, 0.45f, 0.2f)), name: "Stripe");
                    var pop = Part.Pivot(rig.ArmR, "Lollipop", new Vector3(0f, -0.45f, 0.06f));
                    Part.Prim(pop, PrimitiveType.Cylinder, new Vector3(0f, 0.12f, 0f), new Vector3(0.02f, 0.12f, 0.02f), M(Color.white), name: "Stick");
                    Part.Prim(pop, PrimitiveType.Sphere, new Vector3(0f, 0.26f, 0f), new Vector3(0.16f, 0.16f, 0.05f), M(new Color(1f, 0.4f, 0.75f), 0.7f), name: "Candy");
                    break;
                }
                case EnemyKind.Mailman:
                {
                    var navy = M(new Color(0.14f, 0.2f, 0.4f));
                    Part.Prim(head, PrimitiveType.Cylinder, new Vector3(0f, 0.2f, 0f), new Vector3(0.44f, 0.06f, 0.44f), navy, name: "Cap");
                    Part.Prim(head, PrimitiveType.Cube, new Vector3(0f, 0.16f, 0.24f), new Vector3(0.3f, 0.02f, 0.14f), navy, new Vector3(8f, 0f, 0f), "CapBill");
                    var bag = M(new Color(0.55f, 0.36f, 0.2f));
                    Part.Prim(torso, PrimitiveType.Cube, new Vector3(0.27f, 0.12f, 0.05f), new Vector3(0.14f, 0.24f, 0.3f), bag, name: "MailBag");
                    Part.Prim(torso, PrimitiveType.Cube, new Vector3(0.02f, 0.4f, 0f), new Vector3(0.05f, 0.62f, 0.34f), bag, new Vector3(0f, 0f, 40f), "Strap");
                    Part.Prim(rig.ArmL, PrimitiveType.Cube, new Vector3(0f, -0.46f, 0.1f), new Vector3(0.2f, 0.13f, 0.02f), M(new Color(0.98f, 0.96f, 0.9f)), name: "Letter");
                    break;
                }
                case EnemyKind.RiotGuard:
                {
                    var helm = M(new Color(0.15f, 0.17f, 0.22f), 0.7f);
                    Part.Prim(head, PrimitiveType.Sphere, new Vector3(0f, 0.05f, 0f), new Vector3(0.5f, 0.5f, 0.5f), helm, name: "Helmet");
                    Part.Prim(head, PrimitiveType.Cube, new Vector3(0f, 0f, 0.2f), new Vector3(0.38f, 0.16f, 0.06f), M(new Color(0.15f, 0.3f, 0.45f), 0.95f), name: "Visor");
                    var shield = Part.Pivot(rig.ArmL, "Shield", new Vector3(0f, -0.3f, 0.22f));
                    Part.Prim(shield, PrimitiveType.Cube, Vector3.zero, new Vector3(0.5f, 0.85f, 0.04f), VisualLibrary.Fade(new Color(0.55f, 0.8f, 1f, 0.55f), 0.9f), name: "ShieldPane");
                    Part.Prim(shield, PrimitiveType.Cube, new Vector3(0f, 0.2f, 0.025f), new Vector3(0.4f, 0.08f, 0.01f), M(new Color(0.95f, 0.95f, 0.95f)), name: "ShieldBand");
                    Part.Prim(torso, PrimitiveType.Cube, new Vector3(0f, 0.36f, 0.12f), new Vector3(0.44f, 0.36f, 0.12f), helm, name: "Vest");
                    break;
                }
                case EnemyKind.Vet:
                {
                    var coat = M(new Color(0.97f, 0.97f, 0.98f));
                    var green = M(new Color(0.2f, 0.75f, 0.45f));
                    Part.Prim(torso, PrimitiveType.Cylinder, new Vector3(0f, 0.05f, 0f), new Vector3(0.48f, 0.18f, 0.36f), coat, name: "CoatSkirt");
                    Part.Prim(torso, PrimitiveType.Cube, new Vector3(-0.1f, 0.42f, 0.16f), new Vector3(0.1f, 0.03f, 0.01f), green, name: "CrossH");
                    Part.Prim(torso, PrimitiveType.Cube, new Vector3(-0.1f, 0.42f, 0.16f), new Vector3(0.03f, 0.1f, 0.01f), green, name: "CrossV");
                    Part.Mesh(torso, MeshKit.Torus(0.1f), new Vector3(0f, 0.55f, 0.04f), new Vector3(0.3f, 0.3f, 0.26f), M(new Color(0.25f, 0.25f, 0.3f), 0.7f), new Vector3(-60f, 0f, 0f), "Stethoscope");
                    Part.Prim(head, PrimitiveType.Sphere, new Vector3(0f, 0.08f, -0.2f), new Vector3(0.2f, 0.2f, 0.2f), M(new Color(0.85f, 0.65f, 0.3f)), name: "Bun");
                    var aura = Part.Mesh(rig.transform, MeshKit.Ring(0.85f), new Vector3(0f, 0.03f, 0f), new Vector3(2.2f, 1f, 2.2f), VisualLibrary.Emissive(new Color(0.3f, 1f, 0.55f), 1.4f), name: "HealAura", shadows: false);
                    aura.AddComponent<Pulse>().Amount = 0.12f;
                    break;
                }
                case EnemyKind.Ninja:
                {
                    var mask = M(new Color(0.1f, 0.1f, 0.12f));
                    var red = M(new Color(0.9f, 0.15f, 0.2f));
                    Part.Prim(head, PrimitiveType.Sphere, new Vector3(0f, -0.06f, 0.02f), new Vector3(0.44f, 0.3f, 0.42f), mask, name: "Mask");
                    Part.Mesh(head, MeshKit.Torus(0.12f), new Vector3(0f, 0.1f, 0f), new Vector3(0.46f, 0.4f, 0.44f), red, name: "Headband");
                    Part.Prim(head, PrimitiveType.Cube, new Vector3(0.05f, 0.08f, -0.28f), new Vector3(0.05f, 0.03f, 0.2f), red, new Vector3(20f, 15f, 0f), "BandTail");
                    var sword = Part.Pivot(torso, "Katana", new Vector3(0f, 0.4f, -0.2f), new Vector3(0f, 0f, 40f));
                    Part.Prim(sword, PrimitiveType.Cube, new Vector3(0f, 0.15f, 0f), new Vector3(0.04f, 0.6f, 0.02f), M(new Color(0.8f, 0.82f, 0.86f), 0.9f), name: "Blade");
                    Part.Prim(sword, PrimitiveType.Cube, new Vector3(0f, -0.2f, 0f), new Vector3(0.05f, 0.18f, 0.04f), red, name: "Hilt");
                    break;
                }
                case EnemyKind.DogCatcher:
                {
                    var cap = M(new Color(0.25f, 0.4f, 0.25f));
                    Part.Prim(head, PrimitiveType.Sphere, new Vector3(0f, 0.14f, 0f), new Vector3(0.46f, 0.24f, 0.46f), cap, name: "Cap");
                    Part.Prim(head, PrimitiveType.Cube, new Vector3(0f, 0.12f, 0.25f), new Vector3(0.3f, 0.025f, 0.16f), cap, name: "CapBill");
                    Part.Prim(head, PrimitiveType.Capsule, new Vector3(0f, -0.07f, 0.2f), new Vector3(0.05f, 0.1f, 0.04f), M(new Color(0.3f, 0.2f, 0.15f)), new Vector3(0f, 0f, 90f), "Mustache");
                    var pole = Part.Pivot(rig.ArmR, "NetPole", new Vector3(0f, -0.45f, 0f), new Vector3(60f, 0f, 0f));
                    Part.Prim(pole, PrimitiveType.Cylinder, new Vector3(0f, 0.55f, 0f), new Vector3(0.035f, 0.6f, 0.035f), M(new Color(0.6f, 0.45f, 0.25f)), name: "Pole");
                    Part.Mesh(pole, MeshKit.Torus(0.06f), new Vector3(0f, 1.25f, 0f), new Vector3(0.45f, 0.45f, 0.45f), M(new Color(0.7f, 0.7f, 0.75f), 0.8f), new Vector3(90f, 0f, 0f), "Hoop");
                    Part.Prim(pole, PrimitiveType.Sphere, new Vector3(0f, 1.25f, -0.12f), new Vector3(0.4f, 0.4f, 0.25f), VisualLibrary.Fade(new Color(0.9f, 0.9f, 0.85f, 0.35f)), name: "Net");
                    Part.Prim(torso, PrimitiveType.Cube, new Vector3(0f, 0.3f, 0.14f), new Vector3(0.3f, 0.3f, 0.06f), M(new Color(0.4f, 0.3f, 0.22f)), name: "Bib");
                    break;
                }
                case EnemyKind.AnimalControlChief:
                {
                    var hat = M(new Color(0.1f, 0.1f, 0.14f), 0.5f);
                    var gold = VisualLibrary.Opaque(new Color(1f, 0.8f, 0.3f), 0.85f, 0.8f);
                    Part.Prim(head, PrimitiveType.Cylinder, new Vector3(0f, 0.22f, 0f), new Vector3(0.5f, 0.07f, 0.5f), hat, name: "HatTop");
                    Part.Prim(head, PrimitiveType.Cube, new Vector3(0f, 0.16f, 0.25f), new Vector3(0.36f, 0.025f, 0.18f), hat, new Vector3(10f, 0f, 0f), "HatBill");
                    Part.Mesh(head, MeshKit.Torus(0.15f), new Vector3(0f, 0.19f, 0f), new Vector3(0.5f, 0.4f, 0.5f), gold, name: "HatBand");
                    Part.Prim(head, PrimitiveType.Cube, new Vector3(0f, 0.02f, 0.2f), new Vector3(0.36f, 0.08f, 0.04f), VisualLibrary.Opaque(new Color(0.02f, 0.02f, 0.03f), 0.95f), name: "Shades");
                    Part.Prim(torso, PrimitiveType.Cube, new Vector3(0f, 0.32f, 0.165f), new Vector3(0.06f, 0.3f, 0.01f), M(new Color(0.85f, 0.12f, 0.15f)), name: "Tie");
                    Part.Prim(torso, PrimitiveType.Cylinder, new Vector3(-0.13f, 0.45f, 0.16f), new Vector3(0.09f, 0.01f, 0.09f), VisualLibrary.Emissive(new Color(1f, 0.8f, 0.3f), 0.8f), new Vector3(90f, 0f, 0f), "Badge");
                    Part.Prim(torso, PrimitiveType.Cube, new Vector3(0f, 0.3f, -0.2f), new Vector3(0.6f, 0.75f, 0.04f), M(new Color(0.6f, 0.08f, 0.12f)), new Vector3(-8f, 0f, 0f), "Cape");
                    var mega = Part.Pivot(rig.ArmR, "Megaphone", new Vector3(0f, -0.45f, 0.1f), new Vector3(90f, 0f, 0f));
                    Part.Mesh(mega, MeshKit.Cone(14), Vector3.zero, new Vector3(0.22f, 0.32f, 0.22f), M(new Color(0.95f, 0.85f, 0.2f), 0.6f), new Vector3(180f, 0f, 0f), "Horn");
                    break;
                }
            }
        }
    }
}
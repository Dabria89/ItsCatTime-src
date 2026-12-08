#if UNITY_EDITOR
using System.Collections.Generic;
using ItsCatTime.Data;
using ItsCatTime.Visuals;
using UnityEditor;
using UnityEngine;

namespace ItsCatTime.EditorTools
{
    public static class DefinitionSeeder
    {
        const string TowerPath = "Assets/_Game/Data/Towers";
        const string EnemyPath = "Assets/_Game/Data/Enemies";
        const string WavePath = "Assets/_Game/Data/Waves";

        [MenuItem("Tools/It's CAT Time/Seed Definitions")]
        public static void SeedAll()
        {
            VisualLibrary.EnsureFolder(TowerPath);
            VisualLibrary.EnsureFolder(EnemyPath);
            VisualLibrary.EnsureFolder(WavePath);
            SeedTowers();
            var enemies = SeedEnemies();
            SeedWaves(enemies);
            AssetDatabase.SaveAssets();
            Debug.Log("[It's CAT Time] Definitions seeded.");
        }

        public static TowerDefinition[] LoadRoster()
        {
            string[] names = { "Whisker", "Yarnie", "FrostMochi", "BoomBoom", "Sparky", "Nyx", "Duchess" };
            var list = new TowerDefinition[names.Length];
            for (int i = 0; i < names.Length; i++)
                list[i] = AssetDatabase.LoadAssetAtPath<TowerDefinition>($"{TowerPath}/{names[i]}.asset");
            return list;
        }

        static TowerTierStats T(int cost, float dmg, float rng, float rate, float extra = 0f) =>
            new TowerTierStats { upgradeCost = cost, damage = dmg, range = rng, fireRate = rate, extra = extra };

        static void SeedTowers()
        {
            Tower(TowerKind.Whisker, "Whisker", "Brawler", 45, new Color(0.35f, 1f, 0.45f),
                "A scrappy street cat with a red scarf. Short reach, lightning-fast claws.",
                "", "Double Swipe", "Every swipe also slashes a second human nearby.",
                T(0, 9, 3f, 1.8f), T(35, 12, 3.15f, 2.1f), T(60, 16, 3.3f, 2.4f), T(110, 21, 3.45f, 2.8f));

            Tower(TowerKind.Yarnie, "Yarnie", "Thrower", 60, new Color(1f, 0.85f, 0.25f),
                "Lobs tightly wound yarn balls from a safe distance. Reliable all-rounder.",
                "", "Ricochet Yarn", "Yarn balls bounce to a second human for 70% damage.",
                T(0, 14, 3.7f, 1f), T(45, 19, 3.95f, 1.12f), T(75, 25, 4.2f, 1.25f), T(130, 32, 4.5f, 1.4f));

            Tower(TowerKind.FrostMochi, "Frost Mochi", "Controller", 70, new Color(0.45f, 0.85f, 1f),
                "A chubby snow cat whose icy breath slows every human in a small area.",
                "Slow", "Deep Freeze", "Every third breath freezes the target solid for a moment.",
                T(0, 4, 3.3f, 0.8f, 0.6f), T(50, 6, 3.5f, 0.9f, 0.52f), T(80, 8, 3.75f, 1f, 0.45f), T(130, 11, 4f, 1.1f, 0.38f));

            Tower(TowerKind.BoomBoom, "Boom Boom", "Demolition", 90, new Color(1f, 0.55f, 0.15f),
                "Goggles on, fuse lit. Hurls fish bombs that blast whole crowds.",
                "Blast", "Mega Fish", "Bigger explosions that shake the whole street.",
                T(0, 20, 3.4f, 0.42f, 1.15f), T(65, 27, 3.6f, 0.46f, 1.3f), T(100, 35, 3.8f, 0.5f, 1.45f), T(160, 46, 4f, 0.55f, 1.9f));

            Tower(TowerKind.Sparky, "Sparky", "Chain Caster", 85, new Color(0.78f, 0.5f, 1f),
                "Static-charged fur. Lightning arcs from human to human.",
                "Chains", "Thunderstorm", "Lightning jumps to up to seven humans per strike.",
                T(0, 10, 3.5f, 0.85f, 3f), T(60, 13, 3.75f, 0.95f, 4f), T(95, 17, 4f, 1.05f, 5f), T(150, 21, 4.25f, 1.15f, 7f));

            Tower(TowerKind.Nyx, "Nyx", "Sniper", 110, new Color(1f, 0.2f, 0.25f),
                "A one-eyed shadow with a scope. Huge range, massive hits, and sees invisible ninjas.",
                "", "Deadeye", "30% chance for a critical shot that deals 2.5x damage.",
                T(0, 38, 7f, 0.35f), T(75, 52, 7.5f, 0.38f), T(115, 68, 8f, 0.42f), T(180, 88, 8.6f, 0.46f));

            Tower(TowerKind.Duchess, "Duchess", "Royal Support", 120, new Color(1f, 0.8f, 0.25f),
                "Royalty does not fight. Nearby cats attack faster, kills pay more, and her aura reveals ninjas.",
                "Haste", "Royal Decree", "Maximum aura: +45% attack speed and +25% points per kill.",
                T(0, 0, 4.8f, 1f, 0.18f), T(70, 0, 5.2f, 1f, 0.26f), T(110, 0, 5.6f, 1.1f, 0.34f), T(170, 0, 6f, 1.2f, 0.45f));
        }

        static void Tower(TowerKind kind, string name, string role, int cost, Color accent, string desc,
            string extraLabel, string special, string specialDesc, params TowerTierStats[] tiers)
        {
            string file = $"{TowerPath}/{name.Replace(" ", "")}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<TowerDefinition>(file);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<TowerDefinition>();
                AssetDatabase.CreateAsset(asset, file);
            }
            asset.kind = kind;
            asset.displayName = name;
            asset.role = role;
            asset.description = desc;
            asset.extraLabel = extraLabel;
            asset.specialName = special;
            asset.specialDescription = specialDesc;
            asset.placeCost = cost;
            asset.accentColor = accent;
            asset.tiers = tiers;
            EditorUtility.SetDirty(asset);
        }

        static Dictionary<EnemyKind, EnemyDefinition> SeedEnemies()
        {
            var d = new Dictionary<EnemyKind, EnemyDefinition>();
            d[EnemyKind.Kid] = Enemy(EnemyKind.Kid, "Kid", "Fast and fragile. Wants to pet every cat.", 10, 3.3f, 0, 4, 1,
                new Color(0.96f, 0.8f, 0.68f), new Color(1f, 0.82f, 0.25f));
            d[EnemyKind.Mailman] = Enemy(EnemyKind.Mailman, "Mailman", "Steady pace, steady nerves.", 18, 2.3f, 0, 6, 1,
                new Color(0.88f, 0.72f, 0.6f), new Color(0.32f, 0.5f, 0.85f));
            d[EnemyKind.RiotGuard] = Enemy(EnemyKind.RiotGuard, "Riot Guard", "Shielded. Armor shrugs off weak hits.", 34, 1.75f, 4f, 10, 2,
                new Color(0.78f, 0.6f, 0.48f), new Color(0.18f, 0.22f, 0.3f));
            var vet = Enemy(EnemyKind.Vet, "Vet", "Heals nearby humans every second.", 24, 2.05f, 0, 9, 1,
                new Color(0.95f, 0.8f, 0.7f), new Color(0.97f, 0.97f, 0.97f));
            vet.healRadius = 2.6f;
            vet.healPerSecond = 6f;
            d[EnemyKind.Vet] = vet;
            var ninja = Enemy(EnemyKind.Ninja, "Ninja", "Invisible. Only Nyx or Duchess can reveal them.", 16, 2.9f, 0, 9, 1,
                new Color(0.86f, 0.7f, 0.58f), new Color(0.12f, 0.12f, 0.15f));
            ninja.stealth = true;
            d[EnemyKind.Ninja] = ninja;
            var catcher = Enemy(EnemyKind.DogCatcher, "Dog Catcher", "Tough, slow, and resists slows and freezes.", 60, 1.4f, 2f, 14, 2,
                new Color(0.9f, 0.74f, 0.6f), new Color(0.95f, 0.55f, 0.2f));
            catcher.slowResist = true;
            d[EnemyKind.DogCatcher] = catcher;
            var chief = Enemy(EnemyKind.AnimalControlChief, "Animal Control Chief", "Boss. Massive health, and kids scatter out when he falls.", 260, 1.15f, 5f, 45, 5,
                new Color(0.86f, 0.7f, 0.58f), new Color(0.12f, 0.12f, 0.16f));
            chief.isBoss = true;
            chief.spawnKidsOnDeath = 4;
            d[EnemyKind.AnimalControlChief] = chief;
            foreach (var e in d.Values) EditorUtility.SetDirty(e);
            return d;
        }

        static EnemyDefinition Enemy(EnemyKind kind, string name, string desc, float hp, float speed, float armor, int reward, int dmg, Color skin, Color outfit)
        {
            string file = $"{EnemyPath}/{name.Replace(" ", "")}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<EnemyDefinition>(file);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<EnemyDefinition>();
                AssetDatabase.CreateAsset(asset, file);
            }
            asset.kind = kind;
            asset.displayName = name;
            asset.description = desc;
            asset.maxHp = hp;
            asset.moveSpeed = speed;
            asset.armor = armor;
            asset.rewardPoints = reward;
            asset.baseDamage = dmg;
            asset.skinColor = skin;
            asset.outfitColor = outfit;
            asset.healRadius = 0f;
            asset.healPerSecond = 0f;
            asset.stealth = false;
            asset.slowResist = false;
            asset.isBoss = false;
            asset.spawnKidsOnDeath = 0;
            return asset;
        }

        static void SeedWaves(Dictionary<EnemyKind, EnemyDefinition> e)
        {
            var waves = new WaveData[20];
            for (int i = 0; i < 20; i++)
            {
                int w = i + 1;
                var list = new List<WaveEntry>();
                void Add(EnemyKind k, int count, float interval, float delay) =>
                    list.Add(new WaveEntry { enemy = e[k], count = count, interval = interval, startDelay = delay });

                Add(EnemyKind.Mailman, 5 + w / 2, Mathf.Max(0.55f, 1.1f - w * 0.025f), 0.5f);
                if (w >= 2) Add(EnemyKind.Kid, 2 + w / 2, 0.6f, 3f);
                if (w >= 4) Add(EnemyKind.RiotGuard, 1 + w / 4, 1.6f, 5f);
                if (w >= 6) Add(EnemyKind.Vet, 1 + w / 8, 3f, 6f);
                if (w >= 8) Add(EnemyKind.Ninja, 2 + w / 5, 0.9f, 7f);
                if (w >= 10) Add(EnemyKind.DogCatcher, 1 + (w - 10) / 3, 2.2f, 8f);
                if (w % 5 == 0) Add(EnemyKind.AnimalControlChief, w / 10 + 1, 6f, 10f);
                waves[i] = new WaveData { entries = list.ToArray() };
            }

            string file = $"{WavePath}/MainWaveSet.asset";
            var set = AssetDatabase.LoadAssetAtPath<WaveSet>(file);
            if (set == null)
            {
                set = ScriptableObject.CreateInstance<WaveSet>();
                AssetDatabase.CreateAsset(set, file);
            }
            set.waves = waves;
            EditorUtility.SetDirty(set);
        }
    }
}
#endif
using System.Collections.Generic;
using ItsCatTime.Audio;
using ItsCatTime.Core;
using ItsCatTime.Data;
using ItsCatTime.Enemies;
using ItsCatTime.Visuals;
using UnityEngine;

namespace ItsCatTime.Towers
{
    public class Tower : MonoBehaviour
    {
        public const float WorldScale = 1.5f;
        static readonly List<Tower> All = new List<Tower>();
        public static IReadOnlyList<Tower> AllTowers => All;

        public TowerDefinition Definition { get; private set; }
        public int Tier { get; private set; }
        public BuildPad Pad { get; private set; }
        public int TotalSpent { get; private set; }
        public int Kills { get; set; }
        public CatRig Rig { get; private set; }
        public TowerTierStats Stats => Definition.tiers[Tier];
        public bool IsMaxTier => Tier >= Definition.MaxTier;
        public int UpgradeCost => IsMaxTier ? 0 : Definition.tiers[Tier + 1].upgradeCost;
        public int SellValue => Mathf.RoundToInt(TotalSpent * 0.7f);

        RangeIndicator _range;
        Enemy _target;
        float _cooldown;
        float _retarget;
        int _shotCount;

        public void Initialize(TowerDefinition def, BuildPad pad)
        {
            Definition = def;
            Pad = pad;
            Tier = 0;
            TotalSpent = def.placeCost;

            transform.SetParent(pad.transform, false);
            transform.localPosition = new Vector3(0f, 0.14f, 0f);
            transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

            Rig = CatModelBuilder.Build(def.kind, def.accentColor);
            Rig.transform.SetParent(transform, false);
            Rig.SizeMultiplier = WorldScale;
            CatModelBuilder.ApplyTier(Rig, 0);
            Rig.PopIn();

            var col = gameObject.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 0.75f, 0f);
            col.radius = 0.65f;
            col.height = 1.7f;

            _range = RangeIndicator.Create(transform);
            _cooldown = 0.4f;
            All.Add(this);
        }

        void OnDestroy() => All.Remove(this);

        public void ShowRange(bool on)
        {
            if (on) _range.Show(Stats.range, Definition.accentColor);
            else _range.Hide();
        }

        public void ApplyUpgrade()
        {
            if (IsMaxTier) return;
            Tier++;
            TotalSpent += Definition.tiers[Tier].upgradeCost;
            CatModelBuilder.ApplyTier(Rig, Tier);
            Rig.Celebrate();
            Fx.Upgrade(transform.position, CatModelBuilder.TierColor(Tier));
            if (_range.gameObject.activeSelf) _range.Show(Stats.range, Definition.accentColor);
        }

        public float BuffMultiplier()
        {
            float buff = 1f;
            foreach (var t in All)
            {
                if (t == null || t == this || t.Definition.kind != TowerKind.Duchess) continue;
                float r = t.Stats.range;
                if ((t.transform.position - transform.position).sqrMagnitude <= r * r)
                    buff += t.Stats.extra;
            }
            return Mathf.Min(buff, 2f);
        }

        void Update()
        {
            if (Definition == null) return;
            float dt = Time.deltaTime;

            if (Definition.kind == TowerKind.Duchess)
            {
                UpdateDuchess(dt);
                return;
            }

            _retarget -= dt;
            if (_retarget <= 0f || !IsValidTarget(_target))
            {
                _target = AcquireTarget();
                _retarget = 0.15f;
            }

            if (_target != null)
            {
                var look = _target.transform.position - transform.position;
                look.y = 0f;
                if (look.sqrMagnitude > 0.01f)
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(look), 540f * dt);
            }

            _cooldown -= dt * BuffMultiplier();
            if (_cooldown > 0f || _target == null) return;

            Fire(_target);
            _cooldown = 1f / Mathf.Max(0.05f, Stats.fireRate);
        }

        void UpdateDuchess(float dt)
        {
            transform.Rotate(0f, 20f * dt, 0f);
            _cooldown -= dt;
            if (_cooldown > 0f) return;
            _cooldown = 1f / Mathf.Max(0.05f, Stats.fireRate);
            float r = Stats.range;
            Fx.Shockwave(transform.position + Vector3.up * 0.06f, new Color(1f, 0.82f, 0.3f, 0.28f), r * 2f, 1.1f);
            foreach (var e in Enemy.AllEnemies)
            {
                if (e == null || !e.IsAlive) continue;
                if ((e.transform.position - transform.position).sqrMagnitude <= r * r)
                    e.Reveal(1.3f);
            }
            Rig.Attack();
            AudioDirector.Instance?.PlayTowerAttack(TowerKind.Duchess, transform.position);
        }

        bool CanSee(Enemy e) => !e.IsStealthed || Definition.kind == TowerKind.Nyx;

        bool IsValidTarget(Enemy e)
        {
            if (e == null || !e.IsAlive || !CanSee(e)) return false;
            float r = Stats.range;
            return (e.transform.position - transform.position).sqrMagnitude <= r * r;
        }

        Enemy AcquireTarget()
        {
            Enemy best = null;
            float bestProgress = -1f;
            foreach (var e in Enemy.AllEnemies)
            {
                if (!IsValidTarget(e)) continue;
                if (e.Progress > bestProgress)
                {
                    bestProgress = e.Progress;
                    best = e;
                }
            }
            return best;
        }

        void Credit(bool killed)
        {
            if (killed) Kills++;
        }

        void Fire(Enemy target)
        {
            Rig.Attack();
            if (Definition.kind != TowerKind.BoomBoom)
                AudioDirector.Instance?.PlayTowerAttack(Definition.kind, transform.position);
            _shotCount++;
            var s = Stats;
            var muzzle = Rig.Muzzle.position;
            bool special = IsMaxTier;

            switch (Definition.kind)
            {
                case TowerKind.Whisker:
                {
                    Fx.Swipe(target.transform.position, target.transform.position - transform.position);
                    Credit(target.TakeDamage(s.damage, true));
                    if (special)
                    {
                        var second = Nearest(target.transform.position, s.range, target);
                        if (second != null)
                        {
                            Fx.Swipe(second.transform.position, second.transform.position - transform.position);
                            Credit(second.TakeDamage(s.damage * 0.75f, true));
                        }
                    }
                    break;
                }
                case TowerKind.Yarnie:
                    LaunchYarn(muzzle, target, s.damage, special ? 1 : 0);
                    break;
                case TowerKind.FrostMochi:
                {
                    Fx.FrostBreath(muzzle, target.AimPoint);
                    Fx.Frost(target.transform.position);
                    float radius = 1.1f;
                    foreach (var e in Enemy.AllEnemies.ToArraySafe())
                    {
                        if (e == null || !e.IsAlive) continue;
                        if ((e.transform.position - target.transform.position).sqrMagnitude > radius * radius) continue;
                        e.ApplySlow(s.extra, 1.8f);
                        Credit(e.TakeDamage(s.damage, true));
                    }
                    if (special && _shotCount % 3 == 0 && target.IsAlive) target.ApplyFreeze(0.9f);
                    break;
                }
                case TowerKind.BoomBoom:
                    LaunchFishBomb(muzzle, target, s.damage, s.extra);
                    break;
                case TowerKind.Sparky:
                    ChainLightning(muzzle, target, s.damage, Mathf.RoundToInt(s.extra));
                    break;
                case TowerKind.Nyx:
                {
                    bool crit = special && Random.value < 0.3f;
                    float dmg = crit ? s.damage * 2.5f : s.damage;
                    Fx.Tracer(muzzle, target.AimPoint, crit ? new Color(1f, 0.85f, 0.3f) : new Color(1f, 0.25f, 0.3f), crit ? 0.14f : 0.08f);
                    Fx.Burst(muzzle, new Color(1f, 0.6f, 0.4f), 6, 2f, 0.25f, 0.2f);
                    Fx.Hit(target.AimPoint, crit ? new Color(1f, 0.85f, 0.3f) : new Color(1f, 0.3f, 0.35f));
                    target.Reveal(2f);
                    Credit(target.TakeDamage(dmg, true));
                    break;
                }
            }
        }

        Enemy Nearest(Vector3 from, float range, Enemy exclude)
        {
            Enemy best = null;
            float bestD = range * range;
            foreach (var e in Enemy.AllEnemies)
            {
                if (e == null || e == exclude || !e.IsAlive || !CanSee(e)) continue;
                float d = (e.transform.position - from).sqrMagnitude;
                if (d < bestD)
                {
                    bestD = d;
                    best = e;
                }
            }
            return best;
        }

        void LaunchYarn(Vector3 from, Enemy target, float damage, int bounces)
        {
            var visual = new GameObject("Yarn");
            var c = new Color(0.55f, 0.75f, 1f);
            Part.Prim(visual.transform, PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.26f, VisualLibrary.Opaque(c, 0.1f), name: "Ball");
            Part.Mesh(visual.transform, MeshKit.Torus(0.08f), Vector3.zero, Vector3.one * 0.27f, VisualLibrary.Opaque(c * 0.75f, 0.1f), new Vector3(0f, 0f, 60f), "Wrap");
            Projectile.Launch(visual, from, target, 11f, 0.9f, 720f, (pos, hit) =>
            {
                Fx.Hit(pos, c);
                if (hit == null) return;
                Credit(hit.TakeDamage(damage, false));
                if (bounces > 0)
                {
                    var next = Nearest(pos, 2.8f, hit);
                    if (next != null) LaunchYarn(pos, next, damage * 0.7f, bounces - 1);
                }
            });
        }

        void LaunchFishBomb(Vector3 from, Enemy target, float damage, float radius)
        {
            var visual = new GameObject("FishBomb");
            var blue = VisualLibrary.Opaque(new Color(0.3f, 0.55f, 0.8f), 0.6f, 0.2f);
            Part.Prim(visual.transform, PrimitiveType.Capsule, Vector3.zero, new Vector3(0.2f, 0.24f, 0.18f), blue, new Vector3(90f, 0f, 0f), "Body");
            Part.Mesh(visual.transform, MeshKit.Cone(4), new Vector3(0f, 0f, -0.3f), new Vector3(0.2f, 0.16f, 0.05f), blue, new Vector3(-90f, 0f, 0f), "Tail");
            Part.Prim(visual.transform, PrimitiveType.Sphere, new Vector3(0f, 0.1f, 0.1f), Vector3.one * 0.08f, VisualLibrary.Emissive(new Color(1f, 0.7f, 0.2f), 3f), name: "Fuse", shadows: false);
            Projectile.Launch(visual, from, target, 8f, 2.4f, 0f, (pos, hit) =>
            {
                var ground = new Vector3(pos.x, 0f, pos.z);
                Fx.Explosion(ground, radius);
                AudioDirector.Instance?.PlayTowerAttack(TowerKind.BoomBoom, ground);
                CameraRig.Shake(0.15f, 0.2f);
                foreach (var e in Enemy.AllEnemies.ToArraySafe())
                {
                    if (e == null || !e.IsAlive) continue;
                    float d = Vector3.Distance(e.transform.position, ground);
                    if (d > radius) continue;
                    float falloff = Mathf.Lerp(1f, 0.55f, d / radius);
                    Credit(e.TakeDamage(damage * falloff, true));
                }
            });
        }

        void ChainLightning(Vector3 from, Enemy first, float damage, int jumps)
        {
            var hit = new HashSet<Enemy>();
            var current = first;
            var prev = from;
            var color = new Color(0.8f, 0.6f, 1f);
            for (int i = 0; i < jumps && current != null; i++)
            {
                hit.Add(current);
                var aim = current.AimPoint;
                Fx.Lightning(prev, aim, i == 0 ? new Color(1f, 0.9f, 0.5f) : color);
                Fx.Hit(aim, color);
                Credit(current.TakeDamage(damage * Mathf.Pow(0.85f, i), true));
                prev = aim;

                Enemy next = null;
                float best = 2.6f * 2.6f;
                foreach (var e in Enemy.AllEnemies)
                {
                    if (e == null || !e.IsAlive || hit.Contains(e)) continue;
                    float d = (e.AimPoint - aim).sqrMagnitude;
                    if (d < best)
                    {
                        best = d;
                        next = e;
                    }
                }
                current = next;
            }
        }
    }

    static class EnemyListExtensions
    {
        public static Enemy[] ToArraySafe(this IReadOnlyList<Enemy> list)
        {
            var arr = new Enemy[list.Count];
            for (int i = 0; i < arr.Length; i++) arr[i] = list[i];
            return arr;
        }
    }
}
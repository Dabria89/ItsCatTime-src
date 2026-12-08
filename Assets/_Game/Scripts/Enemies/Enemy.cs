using System.Collections.Generic;
using ItsCatTime.Core;
using ItsCatTime.Data;
using ItsCatTime.Visuals;
using UnityEngine;

namespace ItsCatTime.Enemies
{
    public class Enemy : MonoBehaviour
    {
        static readonly List<Enemy> All = new List<Enemy>();
        public static IReadOnlyList<Enemy> AllEnemies => All;

        static readonly Color FrostTint = new Color(0.55f, 0.85f, 1f);
        const float WorldScale = 1.2f;

        public EnemyDefinition Definition { get; private set; }
        public float MaxHp { get; private set; }
        public float Hp { get; private set; }
        public float Progress { get; private set; }
        public bool IsAlive { get; private set; }
        public bool IsStealthed => Definition != null && Definition.stealth && _revealTimer <= 0f;
        public Vector3 AimPoint => transform.position + Vector3.up * _aimHeight;

        PathRoute _route;
        HumanRig _rig;
        HealthBar _bar;
        float _aimHeight = 1f;
        float _slowMul = 1f;
        float _slowTimer;
        float _freezeTimer;
        float _revealTimer;
        float _healTick;

        public void Initialize(EnemyDefinition def, PathRoute route, float hpMultiplier, float startProgress = 0f)
        {
            Definition = def;
            _route = route;
            MaxHp = def.maxHp * hpMultiplier;
            Hp = MaxHp;
            Progress = startProgress;
            IsAlive = true;

            _rig = HumanModelBuilder.Build(def);
            _rig.transform.SetParent(transform, false);
            transform.localScale = Vector3.one * WorldScale;
            _aimHeight = _rig.HeadHeight * 0.6f * WorldScale;
            _bar = HealthBar.Create(transform, _rig.HeadHeight + 0.35f, def.isBoss ? 1.6f : 0.85f);

            transform.position = route.Evaluate(Progress, out var dir);
            if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(dir);
            All.Add(this);
        }

        void OnDestroy() => All.Remove(this);

        void Update()
        {
            if (!IsAlive || _route == null) return;
            float dt = Time.deltaTime;

            if (_slowTimer > 0f)
            {
                _slowTimer -= dt;
                if (_slowTimer <= 0f) _slowMul = 1f;
            }
            if (_freezeTimer > 0f) _freezeTimer -= dt;
            if (_revealTimer > 0f) _revealTimer -= dt;

            float speed = _freezeTimer > 0f ? 0f : Definition.moveSpeed * _slowMul;
            Progress += speed * dt;
            if (Progress >= _route.TotalLength)
            {
                Leak();
                return;
            }

            var pos = _route.Evaluate(Progress, out var dir);
            transform.position = pos;
            if (dir.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), dt * 10f);

            _rig.StrideSpeed = Mathf.Clamp(speed / 2.4f, 0f, 1.6f);
            _rig.SetGhost(IsStealthed);
            float tint = _freezeTimer > 0f ? 0.75f : (_slowMul < 0.99f ? 0.45f : 0f);
            _rig.SetTint(FrostTint, tint);

            if (Definition.healRadius > 0f)
            {
                _healTick -= dt;
                if (_healTick <= 0f)
                {
                    _healTick = 1f;
                    HealPulse();
                }
            }
        }

        void HealPulse()
        {
            float r2 = Definition.healRadius * Definition.healRadius;
            bool healedAny = false;
            foreach (var e in All)
            {
                if (e == null || !e.IsAlive || e.Hp >= e.MaxHp) continue;
                if ((e.transform.position - transform.position).sqrMagnitude > r2) continue;
                e.Hp = Mathf.Min(e.MaxHp, e.Hp + Definition.healPerSecond);
                e._bar.SetRatio(e.Hp / e.MaxHp);
                Fx.Heal(e.transform.position);
                healedAny = true;
            }
            if (healedAny) Fx.Shockwave(transform.position + Vector3.up * 0.05f, new Color(0.4f, 1f, 0.6f, 0.6f), Definition.healRadius * 2f, 0.6f);
        }

        public void Reveal(float seconds) => _revealTimer = Mathf.Max(_revealTimer, seconds);

        public void ApplySlow(float multiplier, float duration)
        {
            if (Definition.slowResist) multiplier = Mathf.Lerp(1f, multiplier, 0.4f);
            _slowMul = Mathf.Min(_slowMul, multiplier);
            _slowTimer = Mathf.Max(_slowTimer, duration);
        }

        public void ApplyFreeze(float duration)
        {
            if (Definition.isBoss) duration *= 0.3f;
            if (Definition.slowResist) duration *= 0.4f;
            _freezeTimer = Mathf.Max(_freezeTimer, duration);
        }

        public bool TakeDamage(float amount, bool revealsStealth = false)
        {
            if (!IsAlive) return false;
            if (IsStealthed && !revealsStealth) return false;
            if (revealsStealth) Reveal(1.5f);

            float dmg = Mathf.Max(amount * 0.25f, amount - Definition.armor);
            Hp -= dmg;
            _bar.SetRatio(Hp / MaxHp);
            _rig.Flash();
            if (Hp <= 0f)
            {
                Die();
                return true;
            }
            return false;
        }

        void Die()
        {
            IsAlive = false;
            All.Remove(this);
            Fx.Poof(transform.position);
            Fx.Coins(transform.position);
            GameManager.Instance?.OnEnemyKilled(this);
            if (_bar != null) _bar.gameObject.SetActive(false);
            _rig.PlayDeath(() => Destroy(gameObject));
        }

        void Leak()
        {
            IsAlive = false;
            All.Remove(this);
            Fx.Poof(transform.position);
            GameManager.Instance?.OnEnemyReachedBase(this);
            Destroy(gameObject);
        }
    }
}
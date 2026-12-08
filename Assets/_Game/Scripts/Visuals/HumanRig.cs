using System.Collections.Generic;
using UnityEngine;

namespace ItsCatTime.Visuals
{
    public class HumanRig : MonoBehaviour
    {
        public Transform Hips;
        public Transform Torso;
        public Transform Head;
        public Transform LegL;
        public Transform LegR;
        public Transform ArmL;
        public Transform ArmR;
        public float HeadHeight = 1.5f;
        public float StrideSpeed = 1f;

        static readonly int ColorId = Shader.PropertyToID("_Color");

        readonly List<Renderer> _renderers = new List<Renderer>();
        readonly List<Color> _baseColors = new List<Color>();
        MaterialPropertyBlock _mpb;
        Vector3 _hipsPos;
        float _phase;
        float _flash;
        float _alpha = 1f;
        float _targetAlpha = 1f;
        Color _tint = Color.white;
        float _tintAmount;
        bool _dying;
        float _deathT;
        System.Action _onDeathDone;

        public void Setup()
        {
            _mpb = new MaterialPropertyBlock();
            _hipsPos = Hips.localPosition;
            _renderers.Clear();
            _baseColors.Clear();
            foreach (var r in GetComponentsInChildren<Renderer>())
            {
                if (r.sharedMaterial == null) continue;
                _renderers.Add(r);
                _baseColors.Add(r.sharedMaterial.color);
            }
            _phase = Random.value * 6f;
        }

        public void Flash() => _flash = 1f;

        public void SetGhost(bool ghost) => _targetAlpha = ghost ? 0.22f : 1f;

        public void SetTint(Color c, float amount)
        {
            _tint = c;
            _tintAmount = amount;
        }

        public void PlayDeath(System.Action onDone)
        {
            _dying = true;
            _deathT = 0f;
            _onDeathDone = onDone;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (_dying)
            {
                _deathT += dt / 0.55f;
                float k = Mathf.Clamp01(_deathT);
                transform.localRotation = Quaternion.Euler(-85f * Ease.OutCubic(k), 0f, 0f);
                transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.6f, k);
                transform.localPosition = new Vector3(0f, -0.3f * k, 0f);
                _alpha = 1f - k;
                ApplyColors();
                if (_deathT >= 1f)
                {
                    _dying = false;
                    _onDeathDone?.Invoke();
                }
                return;
            }

            _phase += dt * 7.5f * StrideSpeed;
            float swing = Mathf.Sin(_phase);
            if (LegL != null) LegL.localRotation = Quaternion.Euler(swing * 32f, 0f, 0f);
            if (LegR != null) LegR.localRotation = Quaternion.Euler(-swing * 32f, 0f, 0f);
            if (ArmL != null) ArmL.localRotation = Quaternion.Euler(-swing * 28f, 0f, 6f);
            if (ArmR != null) ArmR.localRotation = Quaternion.Euler(swing * 28f, 0f, -6f);
            Hips.localPosition = _hipsPos + new Vector3(0f, Mathf.Abs(Mathf.Cos(_phase)) * 0.05f, 0f);
            if (Torso != null) Torso.localRotation = Quaternion.Euler(4f, swing * 5f, 0f);
            if (Head != null) Head.localRotation = Quaternion.Euler(0f, -swing * 4f, swing * 2f);

            _flash = Mathf.Max(0f, _flash - dt * 7f);
            _alpha = Mathf.MoveTowards(_alpha, _targetAlpha, dt * 3f);
            ApplyColors();
        }

        void ApplyColors()
        {
            if (_mpb == null) return;
            for (int i = 0; i < _renderers.Count; i++)
            {
                var r = _renderers[i];
                if (r == null) continue;
                var c = _baseColors[i];
                if (_tintAmount > 0f) c = Color.Lerp(c, _tint, _tintAmount);
                if (_flash > 0f) c = Color.Lerp(c, Color.white, _flash * 0.8f);
                c.a = _baseColors[i].a * _alpha;
                r.GetPropertyBlock(_mpb);
                _mpb.SetColor(ColorId, c);
                r.SetPropertyBlock(_mpb);
            }
        }
    }
}
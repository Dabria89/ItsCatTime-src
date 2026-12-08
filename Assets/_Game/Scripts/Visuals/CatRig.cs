using UnityEngine;

namespace ItsCatTime.Visuals
{
    public class CatRig : MonoBehaviour
    {
        public Transform Body;
        public Transform Head;
        public Transform EarL;
        public Transform EarR;
        public Transform Muzzle;
        public Transform TierRoot;
        public Transform[] Tail;
        public Transform[] Eyes;
        public Color Accent = Color.white;
        public float SizeMultiplier = 1f;

        Vector3 _bodyPos;
        Vector3 _bodyScale;
        Vector3 _rootScale;
        Quaternion _earLRot;
        Quaternion _earRRot;
        float _t;
        float _seed;
        float _blinkTimer;
        float _blinkT = -1f;
        float _attackT = -1f;
        float _popT = -1f;
        float _twitchT = -1f;
        float _twitchTimer;
        float _celebrateT = -1f;
        bool _ready;

        public void Setup()
        {
            _bodyPos = Body.localPosition;
            _bodyScale = Body.localScale;
            _rootScale = transform.localScale;
            _earLRot = EarL != null ? EarL.localRotation : Quaternion.identity;
            _earRRot = EarR != null ? EarR.localRotation : Quaternion.identity;
            _seed = Random.value * 10f;
            _blinkTimer = Random.Range(1.5f, 4f);
            _twitchTimer = Random.Range(2f, 6f);
            _ready = true;
        }

        public void SetBaseScale(float s)
        {
            _rootScale = Vector3.one * (s * SizeMultiplier);
            if (_popT < 0f) transform.localScale = _rootScale;
        }

        public void PopIn()
        {
            _popT = 0f;
            transform.localScale = Vector3.zero;
        }

        public void Attack() => _attackT = 0f;
        public void Celebrate() => _celebrateT = 0f;

        void Update()
        {
            if (!_ready) return;
            float dt = Time.deltaTime;
            _t += dt;

            float s = Mathf.Sin(_t * 2.2f + _seed);
            var breathe = new Vector3(1f + s * 0.015f, 1f + s * 0.03f, 1f + s * 0.015f);
            var bodyPos = _bodyPos;
            var squash = Vector3.one;

            if (_attackT >= 0f)
            {
                _attackT += dt / 0.3f;
                float k = Mathf.Sin(Mathf.Clamp01(_attackT) * Mathf.PI);
                bodyPos += new Vector3(0f, 0.05f * k, 0.2f * k);
                squash = new Vector3(1f - 0.08f * k, 1f + 0.12f * k, 1f + 0.1f * k);
                if (_attackT >= 1f) _attackT = -1f;
            }

            if (_celebrateT >= 0f)
            {
                _celebrateT += dt / 0.6f;
                float k = Mathf.Sin(Mathf.Clamp01(_celebrateT) * Mathf.PI);
                bodyPos += new Vector3(0f, 0.35f * k, 0f);
                if (_celebrateT >= 1f) _celebrateT = -1f;
            }

            Body.localPosition = bodyPos;
            Body.localScale = Vector3.Scale(Vector3.Scale(_bodyScale, breathe), squash);

            if (Head != null)
                Head.localRotation = Quaternion.Euler(Mathf.Sin(_t * 1.3f) * 3f, Mathf.Sin(_t * 0.7f + _seed) * 7f, Mathf.Sin(_t * 1.1f) * 2.5f);

            if (Tail != null)
            {
                for (int i = 0; i < Tail.Length; i++)
                {
                    if (Tail[i] == null) continue;
                    float x = (i == 0 ? -40f : 16f) + Mathf.Sin(_t * 2.4f - i * 0.55f + _seed) * 7f;
                    float y = Mathf.Sin(_t * 1.8f - i * 0.6f + _seed) * 16f;
                    Tail[i].localRotation = Quaternion.Euler(x, y, 0f);
                }
            }

            UpdateBlink(dt);
            UpdateEars(dt);

            if (_popT >= 0f)
            {
                _popT += dt / 0.45f;
                transform.localScale = _rootScale * Ease.OutBack(Mathf.Clamp01(_popT));
                if (_popT >= 1f)
                {
                    _popT = -1f;
                    transform.localScale = _rootScale;
                }
            }
        }

        void UpdateBlink(float dt)
        {
            if (Eyes == null) return;
            if (_blinkT < 0f)
            {
                _blinkTimer -= dt;
                if (_blinkTimer <= 0f) _blinkT = 0f;
                return;
            }

            _blinkT += dt / 0.16f;
            float k = 1f - Mathf.Sin(Mathf.Clamp01(_blinkT) * Mathf.PI) * 0.9f;
            foreach (var e in Eyes)
                if (e != null) e.localScale = new Vector3(1f, k, 1f);
            if (_blinkT >= 1f)
            {
                _blinkT = -1f;
                _blinkTimer = Random.Range(2f, 5f);
            }
        }

        void UpdateEars(float dt)
        {
            if (EarL == null || EarR == null) return;
            if (_twitchT < 0f)
            {
                _twitchTimer -= dt;
                if (_twitchTimer <= 0f) _twitchT = 0f;
                return;
            }

            _twitchT += dt / 0.25f;
            float k = Mathf.Sin(Mathf.Clamp01(_twitchT) * Mathf.PI) * 18f;
            EarL.localRotation = _earLRot * Quaternion.Euler(0f, 0f, k);
            if (_twitchT >= 1f)
            {
                _twitchT = -1f;
                _twitchTimer = Random.Range(2.5f, 7f);
                EarL.localRotation = _earLRot;
                EarR.localRotation = _earRRot;
            }
        }
    }
}
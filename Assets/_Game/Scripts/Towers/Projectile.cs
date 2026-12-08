using System;
using ItsCatTime.Enemies;
using UnityEngine;

namespace ItsCatTime.Towers
{
    public class Projectile : MonoBehaviour
    {
        Enemy _target;
        Vector3 _start;
        Vector3 _end;
        float _duration;
        float _t;
        float _arc;
        float _spin;
        Action<Vector3, Enemy> _onArrive;
        Vector3 _lastPos;

        public static Projectile Launch(GameObject visual, Vector3 from, Enemy target, float speed, float arcHeight, float spin, Action<Vector3, Enemy> onArrive)
        {
            var p = visual.AddComponent<Projectile>();
            p._target = target;
            p._start = from;
            p._end = target.AimPoint;
            p._duration = Mathf.Max(0.12f, Vector3.Distance(from, p._end) / speed);
            p._arc = arcHeight;
            p._spin = spin;
            p._onArrive = onArrive;
            visual.transform.position = from;
            p._lastPos = from;
            return p;
        }

        void Update()
        {
            if (_target != null && _target.IsAlive) _end = _target.AimPoint;
            _t += Time.deltaTime / _duration;
            float t = Mathf.Clamp01(_t);
            var pos = Vector3.Lerp(_start, _end, t) + Vector3.up * (_arc * 4f * t * (1f - t));
            transform.position = pos;
            var vel = pos - _lastPos;
            if (_spin != 0f) transform.Rotate(Vector3.right, _spin * Time.deltaTime, Space.Self);
            else if (vel.sqrMagnitude > 0.00001f) transform.rotation = Quaternion.LookRotation(vel.normalized);
            _lastPos = pos;

            if (t >= 1f)
            {
                _onArrive?.Invoke(_end, _target != null && _target.IsAlive ? _target : null);
                Destroy(gameObject);
            }
        }
    }
}
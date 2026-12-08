using UnityEngine;

namespace ItsCatTime.Core
{
    public class PathRoute : MonoBehaviour
    {
        [SerializeField] Vector3[] points;

        float[] _cumulative;
        float _total;

        public float TotalLength
        {
            get
            {
                EnsureCache();
                return _total;
            }
        }

        public void SetPoints(Vector3[] pts)
        {
            points = pts;
            _cumulative = null;
        }

        void EnsureCache()
        {
            if (_cumulative != null && _cumulative.Length == points.Length) return;
            _cumulative = new float[points.Length];
            _total = 0f;
            for (int i = 1; i < points.Length; i++)
            {
                _total += Vector3.Distance(points[i - 1], points[i]);
                _cumulative[i] = _total;
            }
        }

        public Vector3 Evaluate(float distance, out Vector3 direction)
        {
            EnsureCache();
            if (points == null || points.Length < 2)
            {
                direction = Vector3.forward;
                return transform.position;
            }

            distance = Mathf.Clamp(distance, 0f, _total);
            for (int i = 1; i < points.Length; i++)
            {
                if (distance <= _cumulative[i])
                {
                    float segLen = _cumulative[i] - _cumulative[i - 1];
                    float t = segLen > 0f ? (distance - _cumulative[i - 1]) / segLen : 0f;
                    direction = (points[i] - points[i - 1]).normalized;
                    return Vector3.Lerp(points[i - 1], points[i], t);
                }
            }

            direction = (points[points.Length - 1] - points[points.Length - 2]).normalized;
            return points[points.Length - 1];
        }

#if UNITY_EDITOR
        void OnDrawGizmos()
        {
            if (points == null) return;
            Gizmos.color = new Color(1f, 0.5f, 0.2f, 0.9f);
            for (int i = 1; i < points.Length; i++)
                Gizmos.DrawLine(points[i - 1] + Vector3.up * 0.2f, points[i] + Vector3.up * 0.2f);
        }
#endif
    }
}
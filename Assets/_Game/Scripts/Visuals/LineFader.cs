using UnityEngine;

namespace ItsCatTime.Visuals
{
    public class LineFader : MonoBehaviour
    {
        LineRenderer _lr;
        float _life;
        float _t;
        float _width;

        public void Init(float life, float width)
        {
            _lr = GetComponent<LineRenderer>();
            _life = life;
            _width = width;
        }

        void Update()
        {
            _t += Time.deltaTime;
            float k = 1f - Mathf.Clamp01(_t / _life);
            if (_lr != null)
            {
                _lr.startWidth = _width * k;
                _lr.endWidth = _width * 0.6f * k;
            }
            if (_t >= _life) Destroy(gameObject);
        }
    }
}
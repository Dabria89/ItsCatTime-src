using UnityEngine;

namespace ItsCatTime.Visuals
{
    public class ShockwaveFx : MonoBehaviour
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");
        float _diameter;
        float _duration;
        float _alpha;
        float _t;
        Renderer _r;
        MaterialPropertyBlock _mpb;
        Color _base;

        public void Init(float diameter, float duration, float alpha)
        {
            _diameter = diameter;
            _duration = duration;
            _alpha = alpha;
            _r = GetComponent<Renderer>();
            _mpb = new MaterialPropertyBlock();
            _base = _r.sharedMaterial.color;
        }

        void Update()
        {
            if (_mpb == null)
            {
                Destroy(gameObject);
                return;
            }
            _t += Time.deltaTime;
            float k = Mathf.Clamp01(_t / _duration);
            float s = Mathf.Lerp(0.2f, _diameter, Ease.OutCubic(k));
            transform.localScale = new Vector3(s, 1f, s);
            var c = _base;
            c.a = _alpha * (1f - k);
            _r.GetPropertyBlock(_mpb);
            _mpb.SetColor(ColorId, c);
            _r.SetPropertyBlock(_mpb);
            if (_t >= _duration) Destroy(gameObject);
        }
    }
}
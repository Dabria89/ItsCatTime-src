using UnityEngine;

namespace ItsCatTime.Visuals
{
    public class HealthBar : MonoBehaviour
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");

        Transform _fill;
        Transform _back;
        Renderer _fillRenderer;
        MaterialPropertyBlock _mpb;
        float _width;
        float _shown = 1f;
        float _target = 1f;
        float _visibleTimer;
        Camera _cam;

        public static HealthBar Create(Transform owner, float height, float width)
        {
            var pivot = new GameObject("HealthBar");
            pivot.transform.SetParent(owner, false);
            pivot.transform.localPosition = new Vector3(0f, height, 0f);
            var bar = pivot.AddComponent<HealthBar>();
            bar._width = width;
            var backMat = VisualLibrary.Opaque(new Color(0.08f, 0.08f, 0.12f), 0f);
            var fillMat = VisualLibrary.Emissive(new Color(0.4f, 1f, 0.5f), 0.6f);
            bar._back = Part.Prim(pivot.transform, PrimitiveType.Cube, Vector3.zero, new Vector3(width + 0.06f, 0.13f, 0.02f), backMat, name: "Back", shadows: false).transform;
            bar._fill = Part.Prim(pivot.transform, PrimitiveType.Cube, new Vector3(0f, 0f, -0.012f), new Vector3(width, 0.08f, 0.02f), fillMat, name: "Fill", shadows: false).transform;
            bar._fillRenderer = bar._fill.GetComponent<Renderer>();
            bar._mpb = new MaterialPropertyBlock();
            pivot.SetActive(true);
            bar.SetVisible(false);
            return bar;
        }

        public void SetRatio(float ratio)
        {
            _target = Mathf.Clamp01(ratio);
            if (_target < 0.999f)
            {
                _visibleTimer = 3f;
                SetVisible(true);
            }
        }

        void SetVisible(bool on)
        {
            if (_back != null) _back.gameObject.SetActive(on);
            if (_fill != null) _fill.gameObject.SetActive(on);
        }

        void LateUpdate()
        {
            if (_cam == null) _cam = Camera.main;
            if (_cam != null) transform.rotation = _cam.transform.rotation;

            _shown = Mathf.MoveTowards(_shown, _target, Time.deltaTime * 2.5f);
            float w = _width * _shown;
            _fill.localScale = new Vector3(Mathf.Max(0.001f, w), 0.08f, 0.02f);
            _fill.localPosition = new Vector3(-(_width - w) * 0.5f, 0f, -0.012f);

            var c = _shown > 0.6f ? Color.Lerp(new Color(1f, 0.85f, 0.25f), new Color(0.4f, 1f, 0.5f), (_shown - 0.6f) / 0.4f)
                : Color.Lerp(new Color(1f, 0.3f, 0.3f), new Color(1f, 0.85f, 0.25f), _shown / 0.6f);
            _fillRenderer.GetPropertyBlock(_mpb);
            _mpb.SetColor(ColorId, c);
            _mpb.SetColor("_EmissionColor", c * 0.6f);
            _fillRenderer.SetPropertyBlock(_mpb);

            if (_visibleTimer > 0f)
            {
                _visibleTimer -= Time.deltaTime;
                if (_visibleTimer <= 0f && _target >= 0.999f) SetVisible(false);
            }
        }
    }
}

using UnityEngine;

namespace ItsCatTime.Visuals
{
    public class RangeIndicator : MonoBehaviour
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");
        Transform _disc;
        Transform _ring;
        Renderer _discR;
        Renderer _ringR;
        MaterialPropertyBlock _mpb;
        float _radius = 1f;
        float _shown;

        public static RangeIndicator Create(Transform parent)
        {
            var go = new GameObject("RangeIndicator");
            go.transform.SetParent(parent, false);
            var ri = go.AddComponent<RangeIndicator>();
            ri._disc = Part.Mesh(go.transform, MeshKit.Disc(64), new Vector3(0f, 0.03f, 0f), Vector3.one, VisualLibrary.Fade(new Color(1f, 1f, 1f, 1f), 0f), name: "Disc", shadows: false).transform;
            ri._ring = Part.Mesh(go.transform, MeshKit.Ring(0.96f, 96), new Vector3(0f, 0.035f, 0f), Vector3.one, VisualLibrary.Fade(new Color(1f, 1f, 1f, 1f), 0f), name: "Ring", shadows: false).transform;
            ri._discR = ri._disc.GetComponent<Renderer>();
            ri._ringR = ri._ring.GetComponent<Renderer>();
            ri._mpb = new MaterialPropertyBlock();
            go.SetActive(false);
            return ri;
        }

        public void Show(float radius, Color color)
        {
            _radius = radius;
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
                _shown = 0f;
            }
            SetColor(_discR, new Color(color.r, color.g, color.b, 0.14f));
            SetColor(_ringR, new Color(color.r, color.g, color.b, 0.85f));
        }

        public void Hide() => gameObject.SetActive(false);

        void SetColor(Renderer r, Color c)
        {
            r.GetPropertyBlock(_mpb);
            _mpb.SetColor(ColorId, c);
            r.SetPropertyBlock(_mpb);
        }

        void Update()
        {
            _shown = Mathf.MoveTowards(_shown, 1f, Time.unscaledDeltaTime * 5f);
            float d = _radius * 2f * Ease.OutBack(_shown);
            _disc.localScale = new Vector3(d, 1f, d);
            _ring.localScale = new Vector3(d, 1f, d);
        }
    }
}

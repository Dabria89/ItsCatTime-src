using ItsCatTime.Towers;
using UnityEngine;

namespace ItsCatTime.Core
{
    public enum PadState { Idle, Available, Hover, Blocked }

    public class BuildPad : MonoBehaviour
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly Color AvailableColor = new Color(0.45f, 1f, 0.75f);
        static readonly Color HoverColor = new Color(1f, 0.85f, 0.35f);
        static readonly Color BlockedColor = new Color(1f, 0.35f, 0.4f);

        [SerializeField] Renderer glow;
        [SerializeField] Renderer top;
        [SerializeField] Transform emblem;

        public bool Occupied => Occupant != null;
        public Tower Occupant { get; private set; }

        PadState _state;
        MaterialPropertyBlock _mpb;
        float _alpha;

        public void Bind(Renderer glowRenderer, Renderer topRenderer, Transform emblemRoot)
        {
            glow = glowRenderer;
            top = topRenderer;
            emblem = emblemRoot;
        }

        void Awake()
        {
            _mpb = new MaterialPropertyBlock();
            ApplyGlow(0f, Color.white);
        }

        public void SetState(PadState state) => _state = state;

        public void Assign(Tower tower)
        {
            Occupant = tower;
            if (emblem != null) emblem.gameObject.SetActive(tower == null);
        }

        void Update()
        {
            float targetAlpha = 0f;
            Color c = AvailableColor;
            float scale = 1f;
            switch (_state)
            {
                case PadState.Available:
                    targetAlpha = 0.7f + Mathf.Sin(Time.unscaledTime * 4f) * 0.25f;
                    scale = 1f + Mathf.Sin(Time.unscaledTime * 4f) * 0.04f;
                    break;
                case PadState.Hover:
                    targetAlpha = 1f;
                    c = HoverColor;
                    scale = 1.15f;
                    break;
                case PadState.Blocked:
                    targetAlpha = 0.9f;
                    c = BlockedColor;
                    break;
            }
            _alpha = Mathf.MoveTowards(_alpha, targetAlpha, Time.unscaledDeltaTime * 5f);
            ApplyGlow(_alpha, c);
            if (glow != null)
            {
                var s = Mathf.Lerp(glow.transform.localScale.x, 1.75f * scale, Time.unscaledDeltaTime * 12f);
                glow.transform.localScale = new Vector3(s, 1f, s);
            }
        }

        void ApplyGlow(float alpha, Color c)
        {
            if (glow == null || _mpb == null) return;
            glow.enabled = alpha > 0.01f;
            c.a = alpha;
            glow.GetPropertyBlock(_mpb);
            _mpb.SetColor(ColorId, c);
            glow.SetPropertyBlock(_mpb);
        }
    }
}
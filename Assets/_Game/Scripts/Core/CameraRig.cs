using UnityEngine;

namespace ItsCatTime.Core
{
    public class CameraRig : MonoBehaviour
    {
        static CameraRig _instance;

        [SerializeField] Vector3 focus = new Vector3(0f, 0f, -2.4f);
        [SerializeField] float gameplayDistance = 36f;
        [SerializeField] float gameplayPitch = 58f;
        [SerializeField] float menuDistance = 26f;
        [SerializeField] float menuPitch = 30f;

        float _orbit = 20f;
        float _blend;
        float _zoom = 1f;
        float _shakeTime;
        float _shakeAmount;
        bool _gameplay;

        void Awake()
        {
            _instance = this;
            GameEvents.StateChanged += OnState;
        }

        void OnDestroy()
        {
            GameEvents.StateChanged -= OnState;
            if (_instance == this) _instance = null;
        }

        void OnState(GameState s) => _gameplay = s != GameState.MainMenu;

        public static void Shake(float amount, float time)
        {
            if (_instance == null) return;
            _instance._shakeAmount = Mathf.Max(_instance._shakeAmount, amount);
            _instance._shakeTime = Mathf.Max(_instance._shakeTime, time);
        }

        void LateUpdate()
        {
            float dt = Time.unscaledDeltaTime;
            _blend = Mathf.MoveTowards(_blend, _gameplay ? 1f : 0f, dt * 0.9f);
            float k = Mathf.SmoothStep(0f, 1f, _blend);

            if (!_gameplay) _orbit += dt * 6f;
            else _orbit = Mathf.LerpAngle(_orbit, 0f, dt * 2.5f);

            if (_gameplay)
            {
                float scroll = Input.mouseScrollDelta.y;
                if (Mathf.Abs(scroll) > 0.01f) _zoom = Mathf.Clamp(_zoom - scroll * 0.06f, 0.72f, 1.1f);
            }

            float pitch = Mathf.Lerp(menuPitch, gameplayPitch, k);
            float dist = Mathf.Lerp(menuDistance, gameplayDistance * _zoom, k);
            float yaw = Mathf.Lerp(_orbit, 0f, k);
            var rot = Quaternion.Euler(pitch, yaw, 0f);
            var target = Vector3.Lerp(new Vector3(0f, 1.5f, 0f), focus, k);
            var pos = target - rot * Vector3.forward * dist;

            if (_shakeTime > 0f)
            {
                _shakeTime -= dt;
                pos += Random.insideUnitSphere * _shakeAmount;
                if (_shakeTime <= 0f) _shakeAmount = 0f;
            }

            transform.SetPositionAndRotation(pos, rot);
        }
    }
}
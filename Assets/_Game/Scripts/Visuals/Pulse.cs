using UnityEngine;

namespace ItsCatTime.Visuals
{
    public class Pulse : MonoBehaviour
    {
        public float Amount = 0.08f;
        public float Speed = 3f;
        Vector3 _base;

        void Awake() => _base = transform.localScale;

        void Update()
        {
            float k = 1f + Mathf.Sin(Time.time * Speed) * Amount;
            transform.localScale = _base * k;
        }
    }
}
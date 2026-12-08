using UnityEngine;

namespace ItsCatTime.Visuals
{
    public class Orbiter : MonoBehaviour
    {
        public float Speed = 60f;
        public float BobAmount = 0.05f;
        public float BobSpeed = 2f;
        Vector3 _base;
        float _seed;

        void Awake()
        {
            _base = transform.localPosition;
            _seed = Random.value * 6f;
        }

        void Update()
        {
            transform.Rotate(0f, Speed * Time.deltaTime, 0f, Space.Self);
            transform.localPosition = _base + Vector3.up * Mathf.Sin(Time.time * BobSpeed + _seed) * BobAmount;
        }
    }
}
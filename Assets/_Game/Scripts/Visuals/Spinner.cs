using UnityEngine;

namespace ItsCatTime.Visuals
{
    public class Spinner : MonoBehaviour
    {
        public Vector3 Axis = Vector3.up;
        public float Speed = 90f;

        void Update() => transform.Rotate(Axis, Speed * Time.deltaTime, Space.Self);
    }
}
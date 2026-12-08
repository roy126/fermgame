using UnityEngine;

namespace FermGame.Presentation
{
    public sealed class AnimalMotion : MonoBehaviour
    {
        private Quaternion _baseRotation;
        private string _type;
        private float _seed;

        public void Configure(string type)
        {
            _type = type;
            _baseRotation = transform.localRotation;
            _seed = transform.position.x * 0.7f + transform.position.z * 1.3f;
        }

        private void Update()
        {
            float t = Time.time + _seed;
            float pitch = 0f;
            float yaw = 0f;
            float roll = 0f;

            switch (_type)
            {
                case "chicken":
                    pitch = Mathf.Max(0f, Mathf.Sin(t * 2.4f)) * 14f;
                    yaw = Mathf.Sin(t * 0.8f) * 6f;
                    break;
                case "cow":
                    pitch = Mathf.Sin(t * 0.7f) * 2.5f;
                    yaw = Mathf.Sin(t * 0.45f) * 4f;
                    break;
                default:
                    pitch = Mathf.Sin(t * 1.6f) * 3.5f;
                    roll = Mathf.Sin(t * 1.2f) * 2.5f;
                    break;
            }

            transform.localRotation = _baseRotation * Quaternion.Euler(pitch, yaw, roll);
        }
    }
}

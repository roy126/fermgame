using UnityEngine;

namespace FermGame.Presentation
{
    public sealed class IdleMotion : MonoBehaviour
    {
        private float _baseY;
        private float _amplitude;
        private float _speed;
        private float _phase;

        public void Configure(float amplitude, float speed, float phase)
        {
            _baseY = transform.localPosition.y;
            _amplitude = amplitude;
            _speed = speed;
            _phase = phase;
        }

        private void Update()
        {
            var position = transform.localPosition;
            position.y = _baseY + Mathf.Sin(Time.time * _speed + _phase) * _amplitude;
            transform.localPosition = position;
        }
    }
}

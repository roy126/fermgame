using UnityEngine;

namespace FermGame.Presentation
{
    public sealed class FarmCamera : MonoBehaviour
    {
        public Vector3 Target = new Vector3(0f, 0f, -2f);
        public float Distance = 32f;
        public float Yaw = 45f;
        public float Pitch = 55f;
        public float MinDistance = 12f;
        public float MaxDistance = 45f;
        public Vector2 PanBounds = new Vector2(14f, 12f);

        private Vector3 _lastMouse;
        private Vector2 _lastTouchMid;
        private float _lastPinch;

        private void Start()
        {
            Apply();
        }

        private void Update()
        {
            HandleKeyboard();
            HandleMouse();
            HandleTouch();
            Apply();
        }

        private void HandleKeyboard()
        {
            float speed = Distance * 0.6f * Time.unscaledDeltaTime;
            var move = Vector3.zero;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) move.z += 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) move.z -= 1f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) move.x -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) move.x += 1f;
            if (move.sqrMagnitude > 0f)
            {
                var rotated = Quaternion.Euler(0f, Yaw, 0f) * move.normalized;
                Target += rotated * speed;
                ClampTarget();
            }
        }

        private void HandleMouse()
        {
            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                Distance = Mathf.Clamp(Distance - scroll * 1.5f, MinDistance, MaxDistance);
            }

            if (Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
            {
                _lastMouse = Input.mousePosition;
            }

            if (Input.GetMouseButton(1) || Input.GetMouseButton(2))
            {
                Vector3 delta = Input.mousePosition - _lastMouse;
                _lastMouse = Input.mousePosition;
                var move = new Vector3(-delta.x, 0f, -delta.y) * (Distance * 0.0025f);
                Target += Quaternion.Euler(0f, Yaw, 0f) * move;
                ClampTarget();
            }
        }

        private void HandleTouch()
        {
            if (Input.touchCount == 2)
            {
                Touch first = Input.GetTouch(0);
                Touch second = Input.GetTouch(1);
                Vector2 mid = (first.position + second.position) * 0.5f;
                float pinch = Vector2.Distance(first.position, second.position);

                if (first.phase == TouchPhase.Began || second.phase == TouchPhase.Began)
                {
                    _lastTouchMid = mid;
                    _lastPinch = pinch;
                    return;
                }

                Vector2 delta = mid - _lastTouchMid;
                _lastTouchMid = mid;
                Target += new Vector3(-delta.x, 0f, -delta.y) * (Distance * 0.0018f);
                ClampTarget();

                float pinchDelta = pinch - _lastPinch;
                _lastPinch = pinch;
                Distance = Mathf.Clamp(Distance - pinchDelta * 0.02f, MinDistance, MaxDistance);
            }
        }

        private void ClampTarget()
        {
            Target.x = Mathf.Clamp(Target.x, -PanBounds.x, PanBounds.x);
            Target.z = Mathf.Clamp(Target.z, -PanBounds.y, PanBounds.y);
        }

        private void Apply()
        {
            var rotation = Quaternion.Euler(Pitch, Yaw, 0f);
            transform.position = Target + rotation * Vector3.back * Distance;
            transform.LookAt(Target);
        }
    }
}

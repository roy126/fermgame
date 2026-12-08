using FermGame.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FermGame.Presentation
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        private GameSession _session;
        private FarmView _farm;
        private GameHud _hud;
        private NotificationService _notifications;
        private Vector2 _pointerDown;
        private bool _pointerOverUi;
        private float _nextRefresh;
        private float _nextSave;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrap()
        {
            if (FindAnyObjectByType<GameBootstrap>() != null) return;
            var go = new GameObject("GameBootstrap");
            go.AddComponent<GameBootstrap>();
        }

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.SystemSetting;

            var save = SaveService.LoadOrCreate();
            var clock = new LocalGameClock(save.LastSeenUtcMs);
            _session = new GameSession(save, clock);

            var audioGo = new GameObject("Audio");
            audioGo.transform.SetParent(transform, false);
            audioGo.AddComponent<AudioService>();
            _session.Sound += AudioService.Play;

            var notificationGo = new GameObject("Notifications");
            notificationGo.transform.SetParent(transform, false);
            _notifications = notificationGo.AddComponent<NotificationService>();
            _notifications.Initialize(_session);

            EnsureCamera();
            EnsureLight();

            var farmGo = new GameObject("Farm");
            farmGo.transform.SetParent(transform, false);
            _farm = farmGo.AddComponent<FarmView>();
            _farm.Build(_session);

            var hudGo = new GameObject("HUD");
            hudGo.transform.SetParent(transform, false);
            _hud = hudGo.AddComponent<GameHud>();
            _hud.Build(_session, _farm);

            _nextSave = Time.unscaledTime + 10f;
            _hud.Refresh();
        }

        private void EnsureCamera()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                go.tag = "MainCamera";
                camera = go.GetComponent<Camera>();
            }

            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.56f, 0.78f, 0.92f);
            camera.fieldOfView = 40f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 120f;

            if (camera.GetComponent<FarmCamera>() == null) camera.gameObject.AddComponent<FarmCamera>();
            var farmCamera = camera.GetComponent<FarmCamera>();
            farmCamera.Target = new Vector3(0f, 0f, -2f);
            farmCamera.Distance = 32f;
            farmCamera.Pitch = 55f;
            farmCamera.Yaw = 45f;
        }

        private void EnsureLight()
        {
            var light = FindAnyObjectByType<Light>();
            if (light == null)
            {
                var go = new GameObject("Sun", typeof(Light));
                light = go.GetComponent<Light>();
                light.type = LightType.Directional;
            }

            light.color = new Color(1f, 0.95f, 0.84f);
            light.intensity = 1.05f;
            light.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            RenderSettings.ambientLight = new Color(0.52f, 0.55f, 0.50f);
        }

        private void Update()
        {
            if (_session == null) return;

            if (Time.unscaledTime >= _nextRefresh)
            {
                _nextRefresh = Time.unscaledTime + 0.25f;
                _session.Tick();
                _farm.Refresh();
                _farm.UpdateTutorialPointer(_session.TutorialStep);
                _hud.Refresh();
            }

            if (Time.unscaledTime >= _nextSave)
            {
                _nextSave = Time.unscaledTime + 10f;
                SaveService.Save(_session.Data);
            }

            HandleTap();
        }

        private void HandleTap()
        {
            if (Input.touchCount > 1) return;

            if (Input.GetMouseButtonDown(0))
            {
                _pointerDown = Input.mousePosition;
                _pointerOverUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            }

            if (!Input.GetMouseButtonUp(0)) return;
            if (_pointerOverUi) return;
            if (Vector2.Distance(_pointerDown, Input.mousePosition) > 24f) return;

            var camera = Camera.main;
            if (camera == null) return;

            Ray ray = camera.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, 200f)) return;

            var interactable = hit.collider.GetComponentInParent<Interactable>();
            interactable?.Invoke();
        }

        private void OnApplicationPause(bool paused)
        {
            if (_session == null) return;
            if (paused)
            {
                SaveService.Save(_session.Data);
                _notifications?.Schedule();
            }
            else
            {
                _notifications?.CancelAll();
            }
        }

        private void OnApplicationQuit()
        {
            if (_session != null)
            {
                _session.Sound -= AudioService.Play;
                SaveService.Save(_session.Data);
            }
        }
    }
}

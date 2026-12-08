using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FermGame.Core;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using Unity.Notifications.Android;
#endif

namespace FermGame.Presentation
{
    public sealed class NotificationService : MonoBehaviour
    {
        private const string ChannelId = "farm_ready";
        private const int MaxScheduled = 8;

        public static NotificationService Instance { get; private set; }

        private GameSession _session;
        private bool _initialized;

        public void Initialize(GameSession session)
        {
            Instance = this;
            _session = session;
            _initialized = true;

#if UNITY_ANDROID && !UNITY_EDITOR
            var channel = new AndroidNotificationChannel
            {
                Id = ChannelId,
                Name = "Farm ready",
                Description = "Crops, animals and production are ready",
                Importance = Importance.Default
            };
            AndroidNotificationCenter.RegisterNotificationChannel(channel);

            if (!PlayerPrefs.HasKey("notification_permission_asked"))
            {
                PlayerPrefs.SetInt("notification_permission_asked", 1);
                PlayerPrefs.Save();
                StartCoroutine(RequestPermission());
            }
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private IEnumerator RequestPermission()
        {
            var request = new PermissionRequest();
            while (request.Status == PermissionStatus.RequestPending)
            {
                yield return null;
            }
        }
#endif

        public void Schedule()
        {
            if (!_initialized || _session == null) return;

#if UNITY_ANDROID && !UNITY_EDITOR
            AndroidNotificationCenter.CancelAllScheduledNotifications();
            AndroidNotificationCenter.CancelAllNotifications();

            var now = DateTimeOffset.Now;
            var notifications = new List<(DateTime fire, string title, string text)>();

            foreach (var plot in _session.Data.Plots)
            {
                if (plot.IsEmpty || plot.ReadyAtMs <= _session.NowMs) continue;
                var crop = GameCatalog.Crops[plot.CropId];
                var fire = DateTimeOffset.FromUnixTimeMilliseconds(plot.ReadyAtMs).LocalDateTime;
                notifications.Add((fire, crop.Name + " is ready", "Tap the field to harvest."));
            }

            foreach (var animal in _session.Data.Animals)
            {
                if (!animal.HasProduct || animal.ReadyAtMs <= _session.NowMs) continue;
                var def = GameCatalog.Animals[animal.TypeId];
                var fire = DateTimeOffset.FromUnixTimeMilliseconds(animal.ReadyAtMs).LocalDateTime;
                notifications.Add((fire, GameCatalog.ItemName(def.ProductItemId) + " is ready", "Tap the " + def.Name.ToLowerInvariant() + " to collect."));
            }

            foreach (var building in _session.Data.Buildings)
            {
                if (!GameCatalog.Buildings.TryGetValue(building.TypeId, out var def)) continue;
                foreach (var job in building.Jobs)
                {
                    if (job.EndMs <= _session.NowMs) continue;
                    if (!GameCatalog.Recipes.TryGetValue(job.RecipeId, out var recipe)) continue;
                    var fire = DateTimeOffset.FromUnixTimeMilliseconds(job.EndMs).LocalDateTime;
                    notifications.Add((fire, def.Name + ": " + recipe.Name + " ready", "Tap the building to collect."));
                }
            }

            foreach (var item in notifications.OrderBy(n => n.fire).Take(MaxScheduled))
            {
                if (item.fire <= now.AddSeconds(10)) continue;
                var notification = new AndroidNotification
                {
                    Title = item.title,
                    Text = item.text,
                    FireTime = item.fire
                };
                AndroidNotificationCenter.SendNotification(notification, ChannelId);
            }
#endif
        }

        public void CancelAll()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            AndroidNotificationCenter.CancelAllScheduledNotifications();
            AndroidNotificationCenter.CancelAllNotifications();
#endif
        }

        public void ScheduleTest()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            var notification = new AndroidNotification
            {
                Title = "Farm test",
                Text = "Notifications work.",
                FireTime = DateTime.Now.AddSeconds(5)
            };
            AndroidNotificationCenter.SendNotification(notification, ChannelId);
            Toast("Test notification in 5 seconds. Close the app.");
#else
            Toast("Notifications are Android only.");
#endif
        }

        private static void Toast(string message)
        {
            var hud = FindAnyObjectByType<GameHud>();
            if (hud != null) hud.ShowToast(message);
        }
    }
}

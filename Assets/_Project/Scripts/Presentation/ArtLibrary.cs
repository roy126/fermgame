using System.Collections.Generic;
using UnityEngine;

namespace FermGame.Presentation
{
    public static class ArtLibrary
    {
        private static readonly Dictionary<string, GameObject> Cache = new Dictionary<string, GameObject>();

        public static GameObject Load(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            if (Cache.TryGetValue(path, out var cached)) return cached;

            var prefab = Resources.Load<GameObject>(path);
            Cache[path] = prefab;
            return prefab;
        }

        public static GameObject Spawn(string path, Transform parent, Vector3 localPosition, float yaw = 0f, float scale = 1f)
        {
            var prefab = Load(path);
            if (prefab == null)
            {
                Debug.LogWarning("ART MISS " + path);
                return null;
            }

            var instance = Object.Instantiate(prefab, parent);
            instance.name = prefab.name;
            instance.transform.localPosition = localPosition;
            instance.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            instance.transform.localScale = Vector3.one * scale;
            return instance;
        }
    }
}

using System.Text;
using UnityEditor;
using UnityEngine;

namespace FermGame.Editor
{
    public static class ArtCheck
    {
        [MenuItem("FermGame/Setup/Check Art Bounds")]
        public static void CheckArtBounds()
        {
            var assets = Resources.LoadAll<GameObject>("Art");
            var builder = new StringBuilder();
            builder.AppendLine("ART ASSETS " + assets.Length);

            foreach (var asset in assets)
            {
                var bounds = CalculateBounds(asset);
                builder.AppendLine($"{asset.name} | size {bounds.size.x:0.00} x {bounds.size.y:0.00} x {bounds.size.z:0.00} | center {bounds.center.x:0.00},{bounds.center.y:0.00},{bounds.center.z:0.00}");
            }

            Debug.Log(builder.ToString());
        }

        private static Bounds CalculateBounds(GameObject prefab)
        {
            var renderers = prefab.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(Vector3.zero, Vector3.zero);

            var bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }
            return bounds;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace FermGame.Presentation
{
    public static class PrimitiveFactory
    {
        private static readonly Dictionary<int, Material> Materials = new Dictionary<int, Material>();
        private static Material _baseMaterial;

        private static Material MaterialFor(Color color)
        {
            int key = ColorUtility.ToHtmlStringRGBA(color).GetHashCode();
            if (Materials.TryGetValue(key, out var material) && material != null) return material;

            if (_baseMaterial == null) _baseMaterial = Resources.Load<Material>("Prototype");
            if (_baseMaterial != null)
            {
                material = new Material(_baseMaterial) { color = color };
            }
            else
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                material = new Material(shader) { color = color };
            }

            material.name = "Mat_" + ColorUtility.ToHtmlStringRGB(color);
            Materials[key] = material;
            return material;
        }

        public static GameObject Cube(Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider = true)
        {
            return Create(PrimitiveType.Cube, parent, name, position, scale, color, collider);
        }

        public static GameObject Sphere(Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider = true)
        {
            return Create(PrimitiveType.Sphere, parent, name, position, scale, color, collider);
        }

        public static GameObject Capsule(Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider = true)
        {
            return Create(PrimitiveType.Capsule, parent, name, position, scale, color, collider);
        }

        public static GameObject Cylinder(Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider = true)
        {
            return Create(PrimitiveType.Cylinder, parent, name, position, scale, color, collider);
        }

        private static GameObject Create(PrimitiveType type, Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = MaterialFor(color);

            var existing = go.GetComponent<Collider>();
            if (!collider)
            {
                if (existing != null) Object.Destroy(existing);
            }
            else if (existing == null)
            {
                switch (type)
                {
                    case PrimitiveType.Sphere:
                        go.AddComponent<SphereCollider>();
                        break;
                    case PrimitiveType.Capsule:
                    case PrimitiveType.Cylinder:
                        go.AddComponent<CapsuleCollider>();
                        break;
                    default:
                        go.AddComponent<BoxCollider>();
                        break;
                }
            }

            return go;
        }

        public static TextMesh Label(Transform parent, string text, Vector3 position, float size, Color color)
        {
            var go = new GameObject("Label_" + text, typeof(TextMesh));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;

            var mesh = go.GetComponent<TextMesh>();
            mesh.text = text;
            mesh.font = UiFactory.DefaultFont;
            mesh.fontSize = 32;
            mesh.characterSize = size;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.color = color;
            mesh.richText = false;

            go.AddComponent<Billboard>();
            return mesh;
        }

        public static void SetColor(GameObject go, Color color)
        {
            if (go == null) return;
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = MaterialFor(color);
        }
    }

    public sealed class Billboard : MonoBehaviour
    {
        private void LateUpdate()
        {
            var camera = Camera.main;
            if (camera == null) return;
            transform.rotation = Quaternion.LookRotation(transform.position - camera.transform.position, Vector3.up);
        }
    }
}

using UnityEngine;

namespace Citygame.World
{
    /// <summary>Lightweight, fully 3D furnished home interior with an attached garage bay.</summary>
    public sealed class PlayerHomeInterior : MonoBehaviour
    {
        public static PlayerHomeInterior Create(Vector3 origin)
        {
            GameObject root = new GameObject("Player Owned Home Interior");
            root.transform.position = origin;
            PlayerHomeInterior home = root.AddComponent<PlayerHomeInterior>();
            Material floor = Mat(new Color(0.48f, 0.42f, 0.34f));
            Material wall = Mat(new Color(0.82f, 0.77f, 0.67f));
            Material dark = Mat(new Color(0.19f, 0.22f, 0.24f));
            Material wood = Mat(new Color(0.34f, 0.20f, 0.12f));
            Material fabric = Mat(new Color(0.15f, 0.34f, 0.39f));
            Material white = Mat(new Color(0.86f, 0.86f, 0.81f));
            Material glass = Mat(new Color(0.22f, 0.43f, 0.52f));

            Cube(root.transform, "Home floor", new Vector3(0f, -0.12f, 0f), new Vector3(20f, 0.24f, 14f), floor);
            Cube(root.transform, "Home rear wall", new Vector3(0f, 2f, 7f), new Vector3(20f, 4f, 0.2f), wall);
            Cube(root.transform, "Home left wall", new Vector3(-10f, 2f, 0f), new Vector3(0.2f, 4f, 14f), wall);
            Cube(root.transform, "Home right wall", new Vector3(10f, 2f, 0f), new Vector3(0.2f, 4f, 14f), wall);
            Cube(root.transform, "Home front left wall", new Vector3(-7.1f, 2f, -7f), new Vector3(5.8f, 4f, 0.2f), wall);
            Cube(root.transform, "Home front right wall", new Vector3(3.5f, 2f, -7f), new Vector3(3f, 4f, 0.2f), wall);
            Cube(root.transform, "Living room rug", new Vector3(-4.4f, 0.025f, 0.1f), new Vector3(6.2f, 0.05f, 4.4f), fabric);
            Cube(root.transform, "Living room sofa base", new Vector3(-5.7f, 0.45f, 2.2f), new Vector3(4.2f, 0.9f, 1.1f), fabric);
            Cube(root.transform, "Living room sofa back", new Vector3(-5.7f, 1.05f, 2.65f), new Vector3(4.2f, 1.2f, 0.28f), fabric);
            Cube(root.transform, "Coffee table", new Vector3(-4.2f, 0.45f, -0.4f), new Vector3(2.4f, 0.12f, 1.2f), wood);
            Cube(root.transform, "TV cabinet", new Vector3(-8.6f, 0.65f, -2.8f), new Vector3(0.6f, 1.3f, 3.2f), wood);
            Cube(root.transform, "Television screen", new Vector3(-8.23f, 1.7f, -2.8f), new Vector3(0.08f, 1.5f, 2.6f), dark);

            Cube(root.transform, "Bedroom divider", new Vector3(0f, 1.8f, 3.3f), new Vector3(0.18f, 3.6f, 7.2f), wall);
            Cube(root.transform, "Bedroom bed base", new Vector3(4.7f, 0.35f, 3.9f), new Vector3(4.1f, 0.55f, 3.1f), wood);
            Cube(root.transform, "Bedroom mattress", new Vector3(4.7f, 0.72f, 3.9f), new Vector3(3.9f, 0.25f, 2.9f), white);
            Cube(root.transform, "Bedroom headboard", new Vector3(4.7f, 1.2f, 5.45f), new Vector3(4.2f, 1.3f, 0.18f), wood);
            Cube(root.transform, "Bedroom wardrobe", new Vector3(8.6f, 1.2f, 1f), new Vector3(1.4f, 2.4f, 2.1f), wood);
            Cube(root.transform, "Kitchen counter", new Vector3(-3.8f, 0.65f, -5.2f), new Vector3(5.5f, 1.3f, 1f), wood);
            Cube(root.transform, "Kitchen sink", new Vector3(-2.2f, 1.34f, -5.2f), new Vector3(1.1f, 0.08f, 0.65f), dark);
            Cube(root.transform, "Kitchen refrigerator", new Vector3(-8.7f, 1.15f, -5.1f), new Vector3(1.5f, 2.3f, 1.5f), white);
            Cube(root.transform, "Bathroom partition", new Vector3(7.2f, 1.5f, -4.7f), new Vector3(5.6f, 3f, 0.16f), wall);
            Cube(root.transform, "Bathroom shower screen", new Vector3(8.7f, 1.3f, -5.8f), new Vector3(0.08f, 2.6f, 1.6f), glass);
            Cube(root.transform, "Bathroom vanity", new Vector3(5.5f, 0.6f, -5.8f), new Vector3(1.8f, 1.2f, 0.8f), white);
            Cube(root.transform, "Bathroom mirror", new Vector3(5.5f, 1.8f, -6.2f), new Vector3(1.5f, 1.5f, 0.08f), glass);

            // Attached garage bay has a clear front opening for a vehicle.
            Cube(root.transform, "Garage floor", new Vector3(5.4f, 0.015f, -1.5f), new Vector3(8.8f, 0.08f, 7.4f), dark);
            Cube(root.transform, "Garage rear wall", new Vector3(5.4f, 1.8f, 2.2f), new Vector3(8.8f, 3.6f, 0.18f), wall);
            Cube(root.transform, "Garage side wall", new Vector3(9.8f, 1.8f, -1.5f), new Vector3(0.18f, 3.6f, 7.4f), wall);
            Cube(root.transform, "Garage workbench", new Vector3(8.6f, 0.65f, 1.3f), new Vector3(1.8f, 1.3f, 0.75f), wood);
            Cube(root.transform, "Garage tool cabinet", new Vector3(9.1f, 1.2f, -0.2f), new Vector3(0.8f, 2.4f, 1f), fabric);
            Cube(root.transform, "Garage parking line left", new Vector3(2.1f, 0.08f, -1.4f), new Vector3(0.07f, 0.025f, 6.2f), white);
            Cube(root.transform, "Garage parking line right", new Vector3(8.7f, 0.08f, -1.4f), new Vector3(0.07f, 0.025f, 6.2f), white);

            Light light = new GameObject("Home ceiling light").AddComponent<Light>();
            light.transform.SetParent(root.transform, false);
            light.transform.localPosition = new Vector3(-3f, 3.2f, 0f);
            light.type = LightType.Point;
            light.range = 18f;
            light.intensity = 1.4f;
            light.shadows = LightShadows.None;
            return home;
        }

        private static void Cube(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            if (material != null) part.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static Material Mat(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) return null;
            Material material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}
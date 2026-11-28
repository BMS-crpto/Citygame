using UnityEngine;

namespace Citygame.World
{
    /// <summary>Builds the player's physical home exterior and attached vehicle garage.</summary>
    [RequireComponent(typeof(BoxCollider))]
    public sealed class PlayerHomePortal : MonoBehaviour
    {
        public static void Build(Transform root, Vector3 centre)
        {
            if (root == null) return;
            Material wall = Make(new Color(0.78f, 0.70f, 0.57f));
            Material trim = Make(new Color(0.16f, 0.24f, 0.28f));
            Material roof = Make(new Color(0.22f, 0.18f, 0.16f));
            Material glass = Make(new Color(0.18f, 0.36f, 0.43f));
            Material garage = Make(new Color(0.42f, 0.43f, 0.41f));

            Cube(root, "Player Home foundation", centre + new Vector3(0f, 0.12f, 0f), new Vector3(17f, 0.24f, 13f), trim);
            Cube(root, "Player Home left wall", centre + new Vector3(-8.2f, 1.7f, 0f), new Vector3(0.35f, 3.4f, 13f), wall);
            Cube(root, "Player Home rear wall", centre + new Vector3(0f, 1.7f, 6.2f), new Vector3(16.7f, 3.4f, 0.35f), wall);
            Cube(root, "Player Home front wall left", centre + new Vector3(-5.7f, 1.7f, -6.2f), new Vector3(5f, 3.4f, 0.35f), wall);
            Cube(root, "Player Home front wall right", centre + new Vector3(5.7f, 1.7f, -6.2f), new Vector3(5f, 3.4f, 0.35f), wall);
            Cube(root, "Player Home right wall", centre + new Vector3(8.2f, 1.7f, 0f), new Vector3(0.35f, 3.4f, 13f), wall);
            Cube(root, "Player Home roof", centre + new Vector3(0f, 3.55f, 0f), new Vector3(17f, 0.35f, 13f), roof);
            Cube(root, "Player Home entrance canopy", centre + new Vector3(0f, 2.9f, -6.8f), new Vector3(4.2f, 0.22f, 1.8f), trim);
            Cube(root, "Player Home front window", centre + new Vector3(-5.5f, 2f, -6.42f), new Vector3(2.7f, 1.55f, 0.08f), glass);
            Cube(root, "Player Home porch step", centre + new Vector3(0f, 0.2f, -7.1f), new Vector3(3.4f, 0.35f, 1.2f), garage);

            // Attached garage wing with an open vehicle entrance.
            Cube(root, "Home Garage left wall", centre + new Vector3(11.2f, 1.6f, 0f), new Vector3(0.35f, 3.2f, 12f), garage);
            Cube(root, "Home Garage rear wall", centre + new Vector3(14.4f, 1.6f, 5.8f), new Vector3(6.2f, 3.2f, 0.35f), garage);
            Cube(root, "Home Garage right wall", centre + new Vector3(17.5f, 1.6f, 0f), new Vector3(0.35f, 3.2f, 12f), garage);
            Cube(root, "Home Garage roof", centre + new Vector3(14.4f, 3.3f, 0f), new Vector3(6.5f, 0.3f, 12f), roof);
            Cube(root, "Home Garage workbench", centre + new Vector3(14.1f, 0.65f, 4.3f), new Vector3(3.4f, 1.3f, 0.8f), trim);
            Cube(root, "Home Garage tool cabinet", centre + new Vector3(16.7f, 1f, 3.8f), new Vector3(0.8f, 2f, 1.2f), wall);
            Cube(root, "Home Garage floor marking left", centre + new Vector3(12.3f, 0.26f, -1f), new Vector3(0.08f, 0.025f, 7.8f), trim);
            Cube(root, "Home Garage floor marking right", centre + new Vector3(16.4f, 0.26f, -1f), new Vector3(0.08f, 0.025f, 7.8f), trim);

            GameObject entrance = new GameObject("Player Home entrance interaction");
            entrance.transform.SetParent(root, false);
            entrance.transform.position = centre + root.position + new Vector3(0f, 1f, -7.5f);
            PlayerHomePortal portal = entrance.AddComponent<PlayerHomePortal>();
            BoxCollider zone = portal.GetComponent<BoxCollider>();
            zone.isTrigger = true;
            zone.size = new Vector3(4.5f, 2.5f, 3f);
        }

        private static void Cube(Transform root, string name, Vector3 worldPosition, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(root, true);
            part.transform.position = worldPosition + root.position;
            part.transform.localScale = scale;
            if (material != null) part.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static Material Make(Color color)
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
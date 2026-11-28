using UnityEngine;

namespace Citygame.World
{
    /// <summary>Lightweight, original 3D traffic-car body built from mobile-friendly meshes.</summary>
    [DisallowMultipleComponent]
    public sealed class TrafficCarVisual : MonoBehaviour
    {
        private void Awake()
        {
            // CreateCube supplies the original traffic-car dimensions as root scale.
            // Move those dimensions onto the root collider before building unit-scale details.
            Vector3 dimensions = transform.localScale;
            BoxCollider rootCollider = GetComponent<BoxCollider>();
            if (rootCollider != null) rootCollider.size = Vector3.Scale(rootCollider.size, dimensions);
            transform.localScale = Vector3.one;

            Renderer baseRenderer = GetComponent<Renderer>();
            Color paint = baseRenderer != null ? baseRenderer.material.color : new Color(0.12f, 0.2f, 0.3f);
            if (baseRenderer != null) baseRenderer.enabled = false;

            Material body = MakeMaterial(paint, 0.28f);
            Material glass = MakeMaterial(new Color(0.045f, 0.09f, 0.13f), 0.72f);
            Material rubber = MakeMaterial(new Color(0.018f, 0.02f, 0.023f), 0.05f);
            Material alloy = MakeMaterial(new Color(0.48f, 0.52f, 0.56f), 0.78f);
            Material lamp = MakeMaterial(new Color(1f, 0.82f, 0.48f), 0.15f);
            Material red = MakeMaterial(new Color(0.72f, 0.025f, 0.018f), 0.15f);
            Material trim = MakeMaterial(new Color(0.045f, 0.05f, 0.055f), 0.12f);

            Part("Lower chassis", PrimitiveType.Cube, new Vector3(0f, 0.02f, 0f), new Vector3(3.25f, 0.42f, 1.55f), body);
            Part("Bonnet", PrimitiveType.Cube, new Vector3(1.02f, 0.32f, 0f), new Vector3(1.05f, 0.18f, 1.48f), body);
            Part("Rear deck", PrimitiveType.Cube, new Vector3(-1.12f, 0.32f, 0f), new Vector3(0.78f, 0.18f, 1.48f), body);
            Part("Cabin roof", PrimitiveType.Cube, new Vector3(-0.12f, 0.83f, 0f), new Vector3(1.48f, 0.13f, 1.28f), body);
            Part("Front windscreen", PrimitiveType.Cube, new Vector3(0.62f, 0.59f, 0f), new Vector3(0.055f, 0.48f, 1.28f), glass);
            Part("Rear windscreen", PrimitiveType.Cube, new Vector3(-0.83f, 0.59f, 0f), new Vector3(0.055f, 0.43f, 1.24f), glass);
            for (int side = -1; side <= 1; side += 2)
            {
                Part("Side glass", PrimitiveType.Cube, new Vector3(-0.1f, 0.61f, side * 0.655f), new Vector3(1.28f, 0.4f, 0.035f), glass);
                Part("Side mirror", PrimitiveType.Cube, new Vector3(0.53f, 0.48f, side * 0.83f), new Vector3(0.22f, 0.12f, 0.12f), body);
                Part("Door handle", PrimitiveType.Cube, new Vector3(-0.35f, 0.27f, side * 0.79f), new Vector3(0.18f, 0.045f, 0.035f), alloy);
            }

            for (int axle = -1; axle <= 1; axle += 2)
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 wheelPosition = new Vector3(axle * 1.02f, -0.19f, side * 0.79f);
                Part("Tyre", PrimitiveType.Cylinder, wheelPosition, new Vector3(0.66f, 0.12f, 0.66f), rubber, Quaternion.Euler(90f, 0f, 0f));
                Part("Alloy wheel", PrimitiveType.Cylinder, wheelPosition + new Vector3(0f, 0f, side * 0.075f), new Vector3(0.39f, 0.135f, 0.39f), alloy, Quaternion.Euler(90f, 0f, 0f));
            }

            for (int side = -1; side <= 1; side += 2)
            {
                Part("Headlamp", PrimitiveType.Cube, new Vector3(1.66f, 0.17f, side * 0.52f), new Vector3(0.045f, 0.16f, 0.34f), lamp);
                Part("Tail lamp", PrimitiveType.Cube, new Vector3(-1.66f, 0.18f, side * 0.53f), new Vector3(0.045f, 0.17f, 0.3f), red);
            }
            Part("Front grille", PrimitiveType.Cube, new Vector3(1.67f, -0.02f, 0f), new Vector3(0.045f, 0.2f, 0.48f), trim);
            Part("Front bumper", PrimitiveType.Cube, new Vector3(1.72f, -0.16f, 0f), new Vector3(0.13f, 0.12f, 1.5f), alloy);
            Part("Rear bumper", PrimitiveType.Cube, new Vector3(-1.72f, -0.16f, 0f), new Vector3(0.13f, 0.12f, 1.5f), alloy);
        }

        private static Material MakeMaterial(Color color, float metallic)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.42f);
            return material;
        }

        private void Part(string partName, PrimitiveType type, Vector3 localPosition, Vector3 localScale, Material material)
        {
            Part(partName, type, localPosition, localScale, material, Quaternion.identity);
        }

        private void Part(string partName, PrimitiveType type, Vector3 localPosition, Vector3 localScale, Material material, Quaternion localRotation)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = partName;
            part.transform.SetParent(transform, false);
            part.transform.localPosition = localPosition;
            part.transform.localRotation = localRotation;
            part.transform.localScale = localScale;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
        }
    }
}

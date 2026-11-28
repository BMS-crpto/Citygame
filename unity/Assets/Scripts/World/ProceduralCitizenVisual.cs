using System.Collections.Generic;
using UnityEngine;

namespace Citygame.World
{
    /// <summary>
    /// Builds a lightweight, varied citizen visual for generated street crowds.
    /// Production character meshes and animation controllers can replace this
    /// visual without changing pedestrian movement or interaction code.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ProceduralCitizenVisual : MonoBehaviour
    {
        private static readonly List<Material> SharedMaterials = new List<Material>();
        private static readonly Color[] OutfitPalette =
        {
            new Color(0.08f, 0.22f, 0.48f), new Color(0.72f, 0.16f, 0.12f),
            new Color(0.10f, 0.38f, 0.25f), new Color(0.82f, 0.63f, 0.20f),
            new Color(0.22f, 0.20f, 0.28f), new Color(0.78f, 0.78f, 0.72f),
            new Color(0.42f, 0.18f, 0.42f), new Color(0.12f, 0.48f, 0.56f)
        };

        [SerializeField, Min(0.5f)] private float bodyHeight = 1.75f;
        [SerializeField] private bool animateWalk = true;

        private Transform leftArm;
        private Transform rightArm;
        private Transform leftLeg;
        private Transform rightLeg;
        private Transform torso;
        private float animationPhase;
        private float gaitSpeed;

        private void Awake()
        {
            BuildVisual();
        }

        private void Update()
        {
            if (!animateWalk) return;
            float gait = Mathf.Sin(Time.time * gaitSpeed + animationPhase);
            float swing = gait * 28f;
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (torso != null)
                torso.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * gaitSpeed * 0.5f + animationPhase) * 1.5f);
        }

        private void BuildVisual()
        {
            Renderer oldRenderer = GetComponent<Renderer>();
            if (oldRenderer != null) oldRenderer.enabled = false;
            Collider oldCollider = GetComponent<Collider>();
            if (oldCollider != null) oldCollider.enabled = false;

            animationPhase = Random.Range(0f, Mathf.PI * 2f);
            gaitSpeed = Random.Range(5.2f, 6.8f);
            float scale = Random.Range(0.92f, 1.06f);
            float height = bodyHeight * scale;
            Color skin = new Color(
                Random.Range(0.20f, 0.62f),
                Random.Range(0.10f, 0.39f),
                Random.Range(0.07f, 0.25f));
            Color outfit = OutfitPalette[Random.Range(0, OutfitPalette.Length)];
            Color trousers = Random.value > 0.5f ? new Color(0.10f, 0.12f, 0.16f) : new Color(0.28f, 0.25f, 0.20f);
            Color hair = new Color(0.035f, 0.03f, 0.025f);
            Material skinMat = MakeMaterial(skin);
            Material shirtMat = MakeMaterial(outfit);
            Material trouserMat = MakeMaterial(trousers);
            Material hairMat = MakeMaterial(hair);
            Material shoeMat = MakeMaterial(new Color(0.055f, 0.055f, 0.06f));

            float hipY = height * 0.43f;
            float shoulderY = height * 0.72f;
            float headY = height * 0.88f;
            float legLength = height * 0.42f;
            float armLength = height * 0.34f;

            torso = CreatePart("Citizen shirt", PrimitiveType.Capsule,
                new Vector3(0f, height * 0.62f, 0f), new Vector3(0.40f, height * 0.18f, 0.23f), shirtMat);
            CreatePart("Citizen neck", PrimitiveType.Cylinder,
                new Vector3(0f, height * 0.79f, 0f), new Vector3(0.075f, 0.07f, 0.075f), skinMat);
            CreatePart("Citizen head", PrimitiveType.Sphere,
                new Vector3(0f, headY, 0f), new Vector3(0.19f, 0.23f, 0.18f), skinMat);
            CreatePart("Citizen hair", PrimitiveType.Sphere,
                new Vector3(0f, headY + 0.085f, -0.012f), new Vector3(0.195f, 0.115f, 0.19f), hairMat);

            leftArm = CreateLimb("Citizen left arm", new Vector3(-0.235f, shoulderY, 0f),
                armLength, 0.075f, skinMat, true);
            rightArm = CreateLimb("Citizen right arm", new Vector3(0.235f, shoulderY, 0f),
                armLength, 0.075f, skinMat, true);
            leftLeg = CreateLimb("Citizen left leg", new Vector3(-0.105f, hipY, 0f),
                legLength, 0.09f, trouserMat, false);
            rightLeg = CreateLimb("Citizen right leg", new Vector3(0.105f, hipY, 0f),
                legLength, 0.09f, trouserMat, false);

            CreatePart("Citizen left shoe", PrimitiveType.Cube,
                new Vector3(-0.105f, height * 0.035f, 0.055f), new Vector3(0.15f, 0.075f, 0.27f), shoeMat);
            CreatePart("Citizen right shoe", PrimitiveType.Cube,
                new Vector3(0.105f, height * 0.035f, 0.055f), new Vector3(0.15f, 0.075f, 0.27f), shoeMat);

            // Small outfit detail makes the crowd less like a row of identical capsules.
            if (Random.value > 0.55f)
            {
                CreatePart("Citizen waist detail", PrimitiveType.Cube,
                    new Vector3(0f, height * 0.47f, 0.12f), new Vector3(0.12f, 0.035f, 0.025f), hairMat);
            }
        }

        private Transform CreateLimb(string partName, Vector3 pivotPosition, float length,
            float radius, Material material, bool arm)
        {
            GameObject pivot = new GameObject(partName + " pivot");
            pivot.transform.SetParent(transform, false);
            pivot.transform.localPosition = pivotPosition;
            GameObject mesh = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            mesh.name = partName;
            mesh.transform.SetParent(pivot.transform, false);
            mesh.transform.localPosition = new Vector3(0f, -length * 0.43f, 0f);
            mesh.transform.localScale = new Vector3(radius * 2f, length * 0.5f, radius * 2f);
            ApplyMaterialAndRemoveCollider(mesh, material);
            return pivot.transform;
        }

        private Transform CreatePart(string partName, PrimitiveType shape, Vector3 localPosition,
            Vector3 localScale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(shape);
            part.name = partName;
            part.transform.SetParent(transform, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            ApplyMaterialAndRemoveCollider(part, material);
            return part.transform;
        }

        private static void ApplyMaterialAndRemoveCollider(GameObject part, Material material)
        {
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }

        private static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader) { color = color };
            SharedMaterials.Add(material);
            return material;
        }
    }
}

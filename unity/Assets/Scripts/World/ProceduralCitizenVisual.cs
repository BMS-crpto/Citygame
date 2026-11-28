using System;
using System.Collections.Generic;
using UnityEngine;

namespace Citygame.World
{
    /// <summary>
    /// Generates a lightweight, individually varied Lagos citizen from reusable
    /// primitive meshes. This is a procedural placeholder system, not a scanned
    /// or production-sculpted character asset.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ProceduralCitizenVisual : MonoBehaviour
    {
        private static readonly Dictionary<Color, Material> Materials = new Dictionary<Color, Material>();
        private static readonly Dictionary<Color, Texture2D> SkinTextures = new Dictionary<Color, Texture2D>();
        // Global population palette: skin tone is independent of nationality, outfit or personality.
        private static readonly Color[] SkinPalette =
        {
            new Color(0.16f, 0.075f, 0.042f), new Color(0.22f, 0.105f, 0.060f),
            new Color(0.29f, 0.145f, 0.085f), new Color(0.37f, 0.195f, 0.125f),
            new Color(0.46f, 0.265f, 0.180f), new Color(0.55f, 0.345f, 0.245f),
            new Color(0.65f, 0.435f, 0.315f), new Color(0.73f, 0.535f, 0.405f),
            new Color(0.79f, 0.625f, 0.505f), new Color(0.86f, 0.715f, 0.610f),
            new Color(0.92f, 0.795f, 0.695f), new Color(0.96f, 0.855f, 0.765f)
        };
        private static readonly Color[] OutfitPalette =
        {
            new Color(0.07f, 0.19f, 0.38f), new Color(0.68f, 0.13f, 0.12f),
            new Color(0.08f, 0.34f, 0.22f), new Color(0.83f, 0.61f, 0.18f),
            new Color(0.18f, 0.17f, 0.20f), new Color(0.82f, 0.80f, 0.72f),
            new Color(0.39f, 0.13f, 0.35f), new Color(0.08f, 0.42f, 0.52f),
            new Color(0.48f, 0.27f, 0.13f), new Color(0.72f, 0.72f, 0.75f),
            new Color(0.10f, 0.12f, 0.16f), new Color(0.88f, 0.32f, 0.08f),
            new Color(0.20f, 0.32f, 0.62f), new Color(0.55f, 0.42f, 0.30f),
            new Color(0.35f, 0.40f, 0.28f), new Color(0.80f, 0.72f, 0.55f),
            new Color(0.42f, 0.46f, 0.52f), new Color(0.28f, 0.08f, 0.12f)
        };

        [SerializeField, Min(0.5f)] private float bodyHeight = 1.75f;
        [SerializeField] private bool animateWalk = true;
        private bool locomotionActive = true;

        private Transform leftArm, rightArm, leftLeg, rightLeg, torso;
        private float animationPhase;
        private float gaitSpeed;
        private System.Random random;

        private void Awake()
        {
            // Stable per-instance seed gives each spawned citizen a distinct look.
            int seed = gameObject.GetInstanceID() ^ (transform.parent != null ? transform.parent.GetInstanceID() : 7919);
            random = new System.Random(seed);
            BuildVisual();
        }

        public void SetLocomotion(bool moving)
        {
            locomotionActive = moving;
            if (!moving)
            {
                if (leftArm != null) leftArm.localRotation = Quaternion.identity;
                if (rightArm != null) rightArm.localRotation = Quaternion.identity;
                if (leftLeg != null) leftLeg.localRotation = Quaternion.identity;
                if (rightLeg != null) rightLeg.localRotation = Quaternion.identity;
                if (torso != null) torso.localRotation = Quaternion.identity;
            }
        }

        private void Update()
        {
            if (!animateWalk || !locomotionActive) return;
            float gait = Mathf.Sin(Time.time * gaitSpeed + animationPhase);
            float swing = gait * 25f;
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (torso != null)
                torso.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * gaitSpeed * 0.5f + animationPhase) * 1.2f);
        }

        private void BuildVisual()
        {
            Renderer oldRenderer = GetComponent<Renderer>();
            if (oldRenderer != null) oldRenderer.enabled = false;
            Collider oldCollider = GetComponent<Collider>();
            if (oldCollider != null) oldCollider.enabled = false;

            animationPhase = Range(0f, Mathf.PI * 2f);
            gaitSpeed = Range(4.7f, 7.0f);

            // Distinct body silhouettes: narrow, average, broad and heavier builds.
            int build = random.Next(0, 4);
            float width = build == 0 ? 0.86f : build == 1 ? 1f : build == 2 ? 1.16f : 1.30f;
            float heightScale = Range(0.91f, 1.09f);
            float height = bodyHeight * heightScale;
            float shoulderWidth = 0.39f * width;
            float waistWidth = 0.29f * width;
            float hipWidth = 0.34f * width;
            float headWidth = Range(0.88f, 1.13f);
            float headHeight = Range(0.91f, 1.12f);

            Color skin = SkinPalette[random.Next(SkinPalette.Length)];
            Color outfit = OutfitPalette[random.Next(OutfitPalette.Length)];
            Color trousers = random.NextDouble() > 0.5 ? new Color(0.075f, 0.085f, 0.11f) : new Color(0.25f, 0.22f, 0.18f);
            Color hair = random.NextDouble() > 0.82 ? new Color(0.22f, 0.20f, 0.18f) : new Color(0.025f, 0.022f, 0.02f);
            Color shoe = random.NextDouble() > 0.5 ? new Color(0.045f, 0.05f, 0.06f) : new Color(0.72f, 0.70f, 0.64f);

            Material skinMat = Mat(skin, true);
            Material shirtMat = Mat(outfit);
            Material trouserMat = Mat(trousers);
            Material hairMat = Mat(hair);
            Material shoeMat = Mat(shoe);
            Material detailMat = Mat(Color.Lerp(outfit, Color.black, 0.42f));
            Material eyeMat = Mat(new Color(0.025f, 0.018f, 0.014f));
            Material whiteMat = Mat(new Color(0.88f, 0.84f, 0.75f));

            float hipY = height * 0.43f;
            float shoulderY = height * 0.72f;
            float headY = height * 0.88f;
            float legLength = height * 0.42f;
            float armLength = height * 0.34f;

            // Torso silhouette varies with build; an outer jacket/overshirt is occasional.
            torso = CreatePart("Citizen torso", PrimitiveType.Capsule,
                new Vector3(0f, height * 0.62f, 0f),
                new Vector3(0.39f * width, height * 0.18f, 0.225f * width), shirtMat);
            if (random.NextDouble() > 0.62)
            {
                CreatePart("Citizen overshirt", PrimitiveType.Cube,
                    new Vector3(0f, height * 0.64f, -0.012f),
                    new Vector3(shoulderWidth * 1.9f, height * 0.24f, 0.045f), detailMat);
            }

            CreatePart("Citizen neck", PrimitiveType.Cylinder,
                new Vector3(0f, height * 0.79f, 0f), new Vector3(0.075f, 0.07f, 0.075f), skinMat);

            // Head shape and jaw proportions are varied independently.
            float jaw = Range(0.82f, 1.15f);
            CreatePart("Citizen head", PrimitiveType.Sphere,
                new Vector3(0f, headY, 0f),
                new Vector3(0.19f * headWidth, 0.23f * headHeight, 0.18f * jaw), skinMat);
            CreateFace(headY, headWidth, headHeight, skinMat, eyeMat, whiteMat, hairMat);

            leftArm = CreateLimb("Citizen left arm", new Vector3(-shoulderWidth * 0.61f, shoulderY, 0f),
                armLength, 0.068f * width, skinMat);
            rightArm = CreateLimb("Citizen right arm", new Vector3(shoulderWidth * 0.61f, shoulderY, 0f),
                armLength, 0.068f * width, skinMat);
            leftLeg = CreateLimb("Citizen left leg", new Vector3(-hipWidth * 0.31f, hipY, 0f),
                legLength, 0.085f * width, trouserMat);
            rightLeg = CreateLimb("Citizen right leg", new Vector3(hipWidth * 0.31f, hipY, 0f),
                legLength, 0.085f * width, trouserMat);

            CreatePart("Citizen left shoe", PrimitiveType.Cube,
                new Vector3(-hipWidth * 0.31f, height * 0.035f, 0.06f),
                new Vector3(0.15f * width, 0.075f, 0.27f), shoeMat);
            CreatePart("Citizen right shoe", PrimitiveType.Cube,
                new Vector3(hipWidth * 0.31f, height * 0.035f, 0.06f),
                new Vector3(0.15f * width, 0.075f, 0.27f), shoeMat);

            // Outfit silhouettes: casual tee, collared shirt, traditional tunic,
            // long jacket and hoodie. Colour is independent of citizen origin.
            int clothing = random.Next(0, 6);
            if (clothing == 0)
            {
                CreatePart("Citizen shirt placket", PrimitiveType.Cube,
                    new Vector3(0f, height * 0.65f, 0.205f * width),
                    new Vector3(0.025f, height * 0.12f, 0.012f), whiteMat);
            }
            else if (clothing == 1)
            {
                CreatePart("Citizen traditional tunic panel", PrimitiveType.Cube,
                    new Vector3(0f, height * 0.55f, 0.17f),
                    new Vector3(0.19f * width, height * 0.20f, 0.018f), shirtMat);
                CreatePart("Citizen tunic collar", PrimitiveType.Cube,
                    new Vector3(0f, height * 0.755f, 0.19f),
                    new Vector3(0.13f * width, 0.045f, 0.035f), detailMat);
            }
            else if (clothing == 2 || clothing == 3)
            {
                CreatePart(clothing == 2 ? "Citizen casual jacket" : "Citizen hoodie layer",
                    PrimitiveType.Capsule, new Vector3(0f, height * 0.62f, -0.018f),
                    new Vector3(0.405f * width, height * 0.205f, 0.235f * width), detailMat);
                if (clothing == 3)
                    CreatePart("Citizen hoodie hood", PrimitiveType.Sphere,
                        new Vector3(0f, height * 0.79f, -0.13f),
                        new Vector3(0.17f, 0.14f, 0.11f), detailMat);
                CreatePart("Citizen jacket zipper", PrimitiveType.Cube,
                    new Vector3(0f, height * 0.63f, 0.205f * width),
                    new Vector3(0.012f, height * 0.17f, 0.012f), whiteMat);
            }
            else if (clothing == 4)
            {
                CreatePart("Citizen sweater band", PrimitiveType.Cube,
                    new Vector3(0f, height * 0.51f, 0.19f),
                    new Vector3(0.34f * width, 0.055f, 0.025f), detailMat);
            }
            else
            {
                // Traditional-inspired embroidered front strip and hem accent.
                CreatePart("Citizen patterned tunic front", PrimitiveType.Cube,
                    new Vector3(0f, height * 0.635f, 0.205f),
                    new Vector3(0.075f * width, height * 0.19f, 0.016f), whiteMat);
                CreatePart("Citizen tunic hem accent", PrimitiveType.Cube,
                    new Vector3(0f, height * 0.49f, 0.19f),
                    new Vector3(0.31f * width, 0.025f, 0.018f), detailMat);
            }
            if (random.NextDouble() > 0.78)
            {
                CreatePart("Citizen shoulder bag", PrimitiveType.Cube,
                    new Vector3(0.23f * width, height * 0.52f, 0.12f),
                    new Vector3(0.17f, 0.22f, 0.09f), detailMat);
            }
            if (random.NextDouble() > 0.72)
                CreatePart("Citizen wrist band", PrimitiveType.Cylinder,
                    new Vector3(0.25f * width, shoulderY - armLength * 0.72f, 0f),
                    new Vector3(0.078f, 0.025f, 0.078f), detailMat);

            // Small garment details improve silhouette readability without
            // adding expensive skinned meshes or nationality-based styling.
            if (random.NextDouble() > 0.58)
            {
                CreatePart("Citizen left shirt pocket", PrimitiveType.Cube,
                    new Vector3(-0.105f * width, height * 0.66f, 0.205f * width),
                    new Vector3(0.09f, 0.105f, 0.018f), detailMat);
                CreatePart("Citizen right shirt pocket", PrimitiveType.Cube,
                    new Vector3(0.105f * width, height * 0.66f, 0.205f * width),
                    new Vector3(0.09f, 0.105f, 0.018f), detailMat);
            }
            if (random.NextDouble() > 0.72)
            {
                CreatePart("Citizen belt", PrimitiveType.Cube,
                    new Vector3(0f, height * 0.435f, 0.015f),
                    new Vector3(0.31f * width, 0.045f, 0.245f * width), Mat(new Color(0.07f, 0.065f, 0.055f)));
            }
            if (random.NextDouble() > 0.84)
            {
                CreatePart("Citizen backpack", PrimitiveType.Cube,
                    new Vector3(0f, height * 0.57f, -0.19f),
                    new Vector3(0.29f * width, height * 0.23f, 0.14f), detailMat);
                CreatePart("Citizen backpack front pocket", PrimitiveType.Cube,
                    new Vector3(0f, height * 0.53f, -0.265f),
                    new Vector3(0.20f * width, height * 0.09f, 0.025f), shirtMat);
            }
            if (random.NextDouble() > 0.68)
            {
                Material sole = Mat(new Color(0.025f, 0.028f, 0.032f));
                CreatePart("Citizen left shoe sole", PrimitiveType.Cube,
                    new Vector3(-hipWidth * 0.31f, height * 0.012f, 0.065f),
                    new Vector3(0.16f * width, 0.025f, 0.29f), sole);
                CreatePart("Citizen right shoe sole", PrimitiveType.Cube,
                    new Vector3(hipWidth * 0.31f, height * 0.012f, 0.065f),
                    new Vector3(0.16f * width, 0.025f, 0.29f), sole);
            }
        }

        private void CreateFace(float y, float headWidth, float headHeight, Material skin,
            Material eyes, Material whites, Material hair)
        {
            float eyeSpacing = Range(0.055f, 0.078f) * headWidth;
            float eyeY = y + 0.015f * headHeight;
            for (int side = -1; side <= 1; side += 2)
            {
                CreatePart("Citizen eye", PrimitiveType.Sphere,
                    new Vector3(side * eyeSpacing, eyeY, 0.164f),
                    new Vector3(0.035f, 0.022f, 0.012f), whites);
                CreatePart("Citizen pupil", PrimitiveType.Sphere,
                    new Vector3(side * eyeSpacing, eyeY, 0.176f),
                    new Vector3(0.014f, 0.016f, 0.008f), eyes);
                CreatePart("Citizen eyebrow", PrimitiveType.Cube,
                    new Vector3(side * eyeSpacing, eyeY + 0.035f, 0.16f),
                    new Vector3(0.052f, 0.012f, 0.012f), hair);
            }
            CreatePart("Citizen nose", PrimitiveType.Sphere,
                new Vector3(0f, y - 0.025f, 0.18f),
                new Vector3(Range(0.035f, 0.052f), 0.055f, 0.045f), skin);
            CreatePart("Citizen mouth", PrimitiveType.Cube,
                new Vector3(0f, y - 0.085f, 0.166f),
                new Vector3(0.052f, 0.009f, 0.012f), Mat(new Color(0.20f, 0.075f, 0.065f)));

            // Hair profiles: close cut, rounded afro, short curls, side part,
            // textured twists, tied bun, longer style and shaved/bald.
            int style = random.Next(0, 8);
            if (style == 0)
                CreatePart("Citizen close cut", PrimitiveType.Sphere,
                    new Vector3(0f, y + 0.088f, -0.005f), new Vector3(0.194f, 0.105f, 0.19f), hair);
            else if (style == 1)
                CreatePart("Citizen afro", PrimitiveType.Sphere,
                    new Vector3(0f, y + 0.12f, -0.008f), new Vector3(0.225f, 0.16f, 0.22f), hair);
            else if (style == 2)
            {
                CreatePart("Citizen curls", PrimitiveType.Sphere,
                    new Vector3(0f, y + 0.105f, -0.01f), new Vector3(0.20f, 0.13f, 0.20f), hair);
                for (int i = 0; i < 5; i++)
                    CreatePart("Citizen curl detail", PrimitiveType.Sphere,
                        new Vector3(-0.12f + i * 0.06f, y + 0.19f, -0.01f),
                        new Vector3(0.055f, 0.055f, 0.055f), hair);
            }
            else if (style == 3)
            {
                CreatePart("Citizen side part", PrimitiveType.Sphere,
                    new Vector3(-0.035f, y + 0.095f, -0.005f), new Vector3(0.20f, 0.12f, 0.20f), hair);
                CreatePart("Citizen hairline part", PrimitiveType.Cube,
                    new Vector3(0.035f, y + 0.16f, 0.02f), new Vector3(0.012f, 0.06f, 0.12f), Mat(Color.gray));
            }
            else if (style == 4)
            {
                // Short twist/curl silhouette with individually placed texture knots.
                CreatePart("Citizen twist hairstyle base", PrimitiveType.Sphere,
                    new Vector3(0f, y + 0.105f, -0.01f), new Vector3(0.205f, 0.13f, 0.20f), hair);
                for (int i = 0; i < 9; i++)
                {
                    float x = -0.16f + (i % 5) * 0.08f;
                    float z = i < 5 ? 0.055f : -0.075f;
                    CreatePart("Citizen twist detail", PrimitiveType.Sphere,
                        new Vector3(x, y + 0.17f + (i % 2) * 0.018f, z),
                        new Vector3(0.045f, 0.055f, 0.045f), hair);
                }
            }
            else if (style == 5)
            {
                // Long hair is a simple low-poly silhouette, kept behind the face.
                CreatePart("Citizen long hair cap", PrimitiveType.Sphere,
                    new Vector3(0f, y + 0.075f, -0.035f), new Vector3(0.205f, 0.14f, 0.205f), hair);
                for (int side = -1; side <= 1; side += 2)
                    CreatePart("Citizen long hair side", PrimitiveType.Capsule,
                        new Vector3(side * 0.17f, y - 0.045f, -0.015f),
                        new Vector3(0.065f, 0.19f, 0.075f), hair);
            }
            else if (style == 6)
            {
                CreatePart("Citizen tied bun hair", PrimitiveType.Sphere,
                    new Vector3(0f, y + 0.09f, -0.035f), new Vector3(0.20f, 0.12f, 0.19f), hair);
                CreatePart("Citizen hair bun", PrimitiveType.Sphere,
                    new Vector3(0f, y + 0.19f, -0.18f), new Vector3(0.105f, 0.11f, 0.11f), hair);
            }
            // Optional simple cap, glasses and earrings add recognizable silhouettes.
            if (random.NextDouble() > 0.84)
            {
                Material cap = Mat(OutfitPalette[random.Next(OutfitPalette.Length)]);
                CreatePart("Citizen cap crown", PrimitiveType.Cylinder,
                    new Vector3(0f, y + 0.16f, 0f), new Vector3(0.19f, 0.055f, 0.19f), cap);
                CreatePart("Citizen cap brim", PrimitiveType.Cube,
                    new Vector3(0f, y + 0.13f, 0.15f), new Vector3(0.22f, 0.025f, 0.12f), cap);
            }
            if (random.NextDouble() > 0.86)
            {
                Material frame = Mat(new Color(0.035f, 0.035f, 0.04f));
                CreatePart("Citizen glasses bridge", PrimitiveType.Cube,
                    new Vector3(0f, eyeY, 0.19f), new Vector3(0.16f, 0.012f, 0.012f), frame);
                for (int side = -1; side <= 1; side += 2)
                    CreatePart("Citizen glasses lens frame", PrimitiveType.Cube,
                        new Vector3(side * 0.06f, eyeY, 0.19f), new Vector3(0.065f, 0.045f, 0.012f), frame);
            }
        }

        private Transform CreateLimb(string partName, Vector3 pivotPosition, float length,
            float radius, Material material)
        {
            GameObject pivot = new GameObject(partName + " pivot");
            pivot.transform.SetParent(transform, false);
            pivot.transform.localPosition = pivotPosition;
            GameObject mesh = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            mesh.name = partName;
            mesh.transform.SetParent(pivot.transform, false);
            mesh.transform.localPosition = new Vector3(0f, -length * 0.43f, 0f);
            mesh.transform.localScale = new Vector3(radius * 2f, length * 0.5f, radius * 2f);
            Apply(mesh, material);
            return pivot.transform;
        }

        private Transform CreatePart(string partName, PrimitiveType shape, Vector3 position,
            Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(shape);
            part.name = partName;
            part.transform.SetParent(transform, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Apply(part, material);
            return part.transform;
        }

        private static void Apply(GameObject part, Material material)
        {
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null && material != null) renderer.sharedMaterial = material;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }

        private static Material Mat(Color color, bool useSkinTexture = false)
        {
            // Cache materials and textures so crowds do not allocate one material per body part.
            Color key = useSkinTexture ? color * 0.999f : color;
            if (Materials.TryGetValue(key, out Material cached) && cached != null) return cached;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Diffuse");
            if (shader == null) return null;

            Material material = new Material(shader) { color = Color.white };
            material.name = useSkinTexture ? "Citygame textured skin" : "Citygame shared clothing material";
            if (useSkinTexture)
            {
                if (!SkinTextures.TryGetValue(color, out Texture2D texture) || texture == null)
                {
                    texture = CreateSkinTexture(color);
                    SkinTextures[color] = texture;
                }
                material.mainTexture = texture;
                if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
                if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.24f);
                if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", 0.24f);
            }
            else material.color = color;

            Materials[key] = material;
            return material;
        }

        // Small reusable albedo texture adds subtle natural variation to faces, arms and legs.
        // It is intentionally restrained to avoid noisy skin at mobile viewing distances.
        private static Texture2D CreateSkinTexture(Color tone)
        {
            const int size = 32;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, true);
            texture.name = "Citygame skin albedo";
            texture.wrapMode = TextureWrapMode.Repeat;
            texture.filterMode = FilterMode.Bilinear;
            System.Random noise = new System.Random(tone.GetHashCode());
            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float variation = (float)(noise.NextDouble() - 0.5) * 0.075f;
                    float warmth = Mathf.Sin((x + y * 0.35f) * 0.31f) * 0.012f;
                    pixels[y * size + x] = new Color(
                        Mathf.Clamp01(tone.r + variation + warmth),
                        Mathf.Clamp01(tone.g + variation * 0.72f),
                        Mathf.Clamp01(tone.b + variation * 0.52f), 1f);
                }
            }
            texture.SetPixels(pixels);
            texture.Apply(true, true);
            return texture;
        }

        private float Range(float min, float max)
        {
            return min + (float)random.NextDouble() * (max - min);
        }
    }
}

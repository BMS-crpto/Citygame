using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GLTFast;
using UnityEngine;

namespace Citygame.World
{
    /// <summary>
    /// Runtime catalogue for GLB assets staged into Unity StreamingAssets.
    /// Models are instantiated only when requested, avoiding a full scene-load
    /// and GPU-memory spike when the game starts.
    /// </summary>
    public static class CitygameAssetLibrary
    {
        public sealed class AssetEntry
        {
            public readonly string Id;
            public readonly string File;
            public readonly float TargetHeight;
            public AssetEntry(string id, string file, float targetHeight)
            {
                Id = id;
                File = file;
                TargetHeight = targetHeight;
            }
        }

        private static string BuildAssetUri(string fileName)
        {
            // StreamingAssets is a normal file path in the Editor, but an APK/JAR
            // URL on Android. glTFast loads both through its URI-based loader.
            string path = Application.streamingAssetsPath.TrimEnd('/', '\\') + "/Models/" + fileName;
            return path.IndexOf("://", StringComparison.Ordinal) >= 0
                ? path
                : new Uri(path).AbsoluteUri;
        }

        private static readonly Dictionary<string, AssetEntry> Entries =
            new Dictionary<string, AssetEntry>(StringComparer.OrdinalIgnoreCase)
            {
                { "character_male", new AssetEntry("character_male", "Male.glb", 1.8f) },
                { "character_female", new AssetEntry("character_female", "Female.glb", 1.8f) },
                { "character_businessman", new AssetEntry("character_businessman", "businessman.glb", 1.8f) },
                { "character_man", new AssetEntry("character_man", "man.glb", 1.8f) },
                { "character_woman", new AssetEntry("character_woman", "woman.glb", 1.8f) },
                { "character_punk", new AssetEntry("character_punk", "punk.glb", 1.8f) },
                { "vehicle_bmw", new AssetEntry("vehicle_bmw", "BMW.glb", 1.55f) },
                { "vehicle_bmw_m4", new AssetEntry("vehicle_bmw_m4", "bmw_m4_competition_m_package.glb", 1.55f) },
                { "vehicle_lamborghini", new AssetEntry("vehicle_lamborghini", "Lambo.glb", 1.25f) },
                { "vehicle_challenger", new AssetEntry("vehicle_challenger", "challenger.glb", 1.45f) },
                { "vehicle_chiron", new AssetEntry("vehicle_chiron", "chiron.glb", 1.2f) },
                { "vehicle_gtr", new AssetEntry("vehicle_gtr", "gtr.glb", 1.35f) },
                { "vehicle_sedan", new AssetEntry("vehicle_sedan", "sedan.glb", 1.45f) },
                { "vehicle_suv", new AssetEntry("vehicle_suv", "suv.glb", 1.8f) },
                { "vehicle_okada", new AssetEntry("vehicle_okada", "okada.glb", 1.5f) },
                { "vehicle_fire_engine", new AssetEntry("vehicle_fire_engine", "fireengine.glb", 2.8f) },
                { "vehicle_police", new AssetEntry("vehicle_police", "police.glb", 2.2f) },
                { "vehicle_aircraft", new AssetEntry("vehicle_aircraft", "airplane.glb", 5.5f) },
                { "character_superhero", new AssetEntry("character_superhero", "superhero_male.glb", 1.8f) },
                { "environment_ajah_houses", new AssetEntry("environment_ajah_houses", "ajah_houses.glb", 12f) },
                { "environment_beach", new AssetEntry("environment_beach", "beach.glb", 8f) },
                { "environment_highway", new AssetEntry("environment_highway", "highway.glb", 8f) },
                { "environment_shopfront", new AssetEntry("environment_shopfront", "loja_esquina.glb", 4f) },
                { "prop_closet", new AssetEntry("prop_closet", "closet.glb", 2f) },
                { "prop_computer", new AssetEntry("prop_computer", "computer.glb", 0.8f) },
                { "prop_dryer", new AssetEntry("prop_dryer", "dryer.glb", 1.2f) },
                { "prop_dumpster", new AssetEntry("prop_dumpster", "dumpster.glb", 1.5f) },
                { "prop_phone", new AssetEntry("prop_phone", "phone.glb", 0.18f) },
                { "prop_stalls", new AssetEntry("prop_stalls", "stalls.glb", 2.8f) },
                { "prop_suit", new AssetEntry("prop_suit", "suit.glb", 1.7f) },
                { "prop_tshirt", new AssetEntry("prop_tshirt", "tshirt.glb", 0.8f) },
                { "prop_bikerack", new AssetEntry("prop_bikerack", "bikerack.glb", 1.4f) },
                { "prop_stage", new AssetEntry("prop_stage", "stage.glb", 4f) }
            };

        public static bool Contains(string id) { return Entries.ContainsKey(id); }

        public static string[] GetAssetIds()
        {
            string[] ids = new string[Entries.Count];
            Entries.Keys.CopyTo(ids, 0);
            Array.Sort(ids, StringComparer.Ordinal);
            return ids;
        }

        public static async Task<bool> Instantiate(string id, Transform parent, string instanceName = null)
        {
            if (parent == null || !Entries.TryGetValue(id, out AssetEntry entry))
            {
                Debug.LogWarning("Citygame asset key is missing: " + id);
                return false;
            }

            GltfImport importer = new GltfImport();
            bool loaded = false;
            try
            {
                loaded = await importer.Load(BuildAssetUri(entry.File));
                if (!loaded)
                {
                    Debug.LogWarning("Citygame GLB failed to load: " + entry.File);
                    importer.Dispose();
                    return false;
                }

                GameObject instanceRoot = new GameObject(instanceName ?? entry.Id);
                instanceRoot.transform.SetParent(parent, false);
                bool created = await importer.InstantiateMainSceneAsync(instanceRoot.transform);
                if (!created)
                {
                    UnityEngine.Object.Destroy(instanceRoot);
                    importer.Dispose();
                    return false;
                }

                Normalize(instanceRoot.transform, entry.TargetHeight);
                // The instantiated meshes/materials are now owned by the scene.
                importer.Dispose();
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Citygame asset load error (" + entry.File + "): " + exception.Message);
                importer.Dispose();
                return false;
            }
        }

        private static void Normalize(Transform root, float targetHeight)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) return;
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            if (bounds.size.y <= 0.001f) return;

            float scale = targetHeight / bounds.size.y;
            root.localScale = root.localScale * scale;
            renderers = root.GetComponentsInChildren<Renderer>(true);
            bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            Transform parent = root.parent;
            Vector3 centerLocal = parent != null ? parent.InverseTransformPoint(bounds.center) : bounds.center;
            Vector3 bottomWorld = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            Vector3 bottomLocal = parent != null ? parent.InverseTransformPoint(bottomWorld) : bottomWorld;
            root.localPosition -= new Vector3(centerLocal.x, bottomLocal.y, centerLocal.z);
        }
    }

    /// <summary>Structured result from validating an imported character before animation binding.</summary>
    public sealed class CitygameCharacterRigReport
    {
        public bool HasRenderableMesh;
        public bool HasSkinnedMesh;
        public bool HasSkeleton;
        public bool HasAnimator;
        public bool HasAvatar;
        public bool AvatarValid;
        public bool HumanoidAvatar;
        public bool HasController;
        public int ControllerClipCount;
        public int LegacyClipCount;
        public bool AnimationReady;
        public string Summary;
        public string Recommendation;
    }

    /// <summary>
    /// Inspects each runtime-imported GLB character before its animation driver is
    /// attached. It deliberately does not fabricate an Avatar or animation clips.
    /// </summary>
    public static class CitygameCharacterRigValidator
    {
        public static CitygameCharacterRigReport Inspect(Transform root)
        {
            CitygameCharacterRigReport result = new CitygameCharacterRigReport();
            if (root == null)
            {
                result.Summary = "FAIL: character root is missing";
                result.Recommendation = "Repair the model import before assigning animation.";
                return result;
            }

            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            result.HasRenderableMesh = renderers.Length > 0;
            SkinnedMeshRenderer[] skinned = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            result.HasSkinnedMesh = skinned.Length > 0;
            for (int i = 0; i < skinned.Length; i++)
            {
                if (skinned[i] != null && skinned[i].sharedMesh != null &&
                    skinned[i].bones != null && skinned[i].bones.Length > 0)
                {
                    result.HasSkeleton = true;
                    break;
                }
            }

            Animator[] animators = root.GetComponentsInChildren<Animator>(true);
            Animation[] legacy = root.GetComponentsInChildren<Animation>(true);
            result.HasAnimator = animators.Length > 0;
            for (int i = 0; i < animators.Length; i++)
            {
                Animator candidate = animators[i];
                if (candidate == null) continue;
                Avatar avatar = candidate.avatar;
                if (avatar != null)
                {
                    result.HasAvatar = true;
                    result.AvatarValid |= avatar.isValid;
                    result.HumanoidAvatar |= avatar.isValid && avatar.isHuman;
                }
                RuntimeAnimatorController controller = candidate.runtimeAnimatorController;
                if (controller != null)
                {
                    result.HasController = true;
                    AnimationClip[] clips = controller.animationClips;
                    if (clips != null) result.ControllerClipCount += clips.Length;
                }
            }
            for (int i = 0; i < legacy.Length; i++)
                if (legacy[i] != null) result.LegacyClipCount += legacy[i].GetClipCount();

            bool animatorReady = result.HasAnimator && result.HasSkinnedMesh && result.HasSkeleton &&
                result.HasAvatar && result.AvatarValid && result.HasController && result.ControllerClipCount > 0;
            bool legacyReady = result.LegacyClipCount > 0;
            result.AnimationReady = result.HasRenderableMesh && (animatorReady || legacyReady);

            result.Summary = "renderers=" + renderers.Length +
                ", skinnedMeshes=" + skinned.Length +
                ", skeleton=" + result.HasSkeleton +
                ", animator=" + result.HasAnimator +
                ", avatar=" + result.HasAvatar +
                ", avatarValid=" + result.AvatarValid +
                ", humanoidAvatar=" + result.HumanoidAvatar +
                ", controller=" + result.HasController +
                ", controllerClips=" + result.ControllerClipCount +
                ", legacyClips=" + result.LegacyClipCount +
                ", animationReady=" + result.AnimationReady;
            result.Recommendation = result.AnimationReady
                ? "Rig passed basic runtime checks; verify retargeting and transitions in Unity Play Mode."
                : "Check mesh skinning and bone weights, configure a valid Avatar (Humanoid or Generic as appropriate), " +
                  "assign an Animator Controller containing clips, then retest. A static mesh cannot be animated as a humanoid.";
            return result;
        }
    }

    /// <summary>Loads a real GLB character while preserving the procedural fallback.</summary>
    public sealed class CitygameCharacterAssetBinder : MonoBehaviour
    {
        [SerializeField] private string assetId = "character_male";
        [SerializeField] private bool hideProceduralFallbackOnSuccess = true;
        private bool started;
        private int loadRequest;
        private Transform loadedModelRoot;

        public string AssetId => assetId;

        public void Configure(string modelId)
        {
            if (string.IsNullOrEmpty(modelId) || !CitygameAssetLibrary.Contains(modelId))
            {
                Debug.LogWarning("Unsupported REALMWIDE character model: " + modelId, this);
                return;
            }

            if (string.Equals(assetId, modelId, StringComparison.OrdinalIgnoreCase)) return;
            assetId = modelId;
            if (started) LoadModel();
        }

        private void Start()
        {
            if (started) return;
            started = true;
            LoadModel();
        }

        private async void LoadModel()
        {
            int request = ++loadRequest;
            string requestedAsset = assetId;
            Transform candidate = new GameObject("Imported GLB Character - " + requestedAsset).transform;
            candidate.SetParent(transform, false);
            bool success = await CitygameAssetLibrary.Instantiate(requestedAsset, candidate, requestedAsset);
            if (this == null)
            {
                if (candidate != null) Destroy(candidate.gameObject);
                return;
            }
            if (request != loadRequest)
            {
                if (candidate != null) Destroy(candidate.gameObject);
                return;
            }
            if (!success)
            {
                Destroy(candidate.gameObject);
                Debug.LogWarning("[REALMWIDE Character] Could not load " + requestedAsset +
                    "; the current model/fallback remains active.", this);
                return;
            }

            CitygameCharacterRigReport report = CitygameCharacterRigValidator.Inspect(candidate);
            Debug.Log("[REALMWIDE Character Validation] " + requestedAsset + ": " + report.Summary, this);
            if (!report.HasRenderableMesh)
            {
                Destroy(candidate.gameObject);
                Debug.LogWarning("[REALMWIDE Character] Loaded asset has no renderable mesh: " + requestedAsset, this);
                return;
            }

            Transform previous = loadedModelRoot;
            loadedModelRoot = candidate;
            if (report.AnimationReady)
            {
                CitygameCharacterAnimationDriver driver =
                    gameObject.GetComponent<CitygameCharacterAnimationDriver>();
                if (driver == null) driver = gameObject.AddComponent<CitygameCharacterAnimationDriver>();
                driver.Bind(candidate);
            }
            else
            {
                Debug.LogWarning("[REALMWIDE Character] " + requestedAsset +
                    " is renderable but not animation-ready. It will remain static until a valid rig/controller is supplied. " +
                    report.Recommendation, this);
            }

            if (hideProceduralFallbackOnSuccess)
            {
                ProceduralCitizenVisual fallback = GetComponent<ProceduralCitizenVisual>();
                if (fallback != null) fallback.gameObject.SetActive(false);
            }
            if (previous != null) Destroy(previous.gameObject);
        }
    }

    /// <summary>
    /// Bridges game movement into Unity Animator parameters on imported character rigs.
    /// Controllers can use Speed, MoveSpeed, IsMoving and Grounded parameters.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CitygameCharacterAnimationDriver : MonoBehaviour
    {
        private static readonly string[] FloatParameterNames =
            { "Speed", "MoveSpeed", "Velocity", "Forward" };
        private static readonly string[] MovingParameterNames =
            { "IsMoving", "Moving", "Walk" };
        private static readonly string[] GroundedParameterNames =
            { "Grounded", "IsGrounded" };

        private readonly List<int> speedHashes = new List<int>();
        private readonly List<int> movingHashes = new List<int>();
        private readonly List<int> groundedHashes = new List<int>();
        private readonly List<string> legacyLocomotionClips = new List<string>();
        private Animator animator;
        private Animation legacyAnimation;
        private bool bound;
        private bool lastMoving;
        private float smoothedSpeed;
        private float targetSpeed;

        public void Bind(Transform characterRoot)
        {
            if (characterRoot == null) return;

            animator = characterRoot.GetComponentInChildren<Animator>(true);
            legacyAnimation = characterRoot.GetComponentInChildren<Animation>(true);
            speedHashes.Clear();
            movingHashes.Clear();
            groundedHashes.Clear();
            legacyLocomotionClips.Clear();
            smoothedSpeed = 0f;
            targetSpeed = 0f;

            if (legacyAnimation != null)
            {
                foreach (AnimationState state in legacyAnimation)
                {
                    if (state == null || state.clip == null) continue;
                    string clipName = state.clip.name.ToLowerInvariant();
                    if (clipName.Contains("walk") || clipName.Contains("run") ||
                        clipName.Contains("locomotion") || clipName.Contains("idle"))
                        legacyLocomotionClips.Add(state.clip.name);
                }
                if (legacyLocomotionClips.Count == 0)
                {
                    foreach (AnimationState state in legacyAnimation)
                        if (state != null && state.clip != null)
                            legacyLocomotionClips.Add(state.clip.name);
                }
            }

            if (animator != null)
            {
                animator.applyRootMotion = false;
                AnimatorControllerParameter[] parameters = animator.parameters;
                for (int i = 0; i < parameters.Length; i++)
                {
                    AnimatorControllerParameter parameter = parameters[i];
                    if (parameter.type == AnimatorControllerParameterType.Float &&
                        ContainsName(FloatParameterNames, parameter.name))
                        AddUnique(speedHashes, parameter.nameHash);
                    else if (parameter.type == AnimatorControllerParameterType.Bool &&
                        ContainsName(MovingParameterNames, parameter.name))
                        AddUnique(movingHashes, parameter.nameHash);
                    else if (parameter.type == AnimatorControllerParameterType.Bool &&
                        ContainsName(GroundedParameterNames, parameter.name))
                        AddUnique(groundedHashes, parameter.nameHash);
                }
            }
            bound = true;
        }

        public void SetLocomotion(bool isMoving, float normalizedSpeed = 1f)
        {
            if (!bound) return;
            lastMoving = isMoving;
            targetSpeed = isMoving ? Mathf.Clamp01(normalizedSpeed) : 0f;

            if (animator != null && animator.isActiveAndEnabled &&
                animator.runtimeAnimatorController != null)
            {
                for (int i = 0; i < speedHashes.Count; i++)
                    animator.SetFloat(speedHashes[i], targetSpeed, 0.12f, Time.deltaTime);
                for (int i = 0; i < movingHashes.Count; i++)
                    animator.SetBool(movingHashes[i], isMoving);
                for (int i = 0; i < groundedHashes.Count; i++)
                    animator.SetBool(groundedHashes[i], true);
            }
            else if (legacyAnimation != null && legacyLocomotionClips.Count > 0)
            {
                string selected = SelectLegacyClip(isMoving);
                if (!string.IsNullOrEmpty(selected))
                {
                    if (isMoving)
                    {
                        if (!legacyAnimation.IsPlaying(selected))
                            legacyAnimation.CrossFade(selected, 0.18f);
                    }
                    else if (!legacyAnimation.IsPlaying(selected))
                    {
                        legacyAnimation.CrossFade(selected, 0.2f);
                    }
                }
            }
        }

        private void Update()
        {
            if (!bound || animator == null || !animator.isActiveAndEnabled ||
                animator.runtimeAnimatorController == null) return;
            smoothedSpeed = Mathf.MoveTowards(smoothedSpeed, targetSpeed,
                (targetSpeed > smoothedSpeed ? 5f : 8f) * Time.deltaTime);
            for (int i = 0; i < speedHashes.Count; i++)
                animator.SetFloat(speedHashes[i], smoothedSpeed);
            for (int i = 0; i < movingHashes.Count; i++)
                animator.SetBool(movingHashes[i], lastMoving);
        }

        private string SelectLegacyClip(bool moving)
        {
            for (int i = 0; i < legacyLocomotionClips.Count; i++)
            {
                string candidate = legacyLocomotionClips[i];
                string lower = candidate.ToLowerInvariant();
                if (moving && (lower.Contains("walk") || lower.Contains("run") ||
                    lower.Contains("locomotion"))) return candidate;
                if (!moving && lower.Contains("idle")) return candidate;
            }
            return legacyLocomotionClips[0];
        }

        private static bool ContainsName(string[] names, string value)
        {
            for (int i = 0; i < names.Length; i++)
                if (string.Equals(names[i], value, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }

        private static void AddUnique(List<int> values, int hash)
        {
            if (!values.Contains(hash)) values.Add(hash);
        }

        public bool HasUnityAnimation
        {
            get
            {
                if (animator != null && animator.avatar != null && animator.avatar.isValid &&
                    animator.runtimeAnimatorController != null)
                {
                    AnimationClip[] clips = animator.runtimeAnimatorController.animationClips;
                    if (clips != null && clips.Length > 0) return true;
                }
                return legacyAnimation != null && legacyAnimation.GetClipCount() > 0;
            }
        }
    }

    /// <summary>Replaces a procedural vehicle shell with a repository GLB when available.</summary>
    public sealed class CitygameVehicleAssetBinder : MonoBehaviour
    {
        [SerializeField] private string assetId = "vehicle_sedan";
        private bool started;

        public void Configure(string modelId) { if (!string.IsNullOrEmpty(modelId)) assetId = modelId; }

        private async void Start()
        {
            if (started) return;
            started = true;
            Transform importedRoot = new GameObject("Imported GLB Vehicle").transform;
            importedRoot.SetParent(transform, false);
            bool success = await CitygameAssetLibrary.Instantiate(assetId, importedRoot, assetId);
            if (this == null) return;
            if (!success)
            {
                Destroy(importedRoot.gameObject);
                return;
            }

            // Replace only the original root body block. Child renderers are
            // the procedural cabin, dashboard, seats, lights, wheels and doors;
            // disabling every descendant would silently remove those systems.
            Renderer proceduralBody = GetComponent<Renderer>();
            if (proceduralBody != null) proceduralBody.enabled = false;
        }
    }


    public static class CitygameInteriorAssetDressing
    {
        private static void Place(Transform root, string id, string label, Vector3 position, float rotationY = 0f)
        {
            GameObject anchor = new GameObject(label + " asset anchor");
            anchor.transform.SetParent(root, false);
            anchor.transform.localPosition = position;
            anchor.transform.localRotation = Quaternion.Euler(0f, rotationY, 0f);
            CitygamePropAssetBinder binder = anchor.AddComponent<CitygamePropAssetBinder>();
            binder.Configure(id);
        }

        public static void DressHome(Transform root)
        {
            if (root == null) return;
            Place(root, "prop_closet", "Bedroom wardrobe GLB", new Vector3(8.6f, 0f, 1f));
            Place(root, "prop_phone", "Living room smartphone", new Vector3(-4.2f, 0.58f, -0.4f));
            Place(root, "prop_dryer", "Bathroom hair dryer", new Vector3(8.8f, 0f, -5.5f), 90f);
            Place(root, "prop_computer", "Garage workbench computer", new Vector3(16.2f, 0.85f, 1.3f), 180f);
        }

        public static void Dress(Transform root, BusinessCategory category)
        {
            if (root == null) return;
            switch (category)
            {
                case BusinessCategory.Barbershop:
                    Place(root, "prop_dryer", "Professional salon dryer", new Vector3(-4.35f, 0f, 0.6f), 90f);
                    Place(root, "prop_barber_chair", "Adjustable barber chair", new Vector3(-1.8f, 0f, 0.4f));
                    Place(root, "prop_barber_chair", "Second barber chair", new Vector3(1.0f, 0f, 0.4f));
                    Place(root, "prop_computer", "Salon booking computer", new Vector3(2.9f, 0f, 2.7f));
                    Place(root, "prop_chair", "Salon waiting chair", new Vector3(3.7f, 0f, -1.4f));
                    Place(root, "prop_wall_clock", "Salon wall clock", new Vector3(4.8f, 0f, 4.55f));
                    Place(root, "prop_shop_counter", "Salon reception counter", new Vector3(0.8f, 0f, 3.7f));
                    break;
                case BusinessCategory.FashionStore:
                    Place(root, "prop_closet", "Fashion wardrobe", new Vector3(-4.2f, 0f, 1.1f), 90f);
                    Place(root, "prop_suit", "Displayed suit", new Vector3(-1.5f, 0f, 1.1f));
                    Place(root, "prop_tshirt", "Displayed clothing", new Vector3(1.4f, 0f, 1.1f));
                    Place(root, "prop_shelf", "Accessories display shelf", new Vector3(3.8f, 0f, -2.1f));
                    Place(root, "prop_clothing_rack", "Fashion clothing rack", new Vector3(-1.0f, 0f, -2.6f));
                    Place(root, "prop_display_case", "Fashion accessories glass case", new Vector3(3.4f, 0f, 2.0f));
                    Place(root, "prop_shop_counter", "Fashion checkout counter", new Vector3(0f, 0f, 3.7f));
                    Place(root, "prop_cash_register", "Fashion point of sale", new Vector3(0f, 1.1f, 3.7f));
                    break;
                case BusinessCategory.Technology:
                    Place(root, "prop_computer", "Technology showroom computer", new Vector3(-1.5f, 0f, 1.5f));
                    Place(root, "prop_phone", "Phone display", new Vector3(1.2f, 0.8f, 1.5f));
                    break;
                case BusinessCategory.Supermarket:
                    Place(root, "prop_stalls", "Market display stall", new Vector3(-3.8f, 0f, -2.5f));
                    Place(root, "prop_computer", "Supermarket checkout computer", new Vector3(2.7f, 0f, -3.1f));
                    Place(root, "prop_cash_register", "Supermarket checkout till", new Vector3(2.7f, 1.1f, -3.1f));
                    Place(root, "prop_queue_barrier", "Supermarket checkout queue", new Vector3(2.7f, 0f, -1.8f));
                    Place(root, "prop_display_case", "Supermarket chilled display", new Vector3(-4.2f, 0f, 2.5f));
                    Place(root, "prop_grocery_crate", "Fresh produce crate", new Vector3(-2.0f, 0f, -2.4f));
                    Place(root, "prop_grocery_crate", "Stacked produce crate", new Vector3(-1.0f, 0f, -2.4f));
                    break;
                case BusinessCategory.Restaurant:
                case BusinessCategory.Lounge:
                    Place(root, "prop_phone", "Business counter phone", new Vector3(2.1f, 0.85f, 2.6f));
                    Place(root, "prop_ceiling_light", "Customer area ceiling light", new Vector3(0f, 0f, 0f));
                    Place(root, "prop_computer", "Business office computer", new Vector3(-4.2f, 0f, 3.2f));
                    Place(root, "prop_office_desk", "Business office desk", new Vector3(-4.0f, 0f, 2.0f));
                    Place(root, "prop_sofa", "Customer lounge seating", new Vector3(2.8f, 0f, -2.4f));
                    Place(root, "prop_plant", "Restaurant decorative plant", new Vector3(4.8f, 0f, 3.5f));
                    Place(root, "prop_cash_register", "Restaurant point of sale", new Vector3(2.1f, 1.1f, 2.6f));
                    break;
                case BusinessCategory.CarWash:
                    Place(root, "prop_dumpster", "Car wash waste container", new Vector3(4.5f, 0f, 3.7f));
                    Place(root, "prop_computer", "Car wash service computer", new Vector3(3.7f, 0f, 1.7f));
                    Place(root, "prop_tool_cart", "Car wash service tool cart", new Vector3(-3.7f, 0f, 2.0f));
                    Place(root, "prop_car_wash_vacuum", "Car interior vacuum station", new Vector3(0f, 0f, -2.5f));
                    break;
                case BusinessCategory.Pharmacy:
                    Place(root, "prop_computer", "Pharmacy checkout computer", new Vector3(2.6f, 0f, 2.6f));
                    Place(root, "prop_shelf", "Pharmacy product shelving", new Vector3(-3.8f, 0f, 0.4f));
                    Place(root, "prop_display_case", "Pharmacy glass display", new Vector3(-2.0f, 0f, 2.2f));
                    Place(root, "prop_shop_counter", "Pharmacy service counter", new Vector3(0f, 0f, 3.7f));
                    Place(root, "prop_cash_register", "Pharmacy point of sale", new Vector3(0f, 1.1f, 3.7f));
                    Place(root, "prop_queue_barrier", "Pharmacy customer queue barrier", new Vector3(2.8f, 0f, -1.6f));
                    break;
            }
        }
    }

    public sealed class CitygamePropAssetBinder : MonoBehaviour
    {
        [SerializeField] private string assetId;
        private bool started;
        public void Configure(string id) { assetId = id; }
        private async void Start()
        {
            if (started || string.IsNullOrEmpty(assetId)) return;
            started = true;
            bool success = await CitygameAssetLibrary.Instantiate(assetId, transform, assetId);
            if (this == null) return;
            if (!success && !CitygameProceduralAssetPack.Build(assetId, transform))
                Debug.LogWarning("No imported or procedural interior asset is registered for: " + assetId);
        }
    }

    public sealed class CitygameWorldAssetBinder : MonoBehaviour
    {
        [SerializeField] private string assetId;
        private bool started;
        public void Configure(string id) { assetId = id; }
        private async void Start()
        {
            if (started || string.IsNullOrEmpty(assetId)) return;
            started = true;
            bool success = await CitygameAssetLibrary.Instantiate(assetId, transform, assetId);
            if (this == null) return;
            if (!success && !CitygameProceduralAssetPack.Build(assetId, transform))
                Debug.LogWarning("No imported or procedural world asset is registered for: " + assetId);
        }
    }

}

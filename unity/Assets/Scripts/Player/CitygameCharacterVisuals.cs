using System;
using System.IO;
using System.Threading.Tasks;
using GLTFast;
using UnityEngine;

namespace Citygame.Player
{
    /// <summary>
    /// Loads the selected player GLB from StreamingAssets and fits it to the
    /// existing CharacterController. The controller remains the gameplay root;
    /// imported art is presentation-only and cannot change collision authority.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CitygameCharacterVisuals : MonoBehaviour
    {
        private const string PreferenceKey = "citygame.characterModel";
        private const float DefaultCharacterHeight = 1.78f;

        [SerializeField, Min(0.5f)] private float targetHeight = DefaultCharacterHeight;
        [SerializeField] private Transform visualRoot;

        private GltfImport activeImport;
        private GameObject activeModelRoot;

        private void Awake()
        {
            if (visualRoot == null)
            {
                GameObject root = new GameObject("Character Visual Root");
                root.transform.SetParent(transform, false);
                visualRoot = root.transform;
            }
        }

        private async void Start()
        {
            string selectedModel = PlayerPrefs.GetString(PreferenceKey, "Male.glb");
            await LoadCharacter(selectedModel);
        }

        /// <summary>
        /// Changes the player's visual model. Only curated character filenames
        /// are accepted; gameplay identity and saved progression are unchanged.
        /// </summary>
        public async void SetCharacterModel(string fileName)
        {
            if (!IsSupportedCharacter(fileName))
            {
                Debug.LogWarning("Citygame character selection rejected an unsupported model: " + fileName);
                return;
            }

            PlayerPrefs.SetString(PreferenceKey, fileName);
            PlayerPrefs.Save();
            await LoadCharacter(fileName);
        }

        private static bool IsSupportedCharacter(string fileName)
        {
            return string.Equals(fileName, "Male.glb", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(fileName, "Female.glb", StringComparison.OrdinalIgnoreCase);
        }

        private async Task LoadCharacter(string fileName)
        {
            if (!IsSupportedCharacter(fileName))
            {
                Debug.LogWarning("Citygame character model is not in the approved player catalogue: " + fileName);
                return;
            }

            ClearCurrentModel();

            string modelPath = Path.Combine(Application.streamingAssetsPath, "Characters", fileName);
            Uri modelUri;
            if (modelPath.IndexOf("://", StringComparison.Ordinal) >= 0 ||
                modelPath.StartsWith("jar:", StringComparison.OrdinalIgnoreCase))
            {
                modelUri = new Uri(modelPath, UriKind.Absolute);
            }
            else
            {
                modelUri = new Uri(Path.GetFullPath(modelPath));
            }

            GltfImport importer = new GltfImport();
            try
            {
                bool loaded = await importer.Load(modelUri);
                if (!loaded)
                {
                    Debug.LogError("Citygame could not load " + fileName +
                        ". Run Citygame > Import Existing Player Characters in the Unity Editor.");
                    importer.Dispose();
                    return;
                }

                GameObject instanceRoot = new GameObject("Player Model · " + Path.GetFileNameWithoutExtension(fileName));
                instanceRoot.transform.SetParent(visualRoot, false);
                GameObjectInstantiator instantiator = new GameObjectInstantiator(importer, instanceRoot.transform);
                bool instantiated = await importer.InstantiateMainSceneAsync(instantiator);
                if (!instantiated)
                {
                    Destroy(instanceRoot);
                    importer.Dispose();
                    Debug.LogError("Citygame loaded " + fileName + " but could not instantiate its main scene.");
                    return;
                }

                if (!FitToCharacterController(instanceRoot))
                {
                    Destroy(instanceRoot);
                    importer.Dispose();
                    return;
                }

                activeImport = importer;
                activeModelRoot = instanceRoot;
                Debug.Log("Citygame player visual loaded: " + fileName);
            }
            catch (Exception exception)
            {
                importer.Dispose();
                Debug.LogError("Citygame character load failed for " + fileName + ": " + exception.Message);
            }
        }

        private bool FitToCharacterController(GameObject modelRoot)
        {
            Renderer[] renderers = modelRoot.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
            {
                Debug.LogError("Player model has no renderers. Check that the GLB contains visible mesh data.");
                return false;
            }

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            if (bounds.size.y < 0.05f)
            {
                Debug.LogError("Player model has invalid vertical bounds and cannot be scaled safely.");
                return false;
            }

            float scale = targetHeight / bounds.size.y;
            modelRoot.transform.localScale = modelRoot.transform.localScale * scale;

            bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            CharacterController controller = GetComponent<CharacterController>();
            float controllerBase = transform.position.y - (controller != null ? controller.height * 0.5f : 0.9f);
            modelRoot.transform.position += Vector3.up * (controllerBase - bounds.min.y);
            return true;
        }

        private void ClearCurrentModel()
        {
            if (activeModelRoot != null)
                Destroy(activeModelRoot);
            activeModelRoot = null;

            if (activeImport != null)
                activeImport.Dispose();
            activeImport = null;
        }

        private void OnDestroy()
        {
            if (activeModelRoot != null)
                Destroy(activeModelRoot);
            if (activeImport != null)
                activeImport.Dispose();
        }
    }
}

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using GLTFast;
using UnityEngine;

namespace Citygame.World
{
    /// <summary>
    /// Loads a curated GLB visual for an ambient pedestrian. The pedestrian
    /// movement/collision root remains authoritative; imported art is cosmetic.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CitygameNpcVisuals : MonoBehaviour
    {
        private static readonly string[] NpcModels =
        {
            "man.glb", "woman.glb", "businessman.glb", "suit.glb",
            "punk.glb", "Male.glb", "Female.glb"
        };

        [SerializeField, Min(0.5f)] private float targetHeight = 1.72f;
        private GltfImport activeImport;
        private GameObject activeModelRoot;
        private readonly CancellationTokenSource loadCancellation = new CancellationTokenSource();

        private async void Start()
        {
            // Spread initial loads across frames so the first world frame does
            // not start every pedestrian import at once on mobile hardware.
            CancellationToken token = loadCancellation.Token;
            try
            {
                await Task.Delay(UnityEngine.Random.Range(40, 420), token);
                if (this == null || token.IsCancellationRequested)
                    return;

                string model = NpcModels[UnityEngine.Random.Range(0, NpcModels.Length)];
                await LoadModel(model, token);
            }
            catch (OperationCanceledException)
            {
                // Pedestrian despawned during its stagger delay; no visual work remains.
            }
        }

        private async Task LoadModel(string fileName, CancellationToken token)
        {
            string path = Path.Combine(Application.streamingAssetsPath, "Characters", fileName);
            Uri uri = path.IndexOf("://", StringComparison.Ordinal) >= 0 ||
                      path.StartsWith("jar:", StringComparison.OrdinalIgnoreCase)
                ? new Uri(path, UriKind.Absolute)
                : new Uri(Path.GetFullPath(path));

            GltfImport importer = new GltfImport();
            GameObject modelRoot = null;
            try
            {
                bool loaded = await importer.Load(uri);
                if (this == null || token.IsCancellationRequested)
                {
                    importer.Dispose();
                    return;
                }

                if (!loaded)
                {
                    importer.Dispose();
                    Debug.LogWarning("Citygame NPC model could not be loaded: " + fileName);
                    return;
                }

                modelRoot = new GameObject("NPC Visual · " + Path.GetFileNameWithoutExtension(fileName));
                modelRoot.transform.SetParent(transform, false);
                GameObjectInstantiator instantiator = new GameObjectInstantiator(importer, modelRoot.transform);
                bool instantiated = await importer.InstantiateMainSceneAsync(instantiator);
                if (this == null || token.IsCancellationRequested)
                {
                    if (modelRoot != null) Destroy(modelRoot);
                    importer.Dispose();
                    return;
                }

                if (!instantiated)
                {
                    Destroy(modelRoot);
                    importer.Dispose();
                    Debug.LogWarning("Citygame NPC model has no instantiable main scene: " + fileName);
                    return;
                }

                if (!FitToPedestrianRoot(modelRoot))
                {
                    Destroy(modelRoot);
                    importer.Dispose();
                    return;
                }

                activeImport = importer;
                activeModelRoot = modelRoot;
            }
            catch (Exception exception)
            {
                if (modelRoot != null)
                    Destroy(modelRoot);
                importer.Dispose();
                if (this != null && !token.IsCancellationRequested)
                    Debug.LogWarning("Citygame NPC model load failed for " + fileName + ": " + exception.Message);
            }
        }

        private bool FitToPedestrianRoot(GameObject modelRoot)
        {
            Renderer[] renderers = modelRoot.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
            {
                Debug.LogWarning("Citygame NPC GLB contains no visible renderers.");
                return false;
            }

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            if (bounds.size.y < 0.05f)
                return false;

            modelRoot.transform.localScale *= targetHeight / bounds.size.y;
            bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            CapsuleCollider capsule = GetComponent<CapsuleCollider>();
            float groundY = capsule != null
                ? transform.position.y + (capsule.center.y - capsule.height * 0.5f) * transform.lossyScale.y
                : transform.position.y;
            modelRoot.transform.position += Vector3.up * (groundY - bounds.min.y);
            return true;
        }

        private void OnDestroy()
        {
            loadCancellation.Cancel();
            loadCancellation.Dispose();

            if (activeModelRoot != null)
                Destroy(activeModelRoot);
            if (activeImport != null)
                activeImport.Dispose();
        }
    }
}

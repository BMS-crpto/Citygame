using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GLTFast;
using UnityEngine;

namespace Citygame.World
{
    /// <summary>
    /// Runtime catalogue for the GLB assets already stored in this repository.
    /// Models are fetched only when requested, so mobile devices do not download
    /// the entire catalogue during startup.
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

        private const string RawRoot =
            "https://raw.githubusercontent.com/BMS-crpto/Citygame/unity-android-workflow-fix/public/models/";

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
                { "environment_ajah_houses", new AssetEntry("environment_ajah_houses", "ajah_houses.glb", 12f) },
                { "environment_beach", new AssetEntry("environment_beach", "beach.glb", 8f) },
                { "environment_highway", new AssetEntry("environment_highway", "highway.glb", 8f) },
                { "prop_closet", new AssetEntry("prop_closet", "closet.glb", 2f) },
                { "prop_computer", new AssetEntry("prop_computer", "computer.glb", 0.8f) },
                { "prop_dryer", new AssetEntry("prop_dryer", "dryer.glb", 1.2f) },
                { "prop_dumpster", new AssetEntry("prop_dumpster", "dumpster.glb", 1.5f) },
                { "prop_phone", new AssetEntry("prop_phone", "phone.glb", 0.18f) },
                { "prop_stalls", new AssetEntry("prop_stalls", "stalls.glb", 2.8f) },
                { "prop_suit", new AssetEntry("prop_suit", "suit.glb", 1.7f) },
                { "prop_tshirt", new AssetEntry("prop_tshirt", "tshirt.glb", 0.8f) },
                { "prop_bikerack", new AssetEntry("prop_bikerack", "bikerack.glb", 1.4f) }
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
                loaded = await importer.Load(RawRoot + entry.File);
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

    /// <summary>Loads a real GLB character while preserving the procedural fallback.</summary>
    public sealed class CitygameCharacterAssetBinder : MonoBehaviour
    {
        [SerializeField] private string assetId = "character_male";
        [SerializeField] private bool hideProceduralFallbackOnSuccess = true;
        private bool started;

        public void Configure(string modelId) { if (!string.IsNullOrEmpty(modelId)) assetId = modelId; }

        private async void Start()
        {
            if (started) return;
            started = true;
            ProceduralCitizenVisual fallback = GetComponent<ProceduralCitizenVisual>();
            Transform modelRoot = new GameObject("Imported GLB Character").transform;
            modelRoot.SetParent(transform, false);
            bool success = await CitygameAssetLibrary.Instantiate(assetId, modelRoot, assetId);
            if (this == null) return;
            if (!success)
            {
                Destroy(modelRoot.gameObject);
                return;
            }
            if (hideProceduralFallbackOnSuccess && fallback != null)
                fallback.gameObject.SetActive(false);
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

            Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
            foreach (Renderer item in renderers)
            {
                if (item != null && !item.transform.IsChildOf(importedRoot))
                    item.enabled = false;
            }
        }
    }

}

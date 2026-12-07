using UnityEngine;

namespace Citygame.World
{
    /// <summary>
    /// Player-facing character loadout entry point. The imported GLB is preferred;
    /// the procedural citizen remains as a safe fallback when loading fails.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CitygamePlayerCharacterProfile : MonoBehaviour
    {
        [SerializeField] private string defaultModelId = "character_male";
        private CitygameCharacterAssetBinder binder;

        public string CurrentModelId => binder != null ? binder.AssetId : defaultModelId;

        private void Awake()
        {
            binder = GetComponent<CitygameCharacterAssetBinder>();
            if (binder == null) binder = gameObject.AddComponent<CitygameCharacterAssetBinder>();
            if (!string.IsNullOrEmpty(defaultModelId))
                binder.Configure(defaultModelId);
        }

        /// <summary>Can be called by the future wardrobe/character-selection UI.</summary>
        public bool SelectModel(string modelId)
        {
            if (string.IsNullOrEmpty(modelId) || !CitygameAssetLibrary.Contains(modelId))
                return false;
            if (binder == null) binder = GetComponent<CitygameCharacterAssetBinder>();
            if (binder == null) binder = gameObject.AddComponent<CitygameCharacterAssetBinder>();
            binder.Configure(modelId);
            defaultModelId = modelId;
            return true;
        }
    }
}

using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Citygame.Player;
using Citygame.Game;
using Citygame.World;

namespace Citygame.Editor
{
    public static class CitygameProjectSetup
    {
        [MenuItem("Citygame/Create Foundation Scene")]
        public static void CreateFoundationScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            WorldRegionDefinition activeRegion;
            if (!WorldRegionCatalog.TryLoadActive(out activeRegion))
            {
                Debug.LogWarning("Active region configuration is unavailable or invalid. Using the documented Lagos starter profile.");
                activeRegion = WorldRegionCatalog.LagosFallback();
            }

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = activeRegion.displayName + " Fallback Ground";
            floor.transform.localScale = new Vector3(40f, 1f, 40f);
            // Every country/region loads its own map pack and content profile.
            // The Lagos fallback generator is never used to impersonate another country.
            GameObject mapRoot = new GameObject(activeRegion.displayName + " World Map Root");
            bool realRegionLoaded = WorldMapPackImporter.TryBuild(mapRoot.transform, activeRegion.mapResourcePath, activeRegion.countryCode, activeRegion.regionId);
            Terrain importedTerrain = null;
            if (realRegionLoaded)
            {
                // The DEM terrain is the ground surface. Leaving the greybox
                // plane enabled would create a huge overlapping collider and
                // visually mask low-elevation parts of the real landscape.
                floor.SetActive(false);
                importedTerrain = mapRoot.GetComponentInChildren<Terrain>();
            }
            if (!realRegionLoaded)
            {
                if (activeRegion.countryCode == "NG")
                {
                    string[] districtNames = { "Ikeja", "Yaba", "Surulere", "Agege", "Central Lagos", "Lekki", "Ojota", "Victoria Island", "Apapa" };
                    int districtIndex = 0;
                    for (int z = -1; z <= 1; z++)
                    {
                        for (int x = -1; x <= 1; x++)
                        {
                            GameObject districtRoot = new GameObject(districtNames[districtIndex] + " District (fallback greybox)");
                            LagosBlockGenerator.Build(districtRoot.transform, new Vector3(x * 68f, 0f, z * 54f), districtNames[districtIndex]);
                            districtIndex++;
                        }
                    }
                }
                Debug.LogWarning("Map pack for " + activeRegion.displayName + " (" + activeRegion.countryCode + ") is not installed at Resources/" + activeRegion.mapResourcePath + ". No foreign-region Lagos fallback will be generated.");
            }

            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            float spawnHeight = 1.05f;
            if (importedTerrain != null)
            {
                Vector3 spawnPoint = new Vector3(0f, 0f, 0f);
                spawnHeight = importedTerrain.SampleHeight(spawnPoint) +
                    importedTerrain.transform.position.y + 1.05f;
            }
            player.transform.position = new Vector3(0f, spawnHeight, 0f);
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.38f;
            controller.center = Vector3.zero;
            player.GetComponent<Renderer>().enabled = false;
            GameObject playerVisual = new GameObject("Player Character Visual");
            playerVisual.transform.SetParent(player.transform, false);
            playerVisual.transform.localPosition = new Vector3(0f, -1f, 0f);
            playerVisual.AddComponent<ProceduralCitizenVisual>();
            playerVisual.AddComponent<CitygameCharacterAssetBinder>();
            player.AddComponent<ThirdPersonMotor>();
            player.AddComponent<MissionAbilityController>();

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 60f;
            cameraObject.AddComponent<AudioListener>();
            FollowCamera follow = cameraObject.AddComponent<FollowCamera>();
            follow.SetTarget(player.transform);
            player.GetComponent<ThirdPersonMotor>().SetCamera(cameraObject.transform);

            GameObject lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            DayNightCycle cycle = lightObject.AddComponent<DayNightCycle>();
            SerializedObject cycleData = new SerializedObject(cycle);
            cycleData.FindProperty("sun").objectReferenceValue = light;
            cycleData.ApplyModifiedPropertiesWithoutUndo();

            GameObject gameSystems = new GameObject("Citygame Runtime Systems");
            gameSystems.AddComponent<CitygameRuntime>();
            gameSystems.AddComponent<CitygameMissionDirector>();
            gameSystems.AddComponent<CitygameMobileGraphics>();
            gameSystems.AddComponent<LagosWeatherSystem>();
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");
            const string scenePath = "Assets/Scenes/CitygameFoundation.unity";
            EditorSceneManager.SaveScene(scene, scenePath);

            // Keep the generated playable scene in the Unity player build list.
            // Preserve any additional scenes already configured by the project.
            List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>(
                EditorBuildSettings.scenes ?? new EditorBuildSettingsScene[0]);
            bool sceneRegistered = false;
            for (int i = 0; i < buildScenes.Count; i++)
            {
                if (buildScenes[i].path != scenePath)
                    continue;
                buildScenes[i] = new EditorBuildSettingsScene(scenePath, true);
                sceneRegistered = true;
                break;
            }
            if (!sceneRegistered)
                buildScenes.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = buildScenes.ToArray();
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = player;
            Debug.Log("Citygame scene generated with touch controls, business systems, local save and dynamic day/night lighting.");
        }
    }
}
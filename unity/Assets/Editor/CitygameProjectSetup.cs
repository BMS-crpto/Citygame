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
            // Prefer the region-neutral real-world map-pack importer. It can
            // create DEM terrain plus road/building/water geometry from one pack.
            GameObject mapRoot = new GameObject("REALMWIDE World Map Root");
            bool realWorldMapLoaded = WorldMapPackImporter.TryBuild(mapRoot.transform, "LagosMapData");
            if (realWorldMapLoaded && mapRoot.GetComponentInChildren<Terrain>() == null)
            {
                // Compatibility ground only for legacy map packs without elevation data.
                GameObject legacyGround = GameObject.CreatePrimitive(PrimitiveType.Plane);
                legacyGround.name = "Legacy Flat Map Ground";
                legacyGround.transform.SetParent(mapRoot.transform, false);
                legacyGround.transform.localScale = new Vector3(1500f, 1f, 1500f);
                legacyGround.transform.localPosition = new Vector3(0f, -0.08f, 0f);
            }
            if (!realWorldMapLoaded)
            {
                GameObject fallbackGround = GameObject.CreatePrimitive(PrimitiveType.Plane);
                fallbackGround.name = "Fallback Greybox Ground";
                fallbackGround.transform.localScale = new Vector3(40f, 1f, 40f);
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
                Debug.LogWarning("Real Lagos map data is not installed. Add Assets/Resources/LagosMapData.json generated from an OSM GeoJSON extract, then recreate the scene.");
            }

            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = new Vector3(0f, 1.05f, 0f);
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.38f;
            controller.center = Vector3.zero;
            player.AddComponent<ThirdPersonMotor>();
            player.AddComponent<CitygameCharacterVisuals>();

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
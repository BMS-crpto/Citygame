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
            // Stage the real player GLBs before the scene is generated. The
            // character loader reads these from StreamingAssets at runtime.
            CitygameCharacterAssetPipeline.ImportExistingPlayerCharacters();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Lagos Greybox Ground";
            floor.transform.localScale = new Vector3(40f, 1f, 40f);
            // Prefer imported, coordinate-accurate OpenStreetMap geometry. The
            // procedural block remains only as a clearly logged fallback until
            // the project owner supplies a licensed/exported Lagos GeoJSON extract.
            GameObject mapRoot = new GameObject("Lagos Map Root");
            bool realLagosLoaded = LagosRealMapImporter.TryBuild(mapRoot.transform);
            if (realLagosLoaded)
            {
                floor.transform.localScale = new Vector3(1500f, 1f, 1500f);
            }
            if (!realLagosLoaded)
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
                Debug.LogWarning("Real Lagos map data is not installed. Add Assets/Resources/LagosMapData.json generated from an OSM GeoJSON extract, then recreate the scene.");
            }

            // The CharacterController is the invisible gameplay root. The
            // player is rendered by the imported Male/Female GLB, not a capsule.
            GameObject player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 1.05f, 0f);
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
            Debug.Log("Citygame foundation scene generated with imported player visuals, mobile controls, business systems, local save and dynamic day/night lighting.");
        }
    }
}

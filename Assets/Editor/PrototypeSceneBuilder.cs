using DungeonRunner.Camera;
using DungeonRunner.Core;
using DungeonRunner.Obstacles;
using DungeonRunner.Pickups;
using DungeonRunner.Player;
using DungeonRunner.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DungeonRunner.Editor
{
    public static class PrototypeSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Prototype_Run.unity";
        private const string SegmentFolder = "Assets/Prefabs/EarthSegments";

        [MenuItem("DungeonRunner/Open Prototype Scene")]
        public static void OpenPrototypeScene()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        [MenuItem("DungeonRunner/Build Prototype Scene")]
        public static void Build()
        {
            EnsureFolder("Assets/Prefabs");
            EnsureFolder(SegmentFolder);
            EnsurePlayerTag();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "Prototype_Run";

            var gameSession = new GameObject("Game Session");
            gameSession.AddComponent<GameSession>();

            var player = CreatePlayer();
            CreateLighting();
            CreateCamera(player.transform);

            var segmentPrefabs = new[]
            {
                CreateSegmentPrefab("CityNight_TestSegment", EarthBiome.CityNight, new Color(0.11f, 0.12f, 0.18f), DataCategory.Technology),
                CreateSegmentPrefab("OceanUnderwater_TestSegment", EarthBiome.OceanUnderwater, new Color(0.03f, 0.28f, 0.36f), DataCategory.Water),
                CreateSegmentPrefab("Rainforest_TestSegment", EarthBiome.Rainforest, new Color(0.08f, 0.28f, 0.14f), DataCategory.Biology),
                CreateSegmentPrefab("ArcticStation_TestSegment", EarthBiome.ArcticStation, new Color(0.55f, 0.78f, 0.9f), DataCategory.Weather)
            };

            var spawnerObject = new GameObject("Earth Segment Spawner");
            var spawner = spawnerObject.AddComponent<EarthSegmentSpawner>();
            SetSerializedValue(spawner, "player", player.transform);
            SetSerializedValue(spawner, "initialSpawnZ", -12f);
            SetSerializedArray(spawner, "segmentPrefabs", segmentPrefabs);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Prototype scene built at {ScenePath}");
        }

        private static GameObject CreatePlayer()
        {
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Martian Scout Prototype";
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 1f, 2f);

            var renderer = player.GetComponent<Renderer>();
            renderer.sharedMaterial = CreateMaterial("Prototype_Martian_Green", new Color(0.28f, 0.85f, 0.42f));

            var capsuleCollider = player.GetComponent<CapsuleCollider>();
            Object.DestroyImmediate(capsuleCollider);

            var controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.45f;
            controller.center = Vector3.zero;

            player.AddComponent<RunnerController>();
            return player;
        }

        private static void CreateLighting()
        {
            var lightObject = new GameObject("Sun");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.4f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            RenderSettings.ambientLight = new Color(0.35f, 0.38f, 0.45f);
        }

        private static void CreateCamera(Transform player)
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 6f, -12f);
            cameraObject.transform.rotation = Quaternion.Euler(28f, 0f, 0f);

            var camera = cameraObject.AddComponent<UnityEngine.Camera>();
            camera.fieldOfView = 62f;

            var listener = cameraObject.AddComponent<AudioListener>();
            listener.enabled = true;

            var follow = cameraObject.AddComponent<RunnerCameraFollow>();
            SetSerializedValue(follow, "target", player);
        }

        private static EarthSegment CreateSegmentPrefab(string name, EarthBiome biome, Color floorColor, DataCategory dataCategory)
        {
            var root = new GameObject(name);
            var segment = root.AddComponent<EarthSegment>();
            SetSerializedValue(segment, "length", 24f);
            SetSerializedValue(segment, "biome", biome);

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Floor";
            floor.transform.SetParent(root.transform);
            floor.transform.localPosition = new Vector3(0f, -0.05f, 12f);
            floor.transform.localScale = new Vector3(8.5f, 0.1f, 24f);
            floor.GetComponent<Renderer>().sharedMaterial = CreateMaterial($"Prototype_{biome}_Floor", floorColor);

            CreateLaneMarker(root.transform, -2.6f);
            CreateLaneMarker(root.transform, 2.6f);
            CreateDataSample(root.transform, new Vector3(-2.6f, 1f, 8f), dataCategory);
            CreateDataSample(root.transform, new Vector3(0f, 1f, 14f), dataCategory);
            CreateHazard(root.transform, new Vector3(2.6f, 0.55f, 17f));

            var prefabPath = $"{SegmentFolder}/{name}.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath).GetComponent<EarthSegment>();
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static void CreateLaneMarker(Transform parent, float x)
        {
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = "Lane Marker";
            marker.transform.SetParent(parent);
            marker.transform.localPosition = new Vector3(x * 0.5f, 0.02f, 12f);
            marker.transform.localScale = new Vector3(0.06f, 0.04f, 22f);
            marker.GetComponent<Renderer>().sharedMaterial = CreateMaterial("Prototype_Lane_Marker", new Color(0.9f, 0.95f, 1f));
        }

        private static void CreateDataSample(Transform parent, Vector3 localPosition, DataCategory category)
        {
            var sample = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sample.name = $"Data Sample - {category}";
            sample.transform.SetParent(parent);
            sample.transform.localPosition = localPosition;
            sample.transform.localScale = Vector3.one * 0.45f;
            sample.GetComponent<Renderer>().sharedMaterial = CreateMaterial("Prototype_Data_Glow", new Color(0.1f, 0.95f, 1f));

            var collider = sample.GetComponent<SphereCollider>();
            collider.isTrigger = true;

            var pickup = sample.AddComponent<DataSamplePickup>();
            SetSerializedValue(pickup, "category", category);
        }

        private static void CreateHazard(Transform parent, Vector3 localPosition)
        {
            var hazard = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hazard.name = "Earth Hazard Prototype";
            hazard.transform.SetParent(parent);
            hazard.transform.localPosition = localPosition;
            hazard.transform.localScale = new Vector3(1.4f, 1.1f, 1.1f);
            hazard.GetComponent<Renderer>().sharedMaterial = CreateMaterial("Prototype_Hazard_Red", new Color(1f, 0.22f, 0.12f));

            var collider = hazard.GetComponent<BoxCollider>();
            collider.isTrigger = true;

            hazard.AddComponent<Hazard>();
        }

        private static Material CreateMaterial(string name, Color color)
        {
            var path = $"Assets/Materials/{name}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                return existing;
            }

            var material = new Material(Shader.Find("Standard"))
            {
                name = name,
                color = color
            };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var slash = path.LastIndexOf('/');
            var parent = path.Substring(0, slash);
            var folder = path.Substring(slash + 1);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folder);
        }

        private static void EnsurePlayerTag()
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var tags = tagManager.FindProperty("tags");

            for (var i = 0; i < tags.arraySize; i++)
            {
                if (tags.GetArrayElementAtIndex(i).stringValue == "Player")
                {
                    return;
                }
            }

            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = "Player";
            tagManager.ApplyModifiedProperties();
        }

        private static void SetSerializedValue(Object target, string propertyName, Object value)
        {
            var serializedObject = new SerializedObject(target);
            serializedObject.FindProperty(propertyName).objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetSerializedValue(Object target, string propertyName, float value)
        {
            var serializedObject = new SerializedObject(target);
            serializedObject.FindProperty(propertyName).floatValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetSerializedValue<T>(Object target, string propertyName, T enumValue) where T : System.Enum
        {
            var serializedObject = new SerializedObject(target);
            serializedObject.FindProperty(propertyName).enumValueIndex = System.Convert.ToInt32(enumValue);
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetSerializedArray(Object target, string propertyName, EarthSegment[] values)
        {
            var serializedObject = new SerializedObject(target);
            var property = serializedObject.FindProperty(propertyName);
            property.arraySize = values.Length;

            for (var i = 0; i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }

            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

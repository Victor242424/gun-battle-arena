using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace GunBattleArena.EditorTools
{
    /// <summary>
    /// Stage 0: creates the folders, physics layers, gray materials and the arena scene.
    /// Run it from Tools > Gun Battle Arena > Build Stage 0 Arena.
    /// Running it again rebuilds the arena scene and discards manual changes to it.
    /// </summary>
    public static class ProjectSetup
    {
        private const string Root = "Assets/_Project";
        private const string ScenePath = Root + "/Scenes/Arena.unity";

        private const string PlayerLayer = "Player";
        private const string EnvironmentLayer = "Environment";
        private const string CharacterLayer = "Character";

        // Arena size in metres (1 Unity unit = 1 m).
        private const float Width = 20f;
        private const float Length = 30f;
        private const float WallHeight = 2.5f;
        private const float WallThickness = 0.5f;

        [MenuItem("Tools/Gun Battle Arena/Build Stage 0 Arena")]
        private static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Exit Play mode before building the arena.");
                return;
            }

            // Lets the user save or cancel before the open scene is replaced.
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
                !EditorUtility.DisplayDialog("Rebuild arena?",
                    "Arena.unity already exists. Manual changes to it will be lost.",
                    "Rebuild", "Cancel"))
            {
                return;
            }

            if (GraphicsSettings.currentRenderPipeline == null)
            {
                Debug.LogError("No URP asset is active. Check Project Settings > Quality.");
                return;
            }

            CreateFolders();
            EnsureLayer(PlayerLayer);
            EnsureLayer(EnvironmentLayer);
            EnsureLayer(CharacterLayer);
            BuildScene();

            AssetDatabase.SaveAssets();
            Debug.Log("Stage 0 complete: " + ScenePath);
        }

        private static void CreateFolders()
        {
            string[] folders =
            {
                "Data", "Materials", "Prefabs", "Scenes", "Tests",
                "Scripts/Player", "Scripts/Weapons", "Scripts/Ballistics", "Scripts/Combat"
            };

            foreach (string folder in folders)
            {
                string current = "Assets";
                foreach (string part in ("_Project/" + folder).Split('/'))
                {
                    string next = current + "/" + part;
                    if (!AssetDatabase.IsValidFolder(next))
                    {
                        AssetDatabase.CreateFolder(current, part);
                    }

                    current = next;
                }
            }
        }

        private static void EnsureLayer(string layerName)
        {
            if (LayerMask.NameToLayer(layerName) >= 0)
            {
                return;
            }

            var tagManager = new SerializedObject(
                AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");

            // Slots below 6 are reserved by Unity.
            for (int i = 6; i < layers.arraySize; i++)
            {
                SerializedProperty slot = layers.GetArrayElementAtIndex(i);
                if (string.IsNullOrEmpty(slot.stringValue))
                {
                    slot.stringValue = layerName;
                    tagManager.ApplyModifiedProperties();
                    return;
                }
            }

            Debug.LogError("No free layer slot for " + layerName);
        }

        private static void BuildScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Material floor = GetMaterial("Floor", 0.35f);
            Material wall = GetMaterial("Wall", 0.5f);
            Material player = GetMaterial("Player", 0.8f);
            Material enemy = GetMaterial("Enemy", 0.15f);

            var arena = new GameObject("Arena").transform;

            // The floor's top face sits at y = 0.
            CreateBox("Floor", arena, new Vector3(0f, -0.1f, 0f), new Vector3(Width, 0.2f, Length), floor);

            float y = WallHeight / 2f;
            float x = (Width + WallThickness) / 2f;
            float z = (Length + WallThickness) / 2f;
            var sideSize = new Vector3(WallThickness, WallHeight, Length);
            var endSize = new Vector3(Width + 2f * WallThickness, WallHeight, WallThickness);

            CreateBox("Wall West", arena, new Vector3(-x, y, 0f), sideSize, wall);
            CreateBox("Wall East", arena, new Vector3(x, y, 0f), sideSize, wall);
            CreateBox("Wall South", arena, new Vector3(0f, y, -z), endSize, wall);
            CreateBox("Wall North", arena, new Vector3(0f, y, z), endSize, wall);
            CreateBox("Cover Left", arena, new Vector3(-4f, y, -2f), new Vector3(5f, WallHeight, 0.3f), wall);
            CreateBox("Cover Right", arena, new Vector3(4f, y, 3f), new Vector3(5f, WallHeight, 0.3f), wall);

            CreateCharacter("Player", new Vector3(0f, 1f, -10f), player, PlayerLayer);
            CreateCharacter("Enemy", new Vector3(0f, 1f, 10f), enemy, CharacterLayer);

            CreateCamera();
            CreateLight();

            EditorSceneManager.SaveScene(scene, ScenePath);

            // The arena is the only scene in the build, so the game starts in it.
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        internal static Material GetMaterial(string name, float gray)
        {
            string path = $"{Root}/Materials/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
            {
                return material;
            }

            material = new Material(GraphicsSettings.currentRenderPipeline.defaultShader);
            material.SetColor("_BaseColor", new Color(gray, gray, gray));
            material.SetFloat("_Smoothness", 0.1f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        internal static GameObject CreateBox(string name, Transform parent, Vector3 position, Vector3 size, Material material)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.layer = LayerMask.NameToLayer(EnvironmentLayer);
            box.isStatic = true;
            box.transform.SetParent(parent);
            box.transform.position = position;
            box.transform.localScale = size;
            box.GetComponent<Renderer>().sharedMaterial = material;
            return box;
        }

        internal static GameObject CreateCharacter(string name, Vector3 position, Material material, string layerName)
        {
            GameObject character = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            character.name = name;
            character.layer = LayerMask.NameToLayer(layerName);
            character.transform.position = position;
            character.GetComponent<Renderer>().sharedMaterial = material;
            return character;
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 55f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.transform.SetPositionAndRotation(
                new Vector3(0f, 28f, -16f), Quaternion.Euler(60f, 0f, 0f));
        }

        internal static void CreateLight()
        {
            var lightObject = new GameObject("Directional Light");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.Soft;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.4f, 0.4f, 0.4f);
        }
    }
}

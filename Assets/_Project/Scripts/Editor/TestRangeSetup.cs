using GunBattleArena.Ballistics;
using GunBattleArena.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GunBattleArena.EditorTools
{
    /// <summary>
    /// Stage 2: builds a scene with one firing lane per penetration case.
    /// Running it again rebuilds the scene and discards manual changes to it.
    /// </summary>
    public static class TestRangeSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/TestRange.unity";
        private const string Data = "Assets/_Project/Data/";

        private const float LaneSpacing = 2.5f;
        private const float MuzzleHeight = 1f;

        [MenuItem("Tools/Gun Battle Arena/Build Test Range")]
        private static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Exit Play mode before building the test range.");
                return;
            }

            if (LayerMask.NameToLayer("Environment") < 0 || LayerMask.NameToLayer("Character") < 0 ||
                AssetDatabase.LoadAssetAtPath<AmmoData>(Data + "Magnum44.asset") == null)
            {
                Debug.LogError("Run Build Stage 0 Arena and Create Ballistic Data first.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Load assets after creating the scene, which can unload unused ones.
            var ammo = AssetDatabase.LoadAssetAtPath<AmmoData>(Data + "Magnum44.asset");

            CreateLane(0, "Wood 5 cm", ammo);
            CreateWall(0, 5f, 0.05f, "Wood");

            CreateLane(1, "Wood 30 cm", ammo);
            CreateWall(1, 5f, 0.3f, "Wood");

            CreateLane(2, "Concrete 20 cm", ammo);
            CreateWall(2, 5f, 0.2f, "Concrete");

            CreateLane(3, "Steel 0.2 cm", ammo);
            CreateWall(3, 5f, 0.002f, "SheetSteel");

            CreateLane(4, "Wood 5 cm at 60 degrees", ammo);
            CreateWall(4, 5f, 0.05f, "Wood", 60f);

            CreateLane(5, "Two wood 5 cm", ammo);
            CreateWall(5, 4f, 0.05f, "Wood");
            CreateWall(5, 6f, 0.05f, "Wood");

            var camera = new GameObject("Main Camera") { tag = "MainCamera" };
            camera.AddComponent<Camera>().fieldOfView = 55f;
            camera.AddComponent<AudioListener>();
            camera.transform.SetPositionAndRotation(
                new Vector3(0f, 14f, -2f), Quaternion.Euler(65f, 0f, 0f));

            ProjectSetup.CreateLight();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("Test range ready. Press Play, then Space.");
        }

        private static float LaneX(int lane)
        {
            return (lane - 2.5f) * LaneSpacing;
        }

        private static void CreateLane(int lane, string label, AmmoData ammo)
        {
            var gun = new GameObject("Gun " + label) { layer = LayerMask.NameToLayer("Player") };
            gun.transform.position = new Vector3(LaneX(lane), MuzzleHeight, 0f);

            var visualizer = new SerializedObject(gun.AddComponent<ShotVisualizer>());
            SetReference(visualizer, "pathMaterial", UnlitMaterial("ShotPath", Color.yellow));
            SetReference(visualizer, "entryMaterial", UnlitMaterial("ShotEntry", Color.white));
            SetReference(visualizer, "exitMaterial", UnlitMaterial("ShotExit", Color.cyan));
            SetReference(visualizer, "stopMaterial", UnlitMaterial("ShotStop", Color.red));
            visualizer.ApplyModifiedPropertiesWithoutUndo();

            var testGun = new SerializedObject(gun.AddComponent<TestGun>());
            SetReference(testGun, "ammo", ammo);
            testGun.FindProperty("hitMask").intValue =
                LayerMask.GetMask("Default", "Environment", "Character");
            testGun.ApplyModifiedPropertiesWithoutUndo();

            // The target behind the wall shows how much energy gets through.
            GameObject target = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            target.name = "Target " + label;
            target.layer = LayerMask.NameToLayer("Character");
            target.transform.position = new Vector3(LaneX(lane), 1f, 9f);
            target.GetComponent<Renderer>().sharedMaterial = ProjectSetup.GetMaterial("Enemy", 0.15f);
        }

        private static void CreateWall(int lane, float z, float thickness, string material, float angle = 0f)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = $"{material} wall (lane {lane + 1})";
            wall.layer = LayerMask.NameToLayer("Environment");
            wall.transform.position = new Vector3(LaneX(lane), 1f, z);
            wall.transform.rotation = Quaternion.Euler(0f, angle, 0f);
            wall.transform.localScale = new Vector3(1.5f, 2f, thickness);
            wall.GetComponent<Renderer>().sharedMaterial = ProjectSetup.GetMaterial("Wall", 0.5f);

            var surface = new SerializedObject(wall.AddComponent<BallisticSurface>());
            SetReference(surface, "material",
                AssetDatabase.LoadAssetAtPath<BallisticMaterialData>($"{Data}{material}.asset"));
            surface.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetReference(SerializedObject target, string field, Object value)
        {
            target.FindProperty(field).objectReferenceValue = value;
        }

        internal static Material UnlitMaterial(string name, Color color)
        {
            string path = $"Assets/_Project/Materials/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                material.SetColor("_BaseColor", color);
                AssetDatabase.CreateAsset(material, path);
            }

            return material;
        }
    }
}

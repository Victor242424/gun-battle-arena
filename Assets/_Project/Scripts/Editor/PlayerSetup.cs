using GunBattleArena.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace GunBattleArena.EditorTools
{
    /// <summary>Stage 3: makes the Player in the arena scene controllable. Safe to run again.</summary>
    public static class PlayerSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Arena.unity";

        [MenuItem("Tools/Gun Battle Arena/Set Up Player")]
        private static void SetUp()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Exit Play mode before setting up the player.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            var scene = EditorSceneManager.OpenScene(ScenePath);
            GameObject player = GameObject.Find("Player");
            Camera camera = Camera.main;
            if (player == null || camera == null)
            {
                Debug.LogError("Arena.unity needs objects named Player and Main Camera.");
                return;
            }

            Configure(player, camera);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("Player ready. Press Play: WASD to move, mouse to aim.");
        }

        /// <summary>Adds movement, aiming and input to a character.</summary>
        internal static void Configure(GameObject player, Camera camera)
        {
            // CharacterController is its own capsule collider.
            if (player.TryGetComponent(out CapsuleCollider capsule))
            {
                Object.DestroyImmediate(capsule);
            }

            var controller = GetOrAdd<CharacterController>(player);
            controller.height = 2f;
            controller.radius = 0.5f;

            var line = GetOrAdd<LineRenderer>(player);
            line.sharedMaterial = TestRangeSetup.UnlitMaterial("AimLine", new Color(0.9f, 0.9f, 0.9f));
            line.widthMultiplier = 0.03f;
            line.shadowCastingMode = ShadowCastingMode.Off;

            GetOrAdd<PlayerMovement>(player);

            var aim = new SerializedObject(GetOrAdd<PlayerAim>(player));
            aim.FindProperty("obstacleMask").intValue =
                LayerMask.GetMask("Default", "Environment", "Character");
            aim.ApplyModifiedPropertiesWithoutUndo();

            var input = new SerializedObject(GetOrAdd<PlayerController>(player));
            input.FindProperty("aimCamera").objectReferenceValue = camera;
            input.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T GetOrAdd<T>(GameObject target) where T : Component
        {
            return target.TryGetComponent(out T existing) ? existing : target.AddComponent<T>();
        }
    }
}

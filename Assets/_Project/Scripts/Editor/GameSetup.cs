using GunBattleArena.Combat;
using GunBattleArena.Game;
using GunBattleArena.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GunBattleArena.EditorTools
{
    /// <summary>Stage 6: adds restart and match controls and sets the build's scene. Safe to run again.</summary>
    public static class GameSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Arena.unity";

        [MenuItem("Tools/Gun Battle Arena/Finish Arena")]
        private static void SetUp()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Exit Play mode before finishing the arena.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            var scene = EditorSceneManager.OpenScene(ScenePath);
            GameObject player = GameObject.Find("Player");
            GameObject enemy = GameObject.Find("Enemy");
            if (player == null || enemy == null ||
                !player.TryGetComponent(out ShotVisualizer view) ||
                !enemy.TryGetComponent(out Health health))
            {
                Debug.LogError("Run Set Up Weapon and Set Up Enemy first.");
                return;
            }

            GameObject game = GameObject.Find("Game");
            if (game == null)
            {
                game = new GameObject("Game");
            }

            if (!game.TryGetComponent(out GameSession session))
            {
                session = game.AddComponent<GameSession>();
            }

            var serialized = new SerializedObject(session);
            serialized.FindProperty("enemy").objectReferenceValue = health;
            serialized.FindProperty("ballisticsView").objectReferenceValue = view;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            // The game starts clean; F1 turns the debug view on.
            view.enabled = false;
            EditorUtility.SetDirty(view);

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("Arena finished. F1 ballistics view, F5 restart, Esc quit.");
        }
    }
}

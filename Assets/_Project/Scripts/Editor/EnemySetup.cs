using GunBattleArena.Combat;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GunBattleArena.EditorTools
{
    /// <summary>Stage 5: gives the enemy in the arena health and hit feedback. Safe to run again.</summary>
    public static class EnemySetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Arena.unity";

        [MenuItem("Tools/Gun Battle Arena/Set Up Enemy")]
        private static void SetUp()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Exit Play mode before setting up the enemy.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            var scene = EditorSceneManager.OpenScene(ScenePath);
            GameObject enemy = GameObject.Find("Enemy");
            if (enemy == null)
            {
                Debug.LogError("Arena.unity needs an object named Enemy.");
                return;
            }

            if (!enemy.TryGetComponent(out Health _))
            {
                enemy.AddComponent<Health>();
            }

            if (!enemy.TryGetComponent(out CombatFeedback _))
            {
                enemy.AddComponent<CombatFeedback>();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Enemy ready. It has 100 health.");
        }
    }
}

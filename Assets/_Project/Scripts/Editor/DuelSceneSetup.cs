using System.Collections.Generic;
using GunBattleArena.Combat;
using GunBattleArena.Duel;
using GunBattleArena.Game;
using GunBattleArena.Player;
using GunBattleArena.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GunBattleArena.EditorTools
{
    /// <summary>
    /// Duel stages D1 to D4: builds the 40 x 26 m duel scene. Each half is the other rotated 180
    /// degrees. Running it again rebuilds the scene and discards manual changes to it.
    /// </summary>
    public static class DuelSceneSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Duel.unity";

        private const float Width = 40f;
        private const float Length = 26f;
        private const float BoundaryThickness = 0.5f;
        private const float MoveSpeed = 16f;

        // All cover is taller than the gun, which is 1.3 m above the floor.
        private const float ConcreteHeight = 2.2f;
        private const float WoodHeight = 2f;
        private const float CarHeight = 1.6f;
        private const float BarrelHeight = 1.5f;
        private const float BarrelDiameter = 0.8f;

        [MenuItem("Tools/Gun Battle Arena/Build Duel Scene")]
        private static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Exit Play mode before building the duel scene.");
                return;
            }

            if (LayerMask.NameToLayer("Environment") < 0 || LayerMask.NameToLayer("Character") < 0)
            {
                Debug.LogError("Run Build Stage 0 Arena first.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
                !EditorUtility.DisplayDialog("Rebuild duel scene?",
                    "Duel.unity already exists. Manual changes to it will be lost.",
                    "Rebuild", "Cancel"))
            {
                return;
            }

            BallisticDataSetup.CreateCoverMaterials();

            // Saved before the new scene, which can unload assets and lose unsaved values.
            AssetDatabase.SaveAssets();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Transform arena = new GameObject("Arena").transform;
            BuildBoundary(arena);
            BuildCover(arena);
            arena.gameObject.AddComponent<DuelNavMesh>();
            Camera camera = BuildCamera();
            ProjectSetup.CreateLight();

            if (!BuildCharacters(camera))
            {
                return;
            }

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuild();
            AssetDatabase.SaveAssets();
            Debug.Log("Duel scene ready: " + ScenePath);
        }

        private static void BuildBoundary(Transform arena)
        {
            Material floor = ProjectSetup.GetMaterial("Floor", 0.35f);
            ProjectSetup.CreateBox("Floor", arena, new Vector3(0f, -0.1f, 0f),
                new Vector3(Width, 0.2f, Length), floor);

            float x = (Width + BoundaryThickness) / 2f;
            float z = (Length + BoundaryThickness) / 2f;
            float endWidth = Width + 2f * BoundaryThickness;

            Concrete("Wall West", arena, -x, 0f, BoundaryThickness, Length);
            Concrete("Wall East", arena, x, 0f, BoundaryThickness, Length);
            Concrete("Wall South", arena, 0f, -z, endWidth, BoundaryThickness);
            Concrete("Wall North", arena, 0f, z, endWidth, BoundaryThickness);
        }

        private static void BuildCover(Transform arena)
        {
            Concrete("Concrete Centre", arena, 0f, 0f, 1f, 5f);

            // The second loop builds the other team's half.
            foreach (float side in new[] { 1f, -1f })
            {
                Concrete("Concrete Flank", arena, -10f * side, 6f * side, 5f, 0.6f);

                Wood("Wood Spawn", arena, -14f * side, 0f, 0.3f, 3f);
                Wood("Wood Mid", arena, -6f * side, -4f * side, 4f, 0.3f);
                Wood("Wood Lane", arena, 0f, 9f * side, 3f, 0.3f);

                Barrel(arena, -10f * side, -8f * side);
                Barrel(arena, -9f * side, -8f * side);
                Barrel(arena, -3f * side, 2f * side);

                // A wreck is two boxes side by side: the engine stops bullets, the cabin
                // only weakens them.
                Cover("Car Engine", arena, -5.4f * side, 8f * side, new Vector3(1.7f, CarHeight, 1.8f),
                    "SheetSteel", ProjectSetup.GetMaterial("CarEngine", 0.22f));
                Cover("Car Cabin", arena, -3.15f * side, 8f * side, new Vector3(2.8f, CarHeight, 1.8f),
                    "CarBody", ProjectSetup.GetMaterial("CarCabin", 0.72f));
            }
        }

        private static void Concrete(string name, Transform parent, float x, float z,
            float sizeX, float sizeZ)
        {
            Cover(name, parent, x, z, new Vector3(sizeX, ConcreteHeight, sizeZ),
                "Concrete", ProjectSetup.GetMaterial("Wall", 0.5f));
        }

        private static void Wood(string name, Transform parent, float x, float z,
            float sizeX, float sizeZ)
        {
            // The collider thickness is the ballistic thickness, so the panels stay at 0.1 m.
            float thinX = sizeX < sizeZ ? 0.1f : sizeX;
            float thinZ = sizeZ < sizeX ? 0.1f : sizeZ;
            Cover(name, parent, x, z, new Vector3(thinX, WoodHeight, thinZ),
                "Wood", ProjectSetup.GetMaterial("WoodWall", 0.65f));
        }

        private static void Cover(string name, Transform parent, float x, float z, Vector3 size,
            string ballisticMaterial, Material look)
        {
            GameObject box = ProjectSetup.CreateBox(name, parent,
                new Vector3(x, size.y / 2f, z), size, look);
            WeaponSetup.ApplySurface(box, ballisticMaterial);
        }

        private static void Barrel(Transform parent, float x, float z)
        {
            GameObject barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            barrel.name = "Barrel";
            barrel.layer = LayerMask.NameToLayer("Environment");
            barrel.isStatic = true;
            barrel.transform.SetParent(parent);
            barrel.transform.position = new Vector3(x, BarrelHeight / 2f, z);

            // A Unity cylinder is 2 units tall, so scale.y is half the height.
            barrel.transform.localScale =
                new Vector3(BarrelDiameter, BarrelHeight / 2f, BarrelDiameter);
            barrel.GetComponent<Renderer>().sharedMaterial = ProjectSetup.GetMaterial("Barrel", 0.3f);

            // The primitive comes with a rounded capsule collider, which has the wrong shape.
            Object.DestroyImmediate(barrel.GetComponent<Collider>());
            var collider = barrel.AddComponent<MeshCollider>();
            collider.sharedMesh = barrel.GetComponent<MeshFilter>().sharedMesh;
            collider.convex = true;

            WeaponSetup.ApplySurface(barrel, "SteelDrum");
        }

        private static Camera BuildCamera()
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 55f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            cameraObject.AddComponent<AudioListener>();

            // High and far enough to show the whole map on a 16:10 or 16:9 screen.
            cameraObject.transform.SetPositionAndRotation(
                new Vector3(0f, 28f, -16f), Quaternion.Euler(60f, 0f, 0f));
            return camera;
        }

        private static bool BuildCharacters(Camera camera)
        {
            GameObject player = ProjectSetup.CreateCharacter("Player", new Vector3(-17f, 1f, 0f),
                ProjectSetup.GetMaterial("Player", 0.8f), "Player");
            player.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

            GameObject enemy = ProjectSetup.CreateCharacter("Enemy", new Vector3(17f, 1f, 0f),
                ProjectSetup.GetMaterial("Enemy", 0.15f), "Character");
            enemy.transform.rotation = Quaternion.Euler(0f, -90f, 0f);

            PlayerSetup.Configure(player, camera);
            if (!WeaponSetup.Configure(player) || !WeaponSetup.Configure(enemy))
            {
                Debug.LogError("The duel scene was not saved.");
                return false;
            }

            // The ammunition counter is for the player only.
            Object.DestroyImmediate(enemy.GetComponent<AmmoHud>());

            // Both fighters walk the same way, at the same speed.
            Object.DestroyImmediate(enemy.GetComponent<CapsuleCollider>());
            var enemyController = enemy.AddComponent<CharacterController>();
            enemyController.height = 2f;
            enemyController.radius = 0.5f;
            enemy.AddComponent<PlayerMovement>();
            SetSpeed(player);
            SetSpeed(enemy);

            ShotVisualizer view = player.GetComponent<ShotVisualizer>();
            view.enabled = false;
            enemy.GetComponent<ShotVisualizer>().enabled = false;

            // A stand-in until the AI can shoot: it shoots at the player when switched on with F2.
            var shooter = enemy.AddComponent<PracticeShooter>();
            var shooterData = new SerializedObject(shooter);
            shooterData.FindProperty("target").objectReferenceValue = player.transform;
            shooterData.ApplyModifiedPropertiesWithoutUndo();

            var brain = enemy.AddComponent<EnemyBrain>();
            var brainData = new SerializedObject(brain);
            brainData.FindProperty("target").objectReferenceValue = player.transform;
            brainData.FindProperty("sightBlockers").intValue = LayerMask.GetMask("Environment");
            brainData.ApplyModifiedPropertiesWithoutUndo();

            Fighter playerFighter = AddFighter(player,
                player.GetComponent<PlayerController>(),
                player.GetComponent<PlayerMovement>(),
                player.GetComponent<PlayerAim>());
            Fighter enemyFighter = AddFighter(enemy, shooter, brain,
                enemy.GetComponent<PlayerMovement>());

            var game = new GameObject("Game");

            // GameSession keeps F1, F5 and Esc. DuelMatch owns rounds and score.
            var session = new SerializedObject(game.AddComponent<GameSession>());
            session.FindProperty("ballisticsView").objectReferenceValue = view;
            session.ApplyModifiedPropertiesWithoutUndo();

            var match = new SerializedObject(game.AddComponent<DuelMatch>());
            match.FindProperty("player").objectReferenceValue = playerFighter;
            match.FindProperty("enemy").objectReferenceValue = enemyFighter;
            match.FindProperty("practiceShooter").objectReferenceValue = shooter;
            match.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        private static void SetSpeed(GameObject character)
        {
            var movement = new SerializedObject(character.GetComponent<PlayerMovement>());
            movement.FindProperty("speed").floatValue = MoveSpeed;
            movement.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <param name="controls">What stops working while the character is dead.</param>
        private static Fighter AddFighter(GameObject character, params Behaviour[] controls)
        {
            // Added after the player setup, which swaps the collider these components need.
            character.AddComponent<Health>();
            character.AddComponent<CombatFeedback>();
            var fighter = character.AddComponent<Fighter>();

            var data = new SerializedObject(fighter);
            SerializedProperty list = data.FindProperty("controls");
            list.arraySize = controls.Length;
            for (int i = 0; i < controls.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = controls[i];
            }

            data.ApplyModifiedPropertiesWithoutUndo();

            // Duel bullets can hit both characters.
            var weapon = new SerializedObject(character.GetComponent<Weapon>());
            weapon.FindProperty("hitMask").intValue =
                LayerMask.GetMask("Default", "Environment", "Character", "Player");
            weapon.FindProperty("physicalBullet").boolValue = true;
            weapon.FindProperty("streakMaterial").objectReferenceValue =
                TestRangeSetup.UnlitMaterial("ShotPath", Color.yellow);
            weapon.ApplyModifiedPropertiesWithoutUndo();
            return fighter;
        }

        // F5 reloads a scene by its build index, so the duel scene has to be in the list.
        private static void AddToBuild()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!scenes.Exists(scene => scene.path == ScenePath))
            {
                scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }
        }
    }
}

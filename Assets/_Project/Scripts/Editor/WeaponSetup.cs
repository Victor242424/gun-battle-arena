using GunBattleArena.Ballistics;
using GunBattleArena.Player;
using GunBattleArena.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace GunBattleArena.EditorTools
{
    /// <summary>
    /// Stage 4: gives the player a revolver and the arena walls their ballistic materials.
    /// Safe to run again.
    /// </summary>
    public static class WeaponSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Arena.unity";
        private const string Data = "Assets/_Project/Data/";

        [MenuItem("Tools/Gun Battle Arena/Set Up Weapon")]
        private static void SetUp()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Exit Play mode before setting up the weapon.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            var scene = EditorSceneManager.OpenScene(ScenePath);
            GameObject player = GameObject.Find("Player");
            if (player == null || !player.TryGetComponent(out PlayerController _))
            {
                Debug.LogError("Run Set Up Player first.");
                return;
            }

            if (!Configure(player))
            {
                return;
            }

            SetSurface("Wall West", "Concrete");
            SetSurface("Wall East", "Concrete");
            SetSurface("Wall South", "Concrete");
            SetSurface("Wall North", "Concrete");
            SetSurface("Cover Right", "Concrete");
            MakeWoodCover("Cover Left");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("Weapon ready. Press Play: left click to fire, R to reload.");
        }

        /// <summary>Gives a character a revolver, shot effects and the ammo display.</summary>
        /// <returns>False if the data assets are missing.</returns>
        internal static bool Configure(GameObject player)
        {
            WeaponData revolver = GetRevolverData();
            if (revolver == null)
            {
                return false;
            }

            Transform muzzleFlash = BuildRevolver(player.transform);
            LineRenderer tracerLine = BuildTracer(player.transform);

            var weapon = new SerializedObject(GetOrAdd<Weapon>(player));
            weapon.FindProperty("data").objectReferenceValue = revolver;
            weapon.FindProperty("hitMask").intValue =
                LayerMask.GetMask("Default", "Environment", "Character");
            weapon.ApplyModifiedPropertiesWithoutUndo();

            var debugView = GetOrAdd<ShotVisualizer>(player);
            var view = new SerializedObject(debugView);
            SetReference(view, "pathMaterial", Unlit("ShotPath", Color.yellow));
            SetReference(view, "entryMaterial", Unlit("ShotEntry", Color.white));
            SetReference(view, "exitMaterial", Unlit("ShotExit", Color.cyan));
            SetReference(view, "stopMaterial", Unlit("ShotStop", Color.red));
            view.ApplyModifiedPropertiesWithoutUndo();

            var effects = new SerializedObject(GetOrAdd<ShotEffects>(player));
            SetReference(effects, "tracerLine", tracerLine);
            SetReference(effects, "muzzleFlash", muzzleFlash.gameObject);
            SetReference(effects, "debugView", debugView);
            effects.ApplyModifiedPropertiesWithoutUndo();

            GetOrAdd<AmmoHud>(player);
            return true;
        }

        private static WeaponData GetRevolverData()
        {
            const string path = Data + "Revolver.asset";
            var weapon = AssetDatabase.LoadAssetAtPath<WeaponData>(path);
            if (weapon != null)
            {
                return weapon;
            }

            var ammo = AssetDatabase.LoadAssetAtPath<AmmoData>(Data + "Magnum44.asset");
            if (ammo == null)
            {
                Debug.LogError("Run Create Ballistic Data first.");
                return null;
            }

            weapon = ScriptableObject.CreateInstance<WeaponData>();
            AssetDatabase.CreateAsset(weapon, path);
            var serialized = new SerializedObject(weapon);
            SetReference(serialized, "ammo", ammo);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return weapon;
        }

        private static void SetSurface(string wallName, string material)
        {
            GameObject wall = GameObject.Find(wallName);
            if (wall == null)
            {
                Debug.LogWarning("No object named " + wallName);
                return;
            }

            ApplySurface(wall, material);
        }

        internal static void ApplySurface(GameObject target, string material)
        {
            var surface = new SerializedObject(GetOrAdd<BallisticSurface>(target));
            SetReference(surface, "material",
                AssetDatabase.LoadAssetAtPath<BallisticMaterialData>($"{Data}{material}.asset"));
            surface.ApplyModifiedPropertiesWithoutUndo();
        }

        // A thin wooden wall, in a lighter gray so it can be told apart from concrete.
        private static void MakeWoodCover(string wallName)
        {
            SetSurface(wallName, "Wood");

            GameObject wall = GameObject.Find(wallName);
            if (wall == null)
            {
                return;
            }

            Vector3 scale = wall.transform.localScale;
            wall.transform.localScale = new Vector3(scale.x, scale.y, 0.1f);
            wall.GetComponent<Renderer>().sharedMaterial = ProjectSetup.GetMaterial("WoodWall", 0.65f);
        }

        /// <returns>The muzzle flash object.</returns>
        private static Transform BuildRevolver(Transform player)
        {
            DestroyChild(player, "Revolver");

            var root = new GameObject("Revolver").transform;
            root.SetParent(player, false);
            root.localPosition = new Vector3(0f, 0.3f, 0.6f);

            Material metal = ProjectSetup.GetMaterial("Revolver", 0.25f);
            Quaternion alongZ = Quaternion.Euler(90f, 0f, 0f);

            // A Unity cylinder is 2 units tall, so scale.y is half its length.
            AddPart(root, "Barrel", PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.15f), alongZ,
                new Vector3(0.1f, 0.2f, 0.1f), metal);
            AddPart(root, "Drum", PrimitiveType.Cylinder, new Vector3(0f, -0.02f, -0.08f), alongZ,
                new Vector3(0.2f, 0.09f, 0.2f), metal);
            AddPart(root, "Grip", PrimitiveType.Cube, new Vector3(0f, -0.18f, -0.18f),
                Quaternion.Euler(20f, 0f, 0f), new Vector3(0.09f, 0.25f, 0.12f), metal);

            return AddPart(root, "Muzzle Flash", PrimitiveType.Sphere, new Vector3(0f, 0f, 0.42f),
                Quaternion.identity, Vector3.one * 0.25f, Unlit("ShotPath", Color.yellow));
        }

        private static Transform AddPart(Transform parent, string name, PrimitiveType type,
            Vector3 position, Quaternion rotation, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.layer = parent.parent.gameObject.layer;

            // The gun is only visual: it must not block movement or bullets.
            Object.DestroyImmediate(part.GetComponent<Collider>());

            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localRotation = rotation;
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().sharedMaterial = material;
            return part.transform;
        }

        private static LineRenderer BuildTracer(Transform player)
        {
            DestroyChild(player, "Tracer");

            var tracer = new GameObject("Tracer");
            tracer.transform.SetParent(player, false);

            var line = tracer.AddComponent<LineRenderer>();
            line.sharedMaterial = Unlit("ShotPath", Color.yellow);
            line.widthMultiplier = 0.08f;
            line.positionCount = 2;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.enabled = false;
            return line;
        }

        private static void DestroyChild(Transform parent, string name)
        {
            Transform child = parent.Find(name);
            if (child != null)
            {
                Object.DestroyImmediate(child.gameObject);
            }
        }

        private static Material Unlit(string name, Color color)
        {
            return TestRangeSetup.UnlitMaterial(name, color);
        }

        private static void SetReference(SerializedObject target, string field, Object value)
        {
            target.FindProperty(field).objectReferenceValue = value;
        }

        private static T GetOrAdd<T>(GameObject target) where T : Component
        {
            return target.TryGetComponent(out T existing) ? existing : target.AddComponent<T>();
        }
    }
}

using GunBattleArena.Ballistics;
using UnityEditor;
using UnityEngine;

namespace GunBattleArena.EditorTools
{
    /// <summary>Creates the starting data assets. Existing assets are never overwritten.</summary>
    public static class BallisticDataSetup
    {
        private const string Folder = "Assets/_Project/Data";

        [MenuItem("Tools/Gun Battle Arena/Create Ballistic Data")]
        private static void Create()
        {
            CreateMaterial("Wood", 40f, 60f);
            CreateMaterial("Concrete", 300f, 250f);
            CreateMaterial("SheetSteel", 150f, 2500f);
            CreateCoverMaterials();

            // The AmmoData field defaults are the .44 Magnum values.
            CreateIfMissing<AmmoData>("Magnum44");

            AssetDatabase.SaveAssets();
            Debug.Log("Ballistic data is in " + Folder);
        }

        /// <summary>
        /// Hollow objects, tuned for gameplay: the cost covers both metal skins and the low
        /// per-centimetre value stands for the mostly empty space between them.
        /// </summary>
        internal static void CreateCoverMaterials()
        {
            CreateMaterial("SteelDrum", 400f, 6f);
            CreateMaterial("CarBody", 300f, 4f);
        }

        private static void CreateMaterial(string name, float surfaceCost, float resistancePerCm)
        {
            var asset = CreateIfMissing<BallisticMaterialData>(name);
            if (asset == null)
            {
                return;
            }

            var serialized = new SerializedObject(asset);
            serialized.FindProperty("surfaceCost").floatValue = surfaceCost;
            serialized.FindProperty("resistancePerCm").floatValue = resistancePerCm;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <returns>The new asset, or null if one already exists.</returns>
        private static T CreateIfMissing<T>(string name) where T : ScriptableObject
        {
            string path = $"{Folder}/{name}.asset";
            if (AssetDatabase.LoadAssetAtPath<T>(path) != null)
            {
                return null;
            }

            var asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}

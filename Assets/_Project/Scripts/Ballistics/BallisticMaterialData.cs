using UnityEngine;

namespace GunBattleArena.Ballistics
{
    /// <summary>
    /// How a physical material resists bullets. Unrelated to the visual Material asset.
    /// Values are gameplay approximations, not measured data.
    /// </summary>
    [CreateAssetMenu(menuName = "Gun Battle Arena/Ballistic Material", fileName = "BallisticMaterial")]
    public sealed class BallisticMaterialData : ScriptableObject
    {
        [SerializeField, Min(0f), Tooltip("Energy spent breaking the surface, in joules.")]
        private float surfaceCost = 40f;

        [SerializeField, Min(0.01f), Tooltip("Energy spent per centimetre travelled, in joules.")]
        private float resistancePerCm = 60f;

        public float SurfaceCost => surfaceCost;
        public float ResistancePerCm => resistancePerCm;
    }
}

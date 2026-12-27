using UnityEngine;

namespace GunBattleArena.Ballistics
{
    /// <summary>
    /// Gives a collider its ballistic material. Use it on Box, Sphere, Capsule or convex
    /// Mesh colliders only, on the same GameObject as the collider.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BallisticSurface : MonoBehaviour
    {
        [SerializeField] private BallisticMaterialData material;

        public BallisticMaterialData Material => material;
    }
}

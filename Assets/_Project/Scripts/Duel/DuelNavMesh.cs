using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace GunBattleArena.Duel
{
    /// <summary>
    /// Builds the walkable area from the arena's colliders when the scene starts, so there is
    /// nothing to bake by hand. All arena pieces are axis-aligned, so a box per collider is
    /// enough. Put it on the object that holds the floor and the cover.
    /// </summary>
    public sealed class DuelNavMesh : MonoBehaviour
    {
        // Built-in NavMesh area indices.
        private const int Walkable = 0;
        private const int NotWalkable = 1;

        [SerializeField, Min(0.1f), Tooltip("Clearance the enemy keeps from cover, in metres.")]
        private float agentRadius = 0.6f;

        private NavMeshDataInstance instance;

        private void Awake()
        {
            var sources = new List<NavMeshBuildSource>();
            var bounds = new Bounds(transform.position, Vector3.zero);

            foreach (Collider piece in GetComponentsInChildren<Collider>())
            {
                Bounds box = piece.bounds;
                bounds.Encapsulate(box);
                sources.Add(new NavMeshBuildSource
                {
                    shape = NavMeshBuildSourceShape.Box,
                    size = box.size,
                    transform = Matrix4x4.Translate(box.center),

                    // Only the floor's top is at ground level.
                    area = box.max.y > 0.1f ? NotWalkable : Walkable
                });
            }

            bounds.Expand(2f);

            NavMeshBuildSettings settings = NavMesh.GetSettingsByID(0);
            settings.agentRadius = agentRadius;
            settings.agentHeight = 2f;

            NavMeshData data = NavMeshBuilder.BuildNavMeshData(
                settings, sources, bounds, Vector3.zero, Quaternion.identity);
            instance = NavMesh.AddNavMeshData(data);
        }

        private void OnDestroy()
        {
            instance.Remove();
        }
    }
}

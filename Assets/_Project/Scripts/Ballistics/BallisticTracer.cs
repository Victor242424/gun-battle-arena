using System;
using System.Collections.Generic;
using UnityEngine;

namespace GunBattleArena.Ballistics
{
    /// <summary>
    /// Moves a bullet along one straight segment and applies penetration to everything in
    /// the way. A hitscan passes one long segment; a physical bullet can pass one per step.
    /// </summary>
    public sealed class BallisticTracer
    {
        private const int MaxHits = 32;
        private const float Margin = 0.1f;

        // The cast looks this far past the end. Without it, an object that begins exactly
        // where one segment ends could be missed by both that segment and the next.
        private const float SeamMargin = 0.01f;

        private readonly RaycastHit[] hits = new RaycastHit[MaxHits];
        private readonly float[] distances = new float[MaxHits];

        /// <param name="impacts">New impacts are added to this list.</param>
        public void TraceSegment(Bullet bullet, Vector3 end, int layerMask, List<Impact> impacts)
        {
            Vector3 origin = bullet.Position;
            Vector3 offset = end - origin;
            float length = offset.magnitude;
            if (!bullet.IsAlive || length <= 0f)
            {
                return;
            }

            Vector3 direction = offset / length;
            int count = CollectHits(origin, direction, length, layerMask, out float reach);

            // How far along the ray material has already been paid for, so overlaps count once.
            float coveredUntil = 0f;

            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = hits[i];
                float energyIn = bullet.Energy;

                if (!hit.collider.TryGetComponent(out BallisticSurface surface) || surface.Material == null)
                {
                    // No ballistic material (for now, this includes characters): the bullet stops.
                    impacts.Add(new Impact(hit.collider, hit.point, hit.point, energyIn, 0f, false));
                    Stop(bullet, hit.point);
                    return;
                }

                float exit = FindExit(hit, direction);
                float start = Mathf.Max(hit.distance, coveredUntil);
                PenetrationResult result = PenetrationModel.Resolve(
                    energyIn,
                    Mathf.Max(0f, exit - start),
                    surface.Material.SurfaceCost,
                    surface.Material.ResistancePerCm,
                    bullet.PenetrationFactor);

                Vector3 endPoint = origin + direction * (result.Penetrated ? exit : start + result.Depth);
                impacts.Add(new Impact(hit.collider, hit.point, endPoint,
                    energyIn, result.RemainingEnergy, result.Penetrated));

                if (!result.Penetrated)
                {
                    Stop(bullet, endPoint);
                    return;
                }

                bullet.SetEnergy(result.RemainingEnergy);
                coveredUntil = Mathf.Max(coveredUntil, exit);
            }

            bullet.Position = origin + direction * reach;
        }

        private static void Stop(Bullet bullet, Vector3 point)
        {
            bullet.Position = point;
            bullet.SetEnergy(0f);
        }

        /// <summary>
        /// Fills the buffer with entry hits, sorted by distance. If an object runs past the end
        /// of the segment, the cast is extended so that anything overlapping it is found too.
        /// </summary>
        private int CollectHits(Vector3 origin, Vector3 direction, float length, int layerMask,
            out float reach)
        {
            int count;
            reach = length;

            do
            {
                length = reach;
                count = Physics.RaycastNonAlloc(origin, direction, hits, length + SeamMargin, layerMask,
                    QueryTriggerInteraction.Ignore);

                for (int i = 0; i < count; i++)
                {
                    distances[i] = hits[i].distance;
                    reach = Mathf.Max(reach, FindExit(hits[i], direction));
                }
            }
            while (reach > length + 0.001f && count < MaxHits);

            if (count == MaxHits)
            {
                Debug.LogWarning("Ballistic hit buffer is full; the closest hits may be missing.");
            }

            Array.Sort(distances, hits, 0, count);
            return count;
        }

        /// <summary>Distance from the ray origin to where the ray leaves the hit collider.</summary>
        private static float FindExit(RaycastHit hit, Vector3 direction)
        {
            // Start beyond the object and cast back against this collider only.
            float back = hit.collider.bounds.size.magnitude + Margin;
            var ray = new Ray(hit.point + direction * back, -direction);

            return hit.collider.Raycast(ray, out RaycastHit exit, back)
                ? hit.distance + back - exit.distance
                : hit.distance;
        }
    }
}

using System;
using System.Collections.Generic;
using GunBattleArena.Ballistics;
using GunBattleArena.Combat;
using UnityEngine;

namespace GunBattleArena.Weapons
{
    /// <summary>
    /// A bullet carried by a Rigidbody. It has no collider: each physics step it traces the
    /// line it has just covered, so thin walls cannot be skipped and penetration uses the
    /// same code as an instant shot.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(LineRenderer))]
    public sealed class ProjectileBullet : MonoBehaviour
    {
        private const float StreakWidth = 0.08f;

        // Seconds the last streak stays on screen after the bullet is done.
        private const float StreakLinger = 0.05f;

        private readonly BallisticTracer tracer = new BallisticTracer();
        private readonly List<Impact> stepImpacts = new List<Impact>();
        private readonly List<Impact> allImpacts = new List<Impact>();

        private Rigidbody body;
        private LineRenderer streak;
        private Bullet bullet;
        private AmmoData ammo;
        private Vector3 origin;
        private int hitMask;
        private float rangeLeft;
        private Action<Vector3, Vector3, IReadOnlyList<Impact>> finished;

        /// <param name="finished">Called once, with origin, end point and every impact.</param>
        public static void Launch(Vector3 origin, Vector3 velocity, AmmoData ammo, int hitMask,
            float range, Material streakMaterial,
            Action<Vector3, Vector3, IReadOnlyList<Impact>> finished)
        {
            var bulletObject = new GameObject("Bullet");
            bulletObject.transform.position = origin;
            var projectile = bulletObject.AddComponent<ProjectileBullet>();

            projectile.origin = origin;
            projectile.ammo = ammo;
            projectile.hitMask = hitMask;
            projectile.rangeLeft = range;
            projectile.finished = finished;
            projectile.bullet = new Bullet(origin, velocity, ammo.MassKg, ammo.PenetrationFactor);

            projectile.streak.sharedMaterial = streakMaterial;
            projectile.body.position = origin;
            projectile.body.linearVelocity = velocity;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.useGravity = false;
            body.linearDamping = 0f;
            body.freezeRotation = true;

            streak = GetComponent<LineRenderer>();
            streak.positionCount = 2;
            streak.widthMultiplier = StreakWidth;
            streak.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            streak.enabled = false;
        }

        private void FixedUpdate()
        {
            Vector3 start = bullet.Position;

            // Where physics has carried the body since the last step.
            Vector3 step = body.position - start;
            if (step.sqrMagnitude < 0.0001f)
            {
                return;
            }

            stepImpacts.Clear();
            tracer.TraceSegment(bullet, start + Vector3.ClampMagnitude(step, rangeLeft), hitMask,
                stepImpacts);
            HitDamage.Apply(stepImpacts, ammo);
            allImpacts.AddRange(stepImpacts);
            rangeLeft -= Vector3.Distance(start, bullet.Position);

            streak.SetPosition(0, start);
            streak.SetPosition(1, bullet.Position);
            streak.enabled = true;

            if (!bullet.IsAlive || rangeLeft <= 0.01f)
            {
                Finish();
                return;
            }

            // Penetration may have slowed the bullet, or measured a little past the step.
            body.position = bullet.Position;
            body.linearVelocity = bullet.Velocity;
        }

        private void Finish()
        {
            body.linearVelocity = Vector3.zero;
            enabled = false;
            finished?.Invoke(origin, bullet.Position, allImpacts);
            Destroy(gameObject, StreakLinger);
        }
    }
}

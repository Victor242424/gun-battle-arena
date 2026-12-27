using System;
using System.Collections.Generic;
using GunBattleArena.Ballistics;
using GunBattleArena.Combat;
using UnityEngine;

namespace GunBattleArena.Weapons
{
    /// <summary>Ammunition, timing and firing. Penetration is left to the ballistic tracer.</summary>
    public sealed class Weapon : MonoBehaviour
    {
        [SerializeField] private WeaponData data;
        [SerializeField] private LayerMask hitMask;
        [SerializeField, Min(1f)] private float range = 60f;

        [SerializeField, Tooltip("Fire a Rigidbody bullet that takes time to arrive. " +
            "Off: the shot is resolved instantly.")]
        private bool physicalBullet;

        [SerializeField, Tooltip("Line drawn behind a Rigidbody bullet.")]
        private Material streakMaterial;

        private readonly BallisticTracer tracer = new BallisticTracer();
        private readonly List<Impact> impacts = new List<Impact>();
        private float cooldown;
        private float reloadTimeLeft;

        /// <summary>Raised the moment the trigger is pulled.</summary>
        public event Action Shot;

        /// <summary>
        /// Raised when the bullet's flight is over: origin, final bullet position and impacts.
        /// </summary>
        public event Action<Vector3, Vector3, IReadOnlyList<Impact>> Fired;

        public int RoundsLoaded { get; private set; }
        public int Capacity => data.Capacity;
        public bool IsReloading => reloadTimeLeft > 0f;
        public bool UsesPhysicalBullet => physicalBullet;

        private void Awake()
        {
            RoundsLoaded = data.Capacity;
        }

        // Scaled time, so that pausing the game also pauses reloading.
        private void Update()
        {
            cooldown = Mathf.Max(0f, cooldown - Time.deltaTime);

            if (!IsReloading)
            {
                return;
            }

            reloadTimeLeft -= Time.deltaTime;
            if (reloadTimeLeft <= 0f)
            {
                reloadTimeLeft = 0f;
                RoundsLoaded = data.Capacity;
            }
        }

        public bool TryFire(Vector3 origin, Vector3 direction)
        {
            if (IsReloading || cooldown > 0f || RoundsLoaded <= 0)
            {
                return false;
            }

            RoundsLoaded--;
            cooldown = data.FireInterval;

            AmmoData ammo = data.Ammo;
            Shot?.Invoke();

            if (physicalBullet)
            {
                ProjectileBullet.Launch(origin, direction.normalized * ammo.MuzzleVelocity,
                    ammo, hitMask, range, streakMaterial, OnBulletFinished);
                return true;
            }

            var bullet = new Bullet(origin, direction.normalized * ammo.MuzzleVelocity,
                ammo.MassKg, ammo.PenetrationFactor);

            impacts.Clear();
            tracer.TraceSegment(bullet, origin + direction.normalized * range, hitMask, impacts);
            HitDamage.Apply(impacts, ammo);
            Fired?.Invoke(origin, bullet.Position, impacts);
            return true;
        }

        /// <summary>A full drum, ready to fire. Used when a new round starts.</summary>
        public void Refill()
        {
            RoundsLoaded = data.Capacity;
            cooldown = 0f;
            reloadTimeLeft = 0f;
        }

        private void OnBulletFinished(Vector3 origin, Vector3 end, IReadOnlyList<Impact> hits)
        {
            Fired?.Invoke(origin, end, hits);
        }

        public void TryReload()
        {
            if (!IsReloading && RoundsLoaded < data.Capacity)
            {
                reloadTimeLeft = data.ReloadDuration;
            }
        }
    }
}

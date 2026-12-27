using System.Collections.Generic;
using GunBattleArena.Ballistics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GunBattleArena.Weapons
{
    /// <summary>A fixed muzzle for the test range. Press Space to fire along its forward axis.</summary>
    [RequireComponent(typeof(ShotVisualizer))]
    public sealed class TestGun : MonoBehaviour
    {
        [SerializeField] private AmmoData ammo;
        [SerializeField] private LayerMask hitMask;
        [SerializeField, Min(1f)] private float range = 12f;

        private readonly BallisticTracer tracer = new BallisticTracer();
        private readonly List<Impact> impacts = new List<Impact>();
        private ShotVisualizer visualizer;

        private void Awake()
        {
            visualizer = GetComponent<ShotVisualizer>();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
            {
                Fire();
            }
        }

        private void Fire()
        {
            Vector3 origin = transform.position;
            var bullet = new Bullet(origin, transform.forward * ammo.MuzzleVelocity,
                ammo.MassKg, ammo.PenetrationFactor);

            impacts.Clear();
            tracer.TraceSegment(bullet, origin + transform.forward * range, hitMask, impacts);
            visualizer.Show(origin, bullet.Position, impacts);

            foreach (Impact impact in impacts)
            {
                Debug.Log($"{name}: {impact.Collider.name} in {impact.EnergyIn:F0} J, " +
                          $"out {impact.EnergyOut:F0} J, penetrated {impact.Penetrated}");
            }
        }
    }
}

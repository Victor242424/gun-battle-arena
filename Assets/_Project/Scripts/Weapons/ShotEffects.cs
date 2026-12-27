using System.Collections.Generic;
using GunBattleArena.Ballistics;
using UnityEngine;

namespace GunBattleArena.Weapons
{
    /// <summary>Muzzle flash, short tracer and, if enabled, the debug view.</summary>
    [RequireComponent(typeof(Weapon))]
    public sealed class ShotEffects : MonoBehaviour
    {
        [SerializeField] private LineRenderer tracerLine;
        [SerializeField] private GameObject muzzleFlash;
        [SerializeField] private ShotVisualizer debugView;
        [SerializeField, Min(0f), Tooltip("Seconds.")] private float duration = 0.06f;

        private Weapon weapon;
        private float timeLeft;

        private void Awake()
        {
            weapon = GetComponent<Weapon>();
            SetVisible(false);
        }

        private void OnEnable()
        {
            weapon.Shot += OnShot;
            weapon.Fired += OnFired;
        }

        private void OnDisable()
        {
            weapon.Shot -= OnShot;
            weapon.Fired -= OnFired;
            SetVisible(false);
        }

        private void Update()
        {
            if (timeLeft <= 0f)
            {
                return;
            }

            timeLeft -= Time.deltaTime;
            if (timeLeft <= 0f)
            {
                SetVisible(false);
            }
        }

        private void OnShot()
        {
            tracerLine.enabled = false;
            muzzleFlash.SetActive(true);
            timeLeft = duration;
        }

        private void OnFired(Vector3 origin, Vector3 end, IReadOnlyList<Impact> impacts)
        {
            // A physical bullet draws its own streak while it flies.
            if (!weapon.UsesPhysicalBullet)
            {
                tracerLine.SetPosition(0, origin);
                tracerLine.SetPosition(1, end);
                tracerLine.enabled = true;
            }

            if (debugView != null && debugView.isActiveAndEnabled)
            {
                debugView.Show(origin, end, impacts);
            }
        }

        private void SetVisible(bool visible)
        {
            tracerLine.enabled = visible;
            muzzleFlash.SetActive(visible);
        }
    }
}

using GunBattleArena.Ballistics;
using UnityEngine;

namespace GunBattleArena.Weapons
{
    /// <summary>Handling of one weapon. The bullet itself is described by its AmmoData.</summary>
    [CreateAssetMenu(menuName = "Gun Battle Arena/Weapon", fileName = "Weapon")]
    public sealed class WeaponData : ScriptableObject
    {
        [SerializeField] private AmmoData ammo;
        [SerializeField, Min(1)] private int capacity = 6;
        [SerializeField, Min(0f), Tooltip("Seconds.")] private float reloadDuration = 2f;
        [SerializeField, Min(0f), Tooltip("Minimum seconds between shots.")] private float fireInterval = 0.4f;

        public AmmoData Ammo => ammo;
        public int Capacity => capacity;
        public float ReloadDuration => reloadDuration;
        public float FireInterval => fireInterval;
    }
}

using UnityEngine;

namespace GunBattleArena.Weapons
{
    /// <summary>Temporary on-screen ammunition counter.</summary>
    [RequireComponent(typeof(Weapon))]
    public sealed class AmmoHud : MonoBehaviour
    {
        private Weapon weapon;

        private void Awake()
        {
            weapon = GetComponent<Weapon>();
        }

        private void OnGUI()
        {
            string text = weapon.IsReloading ? "Reloading..."
                : weapon.RoundsLoaded == 0 ? "Empty - press R"
                : $"Ammo {weapon.RoundsLoaded} / {weapon.Capacity}";

            GUI.Box(new Rect(10f, Screen.height - 40f, 150f, 30f), text);
        }
    }
}

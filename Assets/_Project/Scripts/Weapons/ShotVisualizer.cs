using System.Collections.Generic;
using GunBattleArena.Ballistics;
using UnityEngine;

namespace GunBattleArena.Weapons
{
    /// <summary>Debug view of the last shot: path, entry, exit and stop markers, energy labels.</summary>
    public sealed class ShotVisualizer : MonoBehaviour
    {
        [SerializeField] private Material pathMaterial;
        [SerializeField] private Material entryMaterial;
        [SerializeField] private Material exitMaterial;
        [SerializeField] private Material stopMaterial;

        private readonly List<(Vector3 position, string text)> labels = new List<(Vector3, string)>();
        private GameObject shot;

        public void Show(Vector3 origin, Vector3 end, IReadOnlyList<Impact> impacts)
        {
            if (shot != null)
            {
                Destroy(shot);
            }

            shot = new GameObject("Shot");
            labels.Clear();

            var line = shot.AddComponent<LineRenderer>();
            line.sharedMaterial = pathMaterial;
            line.widthMultiplier = 0.04f;
            line.positionCount = 2;
            line.SetPosition(0, origin);
            line.SetPosition(1, end);

            foreach (Impact impact in impacts)
            {
                bool hasSurface = impact.Collider.TryGetComponent(out BallisticSurface _);
                AddMarker(impact.Entry, entryMaterial);
                AddMarker(impact.End, impact.Penetrated ? exitMaterial : stopMaterial);

                string text;
                if (impact.Penetrated)
                {
                    text = $"{impact.EnergyIn:F0} > {impact.EnergyOut:F0} J";
                }
                else if (hasSurface)
                {
                    float depthCm = Vector3.Distance(impact.Entry, impact.End) * 100f;
                    text = $"stopped at {depthCm:F1} cm";
                }
                else
                {
                    text = $"{impact.EnergyIn:F0} J arrives";
                }

                labels.Add((impact.Entry, text));
            }
        }

        // Turning the view off also removes the last shot from the screen.
        private void OnDisable()
        {
            if (shot != null)
            {
                Destroy(shot);
            }

            labels.Clear();
        }

        private void AddMarker(Vector3 position, Material material)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);

            // Destroy is delayed, so disable first: markers must never block a bullet.
            var markerCollider = marker.GetComponent<Collider>();
            markerCollider.enabled = false;
            Destroy(markerCollider);

            marker.transform.SetParent(shot.transform);
            marker.transform.position = position;
            marker.transform.localScale = Vector3.one * 0.12f;
            marker.GetComponent<Renderer>().sharedMaterial = material;
        }

        private void OnGUI()
        {
            Camera view = Camera.main;
            if (view == null)
            {
                return;
            }

            foreach ((Vector3 position, string text) in labels)
            {
                Vector3 screen = view.WorldToScreenPoint(position);
                GUI.Label(new Rect(screen.x + 8f, Screen.height - screen.y - 10f, 180f, 22f), text);
            }
        }
    }
}

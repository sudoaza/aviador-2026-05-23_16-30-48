using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Aviador.Aircraft;

namespace Aviador.UI
{
    /// <summary>
    /// Minimal HUD: speed (km/h), altitude (m), and throttle bar. Pulls values
    /// from a single injected AircraftPhysics reference (no per-frame
    /// FindObjectOfType, per the user rules on caching).
    /// </summary>
    public sealed class MobileHUDController : MonoBehaviour
    {
        [SerializeField] private AircraftPhysics aircraft;
        [SerializeField] private TMP_Text speedLabel;
        [SerializeField] private TMP_Text altitudeLabel;
        [SerializeField] private Image throttleFill;

        [Tooltip("HUD update interval (s). 5 Hz is plenty for readout text.")]
        [SerializeField] private float updateInterval = 0.2f;

        private float nextUpdateTime;

        private void LateUpdate()
        {
            if (aircraft == null) return;
            if (Time.unscaledTime < nextUpdateTime) return;
            nextUpdateTime = Time.unscaledTime + updateInterval;

            if (speedLabel != null) speedLabel.text = $"SPD {aircraft.SpeedKph:F0} km/h";
            if (altitudeLabel != null) altitudeLabel.text = $"ALT {aircraft.Altitude:F0} m";
            if (throttleFill != null) throttleFill.fillAmount = aircraft.Throttle;
        }
    }
}

using UnityEngine;

namespace Aviador.Aircraft
{
    /// <summary>
    /// On-screen text dump of the physics state for tuning. Cheap immediate-mode
    /// GUI, intended only for development.
    /// </summary>
    [RequireComponent(typeof(AircraftPhysics))]
    public sealed class AircraftMotorDebug : MonoBehaviour
    {
        [SerializeField] private bool show = true;
        [SerializeField] private int fontSize = 14;

        private AircraftPhysics physics;
        private GUIStyle style;

        private void Awake()
        {
            physics = GetComponent<AircraftPhysics>();
        }

        private void OnGUI()
        {
            if (!show || physics == null) return;
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label) { fontSize = fontSize, normal = { textColor = Color.white } };
            }

            var rect = new Rect(10, 10, 320, 140);
            GUI.Box(rect, GUIContent.none);
            GUI.Label(new Rect(20, 14, 300, 22), $"Speed: {physics.SpeedKph,6:F1} km/h ({physics.SpeedMps:F1} m/s)", style);
            GUI.Label(new Rect(20, 36, 300, 22), $"Altitude: {physics.Altitude,6:F1} m", style);
            GUI.Label(new Rect(20, 58, 300, 22), $"Throttle: {physics.Throttle,5:F2}", style);
            GUI.Label(new Rect(20, 80, 300, 22), $"AoA: {physics.AngleOfAttack * Mathf.Rad2Deg,5:F1} deg", style);
            GUI.Label(new Rect(20, 102, 300, 22), $"Authority: {physics.ControlAuthority,5:F2}", style);
            GUI.Label(new Rect(20, 124, 300, 22), $"LocalV: {physics.LocalVelocity}", style);
        }
    }
}

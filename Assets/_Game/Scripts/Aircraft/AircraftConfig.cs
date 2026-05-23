using UnityEngine;

namespace Aviador.Aircraft
{
    /// <summary>
    /// Tunable flight parameters for an aircraft. Single source of truth for
    /// physics knobs so they are not duplicated across prefabs/scripts.
    /// Values mirror section 8 of docs/PLAN.md.
    /// </summary>
    [CreateAssetMenu(menuName = "Aviador/Aircraft Config", fileName = "AircraftConfig")]
    public sealed class AircraftConfig : ScriptableObject
    {
        [Header("Mass / Inertia")]
        public float mass = 1500f;
        public float angularDamping = 1.5f;

        [Header("Thrust")]
        public float maxThrust = 30000f;

        [Header("Aerodynamics")]
        public float dragCoefficient = 0.04f;
        public float liftCoefficient = 1.2f;
        public float sideSlipDrag = 2.5f;
        public float forwardDragMultiplier = 1.0f;
        public float verticalDragMultiplier = 0.5f;

        [Header("Control torques")]
        public float pitchPower = 9000f;
        public float yawPower = 2500f;
        public float rollPower = 13000f;

        [Header("Control authority by airspeed (m/s)")]
        public float minControlSpeed = 20f;
        public float fullControlSpeed = 120f;
    }
}

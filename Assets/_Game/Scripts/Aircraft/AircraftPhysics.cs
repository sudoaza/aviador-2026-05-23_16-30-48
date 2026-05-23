using UnityEngine;

namespace Aviador.Aircraft
{
    /// <summary>
    /// Force-based semi-realistic flight physics. Section 8 of docs/PLAN.md.
    /// All tunables live in <see cref="AircraftConfig"/> so they are not
    /// duplicated across prefabs (DRY).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public sealed class AircraftPhysics : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Rigidbody rb;
        [SerializeField] private AircraftConfig config;
        [SerializeField] private AircraftInputSource inputSource;

        [Header("Inputs (read-only, mirrored from input source)")]
        [Range(0f, 1f)] [SerializeField] private float throttle;
        [Range(-1f, 1f)] [SerializeField] private float pitch;
        [Range(-1f, 1f)] [SerializeField] private float yaw;
        [Range(-1f, 1f)] [SerializeField] private float roll;

        [Header("Debug (read-only)")]
        [SerializeField] private float speed;
        [SerializeField] private Vector3 localVelocity;
        [SerializeField] private float angleOfAttack;
        [SerializeField] private float controlAuthority;

        public float SpeedMps => speed;
        public float SpeedKph => speed * 3.6f;
        public float Altitude => rb != null ? rb.position.y : 0f;
        public float Throttle => throttle;
        public float AngleOfAttack => angleOfAttack;
        public float ControlAuthority => controlAuthority;
        public Vector3 LocalVelocity => localVelocity;
        public Rigidbody Rigidbody => rb;

        private void Reset()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void Awake()
        {
            if (rb == null) rb = GetComponent<Rigidbody>();
            if (config == null)
            {
                Debug.LogError($"[AircraftPhysics] AircraftConfig is not assigned on {name}.", this);
                enabled = false;
                return;
            }

            rb.useGravity = true;
            rb.mass = config.mass;
            rb.linearDamping = 0f;
            rb.angularDamping = config.angularDamping;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        private void Update()
        {
            if (inputSource != null && inputSource.Active != null)
            {
                var src = inputSource.Active;
                pitch = src.Pitch;
                roll = src.Roll;
                yaw = src.Yaw;
                throttle = src.Throttle;
            }
        }

        private void FixedUpdate()
        {
            if (config == null) return;

            Vector3 velocity = rb.linearVelocity;
            speed = velocity.magnitude;
            localVelocity = transform.InverseTransformDirection(velocity);

            ApplyThrust();
            ApplyAerodynamicDrag();
            ApplyLift();
            ApplyControls();
        }

        private void ApplyThrust()
        {
            rb.AddForce(transform.forward * (throttle * config.maxThrust), ForceMode.Force);
        }

        private void ApplyAerodynamicDrag()
        {
            if (speed > 0.1f)
            {
                Vector3 drag = -rb.linearVelocity.normalized * (speed * speed * config.dragCoefficient);
                rb.AddForce(drag * config.forwardDragMultiplier, ForceMode.Force);
            }

            Vector3 sideSlip = transform.right * localVelocity.x;
            rb.AddForce(-sideSlip * config.sideSlipDrag, ForceMode.Force);

            Vector3 verticalSlip = transform.up * localVelocity.y;
            rb.AddForce(-verticalSlip * config.verticalDragMultiplier, ForceMode.Force);
        }

        private void ApplyLift()
        {
            if (speed < 1f) return;

            angleOfAttack = Mathf.Atan2(-localVelocity.y, Mathf.Abs(localVelocity.z));
            float aoaClamped = Mathf.Clamp(angleOfAttack, -0.6f, 0.6f);

            float liftAmount = speed * speed * config.liftCoefficient * aoaClamped;
            rb.AddForce(transform.up * liftAmount, ForceMode.Force);
        }

        private void ApplyControls()
        {
            controlAuthority = Mathf.InverseLerp(config.minControlSpeed, config.fullControlSpeed, speed);

            Vector3 torque = new Vector3(
                pitch * config.pitchPower,
                yaw * config.yawPower,
                -roll * config.rollPower
            ) * controlAuthority;

            rb.AddRelativeTorque(torque, ForceMode.Force);
        }
    }
}

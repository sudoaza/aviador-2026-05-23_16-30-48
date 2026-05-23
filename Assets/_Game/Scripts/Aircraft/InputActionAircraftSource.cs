using UnityEngine;
using UnityEngine.InputSystem;

namespace Aviador.Aircraft
{
    /// <summary>
    /// Shared implementation for any IAircraftInputSource that reads from a
    /// single InputActionAsset. Subclasses choose which control scheme(s) to
    /// enable. Keeps action lookup and per-frame reads in one place (DRY).
    /// </summary>
    [DisallowMultipleComponent]
    public abstract class InputActionAircraftSource : MonoBehaviour, IAircraftInputSource
    {
        [Tooltip("AircraftControls.inputactions asset shared by both touch and desktop sources.")]
        [SerializeField] protected InputActionAsset actions;

        [Tooltip("Action map name inside the asset (default: 'Aircraft').")]
        [SerializeField] protected string actionMapName = "Aircraft";

        protected InputAction pitchRollAction;
        protected InputAction yawAction;
        protected InputAction throttleAction;
        protected InputAction firePrimaryAction;
        protected InputAction fireSecondaryAction;
        protected InputAction switchCameraAction;
        protected InputAction pauseAction;

        private bool fireSecondaryPressedThisFrame;
        private bool switchCameraPressedThisFrame;

        protected abstract string ControlSchemeName { get; }

        protected virtual void Awake()
        {
            if (actions == null)
            {
                Debug.LogError($"[{GetType().Name}] InputActionAsset is not assigned on {name}.", this);
                enabled = false;
                return;
            }

            var map = actions.FindActionMap(actionMapName, throwIfNotFound: false);
            if (map == null)
            {
                Debug.LogError($"[{GetType().Name}] Action map '{actionMapName}' not found.", this);
                enabled = false;
                return;
            }

            pitchRollAction = map.FindAction("PitchRoll", throwIfNotFound: false);
            yawAction = map.FindAction("Yaw", throwIfNotFound: false);
            throttleAction = map.FindAction("Throttle", throwIfNotFound: false);
            firePrimaryAction = map.FindAction("FirePrimary", throwIfNotFound: false);
            fireSecondaryAction = map.FindAction("FireSecondary", throwIfNotFound: false);
            switchCameraAction = map.FindAction("SwitchCamera", throwIfNotFound: false);
            pauseAction = map.FindAction("Pause", throwIfNotFound: false);

            map.bindingMask = InputBinding.MaskByGroup(ControlSchemeName);

            if (fireSecondaryAction != null) fireSecondaryAction.performed += _ => fireSecondaryPressedThisFrame = true;
            if (switchCameraAction != null) switchCameraAction.performed += _ => switchCameraPressedThisFrame = true;
        }

        protected virtual void OnEnable()
        {
            actions?.FindActionMap(actionMapName, throwIfNotFound: false)?.Enable();
        }

        protected virtual void OnDisable()
        {
            actions?.FindActionMap(actionMapName, throwIfNotFound: false)?.Disable();
        }

        private void LateUpdate()
        {
            fireSecondaryPressedThisFrame = false;
            switchCameraPressedThisFrame = false;
        }

        public float Pitch => pitchRollAction != null ? pitchRollAction.ReadValue<Vector2>().y : 0f;
        public float Roll => pitchRollAction != null ? pitchRollAction.ReadValue<Vector2>().x : 0f;
        public float Yaw => yawAction != null ? yawAction.ReadValue<float>() : 0f;
        public float Throttle => throttleAction != null ? Mathf.Clamp01(throttleAction.ReadValue<float>()) : 0f;
        public bool FirePrimaryHeld => firePrimaryAction != null && firePrimaryAction.IsPressed();
        public bool FireSecondaryPressed => fireSecondaryPressedThisFrame;
        public bool SwitchCameraPressed => switchCameraPressedThisFrame;
    }
}

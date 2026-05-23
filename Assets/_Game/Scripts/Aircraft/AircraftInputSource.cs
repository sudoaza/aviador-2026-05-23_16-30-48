using UnityEngine;
using UnityEngine.InputSystem;

namespace Aviador.Aircraft
{
    /// <summary>
    /// Picks the active IAircraftInputSource at runtime based on platform and
    /// available input devices. Touch is preferred when a touchscreen is
    /// present; otherwise the desktop fallback is used. AircraftPhysics binds
    /// to <see cref="Active"/> only and never depends on a concrete source.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class AircraftInputSource : MonoBehaviour
    {
        [SerializeField] private TouchFlightInput touchSource;
        [SerializeField] private DesktopFlightInputFallback desktopSource;

        [Tooltip("If true, force the desktop source even when a touchscreen is present (handy in editor).")]
        [SerializeField] private bool forceDesktopInEditor = true;

        public IAircraftInputSource Active { get; private set; }

        private void Awake()
        {
            bool useTouch = ShouldUseTouch();

            if (touchSource != null) touchSource.enabled = useTouch;
            if (desktopSource != null) desktopSource.enabled = !useTouch;

            Active = useTouch ? (IAircraftInputSource)touchSource : desktopSource;

            if (Active == null)
            {
                Debug.LogError($"[AircraftInputSource] No active input source on {name}. Did you assign both touch and desktop sources?", this);
            }
        }

        private bool ShouldUseTouch()
        {
#if UNITY_EDITOR
            if (forceDesktopInEditor) return false;
#endif
            return Application.isMobilePlatform || Touchscreen.current != null;
        }
    }
}

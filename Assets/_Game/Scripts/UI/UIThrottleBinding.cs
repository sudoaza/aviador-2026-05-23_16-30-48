#if PACKAGE_DOCS_GENERATION || UNITY_INPUT_SYSTEM_ENABLE_UI
using UnityEngine;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;

namespace Aviador.UI
{
    /// <summary>
    /// Drives a 1D control of the touch virtual gamepad from a uGUI Slider.
    /// Mirrors how OnScreenStick / OnScreenButton inject input, but for a
    /// linear axis. Used by the throttle slider on MobileHUD to feed the
    /// "Touch" scheme's Throttle action (default path: Gamepad rightTrigger).
    /// </summary>
    [RequireComponent(typeof(Slider))]
    [AddComponentMenu("Input/On-Screen Slider (Aviador)")]
    public sealed class UIThrottleBinding : OnScreenControl
    {
        [InputControl(layout = "Axis")]
        [SerializeField]
        private string m_ControlPath = "<Gamepad>/rightTrigger";

        protected override string controlPathInternal
        {
            get => m_ControlPath;
            set => m_ControlPath = value;
        }

        private Slider slider;

        protected override void OnEnable()
        {
            base.OnEnable();
            slider = GetComponent<Slider>();
            if (slider != null)
            {
                slider.onValueChanged.AddListener(OnSliderChanged);
                SendValueToControl(Mathf.Clamp01(slider.value));
            }
        }

        protected override void OnDisable()
        {
            if (slider != null) slider.onValueChanged.RemoveListener(OnSliderChanged);
            base.OnDisable();
        }

        private void OnSliderChanged(float value)
        {
            SendValueToControl(Mathf.Clamp01(value));
        }
    }
}
#endif

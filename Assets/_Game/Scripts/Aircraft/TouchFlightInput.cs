namespace Aviador.Aircraft
{
    /// <summary>
    /// Touch-based input source backed by the OnScreenStick / OnScreenButton
    /// components on the MobileHUD prefab. Those components inject a virtual
    /// gamepad whose paths are bound under the "Touch" control scheme of
    /// AircraftControls.inputactions.
    /// </summary>
    public sealed class TouchFlightInput : InputActionAircraftSource
    {
        protected override string ControlSchemeName => "Touch";
    }
}

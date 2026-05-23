namespace Aviador.Aircraft
{
    /// <summary>
    /// Desktop / editor input source. Reads keyboard bindings (WASD pitch/roll,
    /// Q/E yaw, Shift/Ctrl throttle, Space fire, R missile, C camera, Esc
    /// pause) from the "Keyboard&amp;Mouse" control scheme.
    /// Enables editor-first iteration on the AircraftPhysics tuning before
    /// each tablet build.
    /// </summary>
    public sealed class DesktopFlightInputFallback : InputActionAircraftSource
    {
        protected override string ControlSchemeName => "Keyboard&Mouse";
    }
}

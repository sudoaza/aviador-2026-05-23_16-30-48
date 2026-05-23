namespace Aviador.Aircraft
{
    /// <summary>
    /// Abstract input contract so flight physics never bind directly to a
    /// concrete input device, UI joystick, or AI controller.
    /// Section 9 of docs/PLAN.md.
    /// </summary>
    public interface IAircraftInputSource
    {
        float Pitch { get; }
        float Roll { get; }
        float Yaw { get; }
        float Throttle { get; }
        bool FirePrimaryHeld { get; }
        bool FireSecondaryPressed { get; }
        bool SwitchCameraPressed { get; }
    }
}

namespace CommonBasicLibraries.DeviceCapabilities;
public interface IFlashlight
{
    Task TurnOnAsync();
    Task TurnOffAsync();
}
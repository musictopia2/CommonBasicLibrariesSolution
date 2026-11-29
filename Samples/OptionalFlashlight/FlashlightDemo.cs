using CommonBasicLibraries.AdvancedGeneralFunctionsAndProcesses.OptionalValues;

namespace OptionalFlashlight;

public sealed class FlashlightDemo(Optional<IFlashlight> flashlight)
{
    public void Initialize()
    {
        if (!flashlight.HasValue)
        {
            Console.WriteLine("No flashlight is available.");
            return;
        }

        flashlight.GetValue().Toggle();
    }
}

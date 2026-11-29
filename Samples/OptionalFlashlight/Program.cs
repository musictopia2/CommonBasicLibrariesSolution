using CommonBasicLibraries.AdvancedGeneralFunctionsAndProcesses.OptionalValues;
using Microsoft.Extensions.DependencyInjection;
using OptionalFlashlight;

// Set this to false to run without a flashlight.
bool hasFlashlight = true;

ServiceCollection services = new();
if (hasFlashlight)
{
    services.AddSingleton<IFlashlight, PretendFlashlight>();
}

services.AddOptional<IFlashlight>();


//// Use the Type overload because Optional<T> is a value type.
//services.AddSingleton(typeof(Optional<IFlashlight>), provider =>
//{
//    Optional<IFlashlight> flashlight = hasFlashlight
//        ? new Some<IFlashlight>(provider.GetRequiredService<IFlashlight>())
//        : new None();

//    return flashlight;
//});

services.AddSingleton<FlashlightDemo>();

using ServiceProvider provider = services.BuildServiceProvider();
provider.GetRequiredService<FlashlightDemo>().Initialize();

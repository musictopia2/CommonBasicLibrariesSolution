namespace OptionalFlashlight;

public sealed class PretendFlashlight : IFlashlight
{
    private bool _isOn;

    public void Toggle()
    {
        _isOn = !_isOn;
        Console.WriteLine(_isOn ? "Pretend flashlight is on." : "Pretend flashlight is off.");
    }
}

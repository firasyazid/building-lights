namespace BuildingLights.Core.Models;

public sealed class Light
{
    public Light(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    public string Name { get; }

    public bool IsOn { get; private set; }

    public event EventHandler? StateChanged;

    public bool TurnOn()
    {
        return SetState(true);
    }

    public bool TurnOff()
    {
        return SetState(false);
    }

    private bool SetState(bool isOn)
    {
        if (IsOn == isOn)
        {
            return false;
        }

        IsOn = isOn;
        StateChanged?.Invoke(this, EventArgs.Empty);
        return true;
    }
}

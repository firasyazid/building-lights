using BuildingLights.Core.Models;

namespace BuildingLights.Desktop.ViewModels;

public sealed class LightViewModel : ViewModel
{
    private readonly Light light;

    public LightViewModel(Light light)
    {
        this.light = light;
        light.StateChanged += (_, _) => OnPropertyChanged(nameof(IsOn));
    }

    public string Name => light.Name;

    public bool IsOn
    {
        get => light.IsOn;
        set
        {
            if (value)
            {
                light.TurnOn();
            }
            else
            {
                light.TurnOff();
            }
        }
    }
}

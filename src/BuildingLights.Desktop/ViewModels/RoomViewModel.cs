using BuildingLights.Core.Models;

namespace BuildingLights.Desktop.ViewModels;

public sealed class RoomViewModel : ViewModel
{
    private readonly Room room;
    private readonly BookableRoom? bookableRoom;

    public RoomViewModel(Room room, Floor floor)
    {
        this.room = room;
        bookableRoom = room as BookableRoom;
        Floor = floor;
        Lights = room.Lights.Select(light => new LightViewModel(light)).ToArray();

        foreach (LightViewModel light in Lights)
        {
            light.PropertyChanged += (_, _) => OnPropertyChanged(nameof(LightingStatus));
        }
    }

    public string Name => room.Name;

    public string Type => room.Type;

    public Floor Floor { get; }

    public bool IsBookable => bookableRoom is not null;

    public IReadOnlyList<LightViewModel> Lights { get; }

    public string LightingStatus
    {
        get
        {
            int lightsOn = Lights.Count(light => light.IsOn);
            if (lightsOn == 0)
            {
                return "Off";
            }

            return lightsOn == Lights.Count ? "On" : "Mixed";
        }
    }

    public string OccupancyStatus => bookableRoom?.IsOccupied == true ? "Occupied" : "Available";

    public int OccupancySelection
    {
        get => bookableRoom?.IsOccupied == true ? 1 : 0;
        set
        {
            if (bookableRoom is null || value == OccupancySelection)
            {
                return;
            }

            switch (value)
            {
                case 0:
                    bookableRoom.MarkAvailable();
                    break;
                case 1:
                    bookableRoom.MarkOccupied();
                    break;
                default:
                    return;
            }

            OnPropertyChanged();
            OnPropertyChanged(nameof(OccupancyStatus));
        }
    }
}

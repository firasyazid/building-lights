using BuildingLights.Core;
using BuildingLights.Core.Models;

namespace BuildingLights.Desktop.ViewModels;

public sealed class MainViewModel : ViewModel
{
    private readonly Dictionary<Building, RoomViewModel[]> roomsByBuilding = [];
    private IReadOnlyList<RoomViewModel> buildingRooms = [];
    private Building? selectedBuilding;
    private Floor? selectedFloor;
    private RoomViewModel? selectedRoom;
    private string searchQuery = string.Empty;

    public MainViewModel()
    {
        Buildings = [BuildingFactory.CreateMainBuilding(), BuildingFactory.CreateHotelAnnex()];
        SelectedBuilding = Buildings[0];
    }

    public IReadOnlyList<Building> Buildings { get; }

    public IReadOnlyList<Floor> Floors => SelectedBuilding?.Floors ?? [];

    public IReadOnlyList<RoomViewModel> Rooms { get; private set; } = [];

    public string LightingActionStatus { get; private set; } = string.Empty;

    public string SearchQuery
    {
        get => searchQuery;
        set
        {
            if (searchQuery == value)
            {
                return;
            }

            searchQuery = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsSearching));
            OnPropertyChanged(nameof(RoomListTitle));
            RefreshRooms();
        }
    }

    public bool IsSearching => !string.IsNullOrWhiteSpace(SearchQuery);

    public string RoomListTitle => IsSearching ? "Search results" : SelectedFloor?.Name ?? string.Empty;

    public string RoomCountText
    {
        get
        {
            string label = IsSearching ? "result" : "room";
            return Rooms.Count == 1 ? $"1 {label}" : $"{Rooms.Count} {label}s";
        }
    }

    public Building? SelectedBuilding
    {
        get => selectedBuilding;
        set
        {
            if (selectedBuilding == value)
            {
                return;
            }

            selectedBuilding = value;
            buildingRooms = GetRoomViewModels(value);
            OnPropertyChanged();
            OnPropertyChanged(nameof(Floors));
            SetSelectedFloor(Floors.FirstOrDefault());
            RefreshRooms();
        }
    }

    public Floor? SelectedFloor
    {
        get => selectedFloor;
        set
        {
            if (value is null || selectedFloor == value)
            {
                return;
            }

            SetSelectedFloor(value);
            if (IsSearching)
            {
                SearchQuery = string.Empty;
            }
            else
            {
                RefreshRooms();
            }
        }
    }

    public RoomViewModel? SelectedRoom
    {
        get => selectedRoom;
        set
        {
            if (selectedRoom == value)
            {
                return;
            }

            selectedRoom = value;
            OnPropertyChanged();

            if (IsSearching && value is not null)
            {
                SetSelectedFloor(value.Floor);
            }
        }
    }

    public void SetFloorLights(bool turnOn)
    {
        if (SelectedFloor is Floor floor)
        {
            int changedCount = SetLights([floor], turnOn);
            ReportLightingChanges(changedCount, turnOn, $"on {floor.Name}");
        }
    }

    public void SetBuildingLights(bool turnOn)
    {
        if (SelectedBuilding is Building building)
        {
            int changedCount = SetLights(building.Floors, turnOn);
            ReportLightingChanges(changedCount, turnOn, $"in {building.Name}");
        }
    }

    private IReadOnlyList<RoomViewModel> GetRoomViewModels(Building? building)
    {
        if (building is null)
        {
            return [];
        }

        if (!roomsByBuilding.TryGetValue(building, out RoomViewModel[]? rooms))
        {
            rooms = building.Floors
                .SelectMany(floor => floor.Rooms.Select(room => new RoomViewModel(room, floor)))
                .ToArray();
            roomsByBuilding.Add(building, rooms);
        }

        return rooms;
    }

    private void SetSelectedFloor(Floor? floor)
    {
        if (selectedFloor == floor)
        {
            return;
        }

        selectedFloor = floor;
        OnPropertyChanged(nameof(SelectedFloor));
        OnPropertyChanged(nameof(RoomListTitle));
        SetLightingActionStatus(string.Empty);
    }

    private void RefreshRooms()
    {
        RoomViewModel? previousRoom = SelectedRoom;
        string query = SearchQuery.Trim();
        Rooms = string.IsNullOrEmpty(query)
            ? buildingRooms.Where(room => room.Floor == SelectedFloor).ToArray()
            : buildingRooms.Where(room => room.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                || room.Type.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();

        OnPropertyChanged(nameof(Rooms));
        OnPropertyChanged(nameof(RoomCountText));

        if (previousRoom is not null && Rooms.Contains(previousRoom))
        {
            SelectedRoom = previousRoom;
        }
        else
        {
            SelectedRoom = IsSearching ? null : Rooms.FirstOrDefault();
        }
    }

    private static int SetLights(IEnumerable<Floor> floors, bool turnOn)
    {
        return floors.Sum(floor => turnOn ? floor.TurnOnAllLights().Count : floor.TurnOffAllLights().Count);
    }

    private void ReportLightingChanges(int changedCount, bool turnOn, string location)
    {
        string direction = turnOn ? "on" : "off";
        string message = changedCount switch
        {
            0 => $"All lights {location} are already {direction} (0 changes).",
            1 => $"Switched {direction} 1 light {location}.",
            _ => $"Switched {direction} {changedCount} lights {location}."
        };

        SetLightingActionStatus(message);
    }

    private void SetLightingActionStatus(string message)
    {
        LightingActionStatus = message;
        OnPropertyChanged(nameof(LightingActionStatus));
    }
}

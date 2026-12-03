namespace BuildingLights.Core.Models;

public sealed class Floor
{
    public Floor(string name, IEnumerable<Room> rooms)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(rooms);

        Name = name;
        Rooms = Array.AsReadOnly(rooms.ToArray());
    }

    public string Name { get; }

    public IReadOnlyList<Room> Rooms { get; }

    public IReadOnlyList<(Room Room, Light Light)> TurnOnAllLights()
    {
        return SetAllLights(turnOn: true);
    }

    public IReadOnlyList<(Room Room, Light Light)> TurnOffAllLights()
    {
        return SetAllLights(turnOn: false);
    }

    private IReadOnlyList<(Room Room, Light Light)> SetAllLights(bool turnOn)
    {
        List<(Room Room, Light Light)> changedLights = [];

        foreach (Room room in Rooms)
        {
            foreach (Light light in room.Lights)
            {
                bool changed = turnOn ? light.TurnOn() : light.TurnOff();
                if (changed)
                {
                    changedLights.Add((room, light));
                }
            }
        }

        return changedLights;
    }
}

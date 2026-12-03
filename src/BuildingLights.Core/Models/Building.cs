namespace BuildingLights.Core.Models;

public sealed class Building
{
    public Building(string name, IEnumerable<Floor> floors)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(floors);

        Name = name;
        Floors = Array.AsReadOnly(floors.ToArray());
    }

    public string Name { get; }

    public IReadOnlyList<Floor> Floors { get; }
}

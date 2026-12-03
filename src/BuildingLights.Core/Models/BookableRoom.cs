namespace BuildingLights.Core.Models;

public sealed class BookableRoom : Room
{
    public BookableRoom(string name, string type, params string[] additionalLightNames)
        : base(name, type, additionalLightNames)
    {
    }

    public bool IsOccupied { get; private set; }

    public void MarkOccupied()
    {
        IsOccupied = true;
    }

    public void MarkAvailable()
    {
        IsOccupied = false;
    }
}

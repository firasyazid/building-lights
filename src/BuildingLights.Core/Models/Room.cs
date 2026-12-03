namespace BuildingLights.Core.Models;

public class Room
{
    public Room(string name, string type, params string[] additionalLightNames)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentNullException.ThrowIfNull(additionalLightNames);

        Name = name;
        Type = type;
        MainLight = new Light("Main light");

        List<Light> lights = [MainLight];
        foreach (string lightName in additionalLightNames)
        {
            lights.Add(new Light(lightName));
        }

        Lights = lights.AsReadOnly();
    }

    public string Name { get; }

    public string Type { get; }

    public Light MainLight { get; }

    public IReadOnlyList<Light> Lights { get; }
}

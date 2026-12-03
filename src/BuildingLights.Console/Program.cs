using BuildingLights.Core;
using BuildingLights.Core.Models;

namespace BuildingLights.Console;

internal static class Program
{
    private static void Main()
    {
        TurnOnBuildingLights(BuildingFactory.CreateMainBuilding());
        TurnOnBuildingLights(BuildingFactory.CreateHotelAnnex());
    }

    private static void TurnOnBuildingLights(Building building)
    {
        foreach (Floor floor in building.Floors)
        {
            foreach (Room room in floor.Rooms)
            {
                foreach (Light light in room.Lights)
                {
                    light.StateChanged += (_, _) =>
                    {
                        string state = light.IsOn ? "ON" : "OFF";
                        System.Console.WriteLine(
                            $"{building.Name} / {floor.Name} / {room.Name} / {light.Name} switched {state}");
                    };
                }
            }

            floor.TurnOnAllLights();
        }
    }
}

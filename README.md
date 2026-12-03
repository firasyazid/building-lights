# Building Lights

A C# assignment project for managing lights and room occupancy in a main building and a hotel annex. The WPF desktop app and console demo use the same building model.

## Run from VS Code

Use Windows with the .NET 10 SDK installed. Open this folder in VS Code and start a PowerShell terminal from the project root.

### Desktop app

```powershell
dotnet run --project .\src\BuildingLights.Desktop\BuildingLights.Desktop.csproj
```

Browse or search rooms, turn lights on or off for a room, floor, or building, and mark bookable rooms as available or occupied.

### Console demo

```powershell
dotnet run --project .\src\BuildingLights.Console\BuildingLights.Console.csproj
```

The demo turns on every light and prints 86 messages. The first 6 are for the main building, followed by 80 for the annex.

The main building has 5 rooms across 2 floors. The annex has 80 rooms across 5 floors.

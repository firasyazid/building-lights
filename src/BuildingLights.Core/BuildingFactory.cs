using BuildingLights.Core.Models;

namespace BuildingLights.Core;

public static class BuildingFactory
{
    public static Building CreateMainBuilding()
    {
        var groundFloor = new Floor("Ground floor",
        [
            new Room("Office", "Office"),
            new BookableRoom("Meeting room", "Meeting room", "Extra light"),
            new Room("Technical room", "Technical room")
        ]);

        var firstFloor = new Floor("First floor",
        [
            new BookableRoom("Double guest room", "Double guest room"),
            new BookableRoom("Single guest room", "Single guest room")
        ]);

        return new Building("Main building", [groundFloor, firstFloor]);
    }

    public static Building CreateHotelAnnex()
    {
        const int floorsInAnnex = 5;
        const int doubleRoomsPerFloor = 10;
        const int singleRoomsPerFloor = 5;

        List<Floor> floors = [];

        for (int floorNumber = 1; floorNumber <= floorsInAnnex; floorNumber++)
        {
            int firstRoomNumber = floorNumber * 100 + 1;
            List<Room> rooms = [];

            AddGuestRooms(rooms, "Double guest room", firstRoomNumber, doubleRoomsPerFloor);
            AddGuestRooms(rooms, "Single guest room", firstRoomNumber + doubleRoomsPerFloor, singleRoomsPerFloor);
            rooms.Add(new Room("Technical room", "Technical room"));

            floors.Add(new Floor($"Floor {floorNumber}", rooms));
        }

        return new Building("Hotel annex", floors);
    }

    private static void AddGuestRooms(List<Room> rooms, string roomType, int firstRoomNumber, int roomCount)
    {
        for (int offset = 0; offset < roomCount; offset++)
        {
            int roomNumber = firstRoomNumber + offset;
            rooms.Add(new BookableRoom($"{roomType} {roomNumber}", roomType));
        }
    }
}

using TrainingCenterApi.Models;

namespace TrainingCenterApi.Data
{
    public static class AppData
    {
        public static List<Room> Rooms { get; set; } = new()
        {
            new Room
            {
                Id = 1,
                Name = "Room A101",
                BuildingCode = "A",
                Floor = 1,
                Capacity = 20,
                HasProjector = true,
                IsActive = true
            },
            new Room
            {
                Id = 2,
                Name = "Lab B204",
                BuildingCode = "B",
                Floor = 2,
                Capacity = 24,
                HasProjector = true,
                IsActive = true
            },
            new Room
            {
                Id = 3,
                Name = "Conference C301",
                BuildingCode = "C",
                Floor = 3,
                Capacity = 40,
                HasProjector = true,
                IsActive = false
            },
            new Room
            {
                Id = 4,
                Name = "Training A202",
                BuildingCode = "A",
                Floor = 2,
                Capacity = 16,
                HasProjector = false,
                IsActive = true
            },
            new Room
            {
                Id = 5,
                Name = "Workshop B105",
                BuildingCode = "B",
                Floor = 1,
                Capacity = 30,
                HasProjector = true,
                IsActive = true
            }
        };

        public static List<Reservation> Reservations { get; set; } = new()
        {
            new Reservation
            {
                Id = 1,
                RoomId = 2,
                OrganizerName = "Anna Kowalska",
                Topic = "REST API Workshop",
                Date = new DateOnly(2026, 5, 10),
                StartTime = new TimeOnly(10, 0),
                EndTime = new TimeOnly(12, 0),
                Status = "confirmed"
            },
            new Reservation
            {
                Id = 2,
                RoomId = 1,
                OrganizerName = "Jan Nowak",
                Topic = "ASP.NET Core",
                Date = new DateOnly(2026, 5, 11),
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(11, 0),
                Status = "planned"
            },
            new Reservation
            {
                Id = 3,
                RoomId = 5,
                OrganizerName = "Thomas Ferguson",
                Topic = "PPJ",
                Date = new DateOnly(2026, 5, 12),
                StartTime = new TimeOnly(13, 0),
                EndTime = new TimeOnly(15, 0),
                Status = "confirmed"
            },
            new Reservation
            {
                Id = 4,
                RoomId = 4,
                OrganizerName = "Ross Tucker",
                Topic = "SKJ",
                Date = new DateOnly(2026, 5, 13),
                StartTime = new TimeOnly(8, 0),
                EndTime = new TimeOnly(10, 0),
                Status = "cancelled"
            }
        };
    }
}
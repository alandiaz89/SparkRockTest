namespace EventHub.UiTests.TestData
{
    public static class EventData
    {
        public static readonly IReadOnlyList<string> Descriptions =
        [
             "A full day of talks and hands-on sessions for software testers.",
            "Live music from local and touring artists on two stages.",
            "Friendly community match open to all skill levels.",
            "Small-group workshop with practical exercises and take-home material.",
            "Food, music and street performances for the whole family.",
            "Networking evening with short lightning talks and refreshments.",
            "Annual meetup covering new tools, techniques and lessons learned.",
            "Open-air show with food trucks and a late-night closing act.",
            "Beginner-friendly bootcamp that covers the basics in one afternoon.",
            "Charity event with proceeds donated to local education programs."
        ];
        
        public static readonly IReadOnlyList<string> Venues =
        [
            "Grand Convention Center",
            "Riverside Amphitheatre",
            "City Sports Arena",
            "Innovation Hub",
            "Lakeview Pavilion",
            "Central Exhibition Hall",
            "Sunset Park Grounds",
            "Metro Concert Hall",
            "Tech Park Auditorium",
            "Heritage Community Center"
        ];

        public static readonly IReadOnlyList<string> Cities =
        [
            "New York",
            "Los Angeles",
            "Chicago",
            "Houston",
            "Phoenix",
            "Philadelphia",
            "San Antonio",
            "San Diego",
            "Dallas",
            "San Jose"
        ];

        public static readonly IReadOnlyList<decimal> Prices = [10.00m, 25.00m, 49.99m, 75.00m, 100.00m, 150.00m, 250.00m, 499.50m, 999.00m];

        public static readonly IReadOnlyList<int> TotalSeats = [50, 100, 200, 300, 400, 500, 600, 700, 800, 900];

        public static T Random<T>(IReadOnlyList<T> options) => options[System.Random.Shared.Next(options.Count)];

    }
}
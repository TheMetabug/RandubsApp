namespace RandubsApp.Components
{
    public class GameSession
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = "New session";
        public int Round { get; set; } = 0;
        public string JoinCode { get; set; } = "";
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public Player[]? Players { get; set; }
    }
}

namespace RandubsApp.Components
{
    public class GameEvent
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = string.Empty;
        public string JoinCode { get; set; } = string.Empty;
        public Player[]? Players { get; set; }
        public GameSession[]? Sessions { get; set; }

        public static GameEvent CreateGameEvent(int id, string name, string joinCode)
        {
            return new GameEvent
            {
                Id = id,
                Name = name,
                JoinCode = joinCode,
                Players = [],
                Sessions = [],
            };
        }

        public static void AddPlayer(GameEvent gameEvent, Player player)
        {
            // Make sure that Players array in the event object is not null
            gameEvent.Players ??= [];

            // Make sure that there are no more than 4 players
            if (gameEvent.Players?.Length > 4)
                return;

            var playersList = gameEvent.Players?.ToList();
            playersList?.Add(player);
            gameEvent.Players = [.. playersList];
        }

        public static bool AddSession(GameEvent gameEvent, GameSession session, string joinCode)
        {
            if (gameEvent.JoinCode != joinCode)
                return false;

            // Make sure that Players array in the event object is not null
            gameEvent.Sessions ??= [];

            var sessionsList = gameEvent.Sessions.ToList();
            sessionsList.Add(session);
            gameEvent.Sessions = [.. sessionsList];

            return true;
        }
    }
}

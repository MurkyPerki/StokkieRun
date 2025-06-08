namespace Blok3Game.Engine.JSON
{
    public class StartGameData : DataPacket
    {
        public string RoomId { get; set; }

        public string UserId { get; set; }

        public bool YouStartGame { get; set; }

        public StartGameData() : base()
        {
            EventName = "game start";
        }

        public StartGameData(bool youStartGame, string roomId, string userId) : base()
        {
            RoomId = roomId;
            UserId = userId;
            YouStartGame = youStartGame;
        }
    }
}

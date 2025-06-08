namespace Blok3Game.Engine.JSON
{
    public class StartMatchData : DataPacket
    {
        public string RoomId { get; set; }

        public string UserId { get; set; }

        public bool YouStartGame { get; set; }

        public StartMatchData() : base()
        {
            EventName = "match start";
        }

        public StartMatchData(bool youStartGame, string roomId, string userId) : base()
        {
            RoomId = roomId;
            UserId = userId;
            YouStartGame = youStartGame;
            EventName = "match start";
        }
    }
}

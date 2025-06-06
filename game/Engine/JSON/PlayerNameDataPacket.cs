namespace Blok3Game.Engine.JSON
{
    public class PlayerNameDataPacket : DataPacket
    {
        public string RoomId { get; set; }
        public PlayerData[] Players { get; set; }

        public PlayerNameDataPacket() : base()
        {
            EventName = "update names";
        }
    }
}
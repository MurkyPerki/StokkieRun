using System;

namespace Blok3Game.Engine.JSON
{
    public class GameEndData : DataPacket
    {
        public GameEndData()
        {
            EventName = "game-end";
        }

        public GameEndData(string winnerName, string roomId, string userId) : this()
        {
            WinnerName = winnerName;
            RoomId = roomId;
            UserId = userId;
        }

        public string WinnerName { get; set; }
        public string RoomId { get; set; }
        public string UserId { get; set; } 
    }
}
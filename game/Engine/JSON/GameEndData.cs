using System;

namespace Blok3Game.Engine.JSON
{
    public class GameEndData : DataPacket
    {
        public GameEndData() 
        {
            EventName = "game-end";
        }
        
        public GameEndData(string winnerName, string roomId) : this()
        {
            WinnerName = winnerName;
            RoomId = roomId;
        }
        
        public string WinnerName { get; set; }
        public string RoomId { get; set; }
    }
}
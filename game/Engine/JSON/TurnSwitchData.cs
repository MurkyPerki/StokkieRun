using System.Collections.Generic;
using Blok3Game.playerAbilities.Walls;

namespace Blok3Game.Engine.JSON
{
    public class TurnSwitchData : DataPacket
    {
        public string UserId { set; get; }
        public string RoomId { set; get; }

        public TurnSwitchData() : base()
        {
            EventName = "turn switch";
        }

        public TurnSwitchData(string userId, string roomId) : base()
        {
            EventName = "turn switch";
            UserId = userId;
            RoomId = roomId;
        }
    }
}

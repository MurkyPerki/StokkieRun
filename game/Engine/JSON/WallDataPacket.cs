using System.Collections.Generic;
using Blok3Game.playerAbilities.Walls;

namespace Blok3Game.Engine.JSON
{
    public class WallDataPacket : DataPacket
    {
        public string UserId { get; set; }
        public List<WallData> WallDataList { get; }

        public WallDataPacket() : base()
        {
            EventName = "wall data";
        }

        public WallDataPacket(List<WallData> wallDataList, string userId) : base()
        {
            EventName = "wall data";
            WallDataList = wallDataList;
            UserId = userId;
        }
    }
}

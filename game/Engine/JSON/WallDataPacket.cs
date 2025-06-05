using System.Collections.Generic;
using Blok3Game.playerAbilities.Walls;

namespace Blok3Game.Engine.JSON
{
    public class WallDataPacket : DataPacket
    {
        public string UserId { set; get; }
        public string RoomId { set; get; }
        public int X { set; get; }
        public int Y { set; get; }
        public WallRotation WallRotation { set; get; }

        public WallDataPacket() : base()
        {
            EventName = "wall data";
        }

        public WallDataPacket(int x, int y, WallRotation wallRotation, string userId, string roomId) : base()
        {
            EventName = "wall data";
            X = x;
            Y = y;
            WallRotation = wallRotation;
            UserId = userId;
            RoomId = roomId;
        }
    }
}

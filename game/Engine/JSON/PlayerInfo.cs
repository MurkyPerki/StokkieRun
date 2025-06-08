
namespace Blok3Game.Engine.JSON
{

    public class PlayerInfoPacket
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string RoomId { get; set; }


        public PlayerInfoPacket(string userId, string userName, string roomID)
        {
            UserId = userId;
            UserName = userName;
            RoomId = roomID;
        }
        
    }
}

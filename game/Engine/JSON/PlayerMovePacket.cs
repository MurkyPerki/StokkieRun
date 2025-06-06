using Blok3Game.Engine.JSON;

public class PlayerMovePacket : DataPacket
{
    public int X { get; set; }
    public int Y { get; set; }
    public string UserId { get; set; }
    public string RoomId { get; set; }

    public PlayerMovePacket() : base()
    {
        EventName = "move data"; //make sure in the server it's also called move data
    }

    public PlayerMovePacket(int x, int y, string userId, string roomId) : this()
    {
        X = x;
        Y = y;
        UserId = userId;
        RoomId = roomId;
    }
}
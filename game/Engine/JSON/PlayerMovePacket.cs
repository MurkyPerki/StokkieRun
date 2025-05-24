using Blok3Game.Engine.JSON;

public class PlayerMovePacket : DataPacket
{
    public int X { get; set; }
    public int Y { get; set; }
    public string UserId { get; set; }

    public PlayerMovePacket() : base()
    {
        EventName = "player_moved"; //make sure in the server it's also called player_moved
    }

    public PlayerMovePacket(int x, int y, string userId) : this()
    {
        X = x;
        Y = y;
        UserId = userId;
    }
}
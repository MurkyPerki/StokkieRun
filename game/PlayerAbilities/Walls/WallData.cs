using Microsoft.Xna.Framework;

namespace Blok3Game.playerAbilities.Walls;

public class WallData
{
    public WallRotation Rotation;
    public Vector2 GridPosition;

    public WallData(Vector2 gridPosition, WallRotation rotation)
    {
        Rotation = rotation;
        GridPosition = gridPosition;
    }
}
using Blok3Game.Engine.GameObjects;
using Blok3Game.Grid;
using Blok3Game.playerAbilities.Walls;
using Microsoft.Xna.Framework;

namespace Blok3Game.playerAbilities.Walls;

public static class PlaceWallFunctions
{
    public static void PlaceWall(Vector2 position, Vector2 gridPosition, WallRotation rotation, GameObjectList gameObjectList, GridManager gridManager)
    {
        gameObjectList.Add(new WallSprite(position, rotation, 1, "WallSprite"));
        gridManager.AddToGrid(gridPosition, GridObject.Wall);

        if (rotation == WallRotation.Horizontal)
        {
            gridManager.AddToGrid(gridPosition + new Vector2(-1, 0), GridObject.Wall);
            gridManager.AddToGrid(gridPosition + new Vector2(1, 0), GridObject.Wall);
        }

        else if (rotation == WallRotation.Vertical)
        {
            gridManager.AddToGrid(gridPosition + new Vector2(0, -1), GridObject.Wall);
            gridManager.AddToGrid(gridPosition + new Vector2(0, 1), GridObject.Wall);
        }

    }
    
    public static bool CheckIfValidWallLocation(Vector2 gridPosition, WallRotation wallRotation, GridManager gridManager)
    {
        bool validWallLocation = false;

        //Check if grid nodes are free
        if (gridManager.OnTile(gridPosition) == GridObject.Empty)
        {
            if (wallRotation == WallRotation.Horizontal)
            {
                if (gridManager.OnTile(gridPosition + new Vector2(-1, 0)) == GridObject.Empty &&
                   gridManager.OnTile(gridPosition + new Vector2(1, 0)) == GridObject.Empty)
                    validWallLocation = true;
            }

            else if (wallRotation == WallRotation.Vertical)
            {
                if (gridManager.OnTile(gridPosition + new Vector2(0, -1)) == GridObject.Empty &&
                   gridManager.OnTile(gridPosition + new Vector2(0, 1)) == GridObject.Empty)
                    validWallLocation = true;
            }
        }

        return validWallLocation;
    }
}
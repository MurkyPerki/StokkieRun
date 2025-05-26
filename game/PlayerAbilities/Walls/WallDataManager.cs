using System;
using System.Collections.Generic;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Grid;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Blok3Game.playerAbilities.Walls;

public class WallDataManager
{
    private GridManager _gridManager;
    private GameObjectList _gameObjectList;

    public WallDataManager(GridManager gridManager, GameObjectList gameObjectList)
    {
        _gameObjectList = gameObjectList;
        _gridManager = gridManager;
    }
    public void SendWallData(Vector2 gridPosition, WallRotation rotation)
    {
        
    }

    public void ProcessIncomingWallData(WallData wallData)
    {
        Console.WriteLine(wallData.Rotation);
        PlaceWallFunction.PlaceWall(
            _gridManager.GridToScreenCoordinates(wallData.GridPosition),
            wallData.GridPosition,
            wallData.Rotation,
            _gameObjectList,
            _gridManager
            );
    }
}



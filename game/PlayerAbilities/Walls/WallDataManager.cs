using System;
using System.Collections.Generic;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.JSON;
using Blok3Game.Engine.SocketIOClient;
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
    public static void SendWallData(Vector2 gridPosition, WallRotation wallRotation)
    {
        SocketClient.Instance.SendDataPacket(new WallDataPacket((int)gridPosition.X, (int)gridPosition.Y, wallRotation, SocketClient.Instance.UserId, SocketClient.Instance.RoomId));
    }

    public void ProcessIncomingWallData(WallDataPacket wallData)
    {
        Vector2 GridPosition = _gridManager.MirrorTileCoordinates(new(wallData.X + 1, wallData.Y + 1));
        if (PlaceWallFunctions.CheckIfValidWallLocation(GridPosition, wallData.WallRotation, _gridManager))
        {
            PlaceWallFunctions.PlaceWall(
            _gridManager.GridToScreenCoordinates(GridPosition),
            GridPosition,
            wallData.WallRotation,
            _gameObjectList,
            _gridManager
            );
        }
        else { throw new Exception("Error: Given grid node occupied. Potential grid desync between instances!");}
        
    }
}



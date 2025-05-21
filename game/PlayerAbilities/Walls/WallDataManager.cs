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
    private List<WallData> _wallDataToSend = new ();
    private GridManager _gridManager;
    private GameObjectList _gameObjectList;

    public WallDataManager(GridManager gridManager, GameObjectList gameObjectList)
    {
        _gameObjectList = gameObjectList;
        _gridManager = gridManager;
    }
    public void AddWallDataToSendList(Vector2 gridPosition, WallRotation rotation)
    {
        _wallDataToSend.Add(new WallData(gridPosition, rotation));
    }

    public List<WallData> GetWallData()
    {
        List<WallData> SendingWallData = _wallDataToSend;
        _wallDataToSend.Clear();
        return SendingWallData;
    }

    public void ProcessIncomingWallData(List<WallData> incomingWallData)
    {
        foreach (WallData wallData in incomingWallData)
        {
            PlaceWallFunction.PlaceWall(
                _gridManager.GridToScreenCoordinates(wallData.GridPosition),
                wallData.GridPosition,
                wallData.Rotation,
                _gameObjectList,
                _gridManager
                );
        }
    }
}



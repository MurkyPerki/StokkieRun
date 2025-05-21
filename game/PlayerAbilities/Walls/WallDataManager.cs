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
    private List<WallData> _wallDataToBeSend = new ();
    private GridManager _gridManager;
    private GameObjectList _gameObjectList;

    public WallDataManager(GridManager gridManager, GameObjectList gameObjectList)
    {
        _wallDataToBeSend.Add(new WallData(new Vector2(3,4), WallRotation.Horizontal));

        ProcessIncomingWallData(_wallDataToBeSend);
        _gameObjectList = gameObjectList;
        _gridManager = gridManager;
    }
    public void AddWallDataToBeSend(Vector2 gridPosition, WallRotation rotation)
    {
        _wallDataToBeSend.Add(new WallData(gridPosition, rotation));
    }

    public List<WallData> GetWallData()
    {
        List<WallData> SendingWallData = _wallDataToBeSend;
        _wallDataToBeSend.Clear();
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

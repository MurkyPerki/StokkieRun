using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.IO;
using Blok3Game.playerAbilities.Walls;
using Blok3Game.Engine.GameObjects;
using System.Data.Common;
using System;

namespace Blok3Game.Grid;
public class GridManager : GameObject
{
    private GridObject[,] _gridMap;

    public GridObject[,] GridMap => _gridMap;
    private GridSettings _gridSettings = new();

    private Vector2 _mouseOffSet;
    public GridManager(GameObjectList gameObjectList)
    {
        TileMapConstructor.ConstructTileMap(gameObjectList, _gridSettings);
        _mouseOffSet = new (_gridSettings.TileSize/4 + _gridSettings.TileSpacing/4);
        //wallManager
        gameObjectList.Add(new WallManager(
            new Vector2(0,0), 
            _gridSettings.TileSpacing, 
            _gridSettings.TileSize, 
            _gridSettings.NumTilesPerRow, 
            gameObjectList));

        //initializing grid map
        _gridMap = new GridObject[_gridSettings.NumTilesPerRow - 1,_gridSettings.NumTilesPerRow - 1];
        foreach(GridObject test in _gridMap)
        {
            Console.WriteLine(test);
        }


        // gameObjectList.Add(new TestCube(
        //       GetScreenCoord(new Vector2(0,0)),
        //       this
        //   ));
    }


    public Vector2 GetScreenCoords(Vector2 gridCoords)
    {
        return gridCoords * (_gridSettings.TileSize/2 + _gridSettings.TileSpacing/2);
    }

    public Vector2 GetGridCoords(Vector2 screenCoords)
    {
        screenCoords += _mouseOffSet;
        screenCoords.X = (int)Math.Floor(screenCoords.X/((_gridSettings.TileSize + _gridSettings.TileSpacing)/2));
        screenCoords.Y = (int)Math.Floor(screenCoords.Y/((_gridSettings.TileSize + _gridSettings.TileSpacing)/2));
        return screenCoords;
    }

    //kinda useless
    public GridObject OnTile(Vector2 gridCoord)
    {
        try
        {
            return _gridMap[(int)gridCoord.X, (int)gridCoord.Y];
        }
        catch
        {
            return GridObject.EmptyTile;
        }
    }

    public void MoveTo(Vector2 currentGridCoords, Vector2 newGridCoords)
    {
        _gridMap[(int)newGridCoords.X, (int)newGridCoords.Y] = _gridMap[(int)currentGridCoords.X, (int)currentGridCoords.Y];
        _gridMap[(int)currentGridCoords.X, (int)currentGridCoords.Y] = GridObject.EmptyTile;
    }

}

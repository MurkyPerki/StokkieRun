using Microsoft.Xna.Framework;
using Blok3Game.playerAbilities.Walls;
using Blok3Game.Engine.GameObjects;
using System.Collections.Generic;
using System;

namespace Blok3Game.Grid;
public class GridManager : GameObject
{
    //gridMap
    private GridObject[,] _gridMap;
    public GridObject[,] GridMap => _gridMap;
    private GridSettings _gridSettings = new();

    private Vector2 _coordinateOffSet;

    private HashSet<((int x1, int y1), (int x2, int y2))> blockedPaths = new();

    public bool IsMoveBlocked(Point from, Point to)
    {
        var a = ((from.X, from.Y), (to.X, to.Y));
        var b = ((to.X, to.Y), (from.X, from.Y));

        Console.WriteLine($"checking if path is blocked: {from} -> {to}");
        Console.WriteLine($"blockedPaths count: {blockedPaths.Count}");
        
        // Log a few blocked paths for debugging
        int i = 0;
        foreach (var path in blockedPaths)
        {
            Console.WriteLine($"blocked path {i}: {path}");
            i++;
            if (i >= 5) break; // Just show first 5 to avoid flooding
        }
        
        bool isBlocked = blockedPaths.Contains(a) || blockedPaths.Contains(b);
        Console.WriteLine($"path blocked result: {isBlocked}");
        return isBlocked;
    }

    public void BlockPath(Point from, Point to)
    {
        blockedPaths.Add(((from.X, from.Y), (to.X, to.Y)));
    }
    public GridManager(GameObjectList gameObjectList)
    {
        //Variables
        _coordinateOffSet = new (_gridSettings.TileSize/4 + _gridSettings.TileSpacing/4);

        //wallManager
        gameObjectList.Add(new WallManager(this, gameObjectList, 2));

        //grid drawing
        TileMapConstructor.ConstructTileMap(gameObjectList, _gridSettings);

        //initializing grid map
        _gridMap = new GridObject[_gridSettings.GridSize * 2 + 1 ,_gridSettings.GridSize * 2 + 1];

        // // TESTCUBE
        // gameObjectList.Add(new TestCube(
        //       GridToScreenCoordinates(new Vector2(0,0)),
        //       this
        //   ));
    }

    public void AddToGrid(Vector2 GridCoordinates, GridObject gridObject)
    {
        _gridMap[(int)GridCoordinates.X,(int)GridCoordinates.Y] = gridObject;
    }


    public Vector2 GridToScreenCoordinates(Vector2 gridCoords)
    {
        return gridCoords * (_gridSettings.TotalTileSize/2);
    }

    public Vector2 ScreenToGridCoordinates(Vector2 screenCoords)
    {
        screenCoords = ScreenCoordinateCorrection(screenCoords + _coordinateOffSet);

        Vector2 gridCoords = new()
        {
            X = (int)Math.Floor(screenCoords.X / (_gridSettings.TotalTileSize / 2)),
            Y = (int)Math.Floor(screenCoords.Y / (_gridSettings.TotalTileSize / 2))
        };

        return gridCoords;
    }

    public Vector2 ClosestIntersection(Vector2 screenCoords)
    {
        screenCoords += _coordinateOffSet * 2;

        Vector2 gridCoords = new()
        {
            X = (int)Math.Floor(screenCoords.X / _gridSettings.TotalTileSize),
            Y = (int)Math.Floor(screenCoords.Y / _gridSettings.TotalTileSize)
        };

        Vector2 IntersectionScreenCoords = gridCoords * _gridSettings.TotalTileSize;

        return ScreenCoordinateCorrection(IntersectionScreenCoords);
    }

    public Vector2 ClosestTileCenter(Vector2 screenCoords)
    {
        Vector2 gridCoords = new()
        {
            X = (int)Math.Floor(screenCoords.X / _gridSettings.TotalTileSize),
            Y = (int)Math.Floor(screenCoords.Y / _gridSettings.TotalTileSize)
        };

        Vector2 CenterTileScreenCoords = (gridCoords * _gridSettings.TotalTileSize) + new Vector2(_gridSettings.TotalTileSize/2);

        return ScreenCoordinateCorrection(CenterTileScreenCoords);
    }

    //corrects coordinates to be inside the playable grid
    private Vector2 ScreenCoordinateCorrection(Vector2 screenCoordinates)
    {   
        //X
        if(screenCoordinates.X > _gridSettings.GridScreenSize)
        {screenCoordinates.X = _gridSettings.GridScreenSize;}
        else if(screenCoordinates.X < _gridSettings.GridOrigin.X)
        {screenCoordinates.X = _gridSettings.GridOrigin.X;}

        //Y
        if(screenCoordinates.Y > _gridSettings.GridScreenSize)
        {screenCoordinates.Y = _gridSettings.GridScreenSize;}
        else if(screenCoordinates.Y < _gridSettings.GridOrigin.Y)
        {screenCoordinates.Y = _gridSettings.GridOrigin.Y;}

        return screenCoordinates;
    }

    public Vector2 ScreenCoordinateCorrection(Vector2 screenCoordinates, Vector2 borderSize)
    {   
        Vector2 availableGridMaxSize = new (_gridSettings.GridScreenSize - _gridSettings.TotalTileSize * borderSize.X, _gridSettings.GridScreenSize - _gridSettings.TotalTileSize * borderSize.Y);
        Vector2 availableGridMinSize = new (_gridSettings.TotalTileSize * borderSize.X, _gridSettings.TotalTileSize * borderSize.Y);
        //X
        if(screenCoordinates.X > availableGridMaxSize.X) {screenCoordinates.X = availableGridMaxSize.X;}
        else if(screenCoordinates.X < availableGridMinSize.X) {screenCoordinates.X = availableGridMinSize.X;}

        //Y
        if(screenCoordinates.Y > availableGridMaxSize.Y) {screenCoordinates.Y = availableGridMaxSize.Y;}
        else if(screenCoordinates.Y < availableGridMinSize.Y) {screenCoordinates.Y = availableGridMinSize.Y;}

        return screenCoordinates;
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
            return GridObject.Empty;
        }
    }

    public void MoveTo(Vector2 currentGridCoords, Vector2 newGridCoords)
    {
        _gridMap[(int)newGridCoords.X, (int)newGridCoords.Y] = _gridMap[(int)currentGridCoords.X, (int)currentGridCoords.Y];
        _gridMap[(int)currentGridCoords.X, (int)currentGridCoords.Y] = GridObject.Empty;
    }

}

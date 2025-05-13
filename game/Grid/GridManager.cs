using Microsoft.Xna.Framework;
using Blok3Game.playerAbilities.Walls;
using Blok3Game.Engine.GameObjects;
using System;

namespace Blok3Game.Grid;
public class GridManager : GameObject
{
    //gridMap
    private GridObject[,] _gridMap;
    public GridObject[,] GridMap => _gridMap;
    private GridSettings _gridSettings = new();

    private Vector2 _coordinateOffSet;

    private WallPlacer _wallPlacer;

    public GridManager(GameObjectList gameObjectList, PlayerInterface playerInterface)
    {
        //Variables
        _coordinateOffSet = new (_gridSettings.TileSize/4 + _gridSettings.TileSpacing/4);

        //wallPlacer
        _wallPlacer = new WallPlacer(this, gameObjectList, playerInterface, 1);
        gameObjectList.Add(_wallPlacer);

        //grid drawing
        TileMapConstructor.ConstructTileMap(gameObjectList, _gridSettings);

        //initializing grid map
        _gridMap = new GridObject[_gridSettings.GridSize * 2 + 1 ,_gridSettings.GridSize * 2 + 1];

        // // TESTCUBE
        // gameObjectList.Add(new TestCube(
        //       GridToScreenCoordinates(new Vector2(0,0)),
        //       this,
        //       _wallPlacer
        //   ));
    }

    public void AddToGrid(Vector2 GridCoordinates, GridObject gridObject)
    {
        _gridMap[(int)GridCoordinates.X,(int)GridCoordinates.Y] = gridObject;
    }


    public Vector2 GridToScreenCoordinates(Vector2 gridCoords)
    {
        return gridCoords * (_gridSettings.TotalTileSize/2) + _gridSettings.GridOrigin;
    }

    public Vector2 ScreenToGridCoordinates(Vector2 screenCoords)
    {
        screenCoords = ScreenCoordinateCorrection(screenCoords + _coordinateOffSet) - _gridSettings.GridOrigin;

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
        screenCoords -= _gridSettings.GridOrigin;

        Vector2 gridCoords = new()
        {
            X = (int)Math.Floor(screenCoords.X / _gridSettings.TotalTileSize),
            Y = (int)Math.Floor(screenCoords.Y / _gridSettings.TotalTileSize)
        };

        Vector2 IntersectionScreenCoords = gridCoords * _gridSettings.TotalTileSize + _gridSettings.GridOrigin;

        return ScreenCoordinateCorrection(IntersectionScreenCoords);
    }

    public Vector2 ClosestTileCenter(Vector2 screenCoords)
    {
        screenCoords -= _gridSettings.GridOrigin;
        Vector2 gridCoords = new()
        {
            X = (int)Math.Floor(screenCoords.X / _gridSettings.TotalTileSize),
            Y = (int)Math.Floor(screenCoords.Y / _gridSettings.TotalTileSize)
        };

        Vector2 CenterTileScreenCoords = (gridCoords * _gridSettings.TotalTileSize) + new Vector2(_gridSettings.TotalTileSize/2) + _gridSettings.GridOrigin;

        return ScreenCoordinateCorrection(CenterTileScreenCoords);
    }

    //corrects coordinates to be inside the playable grid
    private Vector2 ScreenCoordinateCorrection(Vector2 screenCoordinates)
    {   
        Vector2 GridMaxBorderCoords = new Vector2(_gridSettings.GridScreenSize) + _gridSettings.GridOrigin;
      
        //X
        if(screenCoordinates.X > GridMaxBorderCoords.X) {screenCoordinates.X = GridMaxBorderCoords.X;}
        else if(screenCoordinates.X < _gridSettings.GridOrigin.X) {screenCoordinates.X = _gridSettings.GridOrigin.X;}

        //Y
        if(screenCoordinates.Y > GridMaxBorderCoords.Y) {screenCoordinates.Y = GridMaxBorderCoords.Y;}
        else if(screenCoordinates.Y < _gridSettings.GridOrigin.Y) {screenCoordinates.Y = _gridSettings.GridOrigin.Y;}

        return screenCoordinates;
    }

    public Vector2 ScreenCoordinateCorrection(Vector2 screenCoordinates, Vector2 borderSize)
    {   
        Vector2 availableGridMaxCoords = new (_gridSettings.GridScreenSize - _gridSettings.TotalTileSize * borderSize.X, _gridSettings.GridScreenSize - _gridSettings.TotalTileSize * borderSize.Y);
        Vector2 availableGridMinCoords = new (_gridSettings.TotalTileSize * borderSize.X, _gridSettings.TotalTileSize * borderSize.Y);

        availableGridMaxCoords += _gridSettings.GridOrigin;
        availableGridMinCoords += _gridSettings.GridOrigin;

        //X
        if(screenCoordinates.X > availableGridMaxCoords.X) {screenCoordinates.X = availableGridMaxCoords.X;}
        else if(screenCoordinates.X < availableGridMinCoords.X) {screenCoordinates.X = availableGridMinCoords.X;}

        //Y
        if(screenCoordinates.Y > availableGridMaxCoords.Y) {screenCoordinates.Y = availableGridMaxCoords.Y;}
        else if(screenCoordinates.Y < availableGridMinCoords.Y) {screenCoordinates.Y = availableGridMinCoords.Y;}

        return screenCoordinates;
    }

    public bool IsOnGrid(Vector2 screenCoordinates)
    {
        bool IsOnGrid = true;
        //X
        if (screenCoordinates.X > _gridSettings.GridScreenSize + _gridSettings.GridOrigin.X || 
            screenCoordinates.X < _gridSettings.GridOrigin.X) 
            {IsOnGrid = false;}
        //Y
        else if (screenCoordinates.Y > _gridSettings.GridScreenSize + _gridSettings.GridOrigin.Y || 
            screenCoordinates.Y < _gridSettings.GridOrigin.Y) 
            {IsOnGrid = false;}
            
        return IsOnGrid;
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

    public bool IsWallBetween(Vector2 fromGridPos, Vector2 toGridPos)
    {
        Vector2 diff = toGridPos - fromGridPos;

        // make sure positions are 2 units apart in one direction only
        if ((Math.Abs(diff.X) == 2 && diff.Y == 0) || (Math.Abs(diff.Y) == 2 && diff.X == 0))
        {
            // wall position is halfway between
            Vector2 wallPos = fromGridPos + diff * 0.5f;
            return OnTile(wallPos) == GridObject.Wall;
        }

        return false;
    }


}

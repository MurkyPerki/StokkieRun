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
    public readonly GridSettings GridSettings = new();
    public WallDataManager WallDataManager;

    private Vector2 _coordinateOffSet;

    //private WallPlacer _wallPlacer;

    public GridManager(GameObjectList gameObjectList)
    {
        //Variables
        _coordinateOffSet = new(GridSettings.TileSize / 4 + GridSettings.TileSpacing / 4);

        //grid drawing
        TileMapConstructor.ConstructTileMap(gameObjectList, GridSettings);

        //initializing grid map
        _gridMap = new GridObject[GridSettings.GridSize * 2 + 1, GridSettings.GridSize * 2 + 1];

        //WallDataManager for compiling and processsing WallData send and received via datapackets
        WallDataManager = new WallDataManager(this, gameObjectList);

        // //wallPlacer
        // _wallPlacer = new WallPlacer(this, gameObjectList, 2);
        // gameObjectList.Add(_wallPlacer);

        // // TESTCUBE
        // gameObjectList.Add(new TestCube(
        //       GridToScreenCoordinates(new Vector2(0,0)),
        //       this,
        //       _wallPlacer
        //   ));
    }

    // Registers gridObject to the grid. Do this only once for each object.
    public void AddToGrid(Vector2 GridCoordinates, GridObject gridObject)
    {
        _gridMap[(int)GridCoordinates.X,(int)GridCoordinates.Y] = gridObject;
    }


    // Translates gridCoordinates to coordinates on the screen (screencoordinates)
    public Vector2 GridToScreenCoordinates(Vector2 gridCoords)
    {
        return gridCoords * (GridSettings.TotalTileSize/2) + GridSettings.GridOrigin;
    }

    // Translates screenCoordinates to gridCoordinates. 
    public Vector2 ScreenToGridCoordinates(Vector2 screenCoords)
    {
        screenCoords = ScreenCoordinateCorrection(screenCoords + _coordinateOffSet) - GridSettings.GridOrigin;

        Vector2 gridCoords = new()
        {
            X = (int)Math.Floor(screenCoords.X / (GridSettings.TotalTileSize / 2)),
            Y = (int)Math.Floor(screenCoords.Y / (GridSettings.TotalTileSize / 2))
        };

        return gridCoords;
    }

    // Returns the screenCoordinates of the closest intersection node (a node in the center of 4 tiles)
    public Vector2 ClosestIntersection(Vector2 screenCoords)
    {
        screenCoords += _coordinateOffSet * 2;
        screenCoords -= GridSettings.GridOrigin;

        Vector2 gridCoords = new()
        {
            X = (int)Math.Floor(screenCoords.X / GridSettings.TotalTileSize),
            Y = (int)Math.Floor(screenCoords.Y / GridSettings.TotalTileSize)
        };

        Vector2 IntersectionScreenCoords = gridCoords * GridSettings.TotalTileSize + GridSettings.GridOrigin;

        return ScreenCoordinateCorrection(IntersectionScreenCoords);
    }

    // Returns the screenCoordinates of the closest tilecenter
    public Vector2 ClosestTileCenter(Vector2 screenCoords)
    {
        screenCoords -= GridSettings.GridOrigin;
        Vector2 gridCoords = new()
        {
            X = (int)Math.Floor(screenCoords.X / GridSettings.TotalTileSize),
            Y = (int)Math.Floor(screenCoords.Y / GridSettings.TotalTileSize)
        };

        Vector2 CenterTileScreenCoords = (gridCoords * GridSettings.TotalTileSize) + new Vector2(GridSettings.TotalTileSize/2) + GridSettings.GridOrigin;

        return ScreenCoordinateCorrection(CenterTileScreenCoords);
    }

    // Returns closest screenCoordinates inside the grid
    private Vector2 ScreenCoordinateCorrection(Vector2 screenCoordinates)
    {   
        Vector2 GridMaxBorderCoords = new Vector2(GridSettings.GridScreenSize) + GridSettings.GridOrigin;
      
        //X
        if(screenCoordinates.X > GridMaxBorderCoords.X) {screenCoordinates.X = GridMaxBorderCoords.X;}
        else if(screenCoordinates.X < GridSettings.GridOrigin.X) {screenCoordinates.X = GridSettings.GridOrigin.X;}

        //Y
        if(screenCoordinates.Y > GridMaxBorderCoords.Y) {screenCoordinates.Y = GridMaxBorderCoords.Y;}
        else if(screenCoordinates.Y < GridSettings.GridOrigin.Y) {screenCoordinates.Y = GridSettings.GridOrigin.Y;}

        return screenCoordinates;
    }

    // Also returns closest screenCoordinates inside the grid but with extra parameters. 
    // Vector2 X decides how big the tileborder is horizontally and Y the same but vertically
    // Basically adds an extra border relative to the outside of the grid. 
    public Vector2 ScreenCoordinateCorrection(Vector2 screenCoordinates, Vector2 borderSize)
    {   
        Vector2 availableGridMaxCoords = new (GridSettings.GridScreenSize - GridSettings.TotalTileSize * borderSize.X, GridSettings.GridScreenSize - GridSettings.TotalTileSize * borderSize.Y);
        Vector2 availableGridMinCoords = new (GridSettings.TotalTileSize * borderSize.X, GridSettings.TotalTileSize * borderSize.Y);

        availableGridMaxCoords += GridSettings.GridOrigin;
        availableGridMinCoords += GridSettings.GridOrigin;

        //X
        if(screenCoordinates.X > availableGridMaxCoords.X) {screenCoordinates.X = availableGridMaxCoords.X;}
        else if(screenCoordinates.X < availableGridMinCoords.X) {screenCoordinates.X = availableGridMinCoords.X;}

        //Y
        if(screenCoordinates.Y > availableGridMaxCoords.Y) {screenCoordinates.Y = availableGridMaxCoords.Y;}
        else if(screenCoordinates.Y < availableGridMinCoords.Y) {screenCoordinates.Y = availableGridMinCoords.Y;}

        return screenCoordinates;
    }

    // screenCoordinates go in, bool comes out (returns true or false based on if the given screenCoordinates are inside the grid)
    public bool IsOnGrid(Vector2 screenCoordinates)
    {
        bool IsOnGrid = true;
        //X
        if (screenCoordinates.X > GridSettings.GridScreenSize + GridSettings.GridOrigin.X || 
            screenCoordinates.X < GridSettings.GridOrigin.X) 
            {IsOnGrid = false;}
        //Y
        else if (screenCoordinates.Y > GridSettings.GridScreenSize + GridSettings.GridOrigin.Y || 
            screenCoordinates.Y < GridSettings.GridOrigin.Y) 
            {IsOnGrid = false;}
            
        return IsOnGrid;
    }

    // Returns the object on given gridNode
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

    // Moves and object from one gridCoordinate to another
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

    public bool IsPlayerBetween(Vector2 fromGridPos, Vector2 toGridPos)
    {
        Vector2 diff = toGridPos - fromGridPos;

        if ((Math.Abs(diff.X) == 2 && diff.Y == 0) || (Math.Abs(diff.Y) == 2 && diff.X == 0))
        {
            Vector2 between = fromGridPos + diff * 0.5f;
            GridObject obj = OnTile(between);

            return obj == GridObject.Player1 || obj == GridObject.Player2;
        }

        return false;
    }
}

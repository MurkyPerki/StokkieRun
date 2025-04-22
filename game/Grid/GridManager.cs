using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.IO;
using Blok3Game.playerAbilities.Walls;
using Blok3Game.Engine.GameObjects;

namespace Blok3Game.Grid;
public class GridManager : GameObject
{
    private GameObject[,] _gridMatrix;

    public GameObject[,] GridMatrix => _gridMatrix;
    private GridSettings gridSettings = new GridSettings ();
    public GridManager(GameObjectList gameObjectList)
    {
        TileMapConstructor.ConstructTileMap(gameObjectList, gridSettings);
        
        //wallManager
        gameObjectList.Add(new WallManager(
            new Vector2(0,0), 
            gridSettings.TileSpacing, 
            gridSettings.TileSize, 
            gridSettings.NumTilesPerRow, 
            gameObjectList));


        // gameObjectList.Add(new TestCube(
        //      GetScreenCoord(new Vector2(2,2))
        //  ));
    }


    public Vector2 GetScreenCoord(Vector2 GridCoord)
    {
        return (GridCoord * (gridSettings.TileSize/2 + gridSettings.TileSpacing/2));// + new Vector2(gridSettings.TileSize/2);
    }








}
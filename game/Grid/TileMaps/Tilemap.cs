using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.IO;
using Blok3Game.playerAbilities.Walls;
using Blok3Game.Engine.GameObjects;
namespace Blok3Game.Grid;

public class Tilemap : SpriteGameObject
{
    private Dictionary<Vector2, int> tiles;

    private GridSettings _gridSettings = new ();
    private int _tileSize;
    private int _numTilesPerRow;
    private int _pixelsPerTile;
    private int _spacing; 
    
    public Tilemap(string assetName, string mapFilePath, int tileSize, int tileSpacing, int numTilesPerRow, int pixelsPerTile) : base(assetName)
    {
        _tileSize = tileSize;
        _numTilesPerRow = numTilesPerRow;
        _pixelsPerTile = pixelsPerTile;
        _spacing = tileSpacing;
        tiles = LoadMap(mapFilePath);
    }
    
    public Dictionary<Vector2, int> Tiles
    {
        get { return tiles; }
    }
    
    private Dictionary<Vector2, int> LoadMap(string filepath)
    {
        Dictionary<Vector2, int> result = new();
        StreamReader reader = new(filepath);
        int y = 0;
        string line;
        while((line = reader.ReadLine()) != null)
        {
            string[] items = line.Split(',');
            for (int x = 0; x < items.Length; x++)
            {
                if (int.TryParse(items[x], out int value))
                {
                    if (value > -1) {
                        result[new Vector2(x, y)] = value;
                    }
                }
            }
            y++;
        }
        return result;
    }
    
    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        foreach (var item in tiles)
        {
            Rectangle drect = new(
                ((int)item.Key.X * (_tileSize + _spacing)) + (int)_gridSettings.GridOrigin.X,
                (int)item.Key.Y * (_tileSize + _spacing) + (int)_gridSettings.GridOrigin.Y,
                _tileSize,
                _tileSize
            );
            int x = item.Value % _numTilesPerRow;
            int y = item.Value / _numTilesPerRow;
            Rectangle src = new(
                x * _pixelsPerTile,
                y * _pixelsPerTile,
                _pixelsPerTile,
                _pixelsPerTile
            );
            spriteBatch.Draw(sprite.Sprite, drect, src, Color.White);
        }
    }
}

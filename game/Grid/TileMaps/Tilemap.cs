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

    private int _tileSize;
    private int _numTilesPerRow;
    private int _pixelPerTile;
    private int _spacing; 
    
    public Tilemap(string assetName, string mapFilePath, int tileSize, int tileSpacing, int numTilesPerRow, int pixelPerTile) : base(assetName)
    {
        _tileSize = tileSize;
        _numTilesPerRow = numTilesPerRow;
        _pixelPerTile = pixelPerTile;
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
    
    public int TileSize
    {
        get { return _tileSize; }
    }
    
    public int Spacing
    {
        get { return _spacing; }
        set { _spacing = value; }
    }
    
    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        foreach (var item in tiles)
        {
            Rectangle drect = new(
                (int)item.Key.X * (_tileSize + _spacing),
                (int)item.Key.Y * (_tileSize + _spacing),
                _tileSize,
                _tileSize
            );
            int x = item.Value % _numTilesPerRow;
            int y = item.Value / _numTilesPerRow;
            Rectangle src = new(
                x * _pixelPerTile,
                y * _pixelPerTile,
                _pixelPerTile,
                _pixelPerTile
            );
            spriteBatch.Draw(sprite.Sprite, drect, src, Color.White);
        }
    }
}

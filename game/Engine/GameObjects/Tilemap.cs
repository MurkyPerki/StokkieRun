using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.IO;
using Blok3Game.playerAbilities.Walls;
namespace Blok3Game.Engine.GameObjects
{
    public class Tilemap : SpriteGameObject
    {
        private Dictionary<Vector2, int> tiles;
        private int tilesize;
        private int numTilesPerRow;
        private int pixelPerTile;
        private int spacing; 
        
        public Tilemap(string assetName, string mapFilePath, int tilesize, int tileSpacing, int numTilesPerRow, int pixelPerTile) : base(assetName)
        {
            this.tilesize = tilesize;
            this.numTilesPerRow = numTilesPerRow;
            this.pixelPerTile = pixelPerTile;
            spacing = tileSpacing;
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
            get { return tilesize; }
        }
        
        public int Spacing
        {
            get { return spacing; }
            set { spacing = value; }
        }
        
        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            foreach (var item in tiles)
            {
                Rectangle drect = new(
                    (int)item.Key.X * (tilesize + spacing),
                    (int)item.Key.Y * (tilesize + spacing),
                    tilesize,
                    tilesize
                );
                int x = item.Value % numTilesPerRow;
                int y = item.Value / numTilesPerRow;
                Rectangle src = new(
                    x * pixelPerTile,
                    y * pixelPerTile,
                    pixelPerTile,
                    pixelPerTile
                );
                spriteBatch.Draw(sprite.Sprite, drect, src, Color.White);
            }
        }
    }
}
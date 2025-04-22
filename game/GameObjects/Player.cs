using Microsoft.Xna.Framework;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.GameObjects;
using System.Runtime.CompilerServices;

namespace Blok3Game.GameObjects
{

    public class Player : SpriteGameObject
    {
        private Tilemap field;

        public Player(string assetName, Tilemap field, Point startCell, int layer = 1) : base(assetName, layer)
        {
            this.field = field;
            Origin = new Vector2(Sprite.Width, Sprite.Height) * 0.5f;
            Scale = (float)field.TileSize / Sprite.Width;
            Position = CellToWorld(startCell)
                + new Vector2(field.TileSize + field.Spacing, field.TileSize + field.Spacing) * 0.5f;
        }

        public override void HandleInput(InputHelper inputHelper)
        {
            base.HandleInput(inputHelper);

            if (!inputHelper.MouseLeftButtonPressed) return; 
  
            Vector2 Mouse = inputHelper.MousePosition;
            float cellWidth = field.TileSize + field.Spacing;
            int x = (int)(Mouse.X / cellWidth);
            int y = (int)(Mouse.Y / cellWidth);


            if (!field.Tiles.ContainsKey(new Vector2(x, y))) return;

            Position = new Vector2
            ((x + 0.5f) * cellWidth,
            (y + 0.5f) * cellWidth
            );


        }

        private Vector2 CellToWorld(Point cell)
        {
            return new Vector2(
                cell.X * (field.TileSize + field.Spacing),
                cell.Y * (field.TileSize + field.Spacing)
            );
        }
    }
}






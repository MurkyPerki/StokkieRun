using System;
using Microsoft.Xna.Framework;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Grid;


namespace Blok3Game.GameObjects
{

    public class Player : SpriteGameObject
    {
        public event Action<Player> OnMoved;
        private GridSettings field;
        

        public Player(string assetName, GridSettings field, Point startCell, int layer = 1) : base(assetName, layer)
        {
            this.field = field;

            // start position and scaling etc.
            Origin = new Vector2(Sprite.Width, Sprite.Height) * 0.5f;
            Scale = (float)field.TileSize / Sprite.Width;
            Position = CellToWorld(startCell)
                + new Vector2(field.TileSize + field.TileSpacing, field.TileSize + field.TileSpacing) * 0.5f;
        }

        public override void HandleInput(InputHelper inputHelper)
        {
            base.HandleInput(inputHelper);

            // only work on a new mouse click/input
            if (!inputHelper.MouseLeftButtonPressed) return; 
  
            // calculates wich grid cell the mouse was on
            Vector2 Mouse = inputHelper.MousePosition;
            float cellWidth = field.TileSize + field.TileSpacing;
            int x = (int)(Mouse.X / cellWidth);
            int y = (int)(Mouse.Y / cellWidth);

            //speler kan max 1 tile ver bewegen en alleen orthogonaal
            int currentX = (int)(Position.X / cellWidth);
            int currentY = (int)(Position.Y / cellWidth);

            int deltaX = Math.Abs(x - currentX);
            int deltaY = Math.Abs(y - currentY);

            bool isOneStep = (deltaX == 1 && deltaY == 0) || (deltaX == 0 && deltaY == 1);
            if (!isOneStep) return;

            // makes sure mouse input outside the play area doesnt work
            //if (!field.Tiles.ContainsKey(new Vector2(x, y))) return;

            Position = new Vector2
            ((x + 0.5f) * cellWidth,
            (y + 0.5f) * cellWidth
            );
            
            // signal that the player has moved.
             OnMoved?.Invoke(this);

        }

        private Vector2 CellToWorld(Point cell)
        {
            //helper function the converts cell cords into screen/world pixels
            // including TileSpacing and size
            return new Vector2(
                cell.X * (field.TileSize + field.TileSpacing),
                cell.Y * (field.TileSize + field.TileSpacing)
            );
        }
    }
}






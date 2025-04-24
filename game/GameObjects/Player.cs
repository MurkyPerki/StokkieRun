using System;
using Microsoft.Xna.Framework;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.GameObjects;


namespace Blok3Game.GameObjects
{

    public class Player : SpriteGameObject
    {
        public event Action<Player> OnMoved;
        private Tilemap _field;
        

        public Player(string assetName, Tilemap _field, Point startCell, int layer = 1) : base(assetName, layer)
        {
            this._field = _field;

            // start position and scaling etc.
            Origin = new Vector2(Sprite.Width, Sprite.Height) * 0.5f;
            Scale = (float)_field.TileSize / Sprite.Width;
            Position = CellToWorld(startCell)
                + new Vector2(_field.TileSize + _field.Spacing, _field.TileSize + _field.Spacing) * 0.5f;
        }

        public override void HandleInput(InputHelper inputHelper)
        {
            base.HandleInput(inputHelper);

            // only work on a new mouse click/input
            if (!inputHelper.MouseLeftButtonPressed) return; 
  
            // calculates wich grid cell the mouse was on
            Vector2 Mouse = inputHelper.MousePosition;
            float cellWidth = _field.TileSize + _field.Spacing;
            int x = (int)(Mouse.X / cellWidth);
            int y = (int)(Mouse.Y / cellWidth);

            // makes sure mouse input outside the play area doesnt work
            if (!_field.Tiles.ContainsKey(new Vector2(x, y))) return;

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
            // including spacing and size
            return new Vector2(
                cell.X * (_field.TileSize + _field.Spacing),
                cell.Y * (_field.TileSize + _field.Spacing)
            );
        }
    }
}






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
        private readonly GridSettings _field;
        private readonly GridManager _grid; 
        

        public Player(string assetName, GridManager grid,  Point startCell, int layer = 1) : base(assetName, layer)
        {
            _field = grid.Settings;
            _grid  = grid;

            // start position and scaling etc.
            Origin = new Vector2(Sprite.Width, Sprite.Height) * 0.5f;
            Scale = (float)_field.TileSize / Sprite.Width;

            Vector2 startScreen = _grid.GridToScreenCoordinates(startCell.ToVector2());
            Position = _grid.ClosestTileCenter(startScreen);
        }

        public override void HandleInput(InputHelper inputHelper)
        {
            base.HandleInput(inputHelper);

            // only work on a new mouse click/input
            if (!inputHelper.MouseLeftButtonPressed) 
            {
                return;  
            }
                
  
            // calculates wich grid cell the mouse was on
            Vector2 mouse = inputHelper.MousePosition;

            if (!_grid.IsOnGrid(mouse))
            {
                 return;
            }
           
             Position = _grid.ClosestTileCenter(mouse);

            // signal that the player has moved.
             OnMoved?.Invoke(this);

        }

        private Vector2 CellToWorld(Point cell)
        {
            //helper function the converts cell cords into screen/world pixels
            // including TileSpacing and size
            return new Vector2(
                cell.X * (_field.TileSize + _field.TileSpacing),
                cell.Y * (_field.TileSize + _field.TileSpacing)
            );
        }
    }
}






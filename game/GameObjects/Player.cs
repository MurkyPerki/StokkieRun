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
        private readonly GridSettings _gridsettings;
        private readonly GridManager _gridManager; 
        

        public Player(string assetName, GridManager gridManager,  Point startCell, int layer = 1) : base(assetName, layer)
        {
            _gridsettings = gridManager.GridSettings;
            _gridManager  = gridManager;

            // start position and scaling etc.
            Origin = new Vector2(Sprite.Width, Sprite.Height) * 0.5f;
            Scale = (float)_gridsettings.TileSize / Sprite.Width;

            Vector2 startScreen = _gridManager.GridToScreenCoordinates(startCell.ToVector2());
            Position = _gridManager.ClosestTileCenter(startScreen);
        }

        public override void HandleInput(InputHelper inputHelper)
        {
            
            // only work on a new mouse click/input
            if (!inputHelper.MouseLeftButtonPressed) 
            {
                return;  
            }
                
  
            // calculates wich gridManager cell the mouse was on
            Vector2 mouse = inputHelper.MousePosition;

            if (!_gridManager.IsOnGrid(mouse))
            {
                 return;
            }
           
             Position = _gridManager.ClosestTileCenter(mouse);

            //* signal that the player has moved.
             OnMoved?.Invoke(this);

        }

        // private Vector2 CellToWorld(Point cell)
        // {
        //     //helper function the converts cell cords into screen/world pixels
        //     // including TileSpacing and size
        //     return new Vector2(
        //         cell.X * (_gridsettings.TileSize + _gridsettings.TileSpacing),
        //         cell.Y * (_gridsettings.TileSize + _gridsettings.TileSpacing)
        //     );
        // }
    }
}






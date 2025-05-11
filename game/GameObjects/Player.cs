using System;
using Microsoft.Xna.Framework;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Grid;


namespace Blok3Game.GameObjects
{

    public class Player : SpriteGameObject
    {
        public event Action OnMoved;
        private readonly GridSettings _gridsettings;
        private readonly GridManager _gridManager; 
        private TurnManager turnManager;
        

        public Player(string assetName, GridManager gridManager,  Point startCell, TurnManager turnManager, int layer = 1) : base(assetName, layer)
        {
            _gridsettings = gridManager.GridSettings;
            _gridManager  = gridManager;
            this.turnManager = turnManager;

            // start position and scaling etc.
            Origin = new Vector2(Sprite.Width, Sprite.Height) * 0.5f;
            Scale = (float)_gridsettings.TileSize / Sprite.Width;

            Vector2 startScreen = _gridManager.GridToScreenCoordinates(startCell.ToVector2());
            Position = _gridManager.ClosestTileCenter(startScreen);
        }


        private bool IsMyTurn()
        {
            return _turns.GetCurrentPlayer() == this;
        }

        public override void HandleInput(InputHelper inputHelper)
        {
            
            
        }

      
    }
}






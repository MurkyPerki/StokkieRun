using System;
using Microsoft.Xna.Framework;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.GameObjects;
using Blok3Game.GameObjects;
using Blok3Game.Grid;


namespace Blok3Game.GameObjects
{

    public class Player : SpriteGameObject
    {
        public event Action OnMoved;


        private readonly TurnManager _turnManager;
        private readonly GridManager _gridManager; 
    
        

        public Player(string assetName, GridManager gridManager,  Point startCell, TurnManager turnManager, int layer = 1) : base(assetName, layer)
        {
           
            _gridManager  = gridManager;
            _turnManager = turnManager;

            // start position and scaling etc.
            Origin = new Vector2(Sprite.Width, Sprite.Height) * 0.5f;
            Scale = (float)_gridManager.GridSettings.TileSize / Sprite.Width;

            Vector2 startScreen = _gridManager.GridToScreenCoordinates(startCell.ToVector2());
            Position = _gridManager.ClosestTileCenter(startScreen);
        }


        private bool IsMyTurn()
        {
            return _turnManager.GetCurrentPlayer() == this;
        }


        public bool TryMoveTo(Vector2 gridCell)
        {
            /* only allow when its the players turn and when he has enough AP,
            also checks if the Cell is empty. and then moves the player. finally spends the AP*/
            if (_turnManager.GetCurrentPlayer() != this)
                return false;

           
            if (!_turnManager.CanPerform(ActionType.Move))
                return false;
            
            if (_gridManager.OnTile(gridCell) != GridObject.Empty)
                return false;

          
            Position = _gridManager.ClosestTileCenter(
                _gridManager.GridToScreenCoordinates(gridCell)
            );
            OnMoved?.Invoke();

            _turnManager.TrySpendAp(ActionType.Move);
            return true;
        }

    }
}






using System;
using Microsoft.Xna.Framework;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.GameObjects;
using Blok3Game.GameObjects;
using Blok3Game.Grid;
using Blok3Game.playerAbilities.Walls;
using Microsoft.Xna.Framework.Input;



namespace Blok3Game.GameObjects
{

    public class Player : SpriteGameObject
    {

        // Ap left in current player turn get and set
        public int ActionPoints { get; private set;}

        // this is for whenever the ap changes, you can use this for ui for example
        public event Action<int> OnApChanged;
        public event Action<Vector2> OnPlayerMoved;
        public string Name { get; set; } = "PLAYER";

        private readonly TurnManager _turnManager;
        private readonly GridManager _gridManager; 
        private KeyboardState previousKeyboardState;

        
        

        public Player(string assetName, GridManager gridManager,  Point startCell, TurnManager turnManager, int layer = 1) : base(assetName, layer)
        {
           
            _gridManager  = gridManager;
            _turnManager = turnManager;

            // assign this instance to the turn manager 
            _turnManager.RegisterPlayer(this);

            // start position and scaling etc.
            Origin = new Vector2(Sprite.Width, Sprite.Height) * 0.5f;
            Scale = (float)_gridManager.GridSettings.TileSize / Sprite.Width;

            Position = _gridManager.ClosestTileCenter(_gridManager.GridToScreenCoordinates(startCell.ToVector2()));
            previousKeyboardState = Keyboard.GetState();
        }


        public void StartTurn(int ap)
        {
            ActionPoints = ap;
            OnApChanged?.Invoke(ActionPoints);
        }


        // just helper, checks cost, removes and acts ap event, also ends turn on zero ap 
        private bool TrySpendAp(int cost)
        {
            if (ActionPoints < cost)
                return false;
            
            ActionPoints -= cost;
            OnApChanged?.Invoke(ActionPoints);

            if(ActionPoints == 0)
                _turnManager.EndTurn();

            return true;
        }

        public override void HandleInput(InputHelper inputHelper)
        {

             if (_turnManager.CurrentPlayer != this)
                return;
                
            base.HandleInput(inputHelper);

           
            
            KeyboardState currentKeyboardState = Keyboard.GetState();
            
            // track movement
            Vector2 movement = Vector2.Zero;
            bool tryMove = false;
            
            // detect arrow key presses 
            if (currentKeyboardState.IsKeyDown(Keys.Up) && !previousKeyboardState.IsKeyDown(Keys.Up))
            {
                movement = new Vector2(0, -1);
                tryMove = true;
            }
            else if (currentKeyboardState.IsKeyDown(Keys.Down) && !previousKeyboardState.IsKeyDown(Keys.Down))
            {
                movement = new Vector2(0, 1);
                tryMove = true;
            }
            else if (currentKeyboardState.IsKeyDown(Keys.Left) && !previousKeyboardState.IsKeyDown(Keys.Left))
            {
                movement = new Vector2(-1, 0);
                tryMove = true;
            }
            else if (currentKeyboardState.IsKeyDown(Keys.Right) && !previousKeyboardState.IsKeyDown(Keys.Right))
            {
                movement = new Vector2(1, 0);
                tryMove = true;
            }
            
            // move if arrow key was pressed
            if (tryMove)
            {
                // get current grid position
                Vector2 currentGridPos = _gridManager.ScreenToGridCoordinates(Position);
                
                // calculate new grid position
                Vector2 newGridPos = currentGridPos + movement * 2;

                // makes sure there is no out of bounds crash
                if (!IsWithinGridBounds(newGridPos))
                    return;
                
                // only move if theres no wall between positions 
                bool targetIsPlayer = (_gridManager.OnTile(newGridPos) == GridObject.Player1 || 
                                    _gridManager.OnTile(newGridPos) == GridObject.Player2);

                if (!_gridManager.IsWallBetween(currentGridPos, newGridPos) &&
                    !targetIsPlayer)
                {
                    // calculate the screen position for the new grid position
                    Vector2 newScreenPos = _gridManager.GridToScreenCoordinates(newGridPos);
                    Vector2 targetPosition = _gridManager.ClosestTileCenter(newScreenPos);

                    Position = targetPosition;

                    // update the grid
                    GridObject playerType = (this.Id != null && this.Id.Contains("1")) ?
                        GridObject.Player1 : GridObject.Player2;

                    _gridManager.AddToGrid(newGridPos, playerType);
                    _gridManager.AddToGrid(currentGridPos, GridObject.Empty);

                    OnPlayerMoved?.Invoke(newGridPos);
                
                }
            }
            
            // update the previous keyboard state
            previousKeyboardState = currentKeyboardState;
        }

        // preven IndexOutOfRangeException when moving to the edge of the grid
        private bool IsWithinGridBounds(Vector2 gridCoord)
        {
            int x = (int)gridCoord.X;
            int y = (int)gridCoord.Y;

            return x >= 0 && y >= 0 &&
                x < _gridManager.GridMap.GetLength(0) &&
                y < _gridManager.GridMap.GetLength(1);
        }

        public bool TryMoveTo(Vector2 gridCell)
        {
            if(_turnManager.CurrentPlayer != this)
                return false;

            if (!_gridManager.OnTile(gridCell).Equals(GridObject.Empty))
                return false;

            if (!TrySpendAp(1))
                return false;

            Position = _gridManager.ClosestTileCenter(_gridManager.GridToScreenCoordinates(gridCell));
                return true;
        }

        public void SetPosition(Vector2 gridpos)
        {
            Position = _gridManager.ClosestTileCenter(_gridManager.GridToScreenCoordinates(gridpos));
        }

        public bool TryPlaceWall(Vector2 gridCell, WallRotation rotation)
        {
            if (_turnManager.CurrentPlayer != this)
                return false;

            if (!TrySpendAp(1))
                return false;

            return true;

        }


    }
}






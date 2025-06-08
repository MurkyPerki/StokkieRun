using System;
using Microsoft.Xna.Framework;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Grid;
using Blok3Game.playerAbilities.Walls;
using Microsoft.Xna.Framework.Input;
using Blok3Game.Engine.SocketIOClient;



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

            //this.id = userId;

            // assign this instance to the turn manager 
            //_turnManager.RegisterPlayer(this);

            // OnPlayerMoved += (newGridPos) =>
            // {
            //     var packet = new PlayerMovePacket((int)newGridPos.X, (int)newGridPos.Y, SocketClient.Instance.UserId, SocketClient.Instance.RoomId);
            //     SocketClient.Instance.SendDataPacket(packet);
            // };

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
        }

        public bool TryMoveTo(Vector2 gridCell)
        {
            if (_turnManager.CurrentPlayer != this)
                return false;

            if (_gridManager.OnTile(gridCell) != GridObject.Empty)
                return false;
            
            Position = _gridManager.ClosestTileCenter(_gridManager.GridToScreenCoordinates(gridCell));
            
            if (!TrySpendAp(1))
                return false;

            OnPlayerMoved?.Invoke(gridCell);
            
            int y = (int)gridCell.Y;

            if ((Name == "PLAYER 1" && y == 3) || (Name == "PLAYER 2" && y == 19))
            {
                if (GameEnvironment.GameStateManager.CurrentGameState is GameStates.GameState gameState)
                {
                    gameState.EndGame(Name == "PLAYER 1" ? "Player 1" : "Player 2");
                }
            }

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






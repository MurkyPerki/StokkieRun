using System;
using Blok3Game.Engine.Helpers;
using Blok3Game.GameObjects;
using Blok3Game.Grid;
using Blok3Game.playerAbilities.Walls;
using Stokkies.TurnSystem;  


namespace Blok3Game.GameStates
{



    public class InputHandler
    {
        
        //different modes
        private enum InputMode { Move, PlaceWall}
        private InputMode _currentMode = InputMode.Move;


        private readonly TurnManager _turnManager;
        private readonly Player _player1, _player2;
        private readonly WallManager _wallManager;
        private readonly PlayerInterface _playerInterface;
    


        public InputHandler( TurnManager turnManager, Player player1, Player player2, WallManager wallManager, PlayerInterface playerInterface)
        {
            _turnManager = turnManager;
            _player1 = player1;
            _player2 = player2;
            _wallManager = wallManager;
            _playerInterface = playerInterface;
        }

        public void  ActivateMoveMode()
        {
            _currentMode  = InputMode.Move;
        }

        public void ActivateWallMode() 
        {
            _currentMode = InputMode.PlaceWall;
        }

        public void HandleAll(InputHelper inputHelper)
        {
            _playerInterface.HandleInput(inputHelper);


            //! quick little key test switching modes REMOVE LATER

            if (inputHelper.KeyPressed(Microsoft.Xna.Framework.Input.Keys.M))
                 ActivateMoveMode();
            if (inputHelper.KeyPressed(Microsoft.Xna.Framework.Input.Keys.R))
                ActivateWallMode();

            if (_currentMode == InputMode.Move)
            {
                handleMovement(inputHelper);
            }
            else
            {
                HandleWallPlacement(inputHelper);
            }
            
            //place later things like dash etc..
        }

        //* helper methods
        private void handleMovement(InputHelper inputHelper)
        {
            if (_turnManager.CurrentUser == TurnUser.Player1 && 
            _turnManager.CanPerform(ActionType.Move))
            {
                _player1.HandleInput(inputHelper);
            }
            else if (_turnManager.CurrentUser == TurnUser.Player2 && 
            _turnManager.CanPerform(ActionType.Move))
            {
                _player2.HandleInput(inputHelper);
            }
        }

        private void HandleWallPlacement(InputHelper inputHelper)
        {
            if (_turnManager.CurrentUser == TurnUser.Player1 && 
            _turnManager.CanPerform(ActionType.PlaceWall))
            {
                _wallManager.HandleInput(inputHelper);
            }
            else if (_turnManager.CurrentUser == TurnUser.Player2 && 
            _turnManager.CanPerform(ActionType.PlaceWall))
            {
                _wallManager.HandleInput(inputHelper);
            }
        }

    }
}
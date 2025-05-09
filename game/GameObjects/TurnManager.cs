

using System;
using System.Collections.Generic;
using Blok3Game.Engine.Helpers;


namespace Stokkies.TurnSystem
{
// this class will only manage who's turn it is and how many ap points are left in that turn.
// separate two enums to prevent mistakes. actions and whos turn it is.
    public enum TurnUser
    {
        Player1,
        Player2

        // add more when we think of more.
    }

    public enum ActionType
    {
        Move,
        PlaceWall

        // add more when we think of more.
    }

    public class TurnManager
    {

        private TurnUser _currentUser;
        private readonly Dictionary<TurnUser,int> _maxAp;
        private readonly Dictionary<ActionType,int> _actionCosts;
        private int _currentAp;

        // player whos turn it is atm and how much AP the player has left
        public TurnUser CurrentUser{ get{return _currentUser; }}
        public int CurrentAp{get{return _currentAp; }}


    
        //* Constructor Starts here
        public TurnManager(int p1MaxAp, int p2MaxAp)
        {

            // cost and How many ap points
            _maxAp = new Dictionary<TurnUser, int> 
            {
                {TurnUser.Player1, p1MaxAp},
                {TurnUser.Player2, p2MaxAp}
            };

            _actionCosts = new Dictionary<ActionType, int>
            {
                {ActionType.Move, 2},
                {ActionType.PlaceWall, 2}
            };

            Start(); // starts off with player1

        }


        //! ends the current turn (you can link this to ui)
        public void EndTurn()
        {
            Console.WriteLine($"turnManager: ending turn for {_currentUser}");
            if (CurrentUser == TurnUser.Player1)
            {
                _currentUser = TurnUser.Player2;
            } 
            else
            {
                _currentUser = TurnUser.Player1;
            }
        
            BeginTurn();
        }


        public bool CanPerform(ActionType action)
        {
        return _currentAp >= _actionCosts[action];
        }

        public bool TrySpendAp(ActionType action)
        {   
            
            int cost = _actionCosts[action];
            Console.WriteLine($"TurnManager trying to buy {action}");

            // enough ap check
            if (cost > _currentAp){
                Console.WriteLine($"TurnManager: Not enugh Ap points for {action}");
                return false;
            }

            //use and if we dont have nay left end turn
            //TODO link the end turn to the ui 
            _currentAp -= cost;

            if (_currentAp <= 0){
                Console.WriteLine($"{_currentAp}: bought {action}");
                EndTurn();
            }
            
            return true;
        }

        
        public void Start()
        {
            _currentUser = TurnUser.Player1;
            BeginTurn();
        }


        private void BeginTurn()
        {
            _currentAp = _maxAp[_currentUser];
            // TODO maybe an event for ui etc

            Console.WriteLine($"TurnManager: Starting turn for {_currentUser}");
        }


   
    }
}
    

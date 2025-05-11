
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using Microsoft.Xna.Framework;

namespace Blok3Game.GameObjects
{

public enum ActionType {Move = 1, PlaceWall = 1}

public class TurnManager
{

    private readonly List<Player> _players = new();
    private readonly Dictionary<Player, int> _ap = new();
    private int _currentPlayerIndex = 0;
    private readonly int _startingAp;


        public TurnManager(int startingAp)
        {
            _startingAp = startingAp;
        }

        public void RegisterPlayer(Player player)
        {
            _players.Add(player);
            _ap[player] = _startingAp;
        }

        public Player GetCurrentPlayer()
        {
            return _players[_currentPlayerIndex];
        }

        public bool CanPerform(ActionType cost)
        {
            return _ap[GetCurrentPlayer()] >= (int)cost;
        }

        public bool TrySpendAp(ActionType cost)
        {
            if (!CanPerform(cost)) 
            {
                return false;
            }

            _ap[GetCurrentPlayer()] -= (int)cost;

            if (_ap[GetCurrentPlayer()] <= 0)
            {
                EndTurn();
            }

            return true;
        }

        private void EndTurn()
        {
            _currentPlayerIndex = (_currentPlayerIndex + 1) % _players.Count;
            _ap[GetCurrentPlayer()] = _startingAp; // reset ap
        }


    }

}


using System;
using System.Collections.Generic;
using System.Linq;

namespace Blok3Game.GameObjects
{
public class TurnManager
{

    private readonly List<Player> _players = new();
    private int _currentPlayerIndex;
    private readonly int _startingAp;

    // using this when we swtich to a new player
    public event Action<Player> OnTurnChanged;



        public TurnManager(int startingAp)
        {
            _startingAp = startingAp;
        }

        public void RegisterPlayer(Player player)
        {
            _players.Add(player);
        }


        // getter to see which player is active right neow
        public Player CurrentPlayer
        {
           get
           {
            return _players[_currentPlayerIndex];
           }
        }


        public void StartFirstTurn()
        {
            // randomize start player
            Random random = new Random();
            _currentPlayerIndex = random.Next(_players.Count);

            CurrentPlayer.StartTurn(_startingAp);

            // tells us which player is active on turn start.
            OnTurnChanged?.Invoke(CurrentPlayer);
        }

        public void EndTurn()
        {
            _currentPlayerIndex = (_currentPlayerIndex + 1) % _players.Count;
            CurrentPlayer.StartTurn(_startingAp);
            OnTurnChanged?.Invoke(CurrentPlayer);
        }


    }

}

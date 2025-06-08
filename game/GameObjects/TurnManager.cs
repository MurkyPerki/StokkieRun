
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Numerics;
using Blok3Game.Engine.SocketIOClient;
using BaseProject;

namespace Blok3Game.GameObjects
{
public class TurnManager
{

    private readonly List<Player> _players = new();
    //private Player _player;
    private int _currentPlayerIndex;
    private Player _player1;
    private readonly int _startingAp;
    public IReadOnlyList<Player> Players => _players;

    // using this when we swtich to a new player
        public event Action<Player> OnTurnChanged;



        public TurnManager(int startingAp, Player player)
        {
            _startingAp = startingAp;
            _player1 = player;
            Random random = new();
            int temp = random.Next(1, 2);
            
        }

        // public void RegisterPlayer(Player player)
        // {
        //     _players.Add(player);
            
            
        // }


        // getter to see which player is active right neow
        public Player CurrentPlayer
        {
           get
           {
            return _players[_currentPlayerIndex];
           }
        }

        /*private void HandlePlayerMoved(Vector2 newGridPos)
        {
            var currentPlayer = CurrentPlayer;
            var packet = new PlayerMovePacket((int)newGridPos.X, (int)newGridPos.Y, currentPlayer.Id);
            SocketClient.Instance.SendDataPacket(packet);

        }*/ //leaving this here for now, maybe it can be of use later

        public void StartFirstTurn()
        {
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


using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Numerics;
using Blok3Game.Engine.SocketIOClient;
using BaseProject;
using Blok3Game.Engine.JSON;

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

            if (BaseProject.Game.RoomHost == true)
            {
                Random random = new();
                bool thisInstanceStarts = random.Next(2) == 0;
                //bool youStartGame = ;
                SocketClient.Instance.SendDataPacket(new StartGameData(!thisInstanceStarts, SocketClient.Instance.RoomId, SocketClient.Instance.UserId));
            }
            
            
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
            _player1.StartTurn(_startingAp);

            // tells us which player is active on turn start.
            //OnTurnChanged?.Invoke(CurrentPlayer);
        }

        public void EndTurn()
        {
            //_currentPlayerIndex = (_currentPlayerIndex + 1) % _players.Count;
            _player1.StartTurn(_startingAp);
            //OnTurnChanged?.Invoke(CurrentPlayer);

        }


    }

}

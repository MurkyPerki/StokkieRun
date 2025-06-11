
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
        public Player LocalPlayer;
        private readonly int _startingAp;
        public IReadOnlyList<Player> Players => _players;
        private bool _thisInstanceTurn = false;
        private PlayerInterface _playerInterface;

        // using this when we swtich to a new player
        public event Action<Player> OnTurnChanged;



        public TurnManager(int startingAp, PlayerInterface playerInterface) : base()
        {
            _startingAp = startingAp;
            _playerInterface = playerInterface;
        }

        public void RegisterPlayerAndInterface(Player player, PlayerInterface playerInterface)
        {
            LocalPlayer = player;
            _playerInterface = playerInterface;
        }

        // OnPlayerMoved += (newGridPos) =>
            // {
            //     var packet = new PlayerMovePacket((int)newGridPos.X, (int)newGridPos.Y, SocketClient.Instance.UserId, SocketClient.Instance.RoomId);
            //     SocketClient.Instance.SendDataPacket(packet);
            // };

        public void Startmatch()
        {
            Console.WriteLine("RoomHost: " + BaseProject.Game.RoomHost);
            if (BaseProject.Game.RoomHost == true)
            {
                Random random = new();
                _thisInstanceTurn = random.Next(2) == 0;
                SocketClient.Instance.SendDataPacket(new StartMatchData(!_thisInstanceTurn, SocketClient.Instance.RoomId, SocketClient.Instance.UserId));
            }
            if (_thisInstanceTurn == true)
                StartTurn();
            // tells us which player is active on turn start.
            //OnTurnChanged?.Invoke(CurrentPlayer);
        }

        public void StartTurn()
        {
            _thisInstanceTurn = true;
            LocalPlayer.StartTurn(_startingAp);
           // _playerInterface.ActionButtonsEnabled(true);
        }

        public void EndTurn()
        {
            _thisInstanceTurn = false;
            //_playerInterface.ActionButtonsEnabled(false);
            SocketClient.Instance.SendDataPacket(new TurnSwitchData(SocketClient.Instance.RoomId, SocketClient.Instance.UserId));
        }


    }

}

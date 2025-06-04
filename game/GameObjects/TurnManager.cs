
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Blok3Game.Engine.SocketIOClient;

namespace Blok3Game.GameObjects
{
public class TurnManager
{

    private readonly List<Player> _players = new();
    private int _currentPlayerIndex;
    private readonly int _startingAp;
    public IReadOnlyList<Player> Players => _players;

    // using this when we swtich to a new player
        public event Action<Player> OnTurnChanged;



        public TurnManager(int startingAp)
        {
            _startingAp = startingAp;
            SocketClient.Instance.SubscribeToDataPacket<PlayerMovePacket>(OnPlayerMovePacketReceived);
        }

        public void RegisterPlayer(Player player)
        {
            _players.Add(player);
            player.OnPlayerMoved += (newGridPos) =>
            {
                Console.WriteLine($"[Send] Player {player.Id} moved to ({newGridPos.X}, {newGridPos.Y})");
                var packet = new PlayerMovePacket((int)newGridPos.X, (int)newGridPos.Y, player.Id);
                SocketClient.Instance.SendDataPacket(packet);
            };
        }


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

        }*/ // I think I can remove this since it is never called

        private void OnPlayerMovePacketReceived(PlayerMovePacket packet)
        {
            /*if (packet.UserId == CurrentPlayer.Id)
                return;*/ //commented out for sync checking
            Console.WriteLine($"[Receive] Move packet from {packet.UserId} to ({packet.X}, {packet.Y})");

            var player = _players.FirstOrDefault(p => p.Id == packet.UserId);
            if (player != null)
            {
                player.SetPosition(new Vector2(packet.X, packet.Y));
                Console.WriteLine($"[Update] Player {player.Id} position updated.");
            }
            else
            {
                Console.WriteLine($"[Warning] Player {packet.UserId} not found in local players.");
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

using Microsoft.Xna.Framework;
using Blok3Game.Engine.GameObjects;
using Blok3Game.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.playerAbilities.Walls;
using Blok3Game.Grid;
using Microsoft.Xna.Framework.Input;
using System;
using Blok3Game.Engine.AssetHandler;
using Blok3Game.Engine.SocketIOClient;
using Blok3Game.Engine.JSON;
using System.Linq;




namespace Blok3Game.GameStates;

public class GameState : MultiPlayerLayer
{
    private Player _player1, _player2;
    private GridManager _gridManager;
    private PlayerInterface _playerInterface;

    // turn
    private TurnManager _turnManager;

    private KeyboardState _keyboardState;
    private bool temp = true;


    public GameState() : base()
    {
        //TODO: Start with your game here.


        // adjust int for amount of ap points
        _turnManager = new TurnManager(startingAp: 2);
        _gridManager = new GridManager(this);



        _player1 = new Player(assetName: "Images/Sprites/TestSpeler",
        _gridManager,
        new Point(11, 19),
        _turnManager,
        layer: 1);

        _player2 = new Player(assetName: "Images/Sprites/TestSpeler",
        _gridManager,
        new Point(11, 3),
        _turnManager,
        layer: 1);

        _player1.Name = NameInputInscreen.playerName;
        _player2.Name = "PLAYER 2";

        _turnManager.RegisterPlayer(_player1);
        _turnManager.RegisterPlayer(_player2);

        _playerInterface = new PlayerInterface(_gridManager, this, _turnManager, _player1);
        _playerInterface.ExitGame += () => BaseProject.Game.Instance.Exit();

        // add everything to scene
        Add(_gridManager);
        Add(_player1);
        Add(_player2);
        Add(_playerInterface);

        _turnManager.StartFirstTurn();



    }

    public void EndGame(string winningPlayer)
    {
        var winScreen = new WinGameState(winningPlayer);
        GameEnvironment.GameStateManager.AddGameState("win", winScreen);
        GameEnvironment.GameStateManager.SwitchTo("win");
    }

    protected override void HandleIncomingMessages()
    {
        base.HandleIncomingMessages();
        SocketClient.Instance.SubscribeToDataPacket<WallDataPacket>(ProcessIncomingWallData);
        SocketClient.Instance.SubscribeToDataPacket<PlayerMovePacket>(OnPlayerMovePacketReceived);
    }


    private void ProcessIncomingWallData(WallDataPacket wallData)
    {
        if (wallData.UserId != SocketClient.Instance.UserId)
        {
            Console.WriteLine("Method called");
            //WallData wallData = new(new Vector2(data.X, data.Y), data.WallRotation);
            _gridManager.WallDataManager.ProcessIncomingWallData(wallData);
        }

    }

    /*private void ProcessIncomingPlayerMoveData(PlayerMovePacket moveData)
    {
    if (moveData.UserId != SocketClient.Instance.UserId)
    {
        // Find the player who moved and update their position
        var player = _turnManager.Players.FirstOrDefault(p => p.Id == moveData.UserId);
        if (player != null)
            {
            player.SetPosition(new Vector2(moveData.X, moveData.Y));
            }
        }
    }*/

    private void OnPlayerMovePacketReceived(PlayerMovePacket packet)
    {
        /*if (packet.UserId == CurrentPlayer.Id)
            return;*/ //commented out for sync checking
        Console.WriteLine($"[Receive] Move packet from {packet.UserId} to ({packet.X}, {packet.Y})");

        /* var player = _players.FirstOrDefault(p => p.Id == packet.UserId);
         if (player != null)
         {
             player.SetPosition(new Vector2(packet.X, packet.Y));
             Console.WriteLine($"[Update] Player {player.Id} position updated.");
         }
         else
         {
             Console.WriteLine($"[Warning] Player {packet.UserId} not found in local players.");
         }*/
    }


    public void ResetGame()
    {
        _player1.Position = _gridManager.ClosestTileCenter(_gridManager.GridToScreenCoordinates(new Vector2(11, 19)));
        _player2.Position = _gridManager.ClosestTileCenter(_gridManager.GridToScreenCoordinates(new Vector2(11, 3)));
    }

    public override void HandleInput(InputHelper inputHelper)
    {
        base.HandleInput(inputHelper);

        _keyboardState = inputHelper.CurrentKeyboardState;

        if (_keyboardState.IsKeyDown(Keys.P))
        {
            Console.WriteLine("keystrook detectet");
            var packet = new PlayerMovePacket((int)5, (int)5, SocketClient.Instance.UserId, SocketClient.Instance.RoomId);
                SocketClient.Instance.SendDataPacket(packet);
        }
    }
}


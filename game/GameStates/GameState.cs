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
using System.Net.Sockets;




namespace Blok3Game.GameStates;

public class GameState : MultiPlayerLayer
{
    private Player _player1, _player2;
    private GridManager _gridManager;
    private PlayerInterface _playerInterface;

    // turn
    private TurnManager _turnManager;


    public GameState() : base()
    {
        //TODO: Start with your game here.

        // adjust int for amount of ap points
        _gridManager = new GridManager(this);
        _turnManager = new TurnManager(startingAp: 2, _playerInterface);

        //local player
        _player1 = new Player(assetName: "Images/Sprites/TestSpeler",
        _gridManager,
        new Point(11, 19),
        _turnManager,
        layer: 1);
        
        //supposed to be a ghost of opponent
        _player2 = new Player(assetName: "Images/Sprites/TestSpeler",
        _gridManager,
        new Point(11, 3),
        _turnManager,
        layer: 1);

        _player1.Name = NameInputInscreen.playerName;
        _player2.Name = "PLAYER 2";

        _playerInterface = new PlayerInterface(_gridManager, this, _turnManager, _player1);
        _playerInterface.ExitGame += () => BaseProject.Game.Instance.Exit();
        _playerInterface.ActionButtonsEnabled(false);

        _turnManager.RegisterPlayerAndInterface(_player1, _playerInterface);
        // add everything to scene
        Add(_gridManager);
        Add(_player1);
        Add(_player2);
        Add(_playerInterface);
    }

    public void EndGame(string winningPlayer)
    {
        var winScreen = new WinGameState(winningPlayer);
        GameEnvironment.GameStateManager.AddGameState("win", winScreen);
        GameEnvironment.GameStateManager.SwitchTo("win");
    }

    public override void Reset()
    {
        base.Reset();
        _turnManager.Startmatch();
    }

    protected override void HandleIncomingMessages()
    {
        base.HandleIncomingMessages();
        SocketClient.Instance.SubscribeToDataPacket<WallDataPacket>(ProcessIncomingWallData);
        SocketClient.Instance.SubscribeToDataPacket<PlayerMovePacket>(OnPlayerMovePacketReceived);
        SocketClient.Instance.SubscribeToDataPacket<TurnSwitchData>(TurnSwitch);
        SocketClient.Instance.SubscribeToDataPacket<StartMatchData>(ProcessStartMatchData);
        SocketClient.Instance.SubscribeToDataPacket<TurnSwitchData>(ProcessIncomingTurnSwitchData);

    }

    private void ProcessStartMatchData(StartMatchData startMatchData)
    {
        if (startMatchData.UserId != SocketClient.Instance.UserId && startMatchData.YouStartGame)
            _turnManager.StartTurn();
    }

    private void ProcessIncomingTurnSwitchData(TurnSwitchData turnSwitchData)
    {
        if (turnSwitchData.UserId != SocketClient.Instance.UserId)
            Console.WriteLine("Method called");
            _turnManager.StartTurn();
    }
    

    private void ProcessIncomingWallData(WallDataPacket wallData)
    {
        if (wallData.UserId != SocketClient.Instance.UserId)
        {
            _gridManager.WallDataManager.ProcessIncomingWallData(wallData);
        }

    }

    private void OnPlayerMovePacketReceived(PlayerMovePacket packet) //this updates the position of the player
    {
       
        Console.WriteLine($"[Receive] Move packet from {packet.UserId} to ({packet.X}, {packet.Y})");

        var player = _turnManager.Players.FirstOrDefault(p => p.Id == packet.UserId);
         if (player != null)
         {
             player.SetPosition(new Vector2(packet.X, packet.Y));
             Console.WriteLine($"[Update] Player {player.Id} position updated.");
         }
    }

    private void TurnSwitch(TurnSwitchData data)
    {
        
    }

    


    public void ResetGame()
    {
        _player1.Position = _gridManager.ClosestTileCenter(_gridManager.GridToScreenCoordinates(new Vector2(11, 19)));
        _player2.Position = _gridManager.ClosestTileCenter(_gridManager.GridToScreenCoordinates(new Vector2(11, 3)));
    }

    
}



﻿using Microsoft.Xna.Framework;
using Blok3Game.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Grid;
using System;
using Blok3Game.Engine.JSON;
using Blok3Game.Engine.SocketIOClient;
using Microsoft.Xna.Framework.Input;







namespace Blok3Game.GameStates;

public class GameState : MultiPlayerLayer
{
    private KeyboardState _keyboardState;
    private Player _player1, _player2;
    private GridManager _gridManager;
    private PlayerInterface _playerInterface;

    // turn
    private TurnManager _turnManager;



    public GameState() : base()
    {
        //TODO: Start with your game here.


        // adjust int for amount of ap points
        _turnManager = new TurnManager(startingAp: 2);
        _gridManager = new GridManager(this);


        _player1 = new Player(assetName: "Images/Sprites/TestSpeler",
        _gridManager,
        new Vector2(11, 21),
        _turnManager,
        layer: 1);

        _player2 = new Player(assetName: "Images/Sprites/TestSpeler",
        _gridManager,
        new Vector2(11, 0),
        _turnManager,
        layer: 1);

        _player1.Name = NameInputInscreen.playerName;
        _player2.Name = "PLAYER 2";

        _turnManager.RegisterPlayer(_player1);
        _turnManager.RegisterPlayer(_player2);
        _playerInterface = new PlayerInterface(_gridManager, this, _turnManager, _player1);


        // add everything to scene
        Add(_gridManager);
        Add(_player1);
        Add(_player2);
        Add(_playerInterface);

        _turnManager.StartFirstTurn();



    }

    public override void HandleInput(InputHelper inputHelper)
    {
        base.HandleInput(inputHelper);
        _keyboardState = inputHelper.CurrentKeyboardState;
        if (_keyboardState.IsKeyDown(Keys.P))
        {
            Console.WriteLine("keypress detected");
            SocketClient.Instance.SendDataPacket(new TestData("some test data"));
        }
    }
    protected override void HandleIncomingMessages()
    {
        base.HandleIncomingMessages();
        SocketClient.Instance.SubscribeToDataPacket<TestData>(MultiplayerTest);
    }


    private void MultiplayerTest(TestData data)
    {
        Console.WriteLine("Method called");
        Console.WriteLine(data.TestText);
    }


}


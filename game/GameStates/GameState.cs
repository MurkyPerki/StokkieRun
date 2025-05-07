
﻿using Microsoft.Xna.Framework;
using Blok3Game.Engine.GameObjects;
using Blok3Game.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.playerAbilities.Walls;
using Blok3Game.Grid;
using Stokkies.TurnSystem;
using System;


namespace Blok3Game.GameStates;

public class GameState : GameObjectList
{
    private Player _player1, _player2;
    private TurnManager _turnManager;
    private GridManager _gridManager;
    private WallManager _wallManager;
    private PlayerInterface _playerInterface;
    private InputHandler    _inputHandler;  

    public GameState() : base()
    {
        //TODO: Start with your game here.
        _gridManager = new GridManager(this);

        _player1 = new Player
        (
            assetName: "Images/Sprites/TestSpeler",
            field: new GridSettings(),
            startCell: new Point(5, 5),
            layer: 1
        );

          _player2 = new Player
        (
            assetName: "Images/Sprites/TestSpeler",
            field: new GridSettings(),
            startCell: new Point(8, 5),
            layer: 1
        );

         _wallManager = new WallManager(_gridManager, this, amountOfwallsCanPlace: 2);
         _playerInterface = new PlayerInterface();    
        
         // adjust int for amount of ap points
         _turnManager = new TurnManager(p1MaxAp: 2, p2MaxAp: 2);


        _player1.OnMoved += OnPlayerMoved;
        _player2.OnMoved += OnPlayerMoved;
        _wallManager.OnWallPlaced += OnWallPlaced;


        _inputHandler = new InputHandler(_turnManager, _player1, _player2, _wallManager, _playerInterface);

        // add everything to scene
        Add(_gridManager);
        Add(_player1);
        Add(_player2);
        Add(_wallManager);
        Add(_playerInterface);
    }


    private void OnPlayerMoved(Player mover)
    {
        _turnManager.TrySpendAp(ActionType.Move);
    }

    private void OnWallPlaced()
    {
       _turnManager.TrySpendAp(ActionType.PlaceWall);
    }



    // if you want walls to work comment this block
    public override void HandleInput(InputHelper inputHelper)
    {
        //base.HandleInput(inputHelper);

        // not calling base here because otherwise it makes both players move 
        // at the same time. so input needs to be put in here per class
     
        _inputHandler.HandleAll(inputHelper);
        

    
    }   
    
}


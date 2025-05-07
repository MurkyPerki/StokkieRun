
﻿using Microsoft.Xna.Framework;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.playerAbilities.Walls;
using Blok3Game.Grid;


namespace Blok3Game.GameStates;

public class GameState : GameObjectList
{
    private Player _player1, _player2;
    private bool _player1Turn = true;
    private GridManager _gridManager;
    private WallManager _wallManager;
    private PlayerInterface _playerInterface;

    public GameState() : base()
    {
        //TODO: Start with your game here.
        _gridManager = new GridManager(this);
        Add(_gridManager);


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

        _player1.OnMoved += OnAnyPlayerAction;
        _player2.OnMoved += OnAnyPlayerAction;
        _wallManager.OnWallPlaced += OnAnyWallAction;

        // add players to scene
        Add(_player1);
        Add(_player2);

        Add(_wallManager);
        Add(_playerInterface);
    }


    private void OnAnyPlayerAction(Player mover)
    {
        ToggleTurn();
    }

    private void OnAnyWallAction()
    {
        ToggleTurn();
    }

    private void ToggleTurn()
    {
        _player1Turn = !_player1Turn;
    }


    // if you want walls to work comment this block
    public override void HandleInput(InputHelper inputHelper)
    {
        //base.HandleInput(inputHelper);

        // not calling base here because otherwise it makes both players move 
        // at the same time. so input needs to be put in here per class
     
        _playerInterface.HandleInput(inputHelper);
        _wallManager.HandleInput(inputHelper);

        // current player input
        if (_player1Turn)
        {
            _player1.HandleInput(inputHelper);
        }
        else
        {
            _player2.HandleInput(inputHelper);
        }
    }   
    
}


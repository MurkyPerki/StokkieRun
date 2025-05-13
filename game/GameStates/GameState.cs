
﻿using Microsoft.Xna.Framework;
using Blok3Game.Engine.GameObjects;
using Blok3Game.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.playerAbilities.Walls;
using Blok3Game.Grid;
using Microsoft.Xna.Framework.Input;
using System;




namespace Blok3Game.GameStates;

public class GameState : GameObjectList
{
    private Player _player1, _player2;
    private GridManager _gridManager;
    private WallPlacer _wallPlacer;
    private PlayerInterface _playerInterface;

    // turn
    private TurnManager _turnManager;
    

   
    public GameState() : base()
    {
        //TODO: Start with your game here.


        // adjust int for amount of ap points
        _turnManager = new TurnManager(startingAp: 2);
        //Add(new GridManager(this));

        playerInterface = new PlayerInterface();    
        Add(playerInterface);
        
        GridManager gridManager = new GridManager(this, playerInterface);
        Add(gridManager);

        _player1 = new Player
        (
            assetName: "Images/Sprites/TestSpeler",
            field: new GridSettings(),
            startCell: new Point(11, 0),
            gridManager: gridManager,
            layer: 1
        );

        _player2 = new Player
        (
            assetName: "Images/Sprites/TestSpeler",
            field: new GridSettings(),
            startCell: new Point(11, 21),
            gridManager: gridManager,
            layer: 1
        );

       

        _turnManager.RegisterPlayer(_player1);
        _turnManager.RegisterPlayer(_player2);

    
        // add everything to scene
        Add(_gridManager);
        Add(_player1);
        Add(_player2);
        Add(_wallPlacer);
        Add(_playerInterface);


    
        Vector2 player1GridPos = gridManager.ScreenToGridCoordinates(_player1.Position);
        Vector2 player2GridPos = gridManager.ScreenToGridCoordinates(_player2.Position);

        gridManager.AddToGrid(player1GridPos, GridObject.Player1);
        gridManager.AddToGrid(player2GridPos, GridObject.Player2);
    }

    public override void HandleInput(InputHelper inputHelper)
    {
     
        base.HandleInput(inputHelper);
    
    }   

    private void Player2Moved(Player mover)
    {
        _player1Turn = true;
    }


    // if you want walls to work comment this block
    public override void HandleInput(InputHelper inputHelper)
    {
    base.HandleInput(inputHelper);

        // not calling base here because otherwise it makes both players move 
        // at the same time. so input needs to be put in here per class

        playerInterface.HandleInput(inputHelper);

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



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
    private PlayerInterface playerInterface;

    public GameState() : base()
    {
        //TODO: Start with your game here.
        //Add(new GridManager(this));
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

        _player1.OnMoved += Player1Moved;
        _player2.OnMoved += Player2Moved;

        // add players to scene
        Add(_player1);
        Add(_player2);

        
        playerInterface = new PlayerInterface();    
        Add(playerInterface);

        Vector2 player1GridPos = gridManager.ScreenToGridCoordinates(_player1.Position);
        Vector2 player2GridPos = gridManager.ScreenToGridCoordinates(_player2.Position);

        gridManager.AddToGrid(player1GridPos, GridObject.Player1);
        gridManager.AddToGrid(player2GridPos, GridObject.Player2);
    }


    private void Player1Moved(Player mover)
    {
        _player1Turn = false;
    }

    private void Player2Moved(Player mover)
    {
        _player1Turn = true;
    }


    // if you want walls to work comment this block
    // public override void HandleInput(InputHelper inputHelper)
    // {
    //     //base.HandleInput(inputHelper);

    //     // not calling base here because otherwise it makes both players move 
    //     // at the same time. so input needs to be put in here per class

    //     playerInterface.HandleInput(inputHelper);

    //     // current player input
    //     if (_player1Turn)
    //     {
    //         _player1.HandleInput(inputHelper);
    //     }
    //     else
    //     {
    //         _player2.HandleInput(inputHelper);
    //     }
    // }   
    
}


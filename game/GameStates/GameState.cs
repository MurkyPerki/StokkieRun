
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
        GridManager gridManager = new GridManager(this);
        Add(gridManager);

        //Add(new GridManager(this));

        _player1 = new Player
        (
            assetName: "Images/Sprites/TestSpeler",
            field: new GridSettings(),
            gridManager,
            startCell: new Point(5, 5),
            layer: 1
        );

        _player2 = new Player
        (
            assetName: "Images/Sprites/TestSpeler",
            field: new GridSettings(),
            gridManager,
            startCell: new Point(8, 5),
            layer: 1
        );

        _player1.OnMoved += Player1Moved;
        _player2.OnMoved += Player2Moved;

        // add players to scene
        Add(_player1);
        Add(_player2);

        
        playerInterface = new PlayerInterface();    
        Add(playerInterface);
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


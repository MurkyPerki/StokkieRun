
﻿using Microsoft.Xna.Framework;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.playerAbilities.Walls;


namespace Blok3Game.GameStates
{
    public class GameState : GameObjectList

    {
        private Tilemap borders, borders2, decor, playingField;

        private int tileSpacing = 2;
        private int tileSize = 72;
        private int numTilesPerRow = 12;
        private int pixelPerTile = 16;

    
        private Player _player1, _player2;
        private bool _player1Turn = true;

        //refrence to wallmanager so we can bind events to it.
         private WallManager _wallManager;
         private PlayerInterface playerInterface;

        public GameState() : base()
        {
            //TODO: Start with your game here.

            playingField = new Tilemap(
                "Images/Tilesets/free_pixel_16_woods",
                "../../../Maps/TestMap/Speelbord_playing_field.csv",
                tileSize,
                tileSpacing,
                numTilesPerRow,
                pixelPerTile
            );

            borders = new Tilemap(
                "Images/Tilesets/free_pixel_16_woods", 
                "../../../Maps/TestMap/Speelbord_borders.csv", 
                tileSize,
                tileSpacing,
                numTilesPerRow,
                pixelPerTile
            );

            borders2 = new Tilemap(
                "Images/Tilesets/free_pixel_16_woods", 
                "../../../Maps/TestMap/Speelbord_borders2.csv", 
                tileSize,
                tileSpacing,
                numTilesPerRow,
                pixelPerTile
            );

            decor = new Tilemap(
                "Images/Tilesets/free_pixel_16_woods", 
                "../../../Maps/TestMap/Speelbord_decor.csv", 
                tileSize,
                tileSpacing,
                numTilesPerRow,
                pixelPerTile
            );

            Add(playingField);  
            Add(borders2);        
            Add(borders);         
            Add(decor);    


            _player1 = new Player
            (
                assetName: "Images/Sprites/TestSpeler",
                _field: playingField,
                startCell: new Point(5, 5),
                layer: 1
            );

              _player2 = new Player
            (
                assetName: "Images/Sprites/TestSpeler",
                _field: playingField,
                startCell: new Point(8, 5),
                layer: 1
            );


            // seperated the wall manager instant and adding to scene
            playerInterface = new PlayerInterface();  
            _wallManager = new WallManager (new Vector2(0,0), tileSpacing, tileSize, numTilesPerRow, this, 2, "wallManager");

            // add players to scene
            Add(_player1);
            Add(_player2);
            Add(_wallManager);
            Add(playerInterface);

            // adding all the turn ending events to the handler
            _player1.OnMoved             += OnAnyPlayerMoved;      
            _player2.OnMoved             += OnAnyPlayerMoved;      
            _wallManager.OnWallPlaced    += OnWallPlacedHandler;   
        }

        

        private void OnAnyPlayerMoved(Player mover)
        {
            EndTurn();
        }

        private void OnWallPlacedHandler()
        {
            EndTurn();
        }

        /* 
        Public end turn method, now you can wire this up to any fucntion for example buttons maybe
        target class needs refrence to Gamestate and you can call gameState.EndTurn();      
        */  
        public void EndTurn()
        {
            _player1Turn = !_player1Turn;
        }


        public override void HandleInput(InputHelper inputHelper)
        {

            // not calling base here because otherwise it makes both players move 
            // at the same time. so input needs to be put in here per class
    
            _wallManager.HandleInput(inputHelper);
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
}

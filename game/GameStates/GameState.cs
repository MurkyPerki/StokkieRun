using Microsoft.Xna.Framework;
using Blok3Game.Engine.GameObjects;
using Blok3Game.GameObjects;

namespace Blok3Game.GameStates
{
    public class GameState : GameObjectList
    {
        private Tilemap borders;
        private Tilemap borders2;
        private Tilemap decor;
        private Tilemap playingField;
        private int tilesize = 64;
        private int numTilesPerRow = 12;
        private int pixelPerTile = 16;

    
        private Player _player1;
        private Player _player2;
        private bool _player1Turn = true;
        public GameState() : base()
        {
            //TODO: Start with your game here.

            playingField = new Tilemap(
                "Images/Tilesets/free_pixel_16_woods",
                "../../../Maps/TestMap/Speelbord_playing_field.csv",
                tilesize,
                numTilesPerRow,
                pixelPerTile
            );

            borders = new Tilemap(
                "Images/Tilesets/free_pixel_16_woods", 
                "../../../Maps/TestMap/Speelbord_borders.csv", 
                tilesize,
                numTilesPerRow,
                pixelPerTile
            );

            borders2 = new Tilemap(
                "Images/Tilesets/free_pixel_16_woods", 
                "../../../Maps/TestMap/Speelbord_borders2.csv", 
                tilesize,
                numTilesPerRow,
                pixelPerTile
            );

            decor = new Tilemap(
                "Images/Tilesets/free_pixel_16_woods", 
                "../../../Maps/TestMap/Speelbord_decor.csv", 
                tilesize,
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
                field: playingField,
                startCell: new Point(5, 5),
                layer: 1
            );

              _player2 = new Player
            (
                assetName: "Images/Sprites/TestSpeler",
                field: playingField,
                startCell: new Point(8, 5),
                layer: 1
            );

            Add(_player1);
            Add(_player2);
        }
    }
}

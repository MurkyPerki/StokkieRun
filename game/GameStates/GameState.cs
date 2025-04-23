using System.Numerics;
using Blok3Game.Engine.GameObjects;
using Blok3Game.playerAbilities.Walls;

namespace Blok3Game.GameStates
{
    public class GameState : GameObjectList
    {
        private Tilemap borders;
        private Tilemap borders2;
        private Tilemap decor;
        private Tilemap playingField;

        private int tileSpacing = 2;
        private int tileSize = 72;
        private int numTilesPerRow = 12;
        private int pixelPerTile = 16;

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
            Add(new WallManager(new Vector2(0,0), tileSpacing, tileSize, numTilesPerRow, this, 2, "wallManager"));
            playerInterface = new PlayerInterface();    
            Add(playerInterface);

        }
        
    }
}

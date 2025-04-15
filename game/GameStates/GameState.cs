using Blok3Game.Engine.GameObjects;

namespace Blok3Game.GameStates
{
    public class GameState : GameObjectList
    {
        private Tilemap borders;
        private Tilemap borders2;
        private Tilemap decor;
        private Tilemap playingField;
        public GameState() : base()
        {
            //TODO: Start with your game here.

            playingField = new Tilemap(
                "Images/Tilesets/free_pixel_16_woods",
                "Content/Maps/TestMap/Speelbord_playing_field.csv",
                64,
                16,
                16
            );
            Add(playingField);

            borders = new Tilemap(
                "Images/Tilesets/free_pixel_16_woods", 
                "Content/Maps/TestMap/Speelbord_borders.csv", 
                64, 
                16, 
                16
            );
            Add(borders);

            borders2 = new Tilemap(
                "Images/Tilesets/free_pixel_16_woods", 
                "Content/Maps/TestMap/Speelbord_borders2.csv", 
                64, 
                16, 
                16
            );
            Add(borders2);

            decor = new Tilemap(
                "Images/Tilesets/free_pixel_16_woods", 
                "Content/Maps/TestMap/Speelbord_devor.csv", 
                64, 
                16, 
                16
            );
            Add(decor);
        }
    }
}

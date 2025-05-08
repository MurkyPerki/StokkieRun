using Microsoft.Xna.Framework;

namespace Blok3Game.Grid;
public class GridSettings
{
    // //paths
    // public readonly string TilesetPath = "Images/Tilesets/free_pixel_16_woods";
    // public readonly string CSVPathPlayingField = "../../../Grid/TileMaps/Maps/TestMap/Speelbord_playing_field.csv";
    // public readonly string CSVPathBorders = "../../../Grid/TileMaps/Maps/TestMap/Speelbord_borders.csv";
    // public readonly string CSVPathBorders2 = "../../../Grid/TileMaps/Maps/TestMap/Speelbord_borders2.csv";
    // public readonly string CSVPathDecor = "../../../Grid/TileMaps/Maps/TestMap/Speelbord_decor.csv";

    //=========TileSetSettings===========
    //Test2Grass
    public readonly string CSVPathMap2Layer1 = "../../../Grid/TileMaps/Maps/TestMap2/TestMap2_Tile Layer 1.csv";
    public readonly string TilesetPathLayer1 = "Images/Tilesets/TileSetsTestMap2/TX Tileset Grass";

    //Test2Walls
    public readonly string CSVPathMap2Layer2 = "../../../Grid/TileMaps/Maps/TestMap2/TestMap2_Tile Layer 2.csv";
    public readonly string TilesetPathLayer2 = "Images/Tilesets/TileSetsTestMap2/TX Tileset Wall";


    //TileMap settings temp
    public readonly int NumTilesPerRow = 16; //doesnt do anything yet

    //Grid settings
    public readonly Vector2 GridOrigin = new (50, 50); // also doesnt do anything yet :)
    public readonly int GridSize = 11; //in tiles
    public readonly int TileSpacing = 3;
    public readonly int BorderSize = 0;
    

    //Tile settings
    public readonly int TileSize = 64;
    public readonly int PixelPerTile = 32;
    

    //auto
    public int TotalTileSize;
    public int GridScreenSize;
    public GridSettings()
    {
        TotalTileSize = TileSpacing + TileSize;
        GridScreenSize = GridSize * TotalTileSize;
    }
}
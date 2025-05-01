using Microsoft.Xna.Framework;

namespace Blok3Game.Grid;
public class GridSettings
{
    //paths
    public readonly string TilesetPath = "Images/Tilesets/free_pixel_16_woods";
    public readonly string CSVPathPlayingField = "../../../Grid/TileMaps/Maps/TestMap/Speelbord_playing_field.csv";
    public readonly string CSVPathBorders = "../../../Grid/TileMaps/Maps/TestMap/Speelbord_borders.csv";
    public readonly string CSVPathBorders2 = "../../../Grid/TileMaps/Maps/TestMap/Speelbord_borders2.csv";
    public readonly string CSVPathDecor = "../../../Grid/TileMaps/Maps/TestMap/Speelbord_decor.csv";

    //Grid settings
    public readonly int NumTilesPerRow = 12;
    public readonly int BorderSize = 1;
    public readonly Vector2 GridOrigin = new (0,0);

    //Tile settings
    public readonly int TileSpacing = 2;
    public readonly int TileSize = 64;
    public readonly int PixelPerTile = 16;
    

    //auto
    public int TotalTileSize;
    public int GridScreenSize;
    public GridSettings()
    {
        TotalTileSize = TileSpacing + TileSize;
        GridScreenSize = (NumTilesPerRow - 1) * TotalTileSize;
    }
}
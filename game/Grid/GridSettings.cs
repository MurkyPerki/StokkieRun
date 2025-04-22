namespace Blok3Game.Grid;
public class GridSettings
{
    public readonly string TilesetPath = "Images/Tilesets/free_pixel_16_woods";
    public readonly string CSVPathPlayingField = "../../../Maps/TestMap/Speelbord_playing_field.csv";
    public readonly string CSVPathBorders = "../../../Maps/TestMap/Speelbord_borders.csv";
    public readonly string CSVPathBorders2 = "../../../Maps/TestMap/Speelbord_borders2.csv";
    public readonly string CSVPathDecor = "../../../Maps/TestMap/Speelbord_decor.csv";
    public readonly int TileSize = 64;
    public readonly int NumTilesPerRow = 12;
    public readonly int PixelPerTile = 16;
    public readonly int TileSpacing = 2;
    public GridSettings(){}
}
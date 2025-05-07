using Blok3Game.Engine.GameObjects;
using Blok3Game.Grid;

public static class TileMapConstructor
{
    public static void ConstructTileMap(GameObjectList gameObjectList, GridSettings gridSettings)
    {
        // //playingField
        // gameObjectList.Add(new Tilemap(
        //         gridSettings.TilesetPath,
        //         gridSettings.CSVPathPlayingField,
        //         gridSettings.TileSize,
        //         gridSettings.TileSpacing,
        //         gridSettings.NumTilesPerRow,
        //         gridSettings.PixelPerTile
        //     ));

        // //borders
        // gameObjectList.Add(new Tilemap(
        //         gridSettings.TilesetPath,
        //         gridSettings.CSVPathBorders2,
        //         gridSettings.TileSize,
        //         gridSettings.TileSpacing,
        //         gridSettings.NumTilesPerRow,
        //         gridSettings.PixelPerTile
        //     ));

        // //borders2
        // gameObjectList.Add(new Tilemap(
        //         gridSettings.TilesetPath,
        //         gridSettings.CSVPathBorders,
        //         gridSettings.TileSize,
        //         gridSettings.TileSpacing,
        //         gridSettings.NumTilesPerRow,
        //         gridSettings.PixelPerTile
        //     ));

        // //decor
        // gameObjectList.Add(new Tilemap(
        //         gridSettings.TilesetPath,
        //         gridSettings.CSVPathDecor,
        //         gridSettings.TileSize,
        //         gridSettings.TileSpacing,
        //         gridSettings.NumTilesPerRow,
        //         gridSettings.PixelPerTile
        //     ));

            //borders2
        gameObjectList.Add(new Tilemap(
                gridSettings.TilesetPathLayer1,
                gridSettings.CSVPathMap2Layer1,
                gridSettings.TileSize,
                gridSettings.TileSpacing,
                8,
                gridSettings.PixelPerTile
            ));

        //decor
        gameObjectList.Add(new Tilemap(
                gridSettings.TilesetPathLayer2,
                gridSettings.CSVPathMap2Layer2,
                gridSettings.TileSize,
                gridSettings.TileSpacing,
                16,
                gridSettings.PixelPerTile
            ));
    }
}
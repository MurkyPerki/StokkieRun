using Microsoft.Xna.Framework;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.Helpers;
using Blok3Game.playerAbilities.Walls;
using System;


namespace Blok3Game.Grid;
public class TestCube : GameObject
{
    private Vector2 _position;
    private Texture2D _texture = GameEnvironment.AssetManager.GetSprite("Images/TestCube");
    private Vector2 _mousePosition;
    private GridManager _gridManager;
    public TestCube(Vector2 Position, GridManager gridManager, WallManager wallManager, int layer = 10, string id = "THE. TEST. CUUUUUUUUUUUUUUUUUUUBE!") : base(layer, id)
    {
        wallManager.OnWallPlaced += PrintConfirmation;
        _position = Position;
        _gridManager = gridManager;
    }

    public override void Update(GameTime gameTime)
    {
        //_position = _gridManager.GridToScreenCoordinates(_gridManager.ScreenToGridCoordinates(_mousePosition));
        _position = _gridManager.ClosestTileCenter(_mousePosition);
        if(_gridManager.IsOnGrid(_mousePosition))
        {
            Console.WriteLine("Is on the grid!");
        }

    }

    private void PrintConfirmation()
    {
        Console.WriteLine("event call received");
    }

    public override void HandleInput(InputHelper inputHelper)
    {
        _mousePosition = inputHelper.MousePosition;
    }
    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        Vector2 centerCorrection = new Vector2(_texture.Width/2, _texture.Height/2);
        spriteBatch.Draw(_texture, _position - centerCorrection, Color.White);
    }
    
}
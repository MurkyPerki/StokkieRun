using Microsoft.Xna.Framework;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;
using System;
using Blok3Game.Engine.Helpers;
using Microsoft.Xna.Framework.Input;

namespace Blok3Game.Grid;
public class TestCube : GameObject
{
    private Vector2 _position;
    private Texture2D _texture = GameEnvironment.AssetManager.GetSprite("Images/TestCube");
    private Vector2 _mousePosition;
    private GridManager _gridManager;
    public TestCube(Vector2 Position, GridManager gridManager, int layer = 10, string id = "THE. TEST. CUUUUUUUUUUUUUUUUUUUBE!") : base(layer, id)
    {
        _position = Position;
        _gridManager = gridManager;
    }

    public override void Update(GameTime gameTime)
    {
        //_position = _gridManager.GridToScreenCoordinates(_gridManager.ScreenToGridCoordinates(_mousePosition));
        _position = _gridManager.ClosestTileCenter(_mousePosition);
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
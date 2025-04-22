using Microsoft.Xna.Framework;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Blok3Game.Grid;
public class TestCube : GameObject
{
    private Vector2 _position;
    private Texture2D _texture = GameEnvironment.AssetManager.GetSprite("Images/TestCube");
    public TestCube(Vector2 Position, int layer = 10, string id = "THE. TEST. CUUUUUUUUUUUUUUUUUUUBE!") : base(layer, id)
    {
        _position = Position;
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        Vector2 centerCorrection = new Vector2(_texture.Width/2, _texture.Height/2);
        spriteBatch.Draw(_texture, _position - centerCorrection, Color.White);
    }
    
}
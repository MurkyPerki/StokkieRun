using System;
using System.Collections.Generic;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Blok3Game.playerAbilities.Walls;

public class WallSprite : GameObject
{
    private Vector2 _position;
    private Texture2D _currentTexture;
    private readonly Texture2D _verticalTexture = GameEnvironment.AssetManager.GetSprite("Images/PlayerAbilities/Walls/VerticalWall");
    private readonly Texture2D _horizontalTexture = GameEnvironment.AssetManager.GetSprite("Images/PlayerAbilities/Walls/HorizontalWall");
    public WallSprite(Vector2 position, WallRotation wallRotation, int layer, string id) : base(layer, id)
    {
        _position = position;
        _currentTexture = wallRotation == WallRotation.Horizontal ? _horizontalTexture : _verticalTexture;
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        Vector2 centerCorrection = new Vector2(_currentTexture.Width/2, _currentTexture.Height/2);
        spriteBatch.Draw(_currentTexture, _position - centerCorrection, Color.White);
    }
}
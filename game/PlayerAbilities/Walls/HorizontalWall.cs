using System;
using System.Collections.Generic;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Blok3Game.playerAbilities.Walls;


public class HorizontalWall : GameObject
{
    private Vector2 _position;
    private Texture2D _texture = GameEnvironment.AssetManager.GetSprite("Images/PlayerAbilities/Walls/HorizontalWall");
    
    public HorizontalWall(Vector2 position, int layer, string id) : base(layer, id)
    {
        _position = position;
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        Vector2 centerCorrection = new Vector2(_texture.Width/2, _texture.Height/2);
        spriteBatch.Draw(_texture, _position - centerCorrection, Color.White);
    }

}



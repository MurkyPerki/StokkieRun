
using System;
using System.Net.Mime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public class StartScreen
{

    private Texture2D BGtexture;
    private SpriteFont font;
    private SpriteFont title;
    private bool buttonPressed;
    private bool toLobby;
    private bool isStarting;
    public bool ShouldStart => isStarting;



    public StartScreen(Texture2D texture, SpriteFont font)
    {

        this.BGtexture = texture;
        this.font = font;
        isStarting = false;


    }

    public void Update(GameTime gameTime)
    {
        MouseState mouseState = Mouse.GetState();
       
        if (mouseState.LeftButton == ButtonState.Pressed)
        {
            isStarting = true;
        }

    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Begin();
        spriteBatch.Draw(BGtexture, new Vector2(0, 100), Color.White);
        spriteBatch.DrawString(font, "Stokkie Run", new Vector2(540, 400), Color.Black, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0f);
        spriteBatch.DrawString(font, "Click the screen to begin!", new Vector2(500, 500), Color.Black, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
        spriteBatch.End();
    }

}
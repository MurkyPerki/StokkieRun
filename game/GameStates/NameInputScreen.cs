using System.Diagnostics.Contracts;
using BaseProject;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Blok3Game.GameStates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class NameInputInscreen : MovableMenuItem
{
    private Texture2D bgImage;
    private SpriteFont font;
    private GraphicsDevice GraphicsDevice;
    private TextInput nameInput;

    public NameInputInscreen(Texture2D texture, SpriteFont font, GraphicsDevice graphicsDevice) : base()
    {
        bgImage = texture;
        this.font = font;
        GraphicsDevice = graphicsDevice;
        


    }



    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {

        spriteBatch.Draw(bgImage, new Rectangle(0, 0, 1600, 900), Color.White);
        
        base.Draw(gameTime, spriteBatch);
    }
}
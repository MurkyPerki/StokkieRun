using System;
using System.ComponentModel;
using System.Net.Mime;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public class StartScreen : GameObjectList
{

    private Texture2D BGtexture;
    private SpriteFont titleFont;
    private bool buttonPressed;
    private bool toLobby;
    private bool isStarting;
    private GraphicsDevice graphicsDevice;
    private SpriteFont inputFont;

    public StartScreen(Texture2D texture, SpriteFont font, GraphicsDevice graphicsDevice) : base()
    {

        BGtexture = texture;
        this.titleFont = font;
        this.graphicsDevice = graphicsDevice;
        Button button = new Button(new Vector2(1175 / 2, 950 / 2), 3f, "Button@1x2");
        button.Text = "";


        button.Clicked += OnButtonClicked;
        
        Add(button);


    }
    
    public void OnButtonClicked(UIElement element)
    {
      // GameEnvironment.GameStateManager.SwitchToState(GameStateManager.GAME_STATE);
      toLobby = true;

    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {   
        int windowWidth = graphicsDevice.Viewport.Width;
        int windowHeight = graphicsDevice.Viewport.Height;


        spriteBatch.Draw(BGtexture, new Rectangle(0, 0, windowWidth, windowHeight), Color.White);
        spriteBatch.DrawString(titleFont, "STOKKIE RUN", new Vector2(425, 205), Color.Black, 0f, Vector2.Zero, 1.25f, SpriteEffects.None, 0f);
        spriteBatch.DrawString(titleFont, "STOKKIE RUN", new Vector2(420, 200), Color.LightGoldenrodYellow, 0f, Vector2.Zero, 1.25f, SpriteEffects.None, 0f);
        
        base.Draw(gameTime, spriteBatch);

        
    }

}
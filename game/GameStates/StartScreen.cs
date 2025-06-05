using System;
using System.ComponentModel;
using System.Net.Mime;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Blok3Game.GameStates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public class StartScreen : MovableMenuItem
{

    private Texture2D BGtexture;
    private SpriteFont titleFont;

    public StartScreen(Texture2D texture, SpriteFont font) : base()
    {
        BGtexture = texture;
        this.titleFont = font;
        Button button = new Button(new Vector2(1500 / 2, 900 / 2), 3f, "PlayButton@1x4");
        button.Text = "";

        button.Clicked += OnAccountButtonClicked;

        Add(button);

        /*CreateButton(
            new Vector2((GameEnvironment.Screen.X / 2) - 200, (GameEnvironment.Screen.Y / 2) + 100),
            "Account",
            OnAccountButtonClicked
        );*/



        CreateButton(
            new Vector2(100, 400), 
            "Leaderboard",
            LeaderboardButton_Clicked
        );
    }


    private void LeaderboardButton_Clicked(UIElement sender)
    {
        GameEnvironment.GameStateManager.SwitchTo(GameStateManager.LEADERBOARD_SCREEN);
    }

    private void OnAccountButtonClicked(UIElement sender)
    {
        GameEnvironment.GameStateManager.SwitchTo(GameStateManager.LOGIN_SCREEN);
    }
    
    public void OnButtonClicked(UIElement element)
    {
        GameEnvironment.GameStateManager.SwitchTo(GameStateManager.NAME_INPUT_SCREEN);


    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {   


        spriteBatch.Draw(BGtexture, new Rectangle(0, 0, 1600, 900), Color.White);
        spriteBatch.DrawString(titleFont, "STOKKIE RUN", new Vector2(605, 230), Color.Black, 0f, Vector2.Zero, 1.25f, SpriteEffects.None, 0f);
        spriteBatch.DrawString(titleFont, "STOKKIE RUN", new Vector2(600, 225), Color.LightGoldenrodYellow, 0f, Vector2.Zero, 1.25f, SpriteEffects.None, 0f);
        
        base.Draw(gameTime, spriteBatch);

        
    }

}
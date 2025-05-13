using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using BaseProject;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Blok3Game.GameStates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class NameInputInscreen : MovableMenuItem
{
    private Texture2D bgImage;
    private SpriteFont titleFont;
    private SpriteFont textFont;
    private TextInput nameInput;
    private Button button;
    public static string playerName = "PLAYER 1";

    public NameInputInscreen(Texture2D texture, SpriteFont font, SpriteFont textFont) : base()
    {
        bgImage = texture;
        titleFont = font;
        this.textFont = textFont;

        nameInput = CreateTextInputField(new Vector2(640, 300), "");
        

        button = new Button(new Vector2(650, 375), 2f, "PlayButton@1x4");
        button.Text = "";
        Add(button);

        button.Clicked += OnButtonClicked;

    }
      public void OnButtonClicked(UIElement element)
    {

        playerName = nameInput.Text;

        if (string.IsNullOrWhiteSpace(playerName))
        playerName = "PLAYER 1";
        
        var newGameState = new GameState();
        GameEnvironment.GameStateManager.AddGameState(GameStateManager.GAME_STATE, newGameState);
        GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GAME_STATE);
     
    }


    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {

    spriteBatch.Draw(bgImage, new Rectangle(0, 0, 1600, 900), Color.White);
    spriteBatch.DrawString(textFont, "Enter your name here :)", new Vector2(750, 425), Color.White, 0f, Vector2.Zero, 1.15f, SpriteEffects.None, 0f);
    spriteBatch.DrawString(titleFont, "STOKKIE RUN", new Vector2(605, 230), Color.Black, 0f, Vector2.Zero, 1.25f, SpriteEffects.None, 0f);
    spriteBatch.DrawString(titleFont, "STOKKIE RUN", new Vector2(600, 225), Color.LightGoldenrodYellow, 0f, Vector2.Zero, 1.25f, SpriteEffects.None, 0f);
        
        
        base.Draw(gameTime, spriteBatch);
    }
}
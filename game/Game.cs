using System;
using Blok3Game.Engine.AssetHandler;
using Blok3Game.Engine.JSON;
using Blok3Game.Engine.SocketIOClient;
using Blok3Game.GameStates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BaseProject
{
    public class Game : GameEnvironment
    {      
        private StartScreen startScreen;
        private bool startScreenActive = true;
        private Texture2D texture;
        private SpriteFont font;

        protected override void LoadContent()
        {
            base.LoadContent();
			
            screen = new Point(1200, 1200);
            ApplyResolutionSettings();

            texture = Content.Load<Texture2D>("Images/StartScreen/StartScreenBG");
            font = Content.Load<SpriteFont>("Fonts/SpriteFont");

            startScreen = new StartScreen(texture, font);
		
			AssetManager.AudioManager.PlaySong("main_menu", true);

            GameStateManager.AddGameState(GameStateManager.LOBBY_JOIN_OR_CREATE_STATE, new LobbyJoinOrCreateState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_CREATE_GAME_STATE, new LobbyCreateGameState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_JOIN_GAME_STATE, new LobbyJoinGameState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_WAIT_FOR_PLAYERS_STATE, new LobbyWaitForPlayersState());
            GameStateManager.AddGameState(GameStateManager.GAME_STATE, new GameState());
            GameStateManager.SwitchTo(GameStateManager.GAME_STATE);
        }

        protected override void Update(GameTime gameTime)
    {
        if (startScreenActive)
        {
            startScreen.Update(gameTime);

            if (startScreen.ShouldStart)
            {
                startScreenActive = false;
                GameStateManager.SwitchTo(GameStateManager.GAME_STATE); // Of GAME_STATE
            }
        }
        else
        {
            base.Update(gameTime); // Alleen spelupdate uitvoeren als start voorbij is
        }
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        if (startScreenActive)
        {
            startScreen.Draw(spriteBatch);
        }
        else
        {
            base.Draw(gameTime); // Teken game state schermen
        }
    }

		protected override void OnExiting(object sender, EventArgs args)
		{
			base.OnExiting(sender, args);

			SocketClient.Instance.SendDataPacket(new LeaveRoomData());
		}
	}
}

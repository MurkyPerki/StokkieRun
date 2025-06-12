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
        public static Game Instance { get; private set; }
        private Texture2D texture;
        private SpriteFont titleFont;
        private SpriteFont textFont;
        public static bool RoomHost = false;

        public Game()
        {
            Instance = this;
        }

        protected override void LoadContent()
        {
            base.LoadContent();

            screen = new Point(1600, 900);
            ApplyResolutionSettings(false);
            texture = Content.Load<Texture2D>("Images/StartScreen/BackgroundImage");
            textFont = Content.Load<SpriteFont>("Fonts/SpriteFont");
            titleFont = Content.Load<SpriteFont>("Fonts/TitleFont");



            //AssetManager.AudioManager.PlaySong("startscherm 4", true);

            GameStateManager.AddGameState(GameStateManager.START_SCREEN, new StartScreen(texture, titleFont));
            GameStateManager.AddGameState(GameStateManager.LOGIN_SCREEN, new LoginScreen());
            GameStateManager.AddGameState(GameStateManager.REGISTER_SCREEN, new RegisterScreen());
            GameStateManager.AddGameState(GameStateManager.NAME_INPUT_SCREEN, new NameInputInscreen(texture, titleFont, textFont));
            GameStateManager.AddGameState(GameStateManager.GAME_STATE, new GameState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_JOIN_OR_CREATE_STATE, new LobbyJoinOrCreateState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_CREATE_GAME_STATE, new LobbyCreateGameState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_JOIN_GAME_STATE, new LobbyJoinGameState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_WAIT_FOR_PLAYERS_STATE, new LobbyWaitForPlayersState());
            GameStateManager.AddGameState(GameStateManager.LEADERBOARD_SCREEN, new LeaderboardScreen());
            GameStateManager.SwitchTo(GameStateManager.START_SCREEN);
        }
        
        protected override void Update(GameTime gameTime)
        {

            inputHelper.Update();

            GameStateManager.CurrentGameState.HandleInput(inputHelper);
            //Console.WriteLine("[Game] HandleInput van current game state is aangeroepen");


            inputHelper.Update(); // Update de input status (toetsen, muis)

            GameStateManager.CurrentGameState.HandleInput(inputHelper); // 🧠 BELANGRIJK

            GameStateManager.CurrentGameState.Update(gameTime);

            base.Update(gameTime);
        }


		protected override void OnExiting(object sender, EventArgs args)
        {
            base.OnExiting(sender, args);

            SocketClient.Instance.SendDataPacket(new LeaveRoomData());
        }
	}
}

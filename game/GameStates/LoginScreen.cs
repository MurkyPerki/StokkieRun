using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.UI;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.AssetHandler;


namespace Blok3Game.GameStates
{
    public class LoginScreen : MovableMenuItem
    {
        // Input feilds
        private TextInput usernameInput;
        private TextInput passwordInput;
        private TextInput focusedInput;

        // focus border should be drawn around the focused input field. doesnt work correctly yet but not a priority
        private SpriteGameObject focusBorder;

        // communication with http
        private HttpClient httpClient;
        private string apiBaseUrl = "http://localhost:3000/api"; //api endpoint
        private bool isLoggingIn = false;
        public override Color BackgroundColor => new Color(100, 160, 210);

        public LoginScreen() : base()
        {
            httpClient = new HttpClient(); //used to send login requests
            nextScreenName = GameStateManager.NAME_INPUT_SCREEN;
        }

        public override void Reset()
        {
            base.Reset();

            // create title
            TextGameObject titleText = new TextGameObject("Fonts/TitleFont", 1, "title");
            titleText.Text = "LOGIN";
            titleText.Position = new Vector2(
                (GameEnvironment.Screen.X - titleText.Size.X) / 2,
                50
            );
            titleText.Color = Color.Black;
            AddText(titleText);

            focusBorder = new SpriteGameObject("Images/UI/FocusBorder", 1, "focusBorder");
            Add(focusBorder);

            // username input field
            usernameInput = CreateTextInputField(
                new Vector2((GameEnvironment.Screen.X - 300) / 2, 150),
                "Username:"
            );

            // password input field
            passwordInput = CreateTextInputField(
                new Vector2((GameEnvironment.Screen.X - 300) / 2, 250),
                "Password:"
            );

            SetFocus(usernameInput);

            // login button
            CreateButton(
                new Vector2((GameEnvironment.Screen.X - 200) / 2, 350),
                "Login",
                LoginButton_Clicked
            );

            CreateButton(
                new Vector2((GameEnvironment.Screen.X - 200) / 2, 420),
                "Skip Login",
                SkipLogin_Clicked
            );

            CreateButton(
                new Vector2((GameEnvironment.Screen.X - 200) / 2, 490),
                "Register",
                GoToRegisterScreen
            );
        }

        private void SetFocus(TextInput input)
        {
            if (usernameInput != null)
                usernameInput.SetFocus(false);


            if (passwordInput != null)
                passwordInput.SetFocus(false);


            focusedInput = input;
            input.SetFocus(true);


            if (focusBorder != null)
            {
                focusBorder.Visible = true;


                // Get detailed information about the input field
                Rectangle inputBounds = input.BoundingBox;

                // Horizontal padding calculation
                int horizontalPadding = 50; // Use a smaller value for testing, scaling doesnt work well yet
                int verticalPadding = 5; // Vertical padding for broder


                int targetWidth = inputBounds.Width + horizontalPadding * 2;
                int targetHeight = inputBounds.Height + verticalPadding * 2;

                float scaleX = (float)targetWidth / focusBorder.Sprite.Width;
                float scaleY = (float)targetHeight / focusBorder.Sprite.Height;
                float newScale = Math.Max(scaleX, scaleY);

                Console.WriteLine($"Calculation: target dimensions=({targetWidth}, {targetHeight})");
                Console.WriteLine($"Calculation: scales=({scaleX}, {scaleY}), max={newScale}");

                focusBorder.Scale = newScale;

                Vector2 newPosition = new Vector2(
                    inputBounds.X - horizontalPadding,
                    inputBounds.Y - verticalPadding
                );

                focusBorder.Position = newPosition;

                Console.WriteLine($"Border AFTER: Position=({focusBorder.Position.X}, {focusBorder.Position.Y}), Scale={focusBorder.Scale}");
                Console.WriteLine($"Border AFTER: Expected widht={focusBorder.Sprite.Width * focusBorder.Scale}, Expetced Height={focusBorder.Sprite.Height * focusBorder.Scale}");
                Console.WriteLine($"Border AFTER: Actual Width={focusBorder.Width}, Actual Height={focusBorder.Height}");
                Console.WriteLine("end of debug");
            }
        }

        protected override void HandleIncomingMessages()
        {
            base.HandleIncomingMessages();
        }

        private void GoToRegisterScreen(UIElement sender)
        {
            nextScreenName = GameStateManager.REGISTER_SCREEN;
            Animate(AnimationState.MovingOffscreenInactive);
        }

        private async void LoginButton_Clicked(UIElement sender)
        {
            if (isLoggingIn)
                return;

            if (string.IsNullOrWhiteSpace(usernameInput.Text) || string.IsNullOrWhiteSpace(passwordInput.Text))
            {
                DisplayErrorMessage("Please enter username and password");
                return;
            }

            isLoggingIn = true;

            try
            {
                await AttemptLogin();
            }
            catch (Exception ex)
            {
                DisplayErrorMessage("Error: " + ex.Message);
                isLoggingIn = false;
            }
        }

        private void SkipLogin_Clicked(UIElement sender)
        {
            nextScreenName = GameStateManager.LOBBY_JOIN_OR_CREATE_STATE;
            Animate(AnimationState.MovingOffscreenInactive);
        }

        // try login with credentials
        private async Task AttemptLogin()
        {
            try
            {
                // create logindata object
                var loginData = new
                {
                    username = usernameInput.Text,
                    password = passwordInput.Text
                };

                // convert logindata to json, so it can be sent to the server
                string json = JsonConvert.SerializeObject(loginData);

                // create content object to send to the server
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                //  send post request to the /login endpoint of server api
                HttpResponseMessage response = await httpClient.PostAsync($"{apiBaseUrl}/login", content);

                // read response frmm server
                string responseBody = await response.Content.ReadAsStringAsync();

                // login successful
                if (response.IsSuccessStatusCode)
                {
                    // parse json response to get the token
                    dynamic loginResponse = JsonConvert.DeserializeObject(responseBody);
                    string token = loginResponse.token;

                    // store token and username in the game session
                    GameSession.Current.AuthToken = token;
                    GameSession.Current.Username = usernameInput.Text;

                    // store username for display in game
                    NameInputInscreen.playerName = usernameInput.Text;

                    //obtain user settings
                    await ObtainUserSettings();

                    // next screen
                    nextScreenName = GameStateManager.LOBBY_JOIN_OR_CREATE_STATE;
                    Animate(AnimationState.MovingOffscreenInactive);
                }
                else
                {
                    // if login failed, try to extract and show the error message
                    dynamic errorResponse = JsonConvert.DeserializeObject(responseBody);
                    DisplayErrorMessage(errorResponse.message ?? "Login failed");
                }
            }
            finally
            {
                // reset the isLoggingIn flag so the button can be used again
                isLoggingIn = false;
            }
        }

        public override void HandleInput(InputHelper inputHelper)
        {
            base.HandleInput(inputHelper);

            if (IsActive && inputHelper.MouseLeftButtonPressed)
            {
                if (usernameInput.BoundingBox.Contains(inputHelper.MousePosition))
                {
                    SetFocus(usernameInput);
                }
                else if (passwordInput.BoundingBox.Contains(inputHelper.MousePosition))
                {
                    SetFocus(passwordInput);
                }
            }

            if (IsActive && inputHelper.KeyPressed(Keys.Tab))
            {
                if (focusedInput == usernameInput)
                {
                    SetFocus(passwordInput);
                }
                else
                {
                    SetFocus(usernameInput);
                }
            }

            if (IsActive && inputHelper.KeyPressed(Keys.Enter) && !isLoggingIn)
            {
                LoginButton_Clicked(null);
            }
        }

        //still needs some work but it doesnt crash or error
        private async Task ObtainUserSettings()
        {
            if (string.IsNullOrEmpty(GameSession.Current.AuthToken))
                return;

            httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", GameSession.Current.AuthToken);

            try
            {
                HttpResponseMessage response = await httpClient.GetAsync($"{apiBaseUrl}/user_settings");

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    dynamic userSettings = JsonConvert.DeserializeObject(responseBody);

                    bool musicOn = userSettings.music_on;
                    Console.WriteLine("Music on setting =" + musicOn);

                    GameSession.Current.MusicOn = musicOn;

                    if (musicOn)
                        AudioManager.MusicVolume = 0.5f;
                    else
                        AudioManager.MusicVolume = 0f;

                    AudioManager.ChangeMusicVolume();

                    //GameSession.Current.DynamicUserSettings = userSettings;
                }
                else
                {
                    Console.WriteLine("Did not get user Settings");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error obtaining user settngs" + ex.Message);
            }
        }
	}
}

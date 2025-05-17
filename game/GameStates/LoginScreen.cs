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


namespace Blok3Game.GameStates
{
    public class LoginScreen : MovableMenuItem
    {
        private TextInput usernameInput;
        private TextInput passwordInput;
        private TextInput focusedInput;

        private SpriteGameObject focusBorder;

        private HttpClient httpClient;
        private string apiBaseUrl = "http://localhost:3000"; // Change to your API URL, my laptop localhst
        private bool isLoggingIn = false;
        public LoginScreen() : base()
        {
            httpClient = new HttpClient();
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
            titleText.Color = Color.White;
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
                Rectangle inputBounds = input.BoundingBox;

                int targetWidth = inputBounds.Width;
                int targetHeight = inputBounds.Height;

                
                float scaleX = (float)targetWidth / focusBorder.Sprite.Width;
                float scaleY = (float)targetHeight / focusBorder.Sprite.Height;

                focusBorder.Position = new Vector2(
                    inputBounds.X - (targetWidth - inputBounds.Width) / 2,
                    inputBounds.Y - (targetHeight - inputBounds.Height) / 2
                );

                focusBorder.Scale = Math.Max(scaleX, scaleY);
            }
        }

        protected override void HandleIncomingMessages()
        {
            base.HandleIncomingMessages();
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
            nextScreenName = GameStateManager.NAME_INPUT_SCREEN;
            Animate(AnimationState.MovingOffscreenInactive);
        }

        private async Task AttemptLogin()
        {
            try
            {
                var loginData = new
                {
                    username = usernameInput.Text,
                    password = passwordInput.Text
                };

                string json = JsonConvert.SerializeObject(loginData);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.PostAsync($"{apiBaseUrl}/login", content);
                string responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    dynamic loginResponse = JsonConvert.DeserializeObject(responseBody);
                    string token = loginResponse.token;

                    GameSession.Current.AuthToken = token;
                    GameSession.Current.Username = usernameInput.Text;

                    NameInputInscreen.playerName = usernameInput.Text;

                    nextScreenName = GameStateManager.NAME_INPUT_SCREEN;
                    Animate(AnimationState.MovingOffscreenInactive);
                }
                else
                {
                    dynamic errorResponse = JsonConvert.DeserializeObject(responseBody);
                    DisplayErrorMessage(errorResponse.message ?? "Login failed");
                }
            }
            finally
            {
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
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.Helpers;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System;

namespace Blok3Game.GameStates
{
    public class RegisterScreen : MovableMenuItem
    {
        private TextInput usernameInput;
        private TextInput passwordInput;
        private SpriteGameObject focusBorder;
        private TextInput focusedInput;
        private HttpClient httpClient; // http client for sending requests
        public override Color BackgroundColor => new Color(100, 160, 210); 


        public RegisterScreen() : base()
        {
            httpClient = new HttpClient(); //iniatialize http client
        }

        public override void Reset()
        {
            base.Reset();

            TextGameObject title = new TextGameObject("Fonts/TitleFont", 1, "title");
            title.Text = "REGISTER";
            title.Position = new Vector2((GameEnvironment.Screen.X - title.Size.X) / 2, 50);
            title.Color = Color.Black;
            AddText(title);

            focusBorder = new SpriteGameObject("Images/UI/FocusBorder", 1, "focusBorder");
            Add(focusBorder);

            usernameInput = CreateTextInputField(new Vector2((GameEnvironment.Screen.X - 300) / 2, 150), "Username:");
            passwordInput = CreateTextInputField(new Vector2((GameEnvironment.Screen.X - 300) / 2, 250), "Password:");
            SetFocus(usernameInput);

            CreateButton(new Vector2((GameEnvironment.Screen.X - 200) / 2, 350), "Create Account", RegisterButton_Clicked);
            CreateButton(new Vector2((GameEnvironment.Screen.X - 200) / 2, 420), "Back", BackButton_Clicked);
        }

        private async void RegisterButton_Clicked(UIElement sender)
        {
            // make sure user entered username and password
            if (string.IsNullOrWhiteSpace(usernameInput.Text) || string.IsNullOrWhiteSpace(passwordInput.Text))
            {
                DisplayErrorMessage("Please enter username and password");
                return;
            }

            try
            {
                // make object of registerdata, this later gets sent to server as json
                var registerData = new
                {
                    username = usernameInput.Text,
                    password = passwordInput.Text
                };

                // registerdata to json
                // send post request to server
                string json = JsonConvert.SerializeObject(registerData);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                // send post request to server
                HttpResponseMessage response = await httpClient.PostAsync("http://localhost:3000/api/register", content); // send to api endpoint
                string responseBody = await response.Content.ReadAsStringAsync(); // read response

                // check if response is success
                // if success, go to login screen
                if (response.IsSuccessStatusCode)
                    DisplayErrorMessage("Account created! Go back to log in.");
                else
                {
                    // hte registration failed 
                    // Try to extract a mesage from the response
                    dynamic error = JsonConvert.DeserializeObject(responseBody);
                    DisplayErrorMessage(error.message ?? "Registration failed.");
                }
            }
            catch (Exception ex)
            {
                // caatch unexpected errors (invalid response)
                DisplayErrorMessage("Error: " + ex.Message);
            }
        }

        private void BackButton_Clicked(UIElement sender)
        {
            nextScreenName = GameStateManager.LOGIN_SCREEN;
            Animate(AnimationState.MovingOffscreenInactive);
        }

        public override void HandleInput(InputHelper inputHelper)
        {
            base.HandleInput(inputHelper);

            if (IsActive && inputHelper.MouseLeftButtonPressed)
            {
                if (usernameInput.BoundingBox.Contains(inputHelper.MousePosition))
                    SetFocus(usernameInput);
                else if (passwordInput.BoundingBox.Contains(inputHelper.MousePosition))
                    SetFocus(passwordInput);
            }

            if (IsActive && inputHelper.KeyPressed(Keys.Tab))
            {
                SetFocus(focusedInput == usernameInput ? passwordInput : usernameInput);
            }

            if (IsActive && inputHelper.KeyPressed(Keys.Enter))
                RegisterButton_Clicked(null);
        }

        private void SetFocus(TextInput input)
        {
            usernameInput.SetFocus(false);
            passwordInput.SetFocus(false);
            input.SetFocus(true);
            focusedInput = input;

            Rectangle inputBounds = input.BoundingBox;
            focusBorder.Visible = true;
            focusBorder.Position = new Vector2(inputBounds.X - 40, inputBounds.Y - 5);
            focusBorder.Scale = Math.Max(
                (float)(inputBounds.Width + 80) / focusBorder.Sprite.Width,
                (float)(inputBounds.Height + 10) / focusBorder.Sprite.Height
            );
        }
    }
}

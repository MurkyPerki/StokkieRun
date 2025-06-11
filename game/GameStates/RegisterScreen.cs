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
        private SpriteGameObject focusArrow;
        private HttpClient httpClient; // http client for sending requests
        private string apiBaseUrl = "https://doogaacaazii36-pb4gdg2425.hbo-ict.cloud/api"; 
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

            focusArrow = new SpriteGameObject("Images/UI/focusarrow", 1, "focusArrow");
            Add(focusArrow);

            usernameInput = CreateTextInputField(new Vector2((GameEnvironment.Screen.X - 300) / 2, 150), "Username:");
            passwordInput = CreateTextInputField(new Vector2((GameEnvironment.Screen.X - 300) / 2, 250), "Password:");
            InputFocusManager.SetFocus(usernameInput);

            CreateButton(new Vector2((GameEnvironment.Screen.X - 200) / 2, 350), "Create Account", RegisterButton_Clicked);
            CreateButton(new Vector2((GameEnvironment.Screen.X - 200) / 2, 420), "Back", BackButton_Clicked);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            var input = InputFocusManager.FocusedInput;

            if (input != null && (input == usernameInput || input == passwordInput))
            {
                Rectangle bounds = input.BoundingBox;
                focusArrow.Visible = true;

                focusArrow.Position = new Vector2(bounds.Left - 75, bounds.Center.Y - 160);

                float baseScale = 0.1f;
                float pulse = baseScale + 0.005f * (float)Math.Sin(gameTime.TotalGameTime.TotalSeconds * 4);
                focusArrow.Scale = pulse;
            }
            else
            {
                focusArrow.Visible = false;
            }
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
                HttpResponseMessage response = await httpClient.PostAsync($"{apiBaseUrl}/api/register", content); // send to api endpoint
                string responseBody = await response.Content.ReadAsStringAsync(); // read response

                // check if response is success
                // if success, go to login screen
                if (response.IsSuccessStatusCode)
                {
                    DisplayErrorMessage("Account created! Go back to log in.");
                }
                else
                {
                    // check if the response contains valid JSON
                    if (!string.IsNullOrEmpty(responseBody) && responseBody.StartsWith("{"))
                    {
                        try
                        {
                            dynamic error = JsonConvert.DeserializeObject(responseBody);
                            DisplayErrorMessage(error.message ?? "Registration failed.");
                        }
                        catch
                        {
                            DisplayErrorMessage($"Registration failed. Status: {(int)response.StatusCode}");
                        }
                    }
                    else
                    {
                        // if not json, display the status code and raw response for debugging
                        DisplayErrorMessage($"Error: {(int)response.StatusCode} - {responseBody.Substring(0, Math.Min(responseBody.Length, 100))}");
                    }
                }
            }
            catch (Exception ex)
            {
                // catch unexpected errors (invalid response)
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
                    InputFocusManager.SetFocus(usernameInput);
                else if (passwordInput.BoundingBox.Contains(inputHelper.MousePosition))
                    InputFocusManager.SetFocus(passwordInput);
            }

            if (IsActive && inputHelper.KeyPressed(Keys.Tab))
            {
                if (InputFocusManager.FocusedInput == usernameInput)
                    InputFocusManager.SetFocus(passwordInput);
                else
                    InputFocusManager.SetFocus(usernameInput);
            }
        }
    }
}

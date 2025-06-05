using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;


namespace Blok3Game.GameStates
{
    public class LeaderboardEntry
    {
        public int user_id { get; set; }
        public string username { get; set; }
        public int rating { get; set; }
        public int games_played { get; set; }
        public int wins { get; set; }
        public int losses { get; set; }
    }

    public class LeaderboardScreen : MovableMenuItem
    {
        private List<LeaderboardEntry> leaderboard = new List<LeaderboardEntry>();
        private SpriteFont font;

        public LeaderboardScreen()
        {
            font = GameEnvironment.AssetManager.Content.Load<SpriteFont>("Fonts/SpriteFont");
        }

        public override void Reset()
        {
            base.Reset();
            LoadContent(); // Call LoadContent when the screen is reset/displayed
        }

        public async void LoadContent()
        {
            try
            {
                leaderboard = await FetchLeaderboardAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load leaderboard: {ex.Message}");
            }
        }

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            base.Draw(gameTime, spriteBatch);
            int y = 100;
            foreach (var entry in leaderboard)
            {
                spriteBatch.DrawString(font, $"{entry.user_id} | {entry.username} | MMR: {entry.rating} | {entry.wins}W/{entry.losses}L", new Vector2(100, y), Color.White);
                y += 30;
            }
        }

        public static async Task<List<LeaderboardEntry>> FetchLeaderboardAsync()
        {
            using (var client = new HttpClient())
            {
                var response = await client.GetStringAsync("http://localhost:3000/api/leaderboard");
                return JsonConvert.DeserializeObject<List<LeaderboardEntry>>(response);
            }
        }
    }
}
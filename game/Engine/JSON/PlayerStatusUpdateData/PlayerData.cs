using System.Security.Cryptography;

namespace Blok3Game.Engine.JSON
{
    public class PlayerData
    {
        public string Name { get; set; }
        public string UserId { get; set; }

        public string Role { get; set; } //to asign who is player 1 and player 2

        public PlayerData()
        { 
            
        }
    }
}

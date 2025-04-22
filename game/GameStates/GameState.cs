using System.Numerics;
using Blok3Game.Engine.GameObjects;
using Blok3Game.playerAbilities.Walls;
using Blok3Game.Grid;

namespace Blok3Game.GameStates
{
    public class GameState : GameObjectList
    {

        public GameState() : base()
        {
            Add(new GridManager(this));
        }
    }
}

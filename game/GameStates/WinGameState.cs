using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;
using System;

namespace Blok3Game.GameStates
{
    public class WinGameState : MovableMenuItem
    {
        private string _winningPlayer;

        public WinGameState(string winningPlayer)
        {
            _winningPlayer = winningPlayer;

            TextGameObject winText = CreateText(new Vector2(600, 200), $"{_winningPlayer} wins!");
            winText.Color = Color.White;

            CreateButton(new Vector2(600, 300), "Return to Menu", OnReturnToMenu);
            CreateButton(new Vector2(600, 370), "Play Again", OnPlayAgain);
        }

        private void OnReturnToMenu(UIElement element)
        {
            nextScreenName = "Start Screen"; 
            Animate(AnimationState.MovingOffscreenInactive);
        }

        private void OnPlayAgain(UIElement element)
        {
            var gameState = (GameState)GameEnvironment.GameStateManager.GetGameState("Game");
            gameState.ResetGame();
            GameEnvironment.GameStateManager.SwitchTo("Game");
        }

        public override void Reset()
        {
            base.Reset();
            Animate(AnimationState.MovingInscreenInactive);
        }
    }
}

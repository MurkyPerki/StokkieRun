using System;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

public class UIButton : Button
{
    private string normalSpritePath = "demo button 1";
    private string hoverSpritePath = "demo button 1b";
    public event EventHandler Clicked;

    public UIButton(Vector2 position, float scale) : base( position, scale, "demo button 1")
    {
        
    }
    public float Width => background.Width;
    public float Height => background.Height;

    public override void HandleInput(InputHelper inputHelper)
    {
        if (!Visible) return;

        base.HandleInput(inputHelper);

        
        

        switch (UIElementState)
        {
            case UIElementMouseState.Hover:
            case UIElementMouseState.Pressed:
                background.LoadSprite("Images/UI/" + hoverSpritePath);
                Console.WriteLine("hover");
                
			break;
		default:
			background.LoadSprite("Images/UI/" + normalSpritePath);
			break;
        }

        if( UIElementState == UIElementMouseState.Pressed && inputHelper.MouseLeftButtonPressed)
        {
            
            GameEnvironment.AssetManager.AudioManager.PlaySoundEffect("button_agree");
            Clicked?.Invoke(this, EventArgs.Empty);
           
        }
    }
    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        if (!Visible) 
        {
            return;
        }
        base.Draw(gameTime, spriteBatch);
    }
}
using System;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

public class UIButton : Button
{
    private string normalSpritePath = "demo button 1";
    private string hoverSpritePath = "demo button 1b";

    public UIButton(Vector2 position, float scale) : base( position, scale, "demo button 1")
    {
        
    }

    public override void HandleInput(InputHelper inputHelper)
    {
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
            Console.WriteLine("click");
           
        }
    }
}
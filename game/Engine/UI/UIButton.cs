using System;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

public class UIButton : Button
{
    private string normalSpritePath = "demo button 2";
    private string hoverSpritePath = "demo button 2b";
    private string disableSpritePath = "demo button 2c";
    public event EventHandler Clicked;

    public UIButton(Vector2 position, float scale) : base(position, scale, "demo button 2")
    {

    }
    public float Width => background.Width;
    public float Height => background.Height;

    public override void HandleInput(InputHelper inputHelper)
    {
        if (!Visible) return;

        base.HandleInput(inputHelper);

        if (Disabled)
        {
            background.LoadSprite("Images/UI/" + disableSpritePath); 
            return;
        }




        switch (UIElementState)
        {
            case UIElementMouseState.Hover:
            case UIElementMouseState.Pressed:
                background.LoadSprite("Images/UI/" + hoverSpritePath);

                break;
            default:
                background.LoadSprite("Images/UI/" + normalSpritePath);
                break;
        }

        if (UIElementState == UIElementMouseState.Pressed && inputHelper.MouseLeftButtonPressed)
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
    public bool Enabled
    {
        get => !Disabled;
        set => Disabled = !value;
    }
}
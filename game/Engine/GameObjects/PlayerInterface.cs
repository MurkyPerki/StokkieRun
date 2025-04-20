using System;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;

public class PlayerInterface : GameObjectList
{
    private UIButton MoveButton;
    private UIButton ActionButton;

    public PlayerInterface() : base()
    {
        MoveButton = new UIButton(new Vector2(1000, 200), 2f);
        MoveButton.Text = "MOVE";
        Add(MoveButton);

        ActionButton = new UIButton(new Vector2(1300, 200), 2f);
        ActionButton.Text = "ACTION";
        Add(ActionButton);
    }

}
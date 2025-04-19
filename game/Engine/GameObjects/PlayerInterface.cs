using System;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;

public class PlayerInterface : GameObjectList
{
    public Button MoveButton;
    public Button ActionButton;

    public PlayerInterface() : base()
    {
        MoveButton = new Button(new Vector2(1000, 200), 2f, "demo button 1");
        MoveButton.Text = "MOVE";
        Add(MoveButton);

        ActionButton = new Button(new Vector2(1300, 200), 2f, "demo button 1");
        ActionButton.Text = "ACTION";
        Add(ActionButton);
    }

}
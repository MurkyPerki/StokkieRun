using System;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;

public class PlayerInterface : GameObjectList
{
    private UIButton moveButton;
    private UIButton actionButton;

    private UIButton backButton;

    public PlayerInterface() : base()
    {
        moveButton = new UIButton(new Vector2(1000, 200), 2f);
        moveButton.Text = "MOVE";
        moveButton.Clicked += MainClick;
        Add(moveButton);

        actionButton = new UIButton(new Vector2(1300, 200), 2f);
        actionButton.Text = "ACTION";
        actionButton.Clicked += MainClick;
        Add(actionButton);

        backButton = new UIButton(new Vector2(1000, 400), 2f);
        backButton.Text = "BACK";
        backButton.Visible = false;
        backButton.Clicked += BackClick;
        Add(backButton);
    }

    private void MainClick(object sender, EventArgs e)
    {
        UIButton clickedButton = sender as UIButton;

        moveButton.Visible = false;
        actionButton.Visible = false;

        //backButton.Position = clickedButton.Position;
        backButton.Visible = true;
    }

    private void BackClick(object sender, EventArgs e)
    {
        Console.WriteLine("backback");
        moveButton.Visible = true;
        actionButton.Visible = true;
        backButton.Visible = false;
    }

    public override void HandleInput(InputHelper inputHelper)
    {
        base.HandleInput(inputHelper);
    }

    public override void Reset()
    {
        base.Reset();
        moveButton.Visible = true;
        actionButton.Visible = true;
        backButton.Visible = false;

    }

    

}
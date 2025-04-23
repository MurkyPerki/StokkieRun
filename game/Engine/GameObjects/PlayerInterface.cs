using System;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.UI;
using Blok3Game.playerAbilities.Walls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class PlayerInterface : GameObjectList
{
    private bool player1Turn = true;
    private UIButton moveButton;
    private UIButton actionButton;

    private UIButton backButton;
    private UIButton upButton;
    private UIButton downButton;
    private UIButton leftButton;
    private UIButton rightButton;
    private TextGameObject currentPlayer;
    private WallManager _wallManager;

   
    public PlayerInterface(WallManager wallManager) : base() 
    { //here I create instances of all buttons, will refactor it asap because its a long stretch of code now

    _wallManager = wallManager;
        currentPlayer = new TextGameObject("Fonts/Spritefont", 0, "turn");
        currentPlayer.Text = "PLAYER 1";
        currentPlayer.Position = new Vector2(1000, 50);
        Add(currentPlayer);

        moveButton = new UIButton(new Vector2(1000, 200), 2f);
        moveButton.Text = "MOVE";
        moveButton.Clicked += MainClick;
        Add(moveButton);

        actionButton = new UIButton(new Vector2(1300, 200), 2f);
        actionButton.Text = "ACTION";
        actionButton.Clicked += ActionClick;
        Add(actionButton);

        backButton = new UIButton(new Vector2(1000, 600), 2f);
        backButton.Text = "BACK";
        backButton.Visible = false;
        backButton.Clicked += BackClick;
        Add(backButton);

        upButton = new UIButton(new Vector2(1000, 200 - moveButton.Height), 2f);
        upButton.Text = "UP";
        upButton.Visible = false;
        upButton.Clicked += DirectionClick;
        Add(upButton);

        downButton = new UIButton(new Vector2(1000, 200 + moveButton.Height), 2f);
        downButton.Text = "DOWN";
        downButton.Visible = false;
        downButton.Clicked += DirectionClick;
        Add(downButton);

        leftButton = new UIButton(new Vector2(1000 - moveButton.Width, 200), 2f);
        leftButton.Text = "LEFT";
        leftButton.Visible = false;
        leftButton.Clicked += DirectionClick;
        Add(leftButton);

        rightButton = new UIButton(new Vector2(1000 + moveButton.Width, 200), 2f);
        rightButton.Text = "RIGHT";
        rightButton.Visible = false;
        rightButton.Clicked += DirectionClick;
        Add(rightButton);

    }

    private void MainClick(object sender, EventArgs e) //When one of the action buttons is clicked
    {
        UIButton clickedButton = sender as UIButton;

        moveButton.Visible = false;
        actionButton.Visible = false;

        //backButton.Position = clickedButton.Position;
        backButton.Visible = true;
        upButton.Visible = true;
        downButton.Visible = true;
        leftButton.Visible = true;
        rightButton.Visible = true;
    }

    private void ActionClick(object sender, EventArgs e) //When one of the action buttons is clicked
    {
        UIButton clickedButton = sender as UIButton;
        _wallManager.InitiateWallPlacing();

        moveButton.Visible = false;
        actionButton.Visible = false;

        //backButton.Position = clickedButton.Position;
        backButton.Visible = true;
        /*upButton.Visible = true;
        downButton.Visible = true;
        leftButton.Visible = true;
        rightButton.Visible = true;*/

    }

    private void BackClick(object sender, EventArgs e) //When you click back
    {
        moveButton.Visible = true;
        actionButton.Visible = true;
        backButton.Visible = false;
        upButton.Visible = false;
        downButton.Visible = false;
        leftButton.Visible = false;
        rightButton.Visible = false;
    }

    private void DirectionClick(object sender, EventArgs e) //When you choose an action that ends your turn
    {
        moveButton.Visible = true;
        actionButton.Visible = true;
        backButton.Visible = false;
        upButton.Visible = false;
        downButton.Visible = false;
        leftButton.Visible = false;
        rightButton.Visible = false;
        player1Turn = !player1Turn;

         currentPlayer.Text = player1Turn ? "PLAYER 1" : "PLAYER 2";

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
        upButton.Visible = false;
        downButton.Visible = false;
        leftButton.Visible = false;
        rightButton.Visible = false;

    }

    

}
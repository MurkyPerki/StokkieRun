using System;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.UI;
using Blok3Game.playerAbilities.Walls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class PlayerInterface : GameObjectList
{
    public bool TurnEnds = false;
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

        moveButton = CreateButton("MOVE", new Vector2(1000, 200), MainClick);
        actionButton = CreateButton("ACTION", new Vector2(1300, 200), ActionClick);
        backButton = CreateButton("BACK", new Vector2(1000, 600), BackClick, false);
        upButton = CreateButton("UP", new Vector2(1000, 200 - moveButton.Height), DirectionClick, false);
        downButton = CreateButton("DOWN", new Vector2(1000, 200 + moveButton.Height), DirectionClick, false);
        leftButton = CreateButton("LEFT", new Vector2(1000 - moveButton.Width, 200), DirectionClick, false);
        rightButton = CreateButton("RIGHT", new Vector2(1000 + moveButton.Width, 200), DirectionClick, false);
    }

    private UIButton CreateButton(string text, Vector2 position, EventHandler clickHandler, bool visible = true){

    var button = new UIButton(position, 2f);
    button.Text = text;
    button.Visible = visible;
    button.Clicked += clickHandler;
    Add(button);
    return button;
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
        SwitchTurn();

    }

    public void SwitchTurn()
    {
        player1Turn = !player1Turn;
        currentPlayer.Text = player1Turn ? "PLAYER 1" : "PLAYER 2";
        


    }

    public override void HandleInput(InputHelper inputHelper)
    {
        base.HandleInput(inputHelper);
    }
    public override void Update(GameTime gameTime)
    {
    base.Update(gameTime);

    /*if (TurnEnds)
    {
        SwitchTurn();
        TurnEnds = false; // Reset the flag after switching
    }*/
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
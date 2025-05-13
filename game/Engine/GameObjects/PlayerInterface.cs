using System;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.UI;
using Blok3Game.Grid;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.playerAbilities.Walls;
using Blok3Game.GameObjects;

public class PlayerInterface : GameObjectList
{
    private bool player1Turn = true;

    private GridManager _gridManager;
    private TurnManager _turnmanager;
    private GameObjectList _gameObjectList;
    private WallPlacer wallPlacer;
    private UIButton moveButton;
    private UIButton actionButton;

    private UIButton backButton;
    private UIButton upButton;
    private UIButton downButton;
    private UIButton leftButton;
    private UIButton rightButton;
    private TextGameObject currentPlayer;

   
    public PlayerInterface(GridManager gridManager, GameObjectList gameObjectList, TurnManager turnManager) : base() 
    { //here I create instances of all buttons, will refactor it asap because its a long stretch of code now
        _gridManager = gridManager;
        _gameObjectList = gameObjectList;
        _turnmanager = turnManager;

        _turnmanager.OnTurnChanged += HandleTurnChanged;

        currentPlayer = new TextGameObject("Fonts/TitleFont", 0, "turn");
        currentPlayer.Text = player1Turn ? NameInputInscreen.playerName : "PLAYER 2";
        currentPlayer.Position = new Vector2(1000, 50);
        Add(currentPlayer);

        moveButton = new UIButton(new Vector2(1000, 200), 2f);
        moveButton.Text = "MOVE";
        moveButton.Clicked += MainClick;
        Add(moveButton);

        actionButton = new UIButton(new Vector2(1300, 200), 2f);
        actionButton.Text = "PLACE WALLS";
        actionButton.Clicked += WallClick;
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
        UpdateCurrentPlayerText();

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

    private void BackClick(object sender, EventArgs e) //When you click back
    {
        moveButton.Visible = true;
        actionButton.Visible = true;
        backButton.Visible = false;
        upButton.Visible = false;
        downButton.Visible = false;
        leftButton.Visible = false;
        rightButton.Visible = false;

        if(wallPlacer != null)
        {
            _gameObjectList.Remove(wallPlacer);
            wallPlacer = null;
        }
    }

    private void WallClick(object sender, EventArgs e)
    {
         moveButton.Visible = false;
        actionButton.Visible = false;
        backButton.Visible = true;
        upButton.Visible = false;
        downButton.Visible = false;
        leftButton.Visible = false;
        rightButton.Visible = false;

        wallPlacer = new WallPlacer(_gridManager, _gameObjectList);
    wallPlacer.OnWallPlaced += () =>
    {
        moveButton.Visible = true;
        actionButton.Visible = true;
        backButton.Visible = false;

        wallPlacer = null;
        _turnmanager.EndTurn();
    };

    _gameObjectList.Add(wallPlacer);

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
        _turnmanager.EndTurn();


    }

    public override void HandleInput(InputHelper inputHelper)
    {
        base.HandleInput(inputHelper);
    }

    private void UpdateCurrentPlayerText()
    {
        var current = _turnmanager.CurrentPlayer;

        currentPlayer.Text = string.IsNullOrEmpty(current.Name) ? "PLAYER" : current.Name.ToUpper();
    }

    private void HandleTurnChanged(Player current)
    {
        UpdateCurrentPlayerText();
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
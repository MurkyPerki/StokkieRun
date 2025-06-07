using System;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.UI;
using Blok3Game.Grid;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.playerAbilities.Walls;
using Blok3Game.GameObjects;
using Blok3Game.Engine.AssetHandler;
using Blok3Game;
using Blok3Game.Engine.SocketIOClient;
using Blok3Game.Engine.JSON;


public class PlayerInterface : GameObjectList
{
    public event Action ExitGame;
    private bool player1Turn = true;
    private bool isMusicOn = true;
    private Player _currentPlayer;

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
    private TextGameObject currentName;
    private TextGameObject musicStatus;

    private UIButton muteButton;
    private UIButton exitButton;


    public PlayerInterface(GridManager gridManager, GameObjectList gameObjectList, TurnManager turnManager, Player currentPlayer) : base()
    { //here I create instances of all buttons, will refactor it asap because its a long stretch of code now
        _currentPlayer = currentPlayer;

        _gridManager = gridManager;
        _gameObjectList = gameObjectList;
        _turnmanager = turnManager;

        _turnmanager.OnTurnChanged += HandleTurnChanged;



        currentName = new TextGameObject("Fonts/TitleFont", 0, "turn");
        currentName.Text = player1Turn ? NameInputInscreen.playerName : "PLAYER 2";
        currentName.Position = new Vector2(1000, 50);
        Add(currentName);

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

        muteButton = new UIButton(new Vector2(1400, 700), 1.5f);
        muteButton.Text = "MUSIC ON";
        muteButton.Clicked += MusicClick;
        Add(muteButton);

        exitButton = new UIButton(new Vector2(1500, 700), 1.5f);
        exitButton.Text = "EXIT";
        exitButton.Clicked += ExitClick;
        Add(exitButton);

        //Commented out, this was only for testing purposes but might need it later
        /*musicStatus = new TextGameObject("Fonts/TitleFont", 1, "musicStatus");
        musicStatus.Position = new Vector2(650, 650);
        Add(musicStatus);

        UpdateMusicStatusText(GameSession.Current.MusicOn);*/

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

        if (wallPlacer != null)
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
        UIButton clickedButton = sender as UIButton;
        Vector2 movement = Vector2.Zero;

        if (_currentPlayer == _turnmanager.CurrentPlayer)
        {
            if (clickedButton == upButton)
                movement = new Vector2(0, -1);
            else if (clickedButton == downButton)
                movement = new Vector2(0, 1);
            else if (clickedButton == leftButton)
                movement = new Vector2(-1, 0);
            else if (clickedButton == rightButton)
                movement = new Vector2(1, 0);

            bool moveSuccessful = TryMovePlayer(movement);


            moveButton.Visible = true;
            actionButton.Visible = true;
            backButton.Visible = false;
            upButton.Visible = false;
            downButton.Visible = false;
            leftButton.Visible = false;
            rightButton.Visible = false;

        }
        else
        {
            moveButton.Visible = true;
            actionButton.Visible = true;
            backButton.Visible = false;
            upButton.Visible = false;
            downButton.Visible = false;
            leftButton.Visible = false;
            rightButton.Visible = false;

        }




    }

    private void MusicClick(object sender, EventArgs e)
    {

        isMusicOn = !isMusicOn;
        if (isMusicOn)
        {
            AudioManager.MusicVolume = 0.5f;
            muteButton.Text = "MUSIC ON";
        }
        else
        {
            AudioManager.MusicVolume = 0f;
            muteButton.Text = "MUSIC OFF";
        }

        AudioManager.ChangeMusicVolume();

    }
    public void SetMusicOn(bool isOn)
    {
        isMusicOn = isOn;
        if (isMusicOn)
        {
            AudioManager.MusicVolume = 0.5f;
            muteButton.Text = "MUSIC ON";
        }
        else
        {
            AudioManager.MusicVolume = 0f;
            muteButton.Text = "MUSIC OFF";
        }
        AudioManager.ChangeMusicVolume();
        UpdateMusicStatusText(isMusicOn);
    }
    private void UpdateMusicStatusText(bool isOn)
    {
        if (musicStatus != null)
            musicStatus.Text = "Music setting: " + (isOn ? "ON" : "OFF");

    }

    private void ExitClick(object sender, EventArgs e)
    {
        ExitGame?.Invoke();
    }

    private bool TryMovePlayer(Vector2 movement)
    {
        Vector2 currentGridPos = _gridManager.ScreenToGridCoordinates(_currentPlayer.Position);
        Vector2 newGridPos = currentGridPos + movement * 2;

        if (!IsWithinGridBounds(newGridPos))
            return false;

        if (_gridManager.IsWallBetween(currentGridPos, newGridPos))
            return false;

        bool moveSuccessful = _currentPlayer.TryMoveTo(newGridPos);
        if (_currentPlayer.TryMoveTo(newGridPos))
        {
            _gridManager.MoveTo(currentGridPos, newGridPos/*, _currentPlayer*/);
        }

        return moveSuccessful;
    }

    public override void HandleInput(InputHelper inputHelper)
    {
        base.HandleInput(inputHelper);
    }

    private void UpdateCurrentPlayerText()
    {
        var current = _turnmanager.CurrentPlayer;

        currentName.Text = string.IsNullOrEmpty(current.Name) ? "PLAYER" : current.Name.ToUpper();
    }

    private void HandleTurnChanged(Player current)
    {
        UpdateCurrentPlayerText();
        _currentPlayer = current;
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

    private bool IsWithinGridBounds(Vector2 gridCoord)
    {
        int x = (int)gridCoord.X;
        int y = (int)gridCoord.Y;

        return x >= 3 && x <= 20 &&
            y >= 3 && y <= 20;
    }
    public void SubscribeToNamePacket()
    {

        Console.WriteLine("here too");
        SocketClient.Instance.SubscribeToDataPacket<PlayerNameDataPacket>(packet =>
        {    if (packet == null)
    {
        Console.WriteLine("Packet is null"); 
        return;
    }

    if (packet.Players == null)
    {
        Console.WriteLine("Players array is null");//I dont understand why Im getting this
        return;
    }
            
            Console.WriteLine("Received PlayerNameDataPacket:");
            foreach (var player in packet.Players)
                {
                    Console.WriteLine($"{player.Name} ({player.Role})");
                }
            });

    }
}
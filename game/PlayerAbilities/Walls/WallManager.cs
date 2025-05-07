using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Grid;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


namespace Blok3Game.playerAbilities.Walls;


public class WallManager : GameObject
{
    private enum WallRotation {Horizontal, Vertical}

    // pos
    private Vector2 _position;
    private Vector2 _gridPosition;

    private Vector2 _mousePosition;

    //sprites
    private Texture2D _currentTexture;
    private Texture2D _horizontalTexture = GameEnvironment.AssetManager.GetSprite("Images/PlayerAbilities/Walls/HorizontalWallHolo");
    private Texture2D _verticalTexture = GameEnvironment.AssetManager.GetSprite("Images/PlayerAbilities/Walls/VerticalWallHolo");
    private Texture2D _invalidHorizontalTexture = GameEnvironment.AssetManager.GetSprite("Images/PlayerAbilities/Walls/HorizontalWallHoloInvalid");
    private Texture2D _invalidVerticalTexture = GameEnvironment.AssetManager.GetSprite("Images/PlayerAbilities/Walls/VerticalWallHoloInvalid");


    //Wall placing
    private WallRotation _rotation = WallRotation.Horizontal;
    private int _wallCanPlaceAmount;
    private bool _validWallLocation = false;

    private Vector2 _borderParameters;
    private Vector2 _horizontalWallBorder = new (2,2);
    private Vector2 _verticalWallBorder = new (2,3);

    //input
    private MouseState _currentMouseState;
    private MouseState _previousMouseState;

    //references
    private GameObjectList _gameObjectList;
    private GridManager _gridManager;

    public WallManager(GridManager gridManager, GameObjectList gameObjectList, int amountOfwallsCanPlace, int layer = 2, string id = "wallManager") : base(layer, id)
    {   
        _currentTexture = _horizontalTexture;
        _wallCanPlaceAmount = amountOfwallsCanPlace;

        //references 
        _gridManager = gridManager;
        _gameObjectList = gameObjectList;
    }

    public override void Update(GameTime gameTime)
    {
        _borderParameters = _rotation == WallRotation.Horizontal ? _horizontalWallBorder : _verticalWallBorder;
        _mousePosition = _gridManager.ScreenCoordinateCorrection(_mousePosition, _borderParameters);
        _position = _gridManager.ClosestIntersection(_mousePosition);
        _gridPosition = _gridManager.ScreenToGridCoordinates(_position);

        CheckIfValidWallLocation();
        SpriteUpdate();
    }

    public void SpriteUpdate()
    {
        if (_validWallLocation)
            _currentTexture = (_rotation == WallRotation.Horizontal) ? _horizontalTexture : _verticalTexture;

        else
            _currentTexture = (_rotation == WallRotation.Horizontal) ? _invalidHorizontalTexture : _invalidVerticalTexture;
    }

    public override void HandleInput(InputHelper inputHelper)
    {
        _mousePosition = inputHelper.MousePosition;
        _currentMouseState = inputHelper.CurrentMouseState;
        _previousMouseState = inputHelper.PreviousMouseState;

        if (_currentMouseState.RightButton == ButtonState.Pressed && 
            _previousMouseState.RightButton == ButtonState.Released)
            ChangeWallRotation();

        else if (_currentMouseState.LeftButton == ButtonState.Pressed && 
            _previousMouseState.LeftButton == ButtonState.Released &&
            _validWallLocation)
            PlaceWall();
    }

    private void CheckIfValidWallLocation()
    {
        _validWallLocation = false;

        if(_gridManager.OnTile(_gridPosition) == GridObject.Empty)
        {
            if (_rotation == WallRotation.Horizontal)
            {
                if(_gridManager.OnTile(_gridPosition + new Vector2(-1, 0)) == GridObject.Empty && 
                   _gridManager.OnTile(_gridPosition + new Vector2(1, 0)) == GridObject.Empty)
                   _validWallLocation = true;
            }

            else if (_rotation == WallRotation.Vertical)
            {
                if(_gridManager.OnTile(_gridPosition + new Vector2(0, -1)) == GridObject.Empty && 
                   _gridManager.OnTile(_gridPosition + new Vector2(0, 1)) == GridObject.Empty)
                   _validWallLocation = true;
            }
        }
    }

    private void PlaceWall()
    {
        int x = (int)_gridPosition.X;
        int y = (int)_gridPosition.Y;

        Console.WriteLine($"wall placed: Wall at grid position ({x}, {y})");

        if (_rotation == WallRotation.Horizontal)
        {
            _gameObjectList.Add(new HorizontalWall(_position, 1, "HorizontalWall"));
            _gridManager.AddToGrid(_gridPosition, GridObject.Wall);
            _gridManager.AddToGrid(_gridPosition + new Vector2(-1, 0), GridObject.Wall);
            _gridManager.AddToGrid(_gridPosition + new Vector2(1, 0), GridObject.Wall);
            
            Console.WriteLine($"wall blocks: Paths ({x-1},{y})->({x},{y}) and ({x},{y})->({x+1},{y})");
            _gridManager.BlockPath(new Point(x - 1, y), new Point(x, y));
            _gridManager.BlockPath(new Point(x, y), new Point(x + 1, y));
        }

        else if (_rotation == WallRotation.Vertical)
        {
            _gameObjectList.Add(new VerticalWall(_position, 1, "VerticalWall"));
            _gridManager.AddToGrid(_gridPosition, GridObject.Wall);
            _gridManager.AddToGrid(_gridPosition + new Vector2(0, -1), GridObject.Wall);
            _gridManager.AddToGrid(_gridPosition + new Vector2(0, 1), GridObject.Wall);

            Console.WriteLine($"wall blocks: Paths ({x},{y-1})->({x},{y}) and ({x},{y})->({x},{y+1})");
            _gridManager.BlockPath(new Point(x, y - 1), new Point(x, y));
            _gridManager.BlockPath(new Point(x, y), new Point(x, y + 1));
        }

        WallManagerManagerLol();
    }

    private void WallManagerManagerLol()
    {
        _wallCanPlaceAmount -= 1;
        if(_wallCanPlaceAmount <= 0)
            _gameObjectList.Remove(this);
    }

    private void ChangeWallRotation()
    {
        _rotation = (_rotation == WallRotation.Horizontal) ? WallRotation.Vertical : WallRotation.Horizontal;
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        Vector2 centerCorrection = new Vector2(_currentTexture.Width/2, _currentTexture.Height/2);
        spriteBatch.Draw(_currentTexture, _position - centerCorrection, Color.White);
    }
}




using System;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Grid;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


namespace Blok3Game.playerAbilities.Walls;

public enum WallRotation {Horizontal, Vertical}

public class WallPlacer : GameObject
{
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

    public event Action OnWallPlaced;

    private Vector2 _borderParameters;
    private Vector2 _horizontalWallBorder = new (2,2);
    private Vector2 _verticalWallBorder = new (2,3);

    //input
    private MouseState _currentMouseState;
    private MouseState _previousMouseState;

    //references
    private GameObjectList _gameObjectList;
    private GridManager _gridManager;

    private PlayerInterface _playerInterface;


    public WallPlacer(GridManager gridManager, GameObjectList gameObjectList, PlayerInterface playerInterface, int amountOfwallsCanPlace, int layer = 2, string id = "wallPlacer") : base(layer, id)
    {   
        _currentTexture = _horizontalTexture;
        _wallCanPlaceAmount = amountOfwallsCanPlace;

        //references 
        _gridManager = gridManager;
        _gameObjectList = gameObjectList;
        _playerInterface = playerInterface;
    }

    public override void Update(GameTime gameTime)
    {
        _borderParameters = _rotation == WallRotation.Horizontal ? _horizontalWallBorder : _verticalWallBorder;
        _position = _gridManager.ScreenCoordinateCorrection(_mousePosition, _borderParameters);
        _position = _gridManager.ClosestIntersection(_position);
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
        //if (!_playerInterface.IsPlacingWalls) return;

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

        //Check if grid nodes are free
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

        //Check if inside The grid
        _validWallLocation = _gridManager.IsOnGrid(_mousePosition);
    }

    private void PlaceWall()
    {
        _gameObjectList.Add(new WallSprite(_position, _rotation, 1, "VerticalWall"));
        _gridManager.AddToGrid(_gridPosition, GridObject.Wall);

        if (_rotation == WallRotation.Horizontal)
        {
            _gridManager.AddToGrid(_gridPosition + new Vector2(-1, 0), GridObject.Wall);
            _gridManager.AddToGrid(_gridPosition + new Vector2(1, 0), GridObject.Wall);  
        }

        else if (_rotation == WallRotation.Vertical)
        {
            _gridManager.AddToGrid(_gridPosition + new Vector2(0, -1), GridObject.Wall);
            _gridManager.AddToGrid(_gridPosition + new Vector2(0, 1), GridObject.Wall);
        }

        OnWallPlaced?.Invoke();
        WallPlacerManager();
    }

    private void WallPlacerManager()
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




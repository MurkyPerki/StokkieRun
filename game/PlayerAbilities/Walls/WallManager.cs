using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Grid;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Blok3Game.playerAbilities.Walls;


public class WallManager : GameObject
{
    private enum WallRotation
    {
        Horizontal,
        Vertical
    }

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
    private WallRotation _rotation;

    //input
    private MouseState _currentMouseState;
    private MouseState _previousMouseState;

    //reference
    private GameObjectList _gameObjectList;
    private bool _validWallLocation = true;

    private int _walCanPlaceAmount;

    private GridManager _gridManager;


    public WallManager(GridManager gridManager, GameObjectList gameObjectList, int amountOfwallsCanPlace, int layer = 2, string id = "wallManager") : base(layer, id)
    {   
        _rotation = WallRotation.Horizontal;
        _gameObjectList = gameObjectList;
        _currentTexture = _horizontalTexture;
        _walCanPlaceAmount = amountOfwallsCanPlace;

        //references 
        _gridManager = gridManager;
    }

    public override void Update(GameTime gameTime)
    {
        _mousePosition = _gridManager.ScreenCoordinateCorrection(_mousePosition, 1);
        _position = _gridManager.ClosestIntersection(_mousePosition);
        _gridPosition = _gridManager.ScreenToGridCoordinates(_position);

        CheckIfValidWallLocation();
        SpriteUpdate();

    }

    public void SpriteUpdate()
    {
        if (_validWallLocation)
        {
            if (_rotation == WallRotation.Horizontal)
                _currentTexture = _horizontalTexture;
            else if(_rotation == WallRotation.Vertical)
                _currentTexture = _verticalTexture;
        }

        else
        {
            if (_rotation == WallRotation.Horizontal)
                _currentTexture = _invalidHorizontalTexture;
            else if(_rotation == WallRotation.Vertical)
                _currentTexture = _invalidVerticalTexture;
        }
    }

    public override void HandleInput(InputHelper inputHelper)
    {
        _mousePosition = inputHelper.MousePosition;
        _currentMouseState = inputHelper.CurrentMouseState;
        _previousMouseState = inputHelper.PreviousMouseState;

        if (_currentMouseState.RightButton == ButtonState.Pressed && _previousMouseState.RightButton == ButtonState.Released)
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
                {
                    _validWallLocation = true;
                }
                
            }

            else if (_rotation == WallRotation.Vertical)
            {
                if(_gridManager.OnTile(_gridPosition + new Vector2(0, -1)) == GridObject.Empty && 
                   _gridManager.OnTile(_gridPosition + new Vector2(0, 1)) == GridObject.Empty)
                {
                    _validWallLocation = true;
                }
            }
        }
    }

    private void PlaceWall()
    {
        if (_rotation == WallRotation.Horizontal)
        {
            if(_gridManager.OnTile(_gridPosition + new Vector2(-1, 0)) == GridObject.Empty && 
                _gridManager.OnTile(_gridPosition + new Vector2(1, 0)) == GridObject.Empty)
            {
                _gameObjectList.Add(new HorizontalWall(_position, 1, "HorizontalWall"));
                _gridManager.AddToGrid(_gridPosition, GridObject.Wall);
                _gridManager.AddToGrid(_gridPosition + new Vector2(-1, 0), GridObject.Wall);
                _gridManager.AddToGrid(_gridPosition + new Vector2(1, 0), GridObject.Wall);
            }
            
        }

        else if (_rotation == WallRotation.Vertical)
        {
            if(_gridManager.OnTile(_gridPosition + new Vector2(0, -1)) == GridObject.Empty && 
                _gridManager.OnTile(_gridPosition + new Vector2(0, 1)) == GridObject.Empty)
            {
                _gameObjectList.Add(new VerticalWall(_position, 1, "VerticalWall"));
                _gridManager.AddToGrid(_gridPosition, GridObject.Wall);
                _gridManager.AddToGrid(_gridPosition + new Vector2(0, -1), GridObject.Wall);
                _gridManager.AddToGrid(_gridPosition + new Vector2(0, 1), GridObject.Wall);
            }
        }

        wallManagerManagerLol();
    }

    private void wallManagerManagerLol()
    {
        _walCanPlaceAmount -= 1;
        if(_walCanPlaceAmount <= 0)
        {
            _gameObjectList.Remove(this);
        }
    }

    private void ChangeWallRotation()
    {
        if (_rotation == WallRotation.Horizontal)
        {
            _rotation = WallRotation.Vertical;
            _currentTexture = _verticalTexture;
        }

        else if (_rotation == WallRotation.Vertical)
        {
            _rotation = WallRotation.Horizontal;
            _currentTexture = _horizontalTexture;
        }
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        Vector2 centerCorrection = new Vector2(_currentTexture.Width/2, _currentTexture.Height/2);
        spriteBatch.Draw(_currentTexture, _position - centerCorrection, Color.White);
    }
}




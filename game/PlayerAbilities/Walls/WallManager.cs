using System;
using System.Collections.Generic;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Blok3Game.playerAbilities.Walls;


public class WallManager : GameObject
{
    private enum wallRotation
    {
        Horizontal,
        Vertical
    }

    // pos
    private Vector2 _position;

    private Vector2 _mousePosition;

    //sprites
    private Texture2D _currentTexture;
    private Texture2D _horizontalTexture = GameEnvironment.AssetManager.GetSprite("Images/PlayerAbilities/Walls/HorizontalWallHolo");
    private Texture2D _verticalTexture = GameEnvironment.AssetManager.GetSprite("Images/PlayerAbilities/Walls/VerticalWallHolo");


    //Wall placing
    private int _wallSpacing;
    private Vector2 _mouseOffSet;
    private int _gridSize;
    private Vector2 _gridOrigin;
    private wallRotation _rotation;

    //Wall nodes
    private Dictionary<Vector2, wallRotation> _wallNodes = new Dictionary<Vector2, wallRotation> ();

    //input
    private KeyboardState _currentKeyboardState;
    private KeyboardState _previousKeyboardState;

    private MouseState _currentMouseState;
    private MouseState _previousMouseState;

    //reference
    private GameObjectList _gameObjectList;
    
    private bool _playerPlacingWall = false;
    private PlayerInterface _playerInterface;


    public WallManager(Vector2 gridOrigin, int spacing, int tileSize, int gridSize, GameObjectList gameObjectList, int layer, string id, PlayerInterface playerInterface) : base(layer, id)
    {
        _wallSpacing = spacing + tileSize;
        _mouseOffSet = new (_wallSpacing/2, _wallSpacing/2);
        _gridSize = gridSize - 2;
        _gridOrigin = gridOrigin;
        _rotation = wallRotation.Horizontal;
        _gameObjectList = gameObjectList;
        _playerInterface = playerInterface;

        //textures
        _currentTexture = _horizontalTexture;
        
    }

    public void InitiateWallPlacing()
    {
        _playerPlacingWall = true;
    }

    public void EndWallPlacing()
    {
        _playerPlacingWall = false;
        //_playerInterface.TurnEnds = true;
    }

    public override void Update(GameTime gameTime)
    {
        if(_playerPlacingWall)
        {
            Vector2 holoWallPos = new ((float)Math.Floor(_mousePosition.X/_wallSpacing),(float)Math.Floor(_mousePosition.Y/_wallSpacing));
            if (holoWallPos.X > _gridSize){holoWallPos.X = _gridSize;}
            else if (holoWallPos.X < 1){holoWallPos.X = 1;}
            if (holoWallPos.Y > _gridSize){holoWallPos.Y = _gridSize;}
            else if (holoWallPos.Y < 1){holoWallPos.Y = 1;}
        
            _position = (_wallSpacing * holoWallPos) + _gridOrigin;
        }
        
    }

    // public DirectionIsFree Movementoptions(Vector2 playerPos)
    // {
    //     DirectionIsFree directionIsFree = new ();
        
    //     return (directionIsFree);
    // }
    
    public override void HandleInput(InputHelper inputHelper)
    {
        _mousePosition = inputHelper.MousePosition + _mouseOffSet;
        _currentMouseState = inputHelper.CurrentMouseState;
        _previousMouseState = inputHelper.PreviousMouseState;
        KeyboardState keyboardState = inputHelper.CurrentKeyboardState;

        if(keyboardState.IsKeyDown(Keys.R))
        {
            _playerPlacingWall = true;
        }

        if(_playerPlacingWall)
        {
            if (_currentMouseState.RightButton == ButtonState.Pressed && _previousMouseState.RightButton == ButtonState.Released)
            {
            ChangeWallRotation();
            }

            if (_currentMouseState.LeftButton == ButtonState.Pressed && _previousMouseState.LeftButton == ButtonState.Released)
            {
                PlaceWall();
            }
        }
        
        

    }

    private void PlaceWall()
    {
        if(!_wallNodes.ContainsKey(_position))
        {
            if (_rotation == wallRotation.Horizontal)
            {
                _gameObjectList.Add(new HorizontalWall(_position, 1, "HorizontalWall"));
                _wallNodes.Add(_position, wallRotation.Horizontal);
            }

            else if (_rotation == wallRotation.Vertical)
            {
                _gameObjectList.Add(new VerticalWall(_position, 1, "VerticalWall"));
                _wallNodes.Add(_position, wallRotation.Horizontal);
            }
            EndWallPlacing();
        }
        
    }

    private void ChangeWallRotation()
    {
        if (_rotation == wallRotation.Horizontal)
        {
            _rotation = wallRotation.Vertical;
            _currentTexture = _verticalTexture;
        }

        else if (_rotation == wallRotation.Vertical)
        {
            _rotation = wallRotation.Horizontal;
            _currentTexture = _horizontalTexture;
        }
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        if(_playerPlacingWall)
        {
            Vector2 centerCorrection = new Vector2(_currentTexture.Width/2, _currentTexture.Height/2);
            spriteBatch.Draw(_currentTexture, _position - centerCorrection, Color.White);
        }
        
    }
}


public class DirectionIsFree
{
    public bool _up = true;
    public bool _down = true;
    public bool _right = true;
    public bool _left = true;

}




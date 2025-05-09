using System;
using Microsoft.Xna.Framework;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Grid;
using Microsoft.Xna.Framework.Input;


namespace Blok3Game.GameObjects
{

    public class Player : SpriteGameObject
    {
        public event Action<Player> OnMoved;
        private GridSettings field;
        private GridManager gridManager;
        private KeyboardState previousKeyboardState;

        public Player(string assetName, GridSettings field, Point startCell, GridManager gridManager, int layer = 1) : base(assetName, layer)
        {
            this.field = field;
            this.gridManager = gridManager;
            

            // start position and scaling etc.
            Origin = new Vector2(Sprite.Width, Sprite.Height) * 0.5f;
            Scale = (float)field.TileSize / Sprite.Width;
    
            // Position = CellToWorld(startCell)
            //     + new Vector2(field.TileSize + field.TileSpacing, field.TileSize + field.TileSpacing) * 0.5f;

            // using gridmanager methods to calculate position so the player is centered on each tile
            Vector2 gridCoords = new Vector2(startCell.X, startCell.Y);
            Position = gridManager.ClosestTileCenter(gridManager.GridToScreenCoordinates(gridCoords)); //convert grid coordinates to screen coordinates to find center of the tile
        
            previousKeyboardState = Keyboard.GetState();
        }

       /* public override void HandleInput(InputHelper inputHelper)
        {
            base.HandleInput(inputHelper);

            // only work on a new mouse click/input
            if (!inputHelper.MouseLeftButtonPressed) return; 
  
            // calculates wich grid cell the mouse was on
            Vector2 Mouse = inputHelper.MousePosition;
            float cellWidth = field.TileSize + field.TileSpacing;
            int x = (int)(Mouse.X / cellWidth);
            int y = (int)(Mouse.Y / cellWidth);

            //speler kan max 1 tile ver bewegen en alleen orthogonaal
            int currentX = (int)(Position.X / cellWidth);
            int currentY = (int)(Position.Y / cellWidth);

            // makes sure mouse input outside the play area doesnt work
            //if (!field.Tiles.ContainsKey(new Vector2(x, y))) return;

            Position = new Vector2
            ((x + 0.5f) * cellWidth,
            (y + 0.5f) * cellWidth
            );
            
            // signal that the player has moved.
             OnMoved?.Invoke(this);

        }*/

        public override void HandleInput(InputHelper inputHelper)
        {
            base.HandleInput(inputHelper);
            
            KeyboardState currentKeyboardState = Keyboard.GetState();
            
            // track movement
            Vector2 movement = Vector2.Zero;
            bool tryMove = false;
            
            // detect arrow key presses 
            if (currentKeyboardState.IsKeyDown(Keys.Up) && !previousKeyboardState.IsKeyDown(Keys.Up))
            {
                movement = new Vector2(0, -1);
                tryMove = true;
            }
            else if (currentKeyboardState.IsKeyDown(Keys.Down) && !previousKeyboardState.IsKeyDown(Keys.Down))
            {
                movement = new Vector2(0, 1);
                tryMove = true;
            }
            else if (currentKeyboardState.IsKeyDown(Keys.Left) && !previousKeyboardState.IsKeyDown(Keys.Left))
            {
                movement = new Vector2(-1, 0);
                tryMove = true;
            }
            else if (currentKeyboardState.IsKeyDown(Keys.Right) && !previousKeyboardState.IsKeyDown(Keys.Right))
            {
                movement = new Vector2(1, 0);
                tryMove = true;
            }
            
            // move if arrow key was pressed
            if (tryMove)
            {
                // get current grid position
                Vector2 currentGridPos = gridManager.ScreenToGridCoordinates(Position);
                
                // calculate new grid position
                Vector2 newGridPos = currentGridPos + movement * 2;

                // makes sure there is no out of bounds crash
                if (!IsWithinGridBounds(newGridPos))
                    return;
                
                // only move if theres no wall between positions 
                bool targetIsPlayer = (gridManager.OnTile(newGridPos) == GridObject.Player1 || 
                                    gridManager.OnTile(newGridPos) == GridObject.Player2);
                
                if (!gridManager.IsWallBetween(currentGridPos, newGridPos) && 
                    !targetIsPlayer)
                {
                    // calculate the screen position for the new grid position
                    Vector2 newScreenPos = gridManager.GridToScreenCoordinates(newGridPos);
                    Vector2 targetPosition = gridManager.ClosestTileCenter(newScreenPos);
                    
                    Position = targetPosition;
                    
                    // update the grid
                    GridObject playerType = (this.Id != null && this.Id.Contains("1")) ? 
                        GridObject.Player1 : GridObject.Player2;
                    
                    gridManager.AddToGrid(newGridPos, playerType);
                    gridManager.AddToGrid(currentGridPos, GridObject.Empty);
                
                    OnMoved?.Invoke(this);
                }
            }
            
            // update the previous keyboard state
            previousKeyboardState = currentKeyboardState;
        }

        // preven IndexOutOfRangeException when moving to the edge of the grid
        private bool IsWithinGridBounds(Vector2 gridCoord)
        {
            int x = (int)gridCoord.X;
            int y = (int)gridCoord.Y;

            return x >= 0 && y >= 0 &&
                x < gridManager.GridMap.GetLength(0) &&
                y < gridManager.GridMap.GetLength(1);
        }

        private Vector2 CellToWorld(Point cell)
        {
            //helper function the converts cell cords into screen/world pixels
            // including TileSpacing and size
            return new Vector2(
                cell.X * (field.TileSize + field.TileSpacing),
                cell.Y * (field.TileSize + field.TileSpacing)
            );
        }
    }
}






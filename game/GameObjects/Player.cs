using System;
using Microsoft.Xna.Framework;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Grid;


namespace Blok3Game.GameObjects
{

    public class Player : SpriteGameObject
    {
        public event Action<Player> OnMoved;
        private GridSettings field;
        private GridManager gridManager;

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

            // only work on a new mouse click/input
            if (!inputHelper.MouseLeftButtonPressed) return; 
 
            // ClosestTileCenter to move to tile player clicked on
            Vector2 targetPosition = gridManager.ClosestTileCenter(inputHelper.MousePosition);
            
            // only move if the target position is on the grid
            if (gridManager.IsOnGrid(targetPosition))
            {
                // track the current grid position before moving
                Vector2 oldGridPos = gridManager.ScreenToGridCoordinates(Position);
                
                // move to target position
                Position = targetPosition;
                
                // fet the new grid position after moving
                Vector2 newGridPos = gridManager.ScreenToGridCoordinates(Position);
                
                if (oldGridPos != newGridPos) 
                {
                    GridObject playerType = (this.Id.Contains("1")) ? 
                        GridObject.Player1 : GridObject.Player2;
                    
                    gridManager.AddToGrid(newGridPos, playerType);
                    gridManager.AddToGrid(oldGridPos, GridObject.Empty);
                    
                    OnMoved?.Invoke(this);
                }
            }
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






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
        

        public Player(string assetName, GridSettings field, GridManager gridManager, Point startCell, int layer = 1) : base(assetName, layer)
        {
            this.field = field;
            this.gridManager = gridManager;

            // start position and scaling etc.
            Origin = new Vector2(Sprite.Width, Sprite.Height) * 0.5f;
            Scale = (float)field.TileSize / Sprite.Width;
            Position = CellToWorld(startCell)
                + new Vector2(field.TileSize + field.TileSpacing, field.TileSize + field.TileSpacing) * 0.5f;
        }

        public override void HandleInput(InputHelper inputHelper)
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

            Console.WriteLine($"Player at ({currentX}, {currentY}) trying to move to ({x}, {y})");
            var blockedTest = gridManager.IsMoveBlocked(new Point(currentX, currentY), new Point(x, y));
            Console.WriteLine($"Path blocked: {blockedTest}");

            int deltaX = Math.Abs(x - currentX);
            int deltaY = Math.Abs(y - currentY);

            bool isOneStep = (deltaX == 1 && deltaY == 0) || (deltaX == 0 && deltaY == 1);
            if (!isOneStep) return;

            // horizontal movement
            if (deltaX == 1 && deltaY == 0)
            {
                // calculating min. X coordinat
                int minX = Math.Min(currentX, x);
                
                // pattern: check ((playerX, 4), (playerX+1, 4))
                Point wallFrom = new Point(minX, 4);
                Point wallTo = new Point(minX + 1, 4);
                
                Console.WriteLine($"CHECKING HORIZONTAL WALL: {wallFrom} -> {wallTo}");
                if (gridManager.IsMoveBlocked(wallFrom, wallTo))
                {
                    Console.WriteLine("Horizontal movement blocked by wall!");
                    return;
                }
            }
            
            // vertical movement
            if (deltaX == 0 && deltaY == 1)
            {
                // calculating min. Y coordinate
                int minY = Math.Min(currentY, y);
                
                // vertical walls, checking with Y=4
                Point wallFrom = new Point(currentX, 4);
                Point wallTo = new Point(currentX, 5);  // change to Y=5
                
                Console.WriteLine($"CHECKING VERTICAL WALL: {wallFrom} -> {wallTo}");
                if (gridManager.IsMoveBlocked(wallFrom, wallTo))
                {
                    Console.WriteLine("Vertical movement blocked by wall!");
                    return;
                }
            }
    
            // makes sure mouse input outside the play area doesnt work
            //if (!field.Tiles.ContainsKey(new Vector2(x, y))) return;

            Position = new Vector2
            ((x + 0.5f) * cellWidth,
            (y + 0.5f) * cellWidth
            );
            
            // signal that the player has moved.
             OnMoved?.Invoke(this);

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






using Blok3Game.Grid;

namespace Blok3Game.Engine.JSON;
public class GridData : DataPacket
{
    public GridObject[,] GridMap { get; set; }

    public GridData() : base()
    {
        EventName = "grid data";
    }
    public GridData(GridObject[,] gridmap) : base()
    {
        EventName = "grid data";
        GridMap = gridmap;
    }
}
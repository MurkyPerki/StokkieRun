


using System.Collections.Generic;
using Blok3Game.Engine.Helpers;


// this class will only manage who's turn it is and how many ap points are left in that turn.
// separate two enums to prevent mistakes. actions and whos turn it is.
public enum TurnUser
{
    Player1,
    Player2
    // add more when we think of more.
}

public enum ActionUser
{
    Move,
    PlaceWall
}

public class TurnManager
{

    private TurnUser _current;
    private readonly Dictionary<TurnUser,int> _maxAp;
    private readonly Dictionary<ActionUser,int> _costs;
    private int _currentAp;
  

    public TurnManager(int p1MaxAp, int p2MaxAp)
    {
           _maxAp = new Dictionary<TurnUser, int> 
        {
            {TurnUser.Player1, p1MaxAp},
            {TurnUser.Player2, p2MaxAp }
        };
        _costs = new Dictionary<ActionUser, int>();

    }

    public TurnUser CurrentUser
    {
        get
        {
            return _current;
        }
    }
    
    public void HandleInput(InputHelper input)
    {
     

    }



    public void EndTurn()
    {

    }


}

using System;

namespace Blok3Game
{
	public class GameSession
	{
    	private static GameSession current;
   	 
    	public static GameSession Current
    	{
        	get
        	{
            	if (current == null)
            	{
                	current = new GameSession();
            	}
            	return current;
        	}
    	}
   	 
    	public string AuthToken { get; set; }
    	public string Username { get; set; }
    	public DateTime TokenExpiration { get; set; }
   	 
    	private GameSession()
    	{
    	}
   	 
    	public bool IsAuthenticated => !string.IsNullOrEmpty(AuthToken) && DateTime.Now < TokenExpiration;
    	public string GetAuthorizationHeader()
    	{
        	return $"Bearer {AuthToken}";
    	}
	}
}

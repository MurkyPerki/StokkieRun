using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.JSON;
using Blok3Game.Engine.SocketIOClient;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;
using System;

namespace Blok3Game.GameStates;

public class MultiPlayerLayer : GameObjectList
{
    public MultiPlayerLayer() : base()
    {
        HandleIncomingMessages();
    }

    protected virtual void HandleIncomingMessages()
    {
        //override this method to handle incoming messages.
        //use the following code to subscribe to a message:
        SocketClient.Instance.SubscribeToDataPacket<ErrorData>(OnErrorMessageDataReceived);
        Console.WriteLine("subbed");
    }

    private void OnErrorMessageDataReceived(ErrorData data)
    {
        DisplayErrorMessage(data.Reason);
    }
    
    protected void DisplayErrorMessage(string message, Action onMessageDisappeared = null)
    {
        ErrorMessage errorMessage = new ErrorMessage(message);
        errorMessage.Position = new Vector2() 
        {
            X = (GameEnvironment.Screen.X - errorMessage.Size.X) / 2,
            Y = (GameEnvironment.Screen.Y - errorMessage.Size.Y) / 2 - 150
        };

        errorMessage.OnTimerEnd += (ErrorMessage errorMessage) => 
        {
            Remove(errorMessage);
            onMessageDisappeared?.Invoke();
        };
        Add(errorMessage);
    }
}
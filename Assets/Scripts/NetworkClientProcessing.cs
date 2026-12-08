using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

static public class NetworkClientProcessing
{

    #region Send and Receive Data Functions
    static public void ReceivedMessageFromServer(string msg, TransportPipeline pipeline)
    {
        Debug.Log("Network msg received =  " + msg + ", from pipeline = " + pipeline);

        string[] csv = msg.Split(',');
        int signifier = int.Parse(csv[0]);

        if (signifier == ServerToClientSignals.AccountCreationSuccess)
        {
            gameStateManager.PushGameStateStack(gameStateManager.lobbyState);
        }
        else if (signifier == ServerToClientSignals.AccountCreationFailedDueToNonUniqueName)
        {
            gameStateManager.accountCreationState.SetCreateAccountErrorMsg("Error, name already in use");
        }

        else if (signifier == ServerToClientSignals.AccountLoginSuccess)
        {
            gameStateManager.PushGameStateStack(gameStateManager.lobbyState);
        }

        else if (signifier == ServerToClientSignals.AccountLoginFailedDueToNotFindingName)
        {
            gameStateManager.accountLoginState.SetLoginAccountErrorMsg("Error, AccountLoginFailedDueToNotFindingName");
        }

        else if (signifier == ServerToClientSignals.AccountLoginFailedDueToIncorrectPassword)
        {
            gameStateManager.accountLoginState.SetLoginAccountErrorMsg("Error, AccountLoginFailedDueToIncorrectPassword");
        }

    }

    static public void SendMessageToServer(string msg, TransportPipeline pipeline)
    {
        networkClient.SendMessageToServer(msg, pipeline);
    }

    #endregion

    #region Connection Related Functions and Events
    static public void ConnectionEvent()
    {
        Debug.Log("Network Connection Event!");
    }
    static public void DisconnectionEvent()
    {
        Debug.Log("Network Disconnection Event!");
    }
    static public bool IsConnectedToServer()
    {
        return networkClient.IsConnected();
    }
    static public void ConnectToServer()
    {
        networkClient.Connect();
    }
    static public void DisconnectFromServer()
    {
        networkClient.Disconnect();
    }

    #endregion

    #region Setup
    static NetworkClient networkClient;
    static GameStateManager gameStateManager;

    static public void SetNetworkedClient(NetworkClient NetworkClient)
    {
        networkClient = NetworkClient;
    }
    static public NetworkClient GetNetworkedClient()
    {
        return networkClient;
    }
    static public void SetGameLogic(GameStateManager gameStateManager)
    {
        NetworkClientProcessing.gameStateManager = gameStateManager;
    }

    #endregion

}

#region Network Msg Signals

static public class ClientToServerSignals
{
    public const int CreateAccount = 1;
    public const int AccountLogin = 2;
}

static public class ServerToClientSignals
{
    public const int AccountCreationSuccess = 1;
    public const int AccountCreationFailedDueToNonUniqueName = 2;
    public const int AccountLoginSuccess = 3;
    public const int AccountLoginFailedDueToNotFindingName = 4;
    public const int AccountLoginFailedDueToIncorrectPassword = 5;
}

#endregion


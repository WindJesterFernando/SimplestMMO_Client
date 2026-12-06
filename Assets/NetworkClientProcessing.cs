using System.Collections;
using System.Collections.Generic;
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
            gameLogic.ProgressPlayerStateIntoLobby();
        }
        else if (signifier == ServerToClientSignals.AccountCreationFailedDueToNonUniqueName)
        {
            gameLogic.UpdateErrorMsg();
        }

        else if (signifier == ServerToClientSignals.AccountCreationFailedDueToNonUniqueName)
        {
            gameLogic.UpdateErrorMsg();
        }


        else if (signifier == ServerToClientSignals.AccountLoginSuccess)
        {
            gameLogic.ProgressPlayerStateIntoLobby();
        }

        else if (signifier == ServerToClientSignals.AccountLoginFailedDueToNotFindingName)
        {
            gameLogic.UpdateErrorMsg2();
        }

        else if (signifier == ServerToClientSignals.AccountLoginFailedDueToIncorrectPassword)
        {
            gameLogic.UpdateErrorMsg3();
        }


        //         public const int  = 3;
        // public const int  = 4;
        // public const int  = 5;

        //gameLogic.DoSomething();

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
    static GameLogic gameLogic;

    static public void SetNetworkedClient(NetworkClient NetworkClient)
    {
        networkClient = NetworkClient;
    }
    static public NetworkClient GetNetworkedClient()
    {
        return networkClient;
    }
    static public void SetGameLogic(GameLogic GameLogic)
    {
        gameLogic = GameLogic;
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


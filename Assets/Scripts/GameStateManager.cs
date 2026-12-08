using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class GameStateManager : MonoBehaviour
{
    public TitleScreenState titleScreenState;
    public AccountCreationState accountCreationState;
    public AccountLoginState accountLoginState;
    public LobbyState lobbyState;
    Stack<AbstractGameState> gameStateStack;

    void Start()
    {
        Debug.Log(typeof(TitleScreenState));

        NetworkClientProcessing.SetGameLogic(this);

        titleScreenState = new TitleScreenState(this);
        accountCreationState = new AccountCreationState(this);
        accountLoginState = new AccountLoginState(this);
        lobbyState = new LobbyState(this);

        gameStateStack = new Stack<AbstractGameState>();
        PushGameStateStack(titleScreenState);
    }

    void Update()
    {
        // if (Input.GetKeyDown(KeyCode.A))
        //     NetworkClientProcessing.SendMessageToServer("3,Hello server's world, sincerely your network client", TransportPipeline.ReliableAndInOrder);

    }

    public void PushGameStateStack(AbstractGameState newGameState)
    {
        if (gameStateStack.Count > 0)
        {
            AbstractGameState oldGameState = gameStateStack.Peek();
            oldGameState.ExitGameState();
        }

        gameStateStack.Push(newGameState);

        newGameState.EnterGameState();
    }

    public void PopGameStateStack()
    {
        AbstractGameState oldGameState = gameStateStack.Peek();
        oldGameState.ExitGameState();

        gameStateStack.Pop();

        AbstractGameState newGameState = gameStateStack.Peek();
        newGameState.EnterGameState();
    }

}


public enum GameState
{
    Title,
    AccountCreation,
    AccountLogin,
    Lobby,
    Playing,
    //...
}

//Check if password and password verification match, if not, provide error msg
//send to server: account creation request with name and password
//create list of accounts on server
//server checks if name is unique
//send back: failure if name already exists
//send back: success if account was created
//server saves new user account name/password
//on server load, load all accounts
//on account creation success, change clients state
//display non-unique user name error msg

//support login

//prevent user name creation that contains funky stuff
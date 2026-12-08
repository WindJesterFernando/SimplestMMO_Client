using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class GameLogic : MonoBehaviour
{
    GameObject titleScreenUI;
    Button createAccountButton;
    Button loginToAccountButton;

    GameObject createAccountUI;
    TMP_InputField createAccountNameInput;
    TMP_InputField createAccountPasswordInput;
    TMP_InputField createAccountPasswordVerifyInput;
    Button createAccountConfirmButton;
    Button createAccountBackButton;
    TMP_Text createAccountErrorDisplayText;

    GameObject loginAccountUI;
    TMP_InputField loginAccountNameInput;
    TMP_InputField loginAccountPasswordInput;
    Button loginAccountSubmitButton;
    Button loginAccountBackButton;
    TMP_Text loginAccountErrorDisplayText;

    GameObject lobbyUI;

    Stack<GameState> gameStateStack;

    void Start()
    {
        NetworkClientProcessing.SetGameLogic(this);
        FindAndAssignAllReferences();
        AssignEventsToButtons();

        gameStateStack = new Stack<GameState>();
        PushGameStateStack(GameState.Title);
    }

    private void FindAndAssignAllReferences()
    {
        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (GameObject go in allObjects)
        {
            if (go.name == "TitleScreenUI")
                titleScreenUI = go;
            else if (go.name == "CreateAccountButton")
                createAccountButton = go.GetComponent<Button>();
            else if (go.name == "LoginToAccountButton")
                loginToAccountButton = go.GetComponent<Button>();

            else if (go.name == "CreateAccountUI")
                createAccountUI = go;
            else if (go.name == "CreateAccountNameInput")
                createAccountNameInput = go.GetComponent<TMP_InputField>();
            else if (go.name == "CreateAccountPasswordInput")
                createAccountPasswordInput = go.GetComponent<TMP_InputField>();
            else if (go.name == "CreateAccountPasswordVerifyInput")
                createAccountPasswordVerifyInput = go.GetComponent<TMP_InputField>();
            else if (go.name == "CreateAccountConfirmButton")
                createAccountConfirmButton = go.GetComponent<Button>();
            else if (go.name == "CreateAccountBackButton")
                createAccountBackButton = go.GetComponent<Button>();
            else if (go.name == "CreateAccountErrorDisplayText")
                createAccountErrorDisplayText = go.GetComponent<TMP_Text>();

            else if (go.name == "LoginAccountUI")
                loginAccountUI = go;
            else if (go.name == "LoginAccountNameInput")
                loginAccountNameInput = go.GetComponent<TMP_InputField>();
            else if (go.name == "LoginAccountPasswordInput")
                loginAccountPasswordInput = go.GetComponent<TMP_InputField>();
            else if (go.name == "LoginAccountSubmitButton")
                loginAccountSubmitButton = go.GetComponent<Button>();
            else if (go.name == "LoginAccountBackButton")
                loginAccountBackButton = go.GetComponent<Button>();
            else if (go.name == "LoginAccountErrorDisplayText")
                loginAccountErrorDisplayText = go.GetComponent<TMP_Text>();


            else if (go.name == "LobbyUI")
                lobbyUI = go;
        }
    }

    private void AssignEventsToButtons()
    {
        createAccountButton.onClick.AddListener(CreateAccountButtonClick);
        loginToAccountButton.onClick.AddListener(LoginToAccountButtonClick);

        createAccountConfirmButton.onClick.AddListener(CreateAccountConfirmButtonClick);
        createAccountBackButton.onClick.AddListener(CreateAccountBackButtonClick);

        loginAccountSubmitButton.onClick.AddListener(LoginAccountSubmitButtonClick);
        loginAccountBackButton.onClick.AddListener(LoginAccountBackButtonClick);
    }

    void Update()
    {
        // if (Input.GetKeyDown(KeyCode.A))
        //     NetworkClientProcessing.SendMessageToServer("3,Hello server's world, sincerely your network client", TransportPipeline.ReliableAndInOrder);

    }

    #region Button Events
    private void CreateAccountButtonClick()
    {
        PushGameStateStack(GameState.AccountCreation);
    }

    private void LoginToAccountButtonClick()
    {
        PushGameStateStack(GameState.AccountLogin);
    }

    private void CreateAccountConfirmButtonClick()
    {
        Debug.Log("Creating Account (but not actually)");

        Debug.Log(createAccountNameInput.text);
        Debug.Log(createAccountPasswordInput.text);
        Debug.Log(createAccountPasswordVerifyInput.text);

        if (createAccountNameInput.text == "")
        {
            createAccountErrorDisplayText.text = "User name is empty!";
        }
        else if (createAccountPasswordInput.text != createAccountPasswordVerifyInput.text)
        {
            createAccountErrorDisplayText.text = "Passwords do not match!";
        }
        else
        {
            //send msg to server to create account
            NetworkClientProcessing.SendMessageToServer(ClientToServerSignals.CreateAccount + "," + createAccountNameInput.text + "," + createAccountPasswordInput.text, TransportPipeline.ReliableAndInOrder);
        }
    }

    private void CreateAccountBackButtonClick()
    {
        PopGameStateStack();
    }

    private void LoginAccountSubmitButtonClick()
    {
        Debug.Log("Loging into Account (but not actually)");

        Debug.Log(loginAccountNameInput.text);
        Debug.Log(loginAccountPasswordInput.text);

        if (loginAccountNameInput.text == "")
        {
            loginAccountErrorDisplayText.text = "User name is empty!";
        }
        else
        {
            //send msg to server to create account
            NetworkClientProcessing.SendMessageToServer(ClientToServerSignals.AccountLogin + "," + loginAccountNameInput.text + "," + loginAccountPasswordInput.text, TransportPipeline.ReliableAndInOrder);
        }
    }

    private void LoginAccountBackButtonClick()
    {
        PopGameStateStack();
    }

    #endregion

    public void PushGameStateStack(GameState gameState)
    {
        gameStateStack.Push(gameState);
        SetupUIForCurrentGameState();
    }

    public void PopGameStateStack()
    {
        gameStateStack.Pop();
        SetupUIForCurrentGameState();
    }

    private void SetupUIForCurrentGameState()
    {
        GameState gameState = gameStateStack.Peek();

        titleScreenUI.SetActive(false);
        lobbyUI.SetActive(false);
        createAccountUI.SetActive(false);
        loginAccountUI.SetActive(false);

        if (gameState == GameState.Title)
            titleScreenUI.SetActive(true);
        else if (gameState == GameState.AccountCreation)
            createAccountUI.SetActive(true);
        else if (gameState == GameState.AccountLogin)
            loginAccountUI.SetActive(true);
        else if (gameState == GameState.Lobby)
            lobbyUI.SetActive(true);
    }

    public void SetCreateAccountErrorMsg(string errorMsg)
    {
        createAccountErrorDisplayText.text = errorMsg;
    }

    public void SetLoginAccountErrorMsg(string errorMsg)
    {
        loginAccountErrorDisplayText.text = errorMsg;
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
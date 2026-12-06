using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameLogic : MonoBehaviour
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

    void Start()
    {
        NetworkClientProcessing.SetGameLogic(this);

        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (GameObject go in allObjects)
        {
            //Debug.Log(go.name);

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

        // Debug.Log(titleScreenUI.name);
        // Debug.Log(createAccountUI.name);
        // Debug.Log(createAccountButton.name);
        // Debug.Log(loginToAccountButton.name);
        //Debug.Log(createAccountErrorDisplayText.name);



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

    private void CreateAccountButtonClick()
    {
        titleScreenUI.SetActive(false);
        createAccountUI.SetActive(true);
    }

    private void LoginToAccountButtonClick()
    {
        titleScreenUI.SetActive(false);
        loginAccountUI.SetActive(true);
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
        titleScreenUI.SetActive(true);
        createAccountUI.SetActive(false);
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
        titleScreenUI.SetActive(true);
        loginAccountUI.SetActive(false);
    }

    public void ProgressPlayerStateIntoLobby()
    {
        lobbyUI.SetActive(true);
        createAccountUI.SetActive(false);
        loginAccountUI.SetActive(false);
    }

    public void UpdateErrorMsg()
    {
        createAccountErrorDisplayText.text = "Error, name already in use";
    }

    public void UpdateErrorMsg2()
    {
        loginAccountErrorDisplayText.text = "Error, AccountLoginFailedDueToNotFindingName";
    }

    public void UpdateErrorMsg3()
    {
        loginAccountErrorDisplayText.text = "Error, AccountLoginFailedDueToIncorrectPassword";
    }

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
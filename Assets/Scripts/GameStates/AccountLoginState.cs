using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AccountLoginState : AbstractGameState
{
    GameStateManager gameStateManager;

    GameObject loginAccountUI;
    TMP_InputField loginAccountNameInput;
    TMP_InputField loginAccountPasswordInput;
    Button loginAccountSubmitButton;
    Button loginAccountBackButton;
    TMP_Text loginAccountErrorDisplayText;

    public AccountLoginState(GameStateManager gameStateManager)
    {
        this.gameStateManager = gameStateManager;

        GameObject[] allObjects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (GameObject go in allObjects)
        {
            if (go.name == "LoginAccountUI")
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
        }

        loginAccountSubmitButton.onClick.AddListener(LoginAccountSubmitButtonClick);
        loginAccountBackButton.onClick.AddListener(LoginAccountBackButtonClick);
    }

    public override void EnterGameState()
    {
        loginAccountUI.SetActive(true);
    }
    public override void ExitGameState()
    {
        loginAccountUI.SetActive(false);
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
        gameStateManager.PopGameStateStack();
    }

    public void SetLoginAccountErrorMsg(string errorMsg)
    {
        loginAccountErrorDisplayText.text = errorMsg;
    }
}
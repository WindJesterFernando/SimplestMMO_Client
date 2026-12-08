using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AccountCreationState : AbstractGameState
{
    GameObject createAccountUI;
    TMP_InputField createAccountNameInput;
    TMP_InputField createAccountPasswordInput;
    TMP_InputField createAccountPasswordVerifyInput;
    Button createAccountConfirmButton;
    Button createAccountBackButton;
    TMP_Text createAccountErrorDisplayText;

    public AccountCreationState()
    {
        GameObject[] allObjects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (GameObject go in allObjects)
        {
            if (go.name == "CreateAccountUI")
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
        }

        createAccountConfirmButton.onClick.AddListener(CreateAccountConfirmButtonClick);
        createAccountBackButton.onClick.AddListener(CreateAccountBackButtonClick);
    }

    public override void EnterGameState()
    {
        createAccountUI.SetActive(true);
    }
    public override void ExitGameState()
    {
        createAccountUI.SetActive(false);
    }

    private void CreateAccountConfirmButtonClick()
    {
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
        GameStateManager.PopGameStateStack();
    }

    public void SetCreateAccountErrorMsg(string errorMsg)
    {
        createAccountErrorDisplayText.text = errorMsg;
    }

    public override void ProcessNetworkMsg(int signal, string[] csv)
    {
        if (signal == ServerToClientSignals.AccountCreationSuccess)
        {
            GameStateManager.PushGameStateStack(GameState.Lobby);
        }
        else if (signal == ServerToClientSignals.AccountCreationFailedDueToNonUniqueName)
        {
            createAccountErrorDisplayText.text = "Error, name already in use";
        }
    }

}
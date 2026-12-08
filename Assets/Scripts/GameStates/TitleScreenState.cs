using UnityEngine;
using UnityEngine.UI;
public class TitleScreenState : AbstractGameState
{
    GameStateManager gameStateManager;
    GameObject titleScreenUI;
    Button createAccountButton;
    Button loginToAccountButton;

    public TitleScreenState(GameStateManager gameStateManager)
    {
        this.gameStateManager = gameStateManager;

        GameObject[] allObjects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (GameObject go in allObjects)
        {
            if (go.name == "TitleScreenUI")
                titleScreenUI = go;
            else if (go.name == "CreateAccountButton")
                createAccountButton = go.GetComponent<Button>();
            else if (go.name == "LoginToAccountButton")
                loginToAccountButton = go.GetComponent<Button>();
        }

        createAccountButton.onClick.AddListener(CreateAccountButtonClick);
        loginToAccountButton.onClick.AddListener(LoginToAccountButtonClick);
    }

    public override void EnterGameState()
    {
        titleScreenUI.SetActive(true);
    }
    
    public override void ExitGameState()
    {
        titleScreenUI.SetActive(false);
    }

    private void CreateAccountButtonClick()
    {
        gameStateManager.PushGameStateStack(gameStateManager.accountCreationState);
    }

    private void LoginToAccountButtonClick()
    {
        gameStateManager.PushGameStateStack(gameStateManager.accountLoginState);
    }
}
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LobbyState : AbstractGameState
{
    GameStateManager gameStateManager;

    GameObject lobbyUI;

    public LobbyState(GameStateManager gameStateManager)
    {
        this.gameStateManager = gameStateManager;

        GameObject[] allObjects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (GameObject go in allObjects)
        {
            if (go.name == "LobbyUI")
                lobbyUI = go;
        }
    }

    public override void EnterGameState()
    {
        lobbyUI.SetActive(true);
    }
    public override void ExitGameState()
    {
        lobbyUI.SetActive(false);
    }

}
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LobbyState : AbstractGameState
{
    GameObject lobbyUI;

    public LobbyState()
    {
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

    public override void ProcessNetworkMsg(int signal, string[] csv)
    {
        
    }

}
using System.Collections.Generic;

public static class GameStateManager
{
    static Stack<AbstractGameState> gameStateStack;
    static Dictionary<GameState, AbstractGameState> gameStateEnumToInstanceLookUp;

    public static void Init()
    {
        gameStateStack = new Stack<AbstractGameState>();

        gameStateEnumToInstanceLookUp = new Dictionary<GameState, AbstractGameState>();
        gameStateEnumToInstanceLookUp.Add(GameState.Title, new TitleScreenState());
        gameStateEnumToInstanceLookUp.Add(GameState.AccountCreation, new AccountCreationState());
        gameStateEnumToInstanceLookUp.Add(GameState.AccountLogin, new AccountLoginState());
        gameStateEnumToInstanceLookUp.Add(GameState.Lobby, new LobbyState());

        PushGameStateStack(GameState.Title);
    }

    public static void StateUpdate()
    {
        gameStateStack.Peek().StateUpdate();
    }

    public static void PushGameStateStack(GameState newGameState)
    {
        if (gameStateStack.Count > 0)
        {
            AbstractGameState oldGameState = gameStateStack.Peek();
            oldGameState.ExitGameState();
        }

        AbstractGameState newGameStateInstance = gameStateEnumToInstanceLookUp[newGameState];

        gameStateStack.Push(newGameStateInstance);
        newGameStateInstance.EnterGameState();
    }

    public static void PopGameStateStack()
    {
        AbstractGameState oldGameState = gameStateStack.Peek();
        oldGameState.ExitGameState();

        gameStateStack.Pop();

        AbstractGameState newGameState = gameStateStack.Peek();
        newGameState.EnterGameState();
    }

    public static void ProcessNetworkMsgFromServer(int signal, string[] csv)
    {
        gameStateStack.Peek().ProcessNetworkMsg(signal, csv);

        // foreach (AbstractGameState ags in gameStateStack)
        // {
        //     ags.ProcessNetworkMsg(signal, csv);
        // }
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

//make game state manager public and static 
//implement use of game state enums
//make network msg handling contained to the state class that is responsible for it and not in NetworkClientProcessing

//add new state: Waiting for Server Connection

//ponder: using queue for game state changes and re-implementing foreach loop through stateStack for network msg processing



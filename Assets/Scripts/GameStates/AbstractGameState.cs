public abstract class AbstractGameState
{
    public abstract void EnterGameState();
    public abstract void ExitGameState();
    public virtual void StateUpdate() { }
    public virtual void ProcessNetworkMsg(int signal, string[] csv) { }

}


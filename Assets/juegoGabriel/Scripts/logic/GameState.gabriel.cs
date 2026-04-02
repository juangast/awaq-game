public abstract class GameState {
    protected GameManager gameManager;

    public GameState(GameManager gameManager){
        this.gameManager = gameManager;
    }

    public virtual void OnEnter() { }
    public virtual void OnExit() { }
    public virtual void Update() { }
    public virtual void HandleEvent(Events eventType, object data) { }
}
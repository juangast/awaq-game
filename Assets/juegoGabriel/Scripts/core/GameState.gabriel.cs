using System;

public abstract class GameState {
    protected GameManager gameManager;

    public abstract StateType type { get; }

    public GameState(GameManager gameManager){
        this.gameManager = gameManager;
    }
    /// <summary>
    /// Called when the state is entered. Used for initialization and setup.
    /// </summary>
    public virtual void OnEnter(Action callback = null){}

    /// <summary>
    /// Called when the state is exited. Used for cleanup and teardown.
    /// </summary>
    public virtual void OnExit(){}

    /// <summary>
    /// Called every frame while the state is active.
    /// </summary>
    public virtual void Update(){}

    /// <summary>
    /// Handles a game event dispatched by the GameManager.
    /// </summary>
    /// <param name="gameEvent">
    /// Encapsulates information about a user interaction or game occurrence.
    /// </param>
    public virtual void HandleEvent(Event gameEvent){}
}
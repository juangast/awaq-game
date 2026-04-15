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
    public abstract void OnEnter(Action callback = null);

    /// <summary>
    /// Called when the state is exited. Used for cleanup and teardown.
    /// </summary>
    public abstract void OnExit();

    /// <summary>
    /// Called every frame while the state is active.
    /// </summary>
    public abstract void Update();

    /// <summary>
    /// Handles a game event dispatched by the GameManager.
    /// </summary>
    /// <param name="gameEvent">
    /// Encapsulates information about a user interaction or game occurrence.
    /// </param>
    public abstract void HandleEvent(Event gameEvent);
}
/// <summary>
/// Base class for all game events. Used to encapsulate information about user interactions and game occurrences.
/// </summary>
public abstract class Event{
    public abstract EventType type { get; }
}
public class RequestedSkipTurnEvent : Event{
    public override EventType type => EventType.RequestedSkipTurn;

    public RequestedSkipTurnEvent(){} // No data is needed: this is just a trigger.
}

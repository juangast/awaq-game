public class CancelledEvent : Event{
    public override EventType type => EventType.Cancelled;

    public CancelledEvent(){}
}
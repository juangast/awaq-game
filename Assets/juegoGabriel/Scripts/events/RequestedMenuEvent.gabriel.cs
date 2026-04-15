public class RequestedMenuEvent : Event{
    public override EventType type => EventType.RequestedMenu;

    public RequestedMenuEvent(){} // No data is needed: this is just a trigger.
}
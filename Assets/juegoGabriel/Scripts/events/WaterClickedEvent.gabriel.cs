public class WaterClickedEvent : Event{
    public override EventType type => EventType.WaterClicked;

    public WaterClickedEvent(){} // No data is needed: this is just a trigger.
}
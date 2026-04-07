public class NutrientClickedEvent : Event{
    public override EventType type => EventType.NutrientClicked;

    public NutrientClickedEvent(){} // No data is needed: this is just a trigger.
}
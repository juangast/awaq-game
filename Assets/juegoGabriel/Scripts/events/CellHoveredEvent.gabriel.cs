using UnityEngine;

public class CellHoveredEvent : Event{
    public override EventType type => EventType.CellHovered;
    public Vector3Int cellPosition { get; private set; }


    public CellHoveredEvent(Vector3Int cellPosition){
        this.cellPosition = cellPosition;
    }
}
using UnityEngine;

public class CellClickedEvent : Event{
    public override EventType type => EventType.CellClicked;
    public Vector3Int cellCoords  { get; private set; }


    public CellClickedEvent(Vector3Int cellCoords){
        this.cellCoords = cellCoords;
    }
}
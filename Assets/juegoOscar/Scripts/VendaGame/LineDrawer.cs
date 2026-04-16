using UnityEngine;

public class LineDrawer : MonoBehaviour
{
    public LineRenderer linea;

    private int index = 0;

    public void ResetLine()
    {
        linea.positionCount = 0;
        index = 0;
    }

    public void AddPoint(Vector3 pos)
    {
        linea.positionCount++;
        linea.SetPosition(index, pos);
        index++;
    }

    public void UpdateLastPoint(Vector3 pos)
    {
        if (index > 0)
        {
            linea.SetPosition(index - 1, pos);
        }
    }
}

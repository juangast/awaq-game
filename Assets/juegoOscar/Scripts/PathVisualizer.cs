using UnityEngine; 

public class PathVisualizer : MonoBehaviour 
{ 
    public LineRenderer linea; 
    public void DibujarCamino(Transform[] puntos) 
    { 
        linea.positionCount = puntos.Length; 
        for (int i = 0; i < puntos.Length; i++) 
        { 
            linea.SetPosition(i, puntos[i].position); 
        }
    }
}
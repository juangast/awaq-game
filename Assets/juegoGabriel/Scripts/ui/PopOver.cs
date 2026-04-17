using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;


public class PopOver : MonoBehaviour {

    private GridCell cell;
    private Vector2 currentPosition;


    void Start(){
        currentPosition = transform.position;
        Hide();
    }

    public void Update(){

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        Vector2 targetPosition = new Vector2(worldPos.x, worldPos.y);

        float speed = 10f;

        currentPosition = Vector2.MoveTowards(
            currentPosition,
            targetPosition ,
            speed * Time.deltaTime
        );

        transform.position = currentPosition;

        Debug.Log(currentPosition);
    }

    public void UpdateInfo(){
        
    }

    public void Show(){
        gameObject.SetActive(true);
    }

    public void Hide(){
        gameObject.SetActive(false);
    }
}
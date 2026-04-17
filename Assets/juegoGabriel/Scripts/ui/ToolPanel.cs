using UnityEngine;
using UnityEngine.UI;

public class ToolPanel : MonoBehaviour{

    [SerializeField] private CanvasRenderer panel;

    [SerializeField] private Button waterButton;
    [SerializeField] private Button nutrientButton;
    [SerializeField] private Button healButton;
    [SerializeField] private Button transplantButton;

    private GameManager gameManager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        gameManager = FindFirstObjectByType<GameManager>();  
    }

    private void OnEnable() {
        waterButton.onClick.AddListener(OnWaterClicked);
        nutrientButton.onClick.AddListener(OnNutrientClicked);
        healButton.onClick.AddListener(OnHealClicked);
        transplantButton.onClick.AddListener(OnTransplantClicked);
    }

    private void OnDisable() {
        waterButton.onClick.RemoveListener(OnWaterClicked);
        nutrientButton.onClick.RemoveListener(OnNutrientClicked);
        healButton.onClick.RemoveListener(OnHealClicked);
        transplantButton.onClick.RemoveListener(OnTransplantClicked);
    }

    public void ResetButtonColors(){
        waterButton.GetComponent<Image>().color = Color.white;
        nutrientButton.GetComponent<Image>().color = Color.white;
        healButton.GetComponent<Image>().color = Color.white;
        transplantButton.GetComponent<Image>().color = Color.white;
    }

    public void MarkWater(){
        ResetButtonColors();
        waterButton.GetComponent<Image>().color = Color.green;
    }

    public void MarkNutrient(){
        ResetButtonColors();
        nutrientButton.GetComponent<Image>().color = Color.green;
    }

    public void MarkHeal(){
        ResetButtonColors();
        healButton.GetComponent<Image>().color = Color.green;
    }

    public void MarkTransplant(){
        ResetButtonColors();
        transplantButton.GetComponent<Image>().color = Color.green;
    }


    public void OnWaterClicked(){
        WaterClickedEvent waterClickedEvent = new WaterClickedEvent();
        gameManager.Dispatch(waterClickedEvent);
    }

    public void OnNutrientClicked(){        
        NutrientClickedEvent nutrientClickedEvent = new NutrientClickedEvent();
        gameManager.Dispatch(nutrientClickedEvent);
    }

    public void OnHealClicked(){
        HealClickedEvent healClickedEvent = new HealClickedEvent();
        gameManager.Dispatch(healClickedEvent);
    }

    public void OnTransplantClicked(){
        TransplantClickedEvent transplantClickedEvent = new TransplantClickedEvent();
        gameManager.Dispatch(transplantClickedEvent);
    }

    public void Hide(){
        panel.gameObject.SetActive(false);
    }

    public void Show(){
        panel.gameObject.SetActive(true);
    }
}

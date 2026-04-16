using UnityEngine;
using UnityEngine.UI;

public class ToolPanel : MonoBehaviour{

    [SerializeField] private CanvasRenderer panel;

    [SerializeField] private Button waterButton;
    [SerializeField] private Button nutrientButton;
    [SerializeField] private Button healButton;

    private GameManager gameManager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        gameManager = FindFirstObjectByType<GameManager>();  
    }

    private void OnEnable() {
        waterButton.onClick.AddListener(OnWaterClicked);
        nutrientButton.onClick.AddListener(OnNutrientClicked);
        healButton.onClick.AddListener(OnHealClicked);
    }

    private void OnDisable() {
        waterButton.onClick.RemoveListener(OnWaterClicked);
        nutrientButton.onClick.RemoveListener(OnNutrientClicked);
        healButton.onClick.RemoveListener(OnHealClicked);
    }

    public void ResetButtonColors(){
        waterButton.GetComponent<Image>().color = Color.white;
        nutrientButton.GetComponent<Image>().color = Color.white;
        healButton.GetComponent<Image>().color = Color.white;
    }

    private void MarkSelectedButton(Button selectedButton){
        ResetButtonColors();
        selectedButton.GetComponent<Image>().color = Color.green;
    }

    public void OnWaterClicked(){
        MarkSelectedButton(waterButton);

        WaterClickedEvent waterClickedEvent = new WaterClickedEvent();
        gameManager.Dispatch(waterClickedEvent);
    }

    public void OnNutrientClicked(){
        MarkSelectedButton(nutrientButton);

        NutrientClickedEvent nutrientClickedEvent = new NutrientClickedEvent();
        gameManager.Dispatch(nutrientClickedEvent);
    }

    public void OnHealClicked(){
        MarkSelectedButton(healButton);

        HealClickedEvent healClickedEvent = new HealClickedEvent();
        gameManager.Dispatch(healClickedEvent);
    }


    public void Hide(){
        panel.gameObject.SetActive(false);
    }

    public void Show(){
        panel.gameObject.SetActive(true);
    }
}

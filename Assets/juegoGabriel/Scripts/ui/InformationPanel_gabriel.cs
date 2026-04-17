using UnityEngine;
using UnityEngine.UI;

public class InformationPanel_gabriel : MonoBehaviour
{
    [SerializeField] private Image displayImage;
    [SerializeField] private Sprite[] informationImages;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button skipButton;

    private int currentIndex = 0;
    private GameManager gameManager;

    void Start(){
        gameManager = FindFirstObjectByType<GameManager>();
        currentIndex = 0;
        UpdateDisplay();
    }

    public void Show(){

        gameObject.SetActive(true);

        Debug.Log("Here Im a");

        currentIndex = 0;
        UpdateDisplay();
    }

    public void Hide(){
        gameObject.SetActive(false);
    }

    public void OnNextButtonClicked(){
        ConfirmedEvent confirmedEvent = new ConfirmedEvent();
        gameManager.Dispatch(confirmedEvent);
    }

    public void OnSkipButtonClicked(){
        CancelledEvent cancelledEvent = new CancelledEvent();
        gameManager.Dispatch(cancelledEvent);
    }

    public void AdvanceToNext(){
        currentIndex++;
        UpdateDisplay();
    }
    public bool IsLastImage(){
        return currentIndex >= informationImages.Length - 1;
    }

    private void UpdateDisplay(){

        if(informationImages[currentIndex] == null) return;

        displayImage.sprite = informationImages[currentIndex];
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class NPCPregunta_Juan : MonoBehaviour
{
    [Header("Referencias")]
    public UIController_Juan uiController;
    public GameObject panelPregunta;
    public TextMeshProUGUI textoPregunta;
    public Button botonOpcion1;
    public Button botonOpcion2;
    public Button botonOpcion3;
    public Button botonOpcion4;
    public TextMeshProUGUI mensajeTexto;

    private bool jugadorCerca = false;
    private bool yaRespondio = false;
    private bool esteActivo = false;

    private QuestionDataJuan currentQuestion = null;

    private static NPCPregunta_Juan npcActual = null;

    void Start()
    {
        panelPregunta.SetActive(false);
        if (mensajeTexto != null)
            mensajeTexto.gameObject.SetActive(false);

        if (textoPregunta != null)
        {
            textoPregunta.enableAutoSizing = true;
            textoPregunta.fontSizeMin = 6;
            textoPregunta.fontSizeMax = 12;
            textoPregunta.enableWordWrapping = true;
            textoPregunta.overflowMode = TextOverflowModes.Overflow;
            textoPregunta.alignment = TextAlignmentOptions.TopLeft;
            textoPregunta.raycastTarget = false;
        }
    }

    void BindBotones()
    {
        if (botonOpcion1 != null)
        {
            botonOpcion1.onClick.RemoveAllListeners();
            botonOpcion1.onClick.AddListener(() => ResponderOpcion(1));
        }
        if (botonOpcion2 != null)
        {
            botonOpcion2.onClick.RemoveAllListeners();
            botonOpcion2.onClick.AddListener(() => ResponderOpcion(2));
        }
        if (botonOpcion3 != null)
        {
            botonOpcion3.onClick.RemoveAllListeners();
            botonOpcion3.onClick.AddListener(() => ResponderOpcion(3));
        }
        if (botonOpcion4 != null)
        {
            botonOpcion4.onClick.RemoveAllListeners();
            botonOpcion4.onClick.AddListener(() => ResponderOpcion(4));
        }
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (jugadorCerca && !yaRespondio && npcActual == null && kb.eKey.wasPressedThisFrame)
        {
            AbrirPregunta();
        }

        if (esteActivo && kb.escapeKey.wasPressedThisFrame)
        {
            CerrarPregunta();
        }
    }

    void AbrirPregunta()
    {
        if (QuestionsAPIClientJuan.Instance == null || !QuestionsAPIClientJuan.Instance.HasQuestions)
        {
            Debug.LogWarning("[NPCPregunta_Juan] Preguntas del API aun no disponibles. Intenta de nuevo en un momento.");
            return;
        }

        if (currentQuestion == null)
        {
            currentQuestion = QuestionsAPIClientJuan.Instance.GetRandomQuestion();
            if (currentQuestion == null)
            {
                Debug.LogWarning("[NPCPregunta_Juan] No se pudo obtener una pregunta aleatoria.");
                return;
            }
        }

        if (SFXController_Juan.Instance != null)
            SFXController_Juan.Instance.PlayMagicBook();
        if (mensajeTexto != null)
            mensajeTexto.gameObject.SetActive(false);
        npcActual = this;
        esteActivo = true;
        panelPregunta.SetActive(true);
        BindBotones();
        textoPregunta.text = ConstruirTextoPregunta(currentQuestion);
        Time.timeScale = 0f;
    }

    public void ResponderOpcion(int opcion)
    {
        if (!esteActivo || currentQuestion == null) return;

        if (opcion - 1 == currentQuestion.correctIndex)
        {
            uiController.AddKey(1);
            yaRespondio = true;
            CerrarPregunta();
        }
        else
        {
            textoPregunta.text = "¡Incorrecto! Intenta de nuevo:\n" + ConstruirTextoPregunta(currentQuestion);
        }
    }

    string ConstruirTextoPregunta(QuestionDataJuan q)
    {
        return q.questionText
            + "\n\n1) " + q.answers[0]
            + "\n2) " + q.answers[1]
            + "\n3) " + q.answers[2]
            + "\n4) " + q.answers[3];
    }

    void CerrarPregunta()
    {
        esteActivo = false;
        if (npcActual == this) npcActual = null;
        if (panelPregunta != null) panelPregunta.SetActive(false);
        Time.timeScale = 1f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = true;
            if (mensajeTexto != null && !yaRespondio)
            {
                mensajeTexto.text = "Presiona E para interactuar";
                mensajeTexto.gameObject.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = false;
            if (mensajeTexto != null)
                mensajeTexto.gameObject.SetActive(false);
            CerrarPregunta();
        }
    }
}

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
    public TextMeshProUGUI textoOpcion1;
    public TextMeshProUGUI textoOpcion2;
    public TextMeshProUGUI textoOpcion3;
    public TextMeshProUGUI textoOpcion4;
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
        MostrarPregunta(currentQuestion);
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
            textoPregunta.text = "¡Incorrecto! Intenta de nuevo:\n" + currentQuestion.questionText;
        }
    }

    void MostrarPregunta(QuestionDataJuan q)
    {
        textoPregunta.text = q.questionText;
        if (textoOpcion1 != null) textoOpcion1.text = q.answers[0];
        if (textoOpcion2 != null) textoOpcion2.text = q.answers[1];
        if (textoOpcion3 != null) textoOpcion3.text = q.answers[2];
        if (textoOpcion4 != null) textoOpcion4.text = q.answers[3];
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

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using TMPro;

public class MedicineGameControler : MonoBehaviour
{
    public TextMeshProUGUI textoLetra;
    public TextMeshProUGUI textoPuntos;

    private string letraActual;
    private int puntos = 0;

    public Sprite vidaPerdida;
    public Image[] livesImage;

    public int vidas = 3;

    public float tiempoLimite = 2f;
    private float tiempoRestante;

    private Keyboard keyboard;

    void Start()
    {
        keyboard = Keyboard.current;

        GenerarNuevaLetra();
        ActualizarUI();
    }

    void Update()
    {
        if (keyboard == null) return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0)
        {
            Fallo();
        }

        DetectarTecla();
    }

    void DetectarTecla()
    {
        foreach (KeyControl key in keyboard.allKeys)
        {
            if (key.wasPressedThisFrame)
            {
                string tecla = key.displayName.ToUpper();

                if (tecla.Length == 1 && char.IsLetter(tecla[0]))
                {
                    if (tecla == letraActual)
                    {
                        Acierto();
                    }
                    else
                    {
                        Fallo();
                    }

                    break;
                }
            }
        }
    }

    void Acierto()
    {
        puntos++;
        Debug.Log("Correcto");

        GenerarNuevaLetra();

        ActualizarUI();
    }

    void Fallo()
    {
        vidas--;
        Debug.Log("Fallaste");

        ActualizarVidasVisual();

        if (vidas <= 0)
        {
            GameOver();
            return;
        }

        GenerarNuevaLetra();
    }

    void GenerarNuevaLetra()
    {
        letraActual = ((char)Random.Range(65, 91)).ToString();
        textoLetra.text = letraActual;
        tiempoRestante = tiempoLimite;
    }

    void ActualizarUI()
    {
        textoPuntos.text = "Puntos: " + puntos;
    }

    void GameOver()
    {
        Debug.Log("GAME OVER");
        Time.timeScale = 0;
    }

    void ActualizarVidasVisual()
    {
        if (vidas >= 0 && vidas < livesImage.Length)
        {
            livesImage[vidas].sprite = vidaPerdida;
        }
    }
}


using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

public class CargadorPreguntasAPI : MonoBehaviour
{
    public BancoPreguntasAaron bancoPreguntas;
    public string urlAPI = "https://aposporic-lelah-microclimatic.ngrok-free.dev/aaron/preguntas/4";

    private IEnumerator Start()
    {
        if (bancoPreguntas == null) bancoPreguntas = FindAnyObjectByType<BancoPreguntasAaron>();
        yield return StartCoroutine(CargarPreguntasDesdeAPIAaron());
    }

    private IEnumerator CargarPreguntasDesdeAPIAaron()
    {
        UnityWebRequest web = UnityWebRequest.Get(urlAPI);
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllAaron();
        yield return web.SendWebRequest();

        if (web.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning("Error API: " + web.error + ". Usando preguntas locales.");
            yield break;
        }

        List<PreguntaAPI> listaPreguntas = JsonConvert.DeserializeObject<List<PreguntaAPI>>(web.downloadHandler.text);

        if (listaPreguntas == null || listaPreguntas.Count == 0)
        {
            Debug.LogWarning("La API no devolvio preguntas. Usando preguntas locales.");
            yield break;
        }

        BancoPreguntasAaron.PreguntaAaron[] preguntasConvertidas = new BancoPreguntasAaron.PreguntaAaron[listaPreguntas.Count];

        for (int i = 0; i < listaPreguntas.Count; i++)
        {
            PreguntaAPI p = listaPreguntas[i];
            BancoPreguntasAaron.PreguntaAaron nueva = new BancoPreguntasAaron.PreguntaAaron();
            nueva.tipo = p.type;
            nueva.enunciado = p.text;

            nueva.dificultad = BancoPreguntasAaron.DificultadPreguntaAaron.Facil;
            if (p.difficulty == "media") nueva.dificultad = BancoPreguntasAaron.DificultadPreguntaAaron.Media;
            else if (p.difficulty == "difícil") nueva.dificultad = BancoPreguntasAaron.DificultadPreguntaAaron.Dificil;

            nueva.respuestaCorrecta = BancoPreguntasAaron.RespuestaCorrectaAaron.A;

            if (p.options != null && p.options.Count >= 4)
            {
                nueva.opcionA = p.options[0].text;
                nueva.opcionB = p.options[1].text;
                nueva.opcionC = p.options[2].text;
                nueva.opcionD = p.options[3].text;

                for (int j = 0; j < p.options.Count; j++)
                {
                    if (p.options[j].is_correct)
                    {
                        if (j == 0) nueva.respuestaCorrecta = BancoPreguntasAaron.RespuestaCorrectaAaron.A;
                        else if (j == 1) nueva.respuestaCorrecta = BancoPreguntasAaron.RespuestaCorrectaAaron.B;
                        else if (j == 2) nueva.respuestaCorrecta = BancoPreguntasAaron.RespuestaCorrectaAaron.C;
                        else if (j == 3) nueva.respuestaCorrecta = BancoPreguntasAaron.RespuestaCorrectaAaron.D;
                        break;
                    }
                }
            }

            preguntasConvertidas[i] = nueva;
        }

        bancoPreguntas.CargarPreguntasDesdeAPIAaron(preguntasConvertidas);
        Debug.Log("Se cargaron " + preguntasConvertidas.Length + " preguntas desde la API.");
    }
}

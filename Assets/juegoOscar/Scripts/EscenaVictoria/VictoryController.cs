    using System.Collections;
    using UnityEngine;
    using UnityEngine.Networking;
    using Newtonsoft.Json;
    using System.Collections;
    using System.Text;
    using TMPro;

    public class VictoryController : MonoBehaviour
    {
        public TextMeshProUGUI textoMonedas;

        public AudioSource audioSource;

        void Start()
        {
            MusicManager.instance.StopAudio();

            audioSource.Play();
            
            int monedas =  Mathf.FloorToInt(PlayerPrefs.GetInt("PuntosRescateAnimal",0) / 10);
            textoMonedas.text = $"Ganaste {monedas} monedas";

            if (!PlayerPrefs.HasKey("CoinsEnviadas"))
            {
                StartCoroutine(PutCoins(1, monedas));
                PlayerPrefs.SetInt("CoinsEnviadas", 1);
            }

            PlayerPrefs.DeleteAll();
        }

        IEnumerator PutCoins(int _id, int _coins)
        {
            string JSONurl = "https://10.22.178.249:2367/coins/add";

            var data = new CoinRescateAnimal
            {
                postulant_id = _id,
                coins = _coins,
                reason = "Rescate Animal"
            };

            string json = JsonUtility.ToJson(data);
            Debug.Log(json);

            UnityWebRequest web = UnityWebRequest.Put(JSONurl, json);
            web.SetRequestHeader("Content-Type", "application/json");
            web.certificateHandler = new ForceAcceptAllOscar();
            yield return web.SendWebRequest();
        }
    }
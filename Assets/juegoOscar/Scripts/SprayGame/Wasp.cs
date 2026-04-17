using UnityEngine;
using System.Collections;

public class Wasp : MonoBehaviour
{
    public float velocidad = 2f;
    private Vector2 direccion;

    private SpriteRenderer sr;

    [Header("Muerte")]
    public Sprite spriteAplastada;
    public float tiempoDestruccion = 0.3f;

    private bool muerta = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        // Dirección aleatoria inicial
        direccion = new Vector2(
            Random.Range(-1f, 1f),
            Random.Range(-1f, 1f)
        ).normalized;
    }

    void Update()
    {
        if (muerta) return;

        transform.Translate(direccion * velocidad * Time.deltaTime);

        // FLIP según dirección
        if (direccion.x != 0)
        {
            sr.flipX = direccion.x < 0;
        }

        // REBOTE EN BORDES
        Vector3 pos = Camera.main.WorldToViewportPoint(transform.position);

        if (pos.x <= 0f || pos.x >= 1f)
        {
            direccion.x *= -1;
            pos.x = Mathf.Clamp01(pos.x);
        }

        if (pos.y <= 0f || pos.y >= 1f)
        {
            direccion.y *= -1;
            pos.y = Mathf.Clamp01(pos.y);
        }

        transform.position = Camera.main.ViewportToWorldPoint(pos);
    }

    public void Morir()
    {
        if (muerta) return;

        muerta = true;

        SprayGameController.instance.WaspEliminada();

        StartCoroutine(MorirCoroutine());
    }

    IEnumerator MorirCoroutine()
    {
        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.enabled = false;
        }
        
        // Cambiar sprite a aplastado
        sr.sprite = spriteAplastada;

        // Detener movimiento
        direccion = Vector2.zero;

        // Desactivar collider
        GetComponent<Collider2D>().enabled = false;

        transform.localScale = new Vector3(1.2f, 0.5f, 1f);

        yield return new WaitForSeconds(tiempoDestruccion);

        Destroy(gameObject);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Diagnostics;

public class Wasp : MonoBehaviour
{
    public float velocidad = 2f;

    public event Action OnDie;

    private Vector2 direccion;

    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        NuevaDireccion();
        InvokeRepeating(nameof(NuevaDireccion), 1f, 2f);
    }

    void Update()
    {
        transform.Translate(direccion * velocidad * Time.deltaTime);

        // ROTACIÓN / FLIP
        if (direccion.x != 0)
        {
            sr.flipX = direccion.x < 0;
        }

        // REBOTE EN BORDES
        Vector3 pos = Camera.main.WorldToViewportPoint(transform.position);

        if (pos.x <= 0f || pos.x >= 1f)
        {
            direccion.x *= -1;
        }

        if (pos.y <= 0f || pos.y >= 1f)
        {
            direccion.y *= -1;
        }
    }


    void NuevaDireccion()
    {
        direccion = UnityEngine.Random.insideUnitCircle.normalized;
    }

    public void Morir()
    {
        SprayGameController.instance.WaspEliminada();

        OnDie?.Invoke();
        Destroy(gameObject);
    }
}


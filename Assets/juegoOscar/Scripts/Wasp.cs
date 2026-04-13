using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Diagnostics;

public class Wasp : MonoBehaviour
{
    public float velocidad = 2f;

    public event Action OnDie;

    private Vector2 direccion;

    void Start()
    {
        NuevaDireccion();
        InvokeRepeating(nameof(NuevaDireccion), 1f, 2f);
    }

    void Update()
    {
        transform.Translate(direccion * velocidad * Time.deltaTime);

        // Limitar dentro de pantalla
        Vector3 pos = Camera.main.WorldToViewportPoint(transform.position);
        pos.x = Mathf.Clamp01(pos.x);
        pos.y = Mathf.Clamp01(pos.y);
        transform.position = Camera.main.ViewportToWorldPoint(pos);

        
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


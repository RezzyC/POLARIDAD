using System;
using UnityEngine;

public class botonPresionado : MonoBehaviour
{
    public bool Presionado;
    public GameObject[] cajasPermitidas;

    public string nombreAnimActivar = "Boton_Activar";
    public string nombreEstadoReposo = "New State";

    public string nombreAnimCajaActivar = "Caja_Activar";
    public string nombreEstadoCajaReposo = "New State";

    private Animator animBoton;
    private Animator animCajaActual;

    private void Awake()
    {
        animBoton = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!EsCajaPermitida(other.gameObject)) return;

        Presionado = true;
        animCajaActual = other.GetComponent<Animator>();

        PlaySafe(animBoton, nombreAnimActivar);
        PlaySafe(animCajaActual, nombreAnimCajaActivar);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!EsCajaPermitida(other.gameObject)) return;

        Presionado = false;

        PlaySafe(animBoton, nombreEstadoReposo);
        PlaySafe(animCajaActual, nombreEstadoCajaReposo);

        animCajaActual = null;
    }

    private void PlaySafe(Animator anim, string stateName)
    {
        if (string.IsNullOrEmpty(stateName)) return;
        if (anim == null || !anim.enabled || !anim.gameObject.activeInHierarchy) return;

        anim.Play(stateName);
    }

    private bool EsCajaPermitida(GameObject objeto)
    {
        if (objeto == null || cajasPermitidas == null) return false;
        return Array.Exists(cajasPermitidas, caja => caja == objeto);
    }
}
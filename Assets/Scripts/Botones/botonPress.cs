using UnityEngine;

public class botonPress : MonoBehaviour
{
    public bool Presionado = false;

    [Header("Animación del botón")]
    public string nombreAnimActivar = "Boton_Activar";
    public string nombreEstadoReposo = "New State";

    [Header("Animación de la caja")]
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
        if (other.CompareTag("Caja"))
        {
            Presionado = true;

            if (animBoton != null && !string.IsNullOrEmpty(nombreAnimActivar))
            {
                animBoton.Play(nombreAnimActivar);
            }

            animCajaActual = other.GetComponent<Animator>();
            if (animCajaActual != null && !string.IsNullOrEmpty(nombreAnimCajaActivar))
            {
                animCajaActual.Play(nombreAnimCajaActivar);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Caja"))
        {
            Presionado = false;

            if (animBoton != null && !string.IsNullOrEmpty(nombreEstadoReposo))
            {
                animBoton.Play(nombreEstadoReposo);
            }

            if (animCajaActual != null && !string.IsNullOrEmpty(nombreEstadoCajaReposo))
            {
                animCajaActual.Play(nombreEstadoCajaReposo);
            }

            animCajaActual = null;
        }
    }
}

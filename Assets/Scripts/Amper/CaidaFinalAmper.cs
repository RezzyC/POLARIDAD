using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class CaidaFinalAmper : MonoBehaviour
{
    public Transform amper;
    public Vector3 posicionInicial;
    public Vector3 posicionFinal;
    public float duracionCaida = 5f;
    public float vueltasCaida = 2f; // 2 vueltas completas durante la caída (usa negativo para girar al otro lado)
    public bool iniciarAutomaticamente = true;
    public UnityEvent alTerminarCaida;

    private void Start()
    {
        if (iniciarAutomaticamente)
            IniciarCaida();
    }

    public void IniciarCaida()
    {
        if (amper == null) return;
        StopAllCoroutines();
        StartCoroutine(AnimarCaida());
    }

    private IEnumerator AnimarCaida()
    {
        amper.position = posicionInicial;
        amper.rotation = Quaternion.identity;
        float t = 0f;

        while (t < duracionCaida)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duracionCaida);

            amper.position = Vector3.Lerp(posicionInicial, posicionFinal, p);
            float anguloZ = Mathf.Lerp(0f, 360f * vueltasCaida, p);
            amper.rotation = Quaternion.Euler(0f, 0f, anguloZ);

            yield return null;
        }

        amper.position = posicionFinal;
        amper.rotation = Quaternion.identity; // queda derecho al llegar abajo
        alTerminarCaida?.Invoke();
    }
}
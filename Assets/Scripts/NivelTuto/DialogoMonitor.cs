using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Serializable]
public struct LineaDialogo
{
    [TextArea(2, 4)] public string texto;
    public float pausaAlTerminar;
    public AudioClip sonido;
    public Sprite retratoMonitor;
}

public class DialogoMonitor : MonoBehaviour
{
    public LineaDialogo[] lineas;
    public float velocidadLetra = 0.02f;
    public float pausaPorDefecto = 0.8f;
    public float intervaloSonido = 0.06f;
    public AudioClip sonidoPorDefecto;
    public Vector2 rangoPitch = new Vector2(1.15f, 1.35f);

    [Header("Efecto Libro")]
    public bool usarEfectoLibro = true;
    public bool abrirHorizontal = false;
    public float duracionLibro = 0.15f;

    [Header("Referencias UI")]
    public GameObject panelDialogo;
    public TMP_Text textoUI;
    public Image imagenMonitorUI;
    public Animator animatorMonitor;
    public string estadoHablando = "Hablando";
    public string estadoReposo = "Reposo";

    public AudioSource audioSource;
    public bool iniciarAlActivar = true;
    public bool ocultarAlTerminar = true;
    public UnityEvent alTerminar;

    private Vector3 escalaBase = Vector3.one;
    private Coroutine rutina;

    private void Awake()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (panelDialogo != null) escalaBase = panelDialogo.transform.localScale;
    }

    private void OnEnable()
    {
        if (iniciarAlActivar && lineas != null && lineas.Length > 0)
            Iniciar(lineas);
    }

    public void Iniciar(LineaDialogo[] nuevasLineas)
    {
        if (nuevasLineas == null || nuevasLineas.Length == 0) return;
        lineas = nuevasLineas;

        if (rutina != null) StopCoroutine(rutina);
        rutina = StartCoroutine(EjecutarSecuencia());
    }

    private IEnumerator EjecutarSecuencia()
    {
        if (panelDialogo != null)
        {
            panelDialogo.SetActive(true);
            if (usarEfectoLibro)
                yield return AnimarEscala(EscalaCerrada(), escalaBase, duracionLibro);
            else
                panelDialogo.transform.localScale = escalaBase;
        }

        foreach (var linea in lineas)
        {
            if (imagenMonitorUI != null && linea.retratoMonitor != null)
                imagenMonitorUI.sprite = linea.retratoMonitor;

            yield return EscribirTexto(linea.texto, linea.sonido != null ? linea.sonido : sonidoPorDefecto);

            float pausa = linea.pausaAlTerminar > 0f ? linea.pausaAlTerminar : pausaPorDefecto;
            yield return new WaitForSeconds(pausa);
        }

        SetEstado(false);

        if (panelDialogo != null && usarEfectoLibro)
            yield return AnimarEscala(escalaBase, EscalaCerrada(), duracionLibro);

        if (ocultarAlTerminar && panelDialogo != null)
            panelDialogo.SetActive(false);

        rutina = null;
        alTerminar?.Invoke();
    }

    private IEnumerator EscribirTexto(string texto, AudioClip clip)
    {
        if (textoUI != null) textoUI.text = "";
        SetEstado(true);

        float timerSonido = 0f;
        foreach (char c in texto)
        {
            if (textoUI != null) textoUI.text += c;

            if (!char.IsWhiteSpace(c))
            {
                timerSonido -= velocidadLetra;
                if (timerSonido <= 0f)
                {
                    ReproducirBlip(clip);
                    timerSonido = intervaloSonido;
                }
            }
            yield return new WaitForSeconds(velocidadLetra);
        }

        SetEstado(false);
    }

    private void ReproducirBlip(AudioClip clip)
    {
        if (audioSource == null || clip == null) return;
        if (audioSource.isPlaying) audioSource.Stop();
        audioSource.pitch = UnityEngine.Random.Range(rangoPitch.x, rangoPitch.y);
        audioSource.clip = clip;
        audioSource.Play();
    }

    private Vector3 EscalaCerrada() => abrirHorizontal
        ? new Vector3(0f, escalaBase.y, escalaBase.z)
        : new Vector3(escalaBase.x, 0f, escalaBase.z);

    private IEnumerator AnimarEscala(Vector3 inicio, Vector3 fin, float duracion)
    {
        if (panelDialogo == null) yield break;
        if (duracion <= 0f) { panelDialogo.transform.localScale = fin; yield break; }

        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duracion));
            panelDialogo.transform.localScale = Vector3.Lerp(inicio, fin, p);
            yield return null;
        }
        panelDialogo.transform.localScale = fin;
    }

    private void SetEstado(bool hablando)
    {
        if (animatorMonitor == null || !animatorMonitor.enabled || !animatorMonitor.gameObject.activeInHierarchy) return;
        string estado = hablando ? estadoHablando : estadoReposo;
        if (!string.IsNullOrEmpty(estado)) animatorMonitor.Play(estado);
    }
}
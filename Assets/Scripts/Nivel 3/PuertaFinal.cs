using UnityEngine;
using UnityEngine.SceneManagement;

public class PuertaFinal : MonoBehaviour
{
    public string nombreSiguienteEscena = "Victoria";
    public Palanca[] palancas;
    public SpriteRenderer srPuerta;
    public Sprite spriteCerrada;
    public Sprite spriteAbierta;

    private bool abierta;

    void Start()
    {
        if (srPuerta == null) srPuerta = GetComponent<SpriteRenderer>();
        if (srPuerta != null && spriteCerrada != null) srPuerta.sprite = spriteCerrada;
    }

    void Update()
    {
        if (!abierta && PalancasActivas())
        {
            abierta = true;
            if (srPuerta != null && spriteAbierta != null) srPuerta.sprite = spriteAbierta;
        }
    }

    private bool PalancasActivas()
    {
        foreach (Palanca p in palancas)
        {
            if (p == null || !p.activada) return false;
        }
        return palancas != null && palancas.Length > 0;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (abierta && other.GetComponent<MovAmper>() != null)
        {
            SceneManager.LoadScene(nombreSiguienteEscena);
        }
    }
}

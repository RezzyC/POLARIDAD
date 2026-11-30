using UnityEngine;

public class Palanca : MonoBehaviour
{
    public bool activada = false;
    public string estadoAnimacion = "Palanca_Activar";

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!activada && other.GetComponent<MovAmper>() != null)
        {
            activada = true;

            if (anim != null)
            {
                anim.Play(estadoAnimacion);
            }
        }
    }
}
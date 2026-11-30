using UnityEngine;

public class MovAmper : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float jumpForce = 1f;
    [SerializeField] private float distanciaSuelo = 0.2f;
    [SerializeField] private LayerMask capaSuelo;

    private Rigidbody2D rb;
    private Collider2D col;
    private SpriteRenderer sr;
    private float moveInput;
    private bool isGrounded;

    public AudioSource audioSource;
    public AudioClip[] sonidosPasos;
    public float intervaloPasos = 0.4f;
    private float temporizadorPasos;

    public Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (col != null)
        {
            Vector2 origenRayo = new Vector2(col.bounds.center.x, col.bounds.min.y - 0.02f);
            RaycastHit2D hit = Physics2D.Raycast(origenRayo, Vector2.down, distanciaSuelo, capaSuelo);
            isGrounded = hit.collider != null;
        }

        moveInput = Input.GetAxisRaw("Horizontal");

        if (animator != null)
            animator.SetFloat("movement", Mathf.Abs(moveInput));

        if (moveInput != 0 && sr != null)
            sr.flipX = moveInput > 0;

        if (Input.GetKeyDown(KeyCode.W) && isGrounded && rb != null)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }

        if (animator != null)
            animator.SetBool("isGrounded", isGrounded);

        if (isGrounded && moveInput != 0)
        {
            temporizadorPasos += Time.deltaTime;
            if (temporizadorPasos >= intervaloPasos)
            {
                PlayRandomFootstep();
                temporizadorPasos = 0f;
            }
        }
        else
        {
            temporizadorPasos = 0f;
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    void PlayRandomFootstep()
    {
        if (sonidosPasos == null || sonidosPasos.Length == 0 || audioSource == null) return;
        int randomIndex = Random.Range(0, sonidosPasos.Length);
        audioSource.PlayOneShot(sonidosPasos[randomIndex]);
    }

    private void OnDrawGizmosSelected()
    {
        Collider2D c = GetComponent<Collider2D>();
        if (c != null)
        {
            Gizmos.color = Color.green;
            Vector3 origen = new Vector3(c.bounds.center.x, c.bounds.min.y - 0.02f, 0f);
            Gizmos.DrawLine(origen, origen + Vector3.down * distanciaSuelo);
        }
    }
}
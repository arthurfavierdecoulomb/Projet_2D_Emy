using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    [Header("Déplacement")]
    public float vitesse = 7f;
    public float forceSaut = 12f;

    [Header("Détection du sol")]
    public Transform pointSol;
    public float rayonSol = 0.2f;
    public LayerMask calqueSol;

    private Rigidbody2D rb;
    private bool estAuSol;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // --- Vérifier si le joueur touche le sol ---
        estAuSol = Physics2D.OverlapCircle(pointSol.position, rayonSol, calqueSol);

        // --- Déplacement horizontal ---
        float x = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(x * vitesse, rb.linearVelocity.y);

        // --- Saut ---
        if (Input.GetButtonDown("Jump") && estAuSol)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, forceSaut);
        }
    }
}
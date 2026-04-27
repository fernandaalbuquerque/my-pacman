using UnityEngine;
using UnityEngine.SceneManagement;

public class JogadorPacMan : MonoBehaviour
{
    public float velocidade = 5f;
    public float velocidadeDash = 15f;
    public float duracaoDash = 0.2f;

    public GameObject prefabPilula;
    public float velocidadeDoTiro = 10f;
    private Vector2 direcaoOlhar = Vector2.right;

    private Rigidbody2D rb;
    private Vector2 movimento;
    private Animator anim;

    private bool estaDandoDash = false;
    private float tempoDashRestante;

    private bool estaMorto = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        rb.gravityScale = 0f;
    }

    void Update()
    {
        if (estaMorto) return;

        if (estaDandoDash)
        {
            tempoDashRestante -= Time.deltaTime;
            if (tempoDashRestante <= 0)
            {
                estaDandoDash = false;
                anim.SetBool("IsDashing", false);
            }
            return;
        }

        movimento.x = Input.GetAxisRaw("Horizontal");
        movimento.y = Input.GetAxisRaw("Vertical");

        Vector3 posicaoMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        direcaoOlhar = new Vector2(posicaoMouse.x - transform.position.x, posicaoMouse.y - transform.position.y).normalized;

        // DASH
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            estaDandoDash = true;
            tempoDashRestante = duracaoDash;
            anim.SetBool("IsDashing", true);
        }

        // ATIRAR
        if (Input.GetButtonDown("Jump") || Input.GetMouseButtonDown(0))
        {
            Atirar();
        }
    }

    void FixedUpdate()
    {
        if (estaMorto)
        {
            rb.linearVelocity = Vector2.zero; // Para de deslizar quando morre
            return;
        }

        if (estaDandoDash)
        {
            Vector2 direcaoDash = movimento.normalized;
            if (direcaoDash == Vector2.zero) direcaoDash = direcaoOlhar;
            rb.linearVelocity = direcaoDash * velocidadeDash;
        }
        else
        {
            rb.linearVelocity = movimento.normalized * velocidade;
        }
    }

    void Atirar()
    {
        GameObject novaPilula = Instantiate(prefabPilula, transform.position, Quaternion.identity);
        novaPilula.GetComponent<Rigidbody2D>().linearVelocity = direcaoOlhar * velocidadeDoTiro;
    }

    public void Morrer()
    {
        if (estaMorto) return; // Evita que ele morra duas vezes ao mesmo tempo

        estaMorto = true;
        anim.SetTrigger("Morte");

        GerenciadorDeJogo.instancia.Invoke("MostrarGameOver", 1f);
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

public class InimigoFantasma : MonoBehaviour
{
    public float velocidade = 3f;
    public GameObject prefabCereja;

    private Transform jogador;
    private bool estaMorto = false;
    private Animator anim;

    void Start()
    {
        jogador = GameObject.Find("PacMan").transform;
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (jogador != null && !estaMorto)
        {
            transform.position = Vector2.MoveTowards(transform.position, jogador.position, velocidade * Time.deltaTime);
        }
    }

    void OnCollisionEnter2D(Collision2D colisao)
    {
        if (colisao.gameObject.name == "PacMan" && !estaMorto)
        {
            colisao.gameObject.GetComponent<JogadorPacMan>().Morrer();
        }
    }

    public void Morrer()
    {
        estaMorto = true;
        anim.SetTrigger("Morte");
        GetComponent<Collider2D>().enabled = false;

        Instantiate(prefabCereja, transform.position, Quaternion.identity);

        Destroy(gameObject, 0.5f);
    }
}
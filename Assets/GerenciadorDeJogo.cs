using UnityEngine;
using UnityEngine.SceneManagement;

public class GerenciadorDeJogo : MonoBehaviour
{
    public static GerenciadorDeJogo instancia;

    public GameObject painelGameOver;
    public GameObject painelPause;

    private bool jogoPausado = false;

    void Awake()
    {
        instancia = this;
    }

    void Update()
    {
        // Verifica se o jogador apertou a tecla ESC 
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (jogoPausado)
            {
                RetomarJogo();
            }
            else
            {
                PausarJogo();
            }
        }
    }

    public void PausarJogo()
    {
        painelPause.SetActive(true); // Mostra a tela de pause
        Time.timeScale = 0f; // 0 significa que o tempo do jogo parou
        jogoPausado = true;
    }

    public void RetomarJogo()
    {
        painelPause.SetActive(false); // Esconde a tela de pause
        Time.timeScale = 1f; // 1 significa que o tempo voltou ao normal
        jogoPausado = false;
    }

    public void MostrarGameOver()
    {
        painelGameOver.SetActive(true); // Mostra a tela de Game Over
        Time.timeScale = 0f; // Para o jogo para os fantasmas não continuarem andando
    }

    public void BotaoReiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
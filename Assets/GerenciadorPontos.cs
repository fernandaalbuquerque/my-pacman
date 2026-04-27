using UnityEngine;
using TMPro;

public class GerenciadorPontos : MonoBehaviour
{
    public static GerenciadorPontos instancia;

    public TextMeshProUGUI textoPontos;
    public TextMeshProUGUI textoRecorde;

    private int pontosTotais = 0;
    private int recorde = 0;

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        recorde = PlayerPrefs.GetInt("RecordeSalvo", 0);

        // Atualiza a tela com o recorde carregado
        textoRecorde.text = "Recorde: " + recorde;
    }

    public void AdicionarPontos(int quantidade)
    {
        pontosTotais += quantidade;
        textoPontos.text = "Pontos: " + pontosTotais;

        if (pontosTotais > recorde)
        {
            recorde = pontosTotais; // O novo recorde é a minha pontuação
            textoRecorde.text = "Recorde: " + recorde; // Atualiza a tela

            PlayerPrefs.SetInt("RecordeSalvo", recorde);
        }
    }
}
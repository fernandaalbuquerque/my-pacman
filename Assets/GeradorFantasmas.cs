using UnityEngine;

public class GeradorFantasmas : MonoBehaviour
{
    public GameObject prefabFantasma;

    public float tempoGeracaoAtual = 3f;
    public float tempoMinimo = 0.5f;
    private float cronometro;

    void Update()
    {
        cronometro += Time.deltaTime;

        if (cronometro >= tempoGeracaoAtual)
        {
            GerarInimigo();

            cronometro = 0f;

            if (tempoGeracaoAtual > tempoMinimo)
            {
                tempoGeracaoAtual -= 0.1f;
            }
        }
    }

    void GerarInimigo()
    {
        float xAleatorio = Random.Range(-10f, 10f);
        float yAleatorio = Random.Range(-5f, 5f);
        Vector2 posicaoNascer = new Vector2(xAleatorio, yAleatorio);

        Instantiate(prefabFantasma, posicaoNascer, Quaternion.identity);
    }
}
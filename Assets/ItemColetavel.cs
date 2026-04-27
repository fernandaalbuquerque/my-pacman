using UnityEngine;

public class ItemColetavel : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Player") || outro.name == "PacMan")
        {
            GerenciadorPontos.instancia.AdicionarPontos(10); // Dá 10 pontos
            Destroy(gameObject); // Some ao ser coletada
        }
    }
}
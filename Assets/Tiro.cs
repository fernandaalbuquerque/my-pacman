using UnityEngine;

public class Tiro : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, 3f);
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.gameObject.name.Contains("Fantasma"))
        {
            outro.gameObject.GetComponent<InimigoFantasma>().Morrer();
            Destroy(gameObject); // A pílula some na hora
        }
    }
}
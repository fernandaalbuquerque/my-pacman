using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void BotaoJogar()
    {
        SceneManager.LoadScene("Jogo");
    }
}
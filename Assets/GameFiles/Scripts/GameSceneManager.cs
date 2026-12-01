using UnityEngine;
using static UnityEngine.SceneManagement.SceneManager;

public class GameSceneManager : MonoBehaviour
{
    public void Quit() => Application.Quit();
    public void Restart() => LoadScene(GetActiveScene().name);
}

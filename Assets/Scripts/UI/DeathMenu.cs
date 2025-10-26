using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathMenu : MonoBehaviour
{
    public void ResetScene()
    {
        SceneManager.LoadScene("MainScene");
        Time.timeScale = 1f;
    }
}

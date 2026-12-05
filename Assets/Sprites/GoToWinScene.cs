using UnityEngine;
using UnityEngine.SceneManagement;

public class GoToWinScene : MonoBehaviour
{
    public string sceneName = "WinScene";
    public float delay = 2f;

    float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= delay)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
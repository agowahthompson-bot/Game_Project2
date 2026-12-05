using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinAtHeight : MonoBehaviour
{
    public Transform player;
    public float targetY = 5f;
    public float winDelay = 0.75f;
    public string winSceneName = "WinScene";

    private bool hasWon = false;

    void Update()
    {
        if (hasWon || player == null)
            return;

        if (player.position.y >= targetY)
        {
            hasWon = true;
            StartCoroutine(LoadWinSceneAfterDelay());
        }
    }

    private IEnumerator LoadWinSceneAfterDelay()
    {
        yield return new WaitForSeconds(winDelay);
        SceneManager.LoadScene(winSceneName);
    }
}
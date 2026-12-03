using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTransition : MonoBehaviour
{
    public string nextSceneName = "LevelTwo";
    public float delaySeconds = 1.5f;

    private bool isTransitioning = false;

    public void TriggerLevelTransition()
    {
        if (isTransitioning)
            return;

        isTransitioning = true;
        StartCoroutine(LoadSceneRoutine());
    }

    private IEnumerator LoadSceneRoutine()
    {
        Debug.Log("LevelTransition: waiting " + delaySeconds + "s to load " + nextSceneName);
        yield return new WaitForSecondsRealtime(delaySeconds);
        Debug.Log("LevelTransition: loading " + nextSceneName);
        SceneManager.LoadScene(nextSceneName);
    }
}
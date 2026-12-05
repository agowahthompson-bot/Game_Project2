using UnityEngine;

public class FinishLine : MonoBehaviour
{
    public LevelTransition levelTransition;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && levelTransition != null)
        {
            levelTransition.TriggerLevelTransition();
        }
    }
}
using UnityEngine;

public class LevelGoal : MonoBehaviour
{
    private bool triggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || !other.CompareTag("Player"))
        {
            return;
        }

        triggered = true;
        GameManager.Instance.LevelComplete();
    }
}

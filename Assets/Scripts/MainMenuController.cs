using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public void OnStartButtonPressed()
    {
        GameManager.Instance.StartGame();
    }
}

using UnityEngine;

public class GameOverMenuScreen : MonoBehaviour
{
    public void GameOverMenu_Retry()
    {
        GameManager.instance.ActivateGameplayState();
    }

    public void GameOverMenu_QuitToMenu()
    {
        GameManager.instance.ActivateMainMenuScreenState();
    }

    public void GameOverMenu_QuitToDesktop()
    {
        Application.Quit();
    }
}

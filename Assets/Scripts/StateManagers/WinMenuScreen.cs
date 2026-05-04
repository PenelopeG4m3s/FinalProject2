using UnityEngine;

public class WinMenuScreen : MonoBehaviour
{
    public void WinMenu_Retry()
    {
        GameManager.instance.ActivateGameplayState();
    }

    public void WinMenu_QuitToMenu()
    {
        GameManager.instance.ActivateMainMenuScreenState();
    }

    public void WinMenu_QuitToDesktop()
    {
        Application.Quit();
    }
}

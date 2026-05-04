using UnityEngine;

public class MainMenuScreen : MonoBehaviour
{
    public void MainMenu_Start()
    {
        GameManager.instance.ActivateStartGameMenuScreenState();
    }

    public void MainMenu_Options()
    {
        GameManager.instance.ActivateOptionsMenuScreenState();
    }

    public void MainMenu_Credits()
    {
        GameManager.instance.ActivateCreditsMenuScreenState();
    }

    public void MainMenu_Quit()
    {
        Debug.Log("Quit");
        Application.Quit();
    }
}

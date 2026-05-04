using UnityEngine;

public class StartGameMenuScreen : MonoBehaviour
{
    public void StartGame_Start()
    {
        GameManager.instance.ActivateGameplayState();
    }

    public void StartGame_Back()
    {
        GameManager.instance.ActivateMainMenuScreenState();
    }
}

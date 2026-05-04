using UnityEngine;

public class TitleScreen : MonoBehaviour
{
    public void TitleScreen_Start()
    {
        // TODO: go to main menu
        //Debug.Log("Button is pushed");
        GameManager.instance.ActivateMainMenuScreenState();
    }
}
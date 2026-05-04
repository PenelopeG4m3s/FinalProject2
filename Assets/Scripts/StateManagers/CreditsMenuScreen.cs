using UnityEngine;

public class CreditsMenuScreen : MonoBehaviour
{
    public void CreditsMenu_Back()
    {
        GameManager.instance.ActivateMainMenuScreenState();
    }
}

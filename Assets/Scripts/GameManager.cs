using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [Header("Game States")]
    public GameObject TitleScreenState;
    public GameObject MainMenuScreenState;
    public GameObject OptionsMenuScreenState;
    public GameObject CreditsMenuScreenState;
    public GameObject StartGameMenuScreenState;
    public GameObject GameplayState;
    public GameObject GameOverScreenState;
    public GameObject WinScreenState;
    [Header("Game Object Lists")]
    public List <Controller_Player> player_controller;
    public List <Pawn_Player> player_pawn;
    public List <Controller_Mummy> mummy_controller;
    public List <Pawn_Mummy> mummy_pawn;
    [Header("Game Settings")]
    public float masterVolume = 20.0f;
    public float musicVolume = 20.0f;
    public float sfxVolume = 20.0f;
    public bool fullscreen;

    void Awake()
    {
        // Create our singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }

        // Create our up to date list objects (not just memory locations )
        player_controller = new List<Controller_Player>();
        player_pawn = new List<Pawn_Player>();
        //players = new List<ControllerPlayer>();
        //enemies = new List<ControllerAI>();
    }

    void Start()
    {
        ActivateTitleScreenState();
    }

    #region

    public void ActivateTitleScreenState()
    {
        DeactivateAllStates();
        TitleScreenState.SetActive(true);
    }

    public void ActivateMainMenuScreenState()
    {
        DeactivateAllStates();
        MainMenuScreenState.SetActive(true);
    }

    public void ActivateOptionsMenuScreenState()
    {
        DeactivateAllStates();
        OptionsMenuScreenState.SetActive(true);
    }

    public void ActivateCreditsMenuScreenState()
    {
        DeactivateAllStates();
        CreditsMenuScreenState.SetActive(true);
    }

    public void ActivateStartGameMenuScreenState()
    {
        DeactivateAllStates();
        StartGameMenuScreenState.SetActive(true);
    }

    public void ActivateGameplayState()
    {
        DeactivateAllStates();
        GameplayState.SetActive(true);
        GameplayState.GetComponent<GameplayManager>().StartGame();
    }

    public void ActivateGameOverScreenState()
    {
        DeactivateAllStates();
        GameOverScreenState.SetActive(true);
    }

    public void ActivateWinScreenState()
    {
        DeactivateAllStates();
        WinScreenState.SetActive(true);
    }

    public void DeactivateAllStates()
    {
        TitleScreenState.SetActive(false);
        MainMenuScreenState.SetActive(false);
        OptionsMenuScreenState.SetActive(false);
        CreditsMenuScreenState.SetActive(false);
        StartGameMenuScreenState.SetActive(false);
        GameplayState.SetActive(false);
        GameOverScreenState.SetActive(false);
        WinScreenState.SetActive(false);
    }

    #endregion

    public void SetParent( GameObject childObject )
    {
        childObject.transform.parent = GameplayState.transform;
        GameplayState.GetComponent<GameplayManager>().myChildren.Add( childObject );
    }
}

using UnityEngine;
[RequireComponent(typeof(Collider))]

public class WinTrigger : MonoBehaviour
{
    public GameplayManager gameplayManager;
    private Collider _collider;

    public void Start()
    {
        _collider = GetComponent<Collider>();
        _collider.isTrigger = true;
        gameplayManager = GameManager.instance.GameplayState.gameObject.GetComponent<GameplayManager>();
    }

    public void OnTriggerEnter( Collider other )
    {
        // Get the other objects pawn component
        Pawn_Player otherPawn = other.GetComponent<Pawn_Player>();
        // If it has one:
        if (otherPawn != null)
        {
            gameplayManager.WinGame();
        }
    }
}

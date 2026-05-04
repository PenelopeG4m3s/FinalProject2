using UnityEngine;

public class Interactable_Lock : Interactable
{
    public Lock mylock;

    public override void Interact()
    {
        if ( Time.time >= nextInteractTime )
        {
            if (mylock != null)
            {
                mylock.Interact( pawn );
                nextInteractTime = Time.time + ( 1/interactRate );
            }
        }
    }
}
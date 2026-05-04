using UnityEngine;

public class Interactable_Pickup : Interactable
{
    public Pickup pickup;

    public override void Interact()
    {
        if ( Time.time >= nextInteractTime )
        {
            if (pickup != null)
            {
                pickup.Interact( pawn );
                nextInteractTime = Time.time + ( 1/interactRate );
            }
        }
    }
}
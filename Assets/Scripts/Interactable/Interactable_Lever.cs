using UnityEngine;

public class Interactable_Lever : Interactable
{
    public Lever lever;

    public override void Interact()
    {
        if ( Time.time >= nextInteractTime )
        {
            if (lever != null)
            {
                lever.Interact();
                nextInteractTime = Time.time + ( 1/interactRate );
            }
        }
    }
}
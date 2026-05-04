using UnityEngine;

[RequireComponent (typeof(Collider))]
public abstract class Pickup : MonoBehaviour
{
    public GameObject itemPrefab;
    private Interactable interactable;
    public AudioClip pickupSound;
    public AudioManage audioManage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public virtual void Start()
    {
        // Set our collider to be a trigger
        Collider theCollider = GetComponent<Collider>();
        theCollider.isTrigger = true;
        Interactable interactable = GetComponent<Interactable>();
        AudioManage audioManage = GetComponent<AudioManage>();
    }

    public virtual void Interact( Pawn_Player pawn )
    {
        if ( pawn.inventoryManager != null )
        {
            if (pawn.inventoryManager.OpenItemSpot())
            {
                // Add item
                pawn.inventoryManager.Add( itemPrefab );

                // Destroy this object
                Destroy(gameObject);

                // Clear the pawns interactable
                if (interactable != null)
                {
                    interactable.ClearSelected();
                }

                // Play the sound
                if ( pickupSound != null && audioManage != null )
                {
                    audioManage.PlayAudio( pickupSound );
                }
            }
        }
    }
}
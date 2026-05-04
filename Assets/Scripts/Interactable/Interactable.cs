using UnityEngine;

[RequireComponent (typeof(Collider))]
public abstract class Interactable : MonoBehaviour
{
    [HideInInspector] public bool isSelected;
    [HideInInspector] public Pawn_Player pawn;
    [HideInInspector] public float nextInteractTime;
    public float interactRate;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public virtual void Start()
    {
        // Set our collider to be a trigger
        Collider theCollider = GetComponent<Collider>();
        theCollider.isTrigger = true;
    }

    // Update is called once per frame
    public virtual void Update() {}

    public virtual void OnTriggerEnter( Collider other )
    {
        // TODO: Check the other object has a InventoryManager
        Pawn_Player pawnPlayer = other.GetComponent<Pawn_Player>();

        if (pawnPlayer != null)
        {
            isSelected = true;
            pawnPlayer.interactable = GetComponent<Interactable>();
            pawn = other.GetComponent<Pawn_Player>();
        }
    }

    public virtual void OnTriggerExit( Collider other )
    {
        ClearSelected();
    }

    public virtual void ClearSelected()
    {
        if (pawn != null)
        {
            isSelected = false;
            pawn.interactable = null;
            pawn = null;
        }
    }

    public virtual void Interact() {}
}

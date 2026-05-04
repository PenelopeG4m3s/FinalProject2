using UnityEngine;

public class Lock : MonoBehaviour
{
    private Interactable interactable;
    public Door door;
    public Item_Key myKey;

    public void Interact( Pawn_Player pawn )
    {
        // TODO: Check for key
        InventoryManager inventoryManager = pawn.GetComponent<InventoryManager>();

        if ( inventoryManager.inventory[pawn.selectedItem].myName == myKey.myName )
        {
            // Open the door
            door.Open();

            // Remove the item from the inventory
            inventoryManager.Remove(pawn.selectedItem);

            // Destroy this object
            Destroy(gameObject);
        }
    }
}
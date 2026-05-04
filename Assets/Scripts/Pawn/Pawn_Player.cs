using UnityEngine;

public class Pawn_Player : Pawn
{
    [HideInInspector] public InventoryManager inventoryManager;
    [HideInInspector] public int selectedItem;
    public Interactable interactable = null;
    //public GameObject cameraLookAt;

    public override void Start()
    {
        // Save my pawn in my GameManager
        GameManager.instance.player_pawn.Add(this);

        // Get the item manager component
        inventoryManager = GetComponent<InventoryManager>();

        // Do what all pawns do
        base.Start();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        // Remove my pawn from the GameManager list
        GameManager.instance.player_pawn.Remove(this);
    }

    public override void Move( Vector3 directionToMove, float moveSpeed )
    {
        mover.Move( directionToMove, moveSpeed );
    }

    public override void Rotate( Vector3 directionToRotate, float turnSpeed )
    {
        mover.Rotate( directionToRotate, turnSpeed );
    }

    public override void RotateTowards( Vector3 position, float turnSpeed )
    {
        mover.RotateTowards( position, turnSpeed );
    }

    public override void Use()
    {
        Item item = inventoryManager.inventory[selectedItem];

        if (item != null)
        {
            // Check what type it is
            switch(item.myType)
            {

                // Gun
                case ItemType.Gun:
                    item.gameObject.GetComponent<Item_Gun>().Shoot();
                    //Debug.Log("Your Item is a gun");
                break;

                // Consumable
                case ItemType.Consumable:
                    //Debug.Log("Your Item is a consumable");
                    item.gameObject.GetComponent<Item_Consumable>().Use();
                break;

            }
        } else {
            //Debug.Log("You have no Item");
        }
    }

    public override void Reload()
    {
        Item item = inventoryManager.inventory[selectedItem];

        if (item != null)
        {
            if (item.myType == ItemType.Gun)
            {
                item.gameObject.GetComponent<Item_Gun>().Reload();
            }

        }
    }

    public override void Interact()
    {
        if (interactable != null)
        {
            interactable.Interact();
        }
    }
}
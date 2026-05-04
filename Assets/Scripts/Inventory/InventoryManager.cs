using UnityEngine;
using System.Collections;

public class InventoryManager : MonoBehaviour
{
    //[HideInInspector] public Item[] inventory = new Item[] {};
    public Item[] inventory;
    public Transform[] inventorySlots;
    public int inventorySize = 5;
    private Pawn_Player pawn;
    [HideInInspector] public Health health;
    //public Vector3[] patrolPath = new Vector3[] {};

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pawn = GetComponent<Pawn_Player>();
        health = pawn.GetComponent<Health>();
        inventory = new Item[ inventorySize ];
    }

    public void Add( GameObject prefab )
    {
        // Make sure the current item slot is empty
        if ( inventory[pawn.selectedItem] == null )
        {
            // Create the item
            Item tempItem = SpawnItem( prefab );
            tempItem.inventoryManager = gameObject.GetComponent<InventoryManager>();
            tempItem.mySpot = pawn.selectedItem;
            // Set it to the item thing
            tempItem.transform.parent = inventorySlots[pawn.selectedItem];
            tempItem.transform.position = inventorySlots[pawn.selectedItem].position;
            tempItem.transform.rotation = inventorySlots[pawn.selectedItem].rotation;
            // Set the item thing for the inventory
            inventory[pawn.selectedItem] = tempItem;
        }
    }

    public void Remove( int spot )
    {
        Destroy(inventory[ spot ].gameObject);
        inventory[spot] = null;
    }

    public int HasItem( Item item )
    {
        for (int i = 0; i < inventorySize; i++)
        {
            if ( inventory[i] != null && inventory[i] == item )
            {
                return i;
            }
        }

        return -1;
    }

    public bool HasOpenSpot()
    {
        for (int i = 0; i < inventorySize; i++)
        {
            if (inventory[i] == null)
            {
                return true;
            }
        }
        return false;
    }

    public int OpenSpot()
    {
        for (int i = 0; i < inventorySize; i++)
        {
            if (inventory[i] == null)
            {
                return i;
            }
        }
        return 0;
    }

    public bool OpenItemSpot()
    {
        if ( inventory[pawn.selectedItem] != null )
        {
            return false;
        }

        return true;
    }

    Item SpawnItem( GameObject prefab )
    {
        GameObject tempItem = Instantiate<GameObject>( prefab, Vector3.zero, Quaternion.identity );
        return tempItem.GetComponent<Item>();
    }

    public void DeactivateInventorySlot()
    {
        for (int i = 0; i < inventorySize; i++)
        {
            inventorySlots[i].gameObject.SetActive(false);
        }
    }

    public void ActivateInventorySlot( int spot )
    {
        DeactivateInventorySlot();
        inventorySlots[ spot ].gameObject.SetActive(true);
    }
}
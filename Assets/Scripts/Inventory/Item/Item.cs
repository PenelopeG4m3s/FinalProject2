using UnityEngine;

public enum ItemType { Gun, Ammo, Consumable, Key };

public abstract class Item : MonoBehaviour
{
    [HideInInspector] public InventoryManager inventoryManager;
    [HideInInspector] public int mySpot;
    public ItemType myType = ItemType.Gun;
    public string myName;
}

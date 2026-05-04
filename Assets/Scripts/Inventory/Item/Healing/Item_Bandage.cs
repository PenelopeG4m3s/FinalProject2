using UnityEngine;

public class Item_Bandage : Item_Consumable
{
    public int healAmount;

    public override void Use()
    {
        //Debug.Log("A");
        Health health = inventoryManager.health;
        if (health.currentHealth <= health.maxHealth - healAmount)
        {
            health.Heal( healAmount );
            inventoryManager.Remove(mySpot);
        }
    }
}

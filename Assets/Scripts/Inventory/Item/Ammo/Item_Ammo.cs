using UnityEngine;

public class Item_Ammo : Item
{
    public int currentAmmo;
    public int maxAmmo;

    public virtual void Start()
    {
        currentAmmo = maxAmmo;
    }
}

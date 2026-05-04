using UnityEngine;
[System.Serializable]
public class Item_HandGun : Item_Gun
{
    public override void Shoot()
    {
        base.Shoot();
    }

    public override void SpawnBullets()
    {
        // instantiate the bullet at the muzzleLocation and rotation
        GameObject bulletObject = Instantiate<GameObject>( bulletPrefab, muzzleLocation.position, muzzleLocation.rotation );

        // Make the projectile remember who's its parent is
        bulletObject.GetComponent<Bullet>().parentPawn = inventoryManager.GetComponent<Pawn_Player>();
        GameManager.instance.SetParent(bulletObject);

        // Set the bullets damage
        bulletObject.GetComponent<Bullet>().damageDone = 10;

        // Push it forward
        Rigidbody rb = bulletObject.GetComponent<Rigidbody>();
        rb.AddForce(muzzleLocation.forward * shootForce * 100);

        // Play the sound
        if ( shootSound != null && audioManage != null )
        {
            audioManage.PlayAudio( shootSound );
        }
    }

    public override void Reload()
    {
        if ( Time.time >= nextShootTime )
        {
            for (int i = 0; i < inventoryManager.inventorySize; i++)
            {
                if (inventoryManager.inventory[i] != null)
                {
                    if (inventoryManager.inventory[i].GetComponent<Item_AmmoHandgun>() != null)
                    {
                        if ( (maxAmmo - currentAmmo != 0 ) && ( inventoryManager.inventory[i].GetComponent<Item_AmmoHandgun>().currentAmmo > 0 ) )
                        {
                            inventoryManager.inventory[i].GetComponent<Item_AmmoHandgun>().currentAmmo -= 1;
                            currentAmmo += 1;

                            if (inventoryManager.inventory[i].GetComponent<Item_AmmoHandgun>().currentAmmo == 0)
                            {
                                inventoryManager.Remove(i);
                            }

                            // Play the sound
                            if ( reloadSound != null && audioManage != null )
                            {
                                audioManage.PlayAudio( reloadSound );
                            }

                            nextShootTime = Time.time + ( 1/fireRate ); // Invert our fire rate to turn shots/second to seconds/shot
                        }
                    }
                }
            }
        }
    }
}
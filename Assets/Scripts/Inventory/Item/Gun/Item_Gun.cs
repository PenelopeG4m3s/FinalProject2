using UnityEngine;
[System.Serializable]
public class Item_Gun : Item
{
    public Transform muzzleLocation;
    public int currentAmmo;
    public int maxAmmo;
    public float fireRate;
    [HideInInspector] public float nextShootTime;
    public float reloadRate;
    [HideInInspector] public float nextReloadTime;
    public float shootForce;
    public GameObject bulletPrefab;
    public AudioClip shootSound;
    public AudioClip reloadSound;
    public AudioManage audioManage;

    public virtual void Start()
    {
        currentAmmo = 0;
    }

    public virtual void Shoot()
    {
        if ( Time.time >= nextShootTime )
        {
            if ( currentAmmo > 0 )
            {
                SpawnBullets();

                // Subtract ammo
                currentAmmo -= 1;
                currentAmmo = Mathf.Clamp( currentAmmo, 0, maxAmmo );
                
                nextShootTime = Time.time + ( 1/fireRate ); // Invert our fire rate to turn shots/second to seconds/shot
            }
        }
    }

    public virtual void SpawnBullets()
    {
        // instantiate the bullet at the muzzleLocation and rotation
        GameObject bulletObject = Instantiate<GameObject>( bulletPrefab, muzzleLocation.position, muzzleLocation.rotation );

        // Make the projectile remember who's its parent is
        bulletObject.GetComponent<Bullet>().parentPawn = inventoryManager.GetComponent<Pawn_Player>();
        GameManager.instance.SetParent(bulletObject);

        // Push it forward
        Rigidbody rb = bulletObject.GetComponent<Rigidbody>();
        rb.AddForce(muzzleLocation.forward * shootForce * 100);

        // TODO: Play the sound
    }

    public virtual void Reload() {}
}

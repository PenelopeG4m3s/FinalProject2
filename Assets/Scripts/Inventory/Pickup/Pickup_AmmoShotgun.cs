using UnityEngine;

public class Pickup_AmmoShotgun : Pickup
{
    public bool mustSpawn;

    public override void Start()
    {
        base.Start();
        if (!mustSpawn)
        {
            if (UnityEngine.Random.Range(0, 4 ) > 1)
            {
                Destroy(gameObject);
            }
        }
    }
}
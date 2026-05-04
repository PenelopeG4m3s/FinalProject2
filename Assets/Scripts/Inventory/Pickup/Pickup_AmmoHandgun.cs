using UnityEngine;

public class Pickup_AmmoHandgun : Pickup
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
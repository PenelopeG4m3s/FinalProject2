using UnityEngine;
[RequireComponent(typeof(Collider))]

public class DamageOtherOnOverlap : MonoBehaviour
{
    private float damageDone;
    private Collider _collider;
    private Bullet bullet;
    public AudioClip impactSound;
    public AudioManage audioManage;

    public void Start()
    {
        _collider = GetComponent<Collider>();
        _collider.isTrigger = true;
        bullet = GetComponent<Bullet>();
        if (bullet != null)
        {
            damageDone = bullet.damageDone;
        }
        AudioManage audioManage = GetComponent<AudioManage>();
    }

    public void OnTriggerEnter( Collider other )
    {
        // Get the other objects health component
        Health otherHealth = other.GetComponent<Health>();
        // If it has one:
        if (otherHealth != null)
        {
            Debug.Log("take damage");
            otherHealth.TakeDamage( damageDone );
        }

        // Play the sound
        if ( impactSound != null && audioManage != null )
        {
            audioManage.PlayAudio( impactSound );
        }

        // Destroy this projectile
        Destroy(gameObject);
    }
}

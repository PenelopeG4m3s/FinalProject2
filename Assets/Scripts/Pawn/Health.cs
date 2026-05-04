using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;
    public AudioClip damageSound;
    public AudioClip dieSound;
    public AudioClip healSound;
    public AudioManage audioManage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Pawn start max health
        currentHealth = maxHealth;
        AudioManage audioManage = gameObject.GetComponent<AudioManage>();
    }

    public void TakeDamage ( float amount )
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp( currentHealth, 0, maxHealth );
        CheckForDeath();
        // Play the sound
        if ( damageSound != null && audioManage != null )
        {
            audioManage.PlayAudio( damageSound );
        }
    }

    public void Heal ( float amount )
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp( currentHealth, 0, maxHealth );
        CheckForDeath();
        // Play the sound
        if ( healSound != null && audioManage != null )
        {
            Debug.Log("Heal sound should play");
            audioManage.PlayAudio( healSound );
        }
    }

    public void Die ()
    {
        Destroy(gameObject);
        Debug.Log("Die");
        // Play the sound
        if ( dieSound != null && audioManage != null )
        {
            audioManage.PlayAudio( dieSound );
        }
    }

    public void CheckForDeath()
    {
        if ( currentHealth <= 0 )
        {
            Die();
        }
    }
}

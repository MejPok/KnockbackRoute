using UnityEngine;

public class DamageArea : MonoBehaviour
{
    public int damageAmount = 10;
    public float damageInterval = 1f;

    float damageTimer;

    private void Update()
    {
        damageTimer += Time.deltaTime;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerCorruptionHp playerCorruptionHp = collision.GetComponent<PlayerCorruptionHp>();
            if (playerCorruptionHp != null)
            {
                if(damageTimer >= damageInterval)
                {
                    damageTimer = 0f;
                    playerCorruptionHp.DealDamage(damageAmount);
                }
            }
        }
    }
}

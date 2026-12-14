using Assets.Code.Player;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float TTL;
    float ttl;

    private void Update()
    {
        ttl += Time.deltaTime;
        if(ttl >= TTL)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.transform.CompareTag("Player"))
        {
            collision.transform.GetComponent<PlayerHealth>().DealDamage(10);
            Destroy(gameObject);
        }
    }

}

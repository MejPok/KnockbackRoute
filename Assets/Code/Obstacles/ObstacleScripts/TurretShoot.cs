using UnityEngine;

public class TurretShoot : MonoBehaviour
{
    Transform player;
    public GameObject bulletprefab;

    public float shootCd;
    float cdTimer;
    public float bulletSpeed;
    public float shootDistance;

    public bool CanSeePlayer;
    private void Start()
    {
        player = PlayerShoot.Instance.transform;
    }
    void Update()
    {
        RotateTurret();

        Vector2 direction = (player.position - transform.position).normalized;

        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = false;

        RaycastHit2D[] hits = new RaycastHit2D[10];

        int hitCount = Physics2D.Raycast(
            transform.position,
            direction,
            filter,
            hits,
            shootDistance
        );

        CanSeePlayer = false;

        for (int i = 0; i < hitCount; i++)
        {
            if (hits[i].collider.GetComponentInParent<PlayerShoot>() != null)
            {
                CanSeePlayer = true;
                break;
            }
        }

        Debug.DrawRay(
            transform.position,
            direction * shootDistance,
            CanSeePlayer ? Color.green : Color.red
        );


        cdTimer += Time.deltaTime;
        if (cdTimer >= shootCd && CanSeePlayer)
        {
            ShootBullet();
            cdTimer = 0;
        }
    }

    void ShootBullet()
    {
        Debug.Log("Turret shoots");
        Vector2 direction = player.position - transform.position;

        var bullet = Instantiate(bulletprefab, transform.position, transform.rotation);

        Vector2 directionForce = ((Vector2)player.position - (Vector2)transform.position).normalized;
        bullet.GetComponent<Rigidbody2D>().AddForce(directionForce * bulletSpeed);

    }

    void RotateTurret()
    {
        Vector2 direction = player.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion desired = Quaternion.Euler(0f, 0f, angle);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, desired, 360f * Time.deltaTime);
    }
}

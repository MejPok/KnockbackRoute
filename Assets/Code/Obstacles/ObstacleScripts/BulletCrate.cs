using Assets.Code.Cavas.Shop;
using UnityEngine;

public class BulletCrate : MonoBehaviour
{
    public int bulletAmount;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {

            BulletGain bulletUpgrade = (BulletGain)UpgradesManager.Instance.FindRightItem("BulletGain");
            if (bulletUpgrade != null)
            {
                PlayerShoot.Instance.GetComponent<BulletInventory>().NormalBulletsCount += (int)((bulletAmount) * bulletUpgrade.BulletGainIncreasePercentage);

            }
            else
            {
                PlayerShoot.Instance.GetComponent<BulletInventory>().NormalBulletsCount += (int)(bulletAmount);
            }

            collision.collider.GetComponentInParent<Rigidbody2D>().linearVelocity = PlayerShoot.Instance.lastVelocity;


            Destroy(gameObject);
        }
    }
}

using Assets.Code.Cavas.Shop;
using UnityEngine;

public class BulletCrate : MonoBehaviour
{
    public int bulletAmount;
    public GameObject popupPrefab;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            var newPopup = Instantiate(popupPrefab, transform.position, Quaternion.identity);
            BulletGain bulletUpgrade = (BulletGain)UpgradesManager.Instance.FindRightItem("BulletGain");

            if (bulletUpgrade != null)
            {
                PlayerShoot.Instance.GetComponent<BulletInventory>().NormalBulletsCount += (int)((bulletAmount) * bulletUpgrade.BulletGainIncreasePercentage);
                newPopup.GetComponent<TextPopup>().text = (int)((bulletAmount) * bulletUpgrade.BulletGainIncreasePercentage) + "";

            }
            else
            {
                PlayerShoot.Instance.GetComponent<BulletInventory>().NormalBulletsCount += (int)(bulletAmount);
                newPopup.GetComponent<TextPopup>().text = (int)(bulletAmount) + "";
                Debug.Log("Bullet gain upgrade wasnt found");
            }

            collision.collider.GetComponentInParent<Rigidbody2D>().linearVelocity = PlayerShoot.Instance.lastVelocity;


            Destroy(gameObject);
        }
    }
}

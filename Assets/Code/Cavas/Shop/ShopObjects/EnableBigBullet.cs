using UnityEngine;

[CreateAssetMenu(menuName = "Shop/Enable Big Bullet")]
public class EnableBigBullet  : ShopItem
{
    public override void BoughtItem()
    {
        base.BoughtItem();
        PlayerShoot.Instance.GetComponent<UpgradesPlayerAction>().EnableBigBullet();

        
    }
}

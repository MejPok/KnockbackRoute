using UnityEngine;

[CreateAssetMenu(menuName = "Shop/Money Gain")]
public class MoneyGain : ShopItem
{
    public float MoneyGainIncreasePercentage = 1;
    public float IncreasePercentagePerlevel = 0.1f;
    public override void BoughtItem()
    {
        base.BoughtItem();
        MoneyGainIncreasePercentage = 1 + itemLevel * IncreasePercentagePerlevel;

    }

    public int MoneyAfterUpgrade(int moneyBefore)
    {
        return (int)(moneyBefore * MoneyGainIncreasePercentage);
    }
}

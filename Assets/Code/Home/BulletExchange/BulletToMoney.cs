using Assets.Code.Cavas.Shop;
using TMPro;
using UnityEngine;

public class BulletToMoney : MonoBehaviour
{
    public TextMeshProUGUI moneyToBeGainedText;

    public TextMeshProUGUI availableBulletsToExchangeText;
    public TextMeshProUGUI errorMessageText;

    public int bulletsToBeExchanged = 1;

    public int MoneyToBeExchangedBullets;


    private void Update()
    {
        availableBulletsToExchangeText.text = PlayerShoot.Instance.GetComponent<BulletInventory>().NormalBulletsCount + "";
        moneyToBeGainedText.text = MoneyToBeExchangedBullets + "";
    }

    public void ExchangeBulletsToMoney()
    {
        PlayerShoot.Instance.GetComponent<BulletInventory>().NormalBulletsCount -= bulletsToBeExchanged;
        PlayerShoot.Instance.GetComponent<MoneyCount>().Money += MoneyToBeExchangedBullets;

        bulletsToBeExchanged = 0;

        InputChangedBullets(lastInput);
    }

    void calculateMoneyGain()
    {
        var item = (MoneyGain)UpgradesManager.Instance.FindRightItem("MoneyGain");
        if(item != null)
        {
            MoneyToBeExchangedBullets = item.MoneyAfterUpgrade(bulletsToBeExchanged);
        }
    }

    string lastInput;
    public void InputChangedBullets(string val)
    {
        lastInput = val;
        if(int.TryParse(val, out int parsedInt))
        {
            if(parsedInt <= PlayerShoot.Instance.GetComponent<BulletInventory>().NormalBulletsCount)
            {
                bulletsToBeExchanged = parsedInt;
                calculateMoneyGain();

            } else
            {
                errorMessageText.text = "Not enough bullets for this exchange";
                return;
            }
        } else
        {
            errorMessageText.text = "Invalid number";
            return;
        }
        errorMessageText.text = "";

    }
}

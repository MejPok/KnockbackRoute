using Assets.Code.Cavas.Shop;
using Assets.Code.Cavas.Shop.ShopObjects;
using System.Collections.Generic;
using UnityEngine;

public class BulletInventory : MonoBehaviour
{
    public List<BulletType> allBulletsType = new List<BulletType>();
    public List<BulletType> bulletsEnabled = new List<BulletType>();
    public List<float> bulletCooldowns = new List<float>();
    public bool limitedBulletsEnabled;

    [Header("Magazine")]

    public int NormalBulletsCount;
    public int OriginalMaxMagazineSize;
    public int MaxNormalBulletsCountInMagazine
    {
        get
        {
            if(UpgradesManager.Instance != null)
            {
                var item = (BulletCapacity)UpgradesManager.Instance.FindRightItem("BulletCapacity");
                return OriginalMaxMagazineSize + item.AdditionalBullets;

            } else
            {
                return OriginalMaxMagazineSize;

            }

        } 
    }

    public int NormalBulletsCountInMagazine;

    [Header("Reloading")]
    public bool Reloading;
    public float ReloadSpeed;
    float reloadTimer;

    ReloadCircle reloadCircle;

    void Update()
    {


        if (bulletsEnabled.Count > bulletCooldowns.Count)
        {
            bulletCooldowns.Add(0f);
        }

        for (int i = 0; i < bulletCooldowns.Count; i++)
        {
            if (bulletCooldowns[i] > 0f)
            {
                bulletCooldowns[i] -= Time.deltaTime;
            }
        }

        if (NormalBulletsCountInMagazine == 0)
        {
            Reloading = true;
        }
        else if (NormalBulletsCountInMagazine == MaxNormalBulletsCountInMagazine)
        {
            Reloading = false;
        }

        if (Reloading)
        {
            reloadTimer += Time.deltaTime;
            float setReloadSpeed = ReloadSpeed;

            if(UpgradesManager.Instance != null)
            {
                var item = (ReloadSpeed)UpgradesManager.Instance.FindRightItem("ReloadSpeed");
                setReloadSpeed -= item.ReloadSpeedDecrease;

            }
            reloadCircle.SetProgress(reloadTimer / setReloadSpeed);

            if (reloadTimer >= setReloadSpeed)
            {
                reloadTimer = 0;
                Reloading = false;

                if (FillMagazineWithNormalBullets())
                {
                    Debug.Log("Reloaded normally");

                }
                else
                {
                    Debug.LogWarning("Not enough bullets for a reload");

                }

            }
        } else
        {
            reloadCircle.SetProgress(0);

        }
    }

    public void RenewCooldown(BulletType bulletType)
    {
        int index = bulletsEnabled.IndexOf(bulletType);
        if (index >= 0 && index < bulletCooldowns.Count)
        {
            bulletCooldowns[index] = bulletType.CD;
        }
    }

    public bool IsBulletOnCooldown(BulletType bulletType)
    {
        int index = bulletsEnabled.IndexOf(bulletType);
        if (index >= 0 && index < bulletCooldowns.Count)
        {
            return bulletCooldowns[index] > 0f;
        }
        return false;
    }

    public bool EnoughNormalBullets(int requiredBullets)
    {
        if (!limitedBulletsEnabled || NormalBulletsCount >= requiredBullets)
        {
            return true;
        }

        return false;
    }

    public bool EnoughNormalBulletsInMagazine(int requiredBullets)
    {
        if (!limitedBulletsEnabled || NormalBulletsCountInMagazine >= requiredBullets)
        {
            return true;
        }

        return false;
    }

    public bool FillMagazineWithNormalBullets()
    {
        if (NormalBulletsCount > 0)
        {

            int perviousBulletsInMagazine = NormalBulletsCountInMagazine;

            NormalBulletsCountInMagazine = Mathf.Min(perviousBulletsInMagazine + NormalBulletsCount, MaxNormalBulletsCountInMagazine);

            NormalBulletsCount -= NormalBulletsCountInMagazine - perviousBulletsInMagazine;

            return true;

        }
        else
        {
            return false;
        }
    }

    public bool EnableNewBulletType(string bulletType)
    {
        foreach (BulletType bullet in allBulletsType)
        {
            if (bullet.bulletName == bulletType)
            {
                foreach (BulletType enabledBullet in bulletsEnabled)
                {
                    if (enabledBullet.bulletName == bulletType)
                    {
                        return false;
                    }
                }

                bool bulletFound = false;

                for (int i = 0; i < allBulletsType.Count; i++)
                {
                    if (allBulletsType[i].name == bulletType)
                    {
                        bulletsEnabled.Add(allBulletsType[i]);
                        bulletFound = true;
                    }

                }

                return bulletFound;
            }
        }
        return false;
    }

    private void Start()
    {
        reloadCircle = (ReloadCircle)FindAnyObjectByType(typeof(ReloadCircle));

    }
}

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.Code.Cavas.Shop.ShopObjects
{
    [CreateAssetMenu(menuName = "Shop/BulletCapacity")]
    class BulletCapacity : ShopItem
    {
        public int AdditionalBulletsPerLevel;
        public int AdditionalBullets;

        public override void BoughtItem()
        {
            base.BoughtItem();

            AdditionalBullets = AdditionalBulletsPerLevel * itemLevel;
        }
    }
}

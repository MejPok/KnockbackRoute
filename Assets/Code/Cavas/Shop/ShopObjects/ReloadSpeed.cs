using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.Code.Cavas.Shop.ShopObjects
{
    [CreateAssetMenu(menuName = "Shop/ReloadSpeed")]
    class ReloadSpeed : ShopItem
    {
        public float ReloadSpeedDecreasePerLevel;
        public float ReloadSpeedDecrease;

        public override void BoughtItem()
        { 
            base.BoughtItem();

            ReloadSpeedDecrease = ReloadSpeedDecreasePerLevel * itemLevel;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.Code.Cavas.Shop.ShopObjects
{
    [CreateAssetMenu(menuName = "Shop/LaserPointer")]

    class LaserPointer : ShopItem
    {
        public override void BoughtItem()
        {
            base.BoughtItem();
            DontShowThisProductAnymore = true;
        }
    }
}

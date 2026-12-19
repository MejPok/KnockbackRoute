using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Assets.Code.Cavas.Shop
{
    class UpgradesManager : MonoBehaviour
    {
        public static UpgradesManager Instance;

        public List<ShopItem> everyShopItem;

        public List<ShopItem> everyRunShopItem;

        private void Awake()
        {
            if(Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(this.gameObject);
            } else
            {
                Destroy(gameObject);
            }

            foreach(var item in everyShopItem)
            {
                everyRunShopItem.Add(Instantiate(item));
            }
        }

        public ShopItem FindRightItem(string itemName)
        {
            var item = everyRunShopItem.FirstOrDefault(item => item.itemName == itemName);
            if(item == null)
            {
                Debug.LogError($"Cannot find upgrad ewith the name {itemName}");
            }
            return item;
        }
    }
}

using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Assets.Code.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        public int Hp;
        public int maxHp;

        public float regenCooldown;
        float healTimer;
        public Image canvasLowHpEffect;

        CorruptionDamageDealer corruptionDamage;

        private void Start()
        {
            corruptionDamage = GetComponent<CorruptionDamageDealer>();
        }

        void Update()
        {
            if (SceneManager.GetActiveScene().name == "HomeScene")
            {
                return;
            }

            if (Hp != maxHp && !corruptionDamage.InsideCorruption)
            {
                healTimer += Time.deltaTime;
                if (healTimer >= regenCooldown)
                {
                    healTimer = 0;
                    Hp += 1;
                }
            }


            if (canvasLowHpEffect != null)
            {
                canvasLowHpEffect.color = new Color(1, 0, 0, 1 - HpPercentage());

            }
            else
            {
                var objekty = FindObjectsByType(typeof(Image), FindObjectsSortMode.None);
                foreach (var obj in objekty)
                {
                    if (obj.name == "LowHpEffectImage")
                    {
                        canvasLowHpEffect = obj.GetComponent<Image>();
                    }
                }

                Debug.Log("canvas low hp effect is null");
            }

        }

        public void DealDamage(int damage)
        {
            Hp -= damage;

            if (Hp <= 0)
            {
                RespawnScreen.Instance.PlayerDead();
            }

        }

        public float HpPercentage()
        {
            return (float)Hp / (float)maxHp;
        }

    }
}

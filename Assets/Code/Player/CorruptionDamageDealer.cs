using Assets.Code.Player;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CorruptionDamageDealer : MonoBehaviour
{

    public bool InsideCorruption;

    public float damageMultiplier;
    public float damageSpeed;
    float fulltimeInCorruption;
    float timeInCorruption;
    PlayerHealth pHp;
    private void Start()
    {
        pHp = GetComponent<PlayerHealth>();
    }
    void Update()
    {
        
        if (InsideCorruption)
        {
            fulltimeInCorruption += Time.deltaTime;
            timeInCorruption += Time.deltaTime;

            if(timeInCorruption >= damageSpeed)
            {
                timeInCorruption = 0;
                pHp.DealDamage((int)(fulltimeInCorruption * damageMultiplier));
            }

        } else
        {
            fulltimeInCorruption = 0;
            timeInCorruption = 0;
        }

       
    }



}

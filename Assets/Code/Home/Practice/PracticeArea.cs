using TMPro;
using UnityEngine;

public class PracticeArea : MonoBehaviour
{
    public bool playerPracticing = false;
    public float personalBestTime = -1;
    public float speedrunTime = 0;
    bool timingSpeedrun;
    public TextMeshProUGUI speedrunTimes;

    PlayerHook pHook;
    PlayerShoot pShoot;

    private void Start()
    {
        if (!PlayerPrefs.HasKey("practicePB"))
        {
            PlayerPrefs.SetFloat("practicePB", -1);
        }

        personalBestTime = PlayerPrefs.GetFloat("practicePB");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            if(pShoot == null)
            {
                pShoot = (collision.transform.GetComponent<PlayerShoot>() != null ) ? collision.transform.GetComponent<PlayerShoot>() : collision.transform.parent.GetComponent<PlayerShoot>();

            }
            if(pHook == null)
            {
                pHook = (collision.transform.GetComponent<PlayerHook>() != null) ? collision.transform.GetComponent<PlayerHook>() : collision.transform.parent.GetComponent<PlayerHook>();
            }
            Practicing(true);
            StartTiming();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            if (pShoot == null)
            {
                pShoot = (collision.transform.GetComponent<PlayerShoot>() != null) ? collision.transform.GetComponent<PlayerShoot>() : collision.transform.parent.GetComponent<PlayerShoot>();

            }
            if (pHook == null)
            {
                pHook = (collision.transform.GetComponent<PlayerHook>() != null) ? collision.transform.GetComponent<PlayerHook>() : collision.transform.parent.GetComponent<PlayerHook>();
            }

            Practicing( false);
            StopTiming();
        }
    }

    void Practicing(bool practicing)
    {
        playerPracticing = practicing;
        pShoot.PracticingMovement = practicing;
        pHook.unlimitedHook = practicing;
    }


    public void StartTiming()
    {
        timingSpeedrun = true;
        speedrunTime = 0f;
    }

    public void StopTiming()
    {
        timingSpeedrun = false;
        if(speedrunTime < personalBestTime || personalBestTime == -1)
        {
            personalBestTime = speedrunTime;
            PlayerPrefs.SetFloat("personalPB", personalBestTime);
        }
    }

    private void Update()
    {
        if (timingSpeedrun)
        {
            speedrunTime += Time.deltaTime;
        }

        speedrunTimes.text = $"Practice range \r\n PB: {personalBestTime} \r\n Timer: {speedrunTime}";
    }
}

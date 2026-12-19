using UnityEngine;

public class TriggerExchangeArea : MonoBehaviour
{
    public bool PlayerInside = false;
    public GameObject exchangeScreen;

    private void Update()
    {
        exchangeScreen.SetActive(PlayerInside);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerInside = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerInside = false;
        }
    }

    
}

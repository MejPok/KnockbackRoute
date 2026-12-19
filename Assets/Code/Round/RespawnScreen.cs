using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RespawnScreen : MonoBehaviour
{
    public static RespawnScreen Instance;
    public GameObject respawnScreen;
    public TextMeshProUGUI seedText;

    void Awake()
    {
        Instance = this;
        respawnScreen.SetActive(false);

    }

    public void PlayerDead()
    {
        Time.timeScale = 0;
        respawnScreen.SetActive(true);

        seedText.text = "Failed on Seed: " + RoomGenerator.Instance.gameObject.GetComponent<RoomDecider>().CurrentSeed;
    }

    public void Respawn()
    {
        DestroyPersistentObjects();
        Debug.Log("destroying perm objects");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    public void DestroyPersistentObjects()
    {
        GameObject temp = new GameObject("Temp");
        DontDestroyOnLoad(temp);

        Scene scene = temp.scene;

        foreach (GameObject obj in scene.GetRootGameObjects())
        {
            if (obj != temp)
                Destroy(obj);
        }

        Destroy(temp);
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class CreateRun : MonoBehaviour
{
    public int Difficulty;
    public int NumberOfRooms;
    public void CreateRunSetup()
    {
        PlayerShoot.Instance.transform.position = new Vector2(0, 1);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

    }
}

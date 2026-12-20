using UnityEngine;

public class StaleCanvas : MonoBehaviour
{
    public static bool alreadyExisting;
    void Start()
    {
        if (!StaleCanvas.alreadyExisting)
        {
            DontDestroyOnLoad(this.gameObject);
            StaleCanvas.alreadyExisting = true;

        } else
        {
            Destroy(this.gameObject);
        }
    }

    private void OnDestroy()
    {
        alreadyExisting = false;
    }
}

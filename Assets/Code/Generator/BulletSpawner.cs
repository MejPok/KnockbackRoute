using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public float crateSpawnChance = 0.1f;
    public GameObject bulletCrate;

    public void SpawnCratesOnMap(Transform roomRoot)
    {
        for(int i = 0; i < roomRoot.childCount; i++)
        {
            var room = roomRoot.GetChild(i);
            Transform entry = room.Find("Entry");

            if(entry != null)
            {
                if(Random.Range(1, 100) <= crateSpawnChance * 100)
                {
                    Instantiate(bulletCrate, entry.position, Quaternion.identity);
                } else
                {
                    continue;
                }
            }
        }
    }
}

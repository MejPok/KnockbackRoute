using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class DestroyManager : MonoBehaviour
{
    public static DestroyManager instance;
    private void Start()
    {
        instance = this;

    }
    public List<GameObject> objectsToDestroy = new();
    
    public void DestroyTutorialObjects()
    {
        foreach(var obj in objectsToDestroy)
        {
            Destroy(obj);
        }
    }
}

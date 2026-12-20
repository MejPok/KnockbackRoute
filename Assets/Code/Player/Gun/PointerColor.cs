using Assets.Code.Cavas.Shop;
using UnityEngine;

public class PointerColor : MonoBehaviour
{
    public bool LaserPointer;

    public GameObject classicalPointer;
    public GameObject laserPointer;

    private void Update()
    {
        if(UpgradesManager.Instance != null)
        {
            var item = UpgradesManager.Instance.FindRightItem("LaserPointer");
            if (item != null)
            {
                LaserPointer = (item.itemLevel == 1);
            }

            if (LaserPointer)
            {
                classicalPointer.SetActive(false);
                laserPointer.SetActive(true);

            }
            else
            {
                classicalPointer.SetActive(true);
                laserPointer.SetActive(false);

            }
        }
    }


}

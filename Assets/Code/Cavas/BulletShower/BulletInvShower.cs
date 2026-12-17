using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BulletInvShower : MonoBehaviour
{
    public TextMeshProUGUI bulletCountText;
    BulletInventory bulletInv;
    private void Start()
    {
        bulletInv = PlayerShoot.Instance.gameObject.GetComponent<BulletInventory>();
    }
    [SerializeField] private Image bulletIconPrefab;
    [SerializeField] private Transform iconContainer;
    [SerializeField] private Color loadedColor = Color.white;
    [SerializeField] private Color emptyColor = new(1f, 1f, 1f, 0.2f);

    private Image[] icons;
    private int displayedCapacity = -1;

    private void Update()
    {
        if (displayedCapacity != bulletInv.MaxNormalBulletsCountInMagazine)
            CreateIcons();

        for (int i = 0; i < icons.Length; i++)
            icons[i].color = i < bulletInv.NormalBulletsCountInMagazine ? loadedColor : emptyColor;

        bulletCountText.text = "" + bulletInv.NormalBulletsCount;
    }

    private void CreateIcons()
    {
        foreach (Transform child in iconContainer)
            Destroy(child.gameObject);

        icons = new Image[bulletInv.MaxNormalBulletsCountInMagazine];

        for (int i = 0; i < icons.Length; i++)
            icons[i] = Instantiate(bulletIconPrefab, iconContainer);

        displayedCapacity = bulletInv.MaxNormalBulletsCountInMagazine;
    }




}

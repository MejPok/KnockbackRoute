using Assets.Code.Player;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BulletInventory))]

public class PlayerShoot : MonoBehaviour
{
    public static PlayerShoot Instance;
    float bigBulletSize = 2f;

    public float linearDamping = 0.1f;
    [SerializeField] float bulletSpawnDistance = 0.6f;
    [SerializeField] public float maxVelocity = 4f;

    [SerializeField] bool enableVelocityBoost = true;
    [SerializeField, Range(0f, 1f)] float nearMaxSpeedThreshold = 0.9f;

    public Vector2 lastVelocity;
    BulletInventory bulletInventory;
    Rigidbody2D rb;
    public Vector2 aimDirection;
    [SerializeField] public float temporaryVelocityBoost;

    void Awake()
    {
        if(Instance != null)
        {
            Debug.Log("Player shoot isntance is empty");
            Destroy(this.gameObject);
            return;
        }
        Instance = this;

        SceneManager.activeSceneChanged += SceneManager_activeSceneChanged;
    }

    private void SceneManager_activeSceneChanged(Scene arg0, Scene arg1)
    {
        Debug.Log("set pos");
        transform.position = new Vector2(0, 1);
        GetComponent<CorruptionDamageDealer>().InsideCorruption = false;
        GetComponent<PlayerHealth>().Hp = GetComponent<PlayerHealth>().maxHp;
        bulletInventory = GetComponent<BulletInventory>();

        if(arg0.name == "Main Screem")
        {
            bulletInventory.NormalBulletsCount = 50;
        }

        if(bulletInventory.NormalBulletsCount < 20)
        {
            bulletInventory.NormalBulletsCount = 20;
        }
    }

    void Start()
    {
        DontDestroyOnLoad(gameObject);
        rb = GetComponent<Rigidbody2D>();
        bulletInventory = GetComponent<BulletInventory>();

    }

    public float bigBuleltHoldTime = 3f;
    float bigBulletHoldTimer;

    public bool PracticingMovement;
    public bool ManualMovement;
    
    void Update()
    {
        Debug.Log("Player is alive");
        RotatePlayer();

        SpeedControl();

        if(SceneManager.GetActiveScene().name == "HomeScene")
        {
            ManualMovement = !PracticingMovement;
            bulletInventory.limitedBulletsEnabled = false;
            
        }
        else if(SceneManager.GetActiveScene().name != "HomeScene")
        {
            ManualMovement = false;
            bulletInventory.limitedBulletsEnabled = true;

        }


        foreach (var bulletType in bulletInventory.bulletsEnabled)
        {
            if (bulletType.bulletName == "Big Bullet") //charging mechanism
            {
                if (Keyboard.current[bulletType.shootKey].isPressed) 
                {
                    bigBulletHoldTimer += Time.deltaTime;
                    GetComponentInChildren<ChargeRing>().SetCharge(bigBulletHoldTimer / bigBuleltHoldTime);
                    if (bigBulletHoldTimer >= bigBuleltHoldTime && !bulletInventory.IsBulletOnCooldown(bulletType))
                    {
                        bigBulletHoldTimer = 0;
                        GetComponentInChildren<ChargeRing>().SetCharge(bigBulletHoldTimer / bigBuleltHoldTime);

                        if (ConsumeBullets(bulletType))
                        {
                            Shoot(bulletType);
                        }

                    }

                    break;
                }
                else
                {
                    bigBulletHoldTimer = 0;
                    GetComponentInChildren<ChargeRing>().SetCharge(bigBulletHoldTimer / bigBuleltHoldTime);

                }

                continue;
            }



            if (Keyboard.current != null && Keyboard.current[bulletType.shootKey].wasPressedThisFrame && !bulletInventory.IsBulletOnCooldown(bulletType))
            {
                if (ConsumeBullets(bulletType))
                {
                    Shoot(bulletType);
                    GetComponent<Animator>().SetTrigger("Shoot");
                }
            }
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            TryReloading();
        }

        rb.linearDamping = linearDamping;
        if(linearDamping > 0.1)
        {
            linearDamping -= Time.deltaTime * 2;
            if(linearDamping <= 0.1)
            {
                linearDamping = 0.1f;
            }
        }
    }

    public void TryReloading()
    {
        bulletInventory.Reloading = true;
    }

    public bool ConsumeBullets(BulletType bulletType)
    {
        if (!bulletInventory.limitedBulletsEnabled)
        {
            return true;
        }

        if (!bulletInventory.EnoughNormalBulletsInMagazine(bulletType.numberOfBulletsRequested) || bulletInventory.Reloading)
        {
            return false;
        }

        bulletInventory.NormalBulletsCountInMagazine -= bulletType.numberOfBulletsRequested;
        bulletInventory.RenewCooldown(bulletType);

        return true;
    }

    void RotatePlayer()
    {
        if (Mouse.current == null || Camera.main == null)
        {
            return;
        }

        var mousePos = Mouse.current.position.ReadValue();
        var worldMousePos = Camera.main.ScreenToWorldPoint(mousePos);

        aimDirection = (Vector2)worldMousePos - (Vector2)transform.position;
        if (aimDirection.sqrMagnitude > 0f)
        {
            aimDirection.Normalize();
            transform.up = aimDirection;
        }
    }

    void Shoot(BulletType bulletType)
    {
        if (bulletType.bulletPrefab == null || aimDirection.sqrMagnitude == 0f)
        {
            return;
        }

        Vector3 spawnPosition = transform.position + (Vector3)(aimDirection * bulletSpawnDistance);
        GameObject bullet = Instantiate(bulletType.bulletPrefab, spawnPosition, transform.rotation);
        bullet.transform.localScale *= bulletType.sizeMultiplier;

        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();

        if (bulletRb == null)
        {
            Debug.LogError("Bullet prefab must have a Rigidbody2D.");
            Destroy(bullet);
            return;
        }

        bulletRb.linearVelocity = aimDirection * bulletType.bulletSpeed;
        Destroy(bullet, bulletType.lifetime);

        var particle = Instantiate(bulletType.ParticleSystem, bullet.transform.position, bullet.transform.rotation);
        Destroy(particle, bulletType.ParticleSystem.GetComponent<ParticleSystem>().main.duration);

        if (bulletType.enableScreenShake)
        {
            CreateScreenShake(bulletType);
        }



        if (enableVelocityBoost && rb.linearVelocity.magnitude >= maxVelocity * nearMaxSpeedThreshold)
        {
            temporaryVelocityBoost += bulletType.velocityBoostPerShot;
        }

        rb.AddForce(-aimDirection * bulletType.RecoilImpulse, ForceMode2D.Impulse);

        SpeedControl();
    }

    void SpeedControl()
    {

        float currentMaxVelocity = maxVelocity + (enableVelocityBoost ? temporaryVelocityBoost : 0f) * (2 - GetComponent<PlayerHealth>().HpPercentage());
        if (!enableVelocityBoost || rb.linearVelocity.magnitude < currentMaxVelocity * nearMaxSpeedThreshold)
        {
            temporaryVelocityBoost *= 0.99f;
        }

        if (rb.linearVelocity.magnitude > currentMaxVelocity)
        {
            rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, currentMaxVelocity);
        }

        lastVelocity = rb.linearVelocity;
    }

    void CreateScreenShake(BulletType bulletType)
    {
        if (GetComponent<CinemachineImpulseSource>() != null)
        {
            GetComponent<CinemachineImpulseSource>().GenerateImpulse(bulletType.shakeStrength);
        }
    }
    public float usualMovementDamping = 0.1f;
    public float manualMovementDamping = 2.5f;

    private void FixedUpdate()
    {
        if (ManualMovement)
        {
            rb.linearDamping = manualMovementDamping;
        } else
        {
            rb.linearDamping = linearDamping;
        }
    }

    private void OnDestroy()
    {
        SceneManager.activeSceneChanged -= SceneManager_activeSceneChanged;

        if (Instance == this)
        {
            Instance = null;

        }
    }

}

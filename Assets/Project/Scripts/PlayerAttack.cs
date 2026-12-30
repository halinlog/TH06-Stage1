using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private bool isShooting;
    private float fireDelay = 0.1f;
    private float fireTimer;

    //[SerializeField] int testLevel;
    
    [SerializeField] GameObject playerBullet;
    [SerializeField] Transform attackPoint;

    GameManager gameManager;
    PlayerPower playerPower;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameManager.instance;
        playerPower = GetComponent<PlayerPower>();
    }

    // Update is called once per frame
    void Update()
    {        
        if (fireTimer > 0)
        {
            fireTimer -= Time.deltaTime;
            return;
        }

        if (isShooting)
        {
            Shoot();
        }
    }

    public void SetShoot(bool isPressed)
    {
        isShooting = isPressed;
    }

    private void Shoot()
    {
        fireTimer = fireDelay;

        Debug.Log("Now Level : " + playerPower.PowerLevel);

        switch (playerPower.PowerLevel)
        {
            case 1:
                SpawnBullet(attackPoint.position, 0f);
                break;
            case 2:
                SpawnBullet(attackPoint.position, 0f);
                break;
            case 3:
                SpawnBullet(attackPoint.position + Vector3.left * 0.2f, 0f);
                SpawnBullet(attackPoint.position + Vector3.right * 0.2f, 0f);
                break;
            case 4:
                SpawnBullet(attackPoint.position, -5f);
                SpawnBullet(attackPoint.position, 0f);
                SpawnBullet(attackPoint.position, 5f);
                break;
            case 5:
                SpawnBullet(attackPoint.position, -5f);
                SpawnBullet(attackPoint.position, 0f);
                SpawnBullet(attackPoint.position, 5f);
                break;
            case 6:
                SpawnBullet(attackPoint.position, -5f);
                SpawnBullet(attackPoint.position, 0f);
                SpawnBullet(attackPoint.position, 5f);
                break;
            case 7:
                SpawnBullet(attackPoint.position, -5f);
                SpawnBullet(attackPoint.position, 0f);
                SpawnBullet(attackPoint.position, 5f);
                break;
            case 8:
            case 9:
                SpawnBullet(attackPoint.position + Vector3.right * 0.25f, -5f);
                SpawnBullet(attackPoint.position + Vector3.left * 0.2f, 0f);
                SpawnBullet(attackPoint.position + Vector3.right * 0.2f, 0f);
                SpawnBullet(attackPoint.position + Vector3.left * 0.25f, 5f);
                break;
        }
    }

    private void SpawnBullet(Vector3 position, float angle)
    {
        GameObject bulletObj = gameManager.poolManager.RequestAttackObject(PoolManager.ObjectType.PlayerMainWeapon);
        bulletObj.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, angle));
    }
}

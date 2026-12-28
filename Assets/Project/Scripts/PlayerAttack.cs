using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private bool isShooting;
    private float fireDelay = 0.1f;
    private float fireTimer;

    [SerializeField] GameObject playerBullet;
    [SerializeField] Transform attackPoint;

    GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameManager.instance;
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
        GameObject bulletObj = gameManager.poolManager.RequestAttackObject(PoolManager.ObjectType.PlayerMainWeapon);
        bulletObj.transform.SetPositionAndRotation(attackPoint.position, attackPoint.rotation);
    }
}

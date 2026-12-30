using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    Rigidbody2D rigidbody2D;
    Animator animator;
    SpriteRenderer spriteRenderer;

    // 피격점
    [SerializeField] SpriteRenderer hitpoint;

    // 공격
    PlayerAttack playerAttack;
    PlayerPower playerPower;

    // 보조무기
    public GameObject leftSubWeapon;
    public GameObject rightSubWeapon;
    const float basicSpeed = 250f;
    const float slowTurnSpeed = 200f;
    [SerializeField] float turnSpeed;

    const float radiusX = 0.26f;
    const float radiusY = 0.4f;
    const float transitionSpeed = 350f;

    float currentAngle = 0f;
    private bool isSubWeaponActive = false;

    // 이동
    const float moveSpeed = 4f;
    const float slowMoveSpeed = 2f;
    [SerializeField] float speed;

    Vector2 moveInput;

    const float rightLimit = 4f;
    const float leftLimit = -4f;
    const float upLimit = 4.5f;
    const float downLimit = -4.7f;

    private bool isSlow;

    private void Awake()
    {
        playerAttack = GetComponent<PlayerAttack>();
        playerPower = GetComponent<PlayerPower>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        Move();

        MoveLimit();
    }

    // Update is called once per frame
    void Update()
    {
        CheckPowerLevel();

        if (isSubWeaponActive)
        {
            if(!leftSubWeapon.activeInHierarchy && !rightSubWeapon.activeInHierarchy)
            {
                leftSubWeapon.SetActive(true);
                rightSubWeapon.SetActive(true);
            }
            SubWeaponTurn();
            SubWeaponMove();
        }
    }

    private void Move()
    {
        speed = isSlow ? slowMoveSpeed : moveSpeed;

        rigidbody2D.linearVelocity = moveInput * speed;
    }

    public void OnMove(InputValue inputValue)
    {
        moveInput = inputValue.Get<Vector2>();

        if(moveInput.x > 0)
        {
            animator.SetBool("isMove", true);
            spriteRenderer.flipX = true;

        }
        else if(moveInput.x < 0)
        {
            animator.SetBool("isMove", true);
            spriteRenderer.flipX = false;
        }
        else
        {
            animator.SetBool("isMove", false);
            spriteRenderer.flipX = false;
        }
    }

    public void OnShoot(InputValue inputValue)
    {
        playerAttack.SetShoot(inputValue.isPressed);
    }

    public void OnBomb(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            Debug.Log("Bomb!!");
        }
    }

    public void OnSlowMode(InputValue inputValue)
    {
        isSlow = inputValue.isPressed;
        if(isSlow == true)
        {
            hitpoint.enabled = true;
        }
        else if(isSlow == false)
        {
            hitpoint.enabled = false;
        }
    }

    private void MoveLimit()
    {
        Vector2 playerPosition = rigidbody2D.position;

        if (playerPosition.x > rightLimit)
        {
            playerPosition.x = rightLimit;
        }
        else if (playerPosition.x < leftLimit)
        {
            playerPosition.x = leftLimit;
        }

        if (playerPosition.y > upLimit)
        {
            playerPosition.y = upLimit;
        }
        else if (playerPosition.y < downLimit)
        {
            playerPosition.y = downLimit;
        }
        rigidbody2D.position = playerPosition;
    }

    private void SubWeaponTurn()
    {
        turnSpeed = isSlow ? slowTurnSpeed : basicSpeed;

        leftSubWeapon.transform.Rotate(0f, 0f, turnSpeed * Time.deltaTime);
        rightSubWeapon.transform.Rotate(0f, 0f, -1 * turnSpeed * Time.deltaTime);
    }

    private void SubWeaponMove()
    {
        float targetAngle = isSlow ? 75f : 0f;

        currentAngle = Mathf.MoveTowards(
            currentAngle,
            targetAngle,
            transitionSpeed * Time.deltaTime
        );

        float radian = currentAngle * Mathf.Deg2Rad;

        float x = radiusX * Mathf.Cos(radian);
        float y = radiusY * Mathf.Sin(radian);

        leftSubWeapon.transform.localPosition = new Vector3(-x, y, 0f);
        rightSubWeapon.transform.localPosition = new Vector3(x, y, 0f);
    }

    private void CheckPowerLevel()
    {
        if (playerPower.PowerLevel >= 2)
            isSubWeaponActive = true;
        else
            isSubWeaponActive = false;
    }
}
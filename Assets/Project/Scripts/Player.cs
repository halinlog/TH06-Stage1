using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class Player : MonoBehaviour
{
    Rigidbody2D rigidbody2D;
    Animator animator;
    SpriteRenderer spriteRenderer;

    const float moveSpeed = 4f;
    const float slowMoveSpeed = 2f;
    [SerializeField] float speed;

    Vector2 moveInput;

    const float rightLimit = 4f;
    const float leftLimit = -4f;
    const float upLimit = 4.5f;
    const float downLimit = -4.7f;

    private bool isSlow;
    private bool isAttack;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        speed = isSlow ? slowMoveSpeed : moveSpeed;

        rigidbody2D.linearVelocity = moveInput * speed;

        MoveLimit();
    }

    // Update is called once per frame
    void Update()
    {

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
        isAttack = inputValue.isPressed;
        Debug.Log(isAttack);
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
}
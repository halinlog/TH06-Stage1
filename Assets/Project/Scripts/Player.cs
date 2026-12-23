using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    Rigidbody2D rigidbody2D;
    Animator animator;
    SpriteRenderer spriteRenderer;

    [SerializeField] float moveSpeed = 3f;

    const float rightLimit = 4f;
    const float leftLimit = -4f;
    const float upLimit = 4.5f;
    const float downLimit = -4.7f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        MoveLimit();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnMove(InputValue inputValue)
    {
        Vector2 input = inputValue.Get<Vector2>();

        rigidbody2D.linearVelocity = input * moveSpeed;

        if(input.x > 0)
        {
            animator.SetBool("isMove", true);
            spriteRenderer.flipX = true;

        }
        else if(input.x < 0)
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
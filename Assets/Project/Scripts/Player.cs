using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    Rigidbody2D rigidbody2D;

    [SerializeField] float moveSpeed = 3f;

    const float rightLimit = 4.2f;
    const float leftLimit = -4.2f;
    const float upLimit = 5f;
    const float downLimit = -5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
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

    // Update is called once per frame
    void Update()
    {

    }

    public void OnMove(InputValue inputValue)
    {
        Vector2 input = inputValue.Get<Vector2>();

        rigidbody2D.linearVelocity = input * moveSpeed;
    }
}
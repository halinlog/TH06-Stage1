using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerBullet : MonoBehaviour
{
    [SerializeField] float turnSpeed = 300f;
    [SerializeField] float moveSpeed = 12f;

    Rigidbody2D rigidbody;

    SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rigidbody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!spriteRenderer.isVisible)
        {
            gameObject.SetActive(false);
        }
        //TurnBullet();
        MoveBullet();
    }

    private void TurnBullet()
    {
        this.transform.Rotate(0f, 0f, turnSpeed * Time.deltaTime);
    }

    private void MoveBullet()
    {
        rigidbody.linearVelocity = transform.up * moveSpeed;
    }
}

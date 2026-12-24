using Unity.VisualScripting;
using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    [SerializeField] float turnSpeed = 300f;
    SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
    }

    // Update is called once per frame
    void Update()
    {
        TurnBullet();
    }

    private void TurnBullet()
    {
        this.transform.Rotate(0f, 0f, turnSpeed*Time.deltaTime);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerScript : MonoBehaviour
{
    private Vector2 moveInput;
    private Rigidbody2D rb;
    [SerializeField] private int speed = 5;
    public int health = 10;
    public int Dogs { get; set; } = 0;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        Vector2 targetSpeed = moveInput * speed;
        rb.linearVelocity = targetSpeed;

        Debug.Log("Current number of dogs: " + Dogs + "Health: " + health);
    }

    private void Update()
    {
        if (moveInput.x > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (moveInput.x < 0)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
    }
    
    public void Damage(int amount)
    {
        health -= amount;
    }
}

using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

public class HostileDog : MonoBehaviour
{

    private Rigidbody2D rb;
    private bool decided = false;
    private Vector2 desiredPos;
    [SerializeField] private float speed = 2f;
    [SerializeField] private int health = 5;
    private int startingHealth;
    private bool hostile = false;
    private GameObject playerObj;
    public int damage = 3;
    private float colorTimer;
    [SerializeField] private float colorTimerSeconds = 0.2f;
    [SerializeField] private float knockbackPower;
    [SerializeField] private float knockbackDuration;
    
    private bool canMove = true;

    private SpriteRenderer spriteRenderer;
    
    [SerializeField] private GameObject explosionObj;

    private float retargetTimer;
    
    public float activationDistance = 8;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerObj = GameObject.FindGameObjectWithTag("Player");
        spriteRenderer = GetComponent<SpriteRenderer>();
        startingHealth = health;
    }



    private void Update()
    {
        retargetTimer -= Time.deltaTime;
        
        if (decided == false)
        {
            desiredPos = (Vector2)transform.position + new Vector2(Random.Range(-5f, 5f), Random.Range(-5f, 5f));
            decided = true;
        }

        if (Vector2.Distance(transform.position, desiredPos) < 0.1f)
        {
            decided = false;
            if (hostile) { retargetTimer = 1f; }
            
        }

        spriteRenderer.flipX = transform.position.x > desiredPos.x;

        if (health <= 0)
        {
            Instantiate(explosionObj, transform.position, transform.rotation);
            Destroy(gameObject);
            
        }

        if (Vector2.Distance((Vector2)transform.position, (Vector2)playerObj.transform.position) < activationDistance || health < startingHealth && retargetTimer <= 0)
        {
            desiredPos = playerObj.transform.position;
            hostile = true;
        }

        if (Vector2.Distance((Vector2)transform.position, (Vector2)playerObj.transform.position) > activationDistance && health == startingHealth)
        {
            hostile = false;
        }

        if (colorTimer > 0)
        {
            colorTimer -= Time.deltaTime;
        } else if (colorTimer <= 0)
        {
            spriteRenderer.color = Color.white;
        }
    }

    void FixedUpdate()
    {
        if (canMove)
        {
            rb.MovePosition(Vector2.MoveTowards(transform.position, desiredPos, speed * Time.fixedDeltaTime));
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            Knockback(other.transform, knockbackPower, knockbackDuration);
            health -= damage;
            colorTimer = colorTimerSeconds;
            spriteRenderer.color = Color.red;
        }

        if (other.CompareTag("Player"))
        {
            if (hostile)
            {
                other.gameObject.GetComponent<PlayerScript>().Damage(damage);
            }
            
        }
    }

    void Knockback(Transform origin, float power, float duration)
    {
        StartCoroutine(KnockbackRoutine(origin, power, duration));
    }

    IEnumerator KnockbackRoutine(Transform origin, float power, float duration)
    {
        canMove = false;
        Vector2 direction = (transform.position - origin.position).normalized;
        rb.linearVelocity = direction * power;
        
        
        yield return new WaitForSeconds(duration);
        
        rb.linearVelocity = Vector2.zero;
        canMove = true;

    }
}

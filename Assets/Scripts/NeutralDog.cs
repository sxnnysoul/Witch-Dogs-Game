using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

public class NeutralDog : MonoBehaviour
{

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private GameObject explosionObj;
    private GameObject playerObj;
    
    private bool decided = false;
    private bool hostile = false;
    private bool canMove = true;
    
    private Vector2 desiredPos;
    
    [SerializeField] private float speed = 2f;
    [SerializeField] private int health = 3;
    [SerializeField] private float colorTime = 0.2f;
    private int startingHealth;
    public int damage = 1;
    
    [SerializeField] private float knockbackPower;
    [SerializeField] private float knockbackDuration;
    
    private float colorTimer;
    private float retargetTimer;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerObj = GameObject.FindGameObjectWithTag("Player");
        spriteRenderer = GetComponent<SpriteRenderer>();
        startingHealth = health;
    }



    private void Update()
    {
        //updates timer
        retargetTimer -= Time.deltaTime;
        
        // positioning logic
        if (decided == false)
        {
            desiredPos = (Vector2)transform.position + new Vector2(Random.Range(-5f, 5f), Random.Range(-5f, 5f));
            decided = true;
        }
        if (Vector2.Distance(transform.position, desiredPos) < 0.1f)
        {
            decided = false;
            // when at the player position choose another desired position, go there for a sec and go back to attack the player again
            if (hostile) { retargetTimer = 1f; } 
            
        }

        spriteRenderer.flipX = transform.position.x > desiredPos.x;

        if (health <= 0)
        {
            Instantiate(explosionObj, transform.position, transform.rotation); // explosion particles
            Destroy(gameObject);
            
        }
    
        // if attacked become hostile
        if (health < startingHealth && retargetTimer <= 0)
        {
            desiredPos = playerObj.transform.position;
            hostile = true;
            
        }

        // knockback color 2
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
            colorTimer = colorTime; // start the timer
            spriteRenderer.color = Color.red; //knockback color 1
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

    // knockbacks and doesnt let the dog move for a bit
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

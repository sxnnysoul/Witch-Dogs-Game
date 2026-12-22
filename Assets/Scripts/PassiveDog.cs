using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

public class PassiveDog : MonoBehaviour
{

    private Rigidbody2D rb;
    private bool decided = false; // If the next position to go to is already established
    private Vector2 desiredPos; 
    [SerializeField] private float speed = 2f;

    private GameObject playerObj;

    private SpriteRenderer spriteRenderer;

    [SerializeField] private GameObject explosionObj;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerObj = GameObject.FindGameObjectWithTag("Player");
        spriteRenderer = GetComponent<SpriteRenderer>();
    }



    private void Update()
    {   
        // next position logic
        if (decided == false)
        {
            desiredPos = (Vector2)transform.position + new Vector2(Random.Range(-5f, 5f), Random.Range(-5f, 5f));
            decided = true;
        }
        if (Vector2.Distance(transform.position, desiredPos) < 0.1f)
        {
            decided = false;
        }
        
        
        // rotation
        if (transform.position.x > desiredPos.x)
        {
            spriteRenderer.flipX = true;
        }
        else
        {
            spriteRenderer.flipX = false;
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(Vector2.MoveTowards(transform.position, desiredPos, speed * Time.fixedDeltaTime));
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            Instantiate(explosionObj, transform.position, transform.rotation); // makes the explosion effect
            playerObj.GetComponent<PlayerScript>().Dogs++;
            Destroy(gameObject);
        }
    }
}

using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

public class PassiveDog : MonoBehaviour
{

    private Rigidbody2D rb;
    private bool decided = false;
    private Vector2 desiredPos;
    [SerializeField] private float speed = 2f;

    private GameObject playerObj;

    private SpriteRenderer spriteRenderer;

    [SerializeField] private GameObject explosionObj;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        rb = GetComponent<Rigidbody2D>();
        playerObj = GameObject.FindGameObjectWithTag("Player");
        spriteRenderer = GetComponent<SpriteRenderer>();
    }



    private void Update()
    {
        if (decided == false)
        {
            desiredPos = (Vector2)transform.position + new Vector2(Random.Range(-5f, 5f), Random.Range(-5f, 5f));
            decided = true;
        }

        if (Vector2.Distance(transform.position, desiredPos) < 0.1f)
        {
            decided = false;
        }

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
            Instantiate(explosionObj, transform.position, transform.rotation);
            playerObj.GetComponent<PlayerScript>().Dogs++;
            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public class Explosion : MonoBehaviour
{
    // After how long the particles object gets destroyed
    private float timer = 1.2f;
    
    void Update()
    {
        timer -= Time.deltaTime;
        // Destroys the particle object
        if (timer <= 0)
        {
            Destroy(gameObject);
        }
    }
}

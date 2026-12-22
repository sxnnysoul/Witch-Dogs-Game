using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon : MonoBehaviour
{
    [SerializeField] private Transform FirePoint;
    [SerializeField] private GameObject BulletPrefab;

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnShoot(InputValue value)
    {
        Shoot();
    }

    private void Shoot()
    {
        Instantiate(BulletPrefab, FirePoint.position, FirePoint.rotation);
    }

}

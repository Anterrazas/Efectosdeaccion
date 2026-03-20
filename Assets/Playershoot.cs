using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bombPrefab;
    public Transform firePoint;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        GameObject bomb = Instantiate(bombPrefab, firePoint.position, Quaternion.identity);

        // Dirección según hacia dónde mira el personaje
        float direction = transform.localScale.x;

        bomb.GetComponent<Bomb>().SetDirection(new Vector2(direction, 0));
    }
}

using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject Bomb_0Prefab;
    public float bulletSpeed = 10f;

    private bool facingRight = true;

    void Update()
    {
        // Detecta direcci�n
        float move = Input.GetAxis("Horizontal");
        if (move > 0) facingRight = true;
        if (move < 0) facingRight = false;

        // Disparo
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // Instancia la bala en la posici�n del Player
        GameObject bullet = Instantiate(Bomb_0Prefab, transform.position, Quaternion.identity);

        // Direcci�n en funci�n de hacia d�nde mira el personaje
        Vector2 direction = facingRight ? Vector2.right : Vector2.left;
        bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * bulletSpeed;

        // Si la bala va a la izquierda, rota el sprite
        if (!facingRight)
            bullet.transform.localScale = new Vector3(-1, 1, 1);
    }
}

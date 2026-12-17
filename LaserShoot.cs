using UnityEngine;

public class LaserShoot : MonoBehaviour
{
    public float speed = 15f;
    public float damage = 1f;
    public static float damagebonus = 0f;

    void Update()
    {
        float newx = transform.position.x - speed * Time.deltaTime;
        transform.position = new Vector3(newx, 0, transform.position.z);
        if (newx < -150) { Destroy(gameObject); }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            EnemyMovement enemy = other.GetComponent<EnemyMovement>();
            enemy.updatehealth(damage + damagebonus);
            Destroy(gameObject);
        }
    }
}

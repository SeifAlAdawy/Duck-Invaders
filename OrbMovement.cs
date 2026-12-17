using UnityEngine;

public class OrbMovement : MonoBehaviour
{
    public float speed = 10f;
    void Update()
    {
        float newx = transform.position.x + speed * Time.deltaTime;
        transform.position = new Vector3(newx, 0, transform.position.z);
        if (transform.position.x > 0) { Destroy(gameObject); }
    }
}

using UnityEngine;

public class EffectHandler : MonoBehaviour
{
    private float time = 2.5f;

    void Update()
    {
        if (time > 0)
        {
            time -= Time.deltaTime;
        }
        else { Destroy(gameObject); }
    }
}

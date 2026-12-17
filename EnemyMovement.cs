using UnityEngine;
using System;
using UnityEngine.UIElements;
using System.Collections;

public class EnemyMovement : MonoBehaviour
{
    public static event Action EnemyDied;
    private Coroutine flash;
    public GameObject spriteprefab;
    private SpriteRenderer spriterenderer;
    public float enemyspeed = 1f;
    public float enemyhealth = 5;
    public GameObject deatheffect;
    public GameObject upgradeorb;
    public float dropchance = 10f;
    private bool isdead = false;

    void Start()
    {
        GameObject newsprite = Instantiate(spriteprefab, transform);
        newsprite.transform.localPosition = Vector3.zero;
        spriterenderer = newsprite.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float newx = transform.position.x + enemyspeed * Time.deltaTime;
        transform.position = new Vector3 (newx, 0, transform.position.z);
        if (transform.position.x > 0) {
            Debug.Log("Lost");
            GameOver.Show();
            Destroy(gameObject); }
    }

    private IEnumerator enemyflash()
    {
        spriterenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriterenderer.color = Color.white;
    }

    public void updatehealth(float damage)
    {

        if (isdead) { Debug.Log("enemy already dead"); return; }
        enemyhealth -= damage;
        
        if (flash != null) StopCoroutine(flash);
        flash = StartCoroutine(enemyflash());

        if (enemyhealth <= 0) {
            Debug.Log("enemy died");
            isdead = true;
            float rand = UnityEngine.Random.Range(0, dropchance);
            if (rand <= 1) { Instantiate(upgradeorb, transform.position, upgradeorb.transform.rotation); }
            Instantiate(deatheffect, transform.position, Quaternion.identity);
            EnemyDied?.Invoke();
            Destroy(gameObject); }
    }
}

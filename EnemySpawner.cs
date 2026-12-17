using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemy;
    public int score = 0;
    private int scoreinc = 10;
    public float x = -20;
    public float z = 14;
    public Movement player;

    [Header("Waves")]
    private int wave = 1;
    private int defeated = 0;
    private int defeatedthiswave = 0;

    public int firstwavekills = 3;
    public int extrakillsforwave = 3;
    public float speedinc = 0.3f;
    public float healthinc = 1.5f;

    void OnEnable() { EnemyMovement.EnemyDied += spawnenemy; EnemyMovement.EnemyDied += enemydefeated; }
    void OnDisable() { EnemyMovement.EnemyDied -= spawnenemy; EnemyMovement.EnemyDied -= enemydefeated; }

    private void Start()
    {
        spawnenemy();
        updateui();
    }

    private void updateui()
    {
       Score.SetScore(score);
       Score.SetWave(wave);
    }
    
    private void enemydefeated()
    {
        defeated++;
        defeatedthiswave++;
        score += scoreinc;

        int neededkills = firstwavekills + (wave - 1) * extrakillsforwave;
        if (defeatedthiswave >= neededkills) {
            player.boostspeed += 2;
            LaserShoot.damagebonus += 0.5f;
            wave++;
            defeatedthiswave = 0;
            scoreinc += wave * 5;
            Debug.Log("wave: " + wave);
            waveinc();
        }
        updateui();
    }

    private void waveinc()
    {
        spawnenemy();
        if (wave % 5 == 0)
        {
            player.laserlimit += 1f;
        }
    }

    public void spawnenemy()
    {
        Debug.Log("SpawnedEnemy");
        float currentz = UnityEngine.Random.Range(-z, z);
        Vector3 spawnpos = new Vector3(x, 0, currentz);
        GameObject newenemy = Instantiate(enemy, spawnpos, enemy.transform.rotation);
        EnemyMovement enemystats = newenemy.GetComponent<EnemyMovement>();
        enemystats.enemyspeed += (wave - 1) * speedinc;
        enemystats.enemyhealth += (wave - 1) * healthinc;
    }
}

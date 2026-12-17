using DG.Tweening;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;

public class Movement : MonoBehaviour
{
    public float speed = 5f;
    public float boostspeed = 10f;
    private float currentspeed = 5f;
    public float rotationAngle = 15f;
    public GameObject laser;
    private float currentRotation;
    public float firecooldown = 0.3f;
    private float timer;
    private ParticleSystem jetl;
    private ParticleSystem jetr;
    private float jetsize = 2f;
    public float boostjetsize = 3f;
    private ParticleSystem.MainModule mainl;
    private ParticleSystem.MainModule mainr;
    public float laseroffset;
    public float laserlimit = 3f;
    private int lasern;
    public EnemySpawner spawner;

    void Start()
    {
        lasern = 1;
        Transform hoverl = transform.Find("HoversL/Jets");
        if (hoverl != null) { jetl = hoverl.GetComponent<ParticleSystem>(); }
        Transform hoverr = transform.Find("HoversR/Jets");
        if (hoverr != null) { jetr = hoverr.GetComponent<ParticleSystem>(); }
        mainl = jetl.main;
        mainr = jetr.main;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
           mainl.startSize = boostjetsize;
           mainr.startSize = boostjetsize;
           currentspeed = boostspeed;
        }
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            currentspeed = speed;
            mainl.startSize = jetsize;
            mainr.startSize = jetsize;
        }
        
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        if (x > 0) { currentRotation = -rotationAngle; }
        else if (x < 0) { currentRotation = rotationAngle; }
        else { currentRotation = 0; }
        float z = transform.position.z + x * currentspeed * Time.deltaTime;
        float newz = Mathf.Clamp(z, -15, 15);
        float yinput = transform.position.x - y * speed * Time.deltaTime;
        float newy = Mathf.Clamp(yinput, -10, 0);
        transform.position = new Vector3 (newy, 0, newz);
        transform.DORotate(new Vector3(0, -90, currentRotation), 0.25f);

        if (timer > 0) { timer -= Time.deltaTime; }

        if (Input.GetMouseButton(0) && timer <= 0) { 
            spawnLaser();
            timer = firecooldown;
        }

    }

    public void spawnLaser()
    {
        Vector3 basepos = new Vector3(transform.position.x-1, transform.position.y, transform.position.z);
        for (int i = 0;i < lasern; i++)
        {
            float offset = (i - (lasern - 1) / 2f);
            Instantiate(laser, basepos + new Vector3(0,0,offset), laser.transform.rotation);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Collectible")
            {
            if (lasern < laserlimit)
            {
                Debug.Log("laser upgraded");
                Destroy(other.gameObject);
                lasern++;
            }
            else { spawner.score += 100; Destroy(other.gameObject); Score.SetScore(spawner.score); }
        }
    }
}


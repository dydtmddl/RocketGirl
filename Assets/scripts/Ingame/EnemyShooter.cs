using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    

    private Transform player;

    [Header("적 공격 구체")]
    [SerializeField] private GameObject BulletPrefab;
    [SerializeField] private Transform ShootPoint;
    public float BulletSpeed = 10f;


    [Header("발사 사이클")]
    public float ShootTime = 2f;




    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player")?.transform;
        StartCoroutine(ShootLoop());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void Awake()
    {
        

        int diff = PlayerPrefs.GetInt("Difficulty", 0);
        ApplyDifficulty(diff);
    }


    private void ApplyDifficulty(int value)
    {
        switch (value)
        {
            case 0:
                BulletSpeed = 6f;
                ShootTime = 3f;

                break;

            case 1:

                BulletSpeed = 9f;
                ShootTime = 2f;

                break;
            case 2:

                BulletSpeed = 12f;
                ShootTime = 2f;

                break;
            case 3:

                BulletSpeed = 15f;
                ShootTime = 1f;

                break;


        }
    }

    private IEnumerator ShootLoop()
    {

        while (true)
        {
            yield return new WaitForSeconds(ShootTime);

            if(player == null) yield break;

            Shoot(player.position);
        }
    }

    private void Shoot(Vector3 targetPos)
    {
        Vector3 SpawnPos = ShootPoint != null ? ShootPoint.position : transform.position;
        GameObject proj = Instantiate(BulletPrefab, SpawnPos, Quaternion.identity);

        Vector2 dir = (targetPos - SpawnPos).normalized;

        var rb = proj.GetComponent<Rigidbody2D>();

        if (rb != null) rb.velocity = dir * BulletSpeed;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        proj.transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}
 
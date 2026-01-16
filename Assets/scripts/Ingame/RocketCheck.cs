using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketCheck : MonoBehaviour
{

    public NowCharacterManager PlayerDmg;
    public int Damage = 1;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void Awake()
    {
        PlayerDmg = NowCharacterManager.Instance;
        Damage = PlayerDmg.GetCurrentPlayerDamage();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 적 태그에 닿으면
        if (other.CompareTag("Enemy"))
        {
            // (선택) 적에게 데미지 주기
            // other.GetComponent<Health>()?.TakeDamage(damageAmount);

            Destroy(gameObject,0.3f);  // 로켓 삭제
        }
        // 벽 레이어에도 닿으면 삭제
        else if (other.gameObject.layer == LayerMask.NameToLayer("Wall"))
        {
            Destroy(gameObject,0.3f);
        }
        else if (other.CompareTag("Boss"))
        {

            // (선택) 적에게 데미지 주기
            // other.GetComponent<Health>()?.TakeDamage(damageAmount);

            Destroy(gameObject, 0.3f);  // 로켓 삭제
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject,0.3f);
            Destroy(collision.gameObject,0.3f);
            IngameManager.Instance.OnEnemyKilled();
        }
        else if (collision.gameObject.CompareTag("MiniEnemy"))
        {
            Destroy(gameObject, 0.3f);
            Destroy(collision.gameObject, 0.3f);
           
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Wall"))
        {
            Destroy(gameObject, 0.3f);
        }
        else if (collision.gameObject.CompareTag("Boss"))
        {
            collision.gameObject.GetComponent<Boss1Controller>()?.TakeDamage(Damage);
            Destroy(gameObject, 0.3f);
        }

    }
}

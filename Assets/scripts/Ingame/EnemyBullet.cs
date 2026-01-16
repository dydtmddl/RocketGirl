using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EnemyBullet : MonoBehaviour
{

    public int ShootSuccess = 1;

    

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
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        string scene = SceneManager.GetActiveScene().name;
        if (scene == "InGame2")
        {
            if (other.CompareTag("Player"))
            {

                IngameManager.Instance.Shooted = ShootSuccess;

                IngameManager.Instance.CheckPlayerHealth();


                Destroy(gameObject, 0.1f);


            }
            else if (other.gameObject.layer == LayerMask.NameToLayer("Wall"))
            {
                Destroy(gameObject, 0.1f);
            }
        }
        else if(scene == "Boss1")
        {
            if (other.CompareTag("Player"))
            {

                Boss1Manager.Instance.Shooted = ShootSuccess;

                Boss1Manager.Instance.CheckPlayerHealth();


                Destroy(gameObject, 0.1f);


            }
            else if (other.gameObject.layer == LayerMask.NameToLayer("Wall"))
            {
                Destroy(gameObject, 0.1f);
            }
        }
    }
}

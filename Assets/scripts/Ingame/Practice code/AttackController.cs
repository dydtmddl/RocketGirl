using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class AttackController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject attackButtonGo;

    [Header("Player & Indicator")]
    [SerializeField] private Transform player;
    [SerializeField] private AttackRange rangeIndicator;

    [Header("Rocket")]
    [SerializeField] private GameObject rocketPrefab;
    [SerializeField] private Transform rocketSpawnPoint;
    private float rocketSpeed = 12f;
    


    
    [SerializeField] private Button AttackButton1;
    [SerializeField] private Image cooldownMask;

    private float noTargetDisplayTime = 0.5f;
    private float ButtonCooldown = 0.5f;


    /*
    private bool isTargeting = false;
    */
    private Button attackButton;

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Practice 씬 진입 직후에만 재할당
        if (scene.name == "Practice")
        {
            var playerGO = GameObject.Find("Player");
            if (playerGO != null)
            {
                var spawn = playerGO.transform.Find("RocketSpawnPoint");
                if (spawn != null)
                {
                    rocketSpawnPoint = spawn;
                    Debug.Log($"[Attack] Rebound rocketSpawnPoint to instance in scene: {rocketSpawnPoint.position}");
                }
                else
                    Debug.LogError("[Attack] 씬의 Player 안에 RocketSpawnPoint가 없습니다!");
            }
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        /*
        attackButton.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(OnAttackButton);
        */
        attackButton = attackButtonGo.GetComponent<Button>();
        Debug.Log("[Attack] Start(): attackButton = " + attackButton);
        attackButton.onClick.AddListener(OnAttackButton);
        cooldownMask.fillAmount = 0f;
    }

    // Update is called once per frame
    void Update()
    {
     

    }
    private void Awake()
    {
        var CharAbility = NowCharacterManager.Instance;
        rocketSpeed = CharAbility.GetCurrentRocketSpeed();
        ButtonCooldown = CharAbility.GetCurrentRocketCool();
        Debug.Log("rocketspeed = " + rocketSpeed + " and buttonCooldown = " + ButtonCooldown);


    }
 

    private void OnAttackButton()
    {
        /*
        isTargeting = true;
        */
        Debug.Log("[Attack] OnAttackButton() called");
        rangeIndicator.Show();

        Collider2D[] hits = Physics2D.OverlapCircleAll(player.position, rangeIndicator.Radius);

        // 3) 태그가 "Enemy"인 콜라이더 중 가장 가까운 적 찾기
        Transform nearest = null;
        float minDist = float.MaxValue;
        foreach (var h in hits)
        {
            if (!h.CompareTag("Enemy") && !h.CompareTag("Boss") && !h.CompareTag("MiniEnemy")) continue;
            float d = Vector2.Distance(player.position, h.transform.position);
            if (d < minDist)
            {
                minDist = d;
                nearest = h.transform;
            }
        }

        // 4) 적이 있으면 발사, 없으면 인디케이터 숨기기
        if (nearest != null)
        {
            StartCoroutine(FireTarget(nearest));
        }
        else
        {
            StartCoroutine(HideIndicatorAfterDelay(noTargetDisplayTime));
        }

        attackButton.interactable = false;
        StartCoroutine(EnableButtonAfterDelay());

    }

    private IEnumerator HideIndicatorAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        rangeIndicator.Hide();
    }

    private IEnumerator FireTarget(Transform target)
    {
        yield return null;
        
        // 로켓 생성 & 발사
        Vector3 spawnPos = rocketSpawnPoint != null
            ? rocketSpawnPoint.position
            : player.position;
        spawnPos.z = 0f;

        var rocket = Instantiate(rocketPrefab, spawnPos, Quaternion.identity);
        var rb = rocket.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 dir = (target.position - spawnPos).normalized;
            rb.velocity = dir * rocketSpeed;
        }

        rangeIndicator.Hide();

        // 플레이어 다시 움직이게
        
       
    }

    private IEnumerator EnableButtonAfterDelay()
    {
        float t = ButtonCooldown;
        while (t > 0)
        {
            t -= Time.deltaTime;
            cooldownMask.fillAmount = t / ButtonCooldown;
            yield return null;

        }

        cooldownMask.fillAmount = 0;
        attackButton.interactable = true;
    }
    
}



using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;


public class Boss1Manager : MonoBehaviour
{

    public static Boss1Manager Instance;
    


    public float invincibilityDuration = 0.4f;

    // 마지막으로 실제 데미지를 받은 시점
    private float lastDamageTime = -999f;

    public int Shooted = 0;

    public float ElapsedTime;
   
    public int Hcount = 0;
   
    


    public IngameCharacter Character;
    public NowCharacterManager NowHpSearch;
    public TMP_Text gameovertext;
    public GameObject RetryButton;
    public GameObject BackButton;
    public TMP_Text Health;
    public TMP_Text timerText;
    
    
   

    [Header("에너미 프리팹")]
    [SerializeField] private GameObject EnemyPrefab;
    [SerializeField] private GameObject MiniEnemyPrefab;

    [Header("플레이어 체력")]
    [SerializeField] private Slider PlayerHpSlider;

    [Header("스폰 영역 (월드 좌표)")]
    [SerializeField] private Vector2 spawnMin;
    [SerializeField] private Vector2 spawnMax;

    private float SpawnTime = 4f;





    // Start is called before the first frame update
    void Start()
    {
        
        ResetGame();
        SpawnEnemy();
        InvokeRepeating(nameof(SpawnMiniEnemy), 0f, SpawnTime);
    }


    // Update is called once per frame
    void Update()
    {
        ElapsedTime += Time.deltaTime;
        UpdateTimerUI();
        

        // (옵션) 게임오버 상태에서 멈추려면:
        if (Time.timeScale == 0f) return;
    }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);



        NowHpSearch = NowCharacterManager.Instance;
       

        gameovertext.gameObject.SetActive(false);
        RetryButton.SetActive(false);
        BackButton.SetActive(false);
        Character.MaxHealth = NowHpSearch.GetCurrentPlayerHp();
        Character.CharacterHealth = NowHpSearch.GetCurrentPlayerHp();
       
        PlayerHpSlider.maxValue = Character.MaxHealth;
        PlayerHpSlider.value = Character.CharacterHealth;
        ShowHealth();


    }

    public string SelectTitleScene = "Title";


    



    public void SelectBackButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SelectTitleScene);
    }

    private void SpawnEnemy()
    {
        if (EnemyPrefab == null) return;

        Vector2 spawnPos;
        // 방법 A: 직접 지정
        float x = 16f;
        float y = 1f;
        spawnPos = new Vector2(x, y);
        Instantiate(EnemyPrefab, spawnPos, Quaternion.identity);
    }

    public void CheckPlayerHealth()
    {
        // Shooted == 1일 때만 피격 시도
        if (Shooted != 1)
            return;

        // 무적 프레임 검사
        if (Time.time - lastDamageTime < invincibilityDuration)
        {
            // 아직 무적 상태 → 피격 무시
            Shooted = 0;
            return;
        }

        // 실제 피격
        lastDamageTime = Time.time;
        Character.CharacterHealth--;

        // 하트 UI 갱신
        /*
        if (Hcount == 0) { Heart3.gameObject.SetActive(false); Hcount++; }
        else if (Hcount == 1) { Heart2.gameObject.SetActive(false); Hcount++; }
        else if (Hcount == 2) { Heart1.gameObject.SetActive(false); }
        */
        ShowHealth();
        PlayerHpSlider.value = Character.CharacterHealth;

        // 체력 0 → 게임오버
        if (Character.CharacterHealth == 0)
        {
            gameovertext.text = "Game Over";
            gameovertext.gameObject.SetActive(true);
            RetryButton.SetActive(true);
            BackButton.SetActive(true);
            Time.timeScale = 0f;
            Hcount = 0;
        }

        Shooted = 0;
    }

    public void ShowHealth()
    {
        Health.text = $"체력 : {Character.CharacterHealth}";
    }

    public void OnRetryButton()
    {
        Time.timeScale = 1f;
        ResetGame();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


    private void ResetGame()
    {
        ElapsedTime = 0f;
        

        UpdateTimerUI();
        
    }
    

    private void UpdateTimerUI()
    {
        int seconds = Mathf.FloorToInt(ElapsedTime);
        int minutes = seconds / 60;
        seconds %= 60;
        timerText.text = $"Time : {minutes:00}:{seconds:00}";
    }

    private void SpawnMiniEnemy()
    {
        if (MiniEnemyPrefab == null) return;

        Vector2 spawnPos;

        float x = Random.Range(spawnMin.x, spawnMax.x);
        float y = Random.Range(spawnMin.y, spawnMax.y);
        spawnPos = new Vector2(x, y);
        Instantiate(MiniEnemyPrefab, spawnPos, Quaternion.identity);
    }


}

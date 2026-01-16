using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;


public class IngameManager : MonoBehaviour
{

    public static IngameManager Instance;

    public float XpValue = 1;

    public int Shooted = 0;

    public float ElapsedTime;
    public int KillScore;
    public const int KillPoint = 100;
    public int Kcount = 0;
    public int Hcount = 0;
    public float GetXp = 0;
    public float LastScore = 0;


    public IngameCharacter Character;
    public TMP_Text gameovertext;
    public GameObject RetryButton;
    public GameObject BackButton;
    public TMP_Text Health;
    public TMP_Text timerText;   
    public TMP_Text scoreText;
    public TMP_Text KillCount;
    public Image Heart1;
    public Image Heart2;
    public Image Heart3;



    [Header("에너미 프리팹")]
    [SerializeField] private GameObject EnemyPrefab;

    [Header("스폰 영역 (월드 좌표)")]
    [SerializeField] private Vector2 spawnMin;
    [SerializeField] private Vector2 spawnMax;

    [Header("스폰 간격")]
    private float SpawnTime = 1f;
    private int diff;

    



    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating(nameof(SpawnEnemy), 0f, SpawnTime);
        ResetGame();
    }


    // Update is called once per frame
    void Update()
    {
        ElapsedTime += Time.deltaTime;
        UpdateTimerUI();
        UpdateScoreUI();

        // (옵션) 게임오버 상태에서 멈추려면:
        if (Time.timeScale == 0f) return;
    }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        

        diff = PlayerPrefs.GetInt("Difficulty");
        Debug.Log($"{diff}");
        ApplyDifficulty(diff);
        Debug.Log($"{SpawnTime}");

        
        switch (diff)
        {
            case 0:
                XpValue = 1f;
                break;
            case 1:
                XpValue = 1.5f;
                break;
            case 2:
                XpValue = 2f;
                break;
            case 3:
                XpValue = 2.5f;
                break;

        }
        Debug.Log($"xpvalue = {XpValue}");

        gameovertext.gameObject.SetActive(false);
        RetryButton.SetActive(false);
        BackButton.SetActive(false);
        Heart1.gameObject.SetActive(true);
        Heart2.gameObject.SetActive(true);
        Heart3.gameObject.SetActive(true);
        ShowHealth();

        
    }

    public string SelectTitleScene = "Title";


    private void ApplyDifficulty(int value)
    {
        switch (value)
        {
            case 0:
                SpawnTime = 3f;

                break;

            case 1:
                
                SpawnTime = 2f;

                break;
            case 2:
               
                SpawnTime = 2f;

                break;
            case 3:
                
                SpawnTime = 1f;

                break;


        }
    }



    public void SelectBackButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SelectTitleScene);
    }

    private void SpawnEnemy()
    {
        if (EnemyPrefab == null) return;

        Vector2 spawnPos;
        
        float x = Random.Range(spawnMin.x, spawnMax.x);
        float y = Random.Range(spawnMin.y, spawnMax.y);
        spawnPos = new Vector2(x, y);
        Instantiate(EnemyPrefab, spawnPos, Quaternion.identity);
    }
    
    public void CheckPlayerHealth()
    {
        if(Shooted == 1)
        {
            Character.CharacterHealth--;
            if (Hcount == 0)
            {
                Heart3.gameObject.SetActive(false);
                Hcount++;
            }
            else if(Hcount == 1)
            {
                Heart2.gameObject.SetActive(false);
                Hcount++;
            }
            else if(Hcount == 2)
            {
                Heart1.gameObject.SetActive(false);
            }

            ShowHealth();

            if(Character.CharacterHealth == 0)
            {
                
                GetXp = LastScore / 100 * XpValue;
                LastScore = 0;

                NowCharacterManager.Instance.GetCredit(Kcount);
                NowCharacterManager.Instance.GainXp(GetXp);
                gameovertext.text = "Game Over";
                gameovertext.gameObject.SetActive(true);
                RetryButton.SetActive(true);
                BackButton.SetActive(true);
                
                Time.timeScale = 0f;
                Hcount = 0;
            }
            Shooted = 0;
        }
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
        KillScore = 0;
        Kcount = 0;
        
        UpdateTimerUI();
        UpdateScoreUI();
        UpdateKillCount();
    }
    public void OnEnemyKilled()
    {
        KillScore += KillPoint;
        Kcount++;
        UpdateKillCount();
        UpdateScoreUI();
    }

    private void UpdateTimerUI()
    {
        int seconds = Mathf.FloorToInt(ElapsedTime);
        int minutes = seconds / 60;
        seconds %= 60;
        timerText.text = $"Time : {minutes:00}:{seconds:00}";
    }

    private void UpdateScoreUI()
    {
        // 예: 시간 점수 = 흐른 초 × 10
        int timeScore = Mathf.FloorToInt(ElapsedTime) * 10;
        float totalScore = (timeScore + KillScore) * 0.7f;
        LastScore = totalScore;
        scoreText.text = $"Score: {totalScore}";
    }
    private void UpdateKillCount()
    {
        KillCount.text = $"Kill : {Kcount}";
    }
}
 
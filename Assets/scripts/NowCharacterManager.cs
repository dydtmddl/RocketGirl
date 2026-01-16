using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;


[System.Serializable]
public class Ability
{
    [Header("이동 속도")]
    public float baseMoveSpeed = 7f;   // 레벨1 때 속도
    public float moveSpeedPerLevel = 0.2f; // 레벨당 증가량

    [Header("로켓 속도")]
    public float baseRocketSpeed = 12f;
    public float rocketSpeedPerLevel = 0.4f;
    public float rocketCool = 0.5f;
    public float coolperlevel = 0.008f;
    

    [Header("대쉬 거리/시간/쿨다운")]
    public float baseDashDistance = 3f;
    public float dashDistPerLevel = 0.1f;
    public float baseDashDuration = 0.2f;
    public float dashDurationPerLevel = 0.003f;
    public float baseDashCooldown = 1f;
    public float dashCdPerLevel = 0.01f;
    [Header("체력")]
    public int PlayerHP = 3;
    public int HpPerLevel = 1;
    [Header("공격력")]
    public int PlayerDamage = 1;
    public int DamagePerLevel = 1;

    // 게터들
    public float GetMoveSpeed(int level) =>
        baseMoveSpeed + moveSpeedPerLevel * (level - 1);
    public float GetRocketSpeed(int level) =>
        baseRocketSpeed + rocketSpeedPerLevel * (level - 1);
    public float GetDashDistance(int level) =>
        baseDashDistance + dashDistPerLevel * (level - 1);
    public float GetDashDuration(int level) =>
        baseDashDuration - dashDurationPerLevel * (level - 1);
    public float GetDashCooldown(int level) =>
        baseDashCooldown - dashCdPerLevel * (level - 1);
    public float GetRocketCool(int level) =>
        rocketCool - coolperlevel * (level - 1);
    public int GetPlayerHp(int level) =>
        PlayerHP + HpPerLevel * (level - 1);
    public int GetPlayerDamage(int level) =>
        PlayerDamage + DamagePerLevel * (level - 1);
}

public class NowCharacterManager : MonoBehaviour
{

    public static NowCharacterManager Instance;



    //캐릭터 전환 관련 

    public int num = 1;
    public int Cnumber = 1;
    [Header("각 캐릭터 어빌리티")]
    public Ability[] abilities = new Ability[4];

    public Image player;
    [Header("Sprite List")]
    public Sprite defaultSprite,
        Reina,
        Rwen,
        Zeka,
        Hera;

    [Header("Launcher Sprites")]
    public Sprite Ldefault,
        Lreina,
        Lrwen,
        Lzeka,
        Lhera;

    [Header("상점 관련")]
    public int Credit = 0;
    [SerializeField] public TMP_Text ShowCredit;

    [Header("아이템 보너스")]
    public float DamageBonus = 0;
    public float MoveSpeedBonus = 0;
    public float RocketSpeedBonus = 0;
    public float RocketCoolBonus = 0;

    public float DashDistanceBonus = 0;
    public float DashDurationBonus = 0;
    public float DashCoolBonus = 0;

    public float HpBonus = 0;
    public int XpBonus = 0;









    private void OnEnable()
        => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable()
        => SceneManager.sceneLoaded -= OnSceneLoaded;




    // 캐릭터 이름 및 레벨 및 경험치 관련
    public TMP_Text ShowName;
    public TMP_Text ShowLevel;
    public TMP_Text ShowXP;
    public TMP_Text ShowHP;
    public TMP_Text ShowDmg;
    private int NowCharacterHp;
    private int NowCharacterDmg;
    //레이나
    public string name1 = "Reina";
    public int Level1 = 1;
    public float NowXp1 = 0;

    //르웬
    public string name2 = "Rwen";
    public int Level2 = 1;
    public float NowXp2 = 0;

    //제카
    public string name3 = "Zeka";
    public int Level3 = 1;
    public float NowXp3 = 0;

    //헤라

    public string name4 = "Hera";
    public int Level4 = 1;
    public float NowXp4 = 0;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }
        num = 1;


    }
    void Start()
    {
        Credit = PlayerPrefs.GetInt("SaveCredit", Credit);
        num = PlayerPrefs.GetInt("SelectedNum", num);

        name1 = PlayerPrefs.GetString("name1", "Reina");
        Level1 = PlayerPrefs.GetInt("Level1", 1);
        NowXp1 = PlayerPrefs.GetFloat("NowXp1", 0);

        name2 = PlayerPrefs.GetString("name2", "Rwen");
        Level2 = PlayerPrefs.GetInt("Level2", 1);
        NowXp2 = PlayerPrefs.GetFloat("NowXp2", 0);

        name3 = PlayerPrefs.GetString("name3", "Zeka");
        Level3 = PlayerPrefs.GetInt("Level3", 1);
        NowXp3 = PlayerPrefs.GetFloat("NowXp3", 0);

        name4 = PlayerPrefs.GetString("name4", "Hera");
        Level4 = PlayerPrefs.GetInt("Level4", 1);
        NowXp4 = PlayerPrefs.GetFloat("NowXp4", 0);

        DamageBonus = PlayerPrefs.GetFloat("DamageBonus", 0f);
        MoveSpeedBonus = PlayerPrefs.GetFloat("MoveSpeedBonus", 0f);
        RocketSpeedBonus = PlayerPrefs.GetFloat("RocketSpeedBonus", 0f);
        RocketCoolBonus = PlayerPrefs.GetFloat("RocketCoolBonus", 0f);
        DashDistanceBonus = PlayerPrefs.GetFloat("DashDistanceBonus", 0f);
        DashDurationBonus = PlayerPrefs.GetFloat("DashDurationBonus", 0f);
        DashCoolBonus = PlayerPrefs.GetFloat("DashCoolBonus", 0f);
        HpBonus = PlayerPrefs.GetFloat("HpBonus", 0f);


        NowCharacterHp = GetCurrentPlayerHp();
        NowCharacterDmg = GetCurrentPlayerDamage();

        NowCredit();

        CheckCharacter();
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnApplicationQuit()
    {
        SaveCharacterAbility();
        SaveBonusData();
        PlayerPrefs.Save();
    }




    // 캐릭터 전환 함수들

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 스프라이트를 바꿀 씬 (예: "Game") 이름 확인
        if (scene.name == "Title")
        {
            // 씬 내의 Player Image를 찾아서 바인딩
            GameObject go = GameObject.Find("Player");
            GameObject name = GameObject.Find("ShowName");
            GameObject level = GameObject.Find("ShowLevel");
            GameObject xp = GameObject.Find("ShowXp");

            if (go != null)
            {
                player = go.GetComponent<Image>();
                ApplySprite();  // num에 맞춰 스프라이트 적용
            }
            else
            {
                Debug.LogWarning("[NowCharacterManager] PlayerImage 오브젝트를 찾지 못함");
            }
            if (name != null && level != null && xp != null)
            {
                ShowName = name.GetComponent<TMP_Text>();
                ShowLevel = level.GetComponent<TMP_Text>();
                ShowXP = xp.GetComponent<TMP_Text>();

            }
            var hpGO = GameObject.Find("ShowHp");
            var dmgGO = GameObject.Find("ShowDmg");
            if (hpGO != null) ShowHP = hpGO.GetComponent<TMP_Text>();
            if (dmgGO != null) ShowDmg = dmgGO.GetComponent<TMP_Text>();

            var creditGO = GameObject.Find("ShowCredit");
            if (creditGO != null)
                ShowCredit = creditGO.GetComponent<TMP_Text>();
            else
                Debug.LogWarning("[NowCharacterManager] ShowCredit 텍스트 오브젝트를 찾지 못함");

            // 바인딩 후 반드시 최신값으로 갱신


            NowCharacterHp = GetCurrentPlayerHp();
            NowCharacterDmg = GetCurrentPlayerDamage();

            CheckCharacter();
            ShowCredit.text = $"Credit : {Credit}";
        }
    }

    void ApplySprite()
    {
        if (player == null) return;

        switch (num)
        {
            case 1: player.sprite = Reina; break;
            case 2: player.sprite = Rwen; break;
            case 3: player.sprite = Zeka; break;
            case 4: player.sprite = Hera; break;
            default: player.sprite = defaultSprite; break;
        }
    }


    void SelectCharacter()
    {
        if (num == 1)
        {
            player.sprite = Reina;
            PlayerPrefs.SetInt("SelectedNum", num);
            CheckCharacter();
        }
        else if (num == 2)
        {
            player.sprite = Rwen;
            PlayerPrefs.SetInt("SelectedNum", num);
            CheckCharacter();
        }
        else if (num == 3)
        {
            player.sprite = Zeka;
            PlayerPrefs.SetInt("SelectedNum", num);
            CheckCharacter();
        }
        else if (num == 4)
        {
            player.sprite = Hera;
            PlayerPrefs.SetInt("SelectedNum", num);
            CheckCharacter();
        }
        else if (num == 0)
        {
            player.sprite = Reina;
            PlayerPrefs.SetInt("SelectedNum", num);
            CheckCharacter();
        }
        PlayerPrefs.Save();
    }


    public Sprite GetSelectedSprite()
    {
        switch (num)
        {
            case 1: return Reina;
            case 2: return Rwen;
            case 3: return Zeka;
            case 4: return Hera;
            default: return defaultSprite;
        }
    }

    public Sprite GetPracticeSprite()
    {
        switch (num)
        {
            case 1: return Lreina;
            case 2: return Lrwen;
            case 3: return Lzeka;
            case 4: return Lhera;
            default: return Ldefault;
        }
    }





    //캐릭터 정보 관련 함수들

    public void CheckCharacter()
    {
        if (num == 1 || num == 0)
        {
            ShowName.text = $"이름 : {name1}";
            ShowLevel.text = $"레벨 : {Level1}";
            ShowXP.text = $"경험치 : {NowXp1:F2} / 100";
            ShowHP.text = $"체력 : {NowCharacterHp}";
            ShowDmg.text = $"공격력 : {NowCharacterDmg}";
        }
        else if (num == 2)
        {
            ShowName.text = $"이름 : {name2}";
            ShowLevel.text = $"레벨 : {Level2}";
            ShowXP.text = $"경험치 : {NowXp2:F2} / 100";
            ShowHP.text = $"체력 : {NowCharacterHp}";
            ShowDmg.text = $"공격력 : {NowCharacterDmg}";
        }
        else if (num == 3)
        {
            ShowName.text = $"이름 : {name3}";
            ShowLevel.text = $"레벨 : {Level3}";
            ShowXP.text = $"경험치 : {NowXp3:F2} / 100";
            ShowHP.text = $"체력 : {NowCharacterHp}";
            ShowDmg.text = $"공격력 : {NowCharacterDmg}";
        }
        else if (num == 4)
        {
            ShowName.text = $"이름 : {name4}";
            ShowLevel.text = $"레벨 : {Level4}";
            ShowXP.text = $"경험치 : {NowXp4:F2} / 100";
            ShowHP.text = $"체력 : {NowCharacterHp}";
            ShowDmg.text = $"공격력 : {NowCharacterDmg}";
        }
    }

    public void SaveCharacterAbility()
    {
        PlayerPrefs.SetString("name1", name1);
        PlayerPrefs.SetInt("Level1", Level1);
        PlayerPrefs.SetFloat("NowXp1", NowXp1);

        PlayerPrefs.SetString("name2", name2);
        PlayerPrefs.SetInt("Level2", Level2);
        PlayerPrefs.SetFloat("NowXp2", NowXp2);

        PlayerPrefs.SetString("name3", name3);
        PlayerPrefs.SetInt("Level3", Level3);
        PlayerPrefs.SetFloat("NowXp3", NowXp3);

        PlayerPrefs.SetString("name4", name4);
        PlayerPrefs.SetInt("Level4", Level4);
        PlayerPrefs.SetFloat("NowXp4", NowXp4);

        PlayerPrefs.Save();

    }


    public void GainXp(float amount)
    {
        Debug.Log("GainXp Called");
        switch (num)
        {
            case 0:
                NowXp1 += amount;
                CheckLevelUp(ref NowXp1, ref Level1);
                Debug.Log("NowXp1 = " + NowXp1);
                break;
            case 1:
                NowXp1 += amount;
                CheckLevelUp(ref NowXp1, ref Level1);
                Debug.Log("NowXp1 = " + NowXp1);
                break;
            case 2:
                NowXp2 += amount;
                CheckLevelUp(ref NowXp2, ref Level2);
                break;
            case 3:
                NowXp3 += amount;
                CheckLevelUp(ref NowXp3, ref Level3);
                break;
            case 4:
                NowXp4 += amount;
                CheckLevelUp(ref NowXp4, ref Level4);
                break;
        }
        // UI 갱신 & 저장

        SaveCharacterAbility();
    }


    public void CheckLevelUp(ref float xp, ref int lvl)
    {
        if (xp >= 100)
        {
            lvl++;
            xp = 0;
        }
    }
    public Sprite GetSprite(int idx)
    {
        switch (idx)
        {
            case 0: return Reina;
            case 1: return Reina;
            case 2: return Rwen;
            case 3: return Zeka;
            case 4: return Hera;
            default: return defaultSprite;
        }
    }
    public string GetName(int idx)
    {
        switch (idx)
        {
            case 0: return name1;
            case 1: return name1;
            case 2: return name2;
            case 3: return name3;
            case 4: return name4;
            default: return name1;
        }
    }
    public int GetLevel(int idx)
    {
        switch (idx)
        {
            case 0: return Level1;
            case 1: return Level1;
            case 2: return Level2;
            case 3: return Level3;
            case 4: return Level4;
            default: return Level1;
        }
    }
    public float GetXp(int idx)
    {
        switch (idx)
        {
            case 0: return NowXp1;
            case 1: return NowXp1;
            case 2: return NowXp2;
            case 3: return NowXp3;
            case 4: return NowXp4;
            default: return NowXp1;
        }
    }


    public int GetCurrentLevel()
    {
        switch (num)
        {
            case 1: return Level1;
            case 2: return Level2;
            case 3: return Level3;
            case 4: return Level4;
            default: return 1;
        }
    }

    // 아래 게터들을 통해 PlayerController 등에서 읽어갑니다.
    public float GetCurrentMoveSpeed()
    {
        float BaseSpeed = abilities[num - 1].GetMoveSpeed(GetCurrentLevel());
        return BaseSpeed + MoveSpeedBonus;
    }

    public float GetCurrentRocketSpeed()
    {
        float BaseRocketSpeed = abilities[num - 1].GetRocketSpeed(GetCurrentLevel());
        return BaseRocketSpeed + RocketSpeedBonus;
    }

    public float GetCurrentDashDistance()
    {
        float BaseDashDisTance = abilities[num - 1].GetDashDistance(GetCurrentLevel());
        return BaseDashDisTance + DashDistanceBonus;
    }

    public float GetCurrentDashDuration(){
        float BaseDashDuration = abilities[num - 1].GetDashDuration(GetCurrentLevel());
        return BaseDashDuration - DashDurationBonus;
    }
    public float GetCurrentDashCooldown()
    {
        float BaseDashCool = abilities[num - 1].GetDashCooldown(GetCurrentLevel());
        return BaseDashCool - DashCoolBonus;
    }
    public float GetCurrentRocketCool()
    {
        float BaseRocketCool = abilities[num - 1].GetRocketCool(GetCurrentLevel());
        return BaseRocketCool - RocketCoolBonus;
    }
    public int GetCurrentPlayerHp()
    {
        int BaseHp = abilities[num - 1].GetPlayerHp(GetCurrentLevel());
        return BaseHp + (int)HpBonus;
    }
    public int GetCurrentPlayerDamage()
    {
        int BaseDamage = abilities[num - 1].GetPlayerDamage(GetCurrentLevel());
        return BaseDamage + (int)DamageBonus;
    }





    public void GetCredit(int KillCount)
    {
        Credit = Credit + (KillCount * 100);
        PlayerPrefs.SetInt("SaveCredit", Credit);
        PlayerPrefs.Save();

    }
    public void PayCredit(int ItemPrice)
    {

        Credit = Credit - ItemPrice;
        PlayerPrefs.SetInt("SaveCredit", Credit);
        PlayerPrefs.Save();

    } 
    public void NowCredit()
    {
        ShowCredit.text = $"Credit : {Credit}";
        Debug.Log($"Credit = {Credit}");
        PlayerPrefs.SetInt("SaveCredit", Credit);
        PlayerPrefs.Save();
    }
    public int ReturnCredit()
    {
        return Credit;
    }

    /*
    public int DamageBonus = 0;
    public float MoveSpeedBonus = 0;
    public float RocketSpeedBonus = 0;
    public float RocketCoolBonus = 0;

    public float DashDistanceBonus = 0;
    public float DashDurationBonus = 0;
    public float DashCoolBonus = 0;

    public int HpBonus = 0;
    public int XpBonus = 0;
    */

    public void AddDamage(float amount)
    {
        DamageBonus += amount;
    }
    public void AddMoveSpeed(float amount)
    {
        MoveSpeedBonus += amount;
    }
    public void AddRocketSpeed(float amount)
    {
        RocketSpeedBonus += amount;
    }
    public void AddRocketCool(float amount)
    {
        RocketCoolBonus += amount;
    }
    public void AddDashDis(float amount)
    {
        DashDistanceBonus += amount;
    }
    public void AddDashdur(float amount)
    {
        DashDurationBonus += amount;
    }
    public void AddDashCool(float amount)
    {
        DashCoolBonus += amount;
    }
    public void AddHp(float amount)
    {
        HpBonus += amount;
    }


    public void AddCredit()
    {
        Credit = Credit + 10000;
    }


    void SaveBonusData()
    {
        PlayerPrefs.SetFloat("DamageBonus", DamageBonus);
        PlayerPrefs.SetFloat("MoveSpeedBonus", MoveSpeedBonus);
        PlayerPrefs.SetFloat("RocketSpeedBonus", RocketSpeedBonus);
        PlayerPrefs.SetFloat("RocketCoolBonus", RocketCoolBonus);
        PlayerPrefs.SetFloat("DashDistanceBonus", DashDistanceBonus);
        PlayerPrefs.SetFloat("DashDurationBonus", DashDurationBonus);

        PlayerPrefs.SetFloat("DashCoolBonus", DashCoolBonus);
        PlayerPrefs.SetFloat("HpBonus", HpBonus);
        // … 나머지 보너스도 다 저장 …
    }
}

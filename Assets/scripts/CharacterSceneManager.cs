using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class CharacterSceneManager : MonoBehaviour
{

    [Header("캐릭터 정보 패널")]
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private Image illustration;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text xpText;
    [SerializeField] private TMP_Text movespeedtxt;
    [SerializeField] private TMP_Text rocketspeedtxt;
    [SerializeField] private TMP_Text rocketCooltxt;
    [SerializeField] private TMP_Text dashdistancetxt;
    [SerializeField] private TMP_Text dashdurationtxt;
    [SerializeField] private TMP_Text dashcooltxt;
    [SerializeField] private TMP_Text PlayerHP;
    [SerializeField] private TMP_Text PlayerDamage;



    [Header("캐릭터 일러스트")]
    [SerializeField] private Sprite ReinaIllust;
    [SerializeField] private Sprite RwenIllust;
    [SerializeField] private Sprite ZekaIllust;
    [SerializeField] private Sprite HeraIllust;

    private NowCharacterManager NowInfo;
   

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
        
        infoPanel.SetActive(false);
        NowInfo = NowCharacterManager.Instance;
    }

    public string SelectTitleScene = "Title";



    public void SelectBackButton()
    {
        SceneManager.LoadScene(SelectTitleScene);
    }


    public void ShowInfo1()
    {
        int idx = NowInfo.num;

        illustration.sprite = ReinaIllust;
        float mv = NowInfo.GetCurrentMoveSpeed();
        float rs = NowInfo.GetCurrentRocketSpeed();
        float rc = NowInfo.GetCurrentRocketCool();
        float dd = NowInfo.GetCurrentDashDistance();
        float dur = NowInfo.GetCurrentDashDuration();
        float cd = NowInfo.GetCurrentDashCooldown();
        int Chp = NowInfo.GetCurrentPlayerHp();
        int CDmg = NowInfo.GetCurrentPlayerDamage();
        PlayerDamage.text = $"공격력 : {CDmg}";

        nameText.text = $"이름 : {NowInfo.GetName(1)}";
        levelText.text = $"레벨 : {NowInfo.GetLevel(1)}";
        xpText.text = $"경험치 : {NowInfo.GetXp(1)}";
        movespeedtxt.text = $"이동 속도 : {mv}";
        rocketspeedtxt.text = $"로켓 속도 : {rs}";
        rocketCooltxt.text = $"로켓 쿨타임 : {rc}";
        dashdistancetxt.text = $"대쉬 거리 : {dd}";
        dashdurationtxt.text = $"대쉬 속도 : {dur}";
        dashcooltxt.text = $"대쉬 쿨타임 : {cd}";
        PlayerHP.text = $"체력 : {Chp}";
        infoPanel.SetActive(true);

    }
    public void ShowInfo2()
    {
        int idx = NowInfo.num;
        NowInfo.num = 2;
        illustration.sprite = RwenIllust;
        float mv = NowInfo.GetCurrentMoveSpeed();
        float rs = NowInfo.GetCurrentRocketSpeed();
        float rc = NowInfo.GetCurrentRocketCool();
        float dd = NowInfo.GetCurrentDashDistance();
        float dur = NowInfo.GetCurrentDashDuration();
        float cd = NowInfo.GetCurrentDashCooldown();
        int Chp = NowInfo.GetCurrentPlayerHp();
        int CDmg = NowInfo.GetCurrentPlayerDamage();
        PlayerDamage.text = $"공격력 : {CDmg}";

        nameText.text = $"이름 : {NowInfo.GetName(2)}";
        levelText.text = $"레벨 : {NowInfo.GetLevel(2)}";
        xpText.text = $"경험치 : {NowInfo.GetXp(2)}";
        movespeedtxt.text = $"이동 속도 : {mv}";
        rocketspeedtxt.text = $"로켓 속도 : {rs}";
        rocketCooltxt.text = $"로켓 쿨타임 : {rc}";
        dashdistancetxt.text = $"대쉬 거리 : {dd}";
        dashdurationtxt.text = $"대쉬 속도 : {dur}";
        dashcooltxt.text = $"대쉬 쿨타임 : {cd}";
        PlayerHP.text = $"체력 : {Chp}";
        infoPanel.SetActive(true);

        NowInfo.num = idx;

    }

    public void ShowInfo3()
    {
        int idx = NowInfo.num;
        NowInfo.num = 3;
        illustration.sprite = ZekaIllust;
        float mv = NowInfo.GetCurrentMoveSpeed();
        float rs = NowInfo.GetCurrentRocketSpeed();
        float rc = NowInfo.GetCurrentRocketCool();
        float dd = NowInfo.GetCurrentDashDistance();
        float dur = NowInfo.GetCurrentDashDuration();
        float cd = NowInfo.GetCurrentDashCooldown();
        int Chp = NowInfo.GetCurrentPlayerHp();
        int CDmg = NowInfo.GetCurrentPlayerDamage();
        PlayerDamage.text = $"공격력 : {CDmg}";

        nameText.text = $"이름 : {NowInfo.GetName(3)}";
        levelText.text = $"레벨 : {NowInfo.GetLevel(3)}";
        xpText.text = $"경험치 : {NowInfo.GetXp(3)}";
        movespeedtxt.text = $"이동 속도 : {mv}";
        rocketspeedtxt.text = $"로켓 속도 : {rs}";
        rocketCooltxt.text = $"로켓 쿨타임 : {rc}";
        dashdistancetxt.text = $"대쉬 거리 : {dd}";
        dashdurationtxt.text = $"대쉬 속도 : {dur}";
        dashcooltxt.text = $"대쉬 쿨타임 : {cd}";
        PlayerHP.text = $"체력 : {Chp}";
        infoPanel.SetActive(true);

        NowInfo.num = idx;

    }

    public void ShowInfo4()
    {
        int idx = NowInfo.num;
        NowInfo.num = 4;
        illustration.sprite = HeraIllust;
        float mv = NowInfo.GetCurrentMoveSpeed();
        float rs = NowInfo.GetCurrentRocketSpeed();
        float rc = NowInfo.GetCurrentRocketCool();
        float dd = NowInfo.GetCurrentDashDistance();
        float dur = NowInfo.GetCurrentDashDuration();
        float cd = NowInfo.GetCurrentDashCooldown();
        int Chp = NowInfo.GetCurrentPlayerHp();
        int CDmg = NowInfo.GetCurrentPlayerDamage();
        PlayerDamage.text = $"공격력 : {CDmg}";

        nameText.text = $"이름 : {NowInfo.GetName(4)}";
        levelText.text = $"레벨 : {NowInfo.GetLevel(4)}";
        xpText.text = $"경험치 : {NowInfo.GetXp(4)}";
        movespeedtxt.text = $"이동 속도 : {mv}";
        rocketspeedtxt.text = $"로켓 속도 : {rs}";
        rocketCooltxt.text = $"로켓 쿨타임 : {rc}";
        dashdistancetxt.text = $"대쉬 거리 : {dd}";
        dashdurationtxt.text = $"대쉬 속도 : {dur}";
        dashcooltxt.text = $"대쉬 쿨타임 : {cd}";
        PlayerHP.text = $"체력 : {Chp}";
        infoPanel.SetActive(true);

        NowInfo.num = idx;

    }


    public void CloseInfo()
    {
        infoPanel.SetActive(false);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

[System.Serializable]
public class ItemList
{
    [Header("카테고리")]
    public string ItemCategory = "Attack";

    [Header("가격")]
    public int ItemPrice = 1000;



    [Header("아이템 넘버")]
    public int ItemNumber = 1;


    [Header("효과 변화치")]
    public float IncreaseProperty = 0.5f;
    [Header("최대 구매 횟수")]
    public int MaxPurchaseCount = 5;

    [HideInInspector]
    public int CurrentPurchaseCount = 0;



    public int GetItemNumber() =>
        ItemNumber;
    public int GetItemPrice() =>
        ItemPrice;
    public float GetEffect() =>
        IncreaseProperty;


    // 게터들

}


public class ShopManager : MonoBehaviour
{

    [SerializeField] private List<Button> ItemCategories;
    [SerializeField] private List<GameObject> Panels;

    [Header("크레딧")]
    [SerializeField] public TMP_Text ShowCredit;
    public int ShopCredit;

    [Header("아이템 데이터")]
    public ItemList[] Item = new ItemList[40];

    [Header("구매")]
    [SerializeField] private Button[] buttons;
    public int ItemNumber { get; private set; }
    public int ItemPrice;
    public float Effect;

    [SerializeField]public TMP_Text Warning;



    // Start is called before the first frame update
    void Start()
    {
        ShowShopCredit();

        for (int i = 0; i < buttons.Length; i++)
        {
            int idx = i;  // 꼭 복사해서 캡처해야 합니다
            buttons[idx].onClick.AddListener(() => OnButtonClicked(idx));
            if (Item[idx].CurrentPurchaseCount >= Item[idx].MaxPurchaseCount)
                buttons[idx].interactable = false;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void Awake()
    {
        for (int i = 0; i < ItemCategories.Count; i++)
        {
            int idx = i;  // 클로저 문제 방지용
            ItemCategories[idx].onClick.AddListener(() => ShowCategory(idx));
        }

        // 시작 시 첫 패널만 보여주고 나머지는 숨기기
        ShowCategory(0);

    }

    private void ShowCategory(int idx)
    {
        for (int i = 0; i < Panels.Count; i++)
        {
            Panels[i].SetActive(i == idx);
        }
    }

    public string SelectTitleScene = "Title";



    public void SelectBackButton()
    {
        SceneManager.LoadScene(SelectTitleScene);
    }

    public void ShowShopCredit()
    {
        ShopCredit = NowCharacterManager.Instance.ReturnCredit();
        ShowCredit.text = $"{ShopCredit}";

    }


    private void OnButtonClicked(int idx)
    {
        ItemNumber = idx;
        Debug.Log($"버튼 {idx} 번이 눌렸습니다. number = {ItemNumber}");
        // TODO: number를 이용해 원하는 로직 실행

        PurchaseItem(ItemNumber);
    }




    //여기서부터 40개의 아이템 별 구매버튼 함수

    public void PurchaseItem(int idx)
    {
        var data = Item[idx];
        ItemPrice = Item[idx].GetItemPrice();
        Effect = Item[idx].GetEffect();
        string cat = Item[idx].ItemCategory;
        Debug.Log($"Price = {ItemPrice}");
        Debug.Log($"Effect = {Effect}");
        if (data.CurrentPurchaseCount >= data.MaxPurchaseCount)
        {
            Warning.text = $"이 아이템은 최대 {data.MaxPurchaseCount}회까지 구매 가능합니다";
            buttons[idx].interactable = false;
            return;
        }
        

        if (ShopCredit >= ItemPrice)
        {
            NowCharacterManager.Instance.PayCredit(ItemPrice);
            
            if(cat == "DamageUp")
            {
                NowCharacterManager.Instance.AddDamage(Effect);
                Warning.text = $"공격력 증가 구매";
            }
            else if (cat == "MoveSpeedUp")
            {
                NowCharacterManager.Instance.AddMoveSpeed(Effect);
                Warning.text = $"이동속도 증가 구매";
            }
            else if (cat == "RocketSpeedUp")
            {
                NowCharacterManager.Instance.AddRocketSpeed(Effect);
                Warning.text = $"로켓속도 증가 구매";
            }
            else if (cat == "RocketCoolDown")
            {
                NowCharacterManager.Instance.AddRocketCool(Effect);
                Warning.text = $"로켓 쿨타임 감소 구매";
            }
            else if (cat == "DashDistanceUp")
            {
                NowCharacterManager.Instance.AddDashDis(Effect);
                Warning.text = $"대쉬 거리 증가 구매";
            }
            else if (cat == "DashDurationUp")
            {
                NowCharacterManager.Instance.AddDashdur(Effect);
                Warning.text = $"대쉬속도 증가 구매";
            }
            else if (cat == "DashCoolDown")
            {
                NowCharacterManager.Instance.AddDashCool(Effect);
                Warning.text = $"대쉬 쿨타임 감소 구매";
            }
            else if (cat == "HPUp")
            {
                NowCharacterManager.Instance.AddHp(Effect);
                Warning.text = $"체력 증가 구매";
            }
            data.CurrentPurchaseCount++;
            if (data.CurrentPurchaseCount >= data.MaxPurchaseCount)
                buttons[idx].interactable = false;
        }
        else
        {
            Warning.text = $"크레딧이 부족합니다";

        }

        
        ShowShopCredit();
    }
}
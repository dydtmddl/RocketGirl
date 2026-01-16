using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;


public class TitleManager : MonoBehaviour
{

    [Header("Exit UI")]
    public GameObject quitPanel;
    public Button yesBtn;
    public Button noBtn;

    bool showing;

    // Start is called before the first frame update

    private void Awake()
    {
        if (quitPanel != null) quitPanel.SetActive(false);
        if (yesBtn != null) yesBtn.onClick.AddListener(OnYes);
        if (noBtn != null) noBtn.onClick.AddListener(OnNo);
    }

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // 타이틀 씬에서만 반응하게 하고 싶으면 아래 가드 사용
            // if (SceneManager.GetActiveScene().name != "Title") return;

            ToggleQuitPanel(true);
        }
    }

    void ToggleQuitPanel(bool show)
    {
        showing = show;
        if (quitPanel != null) quitPanel.SetActive(show);
        // 필요하면 게임 멈춤
        // Time.timeScale = show ? 0f : 1f;
    }

    void OnYes()
    {
        // 에디터/디바이스 둘 다 종료 처리
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void OnNo()
    {
        ToggleQuitPanel(false);
    }








    public string SelectStartScene = "SelectGame";
    public string SelectCharacterScene = "SelectCharacter";
    
    public string SelectOptionScene = "Option";
    public string SelectInGameScene = "InGame";
    public string SelectShopScene = "Shop";

    public void SelctStartButton()
    {
        SceneManager.LoadScene(SelectStartScene);
    }
    public void SelectCharacterButton()
    {
        SceneManager.LoadScene(SelectCharacterScene);
    }
    
    public void SelectOptionButton()
    {
        SceneManager.LoadScene(SelectOptionScene);
    }
    public void SelectPracticeButton()
    {
        SceneManager.LoadScene(SelectInGameScene);
    }

    public void SelectShopButton()
    {
        SceneManager.LoadScene(SelectShopScene);
    }



}


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class BossIntroPanel : MonoBehaviour
{
    [SerializeField] private GameObject introPanel;
    [SerializeField] private Button backButton;
    [SerializeField] private Button startButton;

    // Start is called before the first frame update
    void Start()
    {
        introPanel.SetActive(true);
        Time.timeScale = 0f;

        backButton.onClick.AddListener(SelectBack);
        startButton.onClick.AddListener(SelectStart);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void SelectStart()
    {
        introPanel.SetActive(false);
        Time.timeScale = 1f;

    }
    private void SelectBack()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("BossSelect");
    }
}

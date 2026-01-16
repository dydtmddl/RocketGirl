using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class BossHpManager : MonoBehaviour
{
    public static BossHpManager Instance;
    [SerializeField] private Slider BossHpSlider;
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
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject); // ÇÊ¿ä ½Ã
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void UpdateBossHp(float normalized)
    {
        BossHpSlider.value = normalized;
    }
    public void ShowBossHp(bool show)
    {
        BossHpSlider.gameObject.SetActive(show);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SelectGameManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public string SelectTitleScene = "Title";

    public string SelectNormal = "InGame2";
    public string SelectBoss = "BossSelect";
    public string SelectBoss1 = "Boss1";
    public void SelectNormalButton()
    {
        SceneManager.LoadScene(SelectNormal);
    }
    public void SelectVossButton()
    {
        SceneManager.LoadScene(SelectBoss);
    }
    public void SelectBoss1Button()
    {
        SceneManager.LoadScene(SelectBoss1);
    }
    public void SelectBackButton()
    {
        SceneManager.LoadScene(SelectTitleScene);
    }
}

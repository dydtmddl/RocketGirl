using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageSceneManager : MonoBehaviour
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
    public string SelectChapter1 = "Chap1";
    public string SelectChapter2 = "Chap2";
    public string SelectChapter3 = "Chap3";
    public string SelectChapter4 = "Chap4";
    public string SelectChapter5 = "Chap5";
    public string SelectChapter6 = "Chap6";
    public string SelectChapter7 = "Chap7";

    public string SelectChapter8 = "Chap8";



    public void SelectBackButton()
    {
        SceneManager.LoadScene(SelectTitleScene);
    }
    public void SelectChapterButton1()
    {
        SceneManager.LoadScene(SelectChapter1);
    }
    public void SelectChapterButton2()
    {
        SceneManager.LoadScene(SelectChapter2);
    }
    public void SelectChapterButton3()
    {
        SceneManager.LoadScene(SelectChapter3);
    }
    public void SelectChapterButton4()
    {
        SceneManager.LoadScene(SelectChapter4);
    }
    public void SelectChapterButton5()
    {
        SceneManager.LoadScene(SelectChapter5);
    }
    public void SelectChapterButton6()
    {
        SceneManager.LoadScene(SelectChapter6);
    }
    public void SelectChapterButton7()
    {
        SceneManager.LoadScene(SelectChapter7);
    }
    public void SelectChapterButton8()
    {
        SceneManager.LoadScene(SelectChapter8);
    }

}

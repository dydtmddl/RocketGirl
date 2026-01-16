using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PracticeSceneManager : MonoBehaviour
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



    public void SelectBackButton()
    {
        SceneManager.LoadScene(SelectTitleScene);
    }
}

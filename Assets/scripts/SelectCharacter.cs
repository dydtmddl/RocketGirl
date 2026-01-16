using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class SelectCharacter : MonoBehaviour
{
    public TMP_Text Select1;
    public TMP_Text Select2;
    public TMP_Text Select3;
    public TMP_Text Select4;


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
        Select1.gameObject.SetActive(false);
        Select2.gameObject.SetActive(false);
        Select3.gameObject.SetActive(false);
        Select4.gameObject.SetActive(false);
        if (Cnumber == 1)
        {
            Select1.gameObject.SetActive(true);
        }
        else if (Cnumber == 2)
        {
            Select2.gameObject.SetActive(true);
        }
        else if (Cnumber == 3)
        {
            Select3.gameObject.SetActive(true);
        }
        else if (Cnumber == 4)
        {
            Select4.gameObject.SetActive(true);
        }

    }


    public Charactertype Ctype = Charactertype.none;
    public static int Cnumber = 1;



    public void Select(int Character)
    {
        Ctype = (Charactertype)Character;


        if (Ctype == Charactertype.Reina)
        {
            

            Cnumber = 1;
            CheckCharacter();
        }
        else if (Ctype == Charactertype.Rwen)
        {

            
            Cnumber = 2;
            CheckCharacter();
        }
        else if (Ctype == Charactertype.Zeka)
        {
           
            Cnumber = 3;
            CheckCharacter();
        }
        else if (Ctype == Charactertype.Hera)
        {
            
            Cnumber = 4;
            CheckCharacter();
        }
        // 타이틀 메니저를 싱글톤으로 만들어버리셈

        NowCharacterManager.Instance.num = Cnumber;
    }
    public void CheckCharacter()
    {
        if (Cnumber == 1)
        {
            Select1.gameObject.SetActive(true);
            
            Select2.gameObject.SetActive(false);
            Select3.gameObject.SetActive(false);
            Select4.gameObject.SetActive(false);
        }
        else if (Cnumber == 2)
        {
            Select2.gameObject.SetActive(true);
            Select1.gameObject.SetActive(false);
            
            Select3.gameObject.SetActive(false);
            Select4.gameObject.SetActive(false);
        }
        else if (Cnumber == 3)
        {
            Select3.gameObject.SetActive(true);
            Select1.gameObject.SetActive(false);
            Select2.gameObject.SetActive(false);
           
            Select4.gameObject.SetActive(false);
        }
        else if (Cnumber == 4)
        {
            Select4.gameObject.SetActive(true);
            Select1.gameObject.SetActive(false);
            Select2.gameObject.SetActive(false);
            Select3.gameObject.SetActive(false);
            
        }
    }


}

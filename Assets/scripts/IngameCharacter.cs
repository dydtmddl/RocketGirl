using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]

public class IngameCharacter : MonoBehaviour
{
    

    private SpriteRenderer Character;

    private NowCharacterManager NowCharacterHp;
    

    public int CharacterHealth = 3;
    public int MaxHealth = 3;


    // Start is called before the first frame update
    void Start()
    {
        var Lcharacter = NowCharacterManager.Instance;
        if(Lcharacter != null)
        {
            Character.sprite = Lcharacter.GetPracticeSprite();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void Awake()
    {
        

        Character = GetComponent<SpriteRenderer>();
        NowCharacterHp = NowCharacterManager.Instance;
        

    }


}

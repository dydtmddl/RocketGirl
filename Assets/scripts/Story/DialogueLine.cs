using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum SpeakerSide {Default, Left, Right}

[System.Serializable]
public struct DialogueLine
{
    public Sprite leftSprite;   // Char1에 들어갈 스프라이트
    public Sprite rightSprite;  // Char2에 들어갈 스프라이트
    [TextArea]
    public string text;

    public Sprite Illustration;

    public SpeakerSide speaker;
}

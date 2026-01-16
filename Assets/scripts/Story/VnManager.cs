using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VnManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        NextButton.onClick.AddListener(OnNext);
        ShowLine();
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    [Header("UI 참조")]
    public Image[] CharSlots;
    public TextMeshProUGUI DialogueText;
    public Button NextButton;

    [Header("데이터")]
    public Chap1Data ChapterData;

    [Header("투명도")]
    [Range(0, 1)] public float ActiveAlpha = 1f;
    [Range(0, 1)] public float InActiveAlpha = 0.5f;

    [Header("Illustration Overlay")]
    public Image illustrationImage;

    private int idx = 0;


    void ShowLine()
    {
        var line = ChapterData.lines[idx];
        if (line.Illustration != null)
        {
            illustrationImage.gameObject.SetActive(true);
            illustrationImage.sprite = line.Illustration;
        }
        else
        {
            illustrationImage.gameObject.SetActive(false);
        }
        CharSlots[0].sprite = line.leftSprite;
        CharSlots[1].sprite = line.rightSprite;

        if (line.speaker == SpeakerSide.Left)
        {
            SetAlpha(CharSlots[0], ActiveAlpha);
            SetAlpha(CharSlots[1], InActiveAlpha);
        }
        else if(line.speaker == SpeakerSide.Right)
        {
            SetAlpha(CharSlots[0], InActiveAlpha);
            SetAlpha(CharSlots[1], ActiveAlpha);
        }
        else
        {
            SetAlpha(CharSlots[0], ActiveAlpha);
            SetAlpha(CharSlots[1], ActiveAlpha);
        }
        StopAllCoroutines();
        StartCoroutine(TypeText(line.text));

    }

    IEnumerator TypeText(string full)
    {
        DialogueText.text = "";
        foreach (var c in full)
        {
            DialogueText.text += c;
            yield return new WaitForSeconds(0.03f);
        }
    }

    void OnNext()
    {
        idx++;
        if (idx < ChapterData.lines.Length)
            ShowLine();
        else
            EndChapter();


    }

    void SetAlpha(Image img, float a)
    {
        var c = img.color;
        c.a = a;
        img.color = c;
    }
    void EndChapter()
    {
        SceneManager.LoadScene("Ingame");
    }
}

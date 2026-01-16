using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JoyManager : MonoBehaviour, 
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    



    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform handle;
    [SerializeField, Range(0, 0.5f)] private float deadZone = 0.1f;
    private Vector2 input = Vector2.zero;

    float halfwidth, halfheight;

    void Awake()
    {
        halfwidth = background.rect.width * 0.5f;
        halfheight = background.rect.height * 0.5f;
        handle.anchoredPosition = Vector2.zero;

    }

    

    public float Horizontal => input.x;
    public float Vertical => input.y;

    public void OnPointerDown(PointerEventData e)
    {
        OnDrag(e);
    }

    public void OnDrag(PointerEventData e)
    {
        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background, e.position, e.pressEventCamera, out local))
            return;

        // -1 ~ +1 범위로 정규화
        Vector2 raw = new Vector2(local.x / halfwidth,
                                  local.y / halfheight);

        // dead zone 처리
        if (raw.magnitude < deadZone)
            raw = Vector2.zero;
        else if (raw.magnitude > 1f)
            raw = raw.normalized;

        input = raw;

        // 손잡이 이동: raw(-1~1) × halfWidth/halfHeight
        handle.anchoredPosition = new Vector2(
            raw.x * halfwidth,
            raw.y * halfheight
        );
    }

    public void OnPointerUp(PointerEventData e)
    {
        input = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }
}

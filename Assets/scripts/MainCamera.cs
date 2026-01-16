using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class MainCamera : MonoBehaviour
{
    private float targetAspect = 1920f / 1080f;
    // Start is called before the first frame update
    void Start()
    {
        Camera cam = GetComponent<Camera>();

        // 현재 화면 비율
        float windowAspect = Screen.width / (float)Screen.height;
        // 가로 기준 스케일
        float scaleHeight = windowAspect / targetAspect;

        if (scaleHeight < 1.0f)
        {
            // 세로가 좁으니 레터박스(상·하에 검은 띠)
            Rect rect = cam.rect;
            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;
            cam.rect = rect;
        }
        else
        {
            // 가로가 좁으니 필러박스(좌·우에 검은 띠)
            float scaleWidth = 1.0f / scaleHeight;
            Rect rect = cam.rect;
            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;
            cam.rect = rect;
        }
    
     }

    // Update is called once per frame
    void Update()
    {
        
    }
}

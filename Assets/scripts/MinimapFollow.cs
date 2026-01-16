using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MinimapFollow : MonoBehaviour
{

    public Transform target;
    public RectTransform MinimapRect;
    public GameObject PlayerIconPrefab;
    public Camera MinimapCamera;
    private GameObject playerIcon;
    private Transform PlayerTransform;


    void LateUpdate()
    {
        if (target == null) return;
        // 카메라의 Z(또는 Y) 위치는 고정하고 X,Y만 플레이어와 동기화
        Vector3 pos = target.position;
        pos.z = transform.position.z;    // 2D 사이드뷰라면 Z 고정
        // pos.y = transform.position.y; // 탑다운 뷰라면 Y 고정, 대신 pos.x/pos.z 사용
        transform.position = pos;
    }

    // Start is called before the first frame update
    void Start()
    {
        var playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO != null)
        {
            PlayerTransform = playerGO.transform;
            playerIcon = Instantiate(PlayerIconPrefab, MinimapRect);
            playerIcon.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerTransform != null && playerIcon != null)
        {
            UpdateIconPosition(PlayerTransform.position, playerIcon.GetComponent<RectTransform>());
        }
    }

    void UpdateIconPosition(Vector3 worldPos, RectTransform iconRect)
    {
        Vector3 vp = MinimapCamera.WorldToViewportPoint(worldPos);

        float x = (vp.x - 0.5f) * MinimapRect.rect.width;
        float y = (vp.y - 0.5f) * MinimapRect.rect.height;
        iconRect.anchoredPosition = new Vector2(x, y);
    }
}

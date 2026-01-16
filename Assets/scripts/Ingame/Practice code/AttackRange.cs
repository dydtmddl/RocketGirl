using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackRange : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private SpriteRenderer indicator;
    [SerializeField] private float radius = 3f;

    public float Radius => radius;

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
        indicator.enabled = false;
        indicator.transform.localScale = Vector3.one * Radius * 0.65f;
    }

    public void Show()
    {
        
        indicator.enabled = true;
        Debug.Log($"[AttackRange] Show() ¢º Position={indicator.transform.position}, Enabled={indicator.enabled}");
    }


    public void Hide() => indicator.enabled = false;
    public bool InRange(Vector3 target)
    {
        return Vector2.Distance(player.position, target) <= radius*2.6f;
    }
}
 
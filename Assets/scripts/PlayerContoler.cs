using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]

public class PlayerContoler : MonoBehaviour
{
    

    private Rigidbody2D rb;
    [SerializeField] private JoyManager joy;
    public float speed = 7f;

    [Header("대쉬 기능")]
    public float DashDistance = 3f;
    public float DashDuration = 0.2f;
    public float DashCooldown = 0.3f;
    [SerializeField] private Button dashButton;
    [SerializeField] private Image cooldownMask; // Filled Image
   


    private Vector2 MoveInput;
    private Vector2 LastMoveDistance = Vector2.right;
    private bool CanDash = true;


    // Start is called before the first frame update
    void Start()
    {
        cooldownMask.fillAmount = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        float h = joy.Horizontal;
        float v = joy.Vertical;
        MoveInput = new Vector2(h, v).normalized;

        // 입력이 있으면 마지막 방향 갱신
        if (MoveInput.sqrMagnitude > 0.01f)
            LastMoveDistance = MoveInput;

      
    }
    private void Awake()
    {
        

        rb = GetComponent<Rigidbody2D>();

        var CharacterAbility = NowCharacterManager.Instance;
        speed = CharacterAbility.GetCurrentMoveSpeed();
        DashDistance = CharacterAbility.GetCurrentDashDistance();
        DashDuration = CharacterAbility.GetCurrentDashDuration();
        DashCooldown = CharacterAbility.GetCurrentDashCooldown();
    }

    private void FixedUpdate()
    {
        Vector2 move = new Vector2(
            joy.Horizontal, joy.Vertical);

        rb.velocity = move * speed;
    }


    private IEnumerator Dash()
    {
        CanDash = false;

        Vector3 StartPos = rb.position;
        Vector3 TargetPos = StartPos + (Vector3)LastMoveDistance * DashDistance;

        float elapsed = 0f;
        while (elapsed < DashDuration)
        {
            rb.MovePosition(Vector3.Lerp(StartPos, TargetPos, elapsed / DashDuration));
            elapsed += Time.deltaTime;
            yield return null;

        }

        rb.MovePosition(TargetPos);
        yield return new WaitForSeconds(DashCooldown);
        CanDash = true;

    }

    public void OnDashButton()
    {
        if (CanDash)
        {
            Vector2 dashDir = MoveInput.sqrMagnitude > 0.01f ? MoveInput : LastMoveDistance;
            StartCoroutine(Dash());
            StartCoroutine(DashCoolDownRoutine());
        }
    }

    private IEnumerator DashCoolDownRoutine()
    {
        CanDash = false;
        dashButton.interactable = false;
        float t = DashCooldown;
        while(t > 0)
        {
            t -= Time.deltaTime;
            cooldownMask.fillAmount = t / DashCooldown;
            yield return null;
        }
        cooldownMask.fillAmount = 0;
        dashButton.interactable = true;
        CanDash = true;

    }

}

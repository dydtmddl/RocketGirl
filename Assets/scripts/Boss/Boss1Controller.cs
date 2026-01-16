using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Boss1Controller : MonoBehaviour
{
    public TMP_Text ShowBH;

    [Header("보스 스탯")]
    public int BossHp = 1000;
    public int ShowBossHp;
    private int CurrentHp;
    public float chaseSpeed = 2f;

    [Header("패턴")]
    public GameObject BossBulletPrefab;
    public float BossBulletSpeed = 10f;
    public Transform[] FirePoints;
    public float[] patternIntervals;

    [Header("페이즈 전환")]
    public float Phase2Threshold = 0.5f;
    public int Phase = 1;

    [Header("플레이어 참조")]
    public Transform playerTransform;

    [Header("페이즈2 ")]
    public float dashDistance = 7f;    // 대쉬 이동 거리
    public float dashDuration = 0.4f;  // 대쉬 시간
    public float dashCooldown = 5f;  // 대쉬 재시도까지 대기
    public float Phase2Bulletspeed = 15f;

    [Header("접촉 데미지")]
    public int contactDamage = 1;
    // Start is called before the first frame update
    void Start()
    {
        if (playerTransform == null)
        {
            var p = GameObject.FindWithTag("Player");
            if (p != null) playerTransform = p.transform;
        }
        CurrentHp = BossHp;
        ShowBossHp = 1000;
        ShowBH.text = $"{ShowBossHp} / 1000";
        BossHpManager.Instance.ShowBossHp(true);
        StartCoroutine(PhaseRoutine());

    }

    // Update is called once per frame
    void Update()
    {

        if (playerTransform != null && CurrentHp > 0)
        {
            // 1) 플레이어 방향 계산
            Vector3 dir = (playerTransform.position - transform.position).normalized;
            // 2) 추적 속도만큼 이동 (Time.deltaTime으로 부드럽게)
            transform.position += dir * chaseSpeed * Time.deltaTime;
        }

    }

    private IEnumerator PhaseRoutine()
    {
        while(CurrentHp > 0)
        {
            if (Phase == 1)
            {
                yield return StartCoroutine(Phase1());
            }
            else
            {
                yield return StartCoroutine(Phase2());
            }
        }
        
    }

    private IEnumerator Phase1()
    {
        while (CurrentHp > BossHp * Phase2Threshold)
        {
            // 1) 원형 다발 발사
            foreach (var fp in FirePoints)
            {
                var proj = Instantiate(BossBulletPrefab, fp.position, fp.rotation);
                var rb = proj.GetComponent<Rigidbody2D>();
                if (rb != null)
                    rb.velocity = fp.up * BossBulletSpeed;
            }

            // 2) patternIntervals[0] 초 동안, 1초마다 전 FirePoints에서 쫓아오는 탄환 발사
            float elapsed = 0f;
            while (elapsed < patternIntervals[0])
            {
                foreach (var fp in FirePoints)
                {
                    // 2-1) 발사 지점마다 탄환 생성
                    var chase = Instantiate(BossBulletPrefab, fp.position, Quaternion.identity);
                    var rb2 = chase.GetComponent<Rigidbody2D>();
                    if (rb2 != null && playerTransform != null)
                    {
                        // 2-2) 그 지점에서 플레이어 방향 계산
                        Vector2 dir = (playerTransform.position - fp.position).normalized;
                        rb2.velocity = dir * BossBulletSpeed;

                        // (선택) 탄환 회전하기
                        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                        chase.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
                    }
                }

                // 2-3) 1초 대기하고 elapsed 누적
                yield return new WaitForSeconds(1f);
                elapsed += 1f;
            }
            // 이 루프가 끝나면 다시 “원형 다발 → 쫓아오는 탄환” 순서로 반복
        }

        // 체력이 threshold 아래로 내려갔으니 Phase2 로 전환
        Phase = 2;
    }

    private IEnumerator Phase2()
    {
        while (CurrentHp > 0)
        {
            // 1) 8방향 탄환 발사 (원형 다발)
            foreach (var fp in FirePoints)
            {
                var proj = Instantiate(BossBulletPrefab, fp.position, fp.rotation);
                var rb = proj.GetComponent<Rigidbody2D>();
                if (rb != null)
                    rb.velocity = fp.up * Phase2Bulletspeed;
            }

            // 2) 잠깐 대기 (패턴 간격)
            yield return new WaitForSeconds(patternIntervals[1]);

            // 3) 플레이어 향해 몸통박치기(dash)
            if (playerTransform != null)
            {
                // 방향 및 목표 지점 계산
                Vector3 start = transform.position;
                Vector3 dir = (playerTransform.position - start).normalized;
                Vector3 end = start + dir * dashDistance;

                // 대쉬 움직임
                float elapsed = 0f;
                while (elapsed < dashDuration)
                {
                    transform.position = Vector3.Lerp(start, end, elapsed / dashDuration);
                    elapsed += Time.deltaTime;
                    yield return null;
                }
                transform.position = end;
            }

            // 4) 대쉬 쿨다운
            yield return new WaitForSeconds(dashCooldown);
        }

    }

    public void TakeDamage(int dmg)
    {
        ShowBossHp-= dmg;
        ShowBH.text = $"{ShowBossHp}/ 1000";
        CurrentHp -= dmg;
        BossHpManager.Instance.UpdateBossHp((float)CurrentHp / BossHp);
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        // “피격용” 트리거에 플레이어가 들어왔을 때
        if (other.CompareTag("Player"))
        {
           
                var bm = Boss1Manager.Instance;
                if (bm != null)
                {
                    bm.Shooted = contactDamage;
                    bm.CheckPlayerHealth();
                }
           
        }
    }



}

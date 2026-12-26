using UnityEngine;
using DG.Tweening;

public class RielBoss : Enemy
{
    // Enemy가 일반 적과 보스의 공통 기능인 이동, 타격 판정, 피격, 넉백을 담당.
    // RielBoss : Enemy가 보스 체력 초기화, 페이즈, 패턴, 페이즈별 사망 처리를 담당.
    // Enemy의 피해 처리에서 사망 시 호출하는 지점을 재정의 가능하게 만들어,
    // 1차 체력 소진을 일반 적의 사망 애니메이션/비활성화 경로와 분리합니다.

    // 수명 관리 방식이 다를 수 있으니 풀로 만들지 씬 오브젝트로 둘진 나중에 결정.
    // 보스 체력 및 공격 패턴

    public int[] targetHPPercent = {85, 70, 50, 40, 30, 20, 10}; //temp
    public int currentHPPercentIdx;
    public float currentHPPercent;

    public int[] nabHpPercent = { 60, 35 }; // temp
    public int idx;

    // 회전 애니메이션
    public Transform visual;
    bool isTurnAni; // 트윈 도중에 다시 재생하는 걸 막음
    Vector3 turnVec;
    Tween flipTween;
    bool hasPlayedTurn; // 트윈이 끝난 뒤에 다시 재생하지 않도록 막음

    Vector2 rielTransform; //추가

    public override void OnEnable()
    {
        base.OnEnable();

        // 추가
        currentHPPercent = 100;
        hasPlayedTurn = false;

        rielTransform = Vector2.one * 3f;
    }

    public void InitializeBoss(float hp, float moveSpeed)
    {
        //rigid = GetComponent<Rigidbody2D>();
        //col = GetComponent<Collider2D>();
        //spriteRenderer = GetComponent<SpriteRenderer>();
        //animator = GetComponent<Animator>();

        target = BattleSession.instance.activeCharacterController
            .GetComponent<Rigidbody2D>();

        maxHealth = hp;
        health = hp;
        speed = moveSpeed;
        currentSpeed = moveSpeed;
        isLive = true;

        currentHPPercentIdx = 0;
        idx = 0;

        col.enabled = true;
        rigid.simulated = true;

        spriteRenderer.sortingOrder = 11;
        animator.SetBool("Dead", false);

        transform.position = rielTransform;

        // 추가
        isTurnAni = false;
        turnVec = new Vector3(0f, 180f, 0f);
        flipTween?.Kill();
        visual.localRotation = Quaternion.identity;
        flipTween = visual.DOLocalRotate(turnVec, 0.2f).SetLoops(2, LoopType.Yoyo).SetAutoKill(false).Pause().OnComplete(() => isTurnAni = false);
    }

    private void Update()
    {
        if (!isLive) return;
    }

    public override void UpdateFacing()
    {
        if (!haveToTurn)
        {
            hasPlayedTurn = false;
            return;
        }

        
        if (!isLive || isTurnAni || hasPlayedTurn) return;

        hasPlayedTurn = true;
        isTurnAni = true;
        flipTween.Restart();
        
    }

    // 보스전 체력을 위해 추가: 레벨업을 통과한 구간 당 하나씩 처리하도록 하기 위함.
    protected override void OnDamaged()
    {
        if (health <= 0) return;

        int rewardsToQueue = 0;
        currentHPPercent = (this.health / this.maxHealth) * 100f;

        // 통과한 구간 수를 모두 기록하기 위해서.
        while (currentHPPercentIdx < targetHPPercent.Length && currentHPPercent <= targetHPPercent[currentHPPercentIdx])
        {
            currentHPPercentIdx++;
            rewardsToQueue++;
        }

        if (rewardsToQueue > 0)
        {
            //for (int i=0; i<rewardsToQueue; i++)
            //{
            //    BossBattleController.instance.ReachHP();
            //}

            BossBattleController.instance.ReachHP(rewardsToQueue);
        }

        // 납치 관련 추가
        while (idx < nabHpPercent.Length && currentHPPercent <= nabHpPercent[idx])
        {
            idx++;
            BossBattleController.instance.StartNabchi();
        }
    }

    // 보스전을 위해 분기 추가: 사망시 다루는 함수
    public override void HandleDeath()
    {
        isLive = false;
        // BattleSession.instance.OnEnemyKilled(this); // 보스 체력에 따라서 결정

        // 사운드
        AudioManager.instance.PlaySfx(AudioManager.SFX.Dead); // temp

        col.enabled = false;
        rigid.simulated = false;
        spriteRenderer.sortingOrder = 11;
        animator.SetBool("Dead", true);
        //gameObject.SetActive(false); 애니메이터가 실행하도록 지움

        // 추가된 사항: BossBattleController에 알려야함.
        if (BossBattleController.instance.rielPhase1)
            BossBattleController.instance.RielPhase1Clear();
        else if (BossBattleController.instance.rielPhase2)
            BossBattleController.instance.RielPhase2Clear();
    }

    
}

using UnityEngine;

public class JJapRiel : Enemy
{
    // 체력은 매우 높아서 사실 죽일 수 없음... 
    // 이동은 똑같이 하되, 플립 애니메이션만 없도록, 레이저는 똑같이 발사.
    public override void OnEnable()
    {
        base.OnEnable();
    }

    public void InitializeJjap(float hp, float moveSpeed)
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

        //currentHPPercentIdx = 0;

        col.enabled = true;
        rigid.simulated = true;

        spriteRenderer.sortingOrder = 11;
        animator.SetBool("Dead", false);
    }

    private void Update()
    {
        if (!isLive) return;
    }

    // 죽는 것은 불가능하다지만은... 사라지는 걸 이걸로 구현
    public override void HandleDeath()
    {
        isLive = false;
        // BattleSession.instance.OnEnemyKilled(this); // 보스 체력에 따라서 결정

        // 사운드
        //AudioManager.instance.PlaySfx(AudioManager.SFX.Dead); // temp

        col.enabled = false;
        rigid.simulated = false;
        spriteRenderer.sortingOrder = 11;
        //animator.SetBool("Dead", true);
        gameObject.SetActive(false); //애니메이터가 실행하도록 지움

        // 추가된 사항: BossBattleController에 알려야함.
        //if (BossBattleController.instance.rielPhase1)
            //BossBattleController.instance.RielPhase1Clear();
        //else if (BossBattleController.instance.rielPhase2)
            //BossBattleController.instance.RielPhase2Clear();
    }
}

using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Rigidbody2D rigid;
    public SpriteRenderer spriteRenderer;
    public Collider2D col;
    public Rigidbody2D target; // 플레이어, 인스펙터로 넣어줌

    public float speed;
    public bool isLive;
    public float health;
    public float maxHealth;

    public float currentSpeed; // 추가

    public bool haveToTurn; // 추가

    public int monsterID;

    public RuntimeAnimatorController[] animController; // 인스펙터로 적 애니메이션 컨트롤러 삽입
    public Animator animator;
    WaitForSeconds wait;
    bool isHit;

    public virtual void OnEnable()
    {
        isLive = true;
        target = BattleSession.instance.activeCharacterController.GetComponent<Rigidbody2D>();

        col.enabled = true;
        rigid.simulated = true;
        spriteRenderer.sortingOrder = 4;
        animator.SetBool("Dead", false);

        haveToTurn = false;
    }
    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>(true);
        wait = new WaitForSeconds(0.3f);
        
        animator = GetComponentInChildren<Animator>(true); 
    }

    void FixedUpdate()
    {
        if (!isLive || animator.GetCurrentAnimatorStateInfo(0).IsName("Hit") || isHit) return;

        Vector2 dirVec = target.position - rigid.position;
        Vector2 nextVec = dirVec.normalized * currentSpeed * Time.fixedDeltaTime; // 수정
        rigid.MovePosition(rigid.position + nextVec);
        rigid.linearVelocity = Vector2.zero;
    }

    void LateUpdate()
    {
        if (!isLive) return;

        // 보스전으로 인한 수정
        bool newDirection = rigid.position.x > target.position.x;

        if (newDirection != haveToTurn)
        {
            haveToTurn = newDirection;
            UpdateFacing();
        }
    }

    // 보스전을 위해 추가, 회전 함수 별도로 작성
    public virtual void UpdateFacing()
    {
        spriteRenderer.flipX = haveToTurn;
    }



    public void Init(SpawnData data)
    {
        speed = data.speed;
        maxHealth = data.health;
        health = maxHealth;
        animator.runtimeAnimatorController = animController[data.monsterID];

        monsterID = data.monsterID;

        currentSpeed = speed; // 추가
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.tag != "bullet" || !isLive)
        {
            return;
        }

        health -= collision.GetComponent<Bullet>().damage;
        OnDamaged(); // 추가
        isHit = true;
        StartCoroutine("KnockBack");// 넉백

        if (health > 0)
        {
            isLive = true;
            animator.SetTrigger("Hit");

            // 사운드
            AudioManager.instance.PlaySfx(AudioManager.SFX.Hit); // temp
        }
        else // 사망
        {
            HandleDeath();
        }

    }

    // 보스전 체력을 위해 추가: 레벨업을 통과한 구간 당 하나씩 처리하도록 하기 위함.
    protected virtual void OnDamaged()
    {

    }

    // 보스전을 위해 분기 추가: 사망시 다루는 함수
    public virtual void HandleDeath()
    {
        isLive = false;
        BattleSession.instance.OnEnemyKilled(this);

        // 사운드
        AudioManager.instance.PlaySfx(AudioManager.SFX.Dead); // temp

        col.enabled = false;
        rigid.simulated = false;
        spriteRenderer.sortingOrder = 1;
        animator.SetBool("Dead", true);
        //gameObject.SetActive(false); 애니메이터가 실행하도록 지움
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (!BattleSession.instance.isLive) return;
        
        // 리엘이와 짭롈 추가
        switch (monsterID)
        {
            case 0:
                BattleSession.instance.activeCharacterController.currentState.currentHp -= 1 * Time.deltaTime;
                break;
            case 1:
            case 2:
            case 3:
                BattleSession.instance.activeCharacterController.currentState.currentHp -= 2 * Time.deltaTime;
                break;

        }

        float hp = target.GetComponent<ActiveCharacterController>().currentState.currentHp;
        //Debug.Log($"현재 캐릭터의 체력: {hp}");
    }

    IEnumerator KnockBack()
    {
        yield return null;

        Vector3 playerPos = target.position;
        Vector3 myPos = transform.position;
        Vector3 dir = myPos - playerPos;
        rigid.AddForce(dir.normalized * 5, ForceMode2D.Impulse);

        yield return wait;
        isHit = false;
    }

    public void Dead()
    {
        gameObject.SetActive(false);
    }

    public void SetCurrentSpeed(bool isSlow)
    {
        if (isSlow)
        {
            currentSpeed = speed * 0.01f;
        }

        else
        {
            currentSpeed = speed;
        }
    }
}

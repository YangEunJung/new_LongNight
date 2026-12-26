using System.Collections;
using UnityEngine;

public class RielLaser : MonoBehaviour
{
    // 1페이즈의 경우, 리엘을 중심으로 7개의 레이저가 발사
    //회전의 경우 레이저 부모 오브젝트의 z값을 회전시키면 된다.
    //위치의 경우 리엘 오브젝트의 자식으로 두되, 0으로 둔다.


    //2페이즈의 경우 아직 생각 안 해봤기 때문에 확정은 아니지만, 리엘을 중심으로 하지 않을수도?
    //혹은 레이저가 쏘는 동안 회전하게 만들수도 있겠다.
    //    이때는 회전값을 새로 지정하거나 해야하는 건가)

    //기존의 블랙홀 패턴과 유사하게
    //시작 -(애니메이션 시간 0.6초 종료 후, 이때는 콜라이더 끔)
    //-> 루프(일단 5초) -(스크립트상에서 end 트리거 내리면)-> 종료 애니메이션(콜라이더 끔)
    //이런 식으로 동작하게 만들고 싶음.

    //1페이즈에선 오브젝트 풀을 사용해서
    //꺼내고 리엘 본체의 자식으로 두고, z축 회전값을 각각 다르게 주면 될 듯
    //(풀에서 꺼낼 때 로컬 위치 0으로 초기화해야함)

    //패턴 등장은 테스트에서는 일단 7초에 한 번씩으로 하고
    //실전에서는 테스트 거치면서 값 결정하면 될 듯?
    //(블랙홀때와 마찬가지로 패턴 끝나고 7초 ~)

    //콜라이더(트리거) 를 사용해서
    //플레이어가 닿는동안(OnTriggerStay)
    //플레이어의 체력이 15% 정도씩 까임(초당 이정도면 너무 아픈가? 테스트 필요 ㅇㅇ)
    //-> Time.fixedDeltaTime 곱해서 까기

    //플레이어가 닿을 때(OnTriggerEnter)
    // 악몽 스택 +1 

    public Collider2D col;
    public Animator anim;
    public SpriteRenderer sprite;

    Vector2 startEndVec;
    Vector2 defaultVec;

    WaitForSeconds waitStart;
    WaitForSeconds waitLoop;
    WaitForSeconds waitEnd;
    
    public bool isLaserPattern;

    public bool isLaserLooping; // 추가
    //public float turnSpeed; // 추가

    private void Awake()
    {
        col = GetComponentInChildren<Collider2D>();
        anim = GetComponentInChildren<Animator>();
        sprite = GetComponentInChildren<SpriteRenderer>();

        startEndVec = new Vector2(17f, 1);
        defaultVec = new Vector2(2f, 1);

        // 임시
        waitStart = new WaitForSeconds(0.9f);
        waitLoop = new WaitForSeconds(5f);
        waitEnd = new WaitForSeconds(0.9f);

        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        if (BattleSession.instance.activeCharacterController == null) return;

        // 미스티 쉴드 관련 추가
        foreach (SkillExecutor skill in BattleSession.instance.currentExecutor)
        {
            if (skill is MistyPlusSkillExecutor misty && misty.onDdang)
            {
                return;
            }
        }

        BossBattleController.instance.UpSleepStack();
    }
    public void PlayLaser()
    {
        StartCoroutine(HitCouroutine());
    }
    public IEnumerator HitCouroutine()
    {
        // 애니메이션 시작
        StartEndMode();
        anim.ResetTrigger("end");
        isLaserPattern = true;
        col.enabled = false;
        yield return waitStart;
        // Debug.Log($"레이저 코루틴 시작: {name}, timeScale={Time.timeScale}");

        // 루프 시작
        isLaserLooping = true; // 추가
        LoopMode();
        col.enabled = true;
        // Debug.Log($"콜라이더 켜짐: {col.name}, enabled={col.enabled}, active={col.gameObject.activeInHierarchy}");
        yield return waitLoop;

        // 애니메이션 끄기
        isLaserLooping = false; // 추가
        col.enabled = false;
        anim.SetTrigger("end");
        StartEndMode();
        yield return waitEnd;
        isLaserPattern = false;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        //Debug.Log($"레이저 충돌: {collision.name}, 태그={collision.tag}");

        if (!collision.CompareTag("Player")) return;
        if (BattleSession.instance.activeCharacterController == null) return;

        //Debug.Log("충돌중, 피격");

        // 추가
        //if (!BattleSession.instance.activeCharacterController.)

        BattleSession.instance.activeCharacterController.currentState.currentHp -=  3f * Time.deltaTime;
    }

    void StartEndMode()
    {
        //Debug.Log($"전: {sprite.transform.localScale}");
        sprite.drawMode = SpriteDrawMode.Sliced;

        sprite.transform.localScale = defaultVec;
        //Debug.Log($"Sliced 설정 후: {sprite.transform.localScale}");
        sprite.size = startEndVec;
        //Debug.Log($"size 설정 후: {sprite.transform.localScale}");
    }

    void LoopMode()
    {
        sprite.drawMode = SpriteDrawMode.Simple;
        sprite.transform.localScale = defaultVec;
        //Debug.Log($"루프모드에서 size 설정 후: {sprite.transform.localScale}");
    }

    public void ResetForRetry()
    {
        StopAllCoroutines();

        isLaserPattern = false;

        if (col != null)
            col.enabled = false;

        if (anim != null)
        {
            anim.ResetTrigger("end");
            anim.Rebind();
            anim.Update(0f);
        }

        gameObject.SetActive(false);
    }
}

using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BossBattleController : MonoBehaviour
{
    // 보스전은 제한시간 없이, 보스 격파가 승리 조건, 팀 전멸은 패배, 기존 재도전 흐름 사용
    // 2차 전투도 1차 편성을 그대로 사용 ( 2차 전투 시작 시 전투 레벨과 경험치를 초기화)
    // 캐릭터 레벨업: 보스 체력 구간을 통과할 때마다.

    // 우선 순위: 공격을 받고, 패배/승리 조건을 판정하는 최소 흐름

    // BattleSession: 팀과 캐릭터 상태, 스킬, 레벨업 UI, 팀 전멸 처리 + 시간, 악몽 스택 등 일부 오브젝트 조정
    // BossBattleController:  일반 적 스폰 억제, 제한시간 없는 보스전 시작, 보스 체력 구간 보상, 보스 격파 승리

    // 현재 제작 완료한 부분
    // 새로운 승리조건: 리엘의 체력이 0이 되면 -> okay, / 패배조건: 기존의 조건 그대로
    // 보스전 제한시간: BattleSession의 Update()문에서 조건문을 나눴으니 괜찮지 않을까?
    // 일반 적 스폰 억제: BattleSession  BattleStart() 에서 Spawner 오브젝트 자체를 비활성화...
    // 보스전 체력 구간 보상: BattleSession UPLevel() 작성으로 레벨 올리는 함수 제작 및 각 체력 구간에서(RielBoss에서 확인) 호출
    // 프리즘 필수 참전: TeamMaker에서 텍스트 활성화 및 프리즘 편성 확인 함수 제작 완료
    // Riel의 애니메이터: 현재 스프라이트는 하나밖에 없는 상황인데 이를 어떻게 하는가? -> 사망의 경우 새로 찍고, 피격은 색상 변경으로 구현
    // 악몽 스택: 오르고 내리는 내용은 작성 완료
    // 암전 패턴: 구현완료, 시간은 테스트하면서 조정해야할 거 같음.

    // 새로 만들어야 하는 부분
    // 보스 패턴 여러가지 -> 패턴을 만들고 그것이 플레이어에게 피해를 가하는지도 확인
    // 특히 공격에 맞으면 악몽 스택이 오르도록 작성
    // 유대치 관련 함수: 2페이즈에서 레이저 패링 성공시에 따라서 지급하도록하는 내용 필요
    // 또한 1페이즈 -> 스토리 -> 2페이즈 넘어갈 때 제작 필요
    // 프리즘 두번째 스킬에 대한 아이디어: 일단 두번째 스킬로 만들 것인가? 또한 획득 구현이나 스킬 구현은 어떻게 하지? 등등

    bool IsRielBattlePhaseActive => rielPhase1 || rielPhase2;

    [Header("#Game Setting")]
    Color color_zero;
    Color color_one;

    // 암전 패턴
    WaitForSeconds waitForBlackOutBefore;//깜빡임 기다리는 시간, 0.2초
    WaitForSeconds waitForBlackOutEffect; // 효과 지속시간, 15초
    WaitForSeconds waitForBlackOut; // 패턴 나오는 시간, 30초에 1번

    
    // 블랙홀, 화이트홀 패턴
    WaitForSeconds waitForBlackHoll; // 패턴 나오는 시간, 15초에 1번
    WaitForSeconds waitForBlackHallLoop; // 효과 지속시간, 15초
    WaitForSeconds waitForBlackHollEnd; // 종료 애니메이션 0.75초

    // 레이저 패턴
    WaitForSeconds waitForLaserPhase1; // 패턴 나오는 시간, 7초에 1번

    [Header("plag")]
    public bool rielPhase1;
    public bool rielPhase2;

    // 암전 패턴
    Coroutine rielPhase1BlackOut;

    // 블랙홀과 화이트홀 패턴
    Coroutine rielPhase1Blackholl;

    // 레이저 패턴
    Coroutine rielPhase1Laser;

    [Header ("Object")]
    public RielBoss riel;
    public static BossBattleController instance;

    // 암전 패턴
    public Image blackOutBefore; 
    public Image blackOutEffect;

    // 블랙홀, 화이트홀 패턴
    public GameObject blackHollSpawnPoints;
    public GameObject whiteHollSpawnPoints;
    public Transform[] blackPoints;
    public Transform[] whitePoints;
    public Transform currentWhiteHoll; // 현재 화이트홀의 위치
    Transform currentBlackHoll;
    int blackIndex;
    int whiteIndex;

    // 레이저 패턴
    public GameObject lasers; // 레이저들 부모, 인스펙터로 연결

    [Header("Status")]
    int pendingHPRewards;
    bool isProcessingHPRewards;

    public float bossMaxHealth;
    public float bossSpeed;

    public int sleepStack; // 악몽 스택
    public bool isFirstSleepOn; // 최초 수면 디버프인지



    private void Awake()
    {
        instance = this;

        // 최초 초기화만 담당하도록?
        rielPhase1 = true;
        rielPhase2 = false;

        // 암전 패턴 값 임시
        waitForBlackOutBefore = new WaitForSeconds(0.2f);
        waitForBlackOutEffect = new WaitForSeconds(10f);
        waitForBlackOut = new WaitForSeconds(30f);
        color_zero = new Color(0, 0, 0, 0f);
        color_one = new Color(0, 0, 0, 1f);

        // 블랙홀
        waitForBlackHoll = new WaitForSeconds(15f);
        waitForBlackHallLoop = new WaitForSeconds(15f);
        waitForBlackHollEnd = new WaitForSeconds(0.75f);
        blackPoints = blackHollSpawnPoints.GetComponentsInChildren<Transform>();
        whitePoints = whiteHollSpawnPoints.GetComponentsInChildren<Transform>();

        // 레이저
        waitForLaserPhase1 = new WaitForSeconds(7f);

    }

    // 리엘 켜고 초기화 담당 하는 함수
    public void StartRielBattle()
    {
        bossMaxHealth = 200f; // temp
        bossSpeed = 1.5f; // temp

        sleepStack = 0;
        isFirstSleepOn = false;

        riel.gameObject.SetActive(true);
        riel.InitializeBoss(bossMaxHealth, bossSpeed);


        if (rielPhase1)
        {
            RielPhase1Pattern();
        }
        else if (rielPhase2)
        {
            RielPhase2Pattern();
        }
    }

    public void RielPhase1Pattern()
    {
        if (rielPhase1BlackOut == null)
            rielPhase1BlackOut = StartCoroutine(BlackOutPattern());

        if (rielPhase1Blackholl == null)
            rielPhase1Blackholl = StartCoroutine(BlackHollPattern());

        if (rielPhase1Laser == null)
            rielPhase1Laser = StartCoroutine(Phase1LaserPattern());
    }

    public void RielPhase2Pattern()
    {
        RielPhase1Pattern(); // 임시: 페이즈 1 패턴 재사용
    }

    // 특정 체력에 도달하면 호출되는 함수, 플레이어 캐릭터들 레벨업을 도와준다.
    public void ReachHP(int count)
    {
        if (count <= 0) return;

        pendingHPRewards += count;

        if (!isProcessingHPRewards)
        {
            StartCoroutine(ProcessHPRewards());
        }
    }

    IEnumerator ProcessHPRewards()
    {
        isProcessingHPRewards = true;

        while (pendingHPRewards > 0)
        {
            // 전투가 재개될 때까지 기다림
            while (!BattleSession.instance.isLive &&
                   !BattleSession.instance.isEnd)
            {
                yield return null;
            }

            // 승리나 패배로 전투가 끝났다면 남은 보상은 처리하지 않음
            if (BattleSession.instance.isEnd)
                break;

            pendingHPRewards--;

            // 레벨업 팝업을 열고 전투를 멈춤
            BattleSession.instance.UPLevel();
        }

        pendingHPRewards = 0;
        isProcessingHPRewards = false;
    }

    // 공격에 맞는 경우 (별도 오브젝트를 만든다든가?) 호출시킬 함수, 악몽 스택을 증가시킨다.
    public void UpSleepStack()
    {
        if (!BattleSession.instance.isLive) return;

        sleepStack++;

        // 4가 되면 속도가 느려지면서 졸림 화면이 활성화됨. 최초 수면의 경우 아군 전체에 힐이 들어감
        if (sleepStack == 4)
        {
            if (!isFirstSleepOn)
            {
                isFirstSleepOn = true;
                BattleSession.instance.HealAllCharacter(); // 아군 힐
            }

            // 졸림 화면 활성화 및 플레이어 캐릭터 속도 느려짐
            BattleSession.instance.ShowGoodNightEffect();
        }


        // 5가 되면 홀드 중인 캐릭터 사망 및 스택 0으로 초기화
        if (sleepStack >= 5)
        {
            // 홀드 중인 캐릭터 사망
            BattleSession.instance.activeCharacterController.Die();

            // 스택 0으로 초기화
            sleepStack = 0;

            // 졸림 화면 비활성화 및 속도 원래 속도로 되돌리기
            BattleSession.instance.HideGoodNightEffect();
        }
    }
    
    // 플레이어가 제때 스택을 해소한 경우: 해소된 스택의 개수만큼 유대치를 얻을 수 있음
    public void CleanSleepStack()
    {
        if (!BattleSession.instance.isLive) return;

        BattleSession.instance.HideGoodNightEffect();

        // 해소한 스택의 수 만큼 유대치 얻기
        if (sleepStack != 0)
            BattleSession.instance.UpBondCount(sleepStack);

        // 스택 초기화
        sleepStack = 0;
    }

    // 리엘 1페이즈 암전 패턴
    IEnumerator BlackOutPattern()
    {
        while (IsRielBattlePhaseActive)
        {
            yield return waitForBlackOut;

            // 대기 중 1페이즈가 끝났으면 패턴을 시작하지 않도록 추가
            if (!IsRielBattlePhaseActive)
                break;

            yield return StartCoroutine(BlackOut()); // 암전이 끝날 때까지 대기
        }

        rielPhase1BlackOut = null;
    }
    IEnumerator BlackOut()
    {
        // 부모와 두 오브젝트 모두 활성화되어있되, Image의 알파값이 0인 상태로 가정
        // 2번정도 깜빡이다가 
        for (int i = 0; i < 2; i++)
        {
            blackOutBefore.color = color_one;             
            yield return waitForBlackOutBefore;
            blackOutBefore.color = color_zero;
            yield return waitForBlackOutBefore;
        }

        // 암전 스프라이트 켜기
        blackOutEffect.color = color_one;
        yield return waitForBlackOutEffect;
        blackOutEffect.color = color_zero;
    }

    // 리엘 1페이즈 블랙홀 패턴
    IEnumerator BlackHollPattern()
    {
        while (IsRielBattlePhaseActive) // 추후 수정 필요
        {
            yield return waitForBlackHoll;

            if (!IsRielBattlePhaseActive) // 추후 수정 필요
                break;

            yield return StartCoroutine(BlackHoll());
        }

        rielPhase1Blackholl = null;
    }

    IEnumerator BlackHoll()
    {
        blackIndex = Random.Range(1, blackPoints.Length);
        whiteIndex = Random.Range(1, whitePoints.Length);

        // 블랙홀 꺼내기
        Transform black = BattleSession.instance.pool.Get(21).transform;
        currentBlackHoll = black; // 오브젝트 정리용
        black.position = blackPoints[blackIndex].position;
        black.gameObject.SetActive(true);

        // 화이트홀 꺼내기 및 위치 저장하기
        Transform white = BattleSession.instance.pool.Get(22).transform;
        white.position = whitePoints[whiteIndex].position;
        white.gameObject.SetActive(true);
        currentWhiteHoll = white;

        yield return waitForBlackHallLoop;

        black.GetComponent<Animator>().SetTrigger("End");
        white.GetComponent<Animator>().SetTrigger("End");
        yield return waitForBlackHollEnd;

        black.gameObject.SetActive(false);
        white.gameObject.SetActive(false);
    }

    // 리엘 레이저 발사 패턴
    IEnumerator Phase1LaserPattern()
    {
        while (IsRielBattlePhaseActive) // 추후 수정 필요
        {
            yield return waitForLaserPhase1;

            if (!IsRielBattlePhaseActive) // 추후 수정 필요
                break;

            yield return StartCoroutine(Laser1());
        }

        rielPhase1Laser = null;
    }

    IEnumerator Laser1()
    {
        // 풀에서 레이저 꺼내기 및 리엘의 자식으로 붙이기
        RielLaser[] laserScripts = new RielLaser[8];
        for (int i=0; i<8; i++)
        {
            Transform laser;

            if (i < lasers.transform.childCount)
            {
                laser = lasers.transform.GetChild(i);
            }
            else
            {
                laser = BattleSession.instance.pool.Get(23).transform;
                laser.parent = lasers.transform;
            }

            // 위치 초기화(0으로) 및 회전(z축 회전시키면 됨)
            laser.localPosition = Vector2.zero;
            float angle = i * 360f / 8f;
            laser.localRotation = Quaternion.Euler(0f, 0f, angle);
            laser.gameObject.SetActive(true);

            RielLaser laserScript = laser.GetComponent<RielLaser>();
            laserScripts[i] = laserScript;
            laserScript.PlayLaser();
        }

        // 모든 레이저가 끝날 것을 기다림
        bool anyRunning;
        do
        {
            anyRunning = false;

            foreach (RielLaser laserScript in laserScripts)
            {
                if (laserScript.isLaserPattern)
                {
                    anyRunning = true;
                    break;
                }
            }

            if (anyRunning)
            {
                yield return null;
            }
        }
        while (anyRunning);

        // 오브젝트 비활성화
        foreach (RielLaser laserScript in laserScripts)
        {
            laserScript.gameObject.SetActive(false);
        }
    }

    public void ActiveWhiteHoll()
    {
        ActiveCharacterController player = BattleSession.instance.activeCharacterController;

        if (player == null || currentWhiteHoll == null) return;

        player.transform.position = currentWhiteHoll.position;
    }

    // 리엘 보스전에서 죽어서 다시 시작하는 경우
    public void ResetForRetry()
    {
        // 실행 중인 보스 패턴 코루틴 중단 및 참조 초기화
        //암전·블랙홀·레이저 오브젝트와 효과 초기화
        //페이즈, 수면 스택, 보스 체력 초기화

        // BossBattleController가 실행 중인 패턴·보상 코루틴 중단
        StopAllCoroutines();

        rielPhase1BlackOut = null;
        rielPhase1Blackholl = null;
        rielPhase1Laser = null;

        // 중단된 보상 코루틴의 상태도 초기화
        pendingHPRewards = 0;
        isProcessingHPRewards = false;

        sleepStack = 0;
        isFirstSleepOn = false;

        // 진행 중이던 연출을 원래 화면으로 복구
        blackOutBefore.color = color_zero;
        blackOutEffect.color = color_zero;
        BattleSession.instance.HideGoodNightEffect();

        currentWhiteHoll = null;

        // 각 레이저가 자기 코루틴과 콜라이더를 직접 정리하도록 함
        foreach (Transform child in lasers.transform)
        {
            RielLaser laser = child.GetComponent<RielLaser>();
            if (laser != null)
                laser.ResetForRetry();
        }
    }

    public void RielPhase1Clear()
    {
        rielPhase1 = false;
        rielPhase2 = true;

        // 암전 패턴을 위한 추가
        blackOutBefore.color = color_zero;
        blackOutEffect.color = color_zero;

        // 악몽 패턴을 위한 추가
        BattleSession.instance.HideGoodNightEffect();


        StopRielPatterns();

        BattleSession.instance.GameClear();
    }

    public void RielPhase2Clear()
    {
        rielPhase1 = false;
        rielPhase2 = false;

        // 암전 패턴을 위한 추가
        blackOutBefore.color = color_zero;
        blackOutEffect.color = color_zero;

        // 악몽 패턴을 위한 추가
        BattleSession.instance.HideGoodNightEffect();

        StopRielPatterns();

        BattleSession.instance.GameClear();
    }

    // 오브젝트 정리함수
    public void StopRielPatterns()
    {
        if (rielPhase1BlackOut != null)
            StopCoroutine(rielPhase1BlackOut);

        if (rielPhase1Blackholl != null)
            StopCoroutine(rielPhase1Blackholl);

        if (rielPhase1Laser != null)
            StopCoroutine(rielPhase1Laser);

        rielPhase1BlackOut = null;
        rielPhase1Blackholl = null;
        rielPhase1Laser = null;

        blackOutBefore.color = color_zero;
        blackOutEffect.color = color_zero;

        if (currentBlackHoll != null)
            currentBlackHoll.gameObject.SetActive(false);

        if (currentWhiteHoll != null)
            currentWhiteHoll.gameObject.SetActive(false);

        currentBlackHoll = null;
        currentWhiteHoll = null;

        foreach (Transform child in lasers.transform)
        {
            RielLaser laser = child.GetComponent<RielLaser>();
            if (laser != null)
                laser.ResetForRetry();
        }
    }
}

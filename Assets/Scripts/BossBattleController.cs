//using MoonSharp.Interpreter;
using System.Collections;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class BossBattleController : MonoBehaviour
{
    // 보스전은 제한시간 없이, 보스 격파가 승리 조건, 팀 전멸은 패배, 기존 재도전 흐름 사용
    // 캐릭터 레벨업: 보스 체력 구간을 통과할 때마다.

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
    // 또한 1페이즈 -> 스토리 -> 2페이즈 넘어갈 때 제작 완료

    // 새로 만들어야 하는 부분
    // 보스 패턴 여러가지 -> 패턴을 만들고 그것이 플레이어에게 피해를 가하는지도 확인
    // 특히 공격에 맞으면 악몽 스택이 오르도록 작성
    // 유대치 관련 함수: 2페이즈에서 레이저 패링 성공시에 따라서 지급하도록하는 내용 필요

    // 프리즘 두번째 스킬에 대한 아이디어: 일단 두번째 스킬로 만들 것인가? 또한 획득 구현이나 스킬 구현은 어떻게 하지? 등등

    bool IsRielBattlePhaseActive => rielPhase1 || rielPhase2;

    [Header("#Game Setting")]
    Color color_zero;
    Color color_one;

    // 암전 패턴
    WaitForSeconds waitForBlackOutBefore;//깜빡임 기다리는 시간, 0.2초
    WaitForSeconds waitForBlackOutEffect; // 효과 지속시간, 10초
    WaitForSeconds waitForBlackOut; // 패턴 나오는 시간, 20초에 1번
    
    // 블랙홀, 화이트홀 패턴
    WaitForSeconds waitForBlackHoll; // 패턴 나오는 시간, 15초에 1번
    WaitForSeconds waitForBlackHallLoop; // 효과 지속시간, 15초
    WaitForSeconds waitForBlackHollEnd; // 종료 애니메이션 0.75초

    // 레이저 패턴
    WaitForSeconds waitForLaserPhase1; // 패턴 나오는 시간, 7초에 1번
    //public float turnSpeed; // 추가

    // 짭롈 패턴
    WaitForSeconds waitForJjap; // 패턴 나오는 시간, 30초에 1번
    WaitForSeconds waitForJjapLoop; // 효과 지속시간, 45초

    // 납치 패턴
    WaitForSeconds waitForNab; // 효과 전 커튼 효과 시간, 1.2초 
    WaitForSeconds waitForAwakeCut; // 컷신 지속시간, 0.5초
    WaitForSeconds waitForNextRound; // 다음 라운드까지 기다리는 시간, 3초

    [Header("plag")]
    public bool rielPhase1;
    public bool rielPhase2;

    // 암전 패턴
    Coroutine rielPhase1BlackOut;

    // 블랙홀과 화이트홀 패턴
    Coroutine rielPhase1Blackholl;

    // 1페 레이저 패턴
    Coroutine rielPhase1Laser;

    // 짭 패턴
    Coroutine rielPhase2Jjap;

    // 2페 레이저 패턴
    Coroutine rielPhase2Laser;

    // 2페 납치 패턴
    Coroutine rielPhase2Nab;
    public bool isNabchiMinigame;
    public bool isAbleToParry;
    public bool successParry;
    bool beAbleToSelect = true;
    int[] laserList = { 0, 0, 0, 0, 0, 0 }; // 0은 선점 되지 않음, 1은 선점 됨 의미


    [Header ("Object")]
    public RielBoss riel;
    public JJapRiel jjapRiel; // 추가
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
    public GameObject jjapsLasers; //짭롈 레이저들의 부모
    public float laserTurnSpeed = 20f; // 도/초

    // 짭롈 패턴
    public GameObject jjapSpawnPoints;
    public Transform[] jjapPoints;

    // 납치 패턴
    public Image curtain;
    public Vector3 nabPos;
    public Image awakenCut;
    public GameObject laserPointsObj;
    Transform[] laserPoints;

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
        waitForBlackOut = new WaitForSeconds(20f);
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
        //turnSpeed = 0.5f;

        // 짭롈
        waitForJjap = new WaitForSeconds(30f);
        waitForJjapLoop = new WaitForSeconds(45f);
        jjapPoints = jjapSpawnPoints.GetComponentsInChildren<Transform>();

        // 납치
        waitForNab = new WaitForSeconds(1.2f);
        nabPos = new Vector3(0f, 30f, 0f);
        int count = laserPointsObj.transform.childCount;

        laserPoints = new Transform[count];

        for (int i = 0; i < count; i++)
        {
            laserPoints[i] = laserPointsObj.transform.GetChild(i);
        }
        //laserPoints = laserPointsObj.GetComponentsInChildren<Transform>();
        waitForAwakeCut = new WaitForSeconds(0.1f);
        waitForNextRound = new WaitForSeconds(3f);
    }

    // 리엘 켜고 초기화 담당 하는 함수
    public void StartRielBattle()
    {
        bossMaxHealth = 500f; // temp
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
        // 1페이즈 내용
        if (rielPhase1BlackOut == null)
            rielPhase1BlackOut = StartCoroutine(BlackOutPattern());

        if (rielPhase1Blackholl == null)
            rielPhase1Blackholl = StartCoroutine(BlackHollPattern());

        // 짭롈 소환
        if (rielPhase2Jjap == null)
            rielPhase2Jjap = StartCoroutine(CallJjapPattern());

        // 2페 레이저 
        if (rielPhase2Laser == null)
            rielPhase2Laser = StartCoroutine(Phase2LaserPattern());

        // 납치
        //if (rielPhase2Nab == null)
            //rielPhase2Nab = StartCoroutine(NabChiPattern());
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

    // 1페이즈 리엘 레이저 발사 패턴
    IEnumerator Phase1LaserPattern()
    {
        while (rielPhase1) // 추후 수정 필요
        {
            yield return waitForLaserPhase1;

            if (!rielPhase1) // 추후 수정 필요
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

    // 리엘 보스전 화이트홀 작동 함수
    public void ActiveWhiteHoll()
    {
        ActiveCharacterController player = BattleSession.instance.activeCharacterController;

        if (player == null || currentWhiteHoll == null) return;

        player.transform.position = currentWhiteHoll.position;
    }

    // 2페이즈 리엘 짭롈 소환 패턴
    IEnumerator CallJjapPattern()
    {
        while (rielPhase2)
        {
            yield return waitForJjap;

            if (!rielPhase2) 
                break;

            yield return StartCoroutine(JJap());
        }

        rielPhase2Jjap = null;
    }

    IEnumerator JJap()
    {
        // 짭롈 체력 및 스피드 설정, 위치 조정
        float jjapsMaxHealth = 10000000f; // temp
        float jjapsSpeed = 1.5f;

        int ranIndex = Random.Range(1, jjapPoints.Length);
        jjapRiel.transform.position = jjapPoints[ranIndex].position;

        jjapRiel.gameObject.SetActive(true);

        jjapRiel.InitializeJjap(jjapsMaxHealth, jjapsSpeed);

        // 진행 한 뒤 다시 사라짐.
        yield return waitForJjapLoop;

        jjapRiel.HandleDeath();
    }

    // 2페이즈 리엘 레이저 발사 패턴
    IEnumerator Phase2LaserPattern()
    {
        while (rielPhase2) // 추후 수정 필요
        {
            yield return waitForLaserPhase1;

            if (!rielPhase2) // 추후 수정 필요
                break;

            yield return StartCoroutine(Laser2());
        }

        rielPhase2Laser = null;
    }

    IEnumerator Laser2()
    {
        // 지금 내용은 복붙인데 추가로 필요한 내용
        // 회전(시계방향 1번, 반 시계 방향 1번 이런식)
        // 짭롈이 존재한다면 짭롈에게도 레이저를 달아줘야함.

        // 풀에서 레이저 꺼내기 및 리엘의 자식으로 붙이기
        RielLaser[] laserScripts = new RielLaser[5];

        RielLaser[] jjapLaserScripts = new RielLaser[5]; // 추가
        for (int i = 0; i < 5; i++)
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
            float angle = i * 360f / 5f;
            laser.localRotation = Quaternion.Euler(0f, 0f, angle);
            laser.gameObject.SetActive(true);

            RielLaser laserScript = laser.GetComponent<RielLaser>();
            laserScripts[i] = laserScript;
            laserScript.PlayLaser();
        }

        // 추가: 짭롈이 있다면 마찬가지로 꺼냄.
        if (jjapRiel.gameObject.activeSelf)
        {
            for (int i = 0; i < 5; i++)
            {
                Transform jjapLaser;

                if (i < jjapsLasers.transform.childCount)
                {
                    jjapLaser = jjapsLasers.transform.GetChild(i);
                }
                else
                {
                    jjapLaser = BattleSession.instance.pool.Get(23).transform;
                    jjapLaser.parent = jjapsLasers.transform;
                }

                // 위치 초기화(0으로) 및 회전(z축 회전시키면 됨)
                jjapLaser.localPosition = Vector2.zero;
                float angle = i * 360f / 5f;
                jjapLaser.localRotation = Quaternion.Euler(0f, 0f, angle);
                jjapLaser.gameObject.SetActive(true);

                RielLaser laserScript = jjapLaser.GetComponent<RielLaser>();
                jjapLaserScripts[i] = laserScript;
                laserScript.PlayLaser();
            }
        }
        
        // 모든 레이저가 끝날 것을 기다림
        // 회전 코드 추가
        bool anyRunning;

        float directionTimer = 0f;
        float direction = -1f; // 음수 Z 방향 = 시계 방향
        const float directionChangeTime = 2.5f;
        do
        {
            bool rielRunning = false;
            bool rielLooping = false;
            bool jjapRunning = false;
            bool jjapLooping = false;

            foreach (RielLaser script in laserScripts)
            {
                if (script == null) continue;

                if (script.isLaserPattern) rielRunning = true;
                if (script.isLaserLooping) rielLooping = true;
            }

            foreach (RielLaser script in jjapLaserScripts)
            {
                if (script == null) continue;

                if (script.isLaserPattern) jjapRunning = true;
                if (script.isLaserLooping) jjapLooping = true;
            }

            if (rielLooping || jjapLooping)
            {
                directionTimer += Time.deltaTime;

                if (directionTimer >= directionChangeTime)
                {
                    directionTimer -= directionChangeTime;
                    direction *= -1f; // 2.5초 후 회전 방향 전환
                }

                float zRotation = direction * laserTurnSpeed * Time.deltaTime;

                if (rielLooping)
                    lasers.transform.Rotate(0f, 0f, zRotation, Space.Self);

                if (jjapLooping)
                    jjapsLasers.transform.Rotate(0f, 0f, zRotation, Space.Self);
            }

            anyRunning = rielRunning || jjapRunning;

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

        // 짭 추가 
        foreach (RielLaser jjapLaserScript in jjapLaserScripts)
        {
            if (jjapLaserScript == null) continue;

            jjapLaserScript.gameObject.SetActive(false);
        }
    }

    // 2페이즈 리엘 납치 발사 패턴
    public void StartNabchi()
    {
        if (!rielPhase2) return;
        if (rielPhase2Nab != null) return;

        rielPhase2Nab = StartCoroutine(NabchiRoutine());
    }
    IEnumerator NabchiRoutine()
    {
        ActiveCharacterController player =
        BattleSession.instance.activeCharacterController;

        if (player == null)
        {
            rielPhase2Nab = null;
            yield break;
        }

        isNabchiMinigame = true;
        BattleSession.instance.DisableBattleSkills();

        Vector3 returnPosition = player.transform.position;

        // 기존 암전, 블랙홀, 레이저, 짭롈 패턴을 정리
        StopRielPatterns();

        // 커튼을 닫고 화면이 가려진 다음 이동
        curtain.color = Color.white;
        yield return waitForNab;

        player.transform.position = nabPos;

        // 커튼을 열고 미니게임 진행
        curtain.color = color_zero;
        yield return StartCoroutine(RielLaserMiniGame());

        // 미니게임이 끝나면 다시 커튼을 닫고 원래 위치로 복귀
        curtain.color = Color.white;
        yield return waitForNab;

        player.transform.position = returnPosition;

        curtain.color = color_zero;

        rielPhase2Nab = null;
        isNabchiMinigame = false;
        BattleSession.instance.ApplyCurrentSlot();
        BattleSession.instance.BackSkillActive();

        // 멈췄던 2페이즈 패턴 재개
        RielPhase2Pattern();
    }

    IEnumerator RielLaserMiniGame()
    {
        for (int round = 0; round < 2; round++)
        {
            // 기회 초기화 & 레이저 리스트 초기화
            successParry = false;

            // TODO: 발사 방향 정하기
            int[][] sets = new int[round == 0 ? 2 : 3][];

            // 위치 뽑기
            bool selectionFailed = false;
            const int maxAttempts = 50;
            int attempt = 0;

            do
            {
                // 1. 초기화
                ResetLaserSelected();
                selectionFailed = false;

                // 2. 세트 뽑기
                for (int i = 0; i < sets.Length; i++)
                {
                    sets[i] = SelectTransform();

                    if (sets[i] == null)
                    {
                        selectionFailed = true;
                        break;
                    }
                }
                attempt++;
            }
            while (attempt < maxAttempts && selectionFailed);

            // 계속 실패했다면 정해진 조합 실시
            if (selectionFailed)
            {
                sets[0] = new int[] { 0, 3 };
                sets[1] = new int[] { 1, 4 };

                if (sets.Length == 3)
                    sets[2] = new int[] { 2, 5 };
            }


            // TODO: 정한 위치에 따라서 레이저 길이 및 위치 조절
            RielLaserParry[] lasers = new RielLaserParry[sets.Length];
            for (int i = 0; i < sets.Length; i++)
            {
                Vector3 start = laserPoints[sets[i][0]].position;
                Vector3 end = laserPoints[sets[i][1]].position;

                // 풀에서(24번째 요소) Laser를 꺼내와서 PlayLaser() 실행 후 코루틴 끝나길 기다림
                Transform loc = BattleSession.instance.pool.Get(24).transform;
                RielLaserParry laser = loc.GetComponent<RielLaserParry>();

                laser.SetLaserPosition(start, end);
                loc.gameObject.SetActive(true);
                laser.PlayLaser();

                lasers[i] = laser;
            }

            // 모든 레이저가 종료될 때까지 대기
            bool anyActive;

            do
            {
                anyActive = false;

                foreach (RielLaserParry laser in lasers)
                {
                    if (laser.gameObject.activeSelf)
                    {
                        anyActive = true;
                        break;
                    }
                }

                if (anyActive)
                    yield return null;
            }
            while (anyActive);


            // 패링에 성공했다면 컷씬 및 유대치 상승
            if (successParry)
            {
                // 컷신
                Time.timeScale = 0.1f;
                awakenCut.color = Color.white;
                yield return waitForAwakeCut;
                awakenCut.color = color_zero;
                Time.timeScale = 1f;

                // 유대치 상승
                // (추후 시각적으로 티가 나도록 연출을 할 수 있으면 좋을 듯)
                BattleSession.instance.UpBondCount(1);
            }

            yield return waitForNextRound;
        }
    }

    int[] SelectTransform()
    {
        // 먼저 선택 가능한 리스트를 만듦
        List<int[]> candidates = new List<int[]>();

        int count = laserList.Length;

        for (int startIdx = 0; startIdx < count; startIdx++)
        {
            if (laserList[startIdx] != 0) continue;

            for (int endIdx = 0; endIdx < count; endIdx++)
            {
                if (laserList[endIdx] != 0) continue;

                int gap = Mathf.Abs(startIdx - endIdx);
                int circularDistance = Mathf.Min(gap, 6 - gap);

                // 자기 자신이나 바로 옆기등 제외 
                if (circularDistance < 2) continue;

                // 문제가 없으면 후보군에 추가
                candidates.Add(new int[] { startIdx, endIdx });
            }
        }

        // 만들 수 있는 후보가 없음
        if (candidates.Count == 0)
        {
            return null;
        }

        // 가능한 후보에서 랜덤으로 뽑기
        int randomIdx = Random.Range(0, candidates.Count);
        int[] selected = candidates[randomIdx];

        // 선택한 두 기둥을 사용중으로 표시
        laserList[selected[0]] = 1;
        laserList[selected[1]] = 1;

        return selected;
    }

    void ResetLaserSelected()
    {
        for (int i=0; i<laserList.Length; i++)
        {
            laserList[i] = 0;
        }
    }

    // ResetForRetry 내용 재사용을 위해 별도 제작한 함수
    // 납치를 제외한 나머지 코루틴 중단 및 연출 초기화
    void CleanRielStage()
    {
        StopAllCoroutines();

        rielPhase1BlackOut = null;
        rielPhase1Blackholl = null;
        rielPhase1Laser = null;

        // 2페이즈 
        rielPhase2Jjap = null;
        rielPhase2Laser = null;
        isNabchiMinigame = false;

        // 진행 중이던 연출을 원래 화면으로 복구
        blackOutBefore.color = color_zero;
        blackOutEffect.color = color_zero;
        BattleSession.instance.HideGoodNightEffect();
        curtain.color = color_zero;
        awakenCut.color = color_zero;

        currentWhiteHoll = null;

        // 각 레이저가 자기 코루틴과 콜라이더를 직접 정리하도록 함
        foreach (Transform child in lasers.transform)
        {
            RielLaser laser = child.GetComponent<RielLaser>();
            if (laser != null)
                laser.ResetForRetry();
        }

        jjapRiel.gameObject.SetActive(false); // 짭롈 제거 추가
    }

    // 리엘 보스전에서 죽어서 다시 시작하는 경우, 패턴 추가시 추가 필요
    public void ResetForRetry()
    {
        // 실행 중인 보스 패턴 코루틴 중단 및 참조 초기화
        // 암전·블랙홀·레이저 오브젝트와 효과 초기화
        //페이즈, 수면 스택, 보스 체력 초기화

        // BossBattleController가 실행 중인 패턴·보상 코루틴 중단
        //StopAllCoroutines();

        //rielPhase1BlackOut = null;
        //rielPhase1Blackholl = null;
        //rielPhase1Laser = null;

        //// 2페이즈 
        //rielPhase2Jjap = null;
        //rielPhase2Laser = null;

        CleanRielStage(); // 추가
        rielPhase2Nab = null;

        // 중단된 보상 코루틴의 상태도 초기화
        pendingHPRewards = 0;
        isProcessingHPRewards = false;

        sleepStack = 0;
        isFirstSleepOn = false;

        isNabchiMinigame = false;

        

        // 진행 중이던 연출을 원래 화면으로 복구
        //blackOutBefore.color = color_zero;
        //blackOutEffect.color = color_zero;
        //BattleSession.instance.HideGoodNightEffect();

        //currentWhiteHoll = null;

        //// 각 레이저가 자기 코루틴과 콜라이더를 직접 정리하도록 함
        //foreach (Transform child in lasers.transform)
        //{
        //    RielLaser laser = child.GetComponent<RielLaser>();
        //    if (laser != null)
        //        laser.ResetForRetry();
        //}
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

        jjapRiel.gameObject.SetActive(false);

        // 암전 패턴을 위한 추가
        blackOutBefore.color = color_zero;
        blackOutEffect.color = color_zero;

        // 악몽 패턴을 위한 추가
        BattleSession.instance.HideGoodNightEffect();

        StopRielPatterns();

        BattleSession.instance.GameClear();
    }

    // 오브젝트 정리함수, 패턴 추가할수록 추가 필요.
    public void StopRielPatterns()
    {
        if (rielPhase1BlackOut != null)
            StopCoroutine(rielPhase1BlackOut);

        if (rielPhase1Blackholl != null)
            StopCoroutine(rielPhase1Blackholl);

        if (rielPhase1Laser != null)
            StopCoroutine(rielPhase1Laser);

        // 2페이즈
        if (rielPhase2Jjap != null)
            StopCoroutine(rielPhase2Jjap);

        if (rielPhase2Laser != null) 
            StopCoroutine(rielPhase2Laser);

        rielPhase1BlackOut = null;
        rielPhase1Blackholl = null;
        rielPhase1Laser = null;

        rielPhase2Jjap = null;
        rielPhase2Laser = null;

        blackOutBefore.color = color_zero;
        blackOutEffect.color = color_zero;
        curtain.color = color_zero;
        awakenCut.color = color_zero;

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

        foreach (Transform child in jjapsLasers.transform)
        {
            RielLaser laser = child.GetComponent<RielLaser>();
            if (laser != null)
                laser.ResetForRetry();
        }

        jjapRiel.gameObject.SetActive(false);
    }
}

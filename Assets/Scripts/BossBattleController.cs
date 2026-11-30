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

    // 새로 만들어야 하는 부분
    // 보스 패턴 여러가지 -> 패턴을 만들고 그것이 플레이어에게 피해를 가하는지도 확인
    // 특히 공격에 맞으면 악몽 스택이 오르도록 작성
    // 유대치 관련 함수: 2페이즈에서 레이저 패링 성공시에 따라서 지급하도록하는 내용 필요
    // 또한 1페이즈 -> 스토리 -> 2페이즈 넘어갈 때 제작 필요
    // 프리즘 두번재 스킬에 대한 아이디어: 일단 두번째 스킬로 만들 것인가? 또한 획득 구현이나 스킬 구현은 어떻게 하지? 등등

    

    [Header("plag")]
    public bool rielPhase1;
    public bool rielPhase2;

    [Header ("Object")]
    public RielBoss riel;
    public static BossBattleController instance;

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
            BattleSession.instance.activeCharacterController.StartCoroutine("DeadRoutine()");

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


    public void RielPhase1Clear()
    {
        rielPhase1 = false;
        rielPhase2 = true;

        BattleSession.instance.GameClear();
    }

    public void RielPhase2Clear()
    {
        rielPhase1 = false;
        rielPhase2 = false;

        BattleSession.instance.GameClear();
    }
}

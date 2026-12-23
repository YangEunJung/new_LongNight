using UnityEngine;

public class InteractionController : MonoBehaviour
{
    // Physics2D.OverlapCircle 메소드를 써서 주변에 있는 대상을 찾음
    // 주변에 대상이 있으면 가장 가까운 대상을 선택하고 다음의 행동을 함
    // f 키 이미지 활성화 및 위치 이동(일단은 해당 대상의 위치)
    // f키로 입력을 확인 받음
    // 침대의 경우 4초정도(변경 가능성 o) 누르고 있어야 하고
    // 패링의 경우 단발적인 입력

    // 예상 흐름: Update 문에서 타겟을 찾고 찾으면 함수 호출
    // (함수 내용: f키 이미지 활성화 및 이동
    // (타겟의 종류에 따라 다른 함수 호출, 침대같이 오래 누르는 경우 or 단발적 키입력)

    // 상호작용 가능 오브젝트 스크립트를 상속 관계로 작성한다면 어떨까?
    // 타겟의 종류에 따라 알아서 오버라이드해서 호출하지 않을까?

    public Collider2D targetCol;
    public Interactable target;
    public LayerMask targetLayer;

    public float holdTime;

    bool holdCompleted;

    private void Update()
    {
        Collider2D[] foundCol =
            Physics2D.OverlapCircleAll(transform.position, 2f, targetLayer);

        Interactable foundTarget = null;
        Collider2D foundTargetCol = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider2D col in foundCol)
        {
            Interactable candidate = col.GetComponentInParent<Interactable>();

            if (candidate == null || !candidate.CanInteract)
                continue;

            float distance = Vector2.Distance(transform.position, candidate.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                foundTarget = candidate;
                foundTargetCol = col;
            }
        }

        targetCol = foundTargetCol;


        // 대상이 바뀌었을 때 이전 대상의 안내를 정리
        if (foundTarget != target)
        {
            if (target != null)
            {
                target.HidePrompt();
                target.CancelHold();
            }

            target = foundTarget;
            holdTime = 0f;
            holdCompleted = false;
        }

        // 주변에 대상이 없으면 여기서 끝
        if (target == null)
            return;

        target.OnInteractable();

        // HoldSeconds가 0이면 F를 한 번 눌렀을 때 실행
        if (target.HoldSeconds <= 0f)
        {
            if (Input.GetKeyDown(KeyCode.F))
                target.OnFButton();

            return;
        }

        // 홀드 완료 후에는 F를 뗄 때까지 다시 실행하지 않음
        if (holdCompleted)
        {
            if (Input.GetKeyUp(KeyCode.F))
            {
                holdCompleted = false;
                holdTime = 0f;
                target.CancelHold();
            }

            return;
        }

        if (Input.GetKey(KeyCode.F))
        {
            holdTime = Mathf.Min(
                holdTime + Time.deltaTime,
                target.HoldSeconds
            );

            if (holdTime >= target.HoldSeconds)
            {
                target.OnFButton();
                holdCompleted = true;
                holdTime = 0f;
            }
        }
        else if (Input.GetKeyUp(KeyCode.F))
        {
            holdTime = 0f;
            target.CancelHold();
        }
    }

    public float HoldProgress
    {
        get
        {
            if (target == null || target.HoldSeconds <= 0f)
                return 0f;

            return Mathf.Clamp01(holdTime / target.HoldSeconds);
        }
    }
}

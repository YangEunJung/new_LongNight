using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;

public class RielLaserParry : Interactable
{
    Collider2D col; // loop에만 달려있음.
    public SpriteRenderer startSprite; // 인스펙터 연결
    public SpriteRenderer loopSprite; // 인스펙터 연결

    WaitForSeconds waitStart;
    WaitForSeconds waitLoop;
    WaitForSeconds waitEnd;

    public bool isLaserLooping;

    Color color_zero;
    Color color_one;

    Vector3 promptPosition;

    public override bool CanInteract =>
        isLaserLooping &&
        BossBattleController.instance.isAbleToParry &&
        !BossBattleController.instance.successParry;


    private void Awake()
    {
        col = GetComponentInChildren<Collider2D>();

        // 임시
        waitStart = new WaitForSeconds(2f);
        waitLoop = new WaitForSeconds(0.7f);
        waitEnd = new WaitForSeconds(0.1f);

        color_zero = new Color(107/255f, 216/255f, 255/255f, 0f);
        color_one = new Color(107 / 255f, 216 / 255f, 255 / 255f, 1f);
    }

    private void OnEnable()
    {
        startSprite.color = color_zero;
        loopSprite.color = color_zero;

        isLaserLooping = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"충돌 대상: {collision.name}, 태그: {collision.tag}");
        Debug.Log($"패링 상태: {BossBattleController.instance.successParry}");

        if (!collision.CompareTag("Player")) return;

        var character = BattleSession.instance.activeCharacterController;

        if (character == null) return;

        if (BossBattleController.instance.successParry) return;


        character.currentState.currentHp -= character.currentState.originCharacterData.maxHealth * 0.5f;
    }

    public void PlayLaser()
    {
        StartCoroutine(LaserCouroutine());
    }

    // 부족한 내용: 스프라이트 위치 오른쪽 끝으로 최대한 조정하고 싶은데 어케하는건지 모르겟으
    // -> 스프라이트 에디터에서 피벗 설정 변경
    public IEnumerator LaserCouroutine()
    {
        // 예고
        col.enabled = false;
        startSprite.color = color_one;
        yield return waitStart;
        startSprite.color = color_zero;
        // Debug.Log($"레이저 코루틴 시작: {name}, timeScale={Time.timeScale}");

        // 루프 시작
        isLaserLooping = true;
        BossBattleController.instance.isAbleToParry = true;
        loopSprite.color = color_one;
        col.enabled = true;
        // Debug.Log($"콜라이더 켜짐: {col.name}, enabled={col.enabled}, active={col.gameObject.activeInHierarchy}");
        yield return waitLoop;

        // 루프 종료
        isLaserLooping = false; // 추가
        BossBattleController.instance.isAbleToParry = false;
        col.enabled = false;
        loopSprite.color = color_zero;


        // 종료
        col.enabled = false;
        startSprite.color = color_one;
        yield return waitEnd;
        startSprite.color = color_zero;
        gameObject.SetActive(false);
    }

    public void ResetForRetry()
    {
        StopAllCoroutines();

        if (col != null)
            col.enabled = false;

        startSprite.color = color_zero;
        loopSprite.color = color_zero;


        gameObject.SetActive(false);
    }

    public override void OnFButton()
    {
        // 패링 가능한지 확인하고 (loop가 true여야 됨) 아니면 return
        if (!isLaserLooping) return;

        // 패링을 성공했다고 알림
        BossBattleController.instance.isAbleToParry = false;
        BossBattleController.instance.successParry = true;
    }


    // 배치하는 함수 추가
    public void SetLaserPosition(Vector3 start, Vector3 end)
    {
        Vector2 dir = (Vector2)(end - start);
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        transform.position = start;
        transform.rotation = Quaternion.Euler(0f, 0f, angle + 180f);

        startSprite.transform.localPosition = Vector3.zero;
        loopSprite.transform.localPosition = Vector3.zero;

        // 예고 스프라이트는 원래 크기 유지, 루프 스프라이트만 두 기둥 사이 길이로 조절
        float length = dir.magnitude;
        float spriteWidth = loopSprite.sprite.bounds.size.x;

        Vector3 scale = loopSprite.transform.localScale;
        scale.x = length / spriteWidth; // 가야하는 거리 / 현재 스프라이트 길이
        loopSprite.transform.localScale = scale;

        promptPosition = (start + end) / 2f;

    }

    public override void OnInteractable()
    {
        FImage.SetActive(true);

        Vector3 screenPos =
            Camera.main.WorldToScreenPoint(promptPosition);

        FImage.transform.position = screenPos;
    }
}

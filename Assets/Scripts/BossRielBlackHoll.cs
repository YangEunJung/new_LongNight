using System.Collections;
using UnityEngine;

public class BossRielBlackHoll : MonoBehaviour
{
    Collider2D col;
    float pullSpeed;
    bool isPulling;

    WaitForFixedUpdate wait;

    ActiveCharacterController pulledCharacter; // 추가

    private void Awake()
    {
        col = GetComponent<Collider2D>();
        pullSpeed = 3f;
        wait = new WaitForFixedUpdate();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isPulling) return;
        if (!collision.CompareTag("Player")) return;
        if (BattleSession.instance.activeCharacterController == null) return;

        // 블랙홀 가운데로 끌어당긴 다음 화이트홀의 위치로 이동
        //collision.transform.position = Vector3.MoveTowards(collision.transform.position, transform.position, pullSpeed * Time.deltaTime);
        StartCoroutine(Pull(BattleSession.instance.activeCharacterController));
        
    }

    IEnumerator Pull(ActiveCharacterController c)
    {
        isPulling = true;
        c.SetIsBeingPulled(true);
        Rigidbody2D player = c.GetComponent<Rigidbody2D>();

        pulledCharacter = c; // 추가

        while (Vector2.Distance(player.position, transform.position) > 0.05f){
            Vector2 nextPosition = Vector2.MoveTowards(player.position, transform.position, pullSpeed * Time.fixedDeltaTime);

            player.MovePosition(nextPosition);

            yield return wait;
        }

        BossBattleController.instance.ActiveWhiteHoll();

        c.SetIsBeingPulled(false);
        pulledCharacter = null; // 추가
        isPulling = false;
    }


    // 추가
    private void OnDisable()
    {
        StopAllCoroutines();

        if (pulledCharacter != null)
        {
            pulledCharacter.SetIsBeingPulled(false);
            pulledCharacter = null;
        }

        isPulling = false;
    }
}

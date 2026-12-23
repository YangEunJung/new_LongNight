using UnityEngine;
using UnityEngine.UI;

public class RielBossVsBed : Interactable
{
    public override float HoldSeconds => 4f;

    public GameObject gaugeSlider;

    bool isGaugeCompleted;

    public Collider2D col; // 추가

    public override void OnInteractable()
    {
        base.OnInteractable();

        if (!isGaugeCompleted && gaugeSlider != null)
        {
            gaugeSlider.SetActive(true);

            // 추가
            Bounds bounds = col.bounds;
            Vector3 worldPos = new Vector3(bounds.center.x, bounds.min.y, transform.position.z);
            Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);
            //screenPos.y -= 15f;

            RectTransform rect = gaugeSlider.GetComponent<RectTransform>();
            RectTransform parent = rect.parent as RectTransform;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parent, screenPos, null, out Vector2 localPos))
            {
                rect.localPosition = new Vector3(localPos.x, localPos.y, 0f);
            }
            //gaugeSlider.transform.position = Camera.main.WorldToScreenPoint(screenPos); // 추가
        }
            
    }

    public override void OnFButton()
    {
        BossBattleController.instance.CleanSleepStack();

        isGaugeCompleted = true;

        if (gaugeSlider != null)
            gaugeSlider.SetActive(false);
    }

    public override void HidePrompt()
    {
        base.HidePrompt();

        if (gaugeSlider != null)
            gaugeSlider.SetActive(false);

        // 침대 범위를 벗어나 다시 들어오면 새 상호작용으로 취급
        isGaugeCompleted = false;
    }
}

using UnityEngine;
using UnityEngine.UI;

public class RielBossVsBed : Interactable
{
    public override float HoldSeconds => 4f;

    public GameObject gaugeSlider;

    bool isGaugeCompleted;

    public override void OnInteractable()
    {
        base.OnInteractable();

        if (!isGaugeCompleted && gaugeSlider != null)
            gaugeSlider.SetActive(true);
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

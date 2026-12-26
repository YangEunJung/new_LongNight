using UnityEngine;
using UnityEngine.UI;

public class ActiveSkillCoolTimeIcon : MonoBehaviour
{
    public Image color; // 인스펙터 연결
    SkillExecutor currentSkill;
    //public int iconIndex;

    public void Init(SkillExecutor skill)
    {
        gameObject.SetActive(true);
        currentSkill = skill;

    //    Debug.Log(
    //    $"아이콘: {name}, " +
    //    $"activeSelf: {gameObject.activeSelf}, " +
    //    $"activeInHierarchy: {gameObject.activeInHierarchy}"
    //);
    }

    private void LateUpdate()
    {
        if (currentSkill == null) return;

        if (currentSkill.maxCoolTime > 0.0f)
        {
            color.fillAmount = currentSkill.timer / currentSkill.maxCoolTime;
        }
    }

    public void Clear()
    {
        currentSkill = null;
        gameObject.SetActive(false);
    }
}

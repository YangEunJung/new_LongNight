using UnityEngine;
using UnityEngine.UI;

public class Icon : MonoBehaviour
{
    public int iconIndex;
    public Image iconImage;
    public ActiveSkillCoolTimeIcon activeIcon; // 인스펙터 연결로 추가

    private void Awake()
    {
        //iconImage = transform.GetChild(0).GetComponent<Image>();
    }

    // 추가
    public void InitIcon(CharacterData data)
    {
        iconImage.sprite = data.icon;

        // new
        if (activeIcon != null)
            activeIcon.Clear();
    }

}

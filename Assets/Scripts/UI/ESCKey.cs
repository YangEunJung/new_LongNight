using UnityEngine;

public class ESCKey : MonoBehaviour
{
    // 닫을 수 있는 팝업이 열려있으면 팝업을 닫고 종료
    // 팝업은 없고 ESC 메뉴가 열려있으면 메뉴를 닫고 시간 재개 
    // 모두 비활성화 중이고 전투 중인 경우 ESC 메뉴 열고 시간 정지
    // (') 스토리 진행 중인 경우 별도의 ESC 메뉴 열기 (나중에 만들기 ㅇㅇ)

    // ESC로 끄기 추가
    public GameObject guideUI;
    public GameObject ESCMenu;
    public GameObject frontWarnPopUp;
    public GameObject prismWarnPopup;
    public GameObject skillWarnPopup;
    public GameObject frontCharacterInfo;
    public GameObject backCharacterInfo;

    GameObject[] UISets;

    public LevelUp levelUp;

    private void Awake()
    {
        UISets = new GameObject[] { guideUI, ESCMenu, frontWarnPopUp, prismWarnPopup, skillWarnPopup,
        frontCharacterInfo, backCharacterInfo};
    }
    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        HandleEscape();
    }
    private void HandleEscape()
    {
        // 열린 팝업이나 메뉴를 먼저 처리하고,
        // 닫을 것이 없으면 전투 중일 때 ESC 메뉴를 연다.


        foreach (GameObject ui in UISets)
        {
            if (ui == null || !ui.activeInHierarchy) continue;

            if (ui == ESCMenu)
            {
                BattleEsc esc = ui.GetComponent<BattleEsc>();
                if (esc != null) esc.OnClickReturn();
                return;
            }

            else if (ui == skillWarnPopup)
            {
                levelUp.Hide();
                return;
            }

            else if (ui == frontCharacterInfo)
            {
                TeamMaker.instance.XButton(true);
                return;
            }
            else if (ui == backCharacterInfo)
            {
                TeamMaker.instance.XButton(false);
                return;
            }

            ui.SetActive(false);
            return;
            
        }

        if (BattleSession.instance.isLive)
        {
            Time.timeScale = 0;
            ESCMenu.SetActive(true);
        }
    }

}


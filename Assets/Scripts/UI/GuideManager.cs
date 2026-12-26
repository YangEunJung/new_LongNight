using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
//using UnityEngine.Windows;

public class GuideManager : MonoBehaviour
{
    // 왼 오 버튼, 이미지, x버튼 등

    public int index;
    public Sprite[] list; // 인스펙터 연결
    public Image image; // 22

    public Button left; //33
    public Button right; //44

    // 추가
    public Sprite[] interactionGuideList;
    Sprite[] currentList;

    private void Awake()
    {
        index = 0;
        UpdateButtonState();
    }

    // 방향키 지원
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            LeftButton();
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            RightButton();
        }
    }

    public void LeftButton()
    {
        if (index <= 0)
        {
            return;
        }

        index -= 1;
        index = Mathf.Max(index, 0);
        image.sprite = list[index];

        UpdateButtonState();
    }

    public void RightButton()
    {
        // 수정
        if (currentList == null || index >= currentList.Length - 1)
            return;

        index += 1;
        index = Mathf.Min(index, currentList.Length);
        image.sprite = currentList[index];

        UpdateButtonState();
    }

    public void XButton()
    {
        gameObject.SetActive(false);
    }

    public void ShowPopup()
    {
        //gameObject.SetActive (true);

        // 추가
        OpenGuide(list);
    }

    // 추가
    public void ShowInteractionGuide()
    {
        OpenGuide(interactionGuideList);
    }

    void UpdateButtonState()
    {
        left.interactable = index > 0;
        right.interactable = currentList != null && index < currentList.Length - 1;
    }

    // 추가
    void OpenGuide(Sprite[] guideList)
    {
        if (guideList == null || guideList.Length == 0) return;

        currentList = guideList;
        index = 0;
        image.sprite = currentList[index];

        UpdateButtonState();
        gameObject.SetActive(true);
    }
}

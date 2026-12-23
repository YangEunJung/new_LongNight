using UnityEngine;

public class Interactable : MonoBehaviour
{
    [Header("#Game Setting")]
    public GameObject FImage;
    //Color color_zero;
    //Color color_one;

    [Header("Value")]
    // 0이면 한 번 누르기, 양수면 해당 시간만큼 누르기
    public virtual float HoldSeconds => 0f;

    public virtual bool CanInteract => true;


    private void Awake()
    {
        //color_zero = new Color(0, 0, 0, 0f);
        //color_one = new Color(0, 0, 0, 1f);
    }

    public virtual void OnInteractable()
    {
        FImage.SetActive(true);
        //FImage.transform.position = transform.position;
        FImage.transform.position = Camera.main.WorldToScreenPoint(transform.position);
    }

    public virtual void OnFButton()
    {

    }

    public virtual void CancelHold() { }

    public virtual void HidePrompt()
    {
        if (FImage != null)
            FImage.SetActive(false);
    }
}

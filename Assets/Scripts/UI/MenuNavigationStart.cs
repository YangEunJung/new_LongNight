using UnityEngine;
using UnityEngine.EventSystems;

public class MenuNavigationStart : MonoBehaviour
{
    [SerializeField] private GameObject firstButton;

    private void OnEnable()
    {
        if (EventSystem.current == null || firstButton == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstButton);
    }
}
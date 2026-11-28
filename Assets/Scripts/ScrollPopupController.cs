using UnityEngine;
using UnityEngine.UI;

public class ScrollPopupController : MonoBehaviour
{
    [Header("—сылки на UI")]
    [SerializeField] private Button scrollButton;
    [SerializeField] private GameObject popupImageObject;

    private void Awake()
    {
        if (popupImageObject != null)
        {
            popupImageObject.SetActive(false);
        }

        if (scrollButton != null)
        {
            scrollButton.onClick.AddListener(TogglePopup);
        }
    }

    public void TogglePopup()
    {
        if (popupImageObject == null)
        {
            return;
        }

        bool nextState = !popupImageObject.activeSelf;
        popupImageObject.SetActive(nextState);
    }

    private void OnDestroy()
    {
        if (scrollButton != null)
        {
            scrollButton.onClick.RemoveListener(TogglePopup);
        }
    }
}
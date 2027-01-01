using TMPro;
using UnityEngine;

public class DialogController : MonoBehaviour
{
    
    [Header("Dialog Controller Settings")]
    [SerializeField] private GameObject dialogUI;
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI message;
    [SerializeField] private GameObject acceptButton;
    [SerializeField] private GameObject declineButton;
    [SerializeField] private GameObject closeButton;
    [SerializeField] private TextMeshProUGUI acceptButtonText;
    [SerializeField] private TextMeshProUGUI declineButtonText;


    public void ShowDialog(
        string title, 
        string message, 
        bool showAcceptDeclineButtons = true, 
        string acceptText = "Accept", 
        string declineText = "Decline")
    {
        dialogUI.SetActive(true);
        this.title.text = title;
        this.message.text = message;
        acceptButton.SetActive(showAcceptDeclineButtons);
        declineButton.SetActive(showAcceptDeclineButtons);
        closeButton.SetActive(!showAcceptDeclineButtons);
        acceptButtonText.text = acceptText;
        declineButtonText.text = declineText;
    }

    public void HideDialog()
    {
        dialogUI.SetActive(false);
    }

    public bool OnAcceptButtonClicked()
    {
        HideDialog();
        // Handle accept action here
        return true;
    }

    public bool OnDeclineButtonClicked()
    {
        HideDialog();
        // Handle decline action here
        return false;
    }

    public bool OnCloseButtonClicked()
    {
        HideDialog();
        // Handle close action here
        return false;
    }
}

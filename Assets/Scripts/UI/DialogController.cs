using System;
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

    private Action onAccept;
    private Action onDecline;

    public void ShowDialog(
        string title,
        string message,
        bool showAcceptDeclineButtons = true,
        string acceptButtonText = "Accept",
        string declineButtonText = "Decline",
        Action onAccept = null,
        Action onDecline = null)
    {
        this.onAccept = onAccept;
        this.onDecline = onDecline;
        dialogUI.SetActive(true);
        this.title.text = title;
        this.message.text = message;
        acceptButton.SetActive(showAcceptDeclineButtons);
        declineButton.SetActive(showAcceptDeclineButtons);
        closeButton.SetActive(!showAcceptDeclineButtons);
        this.acceptButtonText.text = acceptButtonText;
        this.declineButtonText.text = declineButtonText;
        // move to ui controls
        CustomInput.Instance.SetDialogInputMap();
        CustomInput.Instance.ShowCursor();
    }

    public void HideDialog()
    {
        dialogUI.SetActive(false);
        onAccept = null;
        onDecline = null;
        // move to player controls
        CustomInput.Instance.SetPlayerInputMap();
        CustomInput.Instance.HideCursor();
    }

    public void OnAcceptButtonClicked()
    {
        Debug.Log("DialogController: Accept button clicked.");
        Action callback = onAccept;
        HideDialog();
        callback?.Invoke();
    }

    public void OnDeclineButtonClicked()
    {
        Debug.Log("DialogController: Decline button clicked.");
        Action callback = onDecline;
        HideDialog();
        callback?.Invoke();
    }

    public void OnCloseButtonClicked()
    {
        Debug.Log("DialogController: Close button clicked.");
        HideDialog();
    }
}

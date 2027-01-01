using TMPro;
using UnityEngine;

public class PopupController : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] private TextMeshProUGUI messageText;

    // Update is called once per frame
    public void ShowPopup(string message, float duration = 3f)
    {
        messageText.text = message;
        System.Collections.IEnumerator ShowPopupCoroutine(string message)
        {
            messageText.text = message;
            animator.SetTrigger("Show");
            yield return new WaitForSeconds(duration);
            animator.SetTrigger("Hide");
            yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
            Destroy(gameObject);
        }
        StartCoroutine(ShowPopupCoroutine(message));
    }
}

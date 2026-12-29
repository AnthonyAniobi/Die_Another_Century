using UnityEngine;

public abstract class NpcController : MonoBehaviour
{
    internal Vector2 move = Vector2.zero;
    internal bool sprinting = false;

    public abstract void SetPlayerTransform(Transform player);

    public abstract void NpcDies();

    public Animator animator;
    public GameObject mapIcon;

    void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    internal System.Collections.IEnumerator RemoveNpcAfterDeath(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }

    public void ToggleMapIcon(bool isVisible)
    {
        if (mapIcon != null)
        {
            mapIcon.SetActive(isVisible);
        }
    }
}

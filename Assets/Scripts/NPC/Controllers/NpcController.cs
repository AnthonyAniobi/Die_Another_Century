using UnityEngine;

public abstract class NpcController : MonoBehaviour
{
    internal Vector2 move = Vector2.zero;
    internal Vector2 look = Vector2.zero;
    internal bool sprinting = false;
    internal bool jump = false;
    public Animator animator;
    public GameObject mapIcon;

    public abstract void SetPlayerTransform(Transform player);

    public abstract void NpcDies();
    
    void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        if (mapIcon != null)
        {
            mapIcon.SetActive(false);
        }
    }
    
    // void Start()
    // {
        
    // }

    public void SetHurtAnimation()
    {
        if (animator != null)
        {
            animator.SetTrigger("Hurt");
        }
    }

    internal void RemoveNpcAfterDeath(float delay)
    {
        System.Collections.IEnumerator RemoveNpcAfterDeath(float delay)
        {
            yield return new WaitForSeconds(delay);
            Destroy(gameObject);
        }

        StartCoroutine(RemoveNpcAfterDeath(delay));
        
    } 

    

    public void ToggleMapIcon(bool isVisible)
    {
        if (mapIcon != null)
        {
            mapIcon.SetActive(isVisible);
        }
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthController : MonoBehaviour
{
    [Header("Health UI Elements")]
    [SerializeField] private Slider healthBarSlider;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Image healthBarFillImage;
    [SerializeField] private Canvas floatingHealthCanvas; // Canvas for floating health UI 

    //
    private int maxHealth = 3; // maximum health of the enemy
    private HealthType healthType = HealthType.Enemy; // type of health (Enemy, NPC, player)
    private Animator animator;
    private int currentHealth;
    private bool isDead = false;
    
    public enum HealthType
    {
        Enemy,
        NPC, 
        player,
    }

    public void Initialize(int maxHealth, HealthType healthType)
    {
        this.maxHealth = maxHealth;
        this.healthType = healthType;
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        if(floatingHealthCanvas != null)
        {
            floatingHealthCanvas.worldCamera = Camera.main; // Assign the main camera to the canvas
            floatingHealthCanvas.enabled = true; // Enable the canvas
        }
    }

    void Start()
    {
        Initialize(maxHealth, healthType);
    }

    void Update()
    {
        if (floatingHealthCanvas != null)
        {
            // Make the floating health UI face the camera
            floatingHealthCanvas.transform.LookAt(Camera.main.transform);
            floatingHealthCanvas.transform.Rotate(0, 180, 0); // Rotate 180 degrees to face the camera correctly
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("bullet"))
        {
            TakeDamage(1, other.transform.forward); // Assuming 1 is the damage value for the bullet
            Destroy(other.gameObject); // Destroy the bullet after it hits
            Debug.Log($"{healthType} took damage from bullet!");
        }
        
    }

    public void TakeDamage(int damage, Vector3 hitDirection = default)
    {
        if (isDead)
        {
            return;
        }
        currentHealth -= damage;

        
        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            GetComponent<NpcController>().SetHurtAnimation();
        }
    }

    void Die()
    {
        GetComponent<NpcController>().NpcDies();
    }
}

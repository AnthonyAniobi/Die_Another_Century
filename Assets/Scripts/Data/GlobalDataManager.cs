using UnityEngine;

public class GlobalDataManager : MonoBehaviour
{
    public static GlobalDataManager Instance { get; private set; }
    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }

    // all the prefabs and objects that need to be accessed by other scripts
    [Header("Prefabs")]
    public GameObject farmerNPCPrefab;
    public GameObject playerPrefab;
    public GameObject chickenPrefab;
    public GameObject cowPrefab;
    public GameObject wolfPrefab;
    public GameObject crocodilePrefab; 
    public GameObject rabbitPrefab; 
    public GameObject banditPrefab;

    [Header("Audio Clips")]
    public AudioClip[] playerFootstepClips;
    public AudioClip playerLandingClip;


    // [Header("Sprites")]

    
}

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
    [Header("Character Prefabs")]
    public GameObject farmerNPCPrefab;
    public GameObject womanNPCPrefab;
    public GameObject mordernPersonNPCPrefab;
    public GameObject playerPrefab;
    public GameObject chickenPrefab;
    public GameObject cowPrefab;
    public GameObject wolfPrefab;
    public GameObject crocodilePrefab; 
    public GameObject rabbitPrefab; 
    public GameObject banditPrefab;

    [Header("Environment Prefabs")]
    public GameObject woodenHousePlainPrefab;
    public GameObject woodenHouseTPrefab;
    public GameObject woodenHouseLPrefab;
    public GameObject tavernPrefab;
    public GameObject windmillPrefab;
    public GameObject safeHousePrefab;

    [Header("Weapon Prefabs")]
    public GameObject swordPrefab;
    public GameObject pistolPrefab;
    public GameObject riflePrefab;
    public GameObject shotgunPrefab;
    public GameObject RPGPrefab;
    public GameObject grenadeLauncherPrefab;
    

    [Header("Audio Clips")]
    public AudioClip[] playerFootstepClips;
    public AudioClip playerLandingClip;
    // public 
    
    [Header("Music Clips")]
    public AudioClip menuMusicClip;
    public AudioClip gameAction1MusicClip;
    public AudioClip gameAction2MusicClip;



    // [Header("Sprites")]

    
}

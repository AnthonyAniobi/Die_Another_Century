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
    public AudioClip pistolShotClip;
    public AudioClip rifleShotClip;
    public AudioClip shotgunShotClip;
    public AudioClip RPGShotClip;
    public AudioClip grenadeLauncherShotClip;

    [Header("Music Clips")]
    public AudioClip menuMusicClip;
    public AudioClip gameAction1MusicClip;
    public AudioClip gameAction2MusicClip;

    [Header("UI Elements")]
    public GameObject ammoIndicatorPrefab;



    // [Header("Sprites")]

    

    public GameObject GetWeaponPrefab(WeaponType weaponType)
    {
        switch (weaponType)
        {
            case WeaponType.Sword:
                return swordPrefab;
            case WeaponType.Pistol:
                return pistolPrefab;
            case WeaponType.Rifle:
                return riflePrefab;
            case WeaponType.Shotgun:
                return shotgunPrefab;
            case WeaponType.RPG:
                return RPGPrefab;
            case WeaponType.GrenadeLauncher:
                return grenadeLauncherPrefab;
            default:
                Debug.LogWarning("GlobalDataManager: No prefab found for weapon type: " + weaponType);
                return null;
        }
    }

    public AudioClip weaponShotClip(WeaponType weaponType)
    {
        switch (weaponType)
        {
            case WeaponType.Sword:
                return null; // No shot sound for sword
            case WeaponType.Pistol:
                return pistolShotClip;
            case WeaponType.Rifle:
                return rifleShotClip;
            case WeaponType.Shotgun:
                return shotgunShotClip;
            case WeaponType.RPG:
                return RPGShotClip;
            case WeaponType.GrenadeLauncher:
                return grenadeLauncherShotClip;
            default:
                Debug.LogWarning("GlobalDataManager: No shot clip found for weapon type: " + weaponType);
                return null;
        }
    }
}

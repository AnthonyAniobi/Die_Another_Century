using UnityEngine;
using PlayerData;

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

    [Header("Player Sprites")]
    public Sprite swatPlayerSprite;
    public Sprite specialForcesPlayerSprite;
    public Sprite warSoldierPlayerSprite;
    public Sprite gasMaskSoldierPlayerSprite;
    public Sprite futuristicPlayerSprite;

    [Header("Player Avatars")]
    public Avatar swatAvatar;
    public Avatar specialForcesAvatar;
    public Avatar warSoldierAvatar;
    public Avatar gasMaskSoldierAvatar;
    public Avatar futuristicTrooperAvatar;


    public GameObject GetWeaponPrefab(WeaponType weaponType)
    {
        switch (weaponType)
        {
            case WeaponType.knife:
                return swordPrefab;
            case WeaponType.Pistol:
                return pistolPrefab;
            case WeaponType.Rifle:
                return riflePrefab;
            case WeaponType.Shotgun:
                return shotgunPrefab;
            case WeaponType.RPG:
                return RPGPrefab;
            case WeaponType.Grenade:
                return grenadeLauncherPrefab;
            default:
                Debug.LogWarning("GlobalDataManager: No prefab found for weapon type: " + weaponType);
                return null;
        }
    }

    public AudioClip GetWeaponShotClip(WeaponType weaponType)
    {
        switch (weaponType)
        {
            case WeaponType.knife:
                return null; // No shot sound for sword
            case WeaponType.Pistol:
                return pistolShotClip;
            case WeaponType.Rifle:
                return rifleShotClip;
            case WeaponType.Shotgun:
                return shotgunShotClip;
            case WeaponType.RPG:
                return RPGShotClip;
            case WeaponType.Grenade:
                return grenadeLauncherShotClip;
            default:
                Debug.LogWarning("GlobalDataManager: No shot clip found for weapon type: " + weaponType);
                return null;
        }
    }

    public Sprite GetPlayerSprite(PlayerTypeEnum playerType)
    {
        switch (playerType)
        {
            case PlayerTypeEnum.Swat:
                return swatPlayerSprite;
            case PlayerTypeEnum.SpecialForces:
                return specialForcesPlayerSprite;
            case PlayerTypeEnum.WarSoldier:
                return warSoldierPlayerSprite;
            case PlayerTypeEnum.GasMaskSoldier:
                return gasMaskSoldierPlayerSprite;
            case PlayerTypeEnum.FuturisticSoldier:
                return futuristicPlayerSprite;
            default:
                Debug.LogWarning("GlobalDataManager: No sprite found for player type: " + playerType);
                return null;
        }
    }

    public Avatar GetAvatarForPlayerType(PlayerTypeEnum playerType)
    {
        switch (playerType)
        {
            case PlayerTypeEnum.Swat:
                return swatAvatar;
            case PlayerTypeEnum.SpecialForces:
                return specialForcesAvatar;
            case PlayerTypeEnum.WarSoldier:
                return warSoldierAvatar;
            case PlayerTypeEnum.GasMaskSoldier:
                return gasMaskSoldierAvatar;
            case PlayerTypeEnum.FuturisticSoldier:
                return futuristicTrooperAvatar;
            default:
                Debug.LogWarning("GlobalDataManager: No avatar found for player type: " + playerType);
                return null;
        }
    }

    public GameObject GetNpcPrefab(NpcTypeEnum npcType)
    {
        switch (npcType)
        {
            case NpcTypeEnum.Farmer:
            case NpcTypeEnum.Villager:
            case NpcTypeEnum.YoungVillager:
                return farmerNPCPrefab;
            case NpcTypeEnum.Woman:
                return womanNPCPrefab;
            case NpcTypeEnum.Cow:
                return cowPrefab;
            case NpcTypeEnum.Chicken:
                return chickenPrefab;
            case NpcTypeEnum.Rabbit:
                return rabbitPrefab;
            default:
                Debug.LogWarning("GlobalDataManager: No prefab found for NPC type: " + npcType);
                return null;
        }
    }

    public GameObject GetEnemyPrefab(EnemyTypeEnum npcType)
    {
        switch (npcType)
        {
            case EnemyTypeEnum.Brute:
            case EnemyTypeEnum.Ninja:
                return banditPrefab;
            case EnemyTypeEnum.crocodile:
                return crocodilePrefab;
            case EnemyTypeEnum.wolf:
                return wolfPrefab;
            default:
                Debug.LogWarning("GlobalDataManager: No prefab found for Enemy NPC type: " + npcType);
                return null;
        }
    }
}

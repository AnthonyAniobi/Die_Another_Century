using UnityEngine;
using PlayerData;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class PlayerManager : MonoBehaviour
{
    [Header("Player Type")]
    public PlayerTypeEnum playerType;
    
    [Header("Player Type Objects")]
    public GameObject swat;
    public GameObject specialForces;
    public GameObject warSoldier;
    public GameObject gasMaskSoldier;
    public GameObject futuristicTrooper;
    
    [Header("Player Type Data")]
    public TextMeshProUGUI playerNameText;
    public Image image;

    private Animator animator;
    internal Sprite sprite;
    private string playerName;
    
    void Awake()
    {
        animator = GetComponent<Animator>();
        // InitializePlayerType(playerType);
    }
    public void Initialize(PlayerTypeEnum type)
    {
        Debug.Log("PlayerManager: Initializing player with type: " + type);
        playerType = type;
        ActivatePlayerType(type);
        animator.avatar = GlobalDataManager.Instance.GetAvatarForPlayerType(type);
        sprite = GlobalDataManager.Instance.GetPlayerSprite(type);
        playerName = type.GetDisplayName();
        playerNameText.text = playerName;
        image.sprite = sprite;
        // initialize player controller
        // GetComponent<PlayerController>().Initialize(type);
        // initialize attack controller
        GetComponent<PlayerAttackController>().Initialize(type);
        // initialize starting ammo
        GetComponent<PlayerAmmoManager>().Initialize(new Dictionary<WeaponType, int>
        {
            { WeaponType.None, 0},
            { WeaponType.knife, 1},
            { WeaponType.Pistol, 5},
            { WeaponType.Rifle, 15},
            { WeaponType.Shotgun, 12},
            { WeaponType.Grenade, 5},
            {WeaponType.RPG, 10},
        });
        
        // initialize health
        GetComponent<HealthController>().Initialize(
            playerType.GetHealth(),
            HealthTypeEnum.Player
            );
        // initialize player movement controller
        GetComponent<PlayerMoveController>().Initialize(
            moveSpeed: playerType.GetWalkSpeed(),
            sprintSpeed: playerType.GetSprintSpeed(),
            rotationSmoothTime: playerType.GetRotationSmoothTime(),
            speedChangeRate: playerType.GetSpeedChangeRate(),
            fallTimeout: playerType.GetFallTimeout(),
            landingAudioClip: playerType.GetLandingAudioClip(),
            footstepAudioClips: playerType.GetFootstepAudioClips(),
            footstepAudioVolume: playerType.GetFootstepAudioVolume(),
            jumpHeight: playerType.GetJumpHeight()
        );
        // initialize player controller
        GetComponent<PlayerController>().Initialize(
            dieDelay: 3f
        );
        // initialize player aim controller
        GetComponent<PlayerAimController>().Initialize();
        Debug.Log("PlayerManager: Player initialized with type: " + type);
    }

    void ActivatePlayerType(PlayerTypeEnum type)
    {
        swat.SetActive(false);
        specialForces.SetActive(false);
        warSoldier.SetActive(false);
        gasMaskSoldier.SetActive(false);
        futuristicTrooper.SetActive(false);

        switch (type)
        {
            case PlayerTypeEnum.Swat:
                swat.SetActive(true);
                break;
            case PlayerTypeEnum.SpecialForces:
                specialForces.SetActive(true);
                break;
            case PlayerTypeEnum.WarSoldier:
                warSoldier.SetActive(true);
                break;
            case PlayerTypeEnum.GasMaskSoldier:
                gasMaskSoldier.SetActive(true);
                break;
            case PlayerTypeEnum.FuturisticSoldier:
                futuristicTrooper.SetActive(true);
                break;
            default:
                Debug.LogError("Unknown player type: " + type);
                break;
        }
    }
}

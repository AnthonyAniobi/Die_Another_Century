using UnityEngine;
using UnityEngine.UI;

public class GameWorldManager : MonoBehaviour
{
    [Header("Game World Settings")]
    public Vector3 playerSpawnPosition;
    
    
    [Header("Pause Menu Settings")]
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private Slider volumeSlider;

    [Header("Pop-Up Message Settings")]
    [SerializeField] private GameObject popUpParent;
    [SerializeField] private GameObject popUpPrefab;
    [SerializeField] private DialogController dialogController;
    //
    internal GameObject playerInstance;
    internal PlayerManager playerManager;
    internal MissionData currentMissionData = null;
    internal int currentMissionChapterIndex = 0;
    public MissionData previewMission = null;
    // pause scenes
    private bool isPaused = false;
    private ForestWorldBuilder forestWorldBuilder = new ForestWorldBuilder();
    private GameObject npcParent;
    private GameObject missionParent; // parent to hold all mission chapter related objects

    public MissionChapter currentChapter
    {
        get
        {
            if (currentMissionData != null && currentMissionData.missionChapters != null && currentMissionChapterIndex >= 0 && currentMissionChapterIndex < currentMissionData.missionChapters.Count)
            {
                return currentMissionData.missionChapters[currentMissionChapterIndex];
            }
            else
            {
                Debug.LogWarning("GameWorldManager: Current mission chapter is not available.");
                return null;
            }
        }
    }
    

    void Start()
    {
        npcParent = new GameObject("NPCs");
        dialogController.HideDialog(); // Ensure the dialog is hidden at the start
        
        InitializePlayer(playerSpawnPosition);
        InitializeNpcsInWorld();
        CustomInput.Instance.HideCursor();
        pauseMenuUI.SetActive(false);
        volumeSlider.value = BackgroundMusic.Instance.Volume; // Set the slider to the current volume
        volumeSlider.onValueChanged.AddListener(delegate { BackgroundMusic.Instance.Volume = volumeSlider.value; });
    }

    void Update()
    {
        if (CustomInput.Instance.pauseGame)
        {
            PauseResume(!isPaused);
        }
    }

    private void InitializePlayer(Vector3 spawnPosition)
    {
        
        playerInstance = Instantiate(
            GlobalDataManager.Instance.playerPrefab, 
            spawnPosition, 
            Quaternion.identity
        );
        PlayerManager playerManager = playerInstance.GetComponentInChildren<PlayerManager>(true);
        this.playerManager = playerManager;
        if (playerManager == null)
        {
            Debug.LogError("GameWorldManager: the instantiated player prefab has no PlayerType component.");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameWorldManager: GameManager.Instance is not available.");
            return;
        }

        playerManager.Initialize(GameManager.Instance.selectedPlayerType);
    }

    private void InitializeNpcsInWorld()
    {
        foreach (NpcPosition npcPosition in forestWorldBuilder.npcPositions)
        {
            GameObject npcPrefab = GlobalDataManager.Instance.GetNpcPrefab(npcPosition.npcType);
            if (npcPrefab == null)
            {
                Debug.LogError($"GameWorldManager: No prefab found for NPC type {npcPosition.npcType}.");
                continue;
            }

            GameObject npcInstance = Instantiate(
                npcPrefab,
                npcPosition.location.spawnLocation,
                Quaternion.Euler(npcPosition.location.direction),
                npcParent.transform
            );

            if(npcPosition.npcType.IsRescueType())
            {
                RequestRescueCharacter requestRescueCharacter = npcInstance.GetComponent<RequestRescueCharacter>();
                if(requestRescueCharacter == null)
                {
                    Debug.LogError($"GameWorldManager: The instantiated NPC prefab of type {npcPosition.npcType} has no FarmerNPC component.");
                    Destroy(npcInstance);
                    continue;
                }
                requestRescueCharacter.Initialize(
                    npcType: npcPosition.npcType,
                    mission: npcPosition.npcMission
                );
            }
            else
            {
                
            }
            // else if(npcPosition.npcType == NpcTypeEnum.Woman)
            // {
            //     WomanNPC womanNPC = npcInstance.GetComponent<WomanNPC>();
            //     if(womanNPC == null)
            //     {
            //         Debug.LogError($"GameWorldManager: The instantiated NPC prefab of type {npcPosition.npcType} has no WomanNPC component.");
            //         Destroy(npcInstance);
            //         continue;
            //     }
            //     womanNPC.Initialize(
            //         mission: npcPosition.npcMission
            //     );
            // }
            // else if(npcPosition.npcType == NpcTypeEnum.Cow || npcPosition.npcType == NpcTypeEnum.Chicken || npcPosition.npcType == NpcTypeEnum.Rabbit)
            // {
            //     FarmAnimalNPC farmAnimalNPC = npcInstance.GetComponent<FarmAnimalNPC>();
            //     if(farmAnimalNPC == null)
            //     {
            //         Debug.LogError($"GameWorldManager: The instantiated NPC prefab of type {npcPosition.npcType} has no FarmAnimalNPC component.");
            //         Destroy(npcInstance);
            //         continue;
            //     }
            //     farmAnimalNPC.Initialize(
            //         mission: npcPosition.npcMission
            //     );
            // }
            
        }
    }

    public void ShowPopUpMessage(string message)
    {
        GameObject popUpInstance = Instantiate(popUpPrefab, popUpParent.transform);
        PopupController popupController = popUpInstance.GetComponent<PopupController>();
        if (popupController != null)
        {
            popupController.ShowPopup(message);
        }
        else
        {
            Debug.LogError("GameWorldManager: The instantiated pop-up prefab has no PopupController component.");
            Destroy(popUpInstance);
        }
    }

    public void PauseResume(bool pause)
    {
        isPaused = pause;
        pauseMenuUI.SetActive(pause);
        Time.timeScale = pause ? 0f : 1f;
        if (pause)
        {
            CustomInput.Instance.ShowCursor();
            playerManager.GetComponent<PlayerController>().canControlPlayer = false; // Disable player control when paused
        }
        else
        {
            CustomInput.Instance.HideCursor();
            playerManager.GetComponent<PlayerController>().canControlPlayer = true; // Enable player control when resumed
        }
    }

    public void NpcRequestingMission(
        VictimNpcController npcController,
        MissionData missionData)
    {
        previewMission = missionData;
        dialogController.ShowDialog(
            title: missionData.missionTitle,
            message: missionData.missionDescription,
            acceptButtonText: "Accept",
            declineButtonText: "Decline",
            onAccept: () =>
            {
                Debug.Log("GameWorldManager: Player accepted the NPC's mission request.");
                currentMissionData = missionData;
                previewMission = null; // Clear the preview mission after acceptance
                npcController.MissionAccepted();
                StartMissionChapter(0);
            },
            onDecline: () =>
            {
                Debug.Log("GameWorldManager: Player declined the NPC's mission request.");
                currentMissionData = null;
                previewMission = null; // Clear the preview mission after decline
            }
        );
    }


    public void StartMissionChapter(int chapterIndex)
    {
        if (missionParent != null)
        {
            Destroy(missionParent);
        }
        missionParent = new GameObject("MissionChapterObjects");
        currentMissionChapterIndex = chapterIndex;
        if (currentMissionData == null)
        {
            Debug.LogError("GameWorldManager: No current mission data available to start a chapter.");
            return;
        }

        if (currentMissionData.missionChapters == null ||
            chapterIndex < 0 ||
            chapterIndex >= currentMissionData.missionChapters.Count)
        {
            Debug.LogError($"GameWorldManager: Mission '{currentMissionData.missionTitle}' has no chapter at index {chapterIndex}.");
            return;
        }

        currentMissionChapterIndex = chapterIndex;
        MissionChapter chapter = currentMissionData.missionChapters[chapterIndex];

        // Instantiate chapter objects
        // instantiate the vitim npc if the chapter requires a rescue mission
        GameObject victimNpcPrefab = GlobalDataManager.Instance.GetNpcPrefab(chapter.targetNpc);
        if (victimNpcPrefab == null){
            Debug.LogWarning($"GameWorldManager: No prefab found for NPC type {chapter.targetNpc}.");
            return;
        }else
        {
            GameObject victimNpcInstance = Instantiate(
                victimNpcPrefab,
                chapter.targetLocation.spawnLocation,
                Quaternion.Euler(chapter.targetLocation.direction),
                missionParent.transform
            );
            victimNpcInstance.GetComponent<RequestRescueCharacter>().Initialize(
                npcType: chapter.targetNpc,
                mission: null
            );
        }

        for (int i = 0; i < chapter.obstacles.Count; i++)
        {
            if(chapter.obstacles == null || chapter.obstacles.Count <= 0)
            {
                Debug.LogWarning($"GameWorldManager: No obstacles defined for chapter {chapterIndex} of mission '{currentMissionData.missionTitle}'.");
                continue;
            }
            if(chapter.enemyTypes == null || chapter.enemyTypes.Count <= 0)
            {
                Debug.LogWarning($"GameWorldManager: No enemy types defined for chapter {chapterIndex} of mission '{currentMissionData.missionTitle}'.");
                continue;
            }
            
            MissionObstacle missionObject = chapter.obstacles[i];
            EnemyTypeEnum enemyType = missionObject.enemyType = chapter.enemyTypes[i % chapter.enemyTypes.Count];
            GameObject enemyPrefab = GlobalDataManager.Instance.GetEnemyPrefab(enemyType);
            if (enemyPrefab == null)
            {
                Debug.LogWarning($"GameWorldManager: No prefab found for enemy type {enemyType}.");
                continue;
            }
            GameObject missionObjectInstance = Instantiate(
                enemyPrefab,
                missionObject.spawnLocation,
                Quaternion.Euler(missionObject.direction),
                missionParent.transform
            );
            if(enemyType == EnemyTypeEnum.Brute || enemyType == EnemyTypeEnum.Ninja)
            {
                BanditNPC banditNPC = missionObjectInstance.GetComponent<BanditNPC>();
                if(banditNPC == null)
                {
                    Debug.LogError($"GameWorldManager: The instantiated enemy prefab of type {enemyType} has no BanditNPC component.");
                    Destroy(missionObjectInstance);
                    continue;
                }
                banditNPC.Initialize(
                    enemyType,
                    missionObject.patrolArea
                );
            }
        }
        
    }

}
